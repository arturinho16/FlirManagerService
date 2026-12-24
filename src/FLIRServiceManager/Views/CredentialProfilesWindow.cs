using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using FLIRServiceManager.Infrastructure;

namespace FLIRServiceManager.Views;

internal sealed class CredentialProfilesWindow : Window
{
    private readonly ComboBox _profiles = new();
    private readonly TextBox _name = new() { MaxLength = 80 };
    private readonly TextBox _user = new() { MaxLength = 256 };
    private readonly PasswordBox _password = new() { MaxLength = 1280 };

    internal CredentialProfilesWindow(Func<string, int> countUses)
    {
        Title = "Perfiles de credenciales";
        Width = 760;
        Height = 690;
        MinWidth = 490;
        MinHeight = 315;
        WindowLayout.FitInitialSize(this);
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        SetResourceReference(FontFamilyProperty, "BodyFont");
        Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("/FLIR-Service-Manager;component/Views/ConsoleTheme.xaml", UriKind.Relative) });
        SetResourceReference(BackgroundProperty, "ConsoleBackground");
        SetResourceReference(ForegroundProperty, "ConsoleText");
        _profiles.SetResourceReference(StyleProperty, "ConsoleCombo");
        _name.SetResourceReference(StyleProperty, "ConsoleTextBox");
        _user.SetResourceReference(StyleProperty, "ConsoleTextBox");
        _password.SetResourceReference(StyleProperty, "ConsolePassword");

        var surface = new Border { Margin = new Thickness(12), Padding = new Thickness(14), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8) };
        surface.SetResourceReference(Border.BackgroundProperty, "ConsoleSurface");
        surface.SetResourceReference(Border.BorderBrushProperty, "ConsoleBorder");
        var panel = new StackPanel();
        surface.Child = panel;
        Content = new ScrollViewer { Content = surface, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        panel.Children.Add(new TextBlock { Text = "Perfiles de credenciales", FontSize = 22, FontWeight = FontWeights.SemiBold });
        var subtitle = new TextBlock { Text = "Guarda el acceso una sola vez en Windows. En Servicios, elige el perfil para cada equipo que lo necesite.", TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 12) };
        subtitle.SetResourceReference(TextBlock.ForegroundProperty, "ConsoleMuted");
        panel.Children.Add(subtitle);
        var editor = Section("Perfil guardado", "icon.users");
        StackPanel Section(string caption, string icon)
        {
            var content = new StackPanel();
            var card = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(6), Padding = new Thickness(12, 9, 12, 7),
                Margin = new Thickness(0, 0, 0, 8), Child = content
            };
            card.SetResourceReference(Border.BackgroundProperty, "ConsoleExplorer");
            card.SetResourceReference(Border.BorderBrushProperty, "ConsoleLine");
            var heading = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 6) };
            var glyph = new ContentControl { Margin = new Thickness(0, 0, 7, 0) };
            glyph.SetResourceReference(StyleProperty, "Glyph");
            glyph.SetResourceReference(ContentProperty, icon);
            glyph.SetResourceReference(ForegroundProperty, "ConsoleAccent");
            heading.Children.Add(glyph);
            heading.Children.Add(new TextBlock { Text = caption, FontWeight = FontWeights.SemiBold });
            content.Children.Add(heading);
            panel.Children.Add(card);
            return content;
        }
        var uses = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 12) };
        _profiles.Margin = new Thickness(0, 0, 0, 5);
        editor.Children.Add(_profiles);
        uses.SetResourceReference(TextBlock.ForegroundProperty, "ConsoleMuted");
        uses.Margin = new Thickness(0, 0, 0, 2);
        editor.Children.Add(uses);
        editor = Section("Cuenta de Windows", "icon.lock");
        System.Windows.Automation.AutomationProperties.SetName(_profiles, "Perfiles guardados");
        System.Windows.Automation.AutomationProperties.SetName(_name, "Nombre del perfil");
        System.Windows.Automation.AutomationProperties.SetName(_user, "Usuario");
        System.Windows.Automation.AutomationProperties.SetName(_password, "Contraseña");
        editor.Children.Add(new TextBlock { Text = "Nombre del perfil" });
        editor.Children.Add(_name);
        editor.Children.Add(new TextBlock { Text = "Usuario (DOMINIO\\usuario o HOST\\usuario)" });
        editor.Children.Add(_user);
        editor.Children.Add(new TextBlock { Text = "Contraseña" });
        editor.Children.Add(_password);
        AddButton("Nuevo perfil", "Limpia el formulario para crear otra credencial.", () =>
        {
            _profiles.SelectedIndex = -1;
            _name.Clear();
            _user.Clear();
            _password.Clear();
            _name.Focus();
        });
        AddButton("Guardar perfil", "Crea el perfil o actualiza su contraseña en todos los equipos asociados.", () =>
        {
            var name = _name.Text.Trim();
            if (_profiles.SelectedItem == null && _profiles.Items.Cast<string>().Contains(name, StringComparer.OrdinalIgnoreCase))
                throw new ArgumentException("El nombre existe. Selecciona el perfil guardado para actualizarlo.");
            if (_profiles.SelectedItem != null &&
                MessageBox.Show(this, $"¿Actualizar el perfil {name}? Equipos asociados en este inventario: {countUses(name)}.", Title, MessageBoxButton.YesNo,
                    MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            CredentialVault.Save(name, _user.Text.Trim(), _password.Password);
            _password.Clear();
            Reload(name);
            uses.Text = "Guardado en Windows. " + uses.Text;
        }, primary: true);
        var remove = AddButton("Eliminar perfil", "Solo se puede eliminar después de desvincularlo de los equipos de este inventario.", () =>
        {
            if (_profiles.SelectedItem is not string name) return;
            if (countUses(name) != 0) throw new ArgumentException("Desvincula el perfil antes de eliminarlo.");
            if (MessageBox.Show(this, $"¿Eliminar el perfil {name}?", Title, MessageBoxButton.YesNo,
                    MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            CredentialVault.Remove(name);
            _name.Clear();
            _user.Clear();
            _password.Clear();
            Reload(null);
        });
        remove.IsEnabledChanged += (_, _) =>
        {
            remove.SetResourceReference(Control.ForegroundProperty, remove.IsEnabled ? "ConsoleDanger" : "ConsoleMuted");
            remove.SetResourceReference(Control.BorderBrushProperty, remove.IsEnabled ? "ConsoleDanger" : "ConsoleBorder");
        };
        remove.IsEnabled = false;
        uses.Text = "Nuevo perfil. Elige un nombre que identifique su uso.";
        _profiles.SelectionChanged += (_, _) =>
        {
            _name.Clear();
            _user.Clear();
            _password.Clear();
            remove.IsEnabled = false;
            _name.IsReadOnly = _profiles.SelectedItem != null;
            uses.Text = "Nuevo perfil. Elige un nombre que identifique su uso.";
            if (_profiles.SelectedItem is not string name) return;
            _name.Text = name;
            uses.Text = "No se pudo verificar el uso. Eliminación bloqueada.";
            Run(() =>
            {
                _user.Text = CredentialVault.ReadUser(name);
                var count = countUses(name);
                uses.Text = $"Equipos vinculados en este inventario · {count}. Para actualizar, escribe la contraseña.";
                remove.IsEnabled = count == 0;
            });
        };
        Reload(null);

        Button AddButton(string label, string help, Action action, bool primary = false)
        {
            var row = new Grid { Margin = new Thickness(0, 8, 0, 0) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(174) });
            row.ColumnDefinitions.Add(new ColumnDefinition());
            var button = new Button { Content = label, ToolTip = help };
            button.SetResourceReference(StyleProperty, primary ? "PrimaryAction" : "ConsoleButton");
            button.Click += (_, _) => Run(action);
            row.Children.Add(button);
            var note = new TextBlock { Text = help, Margin = new Thickness(5, 0, 0, 0), TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
            note.SetResourceReference(TextBlock.ForegroundProperty, "ConsoleMuted");
            Grid.SetColumn(note, 1);
            row.Children.Add(note);
            panel.Children.Add(row);
            return button;
        }
    }

    private void Reload(string? selected) => Run(() =>
    {
        _profiles.ItemsSource = CredentialVault.List();
        _profiles.SelectedItem = selected;
    });

    private void Run(Action action)
    {
        try { action(); }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or ArgumentException)
        {
            MessageBox.Show(this, ex.Message, Title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (Exception)
        {
            MessageBox.Show(this, "No se pudo comprobar el inventario o el almacén de Windows. Revisa su disponibilidad.", Title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
