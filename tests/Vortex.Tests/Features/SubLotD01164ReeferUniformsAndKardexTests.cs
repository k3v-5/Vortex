using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01164ReeferUniformsAndKardexTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01164_ComBiGov_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L869_And_L870_ReeferAndUniformsInventory_ShouldComputeReorderAlertsAndHours()
    {
        await using var db = CreateDbContext();
        var commSvc = new CommercialAgreementsPricingService(
            db, Mock.Of<ITenantPolicyProvider>(), NullLogger<CommercialAgreementsPricingService>.Instance);

        await commSvc.UpsertReeferThermographInventoryLegacyAsync(new UpsertReeferThermographInventoryLegacyRequest(
            0, 1, "TERMO-01", "SN-1001", "THERMO_KING", "S-600", "R-501", 2, 1250.5m, 189m, "OPERATIVO", "admin"));
        var reeferSummary = await commSvc.QueryReeferThermographInventoryLegacyAsync(1, brand: "THERMO_KING");
        reeferSummary.Value!.TotalUnits.Should().Be(1);
        reeferSummary.Value.AssignedUnitsCount.Should().Be(1);
        reeferSummary.Value.TotalEngineHours.Should().Be(1250.5m);

        var biSvc = new ExecutiveBiService(
            db, Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<IValidator<CreateKpiTargetRequest>>(),
            Mock.Of<IValidator<ResolveControlTowerAlertRequest>>(),
            NullLogger<ExecutiveBiService>.Instance);

        var lowStock = await biSvc.UpsertYardUniformInventoryLegacyAsync(new UpsertYardUniformInventoryLegacyRequest(
            0, 1, "EPP-01", "Chaleco Reflejante", "EPP", "STPS", "Patio Norte", 5m, 10m, 120m, "almacen"));
        lowStock.Value!.NeedsReorder.Should().BeTrue();
        lowStock.Value.TotalValuation.Should().Be(600m);

        var alertsOnly = await biSvc.QueryYardUniformInventoryLegacyAsync(1, onlyLowStock: true);
        alertsOnly.Value!.LowStockCount.Should().Be(1);
    }

    [Fact]
    public async Task L871_WarehouseKardex_ShouldBlockNegativeStockAndComputeEntryExitTotals()
    {
        await using var db = CreateDbContext();
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(t => t.CurrentCompanyId).Returns(1);

        var govSvc = new CorporateGovernanceService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object, NullLogger<CorporateGovernanceService>.Instance);

        await govSvc.RecordWarehouseProductKardexMovementLegacyAsync(new RecordWarehouseProductKardexLegacyRequest(
            1, 3, "Almacen Norte", 100, "BAL-01", "Balata Delantera", "ENTRADA", DateTime.UtcNow.AddHours(-2), 10m, 20m, 450m, "OC-10", "almacen"));
        await govSvc.RecordWarehouseProductKardexMovementLegacyAsync(new RecordWarehouseProductKardexLegacyRequest(
            1, 3, "Almacen Norte", 100, "BAL-01", "Balata Delantera", "SALIDA", DateTime.UtcNow.AddHours(-1), 30m, 8m, 450m, "VAL-10", "almacen"));

        var invalidExit = await govSvc.RecordWarehouseProductKardexMovementLegacyAsync(new RecordWarehouseProductKardexLegacyRequest(
            1, 3, "Almacen Norte", 100, "BAL-01", "Balata Delantera", "SALIDA", DateTime.UtcNow, 5m, 12m, 450m, "VAL-ERR", "almacen"));
        invalidExit.IsSuccess.Should().BeFalse();
        invalidExit.ErrorCode.Should().Be("INSUFFICIENT_STOCK");

        var summary = await govSvc.QueryWarehouseProductKardexLegacyAsync(1, warehouseId: 3, productId: 100);
        summary.Value!.TotalEntryQty.Should().Be(20m);
        summary.Value.TotalExitQty.Should().Be(8m);
        summary.Value.ExportFileName.Should().StartWith("KardexProducto_");
    }
}
