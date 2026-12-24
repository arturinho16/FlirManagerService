using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using FLIRServiceManager.Infrastructure;
using FLIRServiceManager.Models;
using FLIRServiceManager.Validation;
using FLIRServiceManager.Views;

namespace FLIRServiceManager;

public partial class MainWindow : Window
{
    private readonly LaunchMode _mode;
    private readonly HostRepository _repository;
    private readonly ConnectionProfileRepository _connectionProfiles;
    private readonly PowerShellServiceQuery _queryService = new();
    private readonly WinRmTlsInspector _tlsInspector = new();
    private readonly ObservableCollection<ManagedHost> _hosts = [];
    private readonly ICollectionView _visibleHosts;
    private readonly Dictionary<Guid, ServiceSnapshot> _snapshots = [];
    private readonly HashSet<Guid> _failedReads = [];
    private bool _loadingProfiles;
    private IReadOnlyList<ServiceRecord> _allServices = [];
    private DateTime? _lastServiceReadAt;
    private CancellationTokenSource? _activeQuery;
    private bool _serviceChangeInProgress;

    public MainWindow(LaunchMode mode) : this(mode, new HostRepository(), new ConnectionProfileRepository()) { }

    internal MainWindow(LaunchMode mode, HostRepository repository, ConnectionProfileRepository connectionProfiles)
    {
        _mode = mode;
        _repository = repository;
        _connectionProfiles = connectionProfiles;
        InitializeComponent();
        // Reservar el alto real, incluida la barra de desplazamiento con muchas sesiones.
        RemoteDesktops.SessionStrip.SizeChanged += (_, _) => UpdateSessionRow();
        RemoteDesktops.SessionStrip.IsVisibleChanged += (_, _) => UpdateSessionRow();
        RemoteDesktops.SessionTabs.ItemContainerGenerator.ItemsChanged += (_, _) => UpdateSessionRow();
        void UpdateSessionRow()
        {
            SessionRow.Height = new GridLength(RemoteDesktops.SessionTabs.Items.Count == 0
                ? 0 : Math.Max(44, RemoteDesktops.SessionStrip.ActualHeight + 1));
        }
        LightBox.IsChecked = App.LightTheme;
        WindowLayout.FitInitialSize(this, maximize: true);
        DpiChanged += (_, _) => RemoteDesktops.ScheduleResize();
        StateChanged += (_, _) => RemoteDesktops.ScheduleResize();
        ModeLabel.Text = mode == LaunchMode.PhysicalServer
            ? "SERVIDOR FÍSICO · Local"
            : "SERVIDORES REMOTOS";
        PhysicalHostHint.Visibility = mode == LaunchMode.PhysicalServer
            ? Visibility.Visible : Visibility.Collapsed;
        VmHostAddPanel.Visibility = mode == LaunchMode.VirtualizedServers
            ? Visibility.Visible : Visibility.Collapsed;
        RemoveVmButton.Visibility = VmHostAddPanel.Visibility;
        ExportServersButton.Visibility = VmHostAddPanel.Visibility;
        ConnectionProfilePanel.Visibility = VmHostAddPanel.Visibility;

        try
        {
            foreach (var host in _repository.Load(mode))
                _hosts.Add(host);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"No se pudo leer el inventario: {ex.Message}",
                "Inventario", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        _visibleHosts = CollectionViewSource.GetDefaultView(_hosts);
        _visibleHosts.GroupDescriptions.Add(new PropertyGroupDescription(nameof(ManagedHost.NavigationGroup)));
        HostsListBox.ItemsSource = _visibleHosts;
        RefreshProfiles();
        if (mode == LaunchMode.VirtualizedServers) LoadConnectionScopes();
        if (_hosts.Count > 0) HostsListBox.SelectedIndex = 0;
        Dashboard.OverviewRequested += Overview_Click;
        Dashboard.ModeRequested += ChangeModeButton_Click;
        Servers_Click(this, new RoutedEventArgs());
    }

    private void Dashboard_Click(object sender, RoutedEventArgs e)
    {
        if (_serviceChangeInProgress) return;
        Dashboard.Display(_hosts, _snapshots, _failedReads, false);
        Dashboard.Visibility = Visibility.Visible;
        ServicesWorkspace.Visibility = Visibility.Collapsed;
        DashboardNav.SetResourceReference(Control.BackgroundProperty, "ConsoleHover");
        ServersNav.Background = Brushes.Transparent;
    }

    private void PropertiesOpened(object sender, RoutedEventArgs e)
    {
        // En ventanas pequeñas el área de trabajo puede superar el alto disponible.
        if (!IsLoaded) return;
        Dispatcher.InvokeAsync(() =>
        {
            if (ConnectionPane.IsVisible) ConnectionPane.BringIntoView();
        }, System.Windows.Threading.DispatcherPriority.Loaded);
    }

    private void StatusLayout_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        bool compact = e.NewSize.Width < 980;
        Grid.SetColumnSpan(DestinationStatus, compact ? 2 : 1);
        Grid.SetRow(ConnectionStatus, compact ? 1 : 0);
        Grid.SetColumn(ConnectionStatus, compact ? 0 : 1);
        Grid.SetColumnSpan(ConnectionStatus, compact ? 3 : 1);
    }

