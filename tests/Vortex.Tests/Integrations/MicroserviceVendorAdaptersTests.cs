extern alias TelemetryMs;
extern alias TollsMs;
extern alias BankingMs;
extern alias FuelMs;
extern alias EdiMs;
extern alias MapsMs;
extern alias MessagingMs;

using System.Net;
using System.Security.Cryptography;
using System.Text;
using FluentAssertions;
using BankingMs::Vortex.Integrations.Banking.Models;
using BankingMs::Vortex.Integrations.Banking.Services.Adapters;
using EdiMs::Vortex.Integrations.Edi.Models;
using EdiMs::Vortex.Integrations.Edi.Services.Adapters;
using FuelMs::Vortex.Integrations.Fuel.Services.Adapters;
using MapsMs::Vortex.Integrations.Maps.Models;
using MapsMs::Vortex.Integrations.Maps.Services.Adapters;
using MessagingMs::Vortex.Integrations.Messaging.Models;
using MessagingMs::Vortex.Integrations.Messaging.Services.Adapters;
using TelemetryMs::Vortex.Integrations.Telemetry.Models;
using TelemetryMs::Vortex.Integrations.Telemetry.Services.Adapters;
using TollsMs::Vortex.Integrations.Tolls.Services.Adapters;
using Xunit;

namespace Vortex.Tests.Integrations;

public class MicroserviceVendorAdaptersTests
{
    [Fact]
    public async Task SamsaraAdapter_SendsBearerHeader_AndConvertsMphAndMeters()
    {
        HttpRequestMessage? captured = null;
        string samsaraJson = """
        {
          "data": [{
            "id": "123",
            "name": "TRK-77",
            "gps": [{ "time": "2026-12-18T12:00:00Z", "latitude": 20.5888, "longitude": -100.3899, "heading": 180, "speedMilesPerHour": 50.0 }],
            "fuelPercent": [{ "time": "2026-12-18T12:00:00Z", "value": 74 }],
            "obdOdometerMeters": [{ "time": "2026-12-18T12:00:00Z", "value": 125500000 }]
          }]
        }
        """;

        using var http = new HttpClient(new StubHandler(req =>
        {
            captured = req;
            return JsonResponse(HttpStatusCode.OK, samsaraJson);
        }));

        var opts = new TelemetryMs::Vortex.Integrations.Telemetry.Models.IntegrationServiceOptions
        {
            Mode = "Live",
            LiveProviderBaseUrl = "https://api.samsara.test",
            LiveProviderApiKey = "test-samsara-token"
        };

        var (code, body) = await SamsaraTelemetryAdapter.FetchVehicleStatsAsync(http, opts, 1, "TRK-77", default);

        code.Should().Be(200);
        captured!.RequestUri!.ToString().Should().Be("https://api.samsara.test/fleet/vehicles/stats?types=gps,fuelPercent,obdOdometerMeters");
        captured.Headers.Authorization!.Scheme.Should().Be("Bearer");
        captured.Headers.Authorization.Parameter.Should().Be("test-samsara-token");

        var result = body.Should().BeOfType<TelemetrySyncResult>().Subject;
        result.Positions.Should().ContainSingle();
        result.Positions[0].SpeedKmh.Should().BeApproximately(80.47, 0.05);
        result.Positions[0].OdometerKm.Should().Be(125500.0);
        result.Positions[0].FuelLevelPercent.Should().Be(74);
    }

