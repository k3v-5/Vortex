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
public class SubLotD01181EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01181EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/billing-cfdi/pending-orders-invoicing?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/billing-cfdi/pending-b1-orders?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/user-permissions?companyId=1&userLogin=admin")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/user-group-permissions?companyId=1&userLogin=admin")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/normative-compliance/permits/legacy-browse?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/deleted-vin-search?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01181ScreensEndToEnd()
    {
        var today = DateTime.UtcNow.Date;
        int seededAccountId;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var acc = new CorporateBankAccount
            {
                CompanyId = CompanyOne,
                AccountNumber = "D01181-9988",
                BankName = "Banorte Test",
                Currency = "MXN",
                IsActive = true
            };
            db.CorporateBankAccounts.Add(acc);
            db.SctRegulatoryPermits.Add(new SctRegulatoryPermit
            {
                CompanyId = CompanyOne,
                PermitFolio = "SCT-D01181-01",
                PermitType = "AUTOTRANSPORTE_FEDERAL_CARGA",
                EconomicNumber = "TR-181",
                Status = "VENCIDO",
                IssuedDateUtc = today.AddYears(-2),
                ExpirationDateUtc = today.AddDays(-2)
            });
            await db.SaveChangesAsync();
            seededAccountId = acc.Id;
        }

        // L968
        var saveDraft = await _client.PostAsJsonAsync("/api/v1/billing-cfdi/pending-orders-invoicing",
            new SaveConsolidatedOrderInvoiceDraftLegacyRequest(null, 1, "501", 501, 10, "Cliente HTTP", "", "F", true, "admin"));
        saveDraft.StatusCode.Should().Be(HttpStatusCode.OK);
        var draft = await saveDraft.Content.ReadFromJsonAsync<ConsolidatedOrderInvoiceDraftLegacyDto>(JsonOptions);
        await _client.PostAsJsonAsync("/api/v1/billing-cfdi/pending-orders-invoicing/concepts",
            new AddConsolidatedInvoiceConceptLegacyRequest(1, draft!.Id, null, "78101800", "E48", "Flete", "02", 1m, 5000m, 16m, 4m, 0m, 0m, "admin"));
        var genDraft = await _client.PostAsJsonAsync("/api/v1/billing-cfdi/pending-orders-invoicing/generate",
            new GenerateConsolidatedOrderInvoiceLegacyRequest(1, draft.Id, new[] { 501 }, "F", true, "admin"));
        genDraft.StatusCode.Should().Be(HttpStatusCode.OK);
        (await genDraft.Content.ReadFromJsonAsync<ConsolidatedOrderInvoiceDraftLegacyDto>(JsonOptions))!.Status.Should().Be("FACTURADO");

        // L969
        var saveB1 = await _client.PostAsJsonAsync("/api/v1/billing-cfdi/pending-b1-orders",
            new SavePendingBillingB1OrderLegacyRequest(null, 1, true, 881, "ORD-881", 12, "Client LLC", "USA", "CARGA", today, "PENDIENTES", false, true, "pod881.pdf", 1800m, "admin"));
        var b1Dto = await saveB1.Content.ReadFromJsonAsync<PendingBillingB1OrderLegacyDto>(JsonOptions);
        var genB1 = await _client.PostAsJsonAsync("/api/v1/billing-cfdi/pending-b1-orders/generate-usa-invoices",
            new GenerateUsaInvoicesB1LegacyRequest(1, new[] { b1Dto!.Id }, "admin"));
        genB1.StatusCode.Should().Be(HttpStatusCode.OK);
        (await genB1.Content.ReadFromJsonAsync<GenerateUsaInvoicesB1ResultLegacyDto>(JsonOptions))!.GeneratedCount.Should().Be(1);

        // L970
        var assignBank = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/user-permissions/assign",
            new ModifyUserBankAccountPermissionsLegacyRequest(1, "http_user", new[] { seededAccountId }, false, "admin"));
        assignBank.StatusCode.Should().Be(HttpStatusCode.OK);
        (await assignBank.Content.ReadFromJsonAsync<ModifyUserBankAccountPermissionsResultLegacyDto>(JsonOptions))!.AssignedAccounts
            .Should().Contain(a => a.CorporateBankAccountId == seededAccountId);

        // L971
        var grpResp = await _client.PostAsJsonAsync("/api/v1/corporate-governance/user-group-permissions/groups",
            new CreateSecurityGroupDirectoryLegacyRequest(1, "G181", "Grupo D01181", "HTTP Test", "admin"));
        var grp = await grpResp.Content.ReadFromJsonAsync<SecurityGroupDirectoryLegacyDto>(JsonOptions);
        await _client.PostAsJsonAsync("/api/v1/corporate-governance/user-group-permissions/assign",
            new ModifyUserGroupPermissionsLegacyRequest(1, "http_src", new[] { grp!.Id }, false, true, "admin"));
        var dupResp = await _client.PostAsJsonAsync("/api/v1/corporate-governance/user-group-permissions/assign",
            new ModifyUserGroupPermissionsLegacyRequest(1, "http_src", new[] { grp.Id }, false, true, "admin"));
        dupResp.StatusCode.Should().Be(HttpStatusCode.Conflict);

        // L972 & L973
        var sctResp = await _client.GetFromJsonAsync<SctPermitsLegacyBrowseResultDto>(
            "/api/v1/normative-compliance/permits/legacy-browse?companyId=1&economicNumber=TR-181&onlyExpired=true", JsonOptions);
        sctResp!.ExpiredCount.Should().BeGreaterThanOrEqualTo(1);

        await _client.PostAsJsonAsync("/api/v1/fleet/units/deleted-vin-search",
            new SaveDeletedUnitVinLegacyRequest(null, 1, 901, "3AKJHHDR8KSKM1819", "TR-901", 2021, "Cascadia", "Freightliner", "Baja", "admin"));
        var vinList = await _client.GetFromJsonAsync<DeletedUnitVinLegacyDto[]>(
            "/api/v1/fleet/units/deleted-vin-search?companyId=1&vin=KSKM1819", JsonOptions);
        vinList!.Should().ContainSingle(v => v.Vin == "3AKJHHDR8KSKM1819");
    }
}
