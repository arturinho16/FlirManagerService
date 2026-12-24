using System.Net;
using System.Net.Sockets;

namespace FLIRServiceManager.Validation;

public static class HostValidator
{
    public static bool IsValidIpv4(string? value)
    {
        string address = value?.Trim() ?? "";
        var octets = address.Split('.');
        if (octets.Length != 4 || octets.Any(o => o.Length == 0 || o.Length > 3 ||
            (o.Length > 1 && o[0] == '0') || !o.All(c => c >= '0' && c <= '9') ||
            !byte.TryParse(o, out _)))
            return false;
        return IPAddress.TryParse(address, out var parsed) &&
               parsed.AddressFamily == AddressFamily.InterNetwork &&
               !IPAddress.Any.Equals(parsed) &&
               !IPAddress.Broadcast.Equals(parsed) &&
               !IPAddress.IsLoopback(parsed) &&
               parsed.GetAddressBytes()[0] < 224;
    }

    public static bool IsValidAddress(string? value)
    {
        string address = value?.Trim() ?? "";
        if (address.Length == 0 || address.Length > 253 ||
            address.Contains(' ') || address.Contains('/') || address.Contains('\\') ||
            address.Contains(':') || address.StartsWith('.') || address.EndsWith('.'))
            return false;
        if (IsValidIpv4(address)) return true;
        if (IPAddress.TryParse(address, out _)) return false; // IPv6 pendiente de validar con WinRM
        if (address.All(c => char.IsDigit(c) || c == '.')) return false;

        return Uri.CheckHostName(address) == UriHostNameType.Dns;
    }
}
