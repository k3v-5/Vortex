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
public class SubLotD01158EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01158EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/crm-companies?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/warehouse-purchase-entries?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/settlement-receipt-emails?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/permit-carrier-equipment?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/cost-center-specifications?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/income-statement-report?companyId=1&reportConfigId=1&periodYear=2026&periodMonth=11"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L830ToL835_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        (await _client.PostAsJsonAsync("/api/v1/treasury/accounts/settlement-receipt-emails/send",
            new SendSettlementReceiptsEmailLegacyRequest(CompanyOne, [], "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        (await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/crm-companies",
            new SaveCrmCompanyDirectoryLegacyRequest(CompanyOne, 0, $"Emp {suffix}", null, null, 1, "CLIENTE", null, null, null, null, null, null, "ACTIVA", null, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/warehouse-purchase-entries",
            new UpsertWarehousePurchaseEntryLegacyRequest(CompanyOne, $"OC-{suffix}", "Prov", $"P-{suffix}", "Banda", "T1", 1, "Central", null, DateTime.UtcNow, 5m, 2m, "PARCIAL", false, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/corporate-governance/warehouse-purchase-entries?companyId=1&purchaseOrderFolio=OC-{suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync("/api/v1/treasury/accounts/settlement-receipt-emails",
            new UpsertSettlementReceiptEmailLegacyRequest(CompanyOne, 910, $"LIQ-{suffix}", 12, 3, "Luis", "luis@vortex.mx", DateTime.UtcNow, null, true, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/treasury/accounts/settlement-receipt-emails/send",
            new SendSettlementReceiptsEmailLegacyRequest(CompanyOne, [910], "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync("/api/v1/fleet/units/permit-carrier-equipment",
            new UpsertPermitCarrierEquipmentLegacyRequest(CompanyOne, $"PR-{suffix}", "PL12", "2025", "T3S2", "Raul", "LIC1", null, "GNP", "P1", DateTime.UtcNow.AddMonths(3), "ACTIVO", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync("/api/v1/treasury/accounts/cost-center-specifications",
            new UpsertCostCenterSpecificationLegacyRequest(CompanyOne, "BASE", 1, "Base Sur", $"CC-{suffix}", 45m, true, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync("/api/v1/treasury/accounts/income-statement-report",
            new UpsertIncomeStatementLineLegacyRequest(CompanyOne, 2, 0, 2026, 11, 20, $"C-{suffix}", "Fletes", "INGRESOS", "ESTADO DE RESULTADOS", 120000m, 100000m, 4000m, null, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/treasury/accounts/income-statement-report?companyId=1&reportConfigId=2&periodYear=2026&periodMonth=11&compareAgainstBudget=true"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
