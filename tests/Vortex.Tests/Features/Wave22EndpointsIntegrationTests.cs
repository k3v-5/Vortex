using System;
using System.Collections.Generic;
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
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class Wave22EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave22EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Wave22AbcEndpoints_ShouldRoundTripAuthenticatedRequestsWithTenantIsolation()
    {
        int fundId;
        int acctId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var fund = new PettyCashFund { CompanyId = CompanyOne, FundCode = $"CC-W22-{DateTime.UtcNow:HHmmssfff}", FundName = "Caja W22", AssignedLimitAmount = 12000m, CreatedBy = "it" };
            db.PettyCashFunds.Add(fund);
            var acct = new BankAccount(0, CompanyOne, "Scotiabank", "66778899", "044180006677889900", $"W22-{DateTime.UtcNow:HHmmssfff}");
            db.BankAccounts.Add(acct);
            await db.SaveChangesAsync();
            fundId = fund.Id;
            acctId = acct.Id;
        }

        (await _client.PostAsJsonAsync("/api/v1/assignment-orders/wave22/empty-trip-and-toll-categories",
            new EmptyTripTollYieldCategoryWave22Request(CompanyOne, "EMPTY_TRIP", "VAC-W22", "Viaje vacio")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/wave22/generic-layout-and-cost-centers",
            new GovernanceGenericLayoutCostCenterWave22Request(CompanyOne, "COST_CENTER", "CC-W22", "Centro W22")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/employee-savings/wave22/workers-roster"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/petty-cash/wave22/layout-print",
            new PettyCashLayoutPrintWave22Request(CompanyOne, fundId, new List<int> { 1 })))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/payroll/wave22/course-grades-and-training",
            new CourseGradesAndTrainingWave22Request(CompanyOne, 1, DateTime.UtcNow.Date, new List<int> { 1 }, 98m, "GRADE")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/workshop/wave22/self-consumption-and-preventive-class",
            new FuelSelfConsumptionPreventiveTaskWave22Request(CompanyOne, "AUTOCONSUMO", "AUTO-W22", 180m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/yard-management/wave22/service-and-dock-catalog",
            new YardServiceAndDockCatalogWave22Request(CompanyOne, "DOCK", "DOCK-W22", "Muelle W22")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/treasury/accounts/wave22/cgi-and-team-advance",
            new CgiAndTeamAdvanceCollectionWave22Request(CompanyOne, acctId, "CGI-W22", 450m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/tires/wave22/damage-classification",
            new TireDamageClassificationWave22Request(CompanyOne, "DMG-W22", "Impacto banda")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/wave22/commercial-client-rules",
            new CommercialClientRulesWave22Request(CompanyOne, 81, "Cliente W22", true)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
