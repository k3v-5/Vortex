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
public class SubLotD01172EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01172EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/fleet/units/petty-cash-replenishment-requests?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/executive-bi/petty-cash-replenishment-releases?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/bank-movements?companyId=1&accountCode=BBVA1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/hostler-yard-movements?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/international-transfer-legs?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L914ToL919_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var num = Math.Abs(suffix.GetHashCode()) % 9000 + 1000;
        var monthStart = new DateTime(2026, 11, 1);
        var monthEnd = new DateTime(2026, 11, 30);

        var solResp = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/petty-cash-replenishment-requests",
            new SavePettyCashReplenishmentRequestLegacyRequest(CompanyOne, $"S-{suffix}", 1, "CAJA MTY", "Juan", 750m, DateTime.UtcNow.Date, "COMPROBADO", "admin"));
        solResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var solDto = await solResp.Content.ReadFromJsonAsync<PettyCashReplenishmentRequestLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/petty-cash-replenishment-requests/submit",
            new SubmitPettyCashReplenishmentRequestsLegacyRequest(CompanyOne, [solDto!.Id], "TRANSFERENCIA", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/fleet/units/petty-cash-replenishment-requests?companyId=1&status=TODOS"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var relResp = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/petty-cash-replenishment-releases",
            new SavePettyCashReplenishmentReleaseLegacyRequest(CompanyOne, $"R-{suffix}", "CAJA MTY", "Mario", 1500m, DateTime.UtcNow.Date, "ACTIVO", "admin"));
        relResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var relDto = await relResp.Content.ReadFromJsonAsync<PettyCashReplenishmentReleaseLegacyDto>(JsonOptions);
        (await _client.PostAsync($"/api/v1/executive-bi/petty-cash-replenishment-releases/{relDto!.Id}/decide?authorize=true&companyId=1", null))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsync($"/api/v1/executive-bi/petty-cash-replenishment-releases/{relDto.Id}/unauthorize?companyId=1", null))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var bkResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/bank-movements",
            new SaveBankLedgerMovementLegacyRequest(
                CompanyOne, $"CTA-{suffix}", "CLABE-2", "TRANSFERENCIA", 1, "Ingreso flete", "Cliente", $"REF-{suffix}", 10, monthStart.AddDays(4), 5000m, 0m, 2500m, "POL-9", "Activa", 1, "admin"));
        bkResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var bkDto = await bkResp.Content.ReadFromJsonAsync<BankLedgerMovementLegacyDto>(JsonOptions);
        (await _client.PutAsJsonAsync(
            $"/api/v1/treasury/accounts/bank-movements-edit/{bkDto!.Id}?companyId=1",
            new SaveBankLedgerMovementLegacyRequest(
                CompanyOne, $"CTA-{suffix}", "CLABE-2", "TRANSFERENCIA", 1, "Ingreso editado", "Cliente", $"REF-{suffix}", 10, monthStart.AddDays(4), 5000m, 0m, 3000m, "POL-9", "Activa", 1, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/bank-movements/statement-pdf",
            new AttachBankStatementPdfLegacyRequest(CompanyOne, $"CTA-{suffix}", monthStart, monthEnd, "edo.pdf", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/treasury/accounts/bank-movements?companyId=1&accountCode=CTA-{suffix}&startDateUtc=2026-11-01&endDateUtc=2026-11-30"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.DeleteAsync($"/api/v1/treasury/accounts/bank-movements/statement-pdf?companyId=1&accountCode=CTA-{suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/hostler-yard-movements",
            new SaveInternalYardHostlerMovementLegacyRequest(
                CompanyOne, $"HST-{suffix}", "PATIO NLD", "REM-10", "A1", "B2", "ML-1", "Op", "ANDEN", "SOLICITADO", "NORMAL", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/fleet/units/hostler-yard-movements?companyId=1&search={suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var legResp = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/international-transfer-legs",
            new SaveInternationalTransferLegLegacyRequest(
                CompanyOne, num, "R1", "R2", 1, "NLD", 2, "LRD", 50, "Cruce Puente", DateTime.UtcNow.AddHours(-1), "admin"));
        legResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var legDto = await legResp.Content.ReadFromJsonAsync<InternationalTransferMovementLegLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/international-transfer-legs/complete",
            new CompleteInternationalTransferLegLegacyRequest(CompanyOne, legDto!.Id, DateTime.UtcNow, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
