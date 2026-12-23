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
public class SubLotD01200EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01200EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync($"/api/v1/corporate-governance/legacy/loan-returns-report/1?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/corporate-governance/legacy/loan-returns-report/details?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/corporate-governance/legacy/loan-returns-report/details/1/products?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsync($"/api/v1/corporate-governance/legacy/loan-returns-report/products/1/return?companyId={CompanyOne}", null)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/corporate-governance/legacy/loan-returns-report/submit-quantities?companyId={CompanyOne}", new SubmitLoanProductReturnQuantitiesLegacyRequest(CompanyOne, 1, new List<LoanReturnLineQuantityRequest> { new(1, 1m, 0) }))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/corporate-governance/legacy/loan-returns-report/bulk-return?companyId={CompanyOne}", new BulkReturnAllLoanProductsLegacyRequest(CompanyOne, new List<int> { 1 }))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/general-ledger/legacy/diot-sat-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/warehouse-inventory/legacy/warehouse-inbound-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/freight-billing/legacy/customer-account-statement-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/freight-billing/legacy/customer-account-statement-report/contra-receipt?companyId={CompanyOne}", new CreateContraReceiptFromStatementLegacyRequest(CompanyOne, 1, "Cliente", new List<int> { 1 }))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/fleet/units/legacy/customer-evidences-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/warehouse-inventory/legacy/stock-by-warehouse-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01200Screens()
    {
        int headerId;
        int detailId;
        int productItemId;
        int invoiceId;
        var nowUtc = DateTime.UtcNow;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            var header = new ToolAccessoryAssignmentHeader
            {
                CompanyId = CompanyOne,
                TypeId = 1,
                SubTypeId = 1,
                DestinationText = "Patio Int 200",
                Observations = "Prestamo Integracion",
                Status = "ACTIVO"
            };
            var detail = new ToolAccessoryAssignmentDetail
            {
                CompanyId = CompanyOne,
                WorkerId = 2001,
                WorkerName = "Operador Prestamo 200",
                UnitId = 200,
                UnitEconomicNumber = "TR-200",
                Status = "PENDIENTE"
            };
            var prodItem = new ToolAccessoryAssignmentProductItem
            {
                CompanyId = CompanyOne,
                ProductId = 2002,
                WarehouseId = 1,
                RequestedQuantity = 4m,
                AssignedQuantity = 4m,
                ConfirmedQuantity = 0m,
                ReturnedQuantity = 0m,
                Status = "PENDIENTE"
            };
            detail.ProductItems.Add(prodItem);
            header.Details.Add(detail);
            db.ToolAccessoryAssignmentHeaders.Add(header);

            db.DiotVendorOperationRecords.Add(new DiotVendorOperationRecord
            {
                CompanyId = CompanyOne,
                FiscalYear = nowUtc.Year,
                FiscalMonth = nowUtc.Month,
                VendorId = 200,
                VendorName = "Proveedor DIOT Int 200",
                VendorRfc = "PDI200101AAA",
                ThirdPartyType = DiotThirdPartyType.ProveedorNacional,
                OperationType = DiotOperationType.PrestacionServiciosProfesionales,
                BasePaidAt16Vat = 5000m,
                RetainedVatAmount = 200m,
                TotalPaidAmount = 5600m,
                FiscalUuid = "UUID-DIOT-INT-200",
                CryptographicHash = "HASH-INT-200"
            });

            db.WarehouseInboundReceipts.Add(new WarehouseInboundReceipt
            {
                CompanyId = CompanyOne,
                WarehouseStoreId = 1,
                ReceiptFolio = "ENT-INT-200",
                PurchaseOrderId = 2001,
                PurchaseOrderFolio = "OC-INT-200",
                SupplierName = "Proveedor Entrada Int 200",
                SupplierRfc = "PEI200101AAA",
                SupplierInvoiceOrRemision = "REM-INT-200",
                ReceiptDateUtc = nowUtc,
                ReceivedByEmployeeName = "Almacen Int",
                Currency = "MXN",
                SubtotalAmount = 1000m,
                VatAmount = 160m,
                TotalAmount = 1160m,
                Status = WarehouseInboundStatus.Recibido,
                Items = new List<WarehouseInboundItem>
                {
                    new() { ProductCode = "REF-INT-200", Description = "Banda Motor Int", UnitOfMeasure = "PZA", QuantityReceived = 2m, UnitCost = 500m, TotalCost = 1000m }
                }
            });

            var inv = new FreightInvoice
            {
                CompanyId = CompanyOne,
                Serie = "F",
                Folio = "EC-INT-200",
                CustomerId = 2003,
                CustomerName = "Cliente EdoCta Int 200",
                CustomerRfc = "CEI200101AAA",
                Currency = "MXN",
                ExchangeRate = 1.0m,
                Subtotal = 2000m,
                VatAmount = 320m,
                RetentionVatAmount = 80m,
                TotalAmount = 2240m,
                Status = FreightInvoiceStatus.Stamped,
                FiscalUuid = "UUID-EC-INT-200",
                CreatedAtUtc = nowUtc
            };
            db.FreightInvoices.Add(inv);

            db.TripAttachmentDossierLegacyRecords.Add(new TripAttachmentDossierLegacyRecord
            {
                CompanyId = CompanyOne,
                DossierFolio = "EXP-INT-200",
                TripFolio = "BIT-INT-200",
                ClientName = "Cliente EdoCta Int 200",
                DriverName = "Operador Evidencia Int",
                TractorNumber = "TR-INT-200",
                AttachmentTypeCode = "POD",
                AttachmentTypeName = "Comprobante",
                UploadedDocumentsCount = 2,
                ValidatedDocumentsCount = 2,
                IsReleasedForBilling = true,
                Status = "LIBERADO",
                CreatedAtUtc = nowUtc
            });

            db.WarehouseStockItems.Add(new WarehouseStockItem
            {
                CompanyId = CompanyOne,
                WarehouseStoreId = 1,
                WarehouseCode = "ALM-INT-200",
                ProductId = 2009,
                ProductCode = "EXI-INT-200",
                Description = "Producto Existencia Int 200",
                ProductCategory = "HERRAMIENTA",
                CurrentPhysicalStock = 8m,
                AverageUnitCost = 150m,
                TotalInventoryValue = 1200m,
                IsActive = true
            });

            await db.SaveChangesAsync();
            headerId = header.Id;
            detailId = detail.Id;
            productItemId = prodItem.Id;
            invoiceId = inv.Id;
        }

        // L1082
        (await _client.GetAsync($"/api/v1/corporate-governance/legacy/loan-returns-report/{headerId}?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/corporate-governance/legacy/loan-returns-report/details?companyId={CompanyOne}&assignmentId={headerId}")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/corporate-governance/legacy/loan-returns-report/details/{detailId}/products?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/corporate-governance/legacy/loan-returns-report/submit-quantities?companyId={CompanyOne}", new SubmitLoanProductReturnQuantitiesLegacyRequest(CompanyOne, detailId, new List<LoanReturnLineQuantityRequest> { new(productItemId, 1m, 0) }))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsync($"/api/v1/corporate-governance/legacy/loan-returns-report/products/{productItemId}/return?companyId={CompanyOne}", null)).StatusCode.Should().Be(HttpStatusCode.OK);

        // L1083
        var diotResp = await _client.GetAsync($"/api/v1/general-ledger/legacy/diot-sat-report?companyId={CompanyOne}&fiscalYear={nowUtc.Year}&fiscalMonth={nowUtc.Month}&vendorRfc=PDI200");
        diotResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1084 & L1087
        (await _client.GetAsync($"/api/v1/warehouse-inventory/legacy/warehouse-inbound-report?companyId={CompanyOne}&productCode=REF-INT-200")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/warehouse-inventory/legacy/stock-by-warehouse-report?companyId={CompanyOne}&warehouseCode=ALM-INT-200")).StatusCode.Should().Be(HttpStatusCode.OK);

        // L1085
        (await _client.GetAsync($"/api/v1/freight-billing/legacy/customer-account-statement-report?companyId={CompanyOne}&customerId=2003")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/freight-billing/legacy/customer-account-statement-report/contra-receipt?companyId={CompanyOne}", new CreateContraReceiptFromStatementLegacyRequest(CompanyOne, 2003, "Cliente EdoCta Int 200", new List<int> { invoiceId }))).StatusCode.Should().Be(HttpStatusCode.OK);

        // L1086
        (await _client.GetAsync($"/api/v1/fleet/units/legacy/customer-evidences-report?companyId={CompanyOne}&tripFolio=BIT-INT-200")).StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
