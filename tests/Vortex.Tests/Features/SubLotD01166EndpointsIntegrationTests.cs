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
public class SubLotD01166EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01166EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _client.Timeout = TimeSpan.FromMinutes(3);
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
        anon.Timeout = TimeSpan.FromMinutes(3);

        (await anon.GetAsync("/api/v1/treasury/accounts/team-settlements/TOK-1?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/settlement-deductions-detail?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/trip-settlement-margin-bi?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/operator-settlements-summary?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/settlement-payroll-sat-receipts?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/settlement-route-legs-payment?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L878ToL883_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        // L878: Team driver settlement B1
        var teamResp = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/team-settlements",
            new SaveTeamDriverSettlementCalculationLegacyRequest(
                0, CompanyOne, $"TOK-{suffix}", 10, "TITULAR", 0, "", "MXN", 1m,
                4000m, 0m, 500m, 0m, 600m, 0m, 200m, 0m, 100m, 0m, "501", "admin"));
        teamResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var teamDto = await teamResp.Content.ReadFromJsonAsync<TeamDriverSettlementReadOnlyLegacyDto>(JsonOptions);
        (await _client.PostAsync($"/api/v1/treasury/accounts/team-settlements/{teamDto!.Id}/generate?companyId=1&user=admin", null))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L879: Deductions detail
        (await _client.PostAsJsonAsync("/api/v1/treasury/accounts/settlement-deductions-detail",
            new UpsertSettlementDeductionDetailLegacyRequest(0, CompanyOne, 50, "TITULAR", "ANTICIPO", "Viaje", 500m, "", false, $"A-{suffix}", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L880: Margin BI
        (await _client.PostAsJsonAsync("/api/v1/fleet/units/trip-settlement-margin-bi",
            new UpsertTripSettlementMarginBiLegacyRequest(0, CompanyOne, $"ORD-{suffix}", "Client X", "MTY-LDO", 250m, 10000m, 7000m, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L881: Operator settlements summary
        (await _client.PostAsJsonAsync("/api/v1/treasury/accounts/operator-settlements-summary",
            new UpsertOperatorSettlementSummaryLegacyRequest(0, CompanyOne, $"LIQ-{suffix}", DateTime.UtcNow, "TITULAR", "KM", 800m, 22000m, 4200m, 500m, "MXN", "APLICADA", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L882: SAT receipts (bad missing UUID -> 400; stamped -> 200)
        (await _client.PostAsJsonAsync("/api/v1/treasury/accounts/settlement-payroll-sat-receipts",
            new UpsertSettlementPayrollSatReceiptLegacyRequest(0, CompanyOne, $"LIQ-{suffix}", "TITULAR", "", 3700m, "TIMBRADO", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await _client.PostAsJsonAsync("/api/v1/treasury/accounts/settlement-payroll-sat-receipts",
            new UpsertSettlementPayrollSatReceiptLegacyRequest(0, CompanyOne, $"LIQ-{suffix}", "TITULAR", Guid.NewGuid().ToString(), 3700m, "TIMBRADO", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L883: Route legs payment
        (await _client.PostAsJsonAsync("/api/v1/treasury/accounts/settlement-route-legs-payment",
            new UpsertOperatorSettlementRouteLegLegacyRequest(0, CompanyOne, 50, $"OA-{suffix}", "MTY", "SLW", 95m, true, 5000m, 14m, "PORCENTAJE", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
