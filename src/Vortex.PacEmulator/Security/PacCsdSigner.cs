using System;
using System.Globalization;
using System.Numerics;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Vortex.PacEmulator.Models;

namespace Vortex.PacEmulator.Security;

/// <summary>
/// Firmador criptográfico CSD/PAC con RSA-2048 SHA-256 real (PKCS#1 v1.5) y certificados X.509 v3.
/// Soporta certificados configurados (.cer/.key Base64) o generación efímera RSA-2048 para entorno Sandbox.
/// </summary>
public sealed class PacCsdSigner
{
    public const string DefaultRfcProvCertif = "PAC980101XYZ";
    private const string DefaultEmisorNoCert = "30001000000500001234";
    private const string DefaultSatNoCert = "30001000000400002434";

    private sealed record CsdKeyPair(X509Certificate2 Certificate, RSA PrivateKey, string NoCertificado, string CertBase64);

    private static readonly Lazy<CsdKeyPair> DefaultSandboxEmisor = new(
        () => CreateEphemeralKeyPair("CN=CSD Emisor Sandbox Vortex, O=Vortex ERP", DefaultEmisorNoCert));

    private static readonly Lazy<CsdKeyPair> DefaultSandboxPac = new(
        () => CreateEphemeralKeyPair("CN=AC SAT PAC Sandbox Vortex, O=Vortex PAC", DefaultSatNoCert));

    private readonly CsdKeyPair _emisor;
    private readonly CsdKeyPair _pacSat;

    public PacCsdSigner(PacCsdOptions? options = null)
    {
        _emisor = ResolveOrFallback(
            options?.EmisorCerBase64,
            options?.EmisorKeyBase64,
            options?.EmisorKeyPassword,
            options?.EmisorNoCertificado,
            DefaultSandboxEmisor);

        _pacSat = ResolveOrFallback(
            options?.PacSatCerBase64,
            options?.PacSatKeyBase64,
            options?.PacSatKeyPassword,
            options?.PacSatNoCertificado,
            DefaultSandboxPac);

        RfcProvCertif = string.IsNullOrWhiteSpace(options?.RfcProvCertif)
            ? DefaultRfcProvCertif
            : options.RfcProvCertif.Trim().ToUpperInvariant();
    }

    public string EmisorNoCertificado => _emisor.NoCertificado;
    public string EmisorCertBase64 => _emisor.CertBase64;
    public string SatNoCertificado => _pacSat.NoCertificado;
    public string SatCertBase64 => _pacSat.CertBase64;
    public string RfcProvCertif { get; }

    public string SignCfd(string cadenaOriginalCfd)
    {
        byte[] data = Encoding.UTF8.GetBytes(cadenaOriginalCfd);
        byte[] signature = _emisor.PrivateKey.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        return Convert.ToBase64String(signature);
    }

    public string SignSat(string cadenaOriginalSat)
    {
        byte[] data = Encoding.UTF8.GetBytes(cadenaOriginalSat);
        byte[] signature = _pacSat.PrivateKey.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        return Convert.ToBase64String(signature);
    }