    private void WorkspaceScrollChanged(object sender, ScrollChangedEventArgs e)
    {
        if (!ReferenceEquals(sender, e.OriginalSource) || WorkspaceLayout is null) return;
        var scroll = (ScrollViewer)sender;
        ResizeWorkspace(scroll.ViewportWidth, scroll.ViewportHeight);
    }

    private void ResizeWorkspace(double width, double height)
    {
        if (width <= 0 || height <= 0 || !double.IsFinite(width) || !double.IsFinite(height)) return;
        ExplorerColumn.MaxWidth = width < 1080 ? 204 : 400;
        WorkspaceLayout.Width = Math.Max(888, width);
        WorkspaceLayout.Height = Math.Max(616, height);
    }

    private void Servers_Click(object sender, RoutedEventArgs e)
    {
        Dashboard.Visibility = Visibility.Collapsed;
        ServicesWorkspace.Visibility = Visibility.Visible;
        DashboardNav.Background = Brushes.Transparent;
        ServersNav.SetResourceReference(Control.BackgroundProperty, "ConsoleHover");
    }

    private void ChangeModeButton_Click(object sender, RoutedEventArgs e)
    {
        if (_serviceChangeInProgress) return;
        if (RemoteDesktops.HasConnections && MessageBox.Show(this,
            "Al confirmar el cambio de modalidad se desconectarán las sesiones RDP. ¿Abrir el asistente?",
            "Cambiar modalidad", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes)
            return;
        var wizard = new StartupWizardWindow(_repository) { Owner = this };
        if (wizard.ShowDialog() != true) return;
        var next = new MainWindow(wizard.SelectedMode, _repository, _connectionProfiles);
        Application.Current.MainWindow = next;
        next.Show();
        Close();
    }

    private GridLength _expandedWidth = new(280);

    private void ToggleExplorer_Click(object sender, RoutedEventArgs e)
    {
        bool hide = ExplorerPane.Visibility == Visibility.Visible;
        if (hide) _expandedWidth = ExplorerColumn.Width;
        ExplorerPane.Visibility = ExplorerSplitter.Visibility = hide ? Visibility.Collapsed : Visibility.Visible;
        ExplorerColumn.MinWidth = hide ? 0 : 184;
        ExplorerColumn.Width = hide ? new GridLength(0) : _expandedWidth;
        SplitterColumn.Width = new GridLength(hide ? 0 : 4);
        ExplorerToggle.Content = hide ? "Mostrar panel" : "Ocultar panel";
    }

    private void ShowAddHost_Click(object sender, RoutedEventArgs e)
    {
        if (_mode != LaunchMode.VirtualizedServers || _serviceChangeInProgress) return;
        if (ExplorerPane.Visibility != Visibility.Visible) ToggleExplorer_Click(sender, e);
        VmHostAddPanel.IsExpanded = true;
        NewNameBox.Focus();
        NewNameBox.BringIntoView();
    }

    private void Host_Expanded(object sender, RoutedEventArgs e)
    {
        if (HostsListBox.IsEnabled && sender is Expander { DataContext: ManagedHost host })
            HostsListBox.SelectedItem = host;
    }

    private void ShowHostServices_Click(object sender, RoutedEventArgs e)
    {
        if (!HostsListBox.IsEnabled || sender is not Button { DataContext: ManagedHost host } ||
            !_visibleHosts.Contains(host)) return;
        HostsListBox.SelectedItem = host;
        Servers_Click(sender, e);
    }

    private void OpenRemoteDesktop_Click(object sender, RoutedEventArgs e)
    {
        if (_serviceChangeInProgress || _mode != LaunchMode.VirtualizedServers ||
            sender is not Button { DataContext: ManagedHost { IsLocal: false } host } ||
            !HostValidator.IsValidIpv4(host.Address) || !_hosts.Contains(host)) return;
        HostsListBox.SelectedItem = host;
        RemoteDesktops.Open(host);
    }

    private sealed record ConnectionScope(string Name, ConnectionProfile? Profile = null) { public override string ToString() => Name; }

    private Guid? CurrentConnectionProfileId => (ConnectionScopeBox.SelectedItem as ConnectionScope)?.Profile?.Id;

    private void LoadConnectionScopes(Guid? selectedId = null)
    {
        var scopes = new List<ConnectionScope> { new("Todos los servidores") };
        try
        {
            scopes.AddRange(_connectionProfiles.Load()
                .Select(profile => (Profile: profile, Count: _hosts.Count(profile.Includes)))
                .Where(entry => entry.Count >= 2)
                .Select(entry => new ConnectionScope($"{entry.Profile.Name} ({entry.Count})", entry.Profile)));
            ConnectionScopeBox.ToolTip = null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            ConnectionScopeBox.ToolTip = "No se pudieron leer los perfiles de conexión guardados.";
        }
        ConnectionScopeBox.ItemsSource = scopes;
        ConnectionScopeBox.SelectedItem = scopes.Find(scope => scope.Profile?.Id == selectedId) ?? scopes[0];
    }

    private void ConnectionScope_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (ConnectionScopeBox.SelectedItem is not ConnectionScope scope) return;
        HostSearch.Clear();
        FilterNavigation(scope.Profile, selectFirst: true);
    }

    private void HostSearch_Changed(object sender, TextChangedEventArgs e)
    {
        if (_visibleHosts is null || ConnectionScopeBox.SelectedItem is not ConnectionScope scope) return;
        FilterNavigation(scope.Profile, selectFirst: false);
    }

