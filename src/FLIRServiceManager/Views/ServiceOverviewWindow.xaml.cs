using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using FLIRServiceManager.Infrastructure;
using FLIRServiceManager.Models;

namespace FLIRServiceManager.Views;

public partial class ServiceOverviewWindow : Window
{
    private readonly IReadOnlyList<ManagedHost> _hosts;
    private readonly Dictionary<Guid, ServiceSnapshot> _snapshots;
    private readonly HashSet<Guid> _failedReads;
    private readonly Action _saveInventory;
    private readonly PowerShellServiceQuery _query = new();
    private IReadOnlyList<ManagedHost> _filtered = [];
    private bool _updating;
    private bool _busy;
    private CancellationTokenSource? _read;

    internal ServiceOverviewWindow(IReadOnlyList<ManagedHost> hosts, Dictionary<Guid, ServiceSnapshot> snapshots,
        HashSet<Guid> failedReads, Action saveInventory)
    {
        _hosts = hosts;
        _snapshots = snapshots;
        _failedReads = failedReads;
        _saveInventory = saveInventory;
        InitializeComponent();
        WindowLayout.FitInitialSize(this);
        LoadGroups();
    }

    private void LoadGroups()
    {
        var selected = GroupFilter.SelectedItem as string;
        _updating = true;
        var groups = _hosts.Select(h => h.Group).Where(g => !string.IsNullOrWhiteSpace(g))
            .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(g => g).ToArray();
        GroupFilter.ItemsSource = new[] { "Todos los grupos" }.Concat(groups).ToArray();
        GroupFilter.SelectedIndex = Array.FindIndex(groups, g => string.Equals(g, selected, StringComparison.OrdinalIgnoreCase)) + 1;
        _updating = false;
        UpdateHosts();
    }

    private static bool Matches(string value, string term) => value.Contains(term, StringComparison.OrdinalIgnoreCase);

    private void FilterChanged(object sender, RoutedEventArgs e)
    {
        if (!_updating && HostList is not null && GroupFilter is not null && ServiceFilter is not null && Rows is not null)
        {
            if (sender == ServiceFilter || sender == RunningOnly) ShowRows();
            else UpdateHosts();
        }
    }

    private void UpdateHosts()
    {
        string term = HostFilter.Text.Trim();
        string group = GroupFilter.SelectedIndex > 0 ? (string)GroupFilter.SelectedItem : "";
        var selected = HostList.SelectedItems.Cast<ManagedHost>().ToArray();
        _filtered = _hosts.Where(h => (group.Length == 0 || string.Equals(h.Group, group, StringComparison.OrdinalIgnoreCase)) &&
            (Matches(h.Name, term) || Matches(h.Address, term) || Matches(h.Municipality, term))).ToArray();
        _updating = true;
        HostList.ItemsSource = _filtered;
        foreach (var host in selected.Where(_filtered.Contains)) HostList.SelectedItems.Add(host);
        _updating = false;
        ShowRows();
    }

    private void HostSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_updating && Rows is not null) ShowRows();
    }

    private ManagedHost[] Scope() => HostList.SelectedItems.Count == 0
        ? _filtered.ToArray()
        : HostList.SelectedItems.Cast<ManagedHost>().ToArray();

    private void ShowRows()
    {
        var hosts = Scope();
        var term = ServiceFilter.Text.Trim();
        int observed = hosts.Count(h => _snapshots.ContainsKey(h.Id));
        var rows = hosts.Where(h => _snapshots.ContainsKey(h.Id)).SelectMany(h =>
        {
            var snapshot = _snapshots[h.Id];
            return snapshot.Services.Where(s => (RunningOnly.IsChecked != true ||
                s.State.Equals("Running", StringComparison.OrdinalIgnoreCase)) &&
                (Matches(s.Name, term) || Matches(s.DisplayName, term)))
                .Select(s => new OverviewRow(h.Name, h.Address, h.Group, h.Municipality, s, snapshot.ReadAt, _failedReads.Contains(h.Id)));
        }).ToArray();
        Rows.ItemsSource = rows;
        Summary.Text = $"{rows.Length} servicios visibles · {observed}/{hosts.Length} equipos con lectura";
    }

    private void AssignGroup_Click(object sender, RoutedEventArgs e)
    {
        if (_busy) return;
        var hosts = HostList.SelectedItems.Cast<ManagedHost>().ToArray();
        if (hosts.Length == 0) { Summary.Text = "Selecciona los equipos que deseas agrupar."; return; }
        string group = GroupName.Text.Trim();
        if (group.Length == 0) { Summary.Text = "Escribe el nombre del grupo."; return; }
        var previous = hosts.Select(h => h.Group).ToArray();
        foreach (var host in hosts) host.Group = group;
        try { _saveInventory(); }
        catch (Exception)
        {
            for (int i = 0; i < hosts.Length; i++) hosts[i].Group = previous[i];
            Summary.Text = "No se pudo guardar el grupo en el inventario.";
            return;
        }
        LoadGroups();
        GroupFilter.SelectedIndex = Array.FindIndex(((IEnumerable<string>)GroupFilter.ItemsSource).Skip(1).ToArray(),
            g => string.Equals(g, group, StringComparison.OrdinalIgnoreCase)) + 1;
    }

    private async void Refresh_Click(object sender, RoutedEventArgs e)
    {
        if (_busy) return;
        var hosts = Scope();
        if (hosts.Length == 0) return;
        using var read = new CancellationTokenSource();
        _read = read;
        _busy = true;
        ((Button)sender).IsEnabled = false;
        var failures = new List<string>();
        try
        {
            for (int i = 0; i < hosts.Length; i++)
            {
                var host = hosts[i];
                Summary.Text = $"Consultando {host.Name} · {i + 1}/{hosts.Length}";
                try
                {
                    var credential = !host.IsLocal && host.CredentialProfile is { Length: > 0 } profile
                        ? CredentialVault.Read(profile) : default;
                    var services = await _query.GetServicesAsync(host, credential.User, credential.Password,
                        TimeSpan.FromSeconds(30), new Progress<WinRmTlsResult>(), read.Token);
                    if (read.IsCancellationRequested) return;
                    _snapshots[host.Id] = new ServiceSnapshot(services, DateTime.Now);
                    _failedReads.Remove(host.Id);
                }
                catch (OperationCanceledException) when (read.IsCancellationRequested) { return; }
                catch (Exception)
                {
                    _failedReads.Add(host.Id);
                    failures.Add(host.Name);
                }
            }
            ShowRows();
            if (failures.Count > 0)
                Summary.Text += $" · No se actualizaron {failures.Count}: {string.Join(", ", failures)}. Revisa su conexión o perfil en Propiedades del equipo.";
        }
        finally
        {
            _read = null;
            _busy = false;
            ((Button)sender).IsEnabled = true;
        }
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        _read?.Cancel();
        base.OnClosing(e);
    }

    public sealed record OverviewRow(string Host, string Address, string Group, string Municipality,
        ServiceRecord Service, DateTime ReadAt, bool Previous);
}
