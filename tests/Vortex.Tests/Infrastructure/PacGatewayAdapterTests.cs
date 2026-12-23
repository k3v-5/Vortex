using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Vortex.Application.Common.Fiscal;
using Vortex.Infrastructure.Fiscal.Pac;
using Vortex.PacEmulator.Models;
using Vortex.PacEmulator.Services;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public class PacGatewayAdapterTests
{
    [Fact]
    public async Task SandboxPac_StampsCfdi40WithCartaPorte_TracksStatus_AndValidatesCancellationMotives()
    {
        var monitor = new MutableOptionsMonitor<PacGatewayOptions>(new PacGatewayOptions
        {
            Provider = "Sandbox",
            Environment = "Sandbox",
            StrictSatValidation = true
        });

        var gateway = CreateGateway(monitor, _ => new HttpResponseMessage(HttpStatusCode.InternalServerError));

        var info = gateway.GetActiveProviderInfo();
        info.ActiveProvider.Should().Be("Sandbox");
        info.IsSandbox.Should().BeTrue();
        info.IsConfigured.Should().BeTrue();
        info.RegisteredProviders.Should().Contain(new[] { "Sandbox", "HttpRest", "SwSapien", "Digibox", "FacturaloPlus", "Finkok" });

        var stampReq = CreateSampleRequest("A", "1001");
        var stampRes = await gateway.TimbrarCfdiAsync(stampReq);
        stampRes.IsSuccess.Should().BeTrue();
        stampRes.Value!.Success.Should().BeTrue();
        stampRes.Value.XmlTimbrado.Should().Contain("TimbreFiscalDigital");
        stampRes.Value.XmlTimbrado.Should().Contain("CartaPorte");

        string uuid = stampRes.Value.Uuid;
        var activeStatus = await gateway.ConsultarEstatusAsync(uuid);
        activeStatus.IsSuccess.Should().BeTrue();
        activeStatus.Value!.EstadoSat.Should().Be("Vigente");

        // Motivo 01 sin FolioSustitucion debe rechazarse
        var invalidCancel = await gateway.CancelarCfdiAsync(new PacCancelacionRequest(
            Uuid: uuid,
            RfcEmisor: "EKU9003173C9",
            RfcReceptor: "URE180429TM6",
            Total: 1160m,
            MotivoCancelacion: "01",
            FolioSustitucion: null));
        invalidCancel.IsFailure.Should().BeTrue();
        invalidCancel.ErrorCode.Should().Be("FOLIO_SUSTITUCION_REQUIRED");

        // Cancelación válida motivo 02 -> actualiza estado a Cancelado
        var cancelRes = await gateway.CancelarCfdiAsync(new PacCancelacionRequest(
            Uuid: uuid,
            RfcEmisor: "EKU9003173C9",
            RfcReceptor: "URE180429TM6",
            Total: 1160m,
            MotivoCancelacion: "02"));
        cancelRes.IsSuccess.Should().BeTrue();
        cancelRes.Value!.Success.Should().BeTrue();
        cancelRes.Value.AcuseCancelacionXml.Should().Contain("can:Acuse");

        var cancelledStatus = await gateway.ConsultarEstatusAsync(uuid);
        cancelledStatus.Value!.EstadoSat.Should().Be("Cancelado");

        // Disparo determinístico de rechazo para pruebas de flujo de error en UI
        var rejected = await gateway.TimbrarCfdiAsync(CreateSampleRequest("ERRPAC", "1002"));
        rejected.IsFailure.Should().BeTrue();
        rejected.ErrorCode.Should().Be("PAC_REJECTED_CFDI40145");
    }

    [Fact]
    public async Task PacGateway_HotSwapsToHttpRestCommercialProvider_WithoutCodeChanges()
    {
        var dynamicToken = Guid.NewGuid().ToString("N");
        var monitor = new MutableOptionsMonitor<PacGatewayOptions>(new PacGatewayOptions
        {
            Provider = "SwSapien",
            Environment = "Production",
            BaseUrl = "https://pac.example.invalid",
            AuthScheme = "Bearer",
            ApiKey = dynamicToken,
            StrictSatValidation = true
        });

        string? capturedPath = null;
        string? capturedAuth = null;
        var expectedUuid = Guid.NewGuid().ToString("D").ToUpperInvariant();

        var gateway = CreateGateway(monitor, req =>
        {
            capturedPath = req.RequestUri?.AbsolutePath;
            capturedAuth = req.Headers.Authorization?.ToString();
            var reqBody = req.Content!.ReadAsStringAsync().GetAwaiter().GetResult();
            var parsedReq = JsonSerializer.Deserialize<PacTimbradoRequest>(reqBody, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
            var realStamp = new PacTimbradoEmulatorService().TimbrarCfdiAsync(parsedReq).GetAwaiter().GetResult().Value!;
            var payload = realStamp with
            {
                RfcProvCertif = "SWP120101ABC",
                MensajeRespuestaSat = "Timbrado PAC HTTP OK"
            };
            expectedUuid = realStamp.Uuid;

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = System.Net.Http.Json.JsonContent.Create(payload)
            };
        });

        var info = gateway.GetActiveProviderInfo();
        info.ActiveProvider.Should().Be("SwSapien");
        info.IsSandbox.Should().BeFalse();
        info.IsConfigured.Should().BeTrue();

        var stampRes = await gateway.TimbrarCfdiAsync(CreateSampleRequest("A", "2001"));
        stampRes.IsSuccess.Should().BeTrue();
        stampRes.Value!.Uuid.Should().Be(expectedUuid);
        capturedPath.Should().Be("/api/cfdi40/stamp");
        capturedAuth.Should().Be($"Bearer {dynamicToken}");

        // Si el proveedor HTTP no tiene URL o credenciales configuradas, falla de forma segura
        monitor.Update(new PacGatewayOptions { Provider = "Digibox", Environment = "Production", BaseUrl = "" });
        var failClosed = await gateway.TimbrarCfdiAsync(CreateSampleRequest("A", "2002"));
        failClosed.IsFailure.Should().BeTrue();
        failClosed.ErrorCode.Should().Be("PAC_PROVIDER_NOT_CONFIGURED");
    }

    private static PacGatewayTimbradoService CreateGateway(
        MutableOptionsMonitor<PacGatewayOptions> monitor,
        Func<HttpRequestMessage, HttpResponseMessage> responder)
    {
        var httpClient = new HttpClient(new StubHttpHandler(responder));
        var sandbox = new SandboxPacProviderAdapter(monitor);
        var httpAdapter = new HttpPacProviderAdapter(httpClient, monitor, NullLogger<HttpPacProviderAdapter>.Instance);
        return new PacGatewayTimbradoService([sandbox, httpAdapter], monitor);
    }

    private static PacTimbradoRequest CreateSampleRequest(string serie, string folio) => new(
        Folio: folio,
        Serie: serie,
        FechaEmisionUtc: DateTime.UtcNow,
        RfcEmisor: "EKU9003173C9",
        NombreEmisor: "ESCUELA KEMPER URGATE",
        RegimenFiscalEmisor: "601",
        LugarExpedicion: "64000",
        RfcReceptor: "URE180429TM6",
        NombreReceptor: "UNIVERSIDAD ROBOTICA",
        DomicilioFiscalReceptor: "64000",
        RegimenFiscalReceptor: "601",
        UsoCFDI: "G03",
        FormaPago: "03",
        MetodoPago: "PUE",
        Moneda: "MXN",
        TipoDeComprobante: "I",
        SubTotal: 1000m,
        Total: 1160m,
        TotalImpuestosTrasladados: 160m,
        TotalImpuestosRetenidos: 0m,
        Conceptos:
        [
            new PacConcepto("78101800", "FLETE-01", 1m, "E48", "Servicio", "Flete terrestre nacional", 1000m, 1000m, "02", 160m, 0m)
        ],
        CartaPorte: new PacCartaPorteData(
            Version: "3.1",
            IdCCP: $"CCC{Guid.NewGuid().ToString("D")[3..]}".ToUpperInvariant(),
            TranspInternac: "No",
            TotalDistRec: 420m,
            Ubicaciones:
            [
                new PacUbicacion("Origen", "EKU9003173C9", "Origen", DateTime.UtcNow, 0m, "64000", "NL", "Monterrey", "Av Industrial 100"),
                new PacUbicacion("Destino", "URE180429TM6", "Destino", DateTime.UtcNow.AddHours(6), 420m, "01000", "CDMX", "Alvaro Obregon", "Av Sur 200")
            ],
            Mercancias:
            [
                new PacMercancia("25101500", "Autopartes", 10m, "H87", 1200m, 50000m, "MXN")
            ],
            Autotransporte: new PacAutotransporte("TPAF01", "PERM123456", "C2", "ABC1234", 2024),
            Seguros: new PacSeguros("Qualitas", "POL-9988"),
            FiguraTransporte:
            [
                new PacFiguraTransporte("01", "CACX7605101P8", "LIC123456", "Operador Demo")
            ]));

    private sealed class MutableOptionsMonitor<T>(T initial) : IOptionsMonitor<T>
    {
        private T _current = initial;
        public T CurrentValue => _current;
        public T Get(string? name) => _current;
        public IDisposable OnChange(Action<T, string?> listener) => NoopDisposable.Instance;
        public void Update(T next) => _current = next;
        private sealed class NoopDisposable : IDisposable { public static readonly NoopDisposable Instance = new(); public void Dispose() { } }
    }

    private sealed class StubHttpHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(responder(request));
    }
}