    [Fact]
    public async Task GeotabAdapter_AuthenticatesViaJsonRpc_AndParsesDeviceStatusInfo()
    {
        var requests = new List<string>();
        int call = 0;
        using var http = new HttpClient(new StubHandler(async req =>
        {
            requests.Add(await req.Content!.ReadAsStringAsync());
            call++;
            return call == 1
                ? JsonResponse(HttpStatusCode.OK, """{"result":{"credentials":{"sessionId":"sid-999"},"path":"ThisServer"}}""")
                : JsonResponse(HttpStatusCode.OK, """{"result":[{"device":{"id":"b42"},"dateTime":"2026-12-18T12:15:00Z","latitude":25.6866,"longitude":-100.3161,"speed":68.5,"bearing":90,"isDriving":true}]}""");
        }));

        var opts = new TelemetryMs::Vortex.Integrations.Telemetry.Models.IntegrationServiceOptions
        {
            Mode = "Live",
            LiveProviderBaseUrl = "https://geotab.test",
            LiveProviderDatabase = "vortex_fleet",
            LiveProviderUserName = "api@vortex.test",
            LiveProviderPassword = "secret-placeholder-value"
        };

        var (code, body) = await GeotabTelemetryAdapter.FetchDeviceStatusAsync(http, opts, 1, "b42", default);

        code.Should().Be(200);
        requests.Should().HaveCount(2);
        requests[0].Should().Contain("\"method\":\"Authenticate\"");
        requests[1].Should().Contain("\"typeName\":\"DeviceStatusInfo\"");
        requests[1].Should().Contain("\"sessionId\":\"sid-999\"");

        var result = body.Should().BeOfType<TelemetrySyncResult>().Subject;
        result.Positions.Should().ContainSingle();
        result.Positions[0].UnitCode.Should().Be("B42");
        result.Positions[0].SpeedKmh.Should().Be(68.5);
    }

    [Fact]
    public async Task OsrmAndNominatimAdapters_UseLonLatOrder_AndUserAgentHeader()
    {
        var uris = new List<string>();
        string? userAgent = null;
        using var http = new HttpClient(new StubHandler(req =>
        {
            uris.Add(req.RequestUri!.ToString());
            if (req.RequestUri.Host.Contains("nominatim"))
            {
                userAgent = req.Headers.UserAgent.ToString();
                return JsonResponse(HttpStatusCode.OK, """{"display_name":"Querétaro, MX","address":{"city":"El Marqués","state":"Querétaro","postcode":"76246","country_code":"mx"}}""");
            }
            return JsonResponse(HttpStatusCode.OK, """{"code":"Ok","routes":[{"distance":215400,"duration":9600,"geometry":"_p~iF~ps|U"}]}""");
        }));

        var opts = new MapsMs::Vortex.Integrations.Maps.Models.IntegrationServiceOptions
        {
            Mode = "Live",
            LiveProviderBaseUrl = "https://osrm.test",
            GeocodeBaseUrl = "https://nominatim.test",
            UserAgent = "VortexERP/1.0"
        };

        var req = new MapsRouteRequest(1, new MapsWaypointDto(19.4326, -99.1332), new MapsWaypointDto(20.5888, -100.3899), Axles: 5);
        var (rCode, rBody) = await OsrmMapsAdapter.CalculateRouteAsync(http, opts, req, default);
        var (gCode, gBody) = await NominatimGeocodeAdapter.ReverseGeocodeAsync(http, opts, new MapsReverseGeocodeRequest(1, 20.5888, -100.3899), default);

        rCode.Should().Be(200);
        uris[0].Should().Contain("/route/v1/driving/-99.133200,19.432600;-100.389900,20.588800");
        rBody.Should().BeOfType<MapsRouteResult>().Subject.DistanceKm.Should().Be(215.4);
        rBody.Should().BeOfType<MapsRouteResult>().Subject.EstimatedDurationMinutes.Should().Be(160.0);

        gCode.Should().Be(200);
        userAgent.Should().Contain("VortexERP/1.0");
        var geo = gBody.Should().BeOfType<MapsReverseGeocodeResult>().Subject;
        geo.PostalCode.Should().Be("76246");
        geo.CountryCode.Should().Be("MX");
    }

