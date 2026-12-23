using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Vortex.Application.Common.Fiscal;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Fiscal;

/// <summary>
/// Cliente SOAP 1.1 oficial para Descarga Masiva SAT v1.5 (Autenticación FIEL, Solicitud, Verificación y Descarga de Paquetes).
/// </summary>
public sealed class SatMassiveDownloadSoapClient : ISatMassiveDownloadClient
{
    public const string DefaultAuthUrl = "https://cfdidescargamasivasolicitud.clouda.sat.gob.mx/Autenticacion/Autenticacion.svc";
    public const string DefaultSolicitudUrl = "https://cfdidescargamasivasolicitud.clouda.sat.gob.mx/SolicitaDescargaService.svc";
    public const string DefaultVerificaUrl = "https://cfdidescargamasivasolicitud.clouda.sat.gob.mx/VerificaSolicitudDescargaService.svc";
    public const string DefaultDescargaUrl = "https://cfdidescargamasiva.clouda.sat.gob.mx/DescargaMasivaService.svc";

    private const string ActionAuth = "http://DescargaMasivaTerceros.gob.mx/IAutenticacion/Autentica";
    private const string ActionSolicitaEmitidos = "http://DescargaMasivaTerceros.gob.mx/ISolicitaDescargaService/SolicitaDescargaEmitidos";
    private const string ActionSolicitaRecibidos = "http://DescargaMasivaTerceros.gob.mx/ISolicitaDescargaService/SolicitaDescargaRecibidos";
    private const string ActionSolicitaFolio = "http://DescargaMasivaTerceros.gob.mx/ISolicitaDescargaService/SolicitaDescargaFolio";
    private const string ActionVerifica = "http://DescargaMasivaTerceros.gob.mx/IVerificaSolicitudDescargaService/VerificaSolicitudDescarga";
    private const string ActionDescarga = "http://DescargaMasivaTerceros.gob.mx/IDescargaMasivaTercerosService/Descargar";

    private readonly HttpClient _httpClient;
    private readonly SatFielXmlSigner _signer;
    private readonly IConfiguration _configuration;
    private readonly ILogger<SatMassiveDownloadSoapClient> _logger;

    public SatMassiveDownloadSoapClient(
        HttpClient httpClient,
        SatFielXmlSigner signer,
        IConfiguration configuration,
        ILogger<SatMassiveDownloadSoapClient> logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _signer = signer ?? throw new ArgumentNullException(nameof(signer));
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<SatMassiveDownloadAuthResult>> AuthenticateAsync(
        SatFielCredentials credentials,
        CancellationToken ct = default)
    {
        var fielResult = _signer.LoadFiel(credentials);
        if (fielResult.IsFailure)
            return Result<SatMassiveDownloadAuthResult>.Failure(fielResult.Error!, fielResult.ErrorCode);

        var (cert, key, _) = fielResult.Value;
        using (cert)
        using (key)
        {
            var nowUtc = DateTime.UtcNow;
            string envelope = _signer.BuildSignedAuthEnvelope(cert, key, nowUtc);
            string url = ResolveUrl("AuthUrl", "SAT_MASSIVE_AUTH_URL", DefaultAuthUrl);

            var soapResult = await SendSoapAsync(url, ActionAuth, envelope, authToken: null, ct);
            if (soapResult.IsFailure)
                return Result<SatMassiveDownloadAuthResult>.Failure(soapResult.Error!, soapResult.ErrorCode);

            try
            {
                var doc = XDocument.Parse(soapResult.Value!);
                string? fault = ExtractSoapFault(doc);
                if (!string.IsNullOrWhiteSpace(fault))
                    return Result<SatMassiveDownloadAuthResult>.Failure($"SAT Autenticación rechazó la solicitud: {fault}", "SAT_AUTH_FAULT");

                string? token = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "AutenticaResult")?.Value?.Trim();
                if (string.IsNullOrWhiteSpace(token))
                    return Result<SatMassiveDownloadAuthResult>.Failure("El SAT no devolvió token de autenticación WRAP.", "SAT_AUTH_EMPTY_TOKEN");

                return Result<SatMassiveDownloadAuthResult>.Success(new SatMassiveDownloadAuthResult(token, nowUtc, nowUtc.AddMinutes(5)));
            }
            catch (System.Xml.XmlException ex)
            {
                return Result<SatMassiveDownloadAuthResult>.Failure($"XML inválido en respuesta Autentica SAT: {ex.Message}", "SAT_INVALID_XML");
            }
        }
    }

