using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using Microsoft.Win32;
using FLIRServiceManager.Infrastructure;
using FLIRServiceManager.Models;
using FLIRServiceManager.Validation;

namespace FLIRServiceManager.Views;

public partial class StartupWizardWindow : Window
{
    private readonly HostRepository _repository;
    private readonly ObservableCollection<ManagedHost> _virtualMachines = [];
    private Guid[] _savedRemoteIds = [];
    private (string Name, string Group, string Municipality, string? Profile) _initialPhysical;
    private ManagedHost? _legacyRemote;

    public LaunchMode SelectedMode { get; private set; } = LaunchMode.PhysicalServer;

    public StartupWizardWindow() : this(new HostRepository()) { }

    internal StartupWizardWindow(HostRepository repository)
    {
        _repository = repository;
        InitializeComponent();
        LightBox.IsChecked = App.LightTheme;
        WindowLayout.FitInitialSize(this, maximize: true);
        ReloadProfiles();
        VmListBox.ItemsSource = _virtualMachines;
        try
        {
            var physical = _repository.Load(LaunchMode.PhysicalServer).FirstOrDefault();
            if (physical is { IsLocal: true })
            {
                PhysicalNameBox.Text = physical.Name;
                PhysicalGroupBox.Text = physical.Group;
                PhysicalMunicipalityBox.Text = physical.Municipality;
                if (physical.CredentialProfile is { Length: > 0 } profile)
                {
                    if (!PhysicalProfileBox.Items.Contains(profile))
                        PhysicalProfileBox.ItemsSource = PhysicalProfileBox.Items.Cast<string>().Append(profile).ToArray();
                    PhysicalProfileBox.SelectedItem = profile;
                }
            }
            else if (physical is not null && !_repository.HasLegacyRemoteArchive)
                _legacyRemote = physical;
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo cargar el inventario físico. " + ex.Message,
                "Inventario físico", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        _initialPhysical = ReadPhysical();
        try
        {
            foreach (var vm in _repository.Load(LaunchMode.VirtualizedServers))
                _virtualMachines.Add(vm);
            _savedRemoteIds = _virtualMachines.Select(host => host.Id).ToArray();
            if (_legacyRemote is { } previous)
            {
                if (HostValidator.IsValidIpv4(previous.Address))
                {
                    if (_virtualMachines.All(h => !string.Equals(h.Address, previous.Address, StringComparison.OrdinalIgnoreCase)))
                        _virtualMachines.Add(previous);
                    LegacyRemoteHint.Text = "El servidor remoto del inventario anterior está disponible en esta lista.";
                }
                else
                    LegacyRemoteHint.Text = $"El destino anterior {previous.Name} ({previous.Address}) usa DNS. Regístralo con su IPv4 para consultarlo aquí.";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo cargar el inventario remoto. " + ex.Message,
                "Inventario remoto", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        UpdateVmCount();
    }

    private void Mode_Changed(object sender, RoutedEventArgs e)
    {
        if (FinishButton is null) return;
        PhysicalPanel.Visibility = PhysicalModeRadio.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        VirtualPanel.Visibility = VirtualModeRadio.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
        ModeHint.Visibility = Visibility.Collapsed;
        RemoteEdit.Visibility = VirtualPanel.Visibility;
        ModeStatus.Text = PhysicalModeRadio.IsChecked == true ? "Servidor físico · Local" : "Servidores remotos · Por grupo";
        FinishButton.IsEnabled = true;
    }

    private bool RemoteDraftChanged => !_virtualMachines.Select(host => host.Id).SequenceEqual(_savedRemoteIds);

    private bool HasPendingRemoteFields => !string.IsNullOrWhiteSpace(VmNameBox.Text) ||
        !string.IsNullOrWhiteSpace(VmIpBox.Text) || !string.IsNullOrWhiteSpace(VmGroupBox.Text) ||
        !string.IsNullOrWhiteSpace(VmMunicipalityBox.Text) || VmProfileBox.SelectedItem is string { Length: > 0 };

    private (string Name, string Group, string Municipality, string? Profile) ReadPhysical() =>
        (PhysicalNameBox.Text.Trim(), PhysicalGroupBox.Text.Trim(), PhysicalMunicipalityBox.Text.Trim(),
            PhysicalProfileBox.SelectedItem is string { Length: > 0 } profile ? profile : null);

    private void OpenSavedServers_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (_repository.Load(LaunchMode.VirtualizedServers).Count == 0)
            {
                MessageBox.Show(this, "Todavía no hay servidores guardados. Agrégalos o impórtalos y elige Guardar y continuar.", "Servidores agregados");
                return;
            }
            if ((RemoteDraftChanged || HasPendingRemoteFields || ReadPhysical() != _initialPhysical) &&
                MessageBox.Show(this, "Hay cambios sin guardar. ¿Abrir el inventario remoto guardado?",
                    "Servidores agregados", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes)
                return;
            SelectedMode = LaunchMode.VirtualizedServers;
            DialogResult = true;
        }
        catch (Exception)
        {
            MessageBox.Show(this, "No se pudo abrir el inventario remoto.", "Servidores agregados");
        }
    }

    private void DownloadTemplate_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog { FileName = "plantilla-servidores.csv", Filter = "Archivo CSV (*.csv)|*.csv", DefaultExt = ".csv" };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            RemoteInventoryCsv.Export(dialog.FileName,
                [new ManagedHost { Name = "Servidor de ejemplo", Address = "192.0.2.10", Group = "Grupo de ejemplo", Municipality = "Municipio de ejemplo" }]);
            CsvStatus.Text = "Plantilla guardada. Reemplaza la fila de ejemplo por tus servidores.";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            CsvStatus.Text = "No se pudo guardar la plantilla.";
        }
    }

