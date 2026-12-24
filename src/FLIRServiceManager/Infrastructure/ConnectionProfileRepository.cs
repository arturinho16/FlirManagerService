using System.IO;
using System.Text.Json;
using FLIRServiceManager.Models;

namespace FLIRServiceManager.Infrastructure;

internal sealed class ConnectionProfileRepository(string directory)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    internal ConnectionProfileRepository() : this(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FLIRServiceManager")) { }

    private string ProfilePath => Path.Combine(directory, "connection-profiles.json");

    internal IReadOnlyList<ConnectionProfile> Load()
    {
        if (!File.Exists(ProfilePath)) return [];
        using var file = File.Open(ProfilePath, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
        var profiles = JsonSerializer.Deserialize<List<ConnectionProfile>>(file) ?? [];
        if (profiles.Any(p => p is null || !IsValid(p)) ||
            profiles.Select(p => p.Id).Distinct().Count() != profiles.Count ||
            profiles.Select(p => p.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != profiles.Count)
            throw new InvalidDataException("El archivo de perfiles de conexión contiene entradas inválidas.");
        return profiles.OrderBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase).ToArray();
    }

    internal void Save(ConnectionProfile profile)
    {
        profile = profile with { Name = profile.Name.Trim() };
        if (!IsValid(profile))
            throw new InvalidOperationException("Escribe un nombre y selecciona dos o más servidores distintos.");

        using var writeLock = LockWrites();
        var profiles = Load();
        if (profiles.Any(p => p.Id != profile.Id && string.Equals(p.Name, profile.Name, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Ya existe un perfil con ese nombre.");
        Write(profiles.Where(p => p.Id != profile.Id).Append(profile));
    }

    internal void Remove(Guid id)
    {
        using var writeLock = LockWrites();
        Write(Load().Where(p => p.Id != id));
    }

    private static bool IsValid(ConnectionProfile profile) => profile.Id != Guid.Empty &&
        !string.IsNullOrWhiteSpace(profile.Name) && profile.Name.Length <= 80 &&
        profile.HostIds is { Length: >= 2 } && !profile.HostIds.Contains(Guid.Empty) &&
        profile.HostIds.Distinct().Count() == profile.HostIds.Length;

    private FileStream LockWrites()
    {
        Directory.CreateDirectory(directory);
        return File.Open(ProfilePath + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
    }

    private void Write(IEnumerable<ConnectionProfile> profiles)
    {
        string temporary = ProfilePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temporary, JsonSerializer.Serialize(profiles, JsonOptions));
            File.Move(temporary, ProfilePath, overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }
    }
}
