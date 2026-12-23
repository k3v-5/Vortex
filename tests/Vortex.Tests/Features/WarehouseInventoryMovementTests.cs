using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Tests.Features;

public class WarehouseInventoryMovementTests : WarehouseInventoryTestBase
{
    [Fact]
    public async Task RegisterExpressIssue_Standard_WithoutOT_ShouldSucceedWhenNormalValue()
    {
        var (context, service, _) = CreateTestEnvironment(nameof(RegisterExpressIssue_Standard_WithoutOT_ShouldSucceedWhenNormalValue));

        context.WarehouseMasters.Add(new WarehouseMaster
        {
            Id = 1,
            CompanyId = 1,
            WarehouseCode = "ALM-01",
            Name = "Bodega Central"
        });
        context.WarehouseStockItems.Add(new WarehouseStockItem
        {
            Id = 1,
            CompanyId = 1,
            WarehouseId = 1,
            WarehouseCode = "ALM-01",
            ProductId = 101,
            ProductCode = "SKU-MANGUERA-AIRE",
            ProductName = "Manguera de Frenos Aire",
            CurrentStock = 10m,
            AvailableStock = 10m,
            AverageCostMxn = 450m
        });
        await context.SaveChangesAsync();

        var issueRequest = new RegisterExpressIssueRequest(
            CompanyId: 1,
            SourceWarehouseId: 1,
            SourceWarehouseCode: "ALM-01",
            WorkOrderId: null,
            VehicleUnitId: 204,
            VehicleEcoNumber: "T-204",
            RequesterEmployeeId: 10,
            RequesterEmployeeName: "Mecánico Javier",
            DispatcherEmployeeId: 11,
            DispatcherEmployeeName: "Almacenista Pedro",
            Notes: "Manguera de frenos dañada en patio",
            Items: new List<MovementItemInputDto>
            {
                new(101, "SKU-MANGUERA-AIRE", "Manguera de Frenos Aire", 2m, 450m, "SN-991", "LOT-99", "P-01", "Urgente")
            }
        );

        var result = await service.CreateExpressIssueAsync(issueRequest);

        result.IsSuccess.Should().BeTrue();
        var doc = result.Value;
        doc.DocumentType.Should().Be(WarehouseMovementDocumentType.ExpressWorkshopIssue);
        doc.Status.Should().Be(WarehouseMovementStatus.CompletedReceived);
        doc.TotalCostMxn.Should().Be(900m);
        doc.Items.Should().HaveCount(1);
        doc.IntegrityHash.Should().NotBeNullOrWhiteSpace();

        var stock = await context.WarehouseStockItems.FirstAsync(s => s.Id == 1);
        stock.CurrentStock.Should().Be(8m);
        stock.AvailableStock.Should().Be(8m);

        var log = await context.WarehouseAuditLogs.FirstOrDefaultAsync(l => l.EntityId == doc.Id);
        log.Should().NotBeNull();
    }

    [Fact]
    public async Task RegisterExpressIssue_Standard_HighValueWithoutOT_ShouldFailPolicy()
    {
        var (context, service, _) = CreateTestEnvironment(nameof(RegisterExpressIssue_Standard_HighValueWithoutOT_ShouldFailPolicy));

        context.WarehouseMasters.Add(new WarehouseMaster { Id = 1, CompanyId = 1, WarehouseCode = "ALM-01", Name = "Bodega Central" });
        context.WarehouseStockItems.Add(new WarehouseStockItem
        {
            Id = 1,
            CompanyId = 1,
            WarehouseId = 1,
            WarehouseCode = "ALM-01",
            ProductId = 201,
            ProductCode = "SKU-TURBO-01",
            ProductName = "Turbocargador Reman",
            CurrentStock = 5m,
            AvailableStock = 5m,
            AverageCostMxn = 18000m
        });
        await context.SaveChangesAsync();

        var issueRequest = new RegisterExpressIssueRequest(
            CompanyId: 1,
            SourceWarehouseId: 1,
            SourceWarehouseCode: "ALM-01",
            WorkOrderId: null,
            VehicleUnitId: 101,
            VehicleEcoNumber: "T-101",
            RequesterEmployeeId: 10,
            RequesterEmployeeName: "Mecánico Javier",
            DispatcherEmployeeId: 11,
            DispatcherEmployeeName: "Almacenista Pedro",
            Notes: "Cambio de turbo urgente",
            Items: new List<MovementItemInputDto>
            {
                new(201, "SKU-TURBO-01", "Turbocargador Reman", 1m, 18000m, "SN-T01", "LOT-01", "A-01", "Turbo roto")
            }
        );

        var result = await service.CreateExpressIssueAsync(issueRequest);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Orden de Trabajo");
    }

