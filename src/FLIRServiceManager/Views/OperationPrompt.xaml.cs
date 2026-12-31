using System.Windows;

namespace FLIRServiceManager.Views;

public partial class OperationPrompt : Window
{
    internal MessageBoxResult Answer { get; private set; } = MessageBoxResult.Cancel;

    internal OperationPrompt(string title, string message, string action, bool askWindows = false)
    {
        InitializeComponent();
        Title = Heading.Text = title;
        Description.Text = message;
        AcceptAction.Content = action;
        AcceptAction.ToolTip = action;
        if (askWindows)
        {
            WindowsAction.Visibility = Visibility.Visible;
            CancelAction.IsDefault = false;
            WindowsAction.IsDefault = true;
        }
        Loaded += (_, _) => (askWindows ? WindowsAction : CancelAction).Focus();
    }

    private bool _hasProfile;
    private string _normalMessage = "";
    private string _compatibleMessage = "";

    internal static OperationPrompt ForDesktop(string destination, string? profile)
    {
        var hasProfile = !string.IsNullOrEmpty(profile);
        var message = $"Destino · {destination} · TCP 3389\nSe exige la identidad del servidor. CredSSP es el modo predeterminado.";
        if (hasProfile) message += $"\nPuedes autorizar el perfil «{profile}» para esta conexión.";
        var prompt = new OperationPrompt("Conectar por Escritorio remoto", message, "Usar perfil", true);
        prompt._hasProfile = hasProfile;
        prompt._normalMessage = message;
        prompt._compatibleMessage = $"Destino · {destination} · TCP 3389\nSe permite CredSSP o TLS con validación de la identidad del servidor.";
        prompt.OptionalNla.Visibility = Visibility.Visible;
        prompt.UpdateRdpActions();
        return prompt;
    }

    internal bool AllowTls => OptionalNla.IsChecked == true;

    private void UpdateRdpChoice(object sender, RoutedEventArgs e) => UpdateRdpActions();

    private void UpdateRdpActions()
    {
        Description.Text = AllowTls ? _compatibleMessage : _normalMessage;
        bool offerProfile = _hasProfile && !AllowTls;
        AcceptAction.IsEnabled = offerProfile;
        AcceptAction.Visibility = offerProfile ? Visibility.Visible : Visibility.Collapsed;
        WindowsAction.Style = (Style)FindResource(offerProfile ? "ConsoleButton" : "PrimaryAction");
        CompatibilityHint.Visibility = AllowTls ? Visibility.Visible : Visibility.Collapsed;
        WindowsAction.Content = AllowTls ? "Conectar con Windows" : "Pedir credenciales";
    }

    internal static MessageBoxResult Ask(Window? owner, string message, string title, string action, bool askWindows = false)
    {
        var prompt = new OperationPrompt(title, message, action, askWindows) { Owner = owner };
        prompt.ShowDialog();
        return prompt.Answer;
    }

    private void AskWindows(object sender, RoutedEventArgs e)
    {
        Answer = MessageBoxResult.No;
        DialogResult = true;
    }

    private void Accept(object sender, RoutedEventArgs e)
    {
        if (AllowTls) return;
        Answer = MessageBoxResult.Yes;
        DialogResult = true;
    }
}
