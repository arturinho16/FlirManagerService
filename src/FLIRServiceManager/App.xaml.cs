using System.Windows;
using System.Windows.Media;
using FLIRServiceManager.Views;

namespace FLIRServiceManager;

public partial class App : Application
{
    internal static bool LightTheme { get; private set; }

    internal static void ApplyTheme(bool light)
    {
        LightTheme = light;
        void Token(string key, string dark, string day, Brush contrast)
        {
            Current.Resources["Console" + key] = SystemParameters.HighContrast ? contrast :
                new SolidColorBrush((Color)ColorConverter.ConvertFromString(light ? day : dark));
        }

        Token("Background", "#0F1418", "#F4F6F8", SystemColors.WindowBrush);
        Token("Explorer", "#11181D", "#F0F3F6", SystemColors.WindowBrush);
        Token("Surface", "#181D21", "#FFFFFF", SystemColors.WindowBrush);
        Token("Raised", "#252C32", "#E8EEF4", SystemColors.WindowBrush);
        Token("Line", "#414B52", "#D6DDE5", SystemColors.WindowTextBrush);
        Token("Border", "#75869C", "#64748B", SystemColors.WindowTextBrush);
        Token("Text", "#DEE3E9", "#17212D", SystemColors.WindowTextBrush);
        Token("Muted", "#BEC8D2", "#475569", SystemColors.WindowTextBrush);
        Token("Accent", "#88D1FF", "#075985", SystemColors.HighlightBrush);
        Token("OnAccent", "#00344C", "#FFFFFF", SystemColors.HighlightTextBrush);
        Token("Hover", "#203848", "#D9EEFC", SystemColors.WindowBrush);
        Token("ConnectedText", "#4ADE80", "#166534", SystemColors.WindowTextBrush);
        Token("Warning", "#FBBF24", "#854D0E", SystemColors.WindowTextBrush);
        Token("Danger", "#F87171", "#B91C1C", SystemColors.WindowTextBrush);
        Token("Unknown", "#A5B4BF", "#475569", SystemColors.WindowTextBrush);
        Token("ConnectedSurface", "#143A2E", "#DCFCE7", SystemColors.WindowBrush);
        Token("ConnectedBorder", "#4ADE80", "#166534", SystemColors.WindowTextBrush);
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ApplyTheme(false);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        var wizard = new StartupWizardWindow();
        // Mantener el selector visible mientras se construye la consola.
        MainWindow? prepared = null;
        wizard.Closing += (_, args) =>
        {
            if (!args.Cancel && wizard.DialogResult == true)
            {
                prepared = new MainWindow(wizard.SelectedMode);
                new System.Windows.Interop.WindowInteropHelper(prepared).EnsureHandle();
            }
        };
        if (wizard.ShowDialog() != true)
        {
            Shutdown();
            return;
        }

        var main = prepared ?? new MainWindow(wizard.SelectedMode);
        MainWindow = main;
        ShutdownMode = ShutdownMode.OnMainWindowClose;
        main.Show();
    }
}
