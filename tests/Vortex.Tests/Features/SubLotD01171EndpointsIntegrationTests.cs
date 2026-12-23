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
public class SubLotD01171EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01171EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/treasury/accounts/petty-cash-authorizations?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/petty-cash-vouchers?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/petty-cash-confirmations?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/petty-cash-replenishment-history?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/petty-cash-replenishments?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/petty-cash-unreplenished?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L908ToL913_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var today = DateTime.UtcNow.Date;

        var authResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/petty-cash-authorizations",
            new SavePettyCashMovementAuthLegacyRequest(CompanyOne, $"A-{suffix}", "CAJA MTY", "Juan", "Viatico", 650m, today, "PENDIENTE", "Obs", "admin"));
        authResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var authDto = await authResp.Content.ReadFromJsonAsync<PettyCashMovementAuthLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/petty-cash-authorizations/decide",
            new BatchPettyCashDecisionLegacyRequest(CompanyOne, [authDto!.Id], true, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var vouchResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/petty-cash-vouchers",
            new SavePettyCashVoucherClearanceLegacyRequest(CompanyOne, $"V-{suffix}", 1, "CAJA MTY", "Luis", "Caseta", 1000m, 700m, today, today, null, "AUTORIZADO", "POL-1", "admin"));
        vouchResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var vouchDto = await vouchResp.Content.ReadFromJsonAsync<PettyCashVoucherClearanceLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/petty-cash-vouchers/execute-action",
            new ExecutePettyCashClearanceActionLegacyRequest(CompanyOne, vouchDto!.Id, "DESCONTAR", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/treasury/accounts/petty-cash-vouchers?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var confResp = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/petty-cash-confirmations",
            new SavePettyCashDeliveryConfirmationLegacyRequest(CompanyOne, $"C-{suffix}", "CAJA MTY", "Mario", "Peaje", 450m, today, "AUTORIZADO", "admin"));
        confResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var confDto = await confResp.Content.ReadFromJsonAsync<PettyCashDeliveryConfirmationLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/petty-cash-confirmations/decide",
            new DecidePettyCashDeliveryLegacyRequest(CompanyOne, confDto!.Id, true, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var histResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/petty-cash-replenishment-history",
            new SavePettyCashReplenishmentHistoryLegacyRequest(CompanyOne, $"H-{suffix}", "CAJA MTY", $"B-{suffix}", "Mario", 450m, today, "PENDIENTE", "admin"));
        histResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var histDto = await histResp.Content.ReadFromJsonAsync<PettyCashReplenishmentHistoryLegacyDto>(JsonOptions);
        (await _client.PostAsync($"/api/v1/treasury/accounts/petty-cash-replenishment-history/{histDto!.Id}/decide?authorize=true&companyId=1", null))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var qResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/petty-cash-replenishments",
            new SavePettyCashReplenishmentQueueLegacyRequest(CompanyOne, $"R-{suffix}", "CAJA MTY", "Carlos", "Compra", 900m, today, "AUTORIZADO", "admin"));
        qResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var qDto = await qResp.Content.ReadFromJsonAsync<PettyCashReplenishmentQueueLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/petty-cash-replenishments/batch",
            new GeneratePettyCashReplenishmentBatchLegacyRequest(CompanyOne, [qDto!.Id], true, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/treasury/accounts/petty-cash-unreplenished?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