    [Fact]
    public async Task GoogleRoutesAdapter_SendsFieldMaskAndApiKey_AndParsesTollInfo()
    {
        HttpRequestMessage? captured = null;
        string json = """
        {
          "routes": [{
            "distanceMeters": 54000,
            "duration": "2400s",
            "polyline": { "encodedPolyline": "abc123" },
            "travelAdvisory": { "tollInfo": { "estimatedPrice": [{ "units": "215", "nanos": 500000000 }] } }
          }]
        }
        """;

        using var http = new HttpClient(new StubHandler(req =>
        {
            captured = req;
            return JsonResponse(HttpStatusCode.OK, json);
        }));

        var opts = new MapsMs::Vortex.Integrations.Maps.Models.IntegrationServiceOptions
        {
            Mode = "Live",
            LiveProviderBaseUrl = "https://routes.test",
            LiveProviderApiKey = "google-key-placeholder"
        };

        var req = new MapsRouteRequest(1, new MapsWaypointDto(19.43, -99.13), new MapsWaypointDto(20.58, -100.38));
        var (code, body) = await GoogleRoutesMapsAdapter.CalculateRouteAsync(http, opts, req, default);

        code.Should().Be(200);
        captured!.Headers.GetValues("X-Goog-Api-Key").Should().Contain("google-key-placeholder");
        captured.Headers.GetValues("X-Goog-FieldMask").Should().ContainSingle(v => v.Contains("routes.distanceMeters"));
        var res = body.Should().BeOfType<MapsRouteResult>().Subject;
        res.DistanceKm.Should().Be(54.0);
        res.EstimatedDurationMinutes.Should().Be(40.0);
        res.EstimatedTollCostMxn.Should().Be(215.50m);
    }

    [Fact]
    public async Task WhatsAppAndTwilioAdapters_BuildOfficialPayloadsAndAuthHeaders()
    {
        string? waBody = null;
        string? twilioForm = null;
        string? twilioAuthScheme = null;

        using var http = new HttpClient(new StubHandler(async req =>
        {
            if (req.RequestUri!.ToString().Contains("/messages") && req.RequestUri.Host.Contains("graph"))
            {
                waBody = await req.Content!.ReadAsStringAsync();
                return JsonResponse(HttpStatusCode.OK, """{"messages":[{"id":"wamid.TEST123"}]}""");
            }
            twilioAuthScheme = req.Headers.Authorization!.Scheme;
            twilioForm = await req.Content!.ReadAsStringAsync();
            return JsonResponse(HttpStatusCode.Created, """{"sid":"SM1234567890","status":"queued"}""");
        }));

        var waOpts = new MessagingMs::Vortex.Integrations.Messaging.Models.IntegrationServiceOptions
        {
            Mode = "Live",
            LiveProviderBaseUrl = "https://graph.test",
            AccountId = "100200300",
            LiveProviderApiKey = "meta-token",
            GraphApiVersion = "v22.0"
        };

        var (waCode, waRes) = await WhatsAppCloudAdapter.SendAsync(
            http, waOpts, new WhatsAppSendRequest(1, "+525512345678", "Alerta unidad TRK-10"), default);

        waCode.Should().Be(200);
        waBody.Should().Contain("\"messaging_product\":\"whatsapp\"");
        waBody.Should().Contain("\"to\":\"525512345678\"");
        waRes.Should().BeOfType<MessagingDispatchResult>().Subject.MessageId.Should().Be("wamid.TEST123");

        var twOpts = new MessagingMs::Vortex.Integrations.Messaging.Models.IntegrationServiceOptions
        {
            Mode = "Live",
            LiveProviderBaseUrl = "https://twilio.test",
            AccountId = "AC_TEST_SID",
            LiveProviderApiKey = "tw-token",
            SenderId = "+525500001111"
        };

        var (twCode, twRes) = await TwilioSmsAdapter.SendSmsAsync(
            http, twOpts, new SmsSendRequest(1, "+525512345678", "Viaje iniciado"), default);

        twCode.Should().Be(200);
        twilioAuthScheme.Should().Be("Basic");
        twilioForm.Should().Contain("To=%2B525512345678");
        twilioForm.Should().Contain("From=%2B525500001111");
        twRes.Should().BeOfType<MessagingDispatchResult>().Subject.MessageId.Should().Be("SM1234567890");
    }

