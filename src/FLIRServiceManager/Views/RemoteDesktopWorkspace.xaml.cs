using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms.Integration;
using System.Windows.Media;
using System.Windows.Threading;
using FLIRServiceManager.Infrastructure;
using FLIRServiceManager.Models;

namespace FLIRServiceManager.Views;

public partial class RemoteDesktopWorkspace : UserControl
{
    public static readonly DependencyProperty WorkspaceVisibilityProperty = DependencyProperty.Register(
        nameof(WorkspaceVisibility), typeof(Visibility), typeof(RemoteDesktopWorkspace), new PropertyMetadata(Visibility.Visible));

    private static readonly DependencyPropertyKey ConnectedAddressesKey = DependencyProperty.RegisterReadOnly(
        nameof(ConnectedAddresses), typeof(IReadOnlySet<string>), typeof(RemoteDesktopWorkspace), new PropertyMetadata(null));

    public static readonly DependencyProperty ConnectedAddressesProperty = ConnectedAddressesKey.DependencyProperty;

    public IReadOnlySet<string>? ConnectedAddresses => (IReadOnlySet<string>?)GetValue(ConnectedAddressesProperty);

    public Visibility WorkspaceVisibility
    {
        get => (Visibility)GetValue(WorkspaceVisibilityProperty);
        private set => SetValue(WorkspaceVisibilityProperty, value);
    }

    private readonly ObservableCollection<Session> _sessions = [];
    private readonly DispatcherTimer _resizeTimer;
    private readonly ObservableCollection<Session> _connected = [];
    private Session? Active { get; set; }
    internal bool HasConnections => _sessions.Any(session => !session.Ended);

    public RemoteDesktopWorkspace()
    {
        InitializeComponent();
        SessionTabs.ItemsSource = _connected;
        _resizeTimer = new DispatcherTimer(DispatcherPriority.Background, Dispatcher)
        {
            Interval = TimeSpan.FromMilliseconds(250)
        };
        _resizeTimer.Tick += ResizeDesktop;
    }

