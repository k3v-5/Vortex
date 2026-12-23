using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Vortex.Application.Common.Fiscal;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Fiscal;

/// <summary>
/// Cargador criptográfico e.firma (FIEL) y firmador XML-DSig (RSA-SHA1 + C14N)
/// compatible con el protocolo oficial Descarga Masiva SAT v1.5 usando .NET 8 BCL puro.
/// </summary>
public sealed class SatFielXmlSigner
{
    public const string DesNamespace = "http://DescargaMasivaTerceros.gob.mx";
    public const string XmlDsigNamespace = "http://www.w3.org/2000/09/xmldsig#";
    public const string SoapEnvNamespace = "http://schemas.xmlsoap.org/soap/envelope/";
    public const string WsseNamespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd";
    public const string WsuNamespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd";

    private static readonly Regex RfcRegex = new(@"^[A-ZÑ&]{3,4}\d{6}[A-Z0-9]{3}$", RegexOptions.Compiled);

    public Result<(X509Certificate2 Certificate, RSA PrivateKey, string NormalizedRfc)> LoadFiel(SatFielCredentials credentials)
    {
        if (credentials == null)
            return Result<(X509Certificate2, RSA, string)>.Failure("Las credenciales de e.firma (FIEL) son obligatorias.", "FIEL_REQUIRED");

        string rfc = (credentials.Rfc ?? string.Empty).Trim().ToUpperInvariant();
        if (!RfcRegex.IsMatch(rfc))
            return Result<(X509Certificate2, RSA, string)>.Failure("El RFC del solicitante no cumple con el formato SAT.", "SAT_INVALID_RFC");

        if (string.IsNullOrWhiteSpace(credentials.CerBase64) || string.IsNullOrWhiteSpace(credentials.KeyBase64))
            return Result<(X509Certificate2, RSA, string)>.Failure("Debe proporcionar los archivos .cer y .key de la e.firma (FIEL).", "FIEL_FILES_REQUIRED");

        if (string.IsNullOrWhiteSpace(credentials.Password))
            return Result<(X509Certificate2, RSA, string)>.Failure("La contraseña de la llave privada (.key) es obligatoria.", "FIEL_PASSWORD_REQUIRED");

        byte[] cerBytes;
        byte[] keyBytes;
        try
        {
            cerBytes = DecodeBase64(credentials.CerBase64);
            keyBytes = DecodeBase64(credentials.KeyBase64);
        }
        catch (FormatException)
        {
            return Result<(X509Certificate2, RSA, string)>.Failure("Formato Base64 inválido en los archivos .cer o .key de la FIEL.", "FIEL_INVALID_BASE64");
        }

        X509Certificate2 cert;
        try
        {
#pragma warning disable SYSLIB0057
            cert = new X509Certificate2(cerBytes);
#pragma warning restore SYSLIB0057
        }
        catch (CryptographicException ex)
        {
            return Result<(X509Certificate2, RSA, string)>.Failure($"No fue posible leer el certificado FIEL (.cer): {ex.Message}", "FIEL_INVALID_CERT");
        }

        var nowUtc = DateTime.UtcNow;
        if (cert.NotBefore.ToUniversalTime() > nowUtc)
        {
            var validFrom = cert.NotBefore.ToUniversalTime();
            cert.Dispose();
            return Result<(X509Certificate2, RSA, string)>.Failure($"El certificado FIEL aún no es vigente (inicia el {validFrom:yyyy-MM-dd}).", "FIEL_NOT_YET_VALID");
        }

        if (cert.NotAfter.ToUniversalTime() <= nowUtc)
        {
            var expired = cert.NotAfter.ToUniversalTime();
            cert.Dispose();
            return Result<(X509Certificate2, RSA, string)>.Failure($"El certificado FIEL expiró el {expired:yyyy-MM-dd}.", "FIEL_EXPIRED");
        }

        using var pubRsa = cert.GetRSAPublicKey();
        if (pubRsa == null)
        {
            cert.Dispose();
            return Result<(X509Certificate2, RSA, string)>.Failure("El certificado FIEL no contiene una llave pública RSA válida.", "FIEL_INVALID_CERT");
        }

        if (!TryLoadPrivateKey(keyBytes, credentials.Password, out var privateRsa, out var keyError))
        {
            cert.Dispose();
            return Result<(X509Certificate2, RSA, string)>.Failure(keyError!, "FIEL_INVALID_KEY_PASSWORD");
        }

        if (!DoModuliMatch(pubRsa, privateRsa!))
        {
            privateRsa!.Dispose();
            cert.Dispose();
            return Result<(X509Certificate2, RSA, string)>.Failure("La llave privada (.key) no corresponde al certificado (.cer) de la FIEL.", "FIEL_KEY_MISMATCH");
        }

        if ((cert.Subject.Contains("2.5.4.45", StringComparison.OrdinalIgnoreCase) ||
             cert.Subject.Contains("SERIALNUMBER", StringComparison.OrdinalIgnoreCase) ||
             cert.Subject.Contains("x500UniqueIdentifier", StringComparison.OrdinalIgnoreCase)) &&
            !cert.Subject.Contains(rfc, StringComparison.OrdinalIgnoreCase))
        {
            privateRsa!.Dispose();
            cert.Dispose();
            return Result<(X509Certificate2, RSA, string)>.Failure($"El RFC '{rfc}' no coincide con el titular del certificado FIEL.", "FIEL_RFC_MISMATCH");
        }

        return Result<(X509Certificate2, RSA, string)>.Success((cert, privateRsa!, rfc));
    }

