using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;
using FLIRServiceManager.Models;

namespace FLIRServiceManager.Infrastructure;

/// <summary>
/// Consultas de servicios y operaciones explícitas sobre Windows Update.
/// Ejecuta Windows PowerShell 5.1, disponible de forma predeterminada en los Windows objetivo.
/// Las credenciales se envían por STDIN, nunca en argumentos de línea de comandos.
/// </summary>
public sealed class PowerShellServiceQuery
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private readonly WinRmTlsInspector _tlsInspector = new();

    private const string PowerShellScript = """
        $ErrorActionPreference = 'Stop'
        $ProgressPreference = 'SilentlyContinue'
        [Console]::InputEncoding = New-Object System.Text.UTF8Encoding($false)
        [Console]::OutputEncoding = New-Object System.Text.UTF8Encoding($false)

        try {
            $raw = [Console]::In.ReadToEnd()
            $request = $raw | ConvertFrom-Json

            $collect = {
                param([string]$action, [string]$serviceName)
                $ErrorActionPreference = 'Stop'
                if ($action) {
                    $service = Get-CimInstance Win32_Service | Where-Object { $_.Name -ceq $serviceName }
                    $control = Get-Service | Where-Object { $_.ServiceName -ceq $serviceName }
                    if (@($service).Count -ne 1 -or @($control).Count -ne 1) { throw 'WindowsUpdateUnavailable' }
                    if ($service.State -notin 'Running', 'Stopped') { throw 'WindowsUpdateBusy' }
                    if ($action -in 'Enable', 'EnableAndStart' -and $service.StartMode -eq 'Disabled') {
                        Set-Service -InputObject $control -StartupType Manual
                    }
                    switch ($action) {
                        'Enable' {}
                        { $_ -in 'Disable', 'StopAndDisable' } {
                            if ($action -eq 'StopAndDisable' -and $service.State -ne 'Stopped') {
                                Stop-Service -InputObject $control
                                $service = Get-CimInstance Win32_Service | Where-Object { $_.Name -ceq $serviceName }
                                if (!$service) { throw 'WindowsUpdateUnavailable' }
                            }
                            if ($service.State -ne 'Stopped') { throw 'WindowsUpdateMustBeStopped' }
                            if ($service.StartMode -ne 'Disabled') {
                                Set-Service -InputObject $control -StartupType Disabled
                            }
                        }
                        { $_ -in 'EnableAndStart', 'Start' } {
                            if ($action -eq 'Start' -and $service.StartMode -eq 'Disabled') {
                                throw 'WindowsUpdateMustBeEnabled'
                            }
                            if ($service.State -ne 'Running') { Start-Service -InputObject $control }
                        }
                        'Stop' {
                            if ($service.State -ne 'Stopped') { Stop-Service -InputObject $control }
                        }
                        default { throw 'UnknownServiceAction' }
                    }
                }
                Get-CimInstance -ClassName Win32_Service -ErrorAction Stop |
                    Select-Object Name, DisplayName, State, StartMode, StartName, ProcessId, ExitCode, ServiceSpecificExitCode
            }

            if ([bool]$request.IsLocal) {
                $result = & $collect ([string]$request.Action) ([string]$request.ServiceName)
            } else {
                $parameters = @{
                    ComputerName = [string]$request.Address
                    ScriptBlock   = $collect
                    UseSSL        = $true
                    Port          = [int]$request.Port
                    ErrorAction   = 'Stop'
                    SessionOption = New-PSSessionOption -OpenTimeout $request.TimeoutMs -OperationTimeout $request.TimeoutMs
                }
                if (-not [string]::IsNullOrWhiteSpace([string]$request.Username)) {
                    $secure = ConvertTo-SecureString ([string]$request.Password) -AsPlainText -Force
                    $cred = [System.Management.Automation.PSCredential]::new([string]$request.Username, $secure)
                    $parameters.Credential = $cred
                }
                if ($request.Action) { $parameters.ArgumentList = @([string]$request.Action, [string]$request.ServiceName) }
                $result = Invoke-Command @parameters
            }

            $items = @($result | Select-Object Name, DisplayName, State, StartMode, StartName, ProcessId, ExitCode, ServiceSpecificExitCode)
            $response = @{ Services = $items }
            [Console]::Out.WriteLine((ConvertTo-Json -InputObject $response -Compress -Depth 4))
        }
        catch {
            $errorId = ($_.FullyQualifiedErrorId -split ',', 2)[0]
            $code = $_.Exception.ErrorCode
            $failureKind = switch -Regex ($errorId) {
                'AccessDenied|Authentication|LogonFailure|InvalidCredential' { 'Access'; break }
                'Certificate|TLS|SSL' { 'Certificate'; break }
                'CannotConnect|Network|ConnectionFailed' { 'Connection'; break }
                default { 'Query' }
            }
            $response = @{ FailureKind = $failureKind; ErrorId = $errorId; ErrorCode = [string]$code }
            [Console]::Out.WriteLine((ConvertTo-Json -InputObject $response -Compress))
            exit 2
        }
        """;

    public async Task<IReadOnlyList<ServiceRecord>> GetServicesAsync(
        ManagedHost host, string? username, string? password, TimeSpan timeLimit,
        IProgress<WinRmTlsResult> tlsProgress, CancellationToken cancellationToken,
        WindowsUpdateAction? action = null, string? serviceName = null)
    {
        if (!OperatingSystem.IsWindows())
            throw new PlatformNotSupportedException("Esta aplicación requiere Windows.");

        if (!host.IsLocal && string.IsNullOrWhiteSpace(username) != string.IsNullOrEmpty(password))
            throw new InvalidOperationException("Introduce usuario y contraseña, o deja ambos campos vacíos si tu sesión de Windows tiene acceso.");

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(timeLimit);
        try
        {
            if (!host.IsLocal)
            {
                var tls = await _tlsInspector.InspectAsync(host.Address, timeout.Token).ConfigureAwait(false);
                if (tls.Status != WinRmTlsStatus.Valid) throw new WinRmTlsException(tls);
                tlsProgress.Report(tls);
            }
            return await RunPowerShellAsync(host, username, password, timeLimit, action, serviceName, timeout.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (timeout.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException($"Se agotó el tiempo máximo de {timeLimit.TotalSeconds:0} segundos.");
        }
    }

    private static async Task<IReadOnlyList<ServiceRecord>> RunPowerShellAsync(
        ManagedHost host, string? username, string? password, TimeSpan timeLimit,
        WindowsUpdateAction? action, string? serviceName, CancellationToken cancellationToken)
    {
        var request = new
        {
            host.IsLocal,
            host.Address,
            WinRmTlsInspector.Port,
            TimeoutMs = (int)timeLimit.TotalMilliseconds,
            Action = action?.ToString(),
            ServiceName = serviceName,
            Username = host.IsLocal ? "" : username ?? "",
            Password = host.IsLocal ? "" : password ?? ""
        };

        string requestJson = JsonSerializer.Serialize(request);
        string encoded = Convert.ToBase64String(Encoding.Unicode.GetBytes(PowerShellScript));
        string powerShellExecutable = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.System),
            "WindowsPowerShell", "v1.0", "powershell.exe");

        var startInfo = new ProcessStartInfo
        {
            FileName = powerShellExecutable,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardInputEncoding = new UTF8Encoding(false),
            StandardOutputEncoding = new UTF8Encoding(false),
            StandardErrorEncoding = new UTF8Encoding(false)
        };
        // Solo el proceso de Windows PowerShell 5.1 debe usar sus módulos nativos.
        startInfo.Environment["PSModulePath"] = Path.Combine(Path.GetDirectoryName(powerShellExecutable)!, "Modules");
        startInfo.ArgumentList.Add("-NoLogo");
        startInfo.ArgumentList.Add("-NoProfile");
        startInfo.ArgumentList.Add("-NonInteractive");
        startInfo.ArgumentList.Add("-EncodedCommand");
        startInfo.ArgumentList.Add(encoded);

        using var process = new Process { StartInfo = startInfo };
        if (!process.Start()) throw new InvalidOperationException("No se pudo iniciar PowerShell.");

        try
        {
            Task<string> outputTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
            Task<string> errorTask = process.StandardError.ReadToEndAsync(cancellationToken);

            await process.StandardInput.WriteAsync(requestJson.AsMemory(), cancellationToken).ConfigureAwait(false);
            process.StandardInput.Close();

            await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
            string output = await outputTask.ConfigureAwait(false);
            await errorTask.ConfigureAwait(false);

            QueryResponse? response;
            try
            {
                response = JsonSerializer.Deserialize<QueryResponse>(output, JsonOptions);
            }
            catch (JsonException)
            {
                throw new InvalidOperationException($"PowerShell no devolvió una respuesta de consulta válida (código de salida {process.ExitCode}).");
            }

            if (process.ExitCode == 0 && response?.Services is not null)
                return response.Services;

            string code = response?.ErrorCode ?? "";
            bool hasCode = int.TryParse(code, out int errorCode);
            string? failureKind = errorCode switch
            {
                unchecked((int)0x80070005) or unchecked((int)0x8007052E) or unchecked((int)0x8009030C) => "Access",
                unchecked((int)0x80072F8F) => "Certificate",
                unchecked((int)0x80072EFD) or unchecked((int)0x80072EE2) => "Connection",
                _ => response?.FailureKind
            };
            string? serviceError = response?.ErrorId switch
            {
                "CouldNotAutoloadMatchingModule" or "Modules_ModuleNotFound" =>
                    "Falta un módulo de Windows PowerShell. Revisa su carga antes de cambiar los permisos de WinRM.",
                "WindowsUpdateUnavailable" => "Windows no devolvió el servicio seleccionado.",
                "WindowsUpdateBusy" => "El servicio está en transición. Consulta su estado antes de intentar otra acción.",
                "WindowsUpdateMustBeStopped" => "Detén el servicio seleccionado antes de deshabilitarlo.",
                "WindowsUpdateMustBeEnabled" => "Habilita el servicio seleccionado antes de iniciarlo.",
                _ => null
            };
            string message = serviceError ?? (failureKind switch
            {
                "Access" => "WinRM rechazó la autenticación o los permisos. Comprueba la cuenta y el acceso al punto de conexión de PowerShell.",
                "Certificate" => "WinRM rechazó el certificado durante la consulta. Comprueba el SAN, la confianza y la vigencia.",
                "Connection" => "WinRM perdió la conexión o no pudo establecer la sesión remota.",
                _ when action.HasValue => "Windows no completó la operación sobre el servicio seleccionado. Comprueba los permisos y consulta el estado actual.",
                _ => host.IsLocal ? "Falló la lectura local de servicios con CIM."
                    : "WinRM no completó la consulta. Comprueba el punto de conexión de PowerShell y los permisos."
            });
            if (hasCode)
                message += $" Código WinRM: 0x{errorCode:X8}.";
            string errorId = response?.ErrorId ?? "";
            if (errorId.Length is > 0 and <= 80 && errorId.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-'))
                message += $" Identificador: {errorId}.";
            throw new InvalidOperationException(message);
        }
        finally
        {
            if (!process.HasExited)
            {
                try { process.Kill(entireProcessTree: true); }
                catch (InvalidOperationException) when (process.HasExited) { }
            }
        }
    }

    private sealed record QueryResponse(
        List<ServiceRecord>? Services, string? FailureKind, string? ErrorId, string? ErrorCode);
}

public sealed class WinRmTlsException(WinRmTlsResult result) : Exception(result.Message)
{
    public WinRmTlsResult Result { get; } = result;
}