    internal void Open(ManagedHost host)
    {
        var existing = _sessions.FirstOrDefault(session => session.Host.Address == host.Address);
        if (existing is not null)
        {
            // Una desconexión minimizada conserva su diagnóstico hasta cerrarlo.
            SelectSession(existing);
            return;
        }

        var prompt = OperationPrompt.ForDesktop(host.Label, host.CredentialProfile);
        prompt.Owner = Window.GetWindow(this);
        prompt.ShowDialog();
        if (prompt.Answer == MessageBoxResult.Cancel) return;
        string? profile = prompt.AllowTls ? null : host.CredentialProfile;
        bool reusePassword = !prompt.AllowTls && prompt.Answer == MessageBoxResult.Yes;
        var session = new Session(host) { AllowTls = prompt.AllowTls };
        _sessions.Add(session);
        SelectSession(session);
        // Allow the panel to be measured in the active monitor before activating the native control.
        Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () => Start(session, profile, reusePassword));
    }

    private void Start(Session session, string? profile, bool reusePassword)
    {
        if (session.Ended || !_sessions.Contains(session)) return;
        string? user = null, password = null;
        if (profile is { Length: > 0 })
        {
            try
            {
                if (reusePassword) (user, password) = CredentialVault.Read(profile);
                else user = CredentialVault.ReadUser(profile);
            }
            catch (Win32Exception)
            {
                session.Status = "El perfil guardado no está disponible. Usa el diálogo de Windows.";
                UpdateStatus(session);
            }
        }

        try
        {
            var client = new RemoteDesktopClient();
            session.Client = client;
            session.Surface = new WindowsFormsHost { Child = client };
            session.Surface.Visibility = session == Active ? Visibility.Visible : Visibility.Hidden;
            NativeSurfaces.Children.Add(session.Surface);
            client.LoggedIn += () => Dispatcher.BeginInvoke(() =>
            {
                if (session.Ended) return;
                session.LoggedIn = true;
                SetConnectionState(session, true, "Conectado");
                Record(session, "Conectado");
                UpdateStatus(session);
            });
            client.ReconnectionStateChanged += connected => Dispatcher.BeginInvoke(() =>
            {
                if (session.Ended || !session.LoggedIn) return;
                session.LastSize = null;
                SetConnectionState(session, connected, connected ? "Conectado" : "Reconectando…");
                UpdateStatus(session);
            });
            client.Disconnected += result => Dispatcher.BeginInvoke(() =>
            {
                string outcome = session.LoggedIn ? "Sesión finalizada" : "No se abrió el escritorio";
                string audit = $"{outcome} ({result.Codes})";
                if (result.AuthenticationWarning) audit += " · Aviso de autenticación";
                Finish(session, $"{outcome} · {result.Codes}", audit, result.Explain(session.LoggedIn));
            });
            client.MinimizeRequested += () => Dispatcher.BeginInvoke(() =>
            {
                if (session == Active) SelectSession(null);
            });
            var size = Viewport();
            client.Configure(session.Host.Address, user, password, size, session.AllowTls);
            client.Connect();
        }
        catch (RdpCompatibilityException)
        {
            Finish(session, "Compatibilidad TLS no disponible", "Modo TLS no disponible",
                "El cliente de Windows no admite limitar la conexión a CredSSP y TLS. No se inició la sesión. Usa un cliente compatible o revisa el modo normal.");
        }
        catch (Exception ex) when (IsClientFailure(ex))
        {
            Finish(session,
                $"Windows no pudo iniciar Escritorio remoto · 0x{ex.HResult:X8}",
                $"Error (0x{ex.HResult:X8})", "Revisa el cliente RDP de Windows y la configuración del destino.");
        }
    }

    private void SessionTabs_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (SessionTabs.SelectedItem is Session { IsConnected: true } chosen && chosen != Active)
            SelectSession(chosen);
    }

    private void SelectSession(Session? sessionToShow)
    {
        Active = sessionToShow;
        SessionTabs.SelectedItem = Active is { IsConnected: true } ? Active : null;
        if (SessionTabs.SelectedItem != null) SessionTabs.ScrollIntoView(SessionTabs.SelectedItem);
        if (Active is { } active)
        {
            WorkspaceVisibility = Visibility.Hidden;
            DesktopPanel.Visibility = Visibility.Visible;
            TargetText.Text = active.Label;
            UpdateStatus(active);
        }
        foreach (var session in _sessions)
            if (session.Surface is { } surface)
                surface.Visibility = session == Active ? Visibility.Visible : Visibility.Hidden;
        if (Active is null)
        {
            DesktopPanel.Visibility = Visibility.Collapsed;
            WorkspaceVisibility = Visibility.Visible;
        }
        ScheduleResize();
    }

    private void Minimize_Click(object sender, RoutedEventArgs e)
    {
        SelectSession(null);
        if (_connected.Count > 0) SessionTabs.Focus();
    }

    private void Disconnect_Click(object sender, RoutedEventArgs e)
    {
        if (Active is not { } session) return;
        Finish(session, "Sesión desconectada.", "Desconectado por el operador");
        SelectSession(null);
        _sessions.Remove(session);
        if (_sessions.Count == 0) SessionStrip.Visibility = Visibility.Collapsed;
    }

    internal void CloseAll()
    {
        _resizeTimer.Stop();
        foreach (var session in _sessions)
            Finish(session, "Sesión desconectada.", "Aplicación cerrada");
        SelectSession(null);
        _sessions.Clear();
        SessionStrip.Visibility = Visibility.Collapsed;
    }

    private void Finish(Session session, string status, string result, string? detail = null)
    {
        if (session.Ended) return;
        session.Ended = true;
        SetConnectionState(session, false, status);
        session.Detail = detail;
        var client = session.Client;
        var surface = session.Surface;
        session.Client = null;
        session.Surface = null;
        if (client is not null)
        {
            try { client.Disconnect(); }
            catch (Exception ex) when (IsClientFailure(ex)) { }
        }
        if (surface is not null)
        {
            NativeSurfaces.Children.Remove(surface);
            try { surface.Dispose(); }
            catch (Exception ex) when (IsClientFailure(ex)) { }
        }
        else client?.Dispose();
        Record(session, result);
        UpdateStatus(session);
    }

    private void SetConnectionState(Session session, bool connected, string status)
    {
        bool changed = session.IsConnected != connected;
        session.Status = status;
        session.IsConnected = connected;
        if (changed)
        {
            if (connected) _connected.Add(session);
            else _connected.Remove(session);
            SessionStrip.Visibility = _connected.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
            if (Active == session && connected) SelectSession(session);
            SetValue(ConnectedAddressesKey, _sessions.Where(item => item.IsConnected)
                .Select(item => item.Host.Address).ToHashSet(StringComparer.OrdinalIgnoreCase));
        }
        ScheduleResize();
    }

    private void UpdateStatus(Session session)
    {
        if (session != Active) return;
        SessionStatus.Text = "RDP · " + session.Status;
        SessionStatus.SetResourceReference(TextBlock.ForegroundProperty,
            session.IsConnected ? "ConsoleConnectedText" : session.Detail != null ? "ConsoleDanger" : "ConsoleMuted");
        DisconnectButton.ToolTip = session.Ended ? "Cierra el diagnóstico sin afectar las otras sesiones."
            : "Desconecta solo la sesión seleccionada.";
        DisconnectDetails.Text = session.Detail ?? "";
        DisconnectNotice.Visibility = session.Detail is null ? Visibility.Collapsed : Visibility.Visible;
        DisconnectButton.Content = session.Ended ? "Cerrar diagnóstico" : "Desconectar";
    }

    private static void Record(Session session, string result)
    {
        try
        {
            string directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "FLIRServiceManager", "rdp-audit");
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, $"{Guid.NewGuid():N}.json"),
                JsonSerializer.Serialize(new { Destino = session.Host.Address, Hora = DateTimeOffset.Now, Resultado = session.AllowTls ? result + " · NLA opcional autorizada" : result }));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            session.Status += " · No se pudo guardar el registro local.";
        }
    }

    private void ViewportChanged(object sender, SizeChangedEventArgs e) => ScheduleResize();

    internal void ScheduleResize()
    {
        _resizeTimer?.Stop();
        if (Active is { IsConnected: true }) _resizeTimer?.Start();
    }

    private RemoteDesktopSize Viewport()
    {
        var dpi = VisualTreeHelper.GetDpi(NativeSurfaces);
        return RemoteDesktopSize.FromViewport(NativeSurfaces.ActualWidth, NativeSurfaces.ActualHeight, dpi.DpiScaleX, dpi.DpiScaleY);
    }

    private void ResizeDesktop(object? sender, EventArgs e)
    {
        _resizeTimer.Stop();
        if (Active is not { IsConnected: true, Client: { } client } session || !DesktopPanel.IsVisible ||
            Window.GetWindow(this)?.WindowState == WindowState.Minimized) return;
        var size = Viewport();
        if (session.LastSize == size) return;
        session.LastSize = size;
        try { client.ResizeDesktop(size); }
        catch (COMException) { /* SmartSizing remains active when the server cannot resize the desktop. */ }
    }

    private static bool IsClientFailure(Exception error) => error is
        COMException or InvalidOperationException or InvalidCastException or Win32Exception;

    private sealed class Session(ManagedHost host) : INotifyPropertyChanged
    {
        private bool _isConnected;
        public event PropertyChangedEventHandler? PropertyChanged;
        internal ManagedHost Host { get; } = host;
        internal bool AllowTls { get; init; }
        public string Label => $"{Host.Name} · {Host.Address}";
        public bool IsConnected
        {
            get => _isConnected;
            set
            {
                if (_isConnected == value) return;
                _isConnected = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsConnected)));
            }
        }
        internal string Status { get; set; } = "Conectando…";
        internal string? Detail { get; set; }
        internal WindowsFormsHost? Surface { get; set; }
        internal RemoteDesktopClient? Client { get; set; }
        internal bool LoggedIn { get; set; }
        internal bool Ended { get; set; }
        internal RemoteDesktopSize? LastSize { get; set; }
    }
}
