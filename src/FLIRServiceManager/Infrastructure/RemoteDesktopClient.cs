using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FLIRServiceManager.Infrastructure;

internal sealed class RdpCompatibilityException : InvalidOperationException { }

internal sealed class RemoteDesktopClient() : AxHost("8B918B82-7985-4C24-89DF-C33AD2BBFBCD")
{
    private static readonly Guid EventSource = new("336D5562-EFA8-482E-8CB3-C5C0FC7A7DB6");
    private static readonly Guid CredentialSettings = new("F50FA8AA-1C7D-4F59-B15C-A90CACAe1FCB");
    private static readonly Guid CredentialPrompt = new("B3378D90-0728-45C7-8ED7-B6159FB92219");
    private readonly List<(int Id, Delegate Handler)> _events = [];
    private bool _authenticationWarning;

    internal event Action? LoggedIn;
    internal event Action<RemoteDesktopDisconnect>? Disconnected;
    internal event Action? MinimizeRequested;
    internal event Action<bool>? ReconnectionStateChanged;

    private object NativeControl => GetOcx() ?? throw new InvalidOperationException("El cliente RDP de Windows no está disponible.");
    private IRdpClient Client => (IRdpClient)NativeControl;
    private IRdpAdvancedSettings Advanced => (IRdpAdvancedSettings)Client.AdvancedSettings7;

    internal void Configure(string address, string? user, string? password, RemoteDesktopSize size, bool allowTls = false)
    {
        if (allowTls && (user != null || password != null))
            throw new InvalidOperationException("El modo compatible requiere el diálogo nativo de Windows.");
        // AxHost creates the Windows control on the UI STA once its HWND is available.
        _ = Handle;
        Client.Server = address;
        Client.DesktopWidth = (int)size.Width;
        Client.DesktopHeight = (int)size.Height;
        if (!string.IsNullOrWhiteSpace(user))
        {
            int separator = user.IndexOf('\\');
            Client.UserName = separator < 0 ? user : user[(separator + 1)..];
            if (separator > 0) Client.Domain = user[..separator];
        }

        var advanced = Advanced;
        advanced.AuthenticationLevel = 1;
        advanced.EnableCredSspSupport = true;
        advanced.RdpPort = 3389;
        advanced.SmartSizing = true;
        advanced.RedirectDrives = false;
        advanced.RedirectPrinters = false;
        advanced.RedirectPorts = false;
        advanced.RedirectSmartCards = false;
        advanced.RedirectClipboard = false;
        advanced.RedirectDevices = false;
        bool prompt = string.IsNullOrEmpty(password);
        SetNativeBoolean(CredentialSettings, 45, false); // AllowCredentialSaving
        SetNativeBoolean(CredentialSettings, 47, prompt); // PromptForCredsOnClient
        SetNativeBoolean(CredentialPrompt, 19, prompt); // PromptForCredentials

        var extended = (IRdpExtendedSettings)NativeControl;
        // No reintentar con una lista vacía si el cliente no admite la excepción.
        ApplyProtocols(allowTls, protocols => TrySetExtended(extended, "allowed security protocols", protocols));
        TrySetExtended(extended, "DesktopScaleFactor", size.DesktopScale);
        TrySetExtended(extended, "DeviceScaleFactor", size.DeviceScale);
        if (!prompt) advanced.ClearTextPassword = password!;
    }

    internal void Connect() => Client.Connect();

    internal void Disconnect()
    {
        if (Client.Connected != 0) Client.Disconnect();
    }

    internal void ResizeDesktop(RemoteDesktopSize size) =>
        Client.UpdateSessionDisplaySettings(size.Width, size.Height, size.PhysicalWidth, size.PhysicalHeight,
            0, size.DesktopScale, size.DeviceScale);

    // Use the COM connection point without a generated AxInterop assembly.
    protected override void CreateSink()
    {
        Attach(3, (Action)(() =>
        {
            _authenticationWarning = false;
            LoggedIn?.Invoke();
        }));
        Attach(4, (Action<int>)ReportDisconnect);
        Attach(14, (Action)(() => MinimizeRequested?.Invoke()));
        Attach(18, (Action)(() => _authenticationWarning = true));
        Attach(33, (Action)(() => ReconnectionStateChanged?.Invoke(true)));
        Attach(34, (Action<int, bool, int, int>)((_, _, _, _) => ReconnectionStateChanged?.Invoke(false)));
    }

    private void Attach(int id, Delegate handler)
    {
        ComEventsHelper.Combine(NativeControl, EventSource, id, handler);
        _events.Add((id, handler));
    }

    protected override void DetachSink()
    {
        if (GetOcx() is { } control)
            foreach (var (id, handler) in _events)
                ComEventsHelper.Remove(control, EventSource, id, handler);
        _events.Clear();
    }

    private void ReportDisconnect(int reason)
    {
        uint? extendedReason = null;
        string? description = null;
        try
        {
            extendedReason = Client.ExtendedDisconnectReason;
            description = Client.GetErrorDescription((uint)reason, extendedReason.Value);
        }
        catch (COMException) { /* The native control does not describe every disconnect reason. */ }
        Disconnected?.Invoke(new(reason, extendedReason, description, _authenticationWarning));
    }

