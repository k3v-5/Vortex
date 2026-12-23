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
public class SubLotD01186EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01186EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/warehouse-inventory/legacy/product-barcodes/families?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/warehouse-inventory/legacy/general-warehouse-stock?companyId=1&warehouseName=A")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/warehouse-inventory/legacy/warehouse-adjustments?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/accounts-payable/legacy/payment-scheduling?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/accounts-payable/legacy/payment-scheduling/vendor-aging?companyId=1&vendorId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01186Screens()
    {
        int prodId;
        int invId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var fam = new ProductFamily { CompanyId = CompanyOne, Code = "FIL", Name = "FILTROS", CreatedBy = "seed" };
            db.ProductFamilies.Add(fam);
            await db.SaveChangesAsync();

            var prod = new ProductMasterLegacyRecord { CompanyId = CompanyOne, Code = "FIL-186", Description = "Filtro Aceite 186", FamilyId = fam.Id, IsActive = true, CreatedBy = "seed" };
            db.ProductMasterLegacyRecords.Add(prod);
            await db.SaveChangesAsync();

            db.ProductBarcodeRecords.Add(new ProductBarcodeRecord { CompanyId = CompanyOne, ProductId = prod.Id, Barcode = "750999186", IsPrimary = true, CreatedBy = "seed" });
            db.ProductWarehouseAssignmentRecords.Add(new ProductWarehouseAssignmentRecord { CompanyId = CompanyOne, ProductId = prod.Id, WarehouseId = 1, WarehouseName = "Almacen HTTP", CurrentStock = 12m, LocationBin = "B-02", CreatedBy = "seed" });

            var inv = new VendorInvoice
            {
                CompanyId = CompanyOne, VendorId = 710, VendorRfc = "BEN7100101AAA", VendorLegalName = "Proveedor 186",
                Series = "C", Folio = "186", Uuid = Guid.NewGuid().ToString(), IssueDateUtc = DateTime.UtcNow.Date,
                DueDateUtc = DateTime.UtcNow.Date.AddDays(5), TotalAmount = 2500m, CurrentBalance = 2500m, Status = "RECIBIDA"
            };
            db.VendorInvoices.Add(inv);
            db.BeneficiaryBankAccounts.Add(new BeneficiaryBankAccount { CompanyId = CompanyOne, BeneficiaryId = 710, BeneficiaryName = "Proveedor 186", BankId = 1, AccountNumber = "9988776655", Status = "ACTIVA", CreatedBy = "seed" });
            await db.SaveChangesAsync();
            prodId = prod.Id;
            invId = inv.Id;
        }

        // L998, L999, L1000
        var labels = await _client.GetFromJsonAsync<ProductBarcodeLabelItemLegacyDto[]>(
            $"/api/v1/warehouse-inventory/legacy/product-barcodes/labels?companyId=1&productIds={prodId}", JsonOptions);
        labels!.Should().ContainSingle(l => l.BarcodeValue == "750999186");

        var missingFilterResp = await _client.GetAsync("/api/v1/warehouse-inventory/legacy/general-warehouse-stock?companyId=1");
        missingFilterResp.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var okStock = await _client.GetFromJsonAsync<GeneralWarehouseStockItemLegacyDto[]>(
            $"/api/v1/warehouse-inventory/legacy/general-warehouse-stock?companyId=1&productId={prodId}", JsonOptions);
        okStock!.Should().ContainSingle(s => s.CurrentStock == 12m);

        (await _client.GetAsync("/api/v1/warehouse-inventory/legacy/warehouse-adjustments?companyId=1")).StatusCode.Should().Be(HttpStatusCode.OK);

        // L1001-L1003
        var querySched = await _client.GetFromJsonAsync<PaymentScheduleQueryResultLegacyDto>(
            "/api/v1/accounts-payable/legacy/payment-scheduling?companyId=1&vendorId=710", JsonOptions);
        querySched!.Items.Should().ContainSingle(i => i.Folio == "186");

        var payResp = await _client.PostAsJsonAsync("/api/v1/accounts-payable/legacy/payment-scheduling/batch",
            new ExecutePaymentScheduleBatchLegacyRequest(1, "APLICAR_PAGO", [new(invId, 2500m)], "admin"));
        payResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await payResp.Content.ReadFromJsonAsync<ExecutePaymentScheduleBatchResultLegacyDto>(JsonOptions))!.TotalScheduledMxn.Should().Be(2500m);
    }
}