    [Fact]
    public async Task RegisterExpressIssue_Specialized_ShouldEnforceCompanySpecificPolicyRequiringOT()
    {
        var (context, service, _) = CreateTestEnvironment(nameof(RegisterExpressIssue_Specialized_ShouldEnforceCompanySpecificPolicyRequiringOT));

        context.WarehouseMasters.Add(new WarehouseMaster { Id = 1, CompanyId = 2, WarehouseCode = "ALM-SPEC", Name = "Bodega Especializada" });
        context.WarehouseStockItems.Add(new WarehouseStockItem
        {
            Id = 1,
            CompanyId = 2,
            WarehouseId = 1,
            WarehouseCode = "ALM-SPEC",
            ProductId = 301,
            ProductCode = "SKU-VALVULA-01",
            ProductName = "Válvula Niveladora",
            CurrentStock = 5m,
            AvailableStock = 5m,
            AverageCostMxn = 1500m
        });
        await context.SaveChangesAsync();

        var reqWithoutOt = new RegisterExpressIssueRequest(
            CompanyId: 2,
            SourceWarehouseId: 1,
            SourceWarehouseCode: "ALM-SPEC",
            WorkOrderId: null,
            VehicleUnitId: 501,
            VehicleEcoNumber: "R-501",
            RequesterEmployeeId: 20,
            RequesterEmployeeName: "Mecánico Gómez",
            DispatcherEmployeeId: 21,
            DispatcherEmployeeName: "Almacenista Especializado",
            Notes: "Falla en suspensión",
            Items: new List<MovementItemInputDto>
            {
                new(301, "SKU-VALVULA-01", "Válvula Niveladora", 1m, 1500m, "", "", "", "")
            }
        );

        var failResult = await service.CreateExpressIssueAsync(reqWithoutOt);
        failResult.IsSuccess.Should().BeFalse();
        failResult.Error.Should().Contain("Orden de Trabajo");

        var reqWithOt = reqWithoutOt with { WorkOrderId = 8801 };
        var okResult = await service.CreateExpressIssueAsync(reqWithOt);
        okResult.IsSuccess.Should().BeTrue();
        okResult.Value.DocumentType.Should().Be(WarehouseMovementDocumentType.ExpressWorkshopIssue);
        var stock = await context.WarehouseStockItems.FirstAsync(s => s.Id == 1);
        stock.CurrentStock.Should().Be(4m);
    }

    [Fact]
    public async Task RegisterExpressIssue_InsufficientStock_ShouldFailDefensively()
    {
        var (context, service, _) = CreateTestEnvironment(nameof(RegisterExpressIssue_InsufficientStock_ShouldFailDefensively));

        context.WarehouseMasters.Add(new WarehouseMaster { Id = 1, CompanyId = 1, WarehouseCode = "ALM-01", Name = "Bodega Central" });
        context.WarehouseStockItems.Add(new WarehouseStockItem
        {
            Id = 1,
            CompanyId = 1,
            WarehouseId = 1,
            WarehouseCode = "ALM-01",
            ProductId = 401,
            ProductCode = "SKU-TURBO-02",
            ProductName = "Turbocargador",
            CurrentStock = 1m,
            AvailableStock = 1m,
            AverageCostMxn = 12000m
        });
        await context.SaveChangesAsync();

        var issueRequest = new RegisterExpressIssueRequest(
            CompanyId: 1,
            SourceWarehouseId: 1,
            SourceWarehouseCode: "ALM-01",
            WorkOrderId: 10,
            VehicleUnitId: 102,
            VehicleEcoNumber: "T-102",
            RequesterEmployeeId: 10,
            RequesterEmployeeName: "Mecánico Javier",
            DispatcherEmployeeId: 11,
            DispatcherEmployeeName: "Almacenista Pedro",
            Notes: "Mantenimiento correctivo",
            Items: new List<MovementItemInputDto>
            {
                new(401, "SKU-TURBO-02", "Turbocargador", 2m, 12000m, "", "", "", "")
            }
        );

        var result = await service.CreateExpressIssueAsync(issueRequest);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("insuficiente");
    }

    [Fact]
    public async Task RegisterReceiptPurchaseOrder_ShouldIncreaseStockAndCalculateWeightedAverageCost()
    {
        var (context, service, _) = CreateTestEnvironment(nameof(RegisterReceiptPurchaseOrder_ShouldIncreaseStockAndCalculateWeightedAverageCost));

        context.WarehouseMasters.Add(new WarehouseMaster { Id = 1, CompanyId = 1, WarehouseCode = "ALM-01", Name = "Bodega Central" });

        context.WarehouseStockItems.Add(new WarehouseStockItem
        {
            Id = 1,
            CompanyId = 1,
            WarehouseId = 1,
            WarehouseCode = "ALM-01",
            ProductId = 501,
            ProductCode = "SKU-FILTRO-COMBUSTIBLE",
            ProductName = "Filtro de Diesel Primario",
            CurrentStock = 10m,
            AvailableStock = 10m,
            AverageCostMxn = 100m
        });
        await context.SaveChangesAsync();

        var receiptReq = new RegisterReceiptPurchaseOrderRequest(
            CompanyId: 1,
            WarehouseId: 1,
            WarehouseCode: "ALM-01",
            SupplierId: 12,
            SupplierInvoiceNumber: "FAC-88219",
            SupplierInvoiceUuid: "UUID-88219-MX",
            ReceiverEmployeeId: 15,
            ReceiverEmployeeName: "Almacenista Recepción",
            Notes: "Recepción de filtros por reposición de stock",
            Items: new List<MovementItemInputDto>
            {
                new(501, "SKU-FILTRO-COMBUSTIBLE", "Filtro de Diesel Primario", 10m, 150m, "SN-F01", "LOT-DIESEL-01", "PAS-02-A", "Nuevo lote")
            }
        );

        var result = await service.CreateReceiptPurchaseOrderAsync(receiptReq);

        result.IsSuccess.Should().BeTrue();
        result.Value.DocumentType.Should().Be(WarehouseMovementDocumentType.ReceiptPurchaseOrder);
        result.Value.Status.Should().Be(WarehouseMovementStatus.CompletedReceived);

        var stock = await context.WarehouseStockItems.FirstAsync(s => s.Id == 1);
        stock.CurrentStock.Should().Be(20m);
        stock.AverageCostMxn.Should().Be(125m);
    }
}