    public string BuildSignedAuthEnvelope(X509Certificate2 cert, RSA privateKey, DateTime nowUtc)
    {
        var created = nowUtc.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
        var expires = nowUtc.ToUniversalTime().AddMinutes(5).ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
        string uuidToken = $"uuid-{Guid.NewGuid():D}-1";
        string certBase64 = Convert.ToBase64String(cert.RawData);

        string canonicalTimestamp =
            $"<u:Timestamp xmlns:u=\"{WsuNamespace}\" u:Id=\"_0\">" +
            $"<u:Created>{created}</u:Created><u:Expires>{expires}</u:Expires></u:Timestamp>";

        string digest = ComputeSha1Base64(canonicalTimestamp);
        string signedInfo = BuildSignedInfo("#_0", isEnveloped: false, digest);
        string sigValue = SignRsaSha1Base64(privateKey, signedInfo);

        return
            $"<s:Envelope xmlns:s=\"{SoapEnvNamespace}\" xmlns:u=\"{WsuNamespace}\">" +
            "<s:Header>" +
            $"<o:Security s:mustUnderstand=\"1\" xmlns:o=\"{WsseNamespace}\">" +
            canonicalTimestamp +
            $"<o:BinarySecurityToken u:Id=\"{uuidToken}\" " +
            "ValueType=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509v3\" " +
            $"EncodingType=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary\">{certBase64}</o:BinarySecurityToken>" +
            $"<Signature xmlns=\"{XmlDsigNamespace}\">" +
            signedInfo.Replace($" xmlns=\"{XmlDsigNamespace}\"", string.Empty, StringComparison.Ordinal) +
            $"<SignatureValue>{sigValue}</SignatureValue>" +
            "<KeyInfo><o:SecurityTokenReference>" +
            $"<o:Reference ValueType=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509v3\" URI=\"#{uuidToken}\"></o:Reference>" +
            "</o:SecurityTokenReference></KeyInfo>" +
            "</Signature>" +
            "</o:Security>" +
            "</s:Header>" +
            $"<s:Body><Autentica xmlns=\"{DesNamespace}\"></Autentica></s:Body>" +
            "</s:Envelope>";
    }

