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
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01152EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01152EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Endpoints_UnauthenticatedRequests_ShouldReturnUnauthorized()
    {
        using var anon = _factory.CreateClient();

        (await anon.GetAsync("/api/v1/executive-bi/satellite-custodies"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/billing/invoices/transit-damages"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/executive-bi/crm-dashboard"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/direct-bank-deposits"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/api-file-downloads"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/executive-bi/sat-bulk-downloads"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L794ToL799_HttpEndpoints_ShouldValidateBadInputAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        // FluentValidation 400 checks
        var badCustody = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/satellite-custodies",
            new UpsertSatellitePatrimonialCustodyLegacyRequest(CompanyOne, null, "", "BIT", "T1", "Drv", "Co", "G1", "GPS", null, "O", "D", DateTime.UtcNow, 100m, "ACTIVA", null, "admin"));
        badCustody.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var badSat = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/sat-bulk-downloads",
            new SubmitSatBulkDownloadLegacyRequest(CompanyOne, "BAD", "Recibidos", "CFDI", DateTime.UtcNow, DateTime.UtcNow, "admin"));
        badSat.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // L794: Satellite custody
        var custResp = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/satellite-custodies",
            new UpsertSatellitePatrimonialCustodyLegacyRequest(CompanyOne, null, $"CST-{suffix}", $"BIT-{suffix}", "T-10", "Luis", "Escolta SA", "Guardia", "GPS", null, "MTY", "QRO", DateTime.UtcNow, 3200m, "ACTIVA", "OK", "admin"));
        custResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L795: Transit damage
        var dmgResp = await _client.PostAsJsonAsync(
            "/api/v1/billing/invoices/transit-damages",
            new RegisterVehicleTransitDamageLegacyRequest(CompanyOne, "Nissan", "BAJIO", 100, $"BIT-{suffix}", null, "M-1", "Op", $"3N1AB{suffix}1234", "Sentra", "Operativo", "Cofre", "Rayon", "Leve", "Frontal", "Cofre", "Piedra", 500m, "admin"));
        dmgResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L796: CRM Dashboard Goal + Get
        var dashGoalResp = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/crm-dashboard/goals",
            new SaveCrmExecutiveDashboardGoalLegacyRequest(CompanyOne, DateTime.UtcNow.Year, DateTime.UtcNow.Month, 120000m, 10, 20, "Meta mes", "admin"));
        dashGoalResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L797: Direct bank deposit + pay
        var depResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/direct-bank-deposits",
            new CreateTreasuryDirectDepositLegacyRequest(CompanyOne, $"Prov-{suffix}", "012180009988776655", "Sol", DateTime.UtcNow, 9500m, "admin"));
        depResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var depDto = await depResp.Content.ReadFromJsonAsync<TreasuryDirectDepositLegacyDto>(JsonOptions);

        var payResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/direct-bank-deposits/pay",
            new ExecuteTreasuryDirectDepositPaymentLegacyRequest(CompanyOne, depDto!.Id, "CTA-BBVA-01", "admin"));
        payResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L798: APIFiles queue
        var apiFileResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/api-file-downloads",
            new QueueApiFileDownloadLegacyRequest(CompanyOne, $"TOK-{suffix}", "CFDI", "admin", "https://files.vortex.local", "VTX01", true, "admin"));
        apiFileResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L799: SAT Bulk download
        var satResp = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/sat-bulk-downloads",
            new SubmitSatBulkDownloadLegacyRequest(CompanyOne, "VTX180101AAA", "Recibidos", "CFDI", DateTime.UtcNow.AddDays(-5), DateTime.UtcNow, "admin"));
        satResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
