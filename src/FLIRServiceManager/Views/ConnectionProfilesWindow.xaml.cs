using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using FLIRServiceManager.Infrastructure;
using FLIRServiceManager.Models;

namespace FLIRServiceManager.Views;

public partial class ConnectionProfilesWindow : Window
{
    private readonly ConnectionProfileRepository _repository;
    internal Guid? SelectedProfileId { get; private set; }

    internal ConnectionProfilesWindow(ConnectionProfileRepository repository, IReadOnlyList<ConnectionProfile> profiles,
        IReadOnlyList<ManagedHost> hosts, Guid? selectedId)
    {
        _repository = repository;
        InitializeComponent();
        WindowLayout.FitInitialSize(this);
        Servers.ItemsSource = hosts.OrderBy(h => h.Name, StringComparer.CurrentCultureIgnoreCase).ToArray();
        SetProfiles(profiles, selectedId);
    }

    private void SetProfiles(IReadOnlyList<ConnectionProfile> profiles, Guid? selectedId)
    {
        SavedProfiles.ItemsSource = profiles;
        SavedProfiles.SelectedItem = profiles.FirstOrDefault(profile => profile.Id == selectedId);
    }

    private void SavedProfile_Changed(object sender, SelectionChangedEventArgs e)
    {
        var profile = SavedProfiles.SelectedItem as ConnectionProfile;
        ProfileName.Text = profile?.Name ?? "";
        RemoveButton.IsEnabled = profile is not null;
        Servers.UnselectAll();
        Status.Text = "";
        if (profile is null) return;

        foreach (var server in Servers.Items.Cast<ManagedHost>().Where(profile.Includes))
            Servers.SelectedItems.Add(server);
        if (Servers.SelectedItems.Count != profile.HostIds.Length)
            Status.Text = "Algunos servidores ya no están en el inventario. Revisa la selección antes de guardar.";
    }

    private void New_Click(object sender, RoutedEventArgs e)
    {
        SavedProfiles.SelectedItem = null;
        ProfileName.Clear();
        Servers.UnselectAll();
        Status.Text = "";
        ProfileName.Focus();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var current = SavedProfiles.SelectedItem as ConnectionProfile;
        var profile = new ConnectionProfile(current?.Id ?? Guid.NewGuid(), ProfileName.Text.Trim(),
            Servers.SelectedItems.Cast<ManagedHost>().Select(host => host.Id).ToArray());
        try
        {
            _repository.Save(profile);
            SelectedProfileId = profile.Id;
            SetProfiles(_repository.Load(), profile.Id);
            Status.Text = $"Perfil guardado · {profile.HostIds.Length} servidores";
        }
        catch (InvalidOperationException ex) { Status.Text = ex.Message; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            Status.Text = "No se pudo completar el guardado del perfil de conexión.";
        }
    }

    private void Remove_Click(object sender, RoutedEventArgs e)
    {
        if (SavedProfiles.SelectedItem is not ConnectionProfile profile ||
            MessageBox.Show(this, $"¿Eliminar el perfil «{profile.Name}»?", Title, MessageBoxButton.YesNo,
                MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
        try
        {
            _repository.Remove(profile.Id);
            if (SelectedProfileId == profile.Id) SelectedProfileId = null;
            SetProfiles(_repository.Load(), null);
            Status.Text = "Perfil eliminado.";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            Status.Text = "No se pudo completar la eliminación del perfil de conexión.";
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
