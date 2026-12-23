using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0147ParityTests
{
    private const int TenantAlpha = 1;
    private const int TenantBeta = 2;

    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new VortexDbContext(options);
    }

    [Fact]
    public async Task WarehouseReceiptAdjustmentLegacy_ValidatesAndSaves_WithPurchaseOrder()
    {
        using var db = CreateInMemoryDbContext();
        var tenantMock = new Mock<ITenantPolicyProvider>();
        var service = new WarehouseInventoryService(db, tenantMock.Object);
        var ct = CancellationToken.None;

        // 1. Validation: invalid companyId
        var invalidCompanyReq = new SaveWarehouseReceiptAdjustmentLegacyRequest(
            0, null, 10, "OC-100", "FAC", "12345", DateTime.UtcNow, 1000m, 160m, 1160m,
            false, false, "Proveedor Refacciones SA", 5, "Juan Perez", "Observaciones");
        var res1 = await service.SaveWarehouseReceiptAdjustmentLegacyAsync(invalidCompanyReq, ct);
        res1.IsSuccess.Should().BeFalse();

        // 2. Validation: invalid store
        var invalidStoreReq = new SaveWarehouseReceiptAdjustmentLegacyRequest(
            TenantAlpha, null, 0, "OC-100", "FAC", "12345", DateTime.UtcNow, 1000m, 160m, 1160m,
            false, false, "Proveedor Refacciones SA", 5, "Juan Perez", "Observaciones");
        var res2 = await service.SaveWarehouseReceiptAdjustmentLegacyAsync(invalidStoreReq, ct);
        res2.IsSuccess.Should().BeFalse();

        // 3. Valid Save with Purchase Order (abcEntradaAlmacen.aspx)
        var validReq = new SaveWarehouseReceiptAdjustmentLegacyRequest(
            TenantAlpha, null, 10, "OC-2026-001", "A", "9988", DateTime.UtcNow, 5000m, 800m, 5800m,
            false, false, "Frenos y Partes de México SA", 12, "Roberto Carlos", "Entrada normal con OC");
        var resSave = await service.SaveWarehouseReceiptAdjustmentLegacyAsync(validReq, ct);
        resSave.IsSuccess.Should().BeTrue();
        resSave.Value.Id.Should().BeGreaterThan(0);
        resSave.Value.ReceiptFolio.Should().StartWith("REC-");
        resSave.Value.SupplierName.Should().Be("Frenos y Partes de México SA");

        // 4. Update
        var updateReq = new SaveWarehouseReceiptAdjustmentLegacyRequest(
            TenantAlpha, resSave.Value.Id, 10, "OC-2026-001", "A", "9988-REV", DateTime.UtcNow, 5500m, 880m, 6380m,
            false, false, "Frenos y Partes de México SA", 12, "Roberto Carlos", "Ajuste de precio revisado");
        var resUpdate = await service.SaveWarehouseReceiptAdjustmentLegacyAsync(updateReq, ct);
        resUpdate.IsSuccess.Should().BeTrue();
        resUpdate.Value.InvoiceTotal.Should().Be(6380m);

        // 5. Query list and isolation
        var listAlpha = await service.GetWarehouseReceiptAdjustmentsLegacyAsync(TenantAlpha, ct);
        listAlpha.IsSuccess.Should().BeTrue();
        listAlpha.Value.Should().ContainSingle(x => x.Id == resSave.Value.Id);

        var listBeta = await service.GetWarehouseReceiptAdjustmentsLegacyAsync(TenantBeta, ct);
        listBeta.IsSuccess.Should().BeTrue();
        listBeta.Value.Should().BeEmpty();

        // 6. Delete
        var delRes = await service.DeleteWarehouseReceiptAdjustmentLegacyAsync(TenantAlpha, resSave.Value.Id, "ADMIN", ct);
        delRes.IsSuccess.Should().BeTrue();

        var listAfterDel = await service.GetWarehouseReceiptAdjustmentsLegacyAsync(TenantAlpha, ct);
        listAfterDel.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task WarehouseReceiptAdjustmentLegacy_Saves_WithoutPurchaseOrder_And_WithoutInvoice()
    {
        using var db = CreateInMemoryDbContext();
        var tenantMock = new Mock<ITenantPolicyProvider>();
        var service = new WarehouseInventoryService(db, tenantMock.Object);
        var ct = CancellationToken.None;

        // abcEntradasAlmacenSinOrdenesdeCompra.aspx parity: WithoutPurchaseOrder = true, WithoutInvoice = true
        var directAdjustmentReq = new SaveWarehouseReceiptAdjustmentLegacyRequest(
            TenantAlpha, null, 15, null, null, null, null, 0m, 0m, 0m,
            true, true, "Inventario Inicial / Donación", null, "Supervisor Almacén", "Ajuste físico directo sin OC");

        var saveRes = await service.SaveWarehouseReceiptAdjustmentLegacyAsync(directAdjustmentReq, ct);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.WithoutPurchaseOrder.Should().BeTrue();
        saveRes.Value.WithoutInvoice.Should().BeTrue();
        saveRes.Value.PurchaseOrderFolio.Should().BeNull();
        saveRes.Value.Status.Should().Be("APLICADO");

        // Query by ID
        var getByIdRes = await service.GetWarehouseReceiptAdjustmentByIdLegacyAsync(TenantAlpha, saveRes.Value.Id, ct);
        getByIdRes.IsSuccess.Should().BeTrue();
        getByIdRes.Value.Remarks.Should().Be("Ajuste físico directo sin OC");
    }

    [Fact]
    public async Task YardVehicleMovementLegacy_ValidatesFields_SavesMovements_And_IsolatesTenancy()
    {
        using var db = CreateInMemoryDbContext();
        var tenantMock = new Mock<ITenantPolicyProvider>();
        var service = new YardOperationsYmsService(db, tenantMock.Object, NullLogger<YardOperationsYmsService>.Instance);
        var ct = CancellationToken.None;

        // 1. Validation: missing VIN and Eco
        var invalidReq = new SaveYardVehicleMovementLegacyRequest(
            TenantAlpha, null, 1, "", "", "Chofer 1", "PLK-9988", "ENTRADA", "A", "10", "1", "NAVE-1", null);
        var res1 = await service.SaveYardVehicleMovementLegacyAsync(invalidReq, ct);
        res1.IsSuccess.Should().BeFalse();

        // 2. Valid Entry Save (abcEntradasSalidasPatios.aspx)
        var validReq = new SaveYardVehicleMovementLegacyRequest(
            TenantAlpha, null, 1, "3AKJH67899X100234", "T-801", "Pedro Infante", "99-AA-1B",
            "ENTRADA", "PATIO-NORTE", "STALL-04", "FILA-2", "ALMACEN-CENTRAL", DateTime.UtcNow.AddDays(2));
        var saveRes = await service.SaveYardVehicleMovementLegacyAsync(validReq, ct);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.Status.Should().Be("EN_PATIO");
        saveRes.Value.TruckEconomicNumber.Should().Be("T-801");

        // 3. Exit Update
        var exitReq = new SaveYardVehicleMovementLegacyRequest(
            TenantAlpha, saveRes.Value.Id, 1, "3AKJH67899X100234", "T-801", "Pedro Infante", "99-AA-1B",
            "SALIDA", "PATIO-NORTE", "STALL-04", "FILA-2", "ALMACEN-CENTRAL", DateTime.UtcNow.AddDays(2));
        var exitRes = await service.SaveYardVehicleMovementLegacyAsync(exitReq, ct);
        exitRes.IsSuccess.Should().BeTrue();
        exitRes.Value.OperationType.Should().Be("SALIDA");
        exitRes.Value.Status.Should().Be("FUERA_DE_PATIO");

        // 4. Tenancy Isolation
        var listAlpha = await service.GetYardVehicleMovementsLegacyAsync(TenantAlpha, ct);
        listAlpha.Value.Should().ContainSingle(x => x.Id == saveRes.Value.Id);

        var listBeta = await service.GetYardVehicleMovementsLegacyAsync(TenantBeta, ct);
        listBeta.Value.Should().BeEmpty();

        // 5. Delete
        var delRes = await service.DeleteYardVehicleMovementLegacyAsync(TenantAlpha, saveRes.Value.Id, "DISPATCHER", ct);
        delRes.IsSuccess.Should().BeTrue();

        var listAfterDel = await service.GetYardVehicleMovementsLegacyAsync(TenantAlpha, ct);
        listAfterDel.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task ComputerAssetLegacy_Validates_And_SavesComputerAsset()
    {
        using var db = CreateInMemoryDbContext();
        var tenantMock = new Mock<ITenantPolicyProvider>();
        var service = new ItAssetsService(db, tenantMock.Object, NullLogger<ItAssetsService>.Instance);
        var ct = CancellationToken.None;

        // 1. Validation: missing serial
        var invalidReq = new SaveComputerAssetLegacyRequest(
            TenantAlpha, null, "", "Dell", "Latitude 5420", "Intel Core i7-1185G7", 16,
            24500m, "Dell México", DateTime.UtcNow.AddMonths(-6), "LAP-01", "Windows 11 Pro", DateTime.UtcNow.AddYears(2), 1);
        var res1 = await service.SaveComputerAssetLegacyAsync(invalidReq, ct);
        res1.IsSuccess.Should().BeFalse();

        // 2. Valid Save (abcEquipoComputo.aspx)
        var validReq = new SaveComputerAssetLegacyRequest(
            TenantAlpha, null, "SN-DELL-887766", "Dell", "Latitude 5420", "Intel Core i7-1185G7", 16,
            24500m, "Dell México", DateTime.UtcNow.AddMonths(-6), "LAP-01", "Windows 11 Pro", DateTime.UtcNow.AddYears(2), 1);
        var saveRes = await service.SaveComputerAssetLegacyAsync(validReq, ct);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.SerialNumber.Should().Be("SN-DELL-887766");
        saveRes.Value.Status.Should().Be("ACTIVO");

        // 3. Update
        var updateReq = new SaveComputerAssetLegacyRequest(
            TenantAlpha, saveRes.Value.Id, "SN-DELL-887766", "Dell", "Latitude 5420", "Intel Core i7-1185G7", 32,
            27000m, "Dell México", DateTime.UtcNow.AddMonths(-6), "LAP-01-UPG", "Windows 11 Pro", DateTime.UtcNow.AddYears(2), 1);
        var updateRes = await service.SaveComputerAssetLegacyAsync(updateReq, ct);
        updateRes.IsSuccess.Should().BeTrue();
        updateRes.Value.RamGb.Should().Be(32);
        updateRes.Value.Hostname.Should().Be("LAP-01-UPG");

        // 4. Delete
        var delRes = await service.DeleteComputerAssetLegacyAsync(TenantAlpha, saveRes.Value.Id, "IT_ADMIN", ct);
        delRes.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task ComputerAccessoryLegacy_Validates_And_SavesComputerAccessory()
    {
        using var db = CreateInMemoryDbContext();
        var tenantMock = new Mock<ITenantPolicyProvider>();
        var service = new ItAssetsService(db, tenantMock.Object, NullLogger<ItAssetsService>.Instance);
        var ct = CancellationToken.None;

        // 1. Validation: missing accessory type
        var invalidReq = new SaveComputerAccessoryLegacyRequest(
            TenantAlpha, null, "", "Logitech", "MX Master 3S", "SN-LOGI-9988", 2200m, "Logitech Store", DateTime.UtcNow, "Mouse ergonómico");
        var res1 = await service.SaveComputerAccessoryLegacyAsync(invalidReq, ct);
        res1.IsSuccess.Should().BeFalse();

        // 2. Valid Save (abcEquipoComputoAccesorios.aspx)
        var validReq = new SaveComputerAccessoryLegacyRequest(
            TenantAlpha, null, "MOUSE", "Logitech", "MX Master 3S", "SN-LOGI-9988", 2200m, "Logitech Store", DateTime.UtcNow, "Mouse ergonómico");
        var saveRes = await service.SaveComputerAccessoryLegacyAsync(validReq, ct);
        saveRes.IsSuccess.Should().BeTrue();
        saveRes.Value.AccessoryType.Should().Be("MOUSE");
        saveRes.Value.Status.Should().Be("DISPONIBLE");

        // 3. Update
        var updateReq = new SaveComputerAccessoryLegacyRequest(
            TenantAlpha, saveRes.Value.Id, "TECLADO_MECANICO", "Keychron", "K2 Pro", "SN-KC-1122", 2800m, "Keychron Store", DateTime.UtcNow, "Teclado mecánico wireless");
        var updateRes = await service.SaveComputerAccessoryLegacyAsync(updateReq, ct);
        updateRes.IsSuccess.Should().BeTrue();
        updateRes.Value.AccessoryType.Should().Be("TECLADO_MECANICO");
        updateRes.Value.Brand.Should().Be("Keychron");

        // 4. Delete
        var delRes = await service.DeleteComputerAccessoryLegacyAsync(TenantAlpha, saveRes.Value.Id, "IT_ADMIN", ct);
        delRes.IsSuccess.Should().BeTrue();
    }
}