    private void FilterNavigation(ConnectionProfile? profile, bool selectFirst)
    {
        var current = HostsListBox.SelectedItem as ManagedHost;
        string query = HostSearch.Text.Trim();
        bool Matches(string? value) => value?.Contains(query, StringComparison.CurrentCultureIgnoreCase) == true;
        _visibleHosts.Filter = item => item is ManagedHost host && (profile == null || profile.Includes(host)) &&
            (query.Length == 0 || Matches(host.Name) || Matches(host.Address) ||
             Matches(host.NavigationGroup) || Matches(host.Municipality));
        // Una búsqueda nunca elige un nuevo destino en nombre del operador.
        if (current != null && _visibleHosts.Contains(current)) HostsListBox.SelectedItem = current;
        else HostsListBox.SelectedIndex = selectFirst && HostsListBox.Items.Count > 0 ? 0 : -1;
        ClearHostSearch.Visibility = HostSearch.Text.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        EmptyTree.Visibility = HostsListBox.Items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        GroupToggle.IsEnabled = HostsListBox.Items.Count > 0;
        GroupToggle.Content = "Contraer grupos";
    }

    private void ClearHostSearch_Click(object sender, RoutedEventArgs e)
    {
        HostSearch.Clear();
        HostSearch.Focus();
    }

