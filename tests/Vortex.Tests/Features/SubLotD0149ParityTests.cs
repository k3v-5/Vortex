using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetTeams.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0149ParityTests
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
    public async Task GeographicStatesLegacy_ValidatesSavesUpdatesAndDeletes_States()
    {
        using var db = CreateInMemoryDbContext();
        var tenantMock = new Mock<ITenantPolicyProvider>();
        var service = new GeographicTerritoryService(db, tenantMock.Object, NullLogger<GeographicTerritoryService>.Instance);
        var ct = CancellationToken.None;

        var invalidName = await service.SaveLegacyStateAsync(new LegacyStateSaveRequest(null, TenantAlpha, 1, "", "NL", "ADMIN"), ct);
        invalidName.IsSuccess.Should().BeFalse();

        var invalidCode = await service.SaveLegacyStateAsync(new LegacyStateSaveRequest(null, TenantAlpha, 1, "Nuevo León", "", "ADMIN"), ct);
        invalidCode.IsSuccess.Should().BeFalse();

        // Alta 1:1 con abcEstados.aspx (normaliza clave a mayúsculas y genera mensaje legacy)
        var created = await service.SaveLegacyStateAsync(new LegacyStateSaveRequest(null, TenantAlpha, 1, "Nuevo León", "nl", "ADMIN"), ct);
        created.IsSuccess.Should().BeTrue();
        created.Value.StateCode.Should().Be("NL");
        created.Value.Message.Should().Be($"El registro <b>{created.Value.Id}</b> fue guardado!.");

        // Edición y verificación de aislamiento multitenant
        var updated = await service.SaveLegacyStateAsync(new LegacyStateSaveRequest(created.Value.Id, TenantAlpha, 1, "Nuevo León Mod", "nle", "ADMIN"), ct);
        updated.IsSuccess.Should().BeTrue();
        updated.Value.Name.Should().Be("Nuevo León Mod");
        updated.Value.StateCode.Should().Be("NLE");

        var crossTenant = await service.GetLegacyStateByIdAsync(created.Value.Id, TenantBeta, ct);
        crossTenant.IsSuccess.Should().BeFalse();

        var deleted = await service.DeleteLegacyStateAsync(created.Value.Id, TenantAlpha, "ADMIN", ct);
        deleted.IsSuccess.Should().BeTrue();

        var afterDelete = await service.GetLegacyStateByIdAsync(created.Value.Id, TenantAlpha, ct);
        afterDelete.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task StatusColorsLegacy_ValidatesColorSelectionSavesAndDeletes()
    {
        using var db = CreateInMemoryDbContext();
        var tenantMock = new Mock<ITenantPolicyProvider>();
        var service = new SystemAdministrationService(db, tenantMock.Object);
        var ct = CancellationToken.None;

        var noName = await service.SaveLegacyStatusColorAsync(new LegacyStatusColorSaveRequest(null, TenantAlpha, "", false, true, false, "ADMIN"), ct);
        noName.IsSuccess.Should().BeFalse();
        noName.Error.Should().Be("El campo Nombre es requerido.");

        var noColor = await service.SaveLegacyStatusColorAsync(new LegacyStatusColorSaveRequest(null, TenantAlpha, "Alerta Demora", false, false, false, "ADMIN"), ct);
        noColor.IsSuccess.Should().BeFalse();
        noColor.Error.Should().Be("No se pudo guardar, porfavor seleccione un color");

        // Alta amarillo -> actualización a rojo
        var created = await service.SaveLegacyStatusColorAsync(new LegacyStatusColorSaveRequest(null, TenantAlpha, "En Precaución", false, true, false, "ADMIN"), ct);
        created.IsSuccess.Should().BeTrue();
        created.Value.StatusCode.Should().Be(200);
        created.Value.Amarillo.Should().BeTrue();

        var updated = await service.SaveLegacyStatusColorAsync(new LegacyStatusColorSaveRequest(created.Value.Id, TenantAlpha, "Crítico Vencido", false, false, true, "ADMIN"), ct);
        updated.IsSuccess.Should().BeTrue();
        updated.Value.Rojo.Should().BeTrue();

        var fetched = await service.GetLegacyStatusColorByIdAsync(created.Value.Id, TenantAlpha, ct);
        fetched.IsSuccess.Should().BeTrue();
        fetched.Value.Rojo.Should().BeTrue();
        fetched.Value.Verde.Should().BeFalse();

        var crossTenant = await service.GetLegacyStatusColorByIdAsync(created.Value.Id, TenantBeta, ct);
        crossTenant.IsSuccess.Should().BeFalse();

        var emptyDel = await service.DeleteLegacyStatusColorAsync(0, TenantAlpha, "ADMIN", ct);
        emptyDel.IsSuccess.Should().BeFalse();
        emptyDel.Error.Should().Be("No hay un estatus seleccionado para eliminar.");

        var deleted = await service.DeleteLegacyStatusColorAsync(created.Value.Id, TenantAlpha, "ADMIN", ct);
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task UnitStatusesLegacy_ValidatesSavesUpdatesAndSoftDeletes_UnitStatuses()
    {
        using var db = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        var tenantCtxMock = new Mock<ITenantContext>();
        tenantCtxMock.Setup(t => t.CurrentCompanyId).Returns(TenantAlpha);

        var service = new FleetTeamAndCrewService(
            db,
            policyMock.Object,
            tenantCtxMock.Object,
            NullLogger<FleetTeamAndCrewService>.Instance,
            new Mock<IValidator<CreateOrUpdateFleetTeamCrewRequest>>().Object,
            new Mock<IValidator<CreateOrUpdateUnitStatusRequest>>().Object,
            new Mock<IValidator<RecordUnitStatusTransitionRequest>>().Object,
            new Mock<IValidator<CreateOrUpdateUnitGroupRequest>>().Object,
            new Mock<IValidator<CreateOrUpdateUnitCategoryRequest>>().Object,
            new Mock<IValidator<CreateOrUpdateForeignUnitRequest>>().Object,
            new Mock<IValidator<RegisterShiftLogRequest>>().Object,
            new Mock<IValidator<ModifyAssignedUnitOrOperatorRequest>>().Object);

        var ct = CancellationToken.None;

        var emptyDesc = await service.SaveLegacyUnitStatusAsync(new LegacyUnitStatusSaveRequest(null, TenantAlpha, "", "FLEET_ADMIN"), ct);
        emptyDesc.IsSuccess.Should().BeFalse();
        emptyDesc.Error.Should().Be("Favor de capturar la Descripción");

        var saved = await service.SaveLegacyUnitStatusAsync(new LegacyUnitStatusSaveRequest(null, TenantAlpha, "En Taller Preventivo", "FLEET_ADMIN"), ct);
        saved.IsSuccess.Should().BeTrue();
        saved.Value.StatusCode.Should().Be("EN_TALLER_PREVENTIVO");
        saved.Value.Message.Should().Be("Registro Guardado.");

        var updated = await service.SaveLegacyUnitStatusAsync(new LegacyUnitStatusSaveRequest(saved.Value.Id, TenantAlpha, "En Taller Correctivo", "FLEET_ADMIN"), ct);
        updated.IsSuccess.Should().BeTrue();
        updated.Value.Description.Should().Be("En Taller Correctivo");

        var invalidDel = await service.DeleteLegacyUnitStatusAsync(0, TenantAlpha, "FLEET_ADMIN", ct);
        invalidDel.IsSuccess.Should().BeFalse();
        invalidDel.Error.Should().Be("Favor de seleccionar un registro.");

        var deleted = await service.DeleteLegacyUnitStatusAsync(saved.Value.Id, TenantAlpha, "FLEET_ADMIN", ct);
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Registro Eliminado.");

        var afterDel = await service.GetLegacyUnitStatusByIdAsync(saved.Value.Id, TenantAlpha, ct);
        afterDel.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task WarehouseStockAdjustmentsLegacy_ValidatesClosedPeriodZeroPriceRuleAndExchangeRate()
    {
        using var db = CreateInMemoryDbContext();
        var tenantMock = new Mock<ITenantPolicyProvider>();
        var service = new WarehouseInventoryService(db, tenantMock.Object);
        var ct = CancellationToken.None;

        var closedDate = new DateTime(2026, 2, 15, 10, 0, 0, DateTimeKind.Utc);
        var openDate = new DateTime(2026, 3, 15, 10, 0, 0, DateTimeKind.Utc);

        db.ErpAccountingPeriods.Add(new ErpAccountingPeriod
        {
            CompanyId = TenantAlpha,
            FiscalYear = 2026,
            PeriodMonth = 2,
            IsClosed = true
        });
        db.WarehouseStockItems.Add(new WarehouseStockItem
        {
            CompanyId = TenantAlpha,
            WarehouseStoreId = 5,
            ProductId = 50,
            ProductCode = "FIL-050",
            Description = "Filtro Aceite Motor",
            CurrentPhysicalStock = 10m,
            AvailableStock = 10m
        });
        await db.SaveChangesAsync(ct);

        // 1. Bloqueo por periodo contable cerrado
        var closedReq = new LegacyWarehouseStockAdjustmentRequest(
            null, TenantAlpha, 5, 50, "FIL-050", "Filtro Aceite", 25m, 1, 180m, 5m, 50m, true,
            "Conteo mensual", 10, closedDate, "MXN", 1m, "ALMACENISTA");
        var closedRes = await service.SaveWarehouseStockAdjustmentLegacyAsync(closedReq, ct);
        closedRes.IsSuccess.Should().BeFalse();
        closedRes.Error.Should().Contain("periodo contable cerrado");

        // 2. Bloqueo por precio <= 0 (regla activa / default)
        var zeroPriceReq = closedReq with { AdjustmentDateUtc = openDate, UnitPrice = 0m };
        var zeroRes = await service.SaveWarehouseStockAdjustmentLegacyAsync(zeroPriceReq, ct);
        zeroRes.IsSuccess.Should().BeFalse();
        zeroRes.Error.Should().Contain("precio menor o igual a 0");

        // 3. Ajuste válido en periodo abierto sincronizando WarehouseStockItem
        var validReq = closedReq with { AdjustmentDateUtc = openDate, StockQuantity = 25m, UnitPrice = 200m };
        var savedRes = await service.SaveWarehouseStockAdjustmentLegacyAsync(validReq, ct);
        savedRes.IsSuccess.Should().BeTrue();
        savedRes.Value.TotalValue.Should().Be(5000m);
        savedRes.Value.Message.Should().Be("Se Guardo Correctamente.");

        var syncedItem = await db.WarehouseStockItems.FirstAsync(s => s.CompanyId == TenantAlpha && s.ProductId == 50, ct);
        syncedItem.CurrentPhysicalStock.Should().Be(25m);
        syncedItem.TotalInventoryValue.Should().Be(5000m);

        // 4. Consulta real de tipo de cambio de OC autorizada (stp_OrdenCompra_Producto_UltimoTipoCambioAutorizado_Get)
        var noPoRate = await service.GetProductExchangeRateLegacyAsync(TenantAlpha, 50, ct);
        noPoRate.IsSuccess.Should().BeTrue();
        noPoRate.Value.HasPurchaseOrder.Should().Be(0);

        var po = new PurchaseOrder(TenantAlpha, "OC-2026-01", 9, "Proveedor Diesel", 1, "Comprador", 5, "Almacen Central", "Patio", "USD", null, "ADMIN");
        po.AddItem(50, "FIL-050", "Filtro Aceite", 10m, 15m, 16m, "ADMIN");
        po.Authorize("DIRECTOR");
        db.PurchaseOrders.Add(po);
        await db.SaveChangesAsync(ct);

        var withPoRate = await service.GetProductExchangeRateLegacyAsync(TenantAlpha, 50, ct);
        withPoRate.IsSuccess.Should().BeTrue();
        withPoRate.Value.HasPurchaseOrder.Should().Be(1);
    }

    [Fact]
    public async Task VendorComplianceDocumentLegacy_ValidatesSavesUpdatesAndDeletes()
    {
        using var db = CreateInMemoryDbContext();
        var policyMock = new Mock<ITenantPolicyProvider>();
        var service = new VendorPortalService(
            db,
            policyMock.Object,
            new Mock<IValidator<CreateVendorPortalAccountRequest>>().Object,
            new Mock<IValidator<UploadComplianceDocumentRequest>>().Object,
            new Mock<IValidator<ScheduleDockAppointmentRequest>>().Object,
            new Mock<IValidator<SubmitPreInvoiceRequest>>().Object,
            new Mock<IValidator<AddSubmissionObservationRequest>>().Object);

        var ct = CancellationToken.None;

        var invalidVendor = await service.SaveLegacyComplianceDocumentAsync(
            new LegacyVendorComplianceDocumentSaveRequest(null, TenantAlpha, 0, "OPINION_32D", "32D.pdf", "", null, "", "PORTAL"), ct);
        invalidVendor.IsSuccess.Should().BeFalse();

        var invalidDocType = await service.SaveLegacyComplianceDocumentAsync(
            new LegacyVendorComplianceDocumentSaveRequest(null, TenantAlpha, 77, "", "32D.pdf", "", null, "", "PORTAL"), ct);
        invalidDocType.IsSuccess.Should().BeFalse();

        var expiry = DateTime.UtcNow.AddDays(90);
        var saved = await service.SaveLegacyComplianceDocumentAsync(
            new LegacyVendorComplianceDocumentSaveRequest(null, TenantAlpha, 77, "opinion_32d", "Opinion_Marzo.pdf", "", expiry, "Vigencia trimestral", "PORTAL"), ct);
        saved.IsSuccess.Should().BeTrue();
        saved.Value.DocumentType.Should().Be("OPINION_32D");
        saved.Value.VerificationStatus.Should().Be("PENDIENTE");
        saved.Value.Message.Should().Be("Expediente documental registrado correctamente.");

        var updated = await service.SaveLegacyComplianceDocumentAsync(
            new LegacyVendorComplianceDocumentSaveRequest(saved.Value.Id, TenantAlpha, 77, "opinion_32d", "Opinion_Abril.pdf", "/docs/77/abril.pdf", expiry.AddDays(30), "Actualizado", "PORTAL"), ct);
        updated.IsSuccess.Should().BeTrue();
        updated.Value.DocumentName.Should().Be("Opinion_Abril.pdf");

        var crossTenant = await service.GetLegacyComplianceDocumentByIdAsync(TenantBeta, saved.Value.Id, ct);
        crossTenant.IsSuccess.Should().BeFalse();

        var deleted = await service.DeleteLegacyComplianceDocumentAsync(TenantAlpha, saved.Value.Id, "ADMIN", ct);
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Expediente documental eliminado correctamente.");
    }
}
