using Vortex.Application.Features.Procurement.DTOs;
using Vortex.Application.Features.Procurement.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class PurchaseOrderServiceTests
{
    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"VortexPurchaseOrderTests_{Guid.NewGuid()}")
            .Options;

        return new VortexDbContext(options);
    }

    private static ITenantPolicyProvider CreatePolicyProvider()
    {
        var mockProvider = new Mock<ITenantPolicyProvider>();
        var defaultPolicy = new DefaultPurchaseApprovalPolicy();
        var specializedPolicy = new StrictProfilePurchaseApprovalPolicy();

        mockProvider.Setup(p => p.GetPolicy<IPurchaseApprovalPolicy>(1))
            .Returns(defaultPolicy);
        mockProvider.Setup(p => p.GetPolicy<IPurchaseApprovalPolicy>(2))
            .Returns(specializedPolicy);
        mockProvider.Setup(p => p.GetPolicy<IPurchaseApprovalPolicy>(It.IsNotIn(1, 2)))
            .Returns(defaultPolicy);

        return mockProvider.Object;
    }

    [Fact]
    public async Task CreateAsync_ShouldCreatePurchaseOrder_Successfully()
    {

        using var dbContext = CreateInMemoryDbContext();
        var policyProvider = CreatePolicyProvider();
        var service = new PurchaseOrderService(dbContext, policyProvider, NullLogger<PurchaseOrderService>.Instance);

        var request = new CreatePurchaseOrderRequest
        {
            CompanyId = 1,
            Folio = "OC-TEST-001",
            SupplierId = 10,
            SupplierName = "Proveedor de Prueba SA",
            RequesterId = 5,
            RequesterName = "Pedro Sánchez",
            WarehouseId = 1,
            WarehouseName = "Almacén Monterrey",
            Destination = "Taller Central",
            Currency = "MXN",
            Notes = "Prueba unitaria"
        };

        var result = await service.CreateAsync(request, "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeGreaterThan(0);

        var order = await dbContext.PurchaseOrders
            .Include(o => o.Totals)
            .FirstOrDefaultAsync(o => o.Id == result.Value);

        order.Should().NotBeNull();
        order!.Folio.Should().Be("OC-TEST-001");
        order.Totals.Should().NotBeNull();
        order.Totals.Subtotal.Should().Be(0);
        order.Totals.Total.Should().Be(0);
    }

    [Fact]
    public async Task CreateAsync_ShouldRejectDuplicateFolio_InSameCompany()
    {

        using var dbContext = CreateInMemoryDbContext();
        var policyProvider = CreatePolicyProvider();
        var service = new PurchaseOrderService(dbContext, policyProvider, NullLogger<PurchaseOrderService>.Instance);

        var request = new CreatePurchaseOrderRequest
        {
            CompanyId = 1,
            Folio = "OC-DUP-001",
            SupplierId = 10,
            SupplierName = "Proveedor A",
            RequesterId = 1,
            RequesterName = "Usuario A",
            WarehouseId = 1,
            WarehouseName = "Almacén A",
            Destination = "Taller A"
        };

        await service.CreateAsync(request, "TEST_USER");

        var result = await service.CreateAsync(request, "TEST_USER");

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("DUPLICATE_FOLIO");
    }

    [Fact]
    public async Task AddItemAsync_ShouldRecalculateTotalsAndTaxes_Correctly()
    {

        using var dbContext = CreateInMemoryDbContext();
        var policyProvider = CreatePolicyProvider();
        var service = new PurchaseOrderService(dbContext, policyProvider, NullLogger<PurchaseOrderService>.Instance);

        var createResult = await service.CreateAsync(new CreatePurchaseOrderRequest
        {
            CompanyId = 1,
            Folio = "OC-ITEMS-01",
            SupplierId = 10,
            SupplierName = "Refaccionaria del Norte",
            RequesterId = 1,
            RequesterName = "Juan Pérez",
            WarehouseId = 1,
            WarehouseName = "Almacén Central",
            Destination = "Taller Matriz"
        }, "TEST_USER");

        var orderId = createResult.Value;

        var item1Result = await service.CreateItemAsync(orderId, new AddPurchaseOrderItemRequest
        {
            ProductId = 101,
            ProductCode = "FLT-01",
            Description = "Filtro de Aceite",
            Quantity = 5,
            UnitPrice = 200m,
            TaxPercentage = 16m
        }, "TEST_USER");

        var item2Result = await service.CreateItemAsync(orderId, new AddPurchaseOrderItemRequest
        {
            ProductId = 102,
            ProductCode = "ACE-01",
            Description = "Aceite Sintético",
            Quantity = 2,
            UnitPrice = 3000m,
            TaxPercentage = 16m
        }, "TEST_USER");

        item1Result.IsSuccess.Should().BeTrue();
        item2Result.IsSuccess.Should().BeTrue();

        var detailsResult = await service.GetByIdAsync(orderId);
        detailsResult.IsSuccess.Should().BeTrue();
        var order = detailsResult.Value!;

        order.Items.Should().HaveCount(2);
        order.Subtotal.Should().Be(7000.00m); 
        order.Tax.Should().Be(1120.00m);      
        order.Total.Should().Be(8120.00m);    
    }

    [Fact]
    public async Task EvaluatePolicy_DefaultCompany_ShouldRequireApproval_WhenTotalExceeds25k()
    {

        using var dbContext = CreateInMemoryDbContext();
        var policyProvider = CreatePolicyProvider();
        var service = new PurchaseOrderService(dbContext, policyProvider, NullLogger<PurchaseOrderService>.Instance);

        var createResult = await service.CreateAsync(new CreatePurchaseOrderRequest
        {
            CompanyId = 1,
            Folio = "OC-HIGH-VALUE",
            SupplierId = 10,
            SupplierName = "Proveedor Mayorista",
            RequesterId = 1,
            RequesterName = "Juan Pérez",
            WarehouseId = 1,
            WarehouseName = "Almacén Central",
            Destination = "Taller Matriz"
        }, "TEST_USER");

        var orderId = createResult.Value;

        await service.CreateItemAsync(orderId, new AddPurchaseOrderItemRequest
        {
            ProductId = 103,
            ProductCode = "ESP-01",
            Description = "Refacción Especial de Alto Costo",
            Quantity = 1,
            UnitPrice = 25000m,
            TaxPercentage = 16m
        }, "TEST_USER");

        var details = (await service.GetByIdAsync(orderId)).Value!;
        details.RequiresApproval.Should().BeTrue();
        details.IsApproved.Should().BeFalse();
        details.Status.Should().Be("PENDIENTE_AUTORIZACION");
    }

    [Fact]
    public async Task EvaluatePolicy_Company2_ShouldApplySpecializedThreshold15k()
    {

        using var dbContext = CreateInMemoryDbContext();
        var policyProvider = CreatePolicyProvider();
        var service = new PurchaseOrderService(dbContext, policyProvider, NullLogger<PurchaseOrderService>.Instance);

        var createResult = await service.CreateAsync(new CreatePurchaseOrderRequest
        {
            CompanyId = 2,
            Folio = "OC-EMP2-01",
            SupplierId = 20,
            SupplierName = "Proveedor Occidente",
            RequesterId = 3,
            RequesterName = "Roberto Domínguez",
            WarehouseId = 2,
            WarehouseName = "Almacén GDL",
            Destination = "Mantenimiento GDL"
        }, "TEST_USER");

        var orderId = createResult.Value;

        await service.CreateItemAsync(orderId, new AddPurchaseOrderItemRequest
        {
            ProductId = 201,
            ProductCode = "PART-GDL-01",
            Description = "Partida GDL",
            Quantity = 1,
            UnitPrice = 15000m,
            TaxPercentage = 16m
        }, "TEST_USER");

        var details = (await service.GetByIdAsync(orderId)).Value!;
        details.RequiresApproval.Should().BeTrue();
        details.IsApproved.Should().BeFalse();
        details.Status.Should().Be("PENDIENTE_AUTORIZACION");
    }

    [Fact]
    public async Task AuthorizeAndReceive_ShouldUpdateStatusThroughLifecycle()
    {

        using var dbContext = CreateInMemoryDbContext();
        var policyProvider = CreatePolicyProvider();
        var service = new PurchaseOrderService(dbContext, policyProvider, NullLogger<PurchaseOrderService>.Instance);

        var createResult = await service.CreateAsync(new CreatePurchaseOrderRequest
        {
            CompanyId = 1,
            Folio = "OC-LIFECYCLE",
            SupplierId = 10,
            SupplierName = "Proveedor Test",
            RequesterId = 1,
            RequesterName = "Juan Pérez",
            WarehouseId = 1,
            WarehouseName = "Almacén Monterrey",
            Destination = "Patio Central"
        }, "TEST_USER");

        var orderId = createResult.Value;

        await service.CreateItemAsync(orderId, new AddPurchaseOrderItemRequest
        {
            ProductId = 301,
            ProductCode = "PAR-01",
            Description = "Compresor de Aire",
            Quantity = 1,
            UnitPrice = 30000m,
            TaxPercentage = 16m
        }, "TEST_USER");

        var authResult = await service.AuthorizeAsync(orderId, "DIRECTOR_COMPRAS");
        authResult.IsSuccess.Should().BeTrue();

        var authDetails = (await service.GetByIdAsync(orderId)).Value!;
        authDetails.Status.Should().Be("AUTORIZADA");
        authDetails.IsApproved.Should().BeTrue();
        authDetails.ApprovedBy.Should().Be("DIRECTOR_COMPRAS");

        var receiveResult = await service.MarkReceivedAsync(orderId, "ENCARGADO_ALMACEN");
        receiveResult.IsSuccess.Should().BeTrue();

        var receivedDetails = (await service.GetByIdAsync(orderId)).Value!;
        receivedDetails.Status.Should().Be("RECIBIDA");
        receivedDetails.Items.All(i => i.Status == "RECIBIDO").Should().BeTrue();
    }
}
