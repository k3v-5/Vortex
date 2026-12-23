using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01169EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01169EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var seeder = scope.ServiceProvider.GetRequiredService<DataSeederService>();
            await seeder.SeedAsync();
        }

        var loginResp = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequestDto
        {
            Username = "admin",
            Password = "VortexDev2026!",
            CompanyId = CompanyOne
        });
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await loginResp.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOptions);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
        if (!_client.DefaultRequestHeaders.Contains("X-Company-Id"))
            _client.DefaultRequestHeaders.Add("X-Company-Id", CompanyOne.ToString());
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public async Task Endpoints_UnauthenticatedRequests_ShouldReturnUnauthorized()
    {
        using var anon = _factory.CreateClient();

        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/imported-invoice-clients?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/executive-bi/logistics-trip-modifications?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/assignment-order-containers?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/assignment-route-deviations?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/cold-chain-monitoring?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/billing/invoices/cfdi-stamping-monitor?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L896ToL901_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var num = Math.Abs(suffix.GetHashCode()) % 9000 + 1000;

        (await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/imported-invoice-clients",
            new ReassignImportedInvoiceClientLegacyRequest(
                CompanyOne, "F", num, $"UUID-{suffix}", 10, "XAXX010101000", "Anterior", 20, "NME920312ABC", $"Cliente {suffix}", "Cambio fiscal", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/commercial-agreements-pricing/imported-invoice-clients?companyId=1&search={suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/logistics-trip-modifications",
            new UpsertLogisticsTripTrackingLegacyRequest(
                CompanyOne, num, num, num, $"BIT-{suffix}", $"CP-{suffix}", "TR-10", "Operador", "MTY", "NLD", "CERRADO", false, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/logistics-trip-modifications/reopen",
            new ReopenLogisticsTripLegacyRequest(CompanyOne, num, "Reapertura HTTP", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/logistics-trip-modifications/permisionario",
            new UpdatePermisionarioEquipmentLegacyRequest(CompanyOne, num, num, "Op Perm", "UP-1", "R1", "R2", "Relevo HTTP", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/executive-bi/logistics-trip-modifications?companyId=1&search={suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var orderResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/assignment-order-containers",
            new SaveAssignmentOrderContainerEditLegacyRequest(
                CompanyOne, num, num, "TR-10", "DL-1", "RM-1", "RM-2", true, $"CNT{suffix}", "40HC", "SEL-1", "PED-1", 18500m, "EN_TRANSITO", true, "Obs", "admin"));
        orderResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var orderDto = await orderResp.Content.ReadFromJsonAsync<AssignmentOrderContainerEditLegacyDto>(JsonOptions);
        (await _client.PostAsync($"/api/v1/corporate-governance/assignment-order-containers/{orderDto!.Id}/rebuild-cartaporte?companyId=1", null))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/assignment-route-deviations",
            new SaveAssignmentRouteDeviationLegacyRequest(
                CompanyOne, num, $"VJ-{suffix}", "MTY-SLW", "MTY-PARRAS", "Desvio clima", 24m, 450m, 40, 20, 20, 0, false, "coord", null, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/assignment-route-deviations",
            new SaveAssignmentRouteDeviationLegacyRequest(
                CompanyOne, num, $"VJ-{suffix}", "MTY-SLW", "MTY-PARRAS", "Desvio clima", 24m, 450m, 40, 0, 20, 20, false, "coord", null, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/fleet/units/assignment-route-deviations?companyId=1&search={suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/cold-chain-monitoring",
            new RecordColdChainTemperatureLegacyRequest(
                CompanyOne, $"FO-{suffix}", $"THK-{suffix}", "TR-10", "RM-10", "Operador", "Lacteos", "REFRIGERADO", 2m, 7.5m, 75m, 2.5m, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/corporate-governance/cold-chain-monitoring?companyId=1&folio={suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/billing/invoices/cfdi-stamping-monitor",
            new RecordCfdiStampingAttemptLegacyRequest(
                CompanyOne, $"TX-{suffix}", $"F-{num}", "Finkok", DateTime.UtcNow, 145, "200", "TIMBRADO", string.Empty, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/billing/invoices/cfdi-stamping-monitor?companyId=1&search={suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
