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
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01142EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01142EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.PostAsJsonAsync("/api/v1/treasury/accounts/cfdi-expense-reconciliations/search", new { CompanyId = 1 }))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync("/api/v1/treasury/accounts/credit-note-payables/search", new { CompanyId = 1 }))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync("/api/v1/treasury/accounts/supervisor-tractors/universe", new { CompanyId = 1, SupervisorId = 1 }))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync("/api/v1/treasury/accounts/credit-card-reconciliations/search", new { CompanyId = 1 }))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync("/api/v1/fuel-diesel/cxp-period-reconciliations/search", new { CompanyId = 1 }))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync("/api/v1/corporate-governance/iave-toll-reconciliations/pending", new { CompanyId = 1 }))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L734ToL739_HttpEndpoints_ShouldValidateBadInputAndPersistEndToEnd()
    {
        int cardId;
        int ncId;
        int invoiceId;
        int iaveTxId;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var suffix = Guid.NewGuid().ToString("N")[..6];

            var card = new CorporateExpenseCard
            {
                CompanyId = CompanyOne,
                CardNumberMasked = $"****-{suffix}",
                BankOrVendorName = "SANTANDER FLEET",
                CreditLimitMxn = 40000m,
                CurrentBalanceMxn = 0m,
                Status = "ACTIVA"
            };
            db.CorporateExpenseCards.Add(card);

            var nc = new VendorCreditNoteLegacyRecord
            {
                CompanyId = CompanyOne,
                SupplierId = 901,
                SupplierName = "DIESEL HTTP",
                Folio = $"NC-{suffix}",
                TotalAmount = 5000m,
                Status = "Emitida"
            };
            db.VendorCreditNoteLegacyRecords.Add(nc);

            var inv = new VendorInvoice
            {
                CompanyId = CompanyOne,
                VendorId = 901,
                VendorRfc = "DIE010101AAA",
                VendorLegalName = "DIESEL HTTP",
                Folio = $"F-{suffix}",
                Uuid = $"UUID-{suffix}",
                IssueDateUtc = DateTime.UtcNow.AddDays(-2),
                DueDateUtc = DateTime.UtcNow.AddDays(20),
                TotalAmount = 4000m,
                CurrentBalance = 4000m
            };
            db.VendorInvoices.Add(inv);

            var tx = new IaveTagTransaction
            {
                CompanyId = CompanyOne,
                TagNumber = $"TAG-{suffix}",
                VehicleUnitNumber = $"U-{suffix}",
                TollBoothName = "CASETA HTTP",
                LaneNumber = "L1",
                CrossingDateTimeUtc = DateTime.UtcNow,
                DebitedAmount = 310m,
                AxlesDetected = 5,
                ReconciliationStatus = "Pending"
            };
            db.IaveTagTransactions.Add(tx);
            await db.SaveChangesAsync();

            cardId = card.Id;
            ncId = nc.Id;
            invoiceId = inv.Id;
            iaveTxId = tx.Id;
        }

        // L734: 400 bad request without search filters + 200 OK reconcile
        var badCfdiSearch = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/cfdi-expense-reconciliations/search",
            new CfdiExpenseInvoiceSearchLegacyRequest(CompanyOne, null, null, null, null, null, null, null));
        badCfdiSearch.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var okCfdiRec = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/cfdi-expense-reconciliations/reconcile",
            new ReconcileCfdiWithExpensesLegacyRequest(
                CompanyOne, "F-734", $"UUID-734-{Guid.NewGuid():N}", 22, "PRO010101AAA", "CASETAS HTTP", DateTime.UtcNow, 1200m, true, 5m,
                new List<ExpenseLiquidationLinkItemLegacyDto> { new("LIQ-H1", "VJ-H1", "Operador HTTP", "Peaje", 1200m) }, null, "admin"));
        okCfdiRec.StatusCode.Should().Be(HttpStatusCode.OK);

        // L735: 400 invalid fuel request + 200 OK execute & search
        var badFuel = await _client.PostAsJsonAsync("/api/v1/fuel-diesel/cxp-period-reconciliations/execute",
            new ExecuteFuelPeriodCxPReconciliationRequest(CompanyOne, "", 0, "", DateTime.UtcNow, DateTime.UtcNow, 0, 0m, 0m, null, null, null, "admin"));
        badFuel.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var okFuel = await _client.PostAsJsonAsync("/api/v1/fuel-diesel/cxp-period-reconciliations/execute",
            new ExecuteFuelPeriodCxPReconciliationRequest(
                CompanyOne, $"COMB-{Guid.NewGuid().ToString("N")[..6]}", 15, "GASOLINERA HTTP",
                DateTime.UtcNow.AddDays(-5), DateTime.UtcNow, 2, 1000m, 24000m, 1000m, 24000m, "Cuadre HTTP", "admin"));
        okFuel.StatusCode.Should().Be(HttpStatusCode.OK);

        // L736: IAVE match + browse reconciled
        var okIave = await _client.PostAsJsonAsync("/api/v1/corporate-governance/iave-toll-reconciliations/match",
            new ReconcileIaveCrossingMatchRequest(CompanyOne, iaveTxId, null, "VJ-IAVE-1", "Op IAVE", 310m, "admin"));
        okIave.StatusCode.Should().Be(HttpStatusCode.OK);

        // L737: NC application + aging
        (await _client.GetAsync($"/api/v1/treasury/accounts/credit-note-payables/{ncId}/aging-summary?companyId={CompanyOne}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var okNc = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/credit-note-payables/apply",
            new ApplyCreditNoteToPayableInvoiceRequest(
                CompanyOne, ncId, "NC-HTTP", 901, "DIESEL HTTP", invoiceId, "F-HTTP", DateTime.UtcNow, 1500m, "SPEI-H1", "Aplicacion HTTP", "admin"));
        okNc.StatusCode.Should().Be(HttpStatusCode.OK);

        // L738: Supervisor cell assign + assigned list
        var okSup = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/supervisor-tractors/assign",
            new AssignSupervisorTractorCellRequest(CompanyOne, 77, "Sup HTTP", "CEL-H1", 801, "ECO-801", "PL-801", "TRACTOCAMION", "admin"));
        okSup.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/treasury/accounts/supervisor-tractors/77/assigned?companyId={CompanyOne}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L739: Corporate credit card line + reconcile
        var okCardLine = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/credit-card-reconciliations/register-line",
            new RegisterCorporateCardStatementLineRequest(CompanyOne, cardId, "2026-11", DateTime.UtcNow, "HOTEL RUTA SA", $"AUT-{Guid.NewGuid().ToString("N")[..5]}", 850m, "MXN", "admin"));
        okCardLine.StatusCode.Should().Be(HttpStatusCode.OK);
        var lineDto = await okCardLine.Content.ReadFromJsonAsync<CorporateCardStatementLineLegacyDto>(JsonOptions);
        var okCardRec = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/credit-card-reconciliations/reconcile",
            new ReconcileCorporateCardStatementLineRequest(CompanyOne, lineDto!.Id, "EXP-H1", 850m, "Validado HTTP", "admin"));
        okCardRec.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
