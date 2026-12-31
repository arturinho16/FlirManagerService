using System.Windows;
using System.Windows.Controls;
using FLIRServiceManager.Models;

namespace FLIRServiceManager.Views;

public partial class OperationalDashboard : UserControl
{
    private readonly List<Sample> _history = [];
    internal event RoutedEventHandler? OverviewRequested;
    internal event RoutedEventHandler? ModeRequested;

    public OperationalDashboard() => InitializeComponent();

    private void OpenOverview(object sender, RoutedEventArgs args) => OverviewRequested?.Invoke(sender, args);
    private void OpenMode(object sender, RoutedEventArgs args) => ModeRequested?.Invoke(sender, args);

    internal void Display(IEnumerable<ManagedHost> hosts, IReadOnlyDictionary<Guid, ServiceSnapshot> snapshots,
        IReadOnlySet<Guid> failures, bool recordSample)
    {
        var inventory = hosts.ToArray();
        var readings = inventory.Where(h => snapshots.ContainsKey(h.Id))
            .Select(h => (Host: h, Snapshot: snapshots[h.Id])).ToArray();
        var services = readings.SelectMany(r => r.Snapshot.Services).Where(s => s.IsFlir).ToArray();
        int running = services.Count(s => s.State == "Running");
        int errors = services.Count(HasFailure);
        int warnings = services.Count(s => s.State != "Running" && !HasFailure(s));
        ContextText.Text = $"{inventory.Length} equipos registrados · Lecturas WinRM HTTPS y locales";
        string Observed(int amount) => readings.Length == 0 ? "—" : amount.ToString();
        Metrics.ItemsSource = new Metric[]
        {
            new("Servidores registrados", inventory.Length.ToString(), "Accent"),
            new("Con lectura correcta", readings.Count(r => !failures.Contains(r.Host.Id)).ToString(), "Connected"),
            new("Última consulta fallida", inventory.Count(h => failures.Contains(h.Id)).ToString(), "Danger"),
            new("Servicios FLIR en ejecución", Observed(running), "Connected"),
            new("Servicios FLIR por revisar", Observed(warnings), "Warning"),
            new("Servicios FLIR con errores", Observed(errors), "Danger")
        };
        if (recordSample && services.Length > 0)
        {
            _history.Add(new Sample(DateTime.Now.ToString("HH:mm"), Math.Max(2, 120.0 * running / services.Length),
                $"{running}/{services.Length} servicios FLIR observados en ejecución"));
            if (_history.Count > 12) _history.RemoveAt(0);
        }
        Samples.ItemsSource = _history.ToArray();
        Samples.Visibility = _history.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
        ChartEmpty.Visibility = _history.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        var incidents = inventory.Where(h => failures.Contains(h.Id))
            .Select(h => new Incident(h.Name, "Falló la última consulta. Selecciona el equipo y revisa el diagnóstico.", "Danger"))
            .Concat(readings.SelectMany(r => r.Snapshot.Services.Where(s => s.IsFlir && HasFailure(s))
                .Select(s => new Incident($"{r.Host.Name} · {s.DisplayName}", $"{s.StopDiagnostic} · Lectura del {r.Snapshot.ReadAt:dd/MM HH:mm:ss}", "Danger"))))
            .Take(5).ToArray();
        Incidents.ItemsSource = incidents;
        IncidentEmpty.Text = readings.Length == 0 ? "Pendiente de la primera consulta." : "Sin errores confirmados en las lecturas disponibles.";
        IncidentEmpty.Visibility = incidents.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        Recent.ItemsSource = readings.Length == 0 ? new[] { "Todavía no hay lecturas." }
            : readings.OrderByDescending(r => r.Snapshot.ReadAt).Take(8)
                .Select(r => $"{r.Host.Name} · {r.Host.Address} · {r.Snapshot.Services.Count} servicios · {r.Snapshot.ReadAt:dd/MM HH:mm:ss}{(failures.Contains(r.Host.Id) ? " · Lectura anterior" : "")}").ToArray();
    }

    private static bool HasFailure(ServiceRecord service) =>
        service.State == "Stopped" && service.ExitCode is > 0 and not (1062 or 1077);

    public sealed record Metric(string Label, string Value, string Color);
    public sealed record Sample(string Time, double Height, string Detail);
    public sealed record Incident(string Title, string Detail, string Color);
}
