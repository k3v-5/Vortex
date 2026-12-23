using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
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

namespace Vortex.Tests.Fiscal;

public sealed class PacEmulatorAndSatComplianceTests
{
    private static PacTimbradoRequest BuildValidIngreso(PacCartaPorteData? cp = null) => new(
        Folio: "F-1001",
        Serie: "A",
        FechaEmisionUtc: DateTime.UtcNow,
        RfcEmisor: "EKU9003173C9",
        NombreEmisor: "ESCUELA KEMPER URGATE",
        RegimenFiscalEmisor: "601",
        LugarExpedicion: "26015",
        RfcReceptor: "URE180429TM6",
        NombreReceptor: "UNIVERSIDAD ROBOTICA ESPANOLA",
        DomicilioFiscalReceptor: "65000",
        RegimenFiscalReceptor: "601",
        UsoCFDI: "G03",
        FormaPago: "99",
        MetodoPago: "PPD",
        Moneda: "MXN",
        TipoDeComprobante: "I",
        SubTotal: 1000m,
        Total: 1120m,
        TotalImpuestosTrasladados: 160m,
        TotalImpuestosRetenidos: 40m,
        Conceptos: [new PacConcepto("78101802", "FLETE-1", 1m, "E48", "Servicio", "Servicio de flete", 1000m, 1000m, "02", 160m, 40m)],
        CartaPorte: cp);

    private static PacTimbradoRequest BuildValidRep20(string? formaPago = null, string? metodoPago = null) => new(
        Folio: "REP-1",
        Serie: "R",
        FechaEmisionUtc: DateTime.UtcNow,
        RfcEmisor: "EKU9003173C9",
        NombreEmisor: "ESCUELA KEMPER URGATE",
        RegimenFiscalEmisor: "601",
        LugarExpedicion: "26015",
        RfcReceptor: "URE180429TM6",
        NombreReceptor: "UNIVERSIDAD ROBOTICA ESPANOLA",
        DomicilioFiscalReceptor: "65000",
        RegimenFiscalReceptor: "601",
        UsoCFDI: "CP01",
        FormaPago: formaPago,
        MetodoPago: metodoPago,
        Moneda: "XXX",
        TipoDeComprobante: "P",
        SubTotal: 0m,
        Total: 0m,
        TotalImpuestosTrasladados: 0m,
        TotalImpuestosRetenidos: 0m,
        Conceptos: [new PacConcepto("84111506", null, 1m, "ACT", "Actividad", "Pago", 0m, 0m, "01")],
        Pagos: new PacPagosData(
            "2.0",
            new PacPagosTotales(1120m),
            [new PacPagoItem(
                DateTime.UtcNow, "03", "MXN", 1m, 1120m,
                [new PacDoctoRelacionado(Guid.NewGuid().ToString().ToUpperInvariant(), "A", "F-1001", "MXN", 1m, 1, 1120m, 1120m, 0m, "02")])]));

    [Fact]
    public async Task Emulator_StampsValidCfdi40Ingreso_AndValidatesUnknownUuidStatus()
    {
        var emulator = new PacTimbradoEmulatorService();
        var stamp = await emulator.TimbrarCfdiAsync(BuildValidIngreso());
        stamp.IsSuccess.Should().BeTrue(stamp.Error);
        stamp.Value.XmlTimbrado.Should().Contain("TimbreFiscalDigital");
        stamp.Value.SelloSAT.Should().NotContain("SEAL_SAT_");

        var unknownStatus = await emulator.ConsultarEstatusAsync(Guid.NewGuid().ToString());
        if (unknownStatus.IsSuccess)
            unknownStatus.Value.EstadoSat.Should().NotBe("Vigente");
        else
            unknownStatus.IsFailure.Should().BeTrue();
    }

