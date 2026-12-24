namespace FLIRServiceManager.Models;

internal sealed record ServiceSnapshot(IReadOnlyList<ServiceRecord> Services, DateTime ReadAt);
