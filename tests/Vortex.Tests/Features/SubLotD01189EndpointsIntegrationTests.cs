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
public class SubLotD01189EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01189EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync($"/api/v1/warehouse-inventory/legacy/invoice-parts/catalog?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/accounting-budget-and-xml-ledger/legacy/policy-regeneration/1?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/savings-and-loans/operator-agreements/batch-authorize?companyId={CompanyOne}", new BatchAuthorizeOperatorAgreementsLegacyRequest(CompanyOne, new[] { 1 }))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/car-hauler/legacy/vin-damages?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/equipment-checklists/legacy/tool-transfers/available?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/third-party-carriers/legacy/owner-order-links/candidates?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01189Screens()
    {
        long stockId;
        int invoiceId;
        int voucherId;
        int toolId;
        int ownerId;
        int orderId;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var stock = new WarehouseStockItem { CompanyId = CompanyOne, WarehouseStoreId = 1, WarehouseCode = "ALM-1", ProductId = 189, ProductCode = "REF-189", Description = "Banda Alternador", AvailableStock = 8m, AverageUnitCost = 120m, IsActive = true };
            var invoice = new BillingInvoiceMaster { CompanyId = CompanyOne, Series = "F", Folio = "F-189", ClientId = 1, ClientRfc = "XAXX010101000", ClientBusinessName = "Cliente 189", VatPercentage = 16m };
            var period = new AccountingFiscalPeriod { CompanyId = CompanyOne, FiscalYear = 2026, FiscalMonth = 8, PeriodStatus = "ABIERTO" };
            var tool = new WorkshopToolItem { CompanyId = CompanyOne, ToolCode = "LLAVE-189", Name = "Llave Impacto", Status = "AVAILABLE", CurrentLocationOrBay = "BODEGA" };
            var owner = new FleetOwnerProfile { CompanyId = CompanyOne, FullName = "Socio 189", TaxIdRfc = "SOCI850101AAA", Status = "ACTIVO" };
            var order = new AssignmentOrder(CompanyOne, "OA", "OA-189X", "SENCILLO", "CDMX", "PUE");
            db.WarehouseStockItems.Add(stock);
            db.BillingInvoiceMasters.Add(invoice);
            db.AccountingFiscalPeriods.Add(period);
            db.WorkshopToolItems.Add(tool);
            db.FleetOwnerProfiles.Add(owner);
            db.AssignmentOrders.Add(order);
            await db.SaveChangesAsync();

            var voucher = new AccountingVoucher { CompanyId = CompanyOne, Folio = "P-189", AccountingDateUtc = new DateTime(2026, 8, 5, 0, 0, 0, DateTimeKind.Utc), TotalDebit = 900m, TotalCredit = 900m, AccountingFiscalPeriodId = period.Id, ReferenceOrigin = "FACTURACION", ReferenceId = invoice.Id };
            db.AccountingVouchers.Add(voucher);
            await db.SaveChangesAsync();

            stockId = stock.Id;
            invoiceId = invoice.Id;
            voucherId = voucher.Id;
            toolId = tool.Id;
            ownerId = owner.Id;
            orderId = order.Id;
        }

        // L1016
        var addPart = await _client.PostAsJsonAsync($"/api/v1/warehouse-inventory/legacy/invoice-parts?companyId={CompanyOne}",
            new AddInvoiceAssociatedPartLegacyRequest(CompanyOne, invoiceId, stockId, 2m, "T-189", "qa"));
        addPart.StatusCode.Should().Be(HttpStatusCode.OK);
        var partsList = await _client.GetFromJsonAsync<InvoiceAssociatedPartItemLegacyDto[]>(
            $"/api/v1/warehouse-inventory/legacy/invoice-parts/{invoiceId}?companyId={CompanyOne}", JsonOptions);
        partsList!.Should().ContainSingle(p => p.SatProductCode == "REF-189");

        // L1017
        var execPol = await _client.PostAsJsonAsync($"/api/v1/accounting-budget-and-xml-ledger/legacy/policy-regeneration/execute?companyId={CompanyOne}",
            new ExecutePolicyRegenerationLegacyRequest(CompanyOne, voucherId, "FACTURACION", "QA", "qa"));
        execPol.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1018
        var batchAgr = await _client.PostAsJsonAsync($"/api/v1/savings-and-loans/operator-agreements/batch-create?companyId={CompanyOne}",
            new BatchCreateOperatorAgreementsLegacyRequest(CompanyOne, new[] { new BatchOperatorAgreementRowLegacyInput(55, "OP 189", 1, "CONV", 1200m, 2) }, "qa"));
        batchAgr.StatusCode.Should().Be(HttpStatusCode.OK);
        var createdAgr = await batchAgr.Content.ReadFromJsonAsync<BatchCreateOperatorAgreementsResultLegacyDto>(JsonOptions);
        var authAgr = await _client.PostAsJsonAsync($"/api/v1/savings-and-loans/operator-agreements/batch-authorize?companyId={CompanyOne}",
            new BatchAuthorizeOperatorAgreementsLegacyRequest(CompanyOne, new[] { createdAgr!.Agreements[0].Id }, "qa"));
        authAgr.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1019
        var confirmVin = await _client.PostAsJsonAsync($"/api/v1/car-hauler/legacy/vin-damages/confirm-no-damage?companyId={CompanyOne}",
            new ConfirmVinNoDamageLegacyRequest(CompanyOne, 189, orderId, null, "3FA6P0H77HR189189", "ORIGEN", "qa"));
        confirmVin.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1020
        var transfer = await _client.PostAsJsonAsync($"/api/v1/equipment-checklists/legacy/tool-transfers/batch?companyId={CompanyOne}",
            new BatchToolTransferLegacyRequest(CompanyOne, "TEC-189", false, null, null, null, new[] { new BatchToolTransferLineLegacyInput(toolId) }, "qa"));
        transfer.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1021
        var linkResp = await _client.PostAsJsonAsync($"/api/v1/third-party-carriers/legacy/owner-order-links?companyId={CompanyOne}",
            new RelateOrderOwnerLegacyRequest(CompanyOne, orderId, ownerId, "OC-189", "qa"));
        linkResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var ownerOrders = await _client.GetFromJsonAsync<OwnerLinkedOrderLegacyDto[]>(
            $"/api/v1/third-party-carriers/legacy/owner-order-links?companyId={CompanyOne}&ownerId={ownerId}", JsonOptions);
        ownerOrders!.Should().ContainSingle(o => o.OrderId == orderId);
    }
}
