using FLIRServiceManager.Infrastructure;
using FLIRServiceManager.Models;

const LaunchMode physical = LaunchMode.PhysicalServer;
const LaunchMode virtualized = LaunchMode.VirtualizedServers;
string directory = Path.Combine(Path.GetTempPath(), $"flir-inventory-checks-{Guid.NewGuid():N}");
try
{
    var repository = new HostRepository(directory);
    var local = new ManagedHost { Name = "Este equipo", Address = "localhost", IsLocal = true };
    var remote = new ManagedHost { Name = "Servidor de ejemplo", Address = "server.example.test" };
    Reject(() => repository.Save(physical, []), "físico vacío");
    Reject(() => repository.Save(physical, [local, remote]), "dos físicos");
    Reject(() => repository.Save(virtualized, []), "virtual vacío");
    Reject(() => repository.Save(virtualized, [local]), "VM local");
    Reject(() => repository.Save(virtualized, [Vm("192.0.2.256")]), "IPv4 inválida");
    Reject(() => repository.Save(virtualized, [Vm("192.0.2.1:5986")]), "IPv4 con puerto");
    Reject(() => repository.Save(virtualized, [Vm("192.0.2.1"), Vm(" 192.0.2.1 ")]), "duplicado con espacios");

    repository.Save(physical, [local]);
    repository.Save(virtualized, Enumerable.Range(1, 12).Select(i => Vm($" 192.0.2.{i} ")));
    var reopened = new HostRepository(directory);
    Require(reopened.Load(physical).Single().IsLocal, "conservación del físico local");
    Require(reopened.Load(virtualized).Select(vm => vm.Address)
        .SequenceEqual(Enumerable.Range(1, 12).Select(i => $"192.0.2.{i}")), "doce VM con IPv4 normalizadas");
    reopened.Save(physical, [remote]);
    Require(repository.Load(physical).Single().Address == remote.Address, "sustitución por físico remoto");
    Require(repository.Load(virtualized).Count == 12, "conservación del inventario virtual");

    string virtualPath = Path.Combine(directory, "inventory-virtual.json");
    File.WriteAllText(virtualPath, """[{"Name":"VM anterior","Address":" 192.0.2.1 "}]""");
    Require(repository.Load(virtualized).Single().Address == "192.0.2.1", "normalización de JSON existente");
    File.WriteAllText(virtualPath, """[{"Name":"VM A","Address":"192.0.2.1"},{"Name":"VM B","Address":" 192.0.2.1 "}]""");
    Reject(() => repository.Load(virtualized), "duplicado en JSON existente");
    Require(repository.Load(physical).Single().Id == remote.Id, "lectura física con inventario virtual inválido");
    Console.WriteLine("Pruebas de validación y persistencia de inventarios aprobadas.");
    string csv = Path.Combine(directory, "servidores.csv");
    var csvHost = new ManagedHost
    {
        Name = "Servidor \"norte\", principal", Address = "192.0.2.15",
        Group = "=Grupo", Municipality = "México", CredentialProfile = "Operaciones"
    };
    RemoteInventoryCsv.Export(csv, [csvHost]);
    var imported = RemoteInventoryCsv.Import(csv, []).Single();
    Require(imported.Name == csvHost.Name && imported.Address == csvHost.Address &&
        imported.Group == csvHost.Group && imported.Municipality == csvHost.Municipality &&
        imported.CredentialProfile == csvHost.CredentialProfile, "ida y vuelta CSV con comillas y acentos");
    try
    {
        RemoteInventoryCsv.Import(csv, [csvHost]);
        throw new Exception("El CSV sobreescribió una IPv4 existente.");
    }
    catch (InvalidDataException) { }
    File.WriteAllText(csv, "Nombre;IPv4;Grupo;Municipio;PerfilCredencial\nNorte;192.0.2.42;\"A;B\";México;\n");
    Require(RemoteInventoryCsv.Import(csv, []).Single().Group == "A;B", "CSV separado por punto y coma");
    Console.WriteLine("Pruebas de importación y exportación CSV aprobadas.");
    File.WriteAllText(virtualPath, """[{"Name":"Anterior A","Address":"192.0.2.1"},{"Name":"Anterior B","Address":"192.0.2.2"}]""");
    var profileRepository = new ConnectionProfileRepository(directory);
    var members = repository.Load(virtualized);
    var profile = new ConnectionProfile(Guid.NewGuid(), "Turno norte", members.Select(host => host.Id).ToArray());
    Reject(() => profileRepository.Save(profile with { HostIds = [members[0].Id] }), "grupo de un servidor");
    Reject(() => profileRepository.Save(profile with { HostIds = [members[0].Id, members[0].Id] }), "servidor repetido en grupo");
    profileRepository.Save(profile);
    Reject(() => profileRepository.Save(profile with { Id = Guid.NewGuid(), Name = " turno norte " }), "nombre de perfil duplicado");
    var restoredProfile = new ConnectionProfileRepository(directory).Load().Single();
    Require(restoredProfile.Name == profile.Name && reopened.Load(virtualized).All(restoredProfile.Includes),
        "el perfil local conserva los servidores de un inventario anterior");
    Require(!restoredProfile.Includes(Vm(members[0].Address)), "un servidor registrado de nuevo no hereda el perfil");
    profileRepository.Save(profile with { Name = "Turno noche" });
    Require(profileRepository.Load().Single().Name == "Turno noche", "editar perfil sin duplicarlo");
    profileRepository.Remove(profile.Id);
    Require(profileRepository.Load().Count == 0 && reopened.Load(virtualized).Count == 2, "eliminar perfil conserva el inventario");
    Console.WriteLine("Pruebas de validación y persistencia de perfiles de conexión aprobadas.");
    WinRmTlsChecks.Run();
}
finally
{
    if (Directory.Exists(directory))
    {
        foreach (string file in Directory.EnumerateFiles(directory))
            File.Delete(file);
        Directory.Delete(directory);
    }
}

static ManagedHost Vm(string address) => new() { Name = "VM de ejemplo", Address = address };

static void Reject(Action action, string scenario)
{
    try
    {
        action();
    }
    catch (InvalidOperationException)
    {
        return;
    }
    throw new Exception($"Se esperaba rechazar el escenario: {scenario}");
}

static void Require(bool condition, string scenario)
{
    if (!condition)
        throw new Exception($"Falló el escenario: {scenario}");
}