    private void ImportServers_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "Archivo CSV (*.csv)|*.csv", CheckFileExists = true };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            var imported = RemoteInventoryCsv.Import(dialog.FileName, _virtualMachines);
            foreach (var host in imported) _virtualMachines.Add(host);
            UpdateVmCount();
            CsvStatus.Text = $"{imported.Count} servidores incorporados. Pulsa Guardar y continuar para guardar el inventario.";
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or System.Text.DecoderFallbackException)
        {
            CsvStatus.Text = $"No se importó ningún servidor. {ex.Message}";
        }
    }

    private void AddVm_Click(object sender, RoutedEventArgs e) => TryAddRemote();

    private bool TryAddRemote()
    {
        string name = VmNameBox.Text.Trim();
        string ip = VmIpBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(name) || !HostValidator.IsValidIpv4(ip))
        {
            MessageBox.Show(this, "Indica un nombre y una IPv4 válida para el servidor.",
                "Validación", MessageBoxButton.OK, MessageBoxImage.Information);
            return false;
        }
        if (_virtualMachines.Any(vm => string.Equals(vm.Address, ip, StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show(this, "La IP ya está registrada en este inventario.",
                "Validación", MessageBoxButton.OK, MessageBoxImage.Information);
            return false;
        }
        _virtualMachines.Add(new ManagedHost
        {
            Name = name,
            Address = ip,
            Group = VmGroupBox.Text.Trim(),
            Municipality = VmMunicipalityBox.Text.Trim(),
            CredentialProfile = VmProfileBox.SelectedItem is string { Length: > 0 } profile ? profile : null,
            IsLocal = false
        });
        VmNameBox.Clear();
        VmIpBox.Clear();
        VmGroupBox.Clear();
        VmMunicipalityBox.Clear();
        VmProfileBox.SelectedIndex = 0;
        UpdateVmCount(_virtualMachines.Last());
        return true;
    }

    private void RemoveVm_Click(object sender, RoutedEventArgs e)
    {
        if (VmListBox.SelectedItem is not ManagedHost selected) return;
        _virtualMachines.Remove(selected);
        UpdateVmCount();
    }

    private sealed record Scope(string? Group, string? Municipality, int Count)
    {
        public string Title => Group == null ? "Todos" :
            string.Join(" · ", new[] { string.IsNullOrWhiteSpace(Group) ? "Sin grupo" : Group, Municipality }
                .Where(s => !string.IsNullOrWhiteSpace(s)));
    }

    private void UpdateVmCount(ManagedHost? added = null)
    {
        var selected = GroupsList.SelectedItem as Scope;
        var groups = _virtualMachines.GroupBy(h => (h.Group, h.Municipality))
            .Select(g => new Scope(g.Key.Group, g.Key.Municipality, g.Count())).OrderBy(x => x.Title).ToList();
        GroupStats.Text = $"Grupos · {groups.Count}    Equipos · {_virtualMachines.Count}";
        groups.Insert(0, new(null, null, _virtualMachines.Count));
        GroupsList.ItemsSource = groups;
        GroupsList.SelectedItem = groups.FirstOrDefault(g => g.Group == (added?.Group ?? selected?.Group) &&
            g.Municipality == (added?.Municipality ?? selected?.Municipality)) ?? groups[0];
        if (added != null) VmListBox.SelectedItem = added;
    }

    private void Group_Changed(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (GroupsList.SelectedItem is not Scope choice) return;
        VmListBox.Items.Filter = item => choice.Group == null ||
            item is ManagedHost h && h.Group == choice.Group && h.Municipality == choice.Municipality;
        VmCountText.Text = $"{choice.Title}  ·  Equipos · {choice.Count}";
    }

    private void Finish_Click(object sender, RoutedEventArgs e)
    {
        List<ManagedHost> toSave;
        if (VirtualModeRadio.IsChecked == true)
        {
            if (HasPendingRemoteFields && !TryAddRemote()) return;
            if (_virtualMachines.Count == 0)
            {
                MessageBox.Show(this, "Agrega al menos un servidor y su IPv4.",
                    "Validación", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (!RemoteDraftChanged)
            {
                MessageBox.Show(this, "Para abrir el inventario remoto sin hacer cambios, elige Servidores agregados.",
                    "Inventario remoto", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            SelectedMode = LaunchMode.VirtualizedServers;
            toSave = _virtualMachines.ToList();
        }
        else if (PhysicalModeRadio.IsChecked == true)
        {
            var physical = ReadPhysical();
            if (physical.Name.Length == 0)
            {
                MessageBox.Show(this, "Escribe el nombre descriptivo del servidor físico.",
                    "Validación", MessageBoxButton.OK, MessageBoxImage.Information);
                PhysicalNameBox.Focus();
                return;
            }
            SelectedMode = LaunchMode.PhysicalServer;
            toSave = [new ManagedHost
            {
                Name = physical.Name,
                Address = "localhost",
                Group = physical.Group,
                Municipality = physical.Municipality,
                CredentialProfile = physical.Profile,
                IsLocal = true
            }];
        }
        else return;

        try
        {
            if (_legacyRemote is { } previous && SelectedMode == LaunchMode.PhysicalServer && HostValidator.IsValidIpv4(previous.Address))
            {
                var remote = _repository.Load(LaunchMode.VirtualizedServers).ToList();
                if (remote.All(h => !string.Equals(h.Address, previous.Address, StringComparison.OrdinalIgnoreCase)))
                    _repository.Save(LaunchMode.VirtualizedServers, remote.Append(previous));
            }
            if (_legacyRemote is not null && SelectedMode == LaunchMode.PhysicalServer) _repository.ArchiveLegacyRemote();
            _repository.Save(SelectedMode, toSave);
            if (_legacyRemote is not null && SelectedMode == LaunchMode.VirtualizedServers) _repository.ArchiveLegacyRemote();
            DialogResult = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo guardar el inventario: " + ex.Message,
                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ReloadProfiles()
    {
        try
        {
            var profiles = new[] { "" }.Concat(CredentialVault.List()).ToArray();
            foreach (var combo in new[] { PhysicalProfileBox, VmProfileBox })
            {
                var selected = combo.SelectedItem as string ?? "";
                combo.ItemsSource = profiles;
                combo.SelectedItem = profiles.Contains(selected) ? selected : "";
            }
        }
        catch (System.ComponentModel.Win32Exception)
        {
            PhysicalProfileBox.ToolTip = VmProfileBox.ToolTip = "El Administrador de credenciales no está disponible.";
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    private void ToggleTheme(object sender, RoutedEventArgs e) => App.ApplyTheme(LightBox.IsChecked == true);
}
