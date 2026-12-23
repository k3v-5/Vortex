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
using Vortex.Application.Common.Integrations;
using Vortex.Infrastructure.Integrations;
using Xunit;

namespace Vortex.Tests.Integrations;

public sealed class ExternalIntegrationsTests
{
    private static StaticOptionsMonitor<IntegrationsOptions> MakeOpts(IntegrationsOptions opts) => new(opts);

    [Fact]
    public async Task AllSevenDomains_WorkInProcessSimulator_WithValidContracts()
    {
        var opts = new IntegrationsOptions { Mode = IntegrationServiceMode.InProcessSimulator };
        var httpBase = new IntegrationHttpClientBase(new HttpClient(), MakeOpts(opts), NullLogger<IntegrationHttpClientBase>.Instance);

        var telemetry = new TelemetryIntegrationClient(httpBase, new TelemetrySyncRequestValidator(), new TelemetryWebhookPingRequestValidator());
        var tolls = new TollIntegrationClient(httpBase, new TollCrossingsSyncRequestValidator(), new TollDisputeRequestValidator());
        var banking = new BankingIntegrationClient(httpBase, new SpeiCepVerifyRequestValidator(), new SpeiDisbursementRequestValidator(), new BankStatementParseRequestValidator());
        var fuel = new FuelCardIntegrationClient(httpBase, new FuelTransactionsSyncRequestValidator(), new FuelCardAuthorizeRequestValidator());
        var edi = new EdiIntegrationClient(httpBase, new EdiOutboundDispatchRequestValidator(), new EdiInboundParseRequestValidator());
        var maps = new MapsRoutingIntegrationClient(httpBase, new MapsRouteRequestValidator(), new MapsReverseGeocodeRequestValidator(), new MapsTollEstimateRequestValidator());
        var msg = new InstantMessagingIntegrationClient(httpBase, new WhatsAppSendRequestValidator(), new SmsSendRequestValidator());
        var gw = new ExternalIntegrationGateway(httpBase, telemetry, tolls, banking, fuel, edi, maps, msg);

        var health = await gw.CheckHealthAsync();
        health.IsSuccess.Should().BeTrue();
        health.Value.Should().HaveCount(7).And.OnlyContain(kv => kv.Value);

        var telRes = await telemetry.SyncPositionsAsync(new TelemetrySyncRequest(1, DateTime.UtcNow.AddHours(-1), DateTime.UtcNow, "T-101"));
        telRes.IsSuccess.Should().BeTrue();
        telRes.Value.Positions.Should().NotBeEmpty();

        var tollRes = await tolls.SyncCrossingsAsync(new TollCrossingsSyncRequest(1, DateTime.UtcNow.AddDays(-1), DateTime.UtcNow));
        tollRes.IsSuccess.Should().BeTrue();

        var cepRes = await banking.VerifySpeiCepAsync(new SpeiCepVerifyRequest(1, DateTime.UtcNow.Date, "SPEI202612180001", "40012", "40002", "002180000118359710", 1500m));
        cepRes.IsSuccess.Should().BeTrue();
        cepRes.Value.IsValid.Should().BeTrue();

        var fuelRes = await fuel.AuthorizeCardAsync(new FuelCardAuthorizeRequest(1, "7089000012345678", "T-101", 5000m, 200m));
        fuelRes.IsSuccess.Should().BeTrue();
        fuelRes.Value.Approved.Should().BeTrue();

        var ediRes = await edi.DispatchOutboundAsync(new EdiOutboundDispatchRequest(1, "HYUNDAI", "214", "0001", "SHP-1", ["3HGGK5G57FM700001"]));
        ediRes.IsSuccess.Should().BeTrue();

        var routeRes = await maps.CalculateRouteAsync(new MapsRouteRequest(1, new MapsWaypointDto(19.4326, -99.1332), new MapsWaypointDto(25.6866, -100.3161)));
        routeRes.IsSuccess.Should().BeTrue();
        routeRes.Value.DistanceKm.Should().BeGreaterThan(0);

        var smsRes = await msg.SendSmsAsync(new SmsSendRequest(1, "+528112345678", "Prueba Vortex"));
        smsRes.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task Validators_RejectInvalidClabePhoneAndCoordinates()
    {
        IntegrationSchemaHelper.IsValidMexicanClabe("002180000118359710").Should().BeTrue();
        IntegrationSchemaHelper.IsValidMexicanClabe("002180000118359719").Should().BeFalse();
        IntegrationSchemaHelper.IsValidE164Phone("+528112345678").Should().BeTrue();
        IntegrationSchemaHelper.IsValidE164Phone("8112345678").Should().BeFalse();
        IntegrationSchemaHelper.IsValidLatLon(19.43, -99.13).Should().BeTrue();
        IntegrationSchemaHelper.IsValidLatLon(95.0, -99.13).Should().BeFalse();

        var opts = new IntegrationsOptions { Mode = IntegrationServiceMode.InProcessSimulator };
        var httpBase = new IntegrationHttpClientBase(new HttpClient(), MakeOpts(opts), NullLogger<IntegrationHttpClientBase>.Instance);
        var banking = new BankingIntegrationClient(httpBase, new SpeiCepVerifyRequestValidator(), new SpeiDisbursementRequestValidator(), new BankStatementParseRequestValidator());

        var bad = await banking.DisburseSpeiAsync(new SpeiDisbursementRequest(1, "REF-1", "Proveedor", "AAA010101AAA", "002180000118359719", 100m, "Pago"));
        bad.IsFailure.Should().BeTrue();
        bad.ErrorCode.Should().Be("VALIDATION_ERROR");
    }

    [Fact]
    public async Task HttpMicroserviceMode_SendsServiceKeyHeaders_AndRetriesTransient503()
    {
        int calls = 0;
        string? seenKey = null;
        string? seenCompany = null;
        string? seenCorr = null;

        var handler = new StubHandler(req =>
        {
            calls++;
            seenKey = req.Headers.GetValues("X-Vortex-Service-Key").ToString();
            req.Headers.TryGetValues("X-Vortex-Service-Key", out var ks);
            seenKey = ks is null ? null : string.Join("", ks);
            req.Headers.TryGetValues("X-Company-Id", out var cs);
            seenCompany = cs is null ? null : string.Join("", cs);
            req.Headers.TryGetValues("X-Correlation-Id", out var corrs);
            seenCorr = corrs is null ? null : string.Join("", corrs);

            if (calls == 1)
                return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable) { Content = new StringContent("busy") };

            var payload = new TelemetryUnitPositionDto("T-101", "Simulator", 25.68, -100.31, 80, 90, 12000, 75, 1300, 88, true, DateTime.UtcNow);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
            };
        });

