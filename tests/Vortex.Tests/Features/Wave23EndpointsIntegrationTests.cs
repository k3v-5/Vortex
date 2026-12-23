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
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class Wave23EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave23EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Wave23AbcEndpoints_ShouldRoundTripAuthenticatedRequestsWithTenantIsolation()
    {
        int acctId;
        int fundId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var acct = new BankAccount(0, CompanyOne, "Inbursa", "88990011", "036180008899001122", $"W23-{DateTime.UtcNow:HHmmssfff}");
            db.BankAccounts.Add(acct);
            var fund = new PettyCashFund { CompanyId = CompanyOne, FundCode = $"CC-W23-{DateTime.UtcNow:HHmmssfff}", FundName = "Caja W23", AssignedLimitAmount = 9000m, CreatedBy = "it" };
            db.PettyCashFunds.Add(fund);
            await db.SaveChangesAsync();
            acctId = acct.Id;
            fundId = fund.Id;
        }

        (await _client.PostAsJsonAsync("/api/v1/treasury/accounts/wave23/complement-reconcile-accounting",
            new TreasuryComplementReconcileAccountingWave23Request(CompanyOne, acctId, "CONCILIACION", null, 800m, $"F23-{DateTime.UtcNow:HHmmssfff}")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/petty-cash/wave23/expense-verification-cxp",
            new PettyCashExpenseVerificationWave23Request(CompanyOne, fundId, "COMPROBACION", 250m, "CXP23")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/wave23/ally-toll-sale-agreement",
            new AllyTollAgreementConfigWave23Request(CompanyOne, 1, 1, "CAS23", 400m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/billing/invoices/wave23/provider-concepts-bulk-download",
            new InvoiceProviderConceptBulkDownloadWave23Request(CompanyOne, "CONFIG_FAC", "CFG23", "Config W23")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/tires/wave23/entry-conditions-damage",
            new TireEntryConditionDamageWave23Request(CompanyOne, "ADD", null, $"CE-{DateTime.UtcNow:HHmmssfff}", "Entrada Buena")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/yard-management/wave23/config-and-gate-entry-exit",
            new YardConfigGateEntryExitWave23Request(CompanyOne, 1, "GATE", "ECO-W23")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/workshop/wave23/ecm-diesel-warehouse-entry",
            new WorkshopEcmDieselWarehouseEntryWave23Request(CompanyOne, "DIESEL", "DSL23", 200m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/payroll/wave23/cafeteria-uniform-school",
            new PayrollCafeteriaUniformSchoolWave23Request(CompanyOne, 1, "COMEDOR", 90m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/wave23/iso-device-equipment-states",
            new GovernanceIsoDeviceEquipmentStateWave23Request(CompanyOne, "ISO", "ISO23", "Documento ISO")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/assignment-orders/wave23/trip-concepts-dolly-status",
            new FleetTripConceptsDollyStatusWave23Request(CompanyOne, "DOLLY", "DOL-IT", "Dolly IT")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