    [Fact]
    public async Task StpSpeiAdapter_SignsOriginalStringWithRsaSha256_AndSendsExpectedFields()
    {
        using var rsa = RSA.Create(2048);
        string privatePem = rsa.ExportRSAPrivateKeyPem();
        string? capturedPayload = null;

        using var http = new HttpClient(new StubHandler(async req =>
        {
            capturedPayload = await req.Content!.ReadAsStringAsync();
            req.Method.Should().Be(HttpMethod.Put);
            req.RequestUri!.PathAndQuery.Should().Be("/efws/API/ordenPago/registra");
            return JsonResponse(HttpStatusCode.OK, """{"resultado":{"id":42}}""");
        }));

        var opts = new BankingMs::Vortex.Integrations.Banking.Models.IntegrationServiceOptions
        {
            Mode = "Live",
            LiveProviderBaseUrl = "https://stp.test",
            CompanyCode = "VORTEX_LOG",
            PrivateKeyPem = privatePem
        };

        var req = new SpeiDisbursementRequest(
            1, "LIQ-99", "Operador Prueba", "XAXX010101000", "002180000118359710", 1500.25m, "Liquidacion");
        var (code, body) = await StpSpeiAdapter.DisburseAsync(http, opts, req, default);

        code.Should().Be(200);
        capturedPayload.Should().Contain("\"claveRastreo\":");
        capturedPayload.Should().Contain("\"tipoCuentaBeneficiario\":40");
        capturedPayload.Should().Contain("\"monto\":\"1500.25\"");
        capturedPayload.Should().Contain("\"firma\":");
        capturedPayload.Should().NotContain("\"firma\":\"\"");
        body.Should().BeOfType<SpeiDisbursementResult>().Subject.Status.Should().Be("ACCEPTED");
    }

    [Fact]
    public void EdiX12_Tolls_And_FuelAdapters_ParseStandardFormatsAccurately()
    {
        var ediReq = new EdiOutboundDispatchRequest(1, "HYUNDAI_MX", "214", "000123", "SHIP-1", ["KMHDU46D18U123456"]);
        string envelope = EdiX12Serializer.BuildEnvelope(ediReq, "BATCH-1", "214", "ZZ", "VORTEXERP", "ZZ");
        envelope.Should().StartWith("ISA*").And.Contain("GS*QM*").And.Contain("ST*214*").And.Contain("AT7*").And.Contain("N9*VT*KMHDU46D18U123456~").And.EndWith("IEA*1*000000123~");

        var (valid, segs) = EdiX12Serializer.Parse(envelope);
        valid.Should().BeTrue();
        segs.Should().Contain(s => s.SegmentId == "ISA");
        segs.Should().Contain(s => s.SegmentId == "IEA");

        var (_, edifactSegs) = EdiX12Serializer.Parse("UNB+UNOA:2+VORTEX+PARTNER'UNH+1+IFTSTA:D:01B'UNT+2+1'UNZ+1+1'");
        edifactSegs.Should().Contain(s => s.SegmentId == "UNH");

        string csvTolls = "folio,tag,caseta,nombre,importe,fecha,ejes\nCR-1,IMDM123,CAP-01,Tepotzotlan,412.00,2026-12-18T10:00:00Z,5";
        var tollRes = TollsStatementAdapter.ParseResponse(csvTolls, "IAVE", 1);
        tollRes.Crossings.Should().ContainSingle();
        tollRes.TotalAmountMxn.Should().Be(412.00m);

        string fuelEsJson = """{"transacciones":[{"folio":"F-1","tarjeta":"4915-1111","estacion":"Parador QRO","litros":200.5,"importe":5012.50,"odometro":190000}]}""";
        var fuelRes = FuelVendorAdapter.ParseTransactions(fuelEsJson, "Edenred", 1);
        fuelRes.Transactions.Should().ContainSingle();
        fuelRes.Transactions[0].UnitPriceMxn.Should().Be(25.00m);
    }

    private static HttpResponseMessage JsonResponse(HttpStatusCode code, string json) =>
        new(code) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    private sealed class StubHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, Task<HttpResponseMessage>> _fn;
        public StubHandler(Func<HttpRequestMessage, HttpResponseMessage> fn) => _fn = req => Task.FromResult(fn(req));
        public StubHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> fn) => _fn = fn;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => _fn(request);
    }
}
