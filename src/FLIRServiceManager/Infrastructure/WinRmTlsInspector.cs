using System.IO;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace FLIRServiceManager.Infrastructure;

public enum WinRmTlsStatus
{
    Valid,
    Unreachable,
    HandshakeFailed,
    InvalidCertificate
}

public sealed record WinRmCertificateDetails(
    string Subject, string Issuer, string Thumbprint, DateTime ExpiresAt);

public sealed record WinRmTlsResult(
    WinRmTlsStatus Status, string Message, WinRmCertificateDetails? Certificate = null)
{
    internal bool NeedsRevocationRefresh { get; init; }
}

/// <summary>Inspecciona TLS sin credenciales y exige las comprobaciones del almacén Windows.</summary>
public sealed class WinRmTlsInspector
{
    public const int Port = 5986;
    private const string SanOid = "2.5.29.17";

    public async Task<WinRmTlsResult> InspectAsync(string address, CancellationToken cancellationToken)
    {
        var result = await InspectAsync(address, X509RevocationMode.Offline, cancellationToken).ConfigureAwait(false);
        if (!result.NeedsRevocationRefresh) return result;

        var refreshed = await InspectAsync(address, X509RevocationMode.Online, cancellationToken).ConfigureAwait(false);
        return refreshed.NeedsRevocationRefresh
            ? refreshed with { Message = "Windows no pudo obtener datos vigentes de revocación. Comprueba el acceso a la CRL de la CA y su vigencia en esta estación." }
            : refreshed;
    }

    private static async Task<WinRmTlsResult> InspectAsync(string address, X509RevocationMode revocationMode,
        CancellationToken cancellationToken)
    {
        using var client = new TcpClient();
        try
        {
            await client.ConnectAsync(address, Port, cancellationToken).ConfigureAwait(false);
        }
        catch (SocketException ex)
        {
            return new(WinRmTlsStatus.Unreachable,
                $"No se pudo conectar a {address} por TCP/{Port} ({ex.SocketErrorCode}). Comprueba la red, el firewall y el punto de escucha.");
        }

        WinRmTlsResult? validation = null;
        using var stream = new SslStream(client.GetStream(), leaveInnerStreamOpen: false,
            (_, certificate, chain, errors) =>
            {
                validation = ValidateCertificate(address, certificate, errors,
                    chain?.ChainStatus ?? []);
                return validation.Status == WinRmTlsStatus.Valid;
            });
        try
        {
            var policy = new X509ChainPolicy
            {
                RevocationMode = revocationMode,
                RevocationFlag = X509RevocationFlag.ExcludeRoot,
                DisableCertificateDownloads = true,
                UrlRetrievalTimeout = TimeSpan.FromSeconds(5)
            };
            policy.ApplicationPolicy.Add(new Oid("1.3.6.1.5.5.7.3.1"));
            await stream.AuthenticateAsClientAsync(new SslClientAuthenticationOptions
            {
                TargetHost = address,
                CertificateChainPolicy = policy
            }, cancellationToken).ConfigureAwait(false);
            return validation ?? new(WinRmTlsStatus.HandshakeFailed, "TLS no devolvió una validación del certificado.");
        }
        catch (Exception ex) when (ex is AuthenticationException or IOException)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (validation?.Status == WinRmTlsStatus.InvalidCertificate) return validation;
            return new(WinRmTlsStatus.HandshakeFailed,
                $"TCP/{Port} respondió, pero no se pudo completar la negociación TLS.", validation?.Certificate);
        }
    }

    internal static WinRmTlsResult ValidateCertificate(
        string address, X509Certificate? certificate, SslPolicyErrors errors, X509ChainStatus[] chainStatus)
    {
        if (certificate is null || errors.HasFlag(SslPolicyErrors.RemoteCertificateNotAvailable))
            return new(WinRmTlsStatus.InvalidCertificate, "El destino no presentó un certificado TLS.");

        using var leaf = X509CertificateLoader.LoadCertificate(certificate.GetRawCertData());
        var details = new WinRmCertificateDetails(leaf.Subject, leaf.Issuer, leaf.Thumbprint, leaf.NotAfter);
        var problems = new List<string>();
        if (DateTime.UtcNow > leaf.NotAfter.ToUniversalTime())
            problems.Add("El certificado está vencido.");
        if (DateTime.UtcNow < leaf.NotBefore.ToUniversalTime())
            problems.Add("El certificado todavía no es válido.");
        if (errors.HasFlag(SslPolicyErrors.RemoteCertificateChainErrors))
        {
            var flags = string.Join(", ", chainStatus.Select(status => status.Status).Distinct());
            problems.Add($"Windows rechazó la cadena del certificado ({flags}). Comprueba la CA, los intermedios y los datos de revocación disponibles.");
        }

        var san = leaf.Extensions[SanOid];
        try
        {
            var names = san is null ? null : new X509SubjectAlternativeNameExtension(san.RawData, san.Critical);
            if (IPAddress.TryParse(address, out var ip))
            {
                if (names?.EnumerateIPAddresses().Contains(ip) != true)
                    problems.Add($"El SAN no contiene {address} como dirección IP.");
            }
            else if (names?.EnumerateDnsNames().Any() != true)
            {
                problems.Add("El certificado no contiene un nombre DNS en el SAN.");
            }
        }
        catch (CryptographicException)
        {
            problems.Add("La extensión SAN del certificado no es válida.");
        }

        if (errors.HasFlag(SslPolicyErrors.RemoteCertificateNameMismatch))
            problems.Add("Windows no pudo verificar que el certificado corresponda al destino.");

        var revocationFlags = X509ChainStatusFlags.RevocationStatusUnknown | X509ChainStatusFlags.OfflineRevocation;
        var chainFlags = chainStatus.Aggregate(X509ChainStatusFlags.NoError, (flags, status) => flags | status.Status);
        return problems.Count == 0 && errors == SslPolicyErrors.None
            ? new(WinRmTlsStatus.Valid, "Certificado válido. La autenticación WinRM se comprueba al consultar servicios.", details)
            : new(WinRmTlsStatus.InvalidCertificate, string.Join(" ", problems), details)
            {
                NeedsRevocationRefresh = problems.Count == 1 && errors == SslPolicyErrors.RemoteCertificateChainErrors &&
                    chainFlags != X509ChainStatusFlags.NoError && (chainFlags & ~revocationFlags) == 0
            };
    }
}