    public async Task<Result<SatMassiveDownloadSubmitResult>> SubmitDownloadRequestAsync(
        SatMassiveDownloadSubmitRequest request,
        string authToken,
        CancellationToken ct = default)
    {
        if (request == null)
            return Result<SatMassiveDownloadSubmitResult>.Failure("La solicitud de descarga SAT es obligatoria.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(authToken))
            return Result<SatMassiveDownloadSubmitResult>.Failure("El token WRAP del SAT es obligatorio.", "SAT_TOKEN_REQUIRED");

        if (request.EndDateUtc < request.StartDateUtc)
            return Result<SatMassiveDownloadSubmitResult>.Failure("La fecha final debe ser posterior a la fecha inicial.", "SAT_INVALID_DATE_RANGE");

        var fielResult = _signer.LoadFiel(request.Credentials);
        if (fielResult.IsFailure)
            return Result<SatMassiveDownloadSubmitResult>.Failure(fielResult.Error!, fielResult.ErrorCode);

        var (cert, key, rfc) = fielResult.Value;
        using (cert)
        using (key)
        {
            string envelope = _signer.BuildSignedSolicitudEnvelope(cert, key, request, rfc);
            string soapAction = !string.IsNullOrWhiteSpace(request.SpecificUuid)
                ? ActionSolicitaFolio
                : string.Equals(request.Direction, "EMITIDOS", StringComparison.OrdinalIgnoreCase)
                    ? ActionSolicitaEmitidos
                    : ActionSolicitaRecibidos;

            string url = ResolveUrl("SolicitudUrl", "SAT_MASSIVE_SOLICITUD_URL", DefaultSolicitudUrl);
            var soapResult = await SendSoapAsync(url, soapAction, envelope, authToken, ct);
            if (soapResult.IsFailure)
                return Result<SatMassiveDownloadSubmitResult>.Failure(soapResult.Error!, soapResult.ErrorCode);

            try
            {
                var doc = XDocument.Parse(soapResult.Value!);
                string? fault = ExtractSoapFault(doc);
                if (!string.IsNullOrWhiteSpace(fault))
                    return Result<SatMassiveDownloadSubmitResult>.Failure($"SAT Solicitud rechazó la petición: {fault}", "SAT_SOLICITUD_FAULT");

                var resElem = doc.Descendants().FirstOrDefault(e => e.Name.LocalName.StartsWith("SolicitaDescarga", StringComparison.Ordinal) && e.Name.LocalName.EndsWith("Result", StringComparison.Ordinal));
                if (resElem == null)
                    return Result<SatMassiveDownloadSubmitResult>.Failure("Respuesta de SolicitaDescarga SAT sin nodo Result.", "SAT_INVALID_RESPONSE");

                string codEstatus = resElem.Attribute("CodEstatus")?.Value ?? string.Empty;
                string mensaje = resElem.Attribute("Mensaje")?.Value ?? string.Empty;
                string satRequestId = resElem.Attribute("IdSolicitud")?.Value ?? string.Empty;

                if (codEstatus != "5000" || string.IsNullOrWhiteSpace(satRequestId))
                {
                    return Result<SatMassiveDownloadSubmitResult>.Failure(
                        $"SAT rechazó la solicitud (CodEstatus={codEstatus}): {mensaje}",
                        $"SAT_STATUS_{codEstatus}");
                }

                return Result<SatMassiveDownloadSubmitResult>.Success(new SatMassiveDownloadSubmitResult(
                    SatRequestId: satRequestId,
                    StatusCode: codEstatus,
                    Message: string.IsNullOrWhiteSpace(mensaje) ? "Solicitud aceptada" : mensaje,
                    Accepted: true));
            }
            catch (System.Xml.XmlException ex)
            {
                return Result<SatMassiveDownloadSubmitResult>.Failure($"XML inválido en respuesta SolicitaDescarga SAT: {ex.Message}", "SAT_INVALID_XML");
            }
        }
    }

    public async Task<Result<SatMassiveDownloadVerifyResult>> VerifyRequestAsync(
        SatFielCredentials credentials,
        string satRequestId,
        string authToken,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(satRequestId))
            return Result<SatMassiveDownloadVerifyResult>.Failure("El IdSolicitud del SAT es obligatorio.", "SAT_REQUEST_ID_REQUIRED");

        if (string.IsNullOrWhiteSpace(authToken))
            return Result<SatMassiveDownloadVerifyResult>.Failure("El token WRAP del SAT es obligatorio.", "SAT_TOKEN_REQUIRED");

        var fielResult = _signer.LoadFiel(credentials);
        if (fielResult.IsFailure)
            return Result<SatMassiveDownloadVerifyResult>.Failure(fielResult.Error!, fielResult.ErrorCode);

        var (cert, key, rfc) = fielResult.Value;
        using (cert)
        using (key)
        {
            string envelope = _signer.BuildSignedVerificaEnvelope(cert, key, satRequestId, rfc);
            string url = ResolveUrl("VerificaUrl", "SAT_MASSIVE_VERIFICA_URL", DefaultVerificaUrl);

            var soapResult = await SendSoapAsync(url, ActionVerifica, envelope, authToken, ct);
            if (soapResult.IsFailure)
                return Result<SatMassiveDownloadVerifyResult>.Failure(soapResult.Error!, soapResult.ErrorCode);

            try
            {
                var doc = XDocument.Parse(soapResult.Value!);
                string? fault = ExtractSoapFault(doc);
                if (!string.IsNullOrWhiteSpace(fault))
                    return Result<SatMassiveDownloadVerifyResult>.Failure($"SAT Verifica rechazó la consulta: {fault}", "SAT_VERIFICA_FAULT");

                var resElem = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "VerificaSolicitudDescargaResult");
                if (resElem == null)
                    return Result<SatMassiveDownloadVerifyResult>.Failure("Respuesta VerificaSolicitudDescarga sin nodo Result.", "SAT_INVALID_RESPONSE");

                int stateCode = int.TryParse(resElem.Attribute("EstadoSolicitud")?.Value, CultureInfo.InvariantCulture, out var st) ? st : 0;
                string codEstatus = resElem.Attribute("CodEstatus")?.Value ?? string.Empty;
                string mensaje = resElem.Attribute("Mensaje")?.Value ?? string.Empty;
                int totalCfdis = int.TryParse(resElem.Attribute("NumeroCFDIs")?.Value, CultureInfo.InvariantCulture, out var cnt) ? cnt : 0;

                var packageIds = resElem.Descendants()
                    .Where(e => e.Name.LocalName == "IdsPaquetes" && !string.IsNullOrWhiteSpace(e.Value))
                    .Select(e => e.Value.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                return Result<SatMassiveDownloadVerifyResult>.Success(new SatMassiveDownloadVerifyResult(
                    SatRequestId: satRequestId.Trim(),
                    RequestStateCode: stateCode,
                    RequestStateLabel: MapStateLabel(stateCode),
                    StatusCode: codEstatus,
                    Message: mensaje,
                    TotalCfdis: totalCfdis,
                    PackageIds: packageIds));
            }
            catch (System.Xml.XmlException ex)
            {
                return Result<SatMassiveDownloadVerifyResult>.Failure($"XML inválido en respuesta Verifica SAT: {ex.Message}", "SAT_INVALID_XML");
            }
        }
    }

