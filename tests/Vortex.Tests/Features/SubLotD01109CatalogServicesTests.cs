using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Contracts;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01109CatalogServicesTests
{
    private const int TenantCompanyId = 1;
    private const int OtherCompanyId = 2;

    private static (VortexDbContext db, ITenantContext tenant) CreateDb(string prefix)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(TenantCompanyId);
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid()}")
            .Options;
        return (new VortexDbContext(options, tenantMock.Object), tenantMock.Object);
    }

    private static VendorPortalService CreateVendorPortalService(VortexDbContext db) => new(
        db,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<IValidator<CreateVendorPortalAccountRequest>>(),
        Mock.Of<IValidator<UploadComplianceDocumentRequest>>(),
        Mock.Of<IValidator<ScheduleDockAppointmentRequest>>(),
        Mock.Of<IValidator<SubmitPreInvoiceRequest>>(),
        Mock.Of<IValidator<AddSubmissionObservationRequest>>());

    private static PayrollService CreatePayrollService(VortexDbContext db, ITenantContext tenant) => new(
        db,
        Mock.Of<ITenantPolicyProvider>(),
        tenant,
        Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
        Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
        Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
        Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
        Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
        Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());

    private static WorkshopService CreateWorkshopService(VortexDbContext db, ITenantContext tenant) => new(
        db,
        Mock.Of<ITenantPolicyProvider>(),
        tenant,
        Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
        Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
        Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
        Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
        Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
        Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());

    [Fact]
    public async Task PaymentTypes_ShouldEnforceKeyNameUniquenessFilterAndTenantIsolation()
    {
        var (db, _) = CreateDb("D01109_PayTypes");
        await using var _ = db;
        var svc = new InvoiceService(db, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IPacTimbradoService>());

        var created = await svc.SavePaymentTypeLegacyAsync(
            TenantCompanyId,
            new SaveLegacyPaymentTypeRequest(0, TenantCompanyId, " trf01 ", "Transferencia Electrónica", "trf", "03"),
            "FINANZAS");
        created.IsSuccess.Should().BeTrue();
        created.Value!.Clave.Should().Be("TRF01");
        created.Value.NombreCorto.Should().Be("TRF");
        created.Value.CodigoSat.Should().Be("03");

        var dupClave = await svc.SavePaymentTypeLegacyAsync(
            TenantCompanyId,
            new SaveLegacyPaymentTypeRequest(0, TenantCompanyId, "TRF01", "Otro Nombre", "OTR", "03"),
            "FINANZAS");
        dupClave.IsSuccess.Should().BeFalse();
        dupClave.ErrorCode.Should().Be("CONFLICT");

        var dupName = await svc.SavePaymentTypeLegacyAsync(
            TenantCompanyId,
            new SaveLegacyPaymentTypeRequest(0, TenantCompanyId, "TRF02", "transferencia electrónica", "TR2", "03"),
            "FINANZAS");
        dupName.IsSuccess.Should().BeFalse();
        dupName.ErrorCode.Should().Be("CONFLICT");

        var otherTenantCreated = await svc.SavePaymentTypeLegacyAsync(
            OtherCompanyId,
            new SaveLegacyPaymentTypeRequest(0, OtherCompanyId, "TRF01", "Transferencia", "TRF", "03"),
            "OTHER");
        otherTenantCreated.IsSuccess.Should().BeTrue();

        var crossGet = await svc.GetPaymentTypeLegacyByIdAsync(OtherCompanyId, created.Value.Id);
        crossGet.IsSuccess.Should().BeFalse();
        crossGet.ErrorCode.Should().Be("NOT_FOUND");

        var filtered = await svc.ListPaymentTypesLegacyAsync(TenantCompanyId, "electrónica");
        filtered.IsSuccess.Should().BeTrue();
        filtered.Value.Should().ContainSingle(x => x.Id == created.Value.Id);

        var updated = await svc.SavePaymentTypeLegacyAsync(
            TenantCompanyId,
            new SaveLegacyPaymentTypeRequest(created.Value.Id, TenantCompanyId, "TRF01", "SPEI Bancario", "SPEI", "03"),
            "FINANZAS");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Nombre.Should().Be("SPEI Bancario");

        var deleted = await svc.DeletePaymentTypeLegacyAsync(TenantCompanyId, created.Value.Id, "FINANZAS");
        deleted.IsSuccess.Should().BeTrue();

        var afterDelete = await svc.ListPaymentTypesLegacyAsync(TenantCompanyId);
        afterDelete.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task EvidenceTypes_ShouldSupportCrudFilterAndTenantIsolation()
    {
        var (db, _) = CreateDb("D01109_Evidence");
        await using var _ = db;
        var svc = CreateVendorPortalService(db);

        var created = await svc.SaveEvidenceTypeLegacyAsync(
            TenantCompanyId,
            new SaveVendorEvidenceTypeLegacyRequest(0, TenantCompanyId, "POD SELLADO", "Evidencia POD sellada por almacén", true, ".pdf,.png"),
            "COMPRAS");
        created.IsSuccess.Should().BeTrue();
        created.Value!.Nombre.Should().Be("POD SELLADO");

        var duplicate = await svc.SaveEvidenceTypeLegacyAsync(
            TenantCompanyId,
            new SaveVendorEvidenceTypeLegacyRequest(0, TenantCompanyId, "pod sellado", "Duplicado"),
            "COMPRAS");
        duplicate.IsSuccess.Should().BeFalse();
        duplicate.ErrorCode.Should().Be("CONFLICT");

        var filtered = await svc.ListEvidenceTypesLegacyAsync(TenantCompanyId, "almacén");
        filtered.IsSuccess.Should().BeTrue();
        filtered.Value.Should().ContainSingle(x => x.Id == created.Value.Id);

        var crossTenant = await svc.GetEvidenceTypeLegacyByIdAsync(OtherCompanyId, created.Value.Id);
        crossTenant.IsSuccess.Should().BeFalse();
        crossTenant.ErrorCode.Should().Be("NOT_FOUND");

        var deleted = await svc.DeleteEvidenceTypeLegacyAsync(TenantCompanyId, created.Value.Id, "COMPRAS");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Se ha eliminado exitosamente.");
    }

    [Fact]
    public async Task WeekTypes_ShouldValidateSaveSyncWithWorkforceAndSoftDelete()
    {
        var (db, tenant) = CreateDb("D01109_WeekTypes");
        await using var _ = db;
        var payrollSvc = CreatePayrollService(db, tenant);
        var workforceSvc = new WorkforceAttendanceService(db, Mock.Of<ITenantPolicyProvider>());

        var blank = await payrollSvc.SaveWeekTypeLegacyAsync(
            TenantCompanyId,
            new SavePayrollWeekTypeLegacyRequest(0, TenantCompanyId, "   "),
            "NOMINA");
        blank.IsSuccess.Should().BeFalse();
        blank.ErrorCode.Should().Be("VALIDATION_ERROR");

        var created = await payrollSvc.SaveWeekTypeLegacyAsync(
            TenantCompanyId,
            new SavePayrollWeekTypeLegacyRequest(0, TenantCompanyId, "Semana Especial Nocturna", "Turno nocturno operadores"),
            "NOMINA");
        created.IsSuccess.Should().BeTrue();
        created.Value!.Message.Should().Be("Registro guardado correctamente");

        var duplicate = await payrollSvc.SaveWeekTypeLegacyAsync(
            TenantCompanyId,
            new SavePayrollWeekTypeLegacyRequest(0, TenantCompanyId, "semana especial nocturna", "Dup"),
            "NOMINA");
        duplicate.IsSuccess.Should().BeFalse();
        duplicate.ErrorCode.Should().Be("CONFLICT");

        var syncedList = await workforceSvc.ListPayrollWeekTypesLegacyAsync(TenantCompanyId);
        syncedList.IsSuccess.Should().BeTrue();
        syncedList.Value.Should().Contain(w => w.Name == "Semana Especial Nocturna");

        var updated = await payrollSvc.SaveWeekTypeLegacyAsync(
            TenantCompanyId,
            new SavePayrollWeekTypeLegacyRequest(created.Value.Id, TenantCompanyId, "Semana Nocturna B", "Actualizada"),
            "NOMINA");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Nombre.Should().Be("Semana Nocturna B");

        var deleted = await payrollSvc.DeleteWeekTypeLegacyAsync(TenantCompanyId, created.Value.Id, "NOMINA");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Registro eliminado correctamente");

        var listAfter = await payrollSvc.ListWeekTypesLegacyAsync(TenantCompanyId);
        listAfter.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task ServiceTypes_ShouldEnforceCodeNameUniquenessFilterAndSoftDelete()
    {
        var (db, tenant) = CreateDb("D01109_SvcTypes");
        await using var _ = db;
        var svc = CreateWorkshopService(db, tenant);

        var created = await svc.SaveServiceTypeLegacyAsync(
            TenantCompanyId,
            new SaveServiceTypeCatalogLegacyRequest(0, TenantCompanyId, "prev1", "Mantenimiento Preventivo", "norte"),
            "TALLER");
        created.IsSuccess.Should().BeTrue();
        created.Value!.Codigo.Should().Be("PREV1");
        created.Value.Corredor.Should().Be("NORTE");

        var dupCode = await svc.SaveServiceTypeLegacyAsync(
            TenantCompanyId,
            new SaveServiceTypeCatalogLegacyRequest(0, TenantCompanyId, "PREV1", "Otro"),
            "TALLER");
        dupCode.IsSuccess.Should().BeFalse();
        dupCode.ErrorCode.Should().Be("CONFLICT");

        var filtered = await svc.ListServiceTypesLegacyAsync(TenantCompanyId, "NORTE");
        filtered.Value.Should().ContainSingle(x => x.Id == created.Value.Id);

        var crossGet = await svc.GetServiceTypeLegacyByIdAsync(OtherCompanyId, created.Value.Id);
        crossGet.IsSuccess.Should().BeFalse();
        crossGet.ErrorCode.Should().Be("NOT_FOUND");

        var deleted = await svc.DeleteServiceTypeLegacyAsync(TenantCompanyId, created.Value.Id, "TALLER");
        deleted.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task SoilTypes_ShouldUppercaseNameGenerateCodeAndBlockDeleteWhenLinkedToTire()
    {
        var (db, _) = CreateDb("D01109_Soil");
        await using var _ = db;
        var svc = new GeographicTerritoryService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<GeographicTerritoryService>.Instance);

        var empty = await svc.SaveSoilTypeLegacyAsync(
            TenantCompanyId,
            new SaveSoilTypeLegacyRequest(0, TenantCompanyId, ""),
            "OPS");
        empty.IsSuccess.Should().BeFalse();
        empty.Error.Should().Be("Ingresar un Nombre!.");

        var created = await svc.SaveSoilTypeLegacyAsync(
            TenantCompanyId,
            new SaveSoilTypeLegacyRequest(0, TenantCompanyId, "terracería pesada", null, "TERRACERIA", 1.35m, 1.45m, true),
            "OPS");
        created.IsSuccess.Should().BeTrue();
        created.Value!.Nombre.Should().Be("TERRACERÍA PESADA");
        created.Value.Codigo.Should().StartWith("SUE-");
        created.Value.FactorResistencia.Should().Be(1.35m);

        var selectZero = await svc.DeleteSoilTypeLegacyAsync(TenantCompanyId, 0, "OPS");
        selectZero.IsSuccess.Should().BeFalse();
        selectZero.Error.Should().Be("Debe Seleccionar un registro a eliminar!.");

        var linkedTire = new TireAssetCatalogRecord
        {
            CompanyId = TenantCompanyId,
            ConsecutiveNumber = 9001,
            TireCode = "LL-9001",
            TireSeries = "S1",
            Month = "11",
            Year = "2026",
            SoilTerrainTypeId = created.Value.Id
        };
        db.TireAssetCatalogRecords.Add(linkedTire);
        await db.SaveChangesAsync();

        var blocked = await svc.DeleteSoilTypeLegacyAsync(TenantCompanyId, created.Value.Id, "OPS");
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("CONFLICT");
        blocked.Error.Should().Be($"El registro no se puede eliminar porque esta ligado a la Llanta con id: {linkedTire.Id}");

        linkedTire.IsDeleted = true;
        await db.SaveChangesAsync();

        var deleted = await svc.DeleteSoilTypeLegacyAsync(TenantCompanyId, created.Value.Id, "OPS");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("El registro ha sido eliminado correctamente!");
    }

    [Fact]
    public async Task VehicleTypes_ShouldProtectGlobalSystemRowsValidateSubTypeAndRejectDuplicates()
    {
        var (db, _) = CreateDb("D01109_VehTypes");
        await using var _ = db;
        var svc = new FleetEquipmentTaxonomyService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<FleetEquipmentTaxonomyService>.Instance);

        var globalRow = new VehicleTypeCatalogRecord
        {
            CompanyId = null,
            Code = "TRAC",
            Name = "TRACTOCAMION GLOBAL",
            SubType = "CON MOTOR",
            Status = "ACTIVO",
            CreatedBy = "SYSTEM"
        };
        db.VehicleTypeCatalogRecords.Add(globalRow);
        await db.SaveChangesAsync();

        var list = await svc.ListVehicleTypesLegacyAsync(TenantCompanyId);
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().Contain(v => v.Id == globalRow.Id && v.IsGlobal && !v.IsEditable);

        var editGlobal = await svc.SaveVehicleTypeLegacyAsync(
            TenantCompanyId,
            new SaveVehicleTypeCatalogLegacyRequest(globalRow.Id, TenantCompanyId, "TRAC", "CAMBIO", "CON MOTOR"),
            "FLOTA");
        editGlobal.IsSuccess.Should().BeFalse();
        editGlobal.ErrorCode.Should().Be("CONFLICT");
        editGlobal.Error.Should().Be("No tiene permisos para editar, guardar o eliminar este registro");

        var deleteGlobal = await svc.DeleteVehicleTypeLegacyAsync(TenantCompanyId, globalRow.Id, "FLOTA");
        deleteGlobal.IsSuccess.Should().BeFalse();
        deleteGlobal.ErrorCode.Should().Be("CONFLICT");
        deleteGlobal.Error.Should().Be("No tiene permisos para editar, guardar o eliminar este registro");

        var dupGlobalCode = await svc.SaveVehicleTypeLegacyAsync(
            TenantCompanyId,
            new SaveVehicleTypeCatalogLegacyRequest(0, TenantCompanyId, "TRAC", "Otro Nombre", "CON MOTOR"),
            "FLOTA");
        dupGlobalCode.IsSuccess.Should().BeFalse();
        dupGlobalCode.Error.Should().Be("El registro ya existe con el codigo o con el nombre.");

        var badSubType = await svc.SaveVehicleTypeLegacyAsync(
            TenantCompanyId,
            new SaveVehicleTypeCatalogLegacyRequest(0, TenantCompanyId, "CAJ1", "CAJA SECA 53", "OTRO"),
            "FLOTA");
        badSubType.IsSuccess.Should().BeFalse();
        badSubType.ErrorCode.Should().Be("VALIDATION_ERROR");

        var created = await svc.SaveVehicleTypeLegacyAsync(
            TenantCompanyId,
            new SaveVehicleTypeCatalogLegacyRequest(0, TenantCompanyId, "caj53", "CAJA SECA 53", "sin motor"),
            "FLOTA");
        created.IsSuccess.Should().BeTrue();
        created.Value!.Codigo.Should().Be("CAJ53");
        created.Value.SubTipo.Should().Be("SIN MOTOR");
        created.Value.IsGlobal.Should().BeFalse();
        created.Value.IsEditable.Should().BeTrue();

        var crossGet = await svc.GetVehicleTypeLegacyByIdAsync(OtherCompanyId, created.Value.Id);
        crossGet.IsSuccess.Should().BeFalse();
        crossGet.ErrorCode.Should().Be("NOT_FOUND");

        var deleted = await svc.DeleteVehicleTypeLegacyAsync(TenantCompanyId, created.Value.Id, "FLOTA");
        deleted.IsSuccess.Should().BeTrue();
    }
}
