using System.Windows.Media;

namespace FLIRServiceManager.Models;

public sealed class ServiceRecord
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string StartMode { get; set; } = string.Empty;
    public string StartName { get; set; } = string.Empty;
    public int ProcessId { get; set; }
    public uint? ExitCode { get; set; }
    public uint? ServiceSpecificExitCode { get; set; }

    public bool IsFlir =>
        Name.StartsWith("DVTel", StringComparison.OrdinalIgnoreCase) ||
        Name.Contains("Latitude", StringComparison.OrdinalIgnoreCase) ||
        DisplayName.StartsWith("DVTel", StringComparison.OrdinalIgnoreCase) ||
        DisplayName.Contains("FLIR", StringComparison.OrdinalIgnoreCase) ||
        DisplayName.Contains("Latitude", StringComparison.OrdinalIgnoreCase);

    public bool IsWindowsUpdate => new[]
    {
        "wuauserv", "BITS", "UsoSvc", "WaaSMedicSvc", "DoSvc"
    }.Contains(Name, StringComparer.OrdinalIgnoreCase);

    public Brush StateBrush => State.ToLowerInvariant() switch
    {
        "running" => Brushes.MediumSeaGreen,
        "stopped" when ExitCode is > 0 and not (1062 or 1077) => Brushes.Salmon,
        "stopped" or "start pending" or "stop pending" or "continue pending" or "pause pending" => Brushes.Goldenrod,
        _ => Brushes.LightSlateGray
    };

    public string Group => IsFlir ? "FLIR" : IsWindowsUpdate ? "Windows Update" : "Otros";

    public string StopDiagnostic => !State.Equals("Stopped", StringComparison.OrdinalIgnoreCase)
        ? "—"
        : ExitCode switch
        {
            null => "Sin datos",
            0 => "Sin error registrado",
            1062 or 1077 => "Sin inicio registrado",
            1066 when ServiceSpecificExitCode is > 0 => $"Error del servicio {ServiceSpecificExitCode}",
            _ => $"Error Windows {ExitCode}"
        };

    public int Priority
    {
        get
        {
            if (MatchesName("DVTel.SafRun")) return 0;
            if (MatchesName("DVTel.Archiver.Manager")) return 1;
            if (MatchesName("DVTel.Archiver.RealTime")) return 2;
            if (MatchesName("DVTel.Archiver.Discovery")) return 3;
            if (IsFlir) return 4;
            if (MatchesName("wuauserv")) return 5;
            if (MatchesName("BITS")) return 6;
            return IsWindowsUpdate ? 7 : 8;
        }
    }

    private bool MatchesName(string name) =>
        Name.Equals(name, StringComparison.OrdinalIgnoreCase) ||
        DisplayName.Equals(name, StringComparison.OrdinalIgnoreCase);
}