    [Fact]
    public async Task Emulator_StampsValidCartaPorte31_AndRep20_AndRejectsInvalidRepFormaPago()
    {
        var emulator = new PacTimbradoEmulatorService();
        var cp = new PacCartaPorteData(
            Version: "3.1",
            IdCCP: $"CCC{Guid.NewGuid().ToString("D")[3..]}".ToUpperInvariant(),
            TranspInternac: "No",
            TotalDistRec: 900m,
            Ubicaciones:
            [
                new PacUbicacion("Origen", "EKU9003173C9", "Origen SA", DateTime.UtcNow, 0m, "26015", "COA", "Piedras Negras", "Av 1", "MEX"),
                new PacUbicacion("Destino", "URE180429TM6", "Destino SA", DateTime.UtcNow.AddHours(10), 900m, "65000", "NLE", "Monterrey", "Av 2", "MEX")
            ],
            Mercancias: [new PacMercancia("78101802", "Carga general", 10m, "KGM", 5000m, 100000m, "MXN")],
            Autotransporte: new PacAutotransporte("TPAF01", "SCT-12345", "T3S2", "ABC123A", 2024),
            Seguros: new PacSeguros("Seguros Atlas", "POL-999"),
            FiguraTransporte: [new PacFiguraTransporte("01", "CACX7605101P8", "LIC-123", "Juan Perez")]);

        var cpStamp = await emulator.TimbrarCfdiAsync(BuildValidIngreso(cp));
        cpStamp.IsSuccess.Should().BeTrue(cpStamp.Error);
        cpStamp.Value.XmlTimbrado.Should().Contain("CartaPorte");
        cpStamp.Value.XmlTimbrado.Should().Contain("PesoBrutoTotal");

        var repOk = await emulator.TimbrarCfdiAsync(BuildValidRep20());
        repOk.IsSuccess.Should().BeTrue(repOk.Error);
        repOk.Value.XmlTimbrado.Should().Contain("Pagos");

        var repBad = await emulator.TimbrarCfdiAsync(BuildValidRep20(formaPago: "03", metodoPago: "PPD"));
        repBad.IsFailure.Should().BeTrue();
    }

    [Fact]
    public async Task HttpPacProviderAdapter_EnforcesStrictValidation_BeforeAndAfterHttpCall()
    {
        var emulator = new PacTimbradoEmulatorService();
        int httpCalls = 0;

        var handler = new DelegateHandler(async req =>
        {
            httpCalls++;
            var body = await req.Content!.ReadAsStringAsync();
            var parsed = JsonSerializer.Deserialize<PacTimbradoRequest>(body, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            var stamped = await emulator.TimbrarCfdiAsync(parsed!);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(JsonSerializer.Serialize(stamped.Value), Encoding.UTF8, "application/json")
            };
        });

        var opts = new PacGatewayOptions
        {
            Provider = "HttpRest",
            BaseUrl = "http://127.0.0.1:5175",
            StampPath = "/api/v1/pac-emulator/stamp-cfdi",
            ApiKey = "unit-test-pac-key",
            StrictSatValidation = true
        };
        var adapter = new HttpPacProviderAdapter(new HttpClient(handler), new StaticOptionsMonitor<PacGatewayOptions>(opts), NullLogger<HttpPacProviderAdapter>.Instance);

        var invalid = await adapter.TimbrarCfdiAsync(BuildValidRep20(formaPago: "03", metodoPago: "PPD"));
        invalid.IsFailure.Should().BeTrue();
        httpCalls.Should().Be(0);

        var valid = await adapter.TimbrarCfdiAsync(BuildValidIngreso());
        valid.IsSuccess.Should().BeTrue(valid.Error);
        httpCalls.Should().Be(1);
    }

    private sealed class DelegateHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> fn) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => fn(request);
    }

    private sealed class StaticOptionsMonitor<T>(T value) : IOptionsMonitor<T>
    {
        public T CurrentValue => value;
        public T Get(string? name) => value;
        public IDisposable? OnChange(Action<T, string?> listener) => null;
    }
}
