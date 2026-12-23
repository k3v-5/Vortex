using System;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Vortex.Application.Common.Fiscal;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Fiscal;

/// <summary>
/// Cliente SOAP 1.1 oficial para consulta de estatus CFDI y validación EFOS Art. 69-B ante el webservice del SAT.
/// </summary>
public sealed class SatCfdiStatusSoapClient : ISatCfdiStatusClient
{
    public const string DefaultEndpointUrl = "https://consultaqr.facturaelectronica.sat.gob.mx/ConsultaCFDIService.svc";
    private const string SoapActionHeader = "http://tempuri.org/IConsultaCFDIService/Consulta";

    private static readonly Regex RfcRegex = new(@"^[A-ZÑ&]{3,4}\d{6}[A-Z0-9]{3}$", RegexOptions.Compiled);

    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<SatCfdiStatusSoapClient> _logger;

    public SatCfdiStatusSoapClient(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<SatCfdiStatusSoapClient> logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<SatCfdiStatusResultDto>> QueryStatusAsync(
        SatCfdiStatusRequest request,
        CancellationToken ct = default)
    {
        if (request == null)
            return Result<SatCfdiStatusResultDto>.Failure("La solicitud de consulta SAT es obligatoria.", "VALIDATION_ERROR");

        string rfcEmisor = (request.RfcEmisor ?? string.Empty).Trim().ToUpperInvariant();
        string rfcReceptor = (request.RfcReceptor ?? string.Empty).Trim().ToUpperInvariant();
        if (!RfcRegex.IsMatch(rfcEmisor))
            return Result<SatCfdiStatusResultDto>.Failure("El RFC emisor no cumple con el formato SAT.", "SAT_INVALID_RFC");

        if (!RfcRegex.IsMatch(rfcReceptor))
            return Result<SatCfdiStatusResultDto>.Failure("El RFC receptor no cumple con el formato SAT.", "SAT_INVALID_RFC");

        if (!Guid.TryParse(request.Uuid?.Trim(), out Guid parsedUuid))
            return Result<SatCfdiStatusResultDto>.Failure("El UUID del CFDI no tiene formato GUID válido.", "SAT_INVALID_UUID");

        if (request.Total < 0m)
            return Result<SatCfdiStatusResultDto>.Failure("El monto total no puede ser negativo.", "SAT_INVALID_TOTAL");

        string uuid = parsedUuid.ToString("D").ToUpperInvariant();
        string expression = BuildQrExpression(rfcEmisor, rfcReceptor, request.Total, uuid);
        string envelope = BuildSoapEnvelope(expression);

        string endpointUrl = !string.IsNullOrWhiteSpace(_configuration["Sat:ConsultaCfdiUrl"])
            ? _configuration["Sat:ConsultaCfdiUrl"]!.Trim()
            : (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("SAT_CONSULTA_CFDI_URL"))
                ? Environment.GetEnvironmentVariable("SAT_CONSULTA_CFDI_URL")!.Trim()
                : DefaultEndpointUrl);

        try
        {
            using var httpReq = new HttpRequestMessage(HttpMethod.Post, endpointUrl)
            {
                Content = new StringContent(envelope, Encoding.UTF8, "text/xml")
            };
            httpReq.Headers.TryAddWithoutValidation("SOAPAction", $"\"{SoapActionHeader}\"");

            using var response = await _httpClient.SendAsync(httpReq, ct);
            string responseXml = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Servicio SAT respondió HTTP {StatusCode} para UUID {Uuid}.", (int)response.StatusCode, uuid);
                return Result<SatCfdiStatusResultDto>.Failure(
                    $"El servicio del SAT respondió HTTP {(int)response.StatusCode}.",
                    "SAT_HTTP_ERROR");
            }

            return ParseSoapResponse(uuid, responseXml);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error de red al consultar servicio SAT para UUID {Uuid}.", uuid);
            return Result<SatCfdiStatusResultDto>.Failure($"Error de comunicación con el SAT: {ex.Message}", "SAT_NETWORK_ERROR");
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            _logger.LogWarning(ex, "Tiempo de espera agotado al consultar SAT para UUID {Uuid}.", uuid);
            return Result<SatCfdiStatusResultDto>.Failure("Tiempo de espera agotado al consultar el webservice del SAT.", "SAT_TIMEOUT");
        }
    }

    public static string BuildQrExpression(string rfcEmisor, string rfcReceptor, decimal total, string uuid)
    {
        string formattedTotal = total.ToString("0.000000", CultureInfo.InvariantCulture);
        return $"?re={rfcEmisor}&rr={rfcReceptor}&tt={formattedTotal}&id={uuid}";
    }

    private static string BuildSoapEnvelope(string qrExpression)
    {
        string escapedExpression = SecurityElement.Escape(qrExpression) ?? string.Empty;
        return $"""
            <soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" xmlns:tem="http://tempuri.org/">
              <soapenv:Header/>
              <soapenv:Body>
                <tem:Consulta>
                  <tem:expresionImpresa>{escapedExpression}</tem:expresionImpresa>
                </tem:Consulta>
              </soapenv:Body>
            </soapenv:Envelope>
            """;
    }

    private static Result<SatCfdiStatusResultDto> ParseSoapResponse(string uuid, string xmlText)
    {
        if (string.IsNullOrWhiteSpace(xmlText))
            return Result<SatCfdiStatusResultDto>.Failure("El SAT devolvió una respuesta XML vacía.", "SAT_EMPTY_RESPONSE");

        try
        {
            var doc = XDocument.Parse(xmlText);
            string codigoEstatus = FindElementValue(doc, "CodigoEstatus");
            string esCancelable = FindElementValue(doc, "EsCancelable");
            string estado = FindElementValue(doc, "Estado");
            string estatusCancelacion = FindElementValue(doc, "EstatusCancelacion");
            string validacionEfos = FindElementValue(doc, "ValidacionEFOS");

            if (string.IsNullOrEmpty(codigoEstatus) && string.IsNullOrEmpty(estado))
            {
                return Result<SatCfdiStatusResultDto>.Failure(
                    "La respuesta SOAP del SAT no contiene nodos CodigoEstatus o Estado.",
                    "SAT_UNEXPECTED_XML");
            }

            bool isVigente = estado.Equals("Vigente", StringComparison.OrdinalIgnoreCase);
            bool isEfosRisk = !string.IsNullOrEmpty(validacionEfos) &&
                              !validacionEfos.Equals("100", StringComparison.OrdinalIgnoreCase);

            return Result<SatCfdiStatusResultDto>.Success(new SatCfdiStatusResultDto(
                Uuid: uuid,
                CodigoEstatus: codigoEstatus,
                EsCancelable: esCancelable,
                Estado: estado,
                EstatusCancelacion: estatusCancelacion,
                ValidacionEfos: validacionEfos,
                IsVigente: isVigente,
                IsEfosRisk: isEfosRisk,
                CheckedAtUtc: DateTime.UtcNow));
        }
        catch (Exception ex)
        {
            return Result<SatCfdiStatusResultDto>.Failure($"Error al analizar respuesta XML del SAT: {ex.Message}", "SAT_XML_PARSE_ERROR");
        }
    }

    private static string FindElementValue(XDocument doc, string localName)
        => doc.Descendants()
              .FirstOrDefault(e => e.Name.LocalName.Equals(localName, StringComparison.OrdinalIgnoreCase))
              ?.Value?.Trim() ?? string.Empty;
}