    internal static void ApplyProtocols(bool allowTls, Func<string, bool> set)
    {
        if (allowTls && !OperatingSystem.IsWindowsVersionAtLeast(10, 0, 26100))
            throw new RdpCompatibilityException();
        if (!set(allowTls ? "CredSSP;TLS" : "CredSSP") && allowTls)
            throw new RdpCompatibilityException();
    }

    private static bool TrySetExtended(IRdpExtendedSettings extended, string name, object value)
    {
        try { extended.SetProperty(name, ref value); return true; }
        catch (COMException) { return false; }
    }

    // These properties are IUnknown-only. Slots are measured in pointers, including the three IUnknown methods.
    private void SetNativeBoolean(Guid interfaceId, int slot, bool value)
    {
        nint unknown = Marshal.GetIUnknownForObject(NativeControl);
        try
        {
            Marshal.ThrowExceptionForHR(Marshal.QueryInterface(unknown, in interfaceId, out nint settings));
            try
            {
                nint entry = Marshal.ReadIntPtr(Marshal.ReadIntPtr(settings), slot * IntPtr.Size);
                var setter = Marshal.GetDelegateForFunctionPointer<SetVariantBool>(entry);
                Marshal.ThrowExceptionForHR(setter(settings, value ? (short)-1 : (short)0));
            }
            finally { Marshal.Release(settings); }
        }
        finally { Marshal.Release(unknown); }
    }

    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int SetVariantBool(nint instance, short value);

    [ComImport, Guid("28904001-04B6-436C-A55B-0AF1A0883DC9"), InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
    private interface IRdpClient
    {
        [DispId(1)] string Server { set; }
        [DispId(2)] string Domain { set; }
        [DispId(3)] string UserName { set; }
        [DispId(6)] short Connected { get; }
        [DispId(12)] int DesktopWidth { set; }
        [DispId(13)] int DesktopHeight { set; }
        [DispId(30)] void Connect();
        [DispId(31)] void Disconnect();
        [DispId(103)] uint ExtendedDisconnectReason { get; }
        [DispId(503)] string GetErrorDescription(uint reason, uint extendedReason);
        [DispId(507)] object AdvancedSettings7 { [return: MarshalAs(UnmanagedType.IDispatch)] get; }
        [DispId(802)] void UpdateSessionDisplaySettings(uint width, uint height, uint physicalWidth, uint physicalHeight,
            uint orientation, uint desktopScale, uint deviceScale);
    }

    [ComImport, Guid("222C4B5D-45D9-4DF0-A7C6-60CF9089D285"), InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
    private interface IRdpAdvancedSettings
    {
        [DispId(17)] bool EnableCredSspSupport { set; }
        [DispId(108)] int RdpPort { set; }
        [DispId(184)] bool SmartSizing { set; }
        [DispId(186)] string ClearTextPassword { set; }
        [DispId(191)] bool RedirectDrives { set; }
        [DispId(192)] bool RedirectPrinters { set; }
        [DispId(193)] bool RedirectPorts { set; }
        [DispId(194)] bool RedirectSmartCards { set; }
        [DispId(212)] uint AuthenticationLevel { set; }
        [DispId(213)] bool RedirectClipboard { set; }
        [DispId(218)] bool RedirectDevices { set; }
    }

    [ComImport, Guid("302D8188-0052-4807-806A-362B628F9AC5"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IRdpExtendedSettings
    {
        void SetProperty([MarshalAs(UnmanagedType.BStr)] string name, [MarshalAs(UnmanagedType.Struct)] ref object value);
    }
}

internal sealed record RemoteDesktopDisconnect(int Code, uint? ExtendedCode, string? Description, bool AuthenticationWarning)
{
    internal string Codes => ExtendedCode is > 0 ? $"RDP {Code} · detalle {ExtendedCode}" : $"RDP {Code}";

    internal string Explain(bool loggedIn)
    {
        string? hint = AuthenticationWarning && !loggedIn
            ? "Windows mostró un aviso al autenticar el servidor. Revisa la cadena de confianza y que el certificado del puerto 3389 incluya la IPv4 del equipo en el SAN."
            : null;
        if (!string.IsNullOrWhiteSpace(Description))
            return hint is null ? Description.Trim() : $"{hint}\n\n{Description.Trim()}";
        if (hint is not null) return hint;
        return !loggedIn && Code == 263
            ? "Windows cerró la conexión antes de abrir el escritorio. Si apareció una advertencia de certificado, revisa el certificado que presenta RDP en el puerto 3389."
            : "Windows terminó la conexión.";
    }
}

internal readonly record struct RemoteDesktopSize(uint Width, uint Height, uint PhysicalWidth, uint PhysicalHeight,
    uint DesktopScale, uint DeviceScale)
{
    internal static RemoteDesktopSize FromViewport(double width, double height, double dpiX, double dpiY)
    {
        uint pixelWidth = (uint)Math.Clamp(Math.Round(width * dpiX), 200, 8192) & ~1u;
        uint pixelHeight = (uint)Math.Clamp(Math.Round(height * dpiY), 200, 8192);
        uint desktopScale = (uint)Math.Clamp(Math.Round(dpiX * 100), 100, 500);
        uint deviceScale = desktopScale < 120 ? 100u : desktopScale < 160 ? 140u : 180u;
        return new(pixelWidth, pixelHeight, (uint)Math.Round(pixelWidth * 25.4 / (96 * dpiX)),
            (uint)Math.Round(pixelHeight * 25.4 / (96 * dpiY)), desktopScale, deviceScale);
    }
}
