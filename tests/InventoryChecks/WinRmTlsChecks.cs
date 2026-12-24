using System.Net;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using FLIRServiceManager.Infrastructure;

internal static class WinRmTlsChecks
{
    public static void Run()
    {
        const string ip = "192.0.2.10";
        const string dns = "archiver.example.test";
        var now = DateTimeOffset.UtcNow;
        using RSA key = RSA.Create(2048);
        var request = new CertificateRequest($"CN={dns}", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        var san = new SubjectAlternativeNameBuilder();
        san.AddIpAddress(IPAddress.Parse(ip));
        san.AddDnsName(dns);
        request.CertificateExtensions.Add(san.Build());

        using var certificate = request.CreateSelfSigned(now.AddDays(-1), now.AddDays(1));
        using var expired = request.CreateSelfSigned(now.AddDays(-3), now.AddDays(-2));
        Require(WinRmTlsInspector.ValidateCertificate(ip, certificate, SslPolicyErrors.None, []),
            WinRmTlsStatus.Valid, "SAN IPv4 coincidente y cadena aceptada");
        Require(WinRmTlsInspector.ValidateCertificate(dns, certificate, SslPolicyErrors.None, []),
            WinRmTlsStatus.Valid, "SAN DNS y coincidencia confirmada por TLS");
        Require(WinRmTlsInspector.ValidateCertificate("192.0.2.11", certificate, SslPolicyErrors.None, []),
            WinRmTlsStatus.InvalidCertificate, "IPv4 distinta en SAN");
        Require(WinRmTlsInspector.ValidateCertificate("otro.example.test", certificate, SslPolicyErrors.RemoteCertificateNameMismatch, []),
            WinRmTlsStatus.InvalidCertificate, "DNS distinto según TLS");
        Require(WinRmTlsInspector.ValidateCertificate(ip, expired, SslPolicyErrors.None, []),
            WinRmTlsStatus.InvalidCertificate, "certificado vencido");
        Require(WinRmTlsInspector.ValidateCertificate(ip, certificate, SslPolicyErrors.RemoteCertificateChainErrors,
            [new X509ChainStatus { Status = X509ChainStatusFlags.UntrustedRoot }]),
            WinRmTlsStatus.InvalidCertificate, "cadena sin raíz de confianza");

        var unavailable = X509ChainStatusFlags.OfflineRevocation | X509ChainStatusFlags.RevocationStatusUnknown;
        foreach (var (address, cert, flags, expected) in new[]
        {
            (ip, certificate, unavailable, true),
            (ip, certificate, unavailable | X509ChainStatusFlags.Revoked, false),
            (ip, certificate, unavailable | X509ChainStatusFlags.PartialChain, false),
            ("192.0.2.11", certificate, unavailable, false),
            (ip, expired, unavailable, false)
        })
        {
            var result = WinRmTlsInspector.ValidateCertificate(address, cert, SslPolicyErrors.RemoteCertificateChainErrors,
                [new X509ChainStatus { Status = flags }]);
            if (result.Status != WinRmTlsStatus.InvalidCertificate || result.NeedsRevocationRefresh != expected)
                throw new InvalidOperationException("Decisión incorrecta de actualización de revocación.");
        }

        var dnsOnly = new CertificateRequest($"CN={ip}", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        var dnsSan = new SubjectAlternativeNameBuilder();
        dnsSan.AddDnsName(ip);
        dnsOnly.CertificateExtensions.Add(dnsSan.Build());
        using var wrongType = dnsOnly.CreateSelfSigned(now.AddDays(-1), now.AddDays(1));
        Require(WinRmTlsInspector.ValidateCertificate(ip, wrongType, SslPolicyErrors.None, []),
            WinRmTlsStatus.InvalidCertificate, "IP como CN o dNSName sin entrada iPAddress");
        Console.WriteLine("Pruebas locales de reglas TLS aprobadas.");
    }

    private static void Require(WinRmTlsResult result, WinRmTlsStatus expected, string scenario)
    {
        if (result.Status != expected || result.Certificate is null)
            throw new InvalidOperationException($"Falló {scenario}. Estado: {result.Status}. {result.Message}");
    }
}