    public async Task<Result<SatMassiveDownloadPackageResult>> DownloadPackageAsync(
        SatFielCredentials credentials,
        string packageId,
        string authToken,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(packageId))
            return Result<SatMassiveDownloadPackageResult>.Failure("El IdPaquete es obligatorio.", "SAT_PACKAGE_ID_REQUIRED");

        if (string.IsNullOrWhiteSpace(authToken))
            return Result<SatMassiveDownloadPackageResult>.Failure("El token WRAP del SAT es obligatorio.", "SAT_TOKEN_REQUIRED");

        var fielResult = _signer.LoadFiel(credentials);
        if (fielResult.IsFailure)
            return Result<SatMassiveDownloadPackageResult>.Failure(fielResult.Error!, fielResult.ErrorCode);

        var (cert, key, rfc) = fielResult.Value;
        using (cert)
        using (key)
        {
            string envelope = _signer.BuildSignedDescargaEnvelope(cert, key, packageId, rfc);
            string url = ResolveUrl("DescargaUrl", "SAT_MASSIVE_DESCARGA_URL", DefaultDescargaUrl);

            var soapResult = await SendSoapAsync(url, ActionDescarga, envelope, authToken, ct);
            if (soapResult.IsFailure)
                return Result<SatMassiveDownloadPackageResult>.Failure(soapResult.Error!, soapResult.ErrorCode);

            try
            {
                var doc = XDocument.Parse(soapResult.Value!);
                string? fault = ExtractSoapFault(doc);
                if (!string.IsNullOrWhiteSpace(fault))
                    return Result<SatMassiveDownloadPackageResult>.Failure($"SAT Descarga rechazó el paquete: {fault}", "SAT_DESCARGA_FAULT");

                var resElem = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "RespuestaDescargaMasivaTercerosSalida");
                string codEstatus = resElem?.Attribute("CodEstatus")?.Value ?? string.Empty;
                string mensaje = resElem?.Attribute("Mensaje")?.Value ?? string.Empty;
                string? packageBase64 = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "Paquete")?.Value?.Trim();