    private void HostSearch_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key != System.Windows.Input.Key.Escape || HostSearch.Text.Length == 0) return;
        HostSearch.Clear();
        e.Handled = true;
    }

    private static IEnumerable<Expander> GroupExpanders(DependencyObject parent)
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is Expander { DataContext: CollectionViewGroup } group) yield return group;
            else if (child is not ListBoxItem and not DataGridRow)
                foreach (var nested in GroupExpanders(child)) yield return nested;
        }
    }

    private bool _changingGroups;

    private void GroupToggle_Click(object sender, RoutedEventArgs e)
    {
        var groups = GroupExpanders(HostsListBox).ToArray();
        bool expand = !groups.Any(group => group.IsExpanded);
        _changingGroups = true;
        try
        {
            foreach (var group in groups) group.IsExpanded = expand;
        }
        finally { _changingGroups = false; }
        GroupToggle.Content = expand ? "Contraer grupos" : "Expandir grupos";
    }

    private void GroupExpansion_Changed(object sender, RoutedEventArgs e)
    {
        if (_changingGroups || !ReferenceEquals(sender, e.OriginalSource) || GroupToggle == null) return;
        bool expanded = sender is Expander { IsExpanded: true } || GroupExpanders(HostsListBox).Any(g => g.IsExpanded);
        GroupToggle.Content = expanded ? "Contraer grupos" : "Expandir grupos";
    }

    private void ManageConnectionProfiles_Click(object sender, RoutedEventArgs e)
    {
        if (_serviceChangeInProgress) return;
        try
        {
            var currentId = CurrentConnectionProfileId;
            var window = new ConnectionProfilesWindow(_connectionProfiles, _connectionProfiles.Load(),
                _hosts.ToArray(), currentId) { Owner = this };
            window.ShowDialog();
            LoadConnectionScopes(window.SelectedProfileId ?? currentId);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            MessageBox.Show(this, "No se pudieron abrir los perfiles de conexión guardados.", "Perfiles de conexión");
        }
    }

    private void ExportServers_Click(object sender, RoutedEventArgs e)
    {
        if (_mode != LaunchMode.VirtualizedServers || _hosts.Count == 0) return;
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            FileName = "servidores-remotos.csv", Filter = "Archivo CSV (*.csv)|*.csv", DefaultExt = ".csv"
        };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            RemoteInventoryCsv.Export(dialog.FileName, _hosts);
            StatusText.Text = $"Se exportaron {_hosts.Count} servidores sin contraseñas.";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, "No se pudo exportar el inventario remoto.", "Exportar servidores");
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        CancelActiveQuery();
        PasswordBox.Clear();
        base.OnClosed(e);
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);
        if (_serviceChangeInProgress) e.Cancel = true;
        if (!e.Cancel) RemoteDesktops.CloseAll();
    }

    private void CancelActiveQuery()
    {
        var query = _activeQuery;
        _activeQuery = null;
        query?.Cancel();
    }

    private void AddHostButton_Click(object sender, RoutedEventArgs e)
    {
        if (_serviceChangeInProgress || _mode != LaunchMode.VirtualizedServers) return;
        string name = NewNameBox.Text.Trim();
        string address = NewAddressBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(name) || !HostValidator.IsValidIpv4(address))
        {
            MessageBox.Show("Especifica el nombre del servidor y una dirección IPv4 válida.", "Validación", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (_hosts.Any(h => string.Equals(h.Address, address, StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show("Este host ya está registrado.", "Inventario", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var host = new ManagedHost
        {
            Name = name,
            Address = address,
            Group = NewGroupBox.Text.Trim(),
            Municipality = NewMunicipalityBox.Text.Trim(),
            CredentialProfile = NewProfileBox.SelectedItem is string { Length: > 0 } profile ? profile : null
        };

        _hosts.Add(host);
        try { _repository.Save(_mode, _hosts); }
        catch (Exception ex)
        {
            _hosts.Remove(host);
            MessageBox.Show($"No se pudo guardar el inventario: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        NewNameBox.Clear();
        NewAddressBox.Clear();
        NewGroupBox.Clear();
        NewMunicipalityBox.Clear();
        NewProfileBox.SelectedIndex = 0;
        LoadConnectionScopes();
        HostsListBox.SelectedItem = host;
    }

    private void RemoveHostButton_Click(object sender, RoutedEventArgs e)
    {
        if (_serviceChangeInProgress || _mode != LaunchMode.VirtualizedServers ||
            HostsListBox.SelectedItem is not ManagedHost host) return;
        if (_hosts.Count == 1)
        {
            MessageBox.Show("La modalidad remota requiere al menos un servidor. Puedes cambiar la modalidad desde el asistente.",
                "Validación", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (MessageBox.Show($"¿Eliminar el host {host.Name} del inventario?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;
        int position = _hosts.IndexOf(host);
        Guid? selectedProfileId = CurrentConnectionProfileId;
        _hosts.Remove(host);
        try
        {
            _repository.Save(_mode, _hosts);
            _snapshots.Remove(host.Id);
            _failedReads.Remove(host.Id);
        }
        catch (Exception ex)
        {
            _hosts.Insert(Math.Max(0, position), host);
            MessageBox.Show($"No se pudo guardar el cambio: {ex.Message}");
        }
        LoadConnectionScopes(selectedProfileId);
        HostsListBox.SelectedIndex = 0;
    }

    private void HostsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        CancelActiveQuery();
        var host = HostsListBox.SelectedItem as ManagedHost;
        bool remote = host is { IsLocal: false };
        RefreshButton.IsEnabled = host is not null;
        RemotePanel.Visibility = remote ? Visibility.Visible : Visibility.Collapsed;
        VerifyCertificateButton.IsEnabled = remote;
        LoadingBar.Visibility = Visibility.Collapsed;
        AccessView.ScrollToTop();
        DiagnosticsView.ScrollToTop();
        TlsStatusText.Text = remote ? "TLS · Pendiente de verificación" : "TLS · Sin destino remoto";
        TlsStatusText.SetResourceReference(TextBlock.ForegroundProperty, remote ? "ConsoleWarning" : "ConsoleMuted");
        WinRmStatusText.Text = "WinRM · Pendiente de consulta";
        CertificateDetailsPanel.Visibility = Visibility.Collapsed;
        CertificateDetailsPanel.IsExpanded = false;
        CertificateDetailsText.Clear();
        var snapshot = host is not null ? _snapshots.GetValueOrDefault(host.Id) : null;
        _allServices = snapshot?.Services ?? [];
        _lastServiceReadAt = snapshot?.ReadAt;
        StatusText.ClearValue(TextBlock.ForegroundProperty);
        ServicesGrid.ItemsSource = null;
        TotalCountText.Text = "—";
        RunningCountText.Text = "—";
        StoppedCountText.Text = "—";
        UsernameBox?.Clear();
        PasswordBox?.Clear();

        if (host is not null)
        {
            SelectedHostText.Text = host.IsLocal
                ? $"Modo local · {host.Name} ({Environment.MachineName})"
                : $"Modo remoto · {host.Name} ({host.Address}) · HTTPS/5986";
            StatusText.Text = snapshot is null ? "Haz clic en 'Actualizar servicios' para obtener el estado actual."
                : $"Última lectura · {snapshot.ReadAt:dd/MM/yyyy HH:mm:ss}";
            if (snapshot is not null) ApplyFilter();
        }
        else
        {
            SelectedHostText.Text = "Selecciona un equipo";
            StatusText.Text = "Selecciona un equipo para consultar sus servicios.";
        }
        LoadSelectedProfile(remote ? host : null);
        if (IsLoaded && host is not null) Servers_Click(sender, e);
    }

    private void Overview_Click(object sender, RoutedEventArgs e)
    {
        if (_activeQuery is not null || _serviceChangeInProgress) return;
        var previousRead = _snapshots.Values.Select(s => s.ReadAt).DefaultIfEmpty().Max();
        var profile = ServicesWorkspace.IsVisible ? (ConnectionScopeBox.SelectedItem as ConnectionScope)?.Profile : null;
        var scope = profile == null ? _hosts.ToArray() : _hosts.Where(profile.Includes).ToArray();
        var window = new ServiceOverviewWindow(scope, _snapshots, _failedReads, () => _repository.Save(_mode, _hosts))
        {
            Owner = this
        };
        window.ShowDialog();
        Dashboard.Display(_hosts, _snapshots, _failedReads, _snapshots.Values.Any(s => s.ReadAt > previousRead));
        if (HostsListBox.SelectedItem is ManagedHost host && _snapshots.TryGetValue(host.Id, out var snapshot))
        {
            _allServices = snapshot.Services;
            _lastServiceReadAt = snapshot.ReadAt;
            ApplyFilter();
            StatusText.Text = $"Última lectura · {snapshot.ReadAt:dd/MM/yyyy HH:mm:ss}";
        }
    }

    private void ManageCredentials_Click(object sender, RoutedEventArgs e)
    {
        if (_activeQuery is not null) return;
        new CredentialProfilesWindow(name => _repository.Load(LaunchMode.VirtualizedServers)
            .Count(h => string.Equals(h.CredentialProfile, name, StringComparison.OrdinalIgnoreCase)))
            { Owner = this }.ShowDialog();
        RefreshProfiles();
        if (HostsListBox.SelectedItem is ManagedHost { IsLocal: false } host)
        {
            if (host.CredentialProfile != null) LoadSelectedProfile(host);
            else CredentialProfileBox.SelectedIndex = 0;
        }
    }

    private void RefreshProfiles()
    {
        _loadingProfiles = true;
        try
        {
            var names = new[] { "" }.Concat(CredentialVault.List()).ToArray();
            CredentialProfileBox.ItemsSource = names;
            NewProfileBox.ItemsSource = names;
            NewProfileBox.SelectedIndex = 0;
        }
        catch (System.ComponentModel.Win32Exception)
        {
            StatusText.Text = "No se pudo abrir el Administrador de credenciales.";
        }
        finally { _loadingProfiles = false; }
    }

    private void LoadSelectedProfile(ManagedHost? host)
    {
        _loadingProfiles = true;
        var name = host?.CredentialProfile;
        CredentialProfileBox.SelectedItem = CredentialProfileBox.Items.Cast<string>()
            .FirstOrDefault(p => string.Equals(p, name ?? "", StringComparison.OrdinalIgnoreCase));
        _loadingProfiles = false;
        UsernameBox.Clear();
        PasswordBox.Clear();
        ManualFields.Visibility = name == null ? Visibility.Visible : Visibility.Collapsed;
        ProfileHint.Text = name == null
            ? "Usa tu sesión de Windows o escribe ambos datos solo para este equipo."
            : $"Perfil asignado · {name}. Para RDP se solicita autorización por sesión.";
        if (name != null && CredentialProfileBox.SelectedIndex < 0)
            ProfileHint.Text = "Perfil no disponible. Elige otro o selecciona acceso manual.";
        WinRmStatusText.Text = host == null ? "" : "WinRM · Pendiente de consulta";
        WinRmStatusText.SetResourceReference(TextBlock.ForegroundProperty, "ConsoleMuted");
    }

    private void ProfileChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loadingProfiles || _activeQuery is not null ||
            HostsListBox.SelectedItem is not ManagedHost { IsLocal: false } host ||
            CredentialProfileBox.SelectedItem is not string profile) return;
        string? old = host.CredentialProfile;
        if (string.Equals(old ?? "", profile, StringComparison.OrdinalIgnoreCase)) return;
        var change = profile.Length == 0 ? "quitar la asociación" : $"asignar el perfil «{profile}»";
        if (MessageBox.Show(this, $"¿Quieres {change} para {host.Label} en WinRM y RDP? Se limpiarán los datos manuales. La contraseña permanece en Windows.",
                "Confirmar perfil del equipo", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes)
        {
            _loadingProfiles = true;
            CredentialProfileBox.SelectedItem = old ?? "";
            _loadingProfiles = false;
            return;
        }
        host.CredentialProfile = profile.Length == 0 ? null : profile;
        try { _repository.Save(_mode, _hosts); }
        catch (Exception)
        {
            host.CredentialProfile = old;
            UsernameBox.Clear();
            PasswordBox.Clear();
            LoadSelectedProfile(host);
            StatusText.Text = "No se pudo guardar la asociación del perfil.";
            return;
        }
        LoadSelectedProfile(host);
    }

    private async void RefreshButton_Click(object sender, RoutedEventArgs e) => await RunServiceRequestAsync();

    private void UsernameBox_TextChanged(object sender, TextChangedEventArgs e) => PasswordBox?.Clear();

    private bool CheckRemoteCredentials(ManagedHost host)
    {
        if (host.IsLocal) return true;
        if (host.CredentialProfile != null)
        {
            if (CredentialProfileBox.SelectedIndex > 0) return true;
            StatusText.Text = "Perfil no disponible. Selecciona otro perfil antes de continuar.";
            return false;
        }
        using var password = PasswordBox.SecurePassword;
        if (string.IsNullOrWhiteSpace(UsernameBox.Text) == (password.Length == 0)) return true;
        StatusText.Text = "Introduce usuario y contraseña o deja ambos campos vacíos para usar tu sesión de Windows.";
        return false;
    }

    private void ServicesGrid_LoadingRow(object sender, DataGridRowEventArgs e)
    {
        var row = e.Row;
        if (row.ContextMenu != null) return;
        var menu = new ContextMenu();
        row.ContextMenu = menu;
        menu.Opened += (_, _) =>
        {
            menu.Items.Clear();
            if (row.Item is not ServiceRecord service || !RefreshButton.IsEnabled ||
                HostsListBox.SelectedItem is not ManagedHost host || _activeQuery != null)
            {
                menu.IsOpen = false;
                return;
            }
            ServicesGrid.SelectedItem = service;
            foreach (var option in UpdateActionBox.Items.OfType<ComboBoxItem>())
            {
                if (option.Content is not string label || option.Tag is not WindowsUpdateAction action) continue;
                var item = new MenuItem { Header = label, Tag = action };
                item.Click += async (_, _) =>
                {
                    if (ReferenceEquals(host, HostsListBox.SelectedItem) &&
                        ReferenceEquals(service, ServicesGrid.SelectedItem))
                        await ConfirmUpdateActionAsync(action, label);
                };
                menu.Items.Add(item);
            }
        };
    }

    private async void ApplyUpdateAction_Click(object sender, RoutedEventArgs e)
    {
        if (UpdateActionBox.SelectedItem is ComboBoxItem { Content: string label, Tag: WindowsUpdateAction action })
            await ConfirmUpdateActionAsync(action, label);
    }

    private async Task ConfirmUpdateActionAsync(WindowsUpdateAction action, string label)
    {
        if (_activeQuery is not null || HostsListBox.SelectedItem is not ManagedHost host) return;
        if (!CheckRemoteCredentials(host)) return;

        if (!RefreshButton.IsEnabled || ServicesGrid.SelectedItem is not ServiceRecord service ||
            !_allServices.Any(s => ReferenceEquals(s, service)) || string.IsNullOrWhiteSpace(service.Name)) return;
        var target = host.IsLocal ? Environment.MachineName : $"{host.Name} ({host.Address})";
        string detail = action switch
        {
            WindowsUpdateAction.Enable or WindowsUpdateAction.EnableAndStart =>
                "\nSi el servicio está deshabilitado, el modo de inicio cambiará a Manual.",
            WindowsUpdateAction.Disable => "\nEl servicio debe estar detenido.",
            WindowsUpdateAction.StopAndDisable => "\nSolo se deshabilitará si Windows confirma que quedó detenido.",
            _ => ""
        };
        if (MessageBox.Show(this, $"{label} el servicio {service.DisplayName} ({service.Name}) en {target}.{detail}\n\n" +
            "Esta operación puede interrumpir aplicaciones que dependen del servicio. ¿Confirmas el cambio?",
            "Confirmar cambio de servicio", MessageBoxButton.YesNo, MessageBoxImage.Warning,
            MessageBoxResult.No) != MessageBoxResult.Yes) return;

        if (ReferenceEquals(host, HostsListBox.SelectedItem) && ReferenceEquals(service, ServicesGrid.SelectedItem))
            await RunServiceRequestAsync(action, label, service.Name);
    }

    private async Task RunServiceRequestAsync(WindowsUpdateAction? action = null, string? actionLabel = null, string? serviceName = null)
    {
        if (_serviceChangeInProgress || HostsListBox.SelectedItem is not ManagedHost host) return;
        if (!CheckRemoteCredentials(host) || !TryGetTimeLimit(host, out var timeLimit)) return;
        if (action.HasValue && string.IsNullOrWhiteSpace(serviceName)) return;
        Guid operationId = Guid.NewGuid();
        if (action is { } requested && !TryWriteAudit(operationId, host, serviceName!, requested, "Solicitada"))
        {
            StatusText.Text = "No se pudo guardar la solicitud en la bitácora. No se aplicó el cambio.";
            return;
        }
        CancelActiveQuery();
        using var tokenSource = new CancellationTokenSource();
        _activeQuery = tokenSource;
        _serviceChangeInProgress = action.HasValue;
        HostsListBox.IsEnabled = !action.HasValue;
        RefreshButton.IsEnabled = false;
        VerifyCertificateButton.IsEnabled = false;
        LoadingBar.Visibility = Visibility.Visible;
        StatusText.ClearValue(TextBlock.ForegroundProperty);
        StatusText.Text = action.HasValue ? $"Aplicando la operación sobre {serviceName}..." : "Consultando servicios...";
        WinRmStatusText.Text = action.HasValue ? "WinRM · Ejecutando operación" : "WinRM · Consultando";
        WinRmStatusText.SetResourceReference(TextBlock.ForegroundProperty, "ConsoleWarning");
        var tlsProgress = new Progress<WinRmTlsResult>(result =>
        {
            if (ReferenceEquals(_activeQuery, tokenSource)) ShowTlsResult(result);
        });
        try
        {
            (string User, string Password) access;
            try
            {
                access = !host.IsLocal && host.CredentialProfile is { } profile
                    ? CredentialVault.Read(profile) : (UsernameBox.Text.Trim(), PasswordBox.Password);
            }
            catch (Win32Exception)
            {
                throw new InvalidOperationException("Windows no pudo leer el perfil asignado. Revisa Credenciales.");
            }
            var services = await _queryService.GetServicesAsync(
                host, access.User, access.Password, timeLimit, tlsProgress, tokenSource.Token, action, serviceName);
            if (!ReferenceEquals(_activeQuery, tokenSource)) return;
            _allServices = services;
            var observedAt = DateTime.Now;
            _lastServiceReadAt = observedAt;
            _snapshots[host.Id] = new ServiceSnapshot(services, observedAt);
            _failedReads.Remove(host.Id);
            Dashboard.Display(_hosts, _snapshots, _failedReads, true);
            var observed = services.FirstOrDefault(s => s.Name.Equals(serviceName, StringComparison.OrdinalIgnoreCase));
            ApplyFilter();
            StatusText.Text = $"Consulta correcta · {_allServices.Count} servicios recibidos · {observedAt:dd/MM/yyyy HH:mm:ss}";
            WinRmStatusText.SetResourceReference(TextBlock.ForegroundProperty, "ConsoleConnectedText");
            WinRmStatusText.Text = host.IsLocal ? "" : $"WinRM · Consulta autenticada correctamente · {observedAt:HH:mm:ss}";
            if (action is { } applied)
            {
                var verified = observed is not null && (applied switch
                {
                    WindowsUpdateAction.EnableAndStart => observed.StartMode is ("Manual" or "Auto") && observed.State == "Running",
                    WindowsUpdateAction.Enable => observed.StartMode is "Manual" or "Auto",
                    WindowsUpdateAction.Disable or WindowsUpdateAction.StopAndDisable =>
                        observed.StartMode == "Disabled" && observed.State == "Stopped",
                    WindowsUpdateAction.Start => observed.State == "Running",
                    WindowsUpdateAction.Stop => observed.State == "Stopped",
                    _ => false
                });
                bool saved = TryWriteAudit(operationId, host, serviceName!, applied, verified ? "Verificada" : "Sin verificar", observed);
                string state = observed is null ? "Windows no devolvió el servicio" : $"{observed.State} · Inicio {observed.StartMode}";
                StatusText.Text = $"{serviceName} · {actionLabel} · {(verified ? "Cambio verificado" : "Resultado solicitado sin verificar")} · {state} · {observedAt:dd/MM/yyyy HH:mm:ss}";
                StatusText.SetResourceReference(TextBlock.ForegroundProperty, verified ? "ConsoleConnectedText" : "ConsoleWarning");
                if (!saved) StatusText.Text += " No se pudo guardar el resultado en la bitácora.";
            }
        }
        catch (OperationCanceledException) when (tokenSource.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            if (!ReferenceEquals(_activeQuery, tokenSource)) return;
            if (!action.HasValue)
            {
                _failedReads.Add(host.Id);
                Dashboard.Display(_hosts, _snapshots, _failedReads, false);
            }
            StatusText.SetResourceReference(TextBlock.ForegroundProperty, "ConsoleDanger");
            if (ex is WinRmTlsException tls)
                ShowTlsResult(tls.Result);
            WinRmStatusText.SetResourceReference(TextBlock.ForegroundProperty, "ConsoleDanger");
            WinRmStatusText.Text = ex is WinRmTlsException
                ? "WinRM · Consulta bloqueada durante la comprobación HTTPS"
                : "WinRM · Consulta fallida";
            if (action is { } failed)
            {
                bool tlsBlocked = ex is WinRmTlsException;
                string outcome = tlsBlocked ? "Bloqueada por TLS" : "Sin verificar";
                bool saved = TryWriteAudit(operationId, host, serviceName!, failed, outcome);
                StatusText.Text = $"{serviceName} · {outcome} · {ex.Message}";
                if (!tlsBlocked) StatusText.Text += " Consulta el estado antes de reintentar.";
                if (!saved) StatusText.Text += " No se pudo guardar el resultado en la bitácora.";
            }
            else
                StatusText.Text = $"No se pudieron consultar los servicios: {ex.Message}";
            if (_lastServiceReadAt is { } previousReadAt)
                StatusText.Text += $" Se muestra la última lectura correcta del {previousReadAt:dd/MM/yyyy HH:mm:ss}.";
        }
        finally
        {
            if (ReferenceEquals(_activeQuery, tokenSource))
            {
                _serviceChangeInProgress = false;
                HostsListBox.IsEnabled = true;
                _activeQuery = null;
                RefreshButton.IsEnabled = true;
                VerifyCertificateButton.IsEnabled = !host.IsLocal;
                LoadingBar.Visibility = Visibility.Collapsed;
            }
        }
    }

    private void ServiceCategory_Collapsed(object sender, RoutedEventArgs e)
    {
        if (ReferenceEquals(sender, e.OriginalSource) &&
            sender is Expander { DataContext: CollectionViewGroup group } &&
            ServicesGrid.SelectedItem is ServiceRecord selected && group.Items.Contains(selected))
            ServicesGrid.UnselectAll();
    }

    private void ServicesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var service = ((DataGrid)sender).SelectedItem as ServiceRecord;
        // La navegación por teclado tampoco debe dejar activa una fila plegada.
        if (service != null && GroupExpanders(ServicesGrid).Any(section =>
            !section.IsExpanded && section.DataContext is CollectionViewGroup group && group.Items.Contains(service)))
        {
            ServicesGrid.UnselectAll();
            return;
        }
        if (ApplyServiceButton != null) ApplyServiceButton.IsEnabled = service != null;
        UpdateServiceStatus(service);
    }

    private void UpdateServiceStatus(ServiceRecord? service)
    {
        if (SelectedServiceIndicator is null || SelectedServiceStatus is null) return;
        SelectedServiceIndicator.Fill = service?.StateBrush ?? Brushes.LightSlateGray;
        SelectedServiceStatus.Text = service is null
            ? "Selecciona un servicio para ver su estado"
            : $"{(string.IsNullOrWhiteSpace(service.DisplayName) ? service.Name : service.DisplayName)} · {service.State} · Inicio {service.StartMode}";
    }

    private static bool TryWriteAudit(Guid id, ManagedHost host, string serviceName, WindowsUpdateAction action,
        string outcome, ServiceRecord? observed = null)
    {
        try
        {
            ServiceOperationAudit.Write(id, host, serviceName, action, outcome, observed);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    private bool TryGetTimeLimit(ManagedHost host, out TimeSpan timeLimit)
    {
        int seconds = 30;
        if (!host.IsLocal && (!int.TryParse(TimeoutBox.Text, out seconds) || seconds is < 5 or > 300))
        {
            StatusText.Text = "Introduce un tiempo máximo entre 5 y 300 segundos.";
            timeLimit = default;
            return false;
        }
        timeLimit = TimeSpan.FromSeconds(seconds);
        return true;
    }

    private async void VerifyCertificateButton_Click(object sender, RoutedEventArgs e)
    {
        if (HostsListBox.SelectedItem is not ManagedHost { IsLocal: false } host ||
            !TryGetTimeLimit(host, out var timeLimit)) return;

        CancelActiveQuery();
        using var tokenSource = new CancellationTokenSource();
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(tokenSource.Token);
        deadline.CancelAfter(timeLimit);
        _activeQuery = tokenSource;
        VerifyCertificateButton.IsEnabled = false;
        RefreshButton.IsEnabled = false;
        WinRmStatusText.Text = "WinRM · Pendiente de consulta";
        WinRmStatusText.SetResourceReference(TextBlock.ForegroundProperty, "ConsoleMuted");
        TlsStatusText.Text = "TLS · Verificando...";
        TlsStatusText.SetResourceReference(TextBlock.ForegroundProperty, "ConsoleWarning");
        CertificateDetailsPanel.Visibility = Visibility.Collapsed;
        CertificateDetailsPanel.IsExpanded = false;
        CertificateDetailsText.Clear();
        try
        {
            var result = await _tlsInspector.InspectAsync(host.Address, deadline.Token);
            if (ReferenceEquals(_activeQuery, tokenSource)) ShowTlsResult(result);
        }
        catch (OperationCanceledException) when (deadline.IsCancellationRequested)
        {
            if (ReferenceEquals(_activeQuery, tokenSource))
                ShowTlsResult(new(WinRmTlsStatus.Unreachable,
                    $"Se agotó el tiempo máximo de verificación de {timeLimit.TotalSeconds:0} segundos."));
        }
        catch (Exception ex)
        {
            if (ReferenceEquals(_activeQuery, tokenSource))
                ShowTlsResult(new(WinRmTlsStatus.HandshakeFailed, $"No se pudo verificar TLS ({ex.GetType().Name})."));
        }
        finally
        {
            if (ReferenceEquals(_activeQuery, tokenSource))
            {
                _activeQuery = null;
                VerifyCertificateButton.IsEnabled = true;
                RefreshButton.IsEnabled = true;
            }
        }
    }

    private void ShowTlsResult(WinRmTlsResult result)
    {
        TlsStatusText.Text = $"TLS · {result.Message}";
        TlsStatusText.SetResourceReference(TextBlock.ForegroundProperty, result.Status switch
        {
            WinRmTlsStatus.Valid => "ConsoleConnectedText",
            WinRmTlsStatus.Unreachable => "ConsoleMuted",
            _ => "ConsoleDanger"
        });
        CertificateDetailsPanel.Visibility = result.Certificate is null ? Visibility.Collapsed : Visibility.Visible;
        if (result.Certificate is null)
        {
            CertificateDetailsPanel.IsExpanded = false;
            CertificateDetailsText.Clear();
        }
        if (result.Certificate is { } cert)
        {
            CertificateDetailsText.Text =
                $"Sujeto: {cert.Subject}\nEmisor: {cert.Issuer}\nHuella: {cert.Thumbprint}\nVence: {cert.ExpiresAt:dd/MM/yyyy HH:mm:ss zzz}";
        }
    }

    private void FilterBox_SelectionChanged(object sender, RoutedEventArgs e) => ApplyFilter();
    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

    private void ApplyFilter()
    {
        if (ServicesGrid is null || FilterBox is null || SearchBox is null) return;
        IEnumerable<ServiceRecord> results = _allServices;
        if (RunningOnlyBox?.IsChecked == true)
            results = results.Where(s => s.State.Equals("Running", StringComparison.OrdinalIgnoreCase));
        results = FilterBox.SelectedIndex switch
        {
            0 => results.Where(s => s.IsFlir || s.IsWindowsUpdate),
            1 => results.Where(s => s.IsFlir),
            2 => results.Where(s => s.IsWindowsUpdate),
            _ => results
        };

        string term = SearchBox.Text.Trim();
        if (!string.IsNullOrWhiteSpace(term))
            results = results.Where(s =>
                s.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                s.DisplayName.Contains(term, StringComparison.OrdinalIgnoreCase));

        var list = results.OrderBy(s => s.Priority).ThenBy(s => s.DisplayName).ThenBy(s => s.Name).ToList();
        var selected = (ServicesGrid.SelectedItem as ServiceRecord)?.Name;
        var view = new ListCollectionView(list);
        view.GroupDescriptions.Add(new PropertyGroupDescription(nameof(ServiceRecord.Group)));
        ServicesGrid.ItemsSource = view;
        ServicesGrid.SelectedItem = list.FirstOrDefault(s => s.Name.Equals(selected, StringComparison.OrdinalIgnoreCase));
        TotalCountText.Text = list.Count.ToString();
        RunningCountText.Text = list.Count(s => s.State.Equals("Running", StringComparison.OrdinalIgnoreCase)).ToString();
        StoppedCountText.Text = list.Count(s => s.State.Equals("Stopped", StringComparison.OrdinalIgnoreCase)).ToString();
    }
    private void ToggleTheme(object sender, RoutedEventArgs e) => App.ApplyTheme(LightBox.IsChecked == true);
}