        var opts = new IntegrationsOptions
        {
            Mode = IntegrationServiceMode.HttpMicroservice,
            ServiceKey = "test-internal-service-key",
            MaxRetries = 2,
            Telemetry = new IntegrationEndpointOptions { BaseUrl = "http://localhost:5101", Provider = "Simulator" }
        };

        var httpBase = new IntegrationHttpClientBase(new HttpClient(handler), MakeOpts(opts), NullLogger<IntegrationHttpClientBase>.Instance);
        var client = new TelemetryIntegrationClient(httpBase, new TelemetrySyncRequestValidator(), new TelemetryWebhookPingRequestValidator());

        var res = await client.GetUnitPositionAsync(7, "T-101", "Simulator");
        res.IsSuccess.Should().BeTrue();
        calls.Should().Be(2);
        seenKey.Should().Be("test-internal-service-key");
        seenCompany.Should().Be("7");
        seenCorr.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task DisabledMode_FailsExplicitly()
    {
        var opts = new IntegrationsOptions
        {
            Mode = IntegrationServiceMode.InProcessSimulator,
            Maps = new IntegrationEndpointOptions { Enabled = false }
        };
        var httpBase = new IntegrationHttpClientBase(new HttpClient(), MakeOpts(opts), NullLogger<IntegrationHttpClientBase>.Instance);
        var maps = new MapsRoutingIntegrationClient(httpBase, new MapsRouteRequestValidator(), new MapsReverseGeocodeRequestValidator(), new MapsTollEstimateRequestValidator());
        var res = await maps.ReverseGeocodeAsync(new MapsReverseGeocodeRequest(1, 25.68, -100.31));
        res.IsFailure.Should().BeTrue();
        res.ErrorCode.Should().Be("INTEGRATION_DISABLED");
    }

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(responder(request));
    }

    private sealed class StaticOptionsMonitor<T>(T value) : IOptionsMonitor<T>
    {
        public T CurrentValue => value;
        public T Get(string? name) => value;
        public IDisposable? OnChange(Action<T, string?> listener) => null;
    }
}
