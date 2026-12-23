using System;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

internal sealed record ValidatedCsdBundle(
    ValidateCompanyCsdResultDto Summary,
    byte[] CerBytes,
    byte[] KeyBytes);

internal static class CsdCryptoHelper
{
    public static Result<ValidatedCsdBundle> ValidateCsdBundle(
        string rfc,
        string cerBase64,
        string keyBase64,
        string password)
    {
        if (string.IsNullOrWhiteSpace(cerBase64) || string.IsNullOrWhiteSpace(keyBase64))
            return Result<ValidatedCsdBundle>.Failure("Debe cargar los archivos .cer y .key del Certificado de Sello Digital.");

        if (string.IsNullOrWhiteSpace(password))
            return Result<ValidatedCsdBundle>.Failure("La contraseña de la llave privada (.key) es obligatoria.");

        byte[] cerBytes;
        byte[] keyBytes;
        try
        {
            cerBytes = DecodeBase64Payload(cerBase64);
            keyBytes = DecodeBase64Payload(keyBase64);
        }
        catch (FormatException)
        {
            return Result<ValidatedCsdBundle>.Failure("El formato Base64 de los archivos .cer/.key no es válido.");
        }

        if (cerBytes.Length == 0 || keyBytes.Length == 0)
            return Result<ValidatedCsdBundle>.Failure("Los archivos .cer/.key no pueden estar vacíos.");

        X509Certificate2 cert;
        try
        {
#pragma warning disable SYSLIB0057
            cert = new X509Certificate2(cerBytes);
#pragma warning restore SYSLIB0057
        }
        catch (CryptographicException ex)
        {
            return Result<ValidatedCsdBundle>.Failure($"No fue posible interpretar el certificado (.cer): {ex.Message}");
        }

        using (cert)
        {
            var validFromUtc = cert.NotBefore.ToUniversalTime();
            var validToUtc = cert.NotAfter.ToUniversalTime();
            if (validToUtc <= DateTime.UtcNow)
            {
                return Result<ValidatedCsdBundle>.Failure(
                    $"El certificado {cert.SerialNumber} expiró el {validToUtc:yyyy-MM-dd}.");
            }

            using var certPublicRsa = cert.GetRSAPublicKey();
            if (certPublicRsa == null)
            {
                return Result<ValidatedCsdBundle>.Failure("El certificado (.cer) no contiene una llave pública RSA válida.");
            }

            var privateKeyResult = LoadEncryptedPrivateKey(keyBytes, password);
            if (privateKeyResult.IsFailure)
            {
                return Result<ValidatedCsdBundle>.Failure(privateKeyResult.Error ?? "No se pudo abrir la llave privada (.key).");
            }

            using var privateRsa = privateKeyResult.Value!;
            bool keyMatches = DoModuliMatch(certPublicRsa, privateRsa);
            if (!keyMatches)
            {
                return Result<ValidatedCsdBundle>.Failure(
                    "La llave privada (.key) no corresponde criptográficamente al certificado (.cer).");
            }

            string normalizedRfc = (rfc ?? string.Empty).Trim().ToUpperInvariant();
            bool rfcMatched = string.IsNullOrEmpty(normalizedRfc) ||
                              cert.Subject.Contains(normalizedRfc, StringComparison.OrdinalIgnoreCase);

            if (!string.IsNullOrEmpty(normalizedRfc) &&
                (cert.Subject.Contains("2.5.4.45", StringComparison.OrdinalIgnoreCase) ||
                 cert.Subject.Contains("SERIALNUMBER", StringComparison.OrdinalIgnoreCase) ||
                 cert.Subject.Contains("x500UniqueIdentifier", StringComparison.OrdinalIgnoreCase)) &&
                !rfcMatched)
            {
                return Result<ValidatedCsdBundle>.Failure(
                    $"El RFC '{normalizedRfc}' no coincide con el sujeto del certificado ({cert.Subject}).");
            }

            var summary = new ValidateCompanyCsdResultDto(
                IsValid: true,
                SerialNumber: cert.SerialNumber,
                Subject: cert.Subject,
                ValidFromUtc: validFromUtc,
                ValidToUtc: validToUtc,
                KeyPairMatches: true,
                RfcMatchedInSubject: rfcMatched,
                Message: $"CSD {cert.SerialNumber} verificado criptográficamente (vigente hasta {validToUtc:yyyy-MM-dd}).");

            return Result<ValidatedCsdBundle>.Success(new ValidatedCsdBundle(summary, cerBytes, keyBytes));
        }
    }

    public static string EncryptSecret(string plaintext, string masterSecret)
    {
        byte[] key = SHA256.HashData(Encoding.UTF8.GetBytes(masterSecret));
        byte[] nonce = RandomNumberGenerator.GetBytes(12);
        byte[] plainBytes = Encoding.UTF8.GetBytes(plaintext);
        byte[] cipherBytes = new byte[plainBytes.Length];
        byte[] tag = new byte[16];

        using var aesGcm = new AesGcm(key, 16);
        aesGcm.Encrypt(nonce, plainBytes, cipherBytes, tag);

        byte[] packed = new byte[nonce.Length + tag.Length + cipherBytes.Length];
        Buffer.BlockCopy(nonce, 0, packed, 0, nonce.Length);
        Buffer.BlockCopy(tag, 0, packed, nonce.Length, tag.Length);
        Buffer.BlockCopy(cipherBytes, 0, packed, nonce.Length + tag.Length, cipherBytes.Length);

        return $"v1:aes256gcm:{Convert.ToBase64String(packed)}";
    }

    private static Result<RSA> LoadEncryptedPrivateKey(byte[] keyBytes, string password)
    {
        var rsa = RSA.Create();
        try
        {
            string asText = Encoding.UTF8.GetString(keyBytes);
            if (asText.Contains("-----BEGIN", StringComparison.Ordinal))
            {
                rsa.ImportFromEncryptedPem(asText, password);
            }
            else
            {
                rsa.ImportEncryptedPkcs8PrivateKey(password.AsSpan(), keyBytes, out _);
            }

            return Result<RSA>.Success(rsa);
        }
        catch (CryptographicException)
        {
            rsa.Dispose();
            return Result<RSA>.Failure("La contraseña del archivo .key es incorrecta o la llave PKCS#8 está dañada.");
        }
    }

    private static bool DoModuliMatch(RSA publicRsa, RSA privateRsa)
    {
        var pubParams = publicRsa.ExportParameters(false);
        var privParams = privateRsa.ExportParameters(false);
        if (pubParams.Modulus == null || privParams.Modulus == null || pubParams.Exponent == null || privParams.Exponent == null)
            return false;

        return CryptographicOperations.FixedTimeEquals(pubParams.Modulus, privParams.Modulus) &&
               CryptographicOperations.FixedTimeEquals(pubParams.Exponent, privParams.Exponent);
    }

    private static byte[] DecodeBase64Payload(string value)
    {
        string trimmed = value.Trim();
        int commaIdx = trimmed.IndexOf(',');
        if (trimmed.StartsWith("data:", StringComparison.OrdinalIgnoreCase) && commaIdx >= 0)
        {
            trimmed = trimmed[(commaIdx + 1)..];
        }
        return Convert.FromBase64String(trimmed);
    }
}