                if (string.IsNullOrWhiteSpace(packageBase64))
                {
                    return Result<SatMassiveDownloadPackageResult>.Failure(
                        $"SAT no entregó el paquete '{packageId}' (CodEstatus={codEstatus}): {mensaje}",
                        string.IsNullOrWhiteSpace(codEstatus) ? "SAT_EMPTY_PACKAGE" : $"SAT_STATUS_{codEstatus}");
                }

                byte[] zipBytes = Convert.FromBase64String(packageBase64);
                return Result<SatMassiveDownloadPackageResult>.Success(new SatMassiveDownloadPackageResult(
                    PackageId: packageId.Trim(),
                    StatusCode: codEstatus,
                    Message: string.IsNullOrWhiteSpace(mensaje) ? "Paquete descargado" : mensaje,
                    ZipBytes: zipBytes));
            }
            catch (FormatException)
            {
                return Result<SatMassiveDownloadPackageResult>.Failure($"Contenido Base64 inválido en paquete '{packageId}'.", "SAT_INVALID_PACKAGE_BASE64");
            }
            catch (System.Xml.XmlException ex)
            {
                return Result<SatMassiveDownloadPackageResult>.Failure($"XML inválido en respuesta Descarga SAT: {ex.Message}", "SAT_INVALID_XML");
            }
        }
    }

    private async Task<Result<string>> SendSoapAsync(string url, string soapAction, string envelope, string? authToken, CancellationToken ct)
    {
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(envelope, Encoding.UTF8, "text/xml")
            };
            req.Headers.TryAddWithoutValidation("SOAPAction", $"\"{soapAction}\"");
            if (!string.IsNullOrWhiteSpace(authToken))
                req.Headers.TryAddWithoutValidation("Authorization", $"WRAP access_token=\"{authToken}\"");

            using var resp = await _httpClient.SendAsync(req, ct);
            string xml = await resp.Content.ReadAsStringAsync(ct);
            if (!resp.IsSuccessStatusCode && string.IsNullOrWhiteSpace(xml))
            {
                return Result<string>.Failure($"El servicio SAT respondió HTTP {(int)resp.StatusCode}.", "SAT_HTTP_ERROR");
            }

            if (!resp.IsSuccessStatusCode && !xml.Contains("Fault", StringComparison.OrdinalIgnoreCase))
            {
                return Result<string>.Failure($"El servicio SAT respondió HTTP {(int)resp.StatusCode}.", "SAT_HTTP_ERROR");
            }

            return Result<string>.Success(xml);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error de red en Descarga Masiva SAT hacia {Url}.", url);
            return Result<string>.Failure($"Error de comunicación con el SAT: {ex.Message}", "SAT_NETWORK_ERROR");
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            _logger.LogWarning(ex, "Timeout en Descarga Masiva SAT hacia {Url}.", url);
            return Result<string>.Failure("Tiempo de espera agotado al comunicarse con Descarga Masiva SAT.", "SAT_TIMEOUT");
        }
    }

    private string ResolveUrl(string configKey, string envVar, string defaultUrl)
    {
        var cfg = _configuration[$"Sat:MassiveDownload:{configKey}"];
        if (!string.IsNullOrWhiteSpace(cfg))
            return cfg.Trim();

        var env = Environment.GetEnvironmentVariable(envVar);
        if (!string.IsNullOrWhiteSpace(env))
            return env.Trim();

        return defaultUrl;
    }

    private static string? ExtractSoapFault(XDocument doc) =>
        doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "faultstring")?.Value?.Trim();

    private static string MapStateLabel(int code) => code switch
    {
        1 => "ACEPTADA",
        2 => "EN_PROCESO",
        3 => "TERMINADA",
        4 => "ERROR",
        5 => "RECHAZADA",
        6 => "VENCIDA",
        _ => "DESCONOCIDO"
    };
}
