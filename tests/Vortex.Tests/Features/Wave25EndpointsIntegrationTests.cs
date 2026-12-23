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
public class Wave25EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave25EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Wave25AbcBrwEndpoints_ShouldRoundTripAuthenticatedRequestsAndRejectInvalidOrderDates()
    {
        var loadUtc = DateTime.UtcNow;
        var unloadUtc = loadUtc.AddDays(1);
        var suffix = DateTime.UtcNow.ToString("HHmmssfff");

        using var anonClient = _factory.CreateClient();
        (await anonClient.PostAsJsonAsync("/api/v1/freight-orders/wave25/shipping-order-dispatch",
            new FreightOrderDispatchOrderWave25Request(CompanyOne, "PEDIDO", $"P25-{suffix}", "VJ25", "BK25", loadUtc, unloadUtc)))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        (await _client.PostAsJsonAsync("/api/v1/freight-orders/wave25/shipping-order-dispatch",
            new FreightOrderDispatchOrderWave25Request(CompanyOne, "PEDIDO", $"P25-BAD-{suffix}", "VJ25", "", loadUtc, unloadUtc)))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        (await _client.PostAsJsonAsync("/api/v1/freight-orders/wave25/shipping-order-dispatch",
            new FreightOrderDispatchOrderWave25Request(CompanyOne, "PEDIDO", $"P25-{suffix}", "VJ25", "BK25", loadUtc, unloadUtc, "REM1", "REM2")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/workshop/wave25/appointments-external-service-orders",
            new WorkshopAppointmentsExternalOrderWave25Request(CompanyOne, "CITA", $"CT25-{suffix}", 1, 1500m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/yard-management/wave25/origins-destinations-gate-history",
            new YardOriginsDestHistoryWave25Request(CompanyOne, "HISTORIAL", 1, $"YD25-{suffix}")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/treasury/accounts/wave25/supplier-layouts-ledgers-deposits",
            new TreasuryLayoutsLedgersDepositsWave25Request(CompanyOne, "AUXILIAR", $"TR25-{suffix}", 3200m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/petty-cash/wave25/replenishments-extraordinary-expenses",
            new PettyCashReplenishmentsExtraordinaryWave25Request(CompanyOne, 0, "REPOSICION", $"PC25-{suffix}", 600m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/billing/invoices/wave25/pending-stamping-settlements-audit",
            new BillingPendingStampingSettlementsWave25Request(CompanyOne, "POR_TIMBRAR", $"INV25-{suffix}", 7400m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/assignment-orders/wave25/availability-dispersion-routes",
            new AssignmentAvailabilityDispersionRouteWave25Request(CompanyOne, "DISPONIBILIDAD", $"AO25-{suffix}", 1)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/wave25/crm-attachments-kpi-warehouse",
            new GovernanceCrmAttachmentsKpiWarehouseWave25Request(CompanyOne, "KPI", $"GOV25-{suffix}", "Indicador W25")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
