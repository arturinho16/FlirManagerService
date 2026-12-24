using System.IO;
using System.Text.Json;
using FLIRServiceManager.Models;

namespace FLIRServiceManager.Infrastructure;

internal static class ServiceOperationAudit
{
    internal static void Write(Guid operationId, ManagedHost host, string serviceName, WindowsUpdateAction action,
        string outcome, ServiceRecord? observed = null)
    {
        var directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "FLIRServiceManager", "service-audit");
        Directory.CreateDirectory(directory);
        var entry = JsonSerializer.Serialize(new
        {
            Timestamp = DateTimeOffset.Now,
            Host = host.IsLocal ? Environment.MachineName : host.Address,
            Service = serviceName,
            Operation = action.ToString(),
            Outcome = outcome,
            State = observed?.State,
            StartMode = observed?.StartMode,
            WindowsExitCode = observed?.ExitCode
        });
        File.AppendAllText(Path.Combine(directory, $"{operationId:N}.jsonl"), entry + Environment.NewLine);
    }
}
