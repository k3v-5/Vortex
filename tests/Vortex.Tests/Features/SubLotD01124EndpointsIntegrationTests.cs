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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01124EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01124EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            if (!await db.Companies.IgnoreQueryFilters().AnyAsync(c => c.Id == CompanyTwo))
            {
                db.Companies.Add(new Company(CompanyTwo, "Vortex Logistics Dos SA", "Vortex Dos", "VLD020202BBB", "VL2"));
                await db.SaveChangesAsync();
            }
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
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public async Task UnauthenticatedRequests_ShouldReturnUnauthorized()
    {
        using var anonClient = _factory.CreateClient();
        var r1 = await anonClient.GetAsync("/api/v1/treasury/accounts/legacy/cxp-accounting-applications?companyId=1");
        r1.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var r2 = await anonClient.GetAsync("/api/v1/corporate-governance/legacy/tool-accessories/report?companyId=1");
        r2.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CxpApplicationsOrderLinksAndToolAccessoriesEndpoints_ShouldRespectAuthValidationAndParity()
    {
        int vendorInvId;
        int orderId;
        int workerId1;
        int workerId2;
        int unitId1;
        int unitId2;
        int productId;
        int warehouseId = 901;

        var uniq = Random.Shared.Next(10000, 89999);
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var vendorInv = new VendorInvoice
            {
                CompanyId = CompanyOne,
                VendorId = uniq,
                VendorLegalName = $"Proveedor API {uniq}",
                Series = "AP",
                Folio = $"{uniq}",
                Uuid = $"UUID-{uniq}",
                TotalAmount = 4000m,
                CurrentBalance = 4000m,
                Status = "RECIBIDA"
            };
            var ord = new CustomerFreightOrder
            {
                CompanyId = CompanyOne,
                Folio = $"ORD-{uniq}",
                CustomerName = $"Cliente {uniq}",
                TotalAmount = 9500m,
                Status = FreightOrderStatus.EntregadoPendienteFacturar
            };
            var e1 = new Employee(uniq, $"E{uniq}", $"Op Uno {uniq}", "RFCU800101AA1", "CURPU1", "OPERADOR", $"L{uniq}", CompanyOne);
            var e2 = new Employee(uniq + 1, $"E{uniq + 1}", $"Op Dos {uniq}", "RFCD800101AA2", "CURPD2", "OPERADOR", $"L{uniq + 1}", CompanyOne);
            var u1 = new Unit(uniq, $"TR-{uniq}", $"VIN{uniq}", $"P{uniq}", "KENWORTH", 2025, "TRACTOCAMION", CompanyOne);
            var u2 = new Unit(uniq + 1, $"TR-{uniq + 1}", $"VIN{uniq + 1}", $"P{uniq + 1}", "KENWORTH", 2025, "TRACTOCAMION", CompanyOne);
            var prod = new ProductMasterLegacyRecord
            {
                CompanyId = CompanyOne,
                Code = $"TL-{uniq}",
                Description = "Kit Herramienta API",
                UnitOfMeasure = "PZA"
            };

            db.VendorInvoices.Add(vendorInv);
            db.CustomerFreightOrders.Add(ord);
            db.Employees.AddRange(e1, e2);
            db.Units.AddRange(u1, u2);
            db.ProductMasterLegacyRecords.Add(prod);
            await db.SaveChangesAsync();

            db.WarehouseStockItems.Add(new WarehouseStockItem
            {
                CompanyId = CompanyOne,
                WarehouseStoreId = warehouseId,
                ProductId = prod.Id,
                ProductCode = prod.Code,
                Description = prod.Description,
                CurrentPhysicalStock = 20m,
                AvailableStock = 20m
            });
            await db.SaveChangesAsync();

            vendorInvId = vendorInv.Id;
            orderId = ord.Id;
            workerId1 = e1.Id;
            workerId2 = e2.Id;
            unitId1 = u1.Id;
            unitId2 = u2.Id;
            productId = prod.Id;
        }

        var saveCxp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/legacy/cxp-accounting-applications?companyId=1",
            new SaveAccountingCxpApplicationRequest(CompanyOne, 0, null, null, vendorInvId, $"{uniq}", 1, null, "Prov API", 800m, "pago", "r-api", "c-api", DateTime.UtcNow, 1m, "pesos", "api.cxp"));
        saveCxp.StatusCode.Should().Be(HttpStatusCode.OK);
        var cxpRow = await saveCxp.Content.ReadFromJsonAsync<AccountingCxpApplicationRowDto>(JsonOptions);
        cxpRow!.Reference.Should().Be("R-API");

        var batchCxp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/legacy/cxp-accounting-applications/batch-apply?companyId=1",
            new BatchApplyCxpAccountingRequest(CompanyOne, false, new[] { cxpRow.Id }, "api.cxp"));
        batchCxp.StatusCode.Should().Be(HttpStatusCode.OK);
        var batchRes = await batchCxp.Content.ReadFromJsonAsync<BatchApplyCxpAccountingResponseDto>(JsonOptions);
        batchRes!.AppliedCount.Should().Be(1);

        var applyOrder = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/legacy/cxp-order-applications?companyId=1",
            new ApplyCxpToOrderRequest(CompanyOne, vendorInvId, orderId, 1500m, "API abono", "api.cxp"));
        applyOrder.StatusCode.Should().Be(HttpStatusCode.OK);
        var applyRes = await applyOrder.Content.ReadFromJsonAsync<ApplyCxpToOrderResponseDto>(JsonOptions);
        applyRes!.UpdatedHeader.AvailableOrderBalance.Should().Be(2500m);

        var invalidHdr = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/legacy/tool-accessories/headers?companyId=1",
            new SaveToolAccessoryHeaderRequest(CompanyOne, 0, 0, 0, "X", null, "api.tool"));
        invalidHdr.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var typeRes = await (await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/legacy/tool-accessories/types?companyId=1",
            new SaveToolAccessoryTypeRequest(CompanyOne, 0, null, $"T{uniq}", $"Tipo {uniq}", "api.tool")))
            .Content.ReadFromJsonAsync<ToolAccessoryCatalogItemDto>(JsonOptions);
        var subRes = await (await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/legacy/tool-accessories/subtypes?companyId=1",
            new SaveToolAccessoryTypeRequest(CompanyOne, 0, typeRes!.Id, $"S{uniq}", $"Sub {uniq}", "api.tool")))
            .Content.ReadFromJsonAsync<ToolAccessoryCatalogItemDto>(JsonOptions);
        var hdrRes = await (await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/legacy/tool-accessories/headers?companyId=1",
            new SaveToolAccessoryHeaderRequest(CompanyOne, 0, typeRes.Id, subRes!.Id, "Patio API", "Obs", "api.tool")))
            .Content.ReadFromJsonAsync<ToolAccessoryHeaderDto>(JsonOptions);

        var d1 = await (await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/legacy/tool-accessories/details?companyId=1",
            new AddToolAccessoryDetailRequest(CompanyOne, hdrRes!.Id, workerId1, unitId1, "D1", "api.tool")))
            .Content.ReadFromJsonAsync<ToolAccessoryDetailDto>(JsonOptions);
        var dupD = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/legacy/tool-accessories/details?companyId=1",
            new AddToolAccessoryDetailRequest(CompanyOne, hdrRes.Id, workerId2, unitId1, "Dup", "api.tool"));
        dupD.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var d2 = await (await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/legacy/tool-accessories/details?companyId=1",
            new AddToolAccessoryDetailRequest(CompanyOne, hdrRes.Id, workerId2, unitId2, "D2", "api.tool")))
            .Content.ReadFromJsonAsync<ToolAccessoryDetailDto>(JsonOptions);

        (await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/legacy/tool-accessories/details/products?companyId=1",
            new SetToolAccessoryProductQuantityRequest(CompanyOne, d1!.Id, productId, warehouseId, 3m, false, "api.tool")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/legacy/tool-accessories/details/apply?companyId=1",
            new ApplyToolAccessoryDetailRequest(CompanyOne, d1.Id, "api.tool")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/legacy/tool-accessories/report/group?companyId=1",
            new GroupToolAccessoriesRequest(CompanyOne, new[] { d1.Id, d2!.Id }, workerId1, "Grupo API", "api.tool")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/legacy/tool-accessories/report/change-responsible?companyId=1",
            new ChangeToolAccessoryResponsibleRequest(CompanyOne, d1.Id, workerId2, "Cambio API", "api.tool")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var report = await _client.GetFromJsonAsync<List<ToolAccessoryReportRowDto>>(
            $"/api/v1/corporate-governance/legacy/tool-accessories/report?companyId=1&workerId={workerId2}", JsonOptions);
        report!.Should().Contain(r => r.DetailId == d1.Id && r.AssignedUnitsTotal == 3m);
    }
}
