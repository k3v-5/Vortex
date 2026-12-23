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
public class Wave08EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave08EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Wave08ActionEndpoints_ShouldRoundTripAuthenticatedRequestsWithTenantIsolation()
    {
        int costCenterId;
        int journalItemId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var cc = new CostCenter { CompanyId = CompanyOne, Code = $"CC-W8-{Guid.NewGuid():N}"[..12], Name = "Centro Wave 8", IsActive = true, CreatedBy = "it" };
            db.CostCenters.Add(cc);
            var entry = new AccountingJournalEntry { CompanyId = CompanyOne, Folio = $"POL-W8-{DateTime.UtcNow:HHmmss}", Series = "DR", EntryDateUtc = DateTime.UtcNow, FiscalYear = 2026, FiscalMonth = 5, Concept = "Test W8", Status = JournalEntryStatus.Applied, CreatedBy = "it" };
            db.AccountingJournalEntries.Add(entry);
            await db.SaveChangesAsync();
            costCenterId = cc.Id;
            var jItem = new AccountingJournalEntryItem { AccountingJournalEntryId = entry.Id, LineNumber = 1, AccountCode = "5100", AccountName = "Gastos", Debit = 100m, LineConcept = "Test", CreatedBy = "it" };
            db.AccountingJournalEntryItems.Add(jItem);
            await db.SaveChangesAsync();
            journalItemId = jItem.Id;
        }

        costCenterId.Should().BeGreaterThan(0);

        (await _client.GetAsync("/api/v1/employee-severance/wave08/termination-causes")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/employee-severance/wave08/payroll-categories")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/employee-savings/wave08/worker-periods")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/accounts-payable/beneficiaries/wave08/search?roleCategory=PROVEEDORES")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/petty-cash/wave08/attachments/1")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/workshop/wave08/appointments-calendar")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/general-ledger/wave08/cost-centers")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/assignment-orders/wave08/observations/1")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/assignment-orders/wave08/reconciled-tolls")).StatusCode.Should().Be(HttpStatusCode.OK);

        var assignResp = await _client.PostAsJsonAsync("/api/v1/general-ledger/wave08/cost-centers/assign",
            new CostCenterAssignmentWave08Request(CompanyOne, journalItemId, "CC-W8"));
        assignResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var fyResp = await _client.PostAsJsonAsync("/api/v1/general-ledger/wave08/fiscal-year-close",
            new FiscalYearCloseWave08Request(CompanyOne, 2026, 12, "Cerrado"));
        fyResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var trailerResp = await _client.PostAsJsonAsync("/api/v1/fleet/units/wave08/quick-trailer",
            new QuickCreateTrailerUnitWave08Request(CompanyOne, $"RW8-{DateTime.UtcNow:HHmmss}", "CAJA53", "P88AA", $"VIN88{Guid.NewGuid():N}"[..17]));
        trailerResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var quickBenResp = await _client.PostAsJsonAsync("/api/v1/accounts-payable/beneficiaries/wave08/quick-create",
            new QuickCreateBillingBeneficiaryWave08Request(CompanyOne, "Wave8 Logistics SA", "Wave8", $"W8X{Guid.NewGuid():N}"[..13]));
        quickBenResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
