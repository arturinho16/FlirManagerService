namespace FLIRServiceManager.Models;

internal sealed record ConnectionProfile(Guid Id, string Name, Guid[] HostIds)
{
    internal bool Includes(ManagedHost host) => !host.IsLocal && HostIds.Contains(host.Id);
}