    public bool VerifySatSeal(string cadenaOriginalSat, string selloSatBase64)
    {
        if (string.IsNullOrWhiteSpace(cadenaOriginalSat) || string.IsNullOrWhiteSpace(selloSatBase64))
            return false;

        try
        {
            using var pub = _pacSat.Certificate.GetRSAPublicKey();
            if (pub == null) return false;
            byte[] sigBytes = Convert.FromBase64String(selloSatBase64.Trim());
            return pub.VerifyData(Encoding.UTF8.GetBytes(cadenaOriginalSat), sigBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        }
        catch (FormatException)
        {
            return false;
        }
        catch (CryptographicException)
        {
            return false;
        }
    }

    public static bool VerifyCfdSeal(string cadenaOriginalCfd, string selloCfdBase64, string certBase64)
    {
        if (string.IsNullOrWhiteSpace(cadenaOriginalCfd) || !TryParseCertificate(certBase64, out var cert) || cert == null)
            return false;

        using (cert)
        {
            try
            {
                using var pub = cert.GetRSAPublicKey();
                if (pub == null) return false;
                byte[] sigBytes = Convert.FromBase64String(selloCfdBase64.Trim());
                return pub.VerifyData(Encoding.UTF8.GetBytes(cadenaOriginalCfd), sigBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }
            catch (FormatException)
            {
                return false;
            }
            catch (CryptographicException)
            {
                return false;
            }
        }
    }

    public static bool IsValidRsaSignatureFormat(string? signatureBase64)
    {
        if (string.IsNullOrWhiteSpace(signatureBase64))
            return false;

        try
        {
            byte[] bytes = Convert.FromBase64String(signatureBase64.Trim());
            return bytes.Length >= 128;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    public static bool TryParseCertificate(string? certBase64, out X509Certificate2? certificate)
    {
        certificate = null;
        if (string.IsNullOrWhiteSpace(certBase64))
            return false;

        try
        {
            byte[] raw = DecodeBase64(certBase64);
#pragma warning disable SYSLIB0057
            certificate = new X509Certificate2(raw);
#pragma warning restore SYSLIB0057
            return certificate.RawData.Length > 0 && certificate.GetRSAPublicKey() != null;
        }
        catch (FormatException)
        {
            return false;
        }
        catch (CryptographicException)
        {
            return false;
        }
    }

    private static CsdKeyPair ResolveOrFallback(
        string? cerBase64,
        string? keyBase64,
        string? keyPassword,
        string? noCertificado,
        Lazy<CsdKeyPair> fallback)
    {
        if (string.IsNullOrWhiteSpace(cerBase64) || string.IsNullOrWhiteSpace(keyBase64))
            return fallback.Value;

        byte[] cerBytes = DecodeBase64(cerBase64);
        byte[] keyBytes = DecodeBase64(keyBase64);

#pragma warning disable SYSLIB0057
        var cert = new X509Certificate2(cerBytes);
#pragma warning restore SYSLIB0057

        if (cert.NotBefore.ToUniversalTime() > DateTime.UtcNow || cert.NotAfter.ToUniversalTime() <= DateTime.UtcNow)
        {
            cert.Dispose();
            throw new CryptographicException("El certificado CSD configurado no se encuentra vigente.");
        }

        var rsa = LoadPrivateKey(keyBytes, keyPassword ?? string.Empty);
        string resolvedNoCert = NormalizeNoCertificado(noCertificado, cert);
        return new CsdKeyPair(cert, rsa, resolvedNoCert, Convert.ToBase64String(cert.RawData));
    }

    private static CsdKeyPair CreateEphemeralKeyPair(string subjectDn, string noCertificado)
    {
        var rsa = RSA.Create(2048);
        var req = new CertificateRequest(subjectDn, rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        req.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.NonRepudiation, critical: true));
        var now = DateTimeOffset.UtcNow;
        var cert = req.CreateSelfSigned(now.AddMinutes(-5), now.AddYears(4));
        return new CsdKeyPair(cert, rsa, noCertificado, Convert.ToBase64String(cert.RawData));
    }

    private static RSA LoadPrivateKey(byte[] keyBytes, string password)
    {
        var rsa = RSA.Create();
        try
        {
            string text = Encoding.UTF8.GetString(keyBytes);
            if (text.Contains("ENCRYPTED PRIVATE KEY", StringComparison.Ordinal))
                rsa.ImportFromEncryptedPem(text.AsSpan(), password.AsSpan());
            else if (text.Contains("PRIVATE KEY", StringComparison.Ordinal))
                rsa.ImportFromPem(text.AsSpan());
            else if (!string.IsNullOrEmpty(password))
                rsa.ImportEncryptedPkcs8PrivateKey(password.AsSpan(), keyBytes, out _);
            else
                rsa.ImportPkcs8PrivateKey(keyBytes, out _);

            return rsa;
        }
        catch
        {
            rsa.Dispose();
            throw;
        }
    }

    private static string NormalizeNoCertificado(string? configured, X509Certificate2 cert)
    {
        if (!string.IsNullOrWhiteSpace(configured) && configured.Trim().Length == 20 && BigInteger.TryParse(configured.Trim(), out _))
            return configured.Trim();

        byte[] serialBytes = cert.GetSerialNumber();
        string digits = new BigInteger(serialBytes, isUnsigned: true, isBigEndian: false).ToString(CultureInfo.InvariantCulture);
        if (digits.Length >= 20)
            return digits[..20];
        return digits.PadLeft(20, '0');
    }

    private static byte[] DecodeBase64(string value)
    {
        string trimmed = value.Trim();
        int idx = trimmed.IndexOf("base64,", StringComparison.OrdinalIgnoreCase);
        if (idx >= 0) trimmed = trimmed[(idx + 7)..];
        return Convert.FromBase64String(trimmed);
    }
}