    public string BuildSignedSolicitudEnvelope(
        X509Certificate2 cert,
        RSA privateKey,
        SatMassiveDownloadSubmitRequest request,
        string normalizedRfc)
    {
        bool hasSpecificUuid = !string.IsNullOrWhiteSpace(request.SpecificUuid);
        string operation = hasSpecificUuid
            ? "SolicitaDescargaFolio"
            : string.Equals(request.Direction, "EMITIDOS", StringComparison.OrdinalIgnoreCase)
                ? "SolicitaDescargaEmitidos"
                : "SolicitaDescargaRecibidos";

        var attrs = new SortedDictionary<string, string>(StringComparer.Ordinal);
        if (hasSpecificUuid)
        {
            attrs["Folio"] = SecurityElement.Escape(request.SpecificUuid!.Trim().ToUpperInvariant())!;
            attrs["RfcSolicitante"] = normalizedRfc;
        }
        else
        {
            attrs["EstadoComprobante"] = string.IsNullOrWhiteSpace(request.VoucherStatus) ? "Todos" : SecurityElement.Escape(request.VoucherStatus.Trim())!;
            attrs["FechaFinal"] = request.EndDateUtc.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
            attrs["FechaInicial"] = request.StartDateUtc.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
            if (string.Equals(request.Direction, "EMITIDOS", StringComparison.OrdinalIgnoreCase))
                attrs["RfcEmisor"] = normalizedRfc;
            else if (!string.IsNullOrWhiteSpace(request.CounterpartyRfc))
                attrs["RfcEmisor"] = SecurityElement.Escape(request.CounterpartyRfc.Trim().ToUpperInvariant())!;

            if (!string.Equals(request.Direction, "EMITIDOS", StringComparison.OrdinalIgnoreCase))
                attrs["RfcReceptor"] = normalizedRfc;

            attrs["RfcSolicitante"] = normalizedRfc;
            if (!string.IsNullOrWhiteSpace(request.VoucherType))
                attrs["TipoComprobante"] = SecurityElement.Escape(request.VoucherType.Trim().ToUpperInvariant())!;
            attrs["TipoSolicitud"] = NormalizeRequestType(request.RequestType);
        }

        string solicitudAttrXml = string.Join(" ", attrs.Select(kv => $"{kv.Key}=\"{kv.Value}\""));
        string innerChildren = string.Equals(request.Direction, "EMITIDOS", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(request.CounterpartyRfc) && !hasSpecificUuid
            ? $"<RfcReceptores><RfcReceptor>{SecurityElement.Escape(request.CounterpartyRfc.Trim().ToUpperInvariant())}</RfcReceptor></RfcReceptores>"
            : string.Empty;

        string canonicalBodyElement =
            $"<{operation} xmlns=\"{DesNamespace}\"><solicitud {solicitudAttrXml}>{innerChildren}</solicitud></{operation}>";

        string signedElement = WrapEnvelopedSignature(canonicalBodyElement, $"</{operation}>", cert, privateKey);
        return $"<s:Envelope xmlns:s=\"{SoapEnvNamespace}\"><s:Header></s:Header><s:Body>{signedElement}</s:Body></s:Envelope>";
    }

    public string BuildSignedVerificaEnvelope(
        X509Certificate2 cert,
        RSA privateKey,
        string satRequestId,
        string normalizedRfc)
    {
        string escapedId = SecurityElement.Escape(satRequestId.Trim())!;
        string canonicalBodyElement =
            $"<VerificaSolicitudDescarga xmlns=\"{DesNamespace}\">" +
            $"<solicitud IdSolicitud=\"{escapedId}\" RfcSolicitante=\"{normalizedRfc}\"></solicitud>" +
            "</VerificaSolicitudDescarga>";

        string signedElement = WrapEnvelopedSignature(canonicalBodyElement, "</VerificaSolicitudDescarga>", cert, privateKey);
        return $"<s:Envelope xmlns:s=\"{SoapEnvNamespace}\"><s:Header></s:Header><s:Body>{signedElement}</s:Body></s:Envelope>";
    }

    public string BuildSignedDescargaEnvelope(
        X509Certificate2 cert,
        RSA privateKey,
        string packageId,
        string normalizedRfc)
    {
        string escapedPkg = SecurityElement.Escape(packageId.Trim())!;
        string canonicalBodyElement =
            $"<PeticionDescargaMasivaTercerosEntrada xmlns=\"{DesNamespace}\">" +
            $"<peticionDescarga IdPaquete=\"{escapedPkg}\" RfcSolicitante=\"{normalizedRfc}\"></peticionDescarga>" +
            "</PeticionDescargaMasivaTercerosEntrada>";

        string signedElement = WrapEnvelopedSignature(canonicalBodyElement, "</PeticionDescargaMasivaTercerosEntrada>", cert, privateKey);
        return $"<s:Envelope xmlns:s=\"{SoapEnvNamespace}\"><s:Header></s:Header><s:Body>{signedElement}</s:Body></s:Envelope>";
    }

    public bool VerifyXmlSignature(string soapEnvelopeXml, X509Certificate2 cert)
    {
        if (string.IsNullOrWhiteSpace(soapEnvelopeXml) || cert == null)
            return false;

        using var rsa = cert.GetRSAPublicKey();
        if (rsa == null)
            return false;

        var doc = XDocument.Parse(soapEnvelopeXml, LoadOptions.PreserveWhitespace);
        XNamespace dsig = XmlDsigNamespace;
        var sigElem = doc.Descendants(dsig + "Signature").FirstOrDefault();
        var signedInfoElem = sigElem?.Element(dsig + "SignedInfo");
        var referenceElem = signedInfoElem?.Element(dsig + "Reference");
        var digestElem = referenceElem?.Element(dsig + "DigestValue");
        var sigValueElem = sigElem?.Element(dsig + "SignatureValue");
        if (sigElem == null || signedInfoElem == null || referenceElem == null || digestElem == null || sigValueElem == null)
            return false;

        string uri = referenceElem.Attribute("URI")?.Value ?? string.Empty;
        string canonicalTarget;
        if (uri == "#_0")
        {
            var ts = doc.Descendants(XName.Get("Timestamp", WsuNamespace)).FirstOrDefault();
            if (ts == null) return false;
            canonicalTarget = NormalizeC14nEmptyTags(ts.ToString(SaveOptions.DisableFormatting));
        }
        else
        {
            var operationElem = sigElem.Parent;
            if (operationElem == null) return false;
            var clone = new XElement(operationElem);
            clone.Descendants(dsig + "Signature").Remove();
            canonicalTarget = NormalizeC14nEmptyTags(clone.ToString(SaveOptions.DisableFormatting));
        }

        string expectedDigest = ComputeSha1Base64(canonicalTarget);
        if (!string.Equals(expectedDigest, digestElem.Value.Trim(), StringComparison.Ordinal))
            return false;

        string signedInfoXml = BuildSignedInfo(uri, isEnveloped: uri == string.Empty, expectedDigest);
        byte[] sigBytes = Convert.FromBase64String(sigValueElem.Value.Trim());
        return rsa.VerifyData(Encoding.UTF8.GetBytes(signedInfoXml), sigBytes, HashAlgorithmName.SHA1, RSASignaturePadding.Pkcs1);
    }

    private static string WrapEnvelopedSignature(string canonicalElement, string closingTag, X509Certificate2 cert, RSA privateKey)
    {
        string digest = ComputeSha1Base64(canonicalElement);
        string signedInfo = BuildSignedInfo(string.Empty, isEnveloped: true, digest);
        string sigValue = SignRsaSha1Base64(privateKey, signedInfo);
        string certBase64 = Convert.ToBase64String(cert.RawData);
        string decimalSerial = GetDecimalSerialNumber(cert);
        string issuer = SecurityElement.Escape(cert.Issuer) ?? string.Empty;

        string signatureXml =
            $"<Signature xmlns=\"{XmlDsigNamespace}\">" +
            signedInfo.Replace($" xmlns=\"{XmlDsigNamespace}\"", string.Empty, StringComparison.Ordinal) +
            $"<SignatureValue>{sigValue}</SignatureValue>" +
            "<KeyInfo><X509Data>" +
            $"<X509IssuerSerial><X509IssuerName>{issuer}</X509IssuerName><X509SerialNumber>{decimalSerial}</X509SerialNumber></X509IssuerSerial>" +
            $"<X509Certificate>{certBase64}</X509Certificate>" +
            "</X509Data></KeyInfo>" +
            "</Signature>";

        return canonicalElement.Replace(closingTag, signatureXml + closingTag, StringComparison.Ordinal);
    }

    private static string BuildSignedInfo(string uri, bool isEnveloped, string digestBase64)
    {
        string transform = isEnveloped
            ? "<Transforms><Transform Algorithm=\"http://www.w3.org/2000/09/xmldsig#enveloped-signature\"></Transform></Transforms>"
            : "<Transforms><Transform Algorithm=\"http://www.w3.org/2001/10/xml-exc-c14n#\"></Transform></Transforms>";

        return
            $"<SignedInfo xmlns=\"{XmlDsigNamespace}\">" +
            "<CanonicalizationMethod Algorithm=\"http://www.w3.org/2001/10/xml-exc-c14n#\"></CanonicalizationMethod>" +
            "<SignatureMethod Algorithm=\"http://www.w3.org/2000/09/xmldsig#rsa-sha1\"></SignatureMethod>" +
            $"<Reference URI=\"{uri}\">{transform}" +
            "<DigestMethod Algorithm=\"http://www.w3.org/2000/09/xmldsig#sha1\"></DigestMethod>" +
            $"<DigestValue>{digestBase64}</DigestValue></Reference></SignedInfo>";
    }

    private static string NormalizeC14nEmptyTags(string xml) =>
        Regex.Replace(xml, @"<([A-Za-z0-9:_-]+)([^>]*?)\s*/>", "<$1$2></$1>");

    private static string ComputeSha1Base64(string canonicalXml) =>
        Convert.ToBase64String(SHA1.HashData(Encoding.UTF8.GetBytes(canonicalXml)));

    private static string SignRsaSha1Base64(RSA privateKey, string signedInfoXml) =>
        Convert.ToBase64String(privateKey.SignData(Encoding.UTF8.GetBytes(signedInfoXml), HashAlgorithmName.SHA1, RSASignaturePadding.Pkcs1));

    private static string GetDecimalSerialNumber(X509Certificate2 cert)
    {
        byte[] serialBytes = cert.GetSerialNumber();
        return new BigInteger(serialBytes, isUnsigned: true, isBigEndian: false).ToString(CultureInfo.InvariantCulture);
    }

    private static string NormalizeRequestType(string? requestType) =>
        string.Equals(requestType?.Trim(), "CFDI", StringComparison.OrdinalIgnoreCase) ? "CFDI" : "Metadata";

    private static byte[] DecodeBase64(string value)
    {
        string trimmed = value.Trim();
        int idx = trimmed.IndexOf("base64,", StringComparison.OrdinalIgnoreCase);
        if (idx >= 0) trimmed = trimmed[(idx + 7)..];
        return Convert.FromBase64String(trimmed);
    }

    private static bool TryLoadPrivateKey(byte[] keyBytes, string password, out RSA? rsa, out string? error)
    {
        rsa = RSA.Create();
        try
        {
            string asText = Encoding.UTF8.GetString(keyBytes);
            if (asText.Contains("PRIVATE KEY", StringComparison.Ordinal))
            {
                rsa.ImportFromEncryptedPem(asText.AsSpan(), password.AsSpan());
            }
            else
            {
                rsa.ImportEncryptedPkcs8PrivateKey(password.AsSpan(), keyBytes, out _);
            }

            error = null;
            return true;
        }
        catch (CryptographicException ex)
        {
            rsa.Dispose();
            rsa = null;
            error = $"La contraseña de la llave privada FIEL (.key) es incorrecta o el formato PKCS#8/PEM es inválido ({ex.Message}).";
            return false;
        }
    }

    private static bool DoModuliMatch(RSA pubRsa, RSA privRsa)
    {
        var pubParams = pubRsa.ExportParameters(false);
        var privParams = privRsa.ExportParameters(false);
        return pubParams.Modulus != null && privParams.Modulus != null &&
               pubParams.Modulus.AsSpan().SequenceEqual(privParams.Modulus) &&
               pubParams.Exponent != null && privParams.Exponent != null &&
               pubParams.Exponent.AsSpan().SequenceEqual(privParams.Exponent);
    }
}
