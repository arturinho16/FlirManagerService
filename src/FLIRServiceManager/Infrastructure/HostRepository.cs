using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FLIRServiceManager.Models;
using FLIRServiceManager.Validation;

namespace FLIRServiceManager.Infrastructure;

/// <summary>Inventarios independientes por modalidad. No contiene secretos.</summary>
public sealed class HostRepository
{
    private readonly string _dataDirectory;

    public HostRepository() : this(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "FLIRServiceManager"))
    {
    }

    internal HostRepository(string dataDirectory) => _dataDirectory = dataDirectory;

    private string FileFor(LaunchMode mode) => Path.Combine(_dataDirectory,
        mode == LaunchMode.PhysicalServer
            ? "inventory-physical.json"
            : "inventory-virtual.json");

    private string LegacyRemoteArchive => Path.Combine(_dataDirectory, "inventory-physical-remote-legacy.json");
    internal bool HasLegacyRemoteArchive => File.Exists(LegacyRemoteArchive);

    internal void ArchiveLegacyRemote()
    {
        if (!HasLegacyRemoteArchive)
            File.Copy(FileFor(LaunchMode.PhysicalServer), LegacyRemoteArchive);
    }

    public IReadOnlyList<ManagedHost> Load(LaunchMode mode)
    {
        string path = FileFor(mode);
        if (!File.Exists(path)) return [];
        var result = JsonSerializer.Deserialize<List<ManagedHost>>(File.ReadAllText(path)) ?? [];
        NormalizeAndValidate(mode, result);
        return result;
    }

    public void Save(LaunchMode mode, IEnumerable<ManagedHost> hosts)
    {
        var list = hosts.ToList();
        NormalizeAndValidate(mode, list);

        Directory.CreateDirectory(_dataDirectory);
        string target = FileFor(mode);
        string tmp = target + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(list,
            new JsonSerializerOptions { WriteIndented = true }));
        File.Move(tmp, target, overwrite: true);
    }

    private static void NormalizeAndValidate(LaunchMode mode, List<ManagedHost> list)
    {
        if (mode == LaunchMode.PhysicalServer && list.Count != 1)
            throw new InvalidOperationException("Modo físico: exactamente un servidor.");
        if (mode == LaunchMode.VirtualizedServers &&
            (list.Count < 1 || list.Any(h => h.IsLocal)))
            throw new InvalidOperationException("Modo remoto: uno o más servidores con IP.");
        if (mode == LaunchMode.VirtualizedServers &&
            list.Any(h => !HostValidator.IsValidIpv4(h.Address)))
            throw new InvalidOperationException("Todos los servidores remotos requieren IPv4 válida.");
        if (mode == LaunchMode.PhysicalServer &&
            list.Any(h => h.IsLocal ? h.Address != "localhost" : !HostValidator.IsValidAddress(h.Address)))
            throw new InvalidOperationException("La dirección del servidor físico no es válida.");
        if (list.Select(h => h.Address.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() != list.Count)
            throw new InvalidOperationException("No se permiten direcciones IP o DNS duplicadas.");
        if (list.Any(h => string.IsNullOrWhiteSpace(h.Name)))
            throw new InvalidOperationException("Cada equipo requiere un nombre descriptivo.");

        foreach (var host in list)
        {
            host.Address = host.Address.Trim();
            // Los registros antiguos sin Id deben mantener su identidad al volver a cargar el inventario.
            if (host.Id == Guid.Empty)
            {
                byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes($"FLIRServiceManager/{mode}/{host.Address.ToUpperInvariant()}"));
                host.Id = new Guid(hash.AsSpan(0, 16));
            }
        }

        if (list.Select(h => h.Id).Distinct().Count() != list.Count)
            throw new InvalidOperationException("El inventario contiene identificadores duplicados.");
    }
}
