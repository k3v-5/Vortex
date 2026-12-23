using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0188ParityTests
{
    private const int TenantA = 11;
    private const int TenantB = 22;

    private static VortexDbContext CreateDb(string name) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);

    private static ITenantContext CreateTenant(int companyId, string user = "AUDITOR")
    {
        var mock = new Mock<ITenantContext>();
        mock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        mock.Setup(t => t.CurrentUser).Returns(user);
        return mock.Object;
    }

    private static FleetMasterService CreateFleetService(VortexDbContext db, int companyId = TenantA) =>
        new(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            CreateTenant(companyId),
            NullLogger<FleetMasterService>.Instance,
            Mock.Of<IValidator<CreateUnitRequest>>(),
            Mock.Of<IValidator<UpdateUnitRequest>>(),
            Mock.Of<IValidator<CreateCompanyRequest>>(),
            Mock.Of<IValidator<UpdateCompanyRequest>>());

    private static TripProfitabilityService CreateTripProfitabilityService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>());

    private static RoutePlanningService CreateRoutePlanningService(VortexDbContext db, int companyId = TenantA) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), CreateTenant(companyId), NullLogger<RoutePlanningService>.Instance);

    private static SecurityEscortService CreateSecurityService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<ISecurityEscortAndRiskPolicy>(It.IsAny<int>()))
            .Returns(new DefaultSecurityEscortPolicy());
        return new SecurityEscortService(db, pp.Object);
    }

    private static YardManagementService CreateYardService(VortexDbContext db, int companyId = TenantA) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), CreateTenant(companyId), NullLogger<YardManagementService>.Instance);

    private static ShippingOrderSpecializedService CreateShippingSpecializedService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<ShippingOrderSpecializedService>.Instance);

    [Fact]
    public async Task AbcParametrosCostosViaje_ValidatesPercentageBoundsAndTenantIsolation()
    {
        using var db = CreateDb("D0188_CostParams");
        var svc = CreateTripProfitabilityService(db);

        var badTenant = await svc.SaveTripCostParametersLegacyAsync(0, new SaveTripCostParametersLegacyRequest(0, 10m, 1m, 22m, 3m), "USR1");
        badTenant.IsSuccess.Should().BeFalse();
        badTenant.Error.Should().Be("Empresa requerida.");

        var over100 = await svc.SaveTripCostParametersLegacyAsync(TenantA, new SaveTripCostParametersLegacyRequest(TenantA, 100.5m, 1m, 22m, 3m), "USR1");
        over100.IsSuccess.Should().BeFalse();
        over100.Error.Should().Be("El porcentaje de gastos no puede ser mayor al 100%");

        var below0 = await svc.SaveTripCostParametersLegacyAsync(TenantA, new SaveTripCostParametersLegacyRequest(TenantA, -0.1m, 1m, 22m, 3m), "USR1");
        below0.IsSuccess.Should().BeFalse();
        below0.Error.Should().Be("El porcentaje de gastos no puede ser menor al 0%");

        var negCost = await svc.SaveTripCostParametersLegacyAsync(TenantA, new SaveTripCostParametersLegacyRequest(TenantA, 12m, -1m, 22m, 3m), "USR1");
        negCost.IsSuccess.Should().BeFalse();

        var saved = await svc.SaveTripCostParametersLegacyAsync(TenantA, new SaveTripCostParametersLegacyRequest(TenantA, 12.5m, 1.45m, 24.80m, 3.60m), "USR1");
        saved.IsSuccess.Should().BeTrue();
        saved.Value.Message.Should().Be("Valores actualizados correctamente");
        saved.Value.Data.GastosAdminPorcentaje.Should().Be(12.5m);
        saved.Value.Data.CostoDieselBase.Should().Be(24.80m);

        var loadedA = await svc.GetTripCostParametersLegacyAsync(TenantA);
        loadedA.IsSuccess.Should().BeTrue();
        loadedA.Value.GastosAdminPorcentaje.Should().Be(12.5m);

        var loadedB = await svc.GetTripCostParametersLegacyAsync(TenantB);
        loadedB.IsSuccess.Should().BeTrue();
        loadedB.Value.Id.Should().Be(0);
        loadedB.Value.GastosAdminPorcentaje.Should().Be(0m);
    }

    [Fact]
    public async Task AbcParametrosEmpresa_ListsWorkRisksAndPersistsEmployerPayrollProfile()
    {
        using var db = CreateDb("D0188_CompanyPayrollRisk");
        db.Companies.AddRange(
            new Company(TenantA, "TRANSPORTES VORTEX NORTE SA", "VORTEX NORTE", "TVN200101AA1")
            {
                TaxProfile = new CompanyTaxProfile { CompanyId = TenantA, TaxRegime = "601", PostalCode = "64000" }
            },
            new Company(TenantB, "LOGISTICA SUR SA", "LOG SUR", "LSS200101BB2"));
        await db.SaveChangesAsync();

        var svc = CreateFleetService(db, TenantA);

        var classes = await svc.ListWorkRiskClassesLegacyAsync(TenantA);
        classes.IsSuccess.Should().BeTrue();
        classes.Value.Should().HaveCount(5);

        var invalidSave = await svc.SaveCompanyPayrollRiskParametersLegacyAsync(
            new SaveCompanyPayrollRiskParametersLegacyRequest(TenantA, "", classes.Value[4].Id, null, 15m, 7.58875m, "RH_ADMIN"));
        invalidSave.IsSuccess.Should().BeFalse();
        invalidSave.Error.Should().Be("No se pudo actualizar el registro, por favor contacte a soporte.");

        var save = await svc.SaveCompanyPayrollRiskParametersLegacyAsync(
            new SaveCompanyPayrollRiskParametersLegacyRequest(TenantA, "D5012345101", classes.Value[4].Id, null, 15m, 7.58875m, "RH_ADMIN"));
        save.IsSuccess.Should().BeTrue();
        save.Value.Message.Should().Be("Se ha Actualizado el registro.");
        save.Value.Data.NombreCorto.Should().Be("VORTEX NORTE");
        save.Value.Data.RegistroPatronal.Should().Be("D5012345101");
        save.Value.Data.RiesgoTrabajoNombre.Should().Contain("Clase V");
        save.Value.Data.FactorRiesgoTrabajo.Should().Be(7.58875m);

        var taxProfile = await db.CompanyTaxProfiles.FirstAsync(p => p.CompanyId == TenantA);
        taxProfile.ImssEmployerRegistration.Should().Be("D5012345101");

        var listB = await svc.ListCompanyPayrollRiskParametersLegacyAsync(TenantB);
        listB.IsSuccess.Should().BeTrue();
        listB.Value[0].RegistroPatronal.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcParametrosRuta_EnforcesDuplicateGuardTenantIsolationAndSoftDelete()
    {
        using var db = CreateDb("D0188_RouteParams");
        db.Companies.AddRange(
            new Company(TenantA, "EMPRESA A SA", "EMP A", "EMA200101AA1"),
            new Company(TenantB, "EMPRESA B SA", "EMP B", "EMB200101BB2"));
        await db.SaveChangesAsync();

        var svc = CreateRoutePlanningService(db, TenantA);

        var save1 = await svc.SaveCompanyRouteParameterLegacyAsync(new SaveCompanyRouteParameterLegacyRequest(
            null, TenantA, "CORREDOR INDUSTRIAL NORTE", "FORANEA", "TRACTOCAMION", true, "T3S2", "78101802", 2.85m, false, "OPS1"));
        save1.IsSuccess.Should().BeTrue();
        save1.Value.Message.Should().Be("Se guardó el parámetro correctamente.");
        var createdId = save1.Value.Data.Id;

        var dup = await svc.SaveCompanyRouteParameterLegacyAsync(new SaveCompanyRouteParameterLegacyRequest(
            null, TenantA, "CORREDOR INDUSTRIAL NORTE", "FORANEA", "TRACTOCAMION", true, "T3S2", "78101802", 2.85m, false, "OPS1"));
        dup.IsSuccess.Should().BeFalse();
        dup.Error.Should().Be("El parámetro que intenta guardar ya existe.");

        var tenantBOther = await svc.SaveCompanyRouteParameterLegacyAsync(new SaveCompanyRouteParameterLegacyRequest(
            null, TenantB, "CORREDOR INDUSTRIAL NORTE", "FORANEA", "TRACTOCAMION", true, "T3S2", "78101802", 3.10m, false, "OPS2"));
        tenantBOther.IsSuccess.Should().BeTrue();

        var wrongTenantGet = await svc.GetCompanyRouteParameterByIdLegacyAsync(TenantB, createdId);
        wrongTenantGet.IsSuccess.Should().BeFalse();

        var updated = await svc.SaveCompanyRouteParameterLegacyAsync(new SaveCompanyRouteParameterLegacyRequest(
            createdId, TenantA, "CORREDOR INDUSTRIAL NORTE", "FORANEA", "TRACTOCAMION", false, "T3S3", "78101806", 2.65m, true, "OPS1"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value.Data.EsRefrigerado.Should().BeTrue();
        updated.Value.Data.ConfiguracionSct.Should().Be("T3S3");

        var deleted = await svc.DeleteCompanyRouteParameterLegacyAsync(TenantA, createdId, "OPS1");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Se eliminó el parámetro correctamente.");

        var listA = await svc.ListCompanyRouteParametersLegacyAsync(TenantA);
        listA.IsSuccess.Should().BeTrue();
        listA.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcParoDeMotorProtocolo_GeneratesTeltonikaCommandEnforcesSpeedSafetyAndRestores()
    {
        using var db = CreateDb("D0188_EngineCut");
        var svc = CreateSecurityService(db);

        var blockedSpeed = await svc.ExecuteEngineCutProtocolLegacyAsync(new ExecuteEngineCutProtocolLegacyRequest(
            TenantA, 401, "T-401", "864501040001122", "Activar", "PRUEBA_RUTINA", "MONITOR_JEFE", "FMB640", "8110001122", 75, "13.2V", "98%", "25.68", "-100.31"));
        blockedSpeed.IsSuccess.Should().BeFalse();
        blockedSpeed.Error.Should().Contain("máximo permitido");

        var extCut = await svc.ExecuteEngineCutProtocolLegacyAsync(new ExecuteEngineCutProtocolLegacyRequest(
            TenantA, 401, "T-401", "864501040001122", "Activar", "DETENCION_SEGURA", "MONITOR_JEFE", "FMB640", "8110001122", 18, "12.9V", "95%", "25.68", "-100.31"));
        extCut.IsSuccess.Should().BeTrue();
        extCut.Value.CommandText.Should().Be("setdigout 1111");
        extCut.Value.Status.Should().Be("COMANDO_ENVIADO_AVL");

        var stdCut = await svc.ExecuteEngineCutProtocolLegacyAsync(new ExecuteEngineCutProtocolLegacyRequest(
            TenantA, 402, "T-402", "864501040009988", "Activar", "CONFIRMACION_ROBO_C5", "COORDINADOR_C5", "GV300", "5510009988", 45, "12.6V", "92%", "19.43", "-99.13"));
        stdCut.IsSuccess.Should().BeTrue();
        stdCut.Value.CommandText.Should().Be("setdigout 11");

        var restore = await svc.ExecuteEngineCutProtocolLegacyAsync(new ExecuteEngineCutProtocolLegacyRequest(
            TenantA, 401, "T-401", "864501040001122", "Desactivar", "LIBERACION_AUTORIZADA", "MONITOR_JEFE", "FMB640", "8110001122", 0, "13.1V", "97%", "25.68", "-100.31"));
        restore.IsSuccess.Should().BeTrue();
        restore.Value.CommandText.Should().Be("setdigout 0000");
        restore.Value.Status.Should().Be("RESTABLECIDO_OPERACION");

        var logsB = await svc.ListEngineCutProtocolDispatchesLegacyAsync(TenantB);
        logsB.IsSuccess.Should().BeTrue();
        logsB.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcPatios_ValidatesBaseDescriptionReusesYardFacilityAndVisibility()
    {
        using var db = CreateDb("D0188_Patios");
        var baseA = new OperatingBase { CompanyId = TenantA, Code = "MTY-01", Name = "BASE MONTERREY", CreatedBy = "SEED" };
        db.OperatingBases.Add(baseA);
        await db.SaveChangesAsync();

        var svc = CreateYardService(db, TenantA);

        var noBase = await svc.SavePatioLegacyAsync(new SaveYardPatioLegacyRequest(null, TenantA, 0, "PATIO NORTE", true, false));
        noBase.IsSuccess.Should().BeFalse();
        noBase.Error.Should().Be("Debe seleccionar una Base!.");

        var noDesc = await svc.SavePatioLegacyAsync(new SaveYardPatioLegacyRequest(null, TenantA, baseA.Id, "   ", true, false));
        noDesc.IsSuccess.Should().BeFalse();
        noDesc.Error.Should().Be("Ingresar una Descripción!.");

        var wrongBaseTenant = await svc.SavePatioLegacyAsync(new SaveYardPatioLegacyRequest(null, TenantB, baseA.Id, "PATIO B", true, false));
        wrongBaseTenant.IsSuccess.Should().BeFalse();

        var saved = await svc.SavePatioLegacyAsync(new SaveYardPatioLegacyRequest(null, TenantA, baseA.Id, "PATIO NORTE PRINCIPAL", true, true, true, false, "YRD1"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value.Message.Should().Be("Patio guardado correctamente");
        saved.Value.Data.NombreBase.Should().Be("BASE MONTERREY");
        saved.Value.Data.MostrarEnHistorial.Should().BeTrue();
        saved.Value.Data.NoMostrarEnSeguimiento.Should().BeTrue();

        var updated = await svc.SavePatioLegacyAsync(new SaveYardPatioLegacyRequest(saved.Value.Data.Id, TenantA, baseA.Id, "PATIO NORTE EDITADO", false, false, true, true, "YRD1"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value.Data.EsAgrupacion.Should().BeTrue();

        var wrongTenantRead = await svc.GetPatioByIdLegacyAsync(TenantB, saved.Value.Data.Id);
        wrongTenantRead.IsSuccess.Should().BeFalse();

        var deleted = await svc.DeletePatioLegacyAsync(TenantA, saved.Value.Data.Id, "YRD1");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Patio eliminado correctamente");
    }

    [Fact]
    public async Task AbcPedidoModificado_EnforcesAgreementRequiredAssignmentLockAndChildGuards()
    {
        using var db = CreateDb("D0188_ModifiedOrder");
        var svc = CreateShippingSpecializedService(db);

        var missingAgreement = await svc.SaveModifiedOrderLegacyAsync(new SaveModifiedShippingOrderLegacyRequest(
            null, TenantA, 100, "CLIENTE ACME", 0, null, "MONTERREY", "LAREDO", 1, "MTY-LRD",
            DateTime.UtcNow, DateTime.UtcNow.AddDays(1), 18000m, 45m, 500000m, "MXN", "General", true, 10, 0,
            "BK-1", "CONT-1", null, null, null, null, 25000m, 1200m, 0m, 0m, 0m, 0m, false, null,
            "TER", "REDONDO", "53", "KGM", "KGM", "OR1", "DE1", "TERRESTRE", false, "Nota", "USR"));
        missingAgreement.IsSuccess.Should().BeFalse();
        missingAgreement.Error.Should().Be("Para guardar, es necesario seleccionar un Convenio de Venta");

        var saved = await svc.SaveModifiedOrderLegacyAsync(new SaveModifiedShippingOrderLegacyRequest(
            null, TenantA, 100, "CLIENTE ACME", 501, "CONV-501", "MONTERREY", "LAREDO", 1, "MTY-LRD",
            DateTime.UtcNow, DateTime.UtcNow.AddDays(1), 18000m, 45m, 500000m, "MXN", "General", true, 10, 0,
            "BK-1", "CONT-1", null, null, null, null, 25000m, 1200m, 0m, 0m, 0m, 0m, false, null,
            "TER", "SENCILLO", "53", "KGM", "KGM", "OR1", "DE1", "TERRESTRE", true, "Inicial", "USR"));
        saved.IsSuccess.Should().BeTrue();
        var orderId = saved.Value.Data.Id;
        saved.Value.Message.Should().StartWith($"{orderId}|");
        saved.Value.Data.RequiresAppointment.Should().BeTrue();

        var cargoAdd = await svc.AddModifiedOrderCargoProductLegacyAsync(TenantA, new AddModifiedOrderCargoProductLegacyRequest(
            orderId, "AUTOPARTES", 20m, "PZA", 1500m, 100000m, "25170000"), "USR");
        cargoAdd.IsSuccess.Should().BeTrue();

        var equipSave = await svc.SaveModifiedOrderRequiredEquipmentLegacyAsync(TenantA, new SaveModifiedOrderRequiredEquipmentLegacyRequest(
            null, orderId, "CAJA_SECA_53", "Caja Seca 53 Pies", 1, false, null, null, "GPS activo"), "USR");
        equipSave.IsSuccess.Should().BeTrue();

        var docAdd = await svc.AddModifiedOrderAttachmentLegacyAsync(TenantA, new AddModifiedOrderAttachmentLegacyRequest(
            orderId, "POD", "carta_porte.pdf", "/docs/carta_porte.pdf", 20480), "USR");
        docAdd.IsSuccess.Should().BeTrue();

        var clearUnlocked = await svc.ClearConventionFromModifiedOrderLegacyAsync(TenantA, orderId, "USR");
        clearUnlocked.IsSuccess.Should().BeTrue();
        clearUnlocked.Value.Should().Be("ACTIVO");

        var afterClear = await svc.GetModifiedOrderByIdLegacyAsync(TenantA, orderId);
        afterClear.Value.CommercialAgreementId.Should().BeNull();
        afterClear.Value.FreightRateAmount.Should().Be(0m);

        var relink = await svc.SaveModifiedOrderLegacyAsync(new SaveModifiedShippingOrderLegacyRequest(
            orderId, TenantA, 100, "CLIENTE ACME", 502, "CONV-502", "MONTERREY", "CDMX", 2, "MTY-MEX",
            DateTime.UtcNow, DateTime.UtcNow.AddDays(2), 18000m, 45m, 500000m, "MXN", "General", true, 10, 0,
            "BK-1", "CONT-1", null, null, null, null, 31000m, 0m, 0m, 0m, 0m, 0m, false, null,
            "TER", "SENCILLO", "53", "KGM", "KGM", "OR1", "DE2", "TERRESTRE", false, "Actualizada", "USR"));
        relink.IsSuccess.Should().BeTrue();

        db.ShippingOrderVehicleAssignments.Add(new ShippingOrderVehicleAssignment
        {
            CompanyId = TenantA,
            ShippingOrderId = orderId,
            AssignmentFolio = "OA-9001",
            TractorEconomicNumber = "T-10",
            AssignedBy = "DISPATCH"
        });
        await db.SaveChangesAsync();

        var isLocked = await svc.VerifyModifiedOrderLockedInAssignmentsLegacyAsync(TenantA, orderId);
        isLocked.Value.Should().BeTrue();

        var blockedClear = await svc.ClearConventionFromModifiedOrderLegacyAsync(TenantA, orderId, "USR");
        blockedClear.IsSuccess.Should().BeFalse();

        var blockedCargo = await svc.AddModifiedOrderCargoProductLegacyAsync(TenantA, new AddModifiedOrderCargoProductLegacyRequest(
            orderId, "ACERO", 5m, "TON", 5000m, 80000m, "25170000"), "USR");
        blockedCargo.IsSuccess.Should().BeFalse();

        var blockedEquip = await svc.SaveModifiedOrderRequiredEquipmentLegacyAsync(TenantA, new SaveModifiedOrderRequiredEquipmentLegacyRequest(
            null, orderId, "PLATAFORMA", "Plataforma 48", 1, false, null, null), "USR");
        blockedEquip.IsSuccess.Should().BeFalse();

        var blockedDoc = await svc.AddModifiedOrderAttachmentLegacyAsync(TenantA, new AddModifiedOrderAttachmentLegacyRequest(
            orderId, "POD", "extra.pdf", "/docs/extra.pdf"), "USR");
        blockedDoc.IsSuccess.Should().BeFalse();

        var tenantBIsolated = await svc.GetModifiedOrderByIdLegacyAsync(TenantB, orderId);
        tenantBIsolated.IsSuccess.Should().BeFalse();
    }
}
