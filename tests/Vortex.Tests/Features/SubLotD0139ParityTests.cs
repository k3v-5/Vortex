using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Security.DTOs;
using Vortex.Application.Features.TireLifecycle.Dtos;
using Vortex.Application.Features.TireLifecycle.Validators;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0139ParityTests
{
    private static VortexDbContext CreateDb(string scope) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{scope}_{Guid.NewGuid()}")
            .Options);

    private static VendorPortalService CreateVendorPortalService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        return new VendorPortalService(
            db, pp.Object,
            new CreateVendorPortalAccountValidator(),
            new UploadComplianceDocumentValidator(),
            new ScheduleDockAppointmentValidator(),
            new SubmitPreInvoiceValidator(),
            new AddSubmissionObservationValidator());
    }

    private static EmployeeTrainingService CreateTrainingService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<ITrainingPolicy>(It.IsAny<int>()))
            .Returns(new DefaultTrainingPolicy());
        return new EmployeeTrainingService(db, pp.Object, NullLogger<EmployeeTrainingService>.Instance);
    }

    private static SecurityEscortService CreateEscortService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<ISecurityEscortAndRiskPolicy>(It.IsAny<int>()))
            .Returns(new DefaultSecurityEscortPolicy());
        return new SecurityEscortService(db, pp.Object);
    }

    private static TireLifecycleService CreateTireService(VortexDbContext db, int companyId)
    {
        var tc = new TenantContext();
        tc.SetTenant(companyId);
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<ITireLifecycleAndRetreadPolicy>(It.IsAny<int>()))
            .Returns(new DefaultTireLifecycleAndRetreadPolicy());
        return new TireLifecycleService(
            db, pp.Object, tc, NullLogger<TireLifecycleService>.Instance,
            new CreateTireMasterValidator(),
            new MountTireValidator(),
            new UnmountTireValidator(),
            new RecordTireLifecycleInspectionValidator(),
            new CreateRetreadOrderValidator(),
            new Vortex.Application.Features.TireLifecycle.Validators.ReceiveRetreadOrderValidator(),
            new ScrapTireValidator());
    }

    private static TrailerInterchangeService CreateInterchangeService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        return new TrailerInterchangeService(
            db, pp.Object,
            new CreateTrailerInterchangeValidator(),
            new AddTrailerDamageValidator(),
            new CreateTrailerLineOwnerValidator(),
            new RegisterYardMovementValidator(),
            new RegisterAuthorizedTractorValidator());
    }

    [Fact]
    public async Task AbcPortalProveedores_Should_ValidateHashAndNeverLeakPassword_Upsert_Delete_AndEnforceTenantIsolation()
    {
        using var db = CreateDb("D0139_VendorPortal");
        var vendor2 = new BeneficiaryMaster { CompanyId = 2, LegalName = "TALLER INDUSTRIAL SA", BeneficiaryCode = "VP01" };
        var vendor3 = new BeneficiaryMaster { CompanyId = 3, LegalName = "PROVEEDOR AJENO SA", BeneficiaryCode = "VP99" };
        db.BeneficiaryMasters.AddRange(vendor2, vendor3);
        await db.SaveChangesAsync();

        var service = CreateVendorPortalService(db);

        var noPassword = await service.SaveLegacyAccountAsync(2, new SaveVendorPortalLegacyAccountRequest(
            0, 2, vendor2.Id, "taller.norte", string.Empty, null, null, null, "USR1"), "USR1");
        noPassword.IsSuccess.Should().BeFalse();
        noPassword.Error.Should().Be("No se pudo guardar, por favor contacte a soporte");

        var saved = await service.SaveLegacyAccountAsync(2, new SaveVendorPortalLegacyAccountRequest(
            0, 2, vendor2.Id, "taller.norte", "S3cretP@ss", "JUAN PEREZ", "jp@taller.mx", "8180001000", "USR1"), "USR1");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Guardado Correctamente");
        saved.Value.HasPasswordSet.Should().BeTrue();
        saved.Value.VendorLegalName.Should().Be("TALLER INDUSTRIAL SA");

        var dbAcc = await db.VendorPortalAccounts.AsNoTracking().FirstAsync(a => a.Id == saved.Value.Id);
        dbAcc.PasswordHash.Should().NotBe("S3cretP@ss");
        dbAcc.PasswordHash.Length.Should().Be(64);

        var otherTenantGet = await service.GetLegacyAccountByIdAsync(3, saved.Value.Id);
        otherTenantGet.IsSuccess.Should().BeFalse();

        var updated = await service.SaveLegacyAccountAsync(2, new SaveVendorPortalLegacyAccountRequest(
            saved.Value.Id, 2, vendor2.Id, "taller.norte.mod", string.Empty, null, null, null, "USR2"), "USR2");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.UserName.Should().Be("taller.norte.mod");

        var deleted = await service.DeleteLegacyAccountAsync(2, saved.Value.Id, "USR2");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Eliminado Correctamente");

        var afterDelete = await service.ListLegacyAccountsAsync(2);
        afterDelete.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcCursos_Should_EnforceAspxRequiredValidators_SedeCatalog_CourseCrud_AndWeeklyFrequencies()
    {
        using var db = CreateDb("D0139_Courses");
        var baseMty = new OperatingBase { CompanyId = 2, Code = "MTY", Name = "BASE MONTERREY", Status = "ACTIVO" };
        var baseOther = new OperatingBase { CompanyId = 3, Code = "GDL", Name = "BASE GUADALAJARA", Status = "ACTIVO" };
        db.OperatingBases.AddRange(baseMty, baseOther);
        await db.SaveChangesAsync();

        var service = CreateTrainingService(db);

        var sedes = await service.GetLegacyCourseSedesAsync(2);
        sedes.IsSuccess.Should().BeTrue();
        sedes.Value.Should().ContainSingle(s => s.Name == "BASE MONTERREY");

        var start = new DateTime(2026, 6, 1, 9, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(2026, 6, 5, 13, 0, 0, DateTimeKind.Utc);

        (await service.SaveLegacyCourseAsync(2, new SaveTrainingCourseLegacyRequest(
            0, 2, null, "", "Programado", null, null, 2, 2m, 4m, start, end, null, null, "ANA LOPEZ", "LOPA800101AAA",
            "INTERNO", null, "Presencial", "VORTEX ACADEMY", "Sala de Capacitacion", baseMty.Id, null, 1500m, "USR"), "USR"))
            .Error.Should().Be("Nombre del Curso es requerido");

        (await service.SaveLegacyCourseAsync(2, new SaveTrainingCourseLegacyRequest(
            0, 2, null, "SEGURIDAD VIAL", "0", null, null, 2, 2m, 4m, start, end, null, null, "ANA LOPEZ", "LOPA800101AAA",
            "INTERNO", null, "Presencial", "VORTEX ACADEMY", "Sala de Capacitacion", baseMty.Id, null, 1500m, "USR"), "USR"))
            .Error.Should().Be("Estatus es Requerido");

        (await service.SaveLegacyCourseAsync(2, new SaveTrainingCourseLegacyRequest(
            0, 2, null, "SEGURIDAD VIAL", "Programado", null, null, 2, 2m, 4m, null, end, null, null, "ANA LOPEZ", "LOPA800101AAA",
            "INTERNO", null, "Presencial", "VORTEX ACADEMY", "Sala de Capacitacion", baseMty.Id, null, 1500m, "USR"), "USR"))
            .Error.Should().Be("Fecha Inicio del Curso es requerido");

        (await service.SaveLegacyCourseAsync(2, new SaveTrainingCourseLegacyRequest(
            0, 2, null, "SEGURIDAD VIAL", "Programado", null, null, 2, 2m, 4m, start, end, null, null, "ANA LOPEZ", "",
            "INTERNO", null, "Presencial", "VORTEX ACADEMY", "Sala de Capacitacion", baseMty.Id, null, 1500m, "USR"), "USR"))
            .Error.Should().Be("RFC Capacitador del Curso es requerido");

        var saved = await service.SaveLegacyCourseAsync(2, new SaveTrainingCourseLegacyRequest(
            0, 2, null, "MANEJO DEFENSIVO SCT", "Programado", start, end, 3, 2.5m, 7.5m, start, end, "CURSO BASE", null,
            "ANA LOPEZ", "LOPA800101AAA", "EXTERNO", "REG-01", "Presencial", "VORTEX ACADEMY", "Sala de Capacitacion",
            baseMty.Id, null, 2500m, "USR"), "USR");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("¡Curso guardado correctamente!");
        saved.Value.SiteBaseName.Should().Be("BASE MONTERREY");
        saved.Value.TrainerAgentType.Should().Be("EXTERNO");

        var addDays = await service.SaveCourseFrequencyDaysAsync(2, new SaveCourseFrequencyDaysRequest(
            saved.Value.Id, 2, new[] { 1, 3, 5 }, "09:00", 2.5m, "USR"), "USR");
        addDays.IsSuccess.Should().BeTrue();
        addDays.Value.Should().Be("Se guardaron los dias");

        var freqs = await service.ListCourseFrequencyDaysAsync(2, saved.Value.Id);
        freqs.Value.Should().HaveCount(3);
        freqs.Value.Should().Contain(f => f.DayOfWeekNumber == 3 && f.DayName == "Miercoles");

        var delDay = await service.DeleteCourseFrequencyDayAsync(2, freqs.Value![0].Id, "USR");
        delDay.IsSuccess.Should().BeTrue();
        delDay.Value.Should().Be("Se elimino el dia.");

        var delCourse = await service.DeleteLegacyCourseAsync(2, saved.Value.Id, "USR");
        delCourse.IsSuccess.Should().BeTrue();
        delCourse.Value.Should().Be("Se eliminó el grupo.");
        (await service.ListCourseFrequencyDaysAsync(2, saved.Value.Id)).Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcCustodiaMision_PhantomCounterpart_SecurityEscortService_Should_EnforceCompanyIsolationAndStatusFlow()
    {
        using var db = CreateDb("D0139_Escorts");
        var service = CreateEscortService(db);

        var created = await service.CreateSecurityEscortAsync(2, new CreateSecurityEscortRequest(
            AssignmentOrderId: null,
            OrderFolio: "OA-2001",
            CustomerName: "ACERO NORTE SA",
            CargoValueMxn: 2500000m,
            IsNightTravel: true,
            TractorEconomicNumber: "TR-55",
            TrailerEconomicNumber: "C-109",
            OperatorName: "CARLOS RUIZ",
            EscortType: "AUTO",
            SecurityVendorName: "CUSTODIA CENTRAL",
            EscortVehiclePlates: "ABC-123",
            LeadOfficerName: "OFICIAL DIAZ",
            LeadOfficerPhone: "5510002000",
            RouteOrigin: "MONTERREY",
            RouteDestination: "CDMX",
            HighRiskCorridorName: "ARCO NORTE",
            ScheduledStartUtc: DateTime.UtcNow));

        created.IsSuccess.Should().BeTrue();
        created.Value!.CompanyId.Should().Be(2);

        var otherCompanyList = await service.GetSecurityEscortsAsync(3);
        otherCompanyList.IsSuccess.Should().BeTrue();
        otherCompanyList.Value.Should().BeEmpty();

        var updated = await service.UpdateSecurityEscortStatusAsync(2, created.Value.Id, new UpdateSecurityEscortStatusRequest(
            Status: "EN_RANGO_ACTIVA",
            CheckpointsIncrement: 2,
            Notes: "Cruce sin novedad"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Status.Should().Be("EN_RANGO_ACTIVA");
        updated.Value.CheckpointsReportedCount.Should().Be(2);
    }

    [Fact]
    public async Task AbcDanioLlanta_Should_ValidateParentClassification_Search_Upsert_AndSoftDelete()
    {
        using var db = CreateDb("D0139_TireDamage");
        var cls2 = new TireDamageType { CompanyId = 2, DamageCode = "CL-01", Name = "CORTE LATERAL", IsActive = true };
        var cls3 = new TireDamageType { CompanyId = 3, DamageCode = "CL-99", Name = "OTRA EMPRESA", IsActive = true };
        db.TireDamageTypes.AddRange(cls2, cls3);
        await db.SaveChangesAsync();

        var service = CreateTireService(db, 2);

        var dropdown = await service.GetTireDamageClassificationDropdownAsync(2);
        dropdown.IsSuccess.Should().BeTrue();
        dropdown.Value.Should().ContainSingle(c => c.Id == cls2.Id && c.Name == "CORTE LATERAL");

        var missingName = await service.SaveTireDamageCatalogLegacyAsync(2, new SaveTireDamageCatalogLegacyRequest(
            0, 2, cls2.Id, null, "", "DESCRIPCION", "USR"), "USR");
        missingName.IsSuccess.Should().BeFalse();
        missingName.Error.Should().Be("No se pudo registrar su daño");

        var foreignCls = await service.SaveTireDamageCatalogLegacyAsync(2, new SaveTireDamageCatalogLegacyRequest(
            0, 2, cls3.Id, null, "CORTE PROFUNDO", "DESC", "USR"), "USR");
        foreignCls.IsSuccess.Should().BeFalse();

        var saved = await service.SaveTireDamageCatalogLegacyAsync(2, new SaveTireDamageCatalogLegacyRequest(
            0, 2, cls2.Id, 1, "grieta en costado", "Daño por banqueteo", "USR"), "USR");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("El daño se registró correctamente");
        saved.Value.Name.Should().Be("GRIETA EN COSTADO");
        saved.Value.DamageClassificationName.Should().Be("CORTE LATERAL");

        var updated = await service.SaveTireDamageCatalogLegacyAsync(2, new SaveTireDamageCatalogLegacyRequest(
            saved.Value.Id, 2, cls2.Id, 2, "GRIETA SEVERA COSTADO", "Actualizado", "USR2"), "USR2");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Name.Should().Be("GRIETA SEVERA COSTADO");

        var otherGet = await service.GetTireDamageCatalogLegacyByIdAsync(3, saved.Value.Id);
        otherGet.IsSuccess.Should().BeFalse();
        otherGet.Error.Should().Be("No se pudo cargar la informacion, porfavor intentelo de nuevo o contactea soporte");

        var del = await service.DeleteTireDamageCatalogLegacyAsync(2, saved.Value.Id, "USR2");
        del.IsSuccess.Should().BeTrue();
        del.Value.Should().Be("El registro se ha eliminado.");
        (await service.ListTireDamageCatalogLegacyAsync(2, null, "GRIETA")).Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcDaniosIntercambio_Should_ValidateRequiredPrioritySection_Upsert_AndSoftDelete()
    {
        using var db = CreateDb("D0139_InterchangeDamages");
        var service = CreateInterchangeService(db);

        var opts = service.GetInterchangeDamageCatalogOptionsLegacy();
        opts.IsSuccess.Should().BeTrue();
        opts.Value!.Priorities.Should().BeEquivalentTo(new[] { "ALTA", "MEDIA", "BAJA" });
        opts.Value.Sections.Should().BeEquivalentTo(new[] { "CAJA", "TRACTO", "LLANTA", "RIN" });

        (await service.SaveInterchangeDamageCatalogLegacyAsync(2, new SaveTrailerInterchangeDamageCatalogRequest(
            0, 2, "", "ALTA", "CAJA", null, "USR"), "USR"))
            .Error.Should().Be("Daño Requerido.");

        (await service.SaveInterchangeDamageCatalogLegacyAsync(2, new SaveTrailerInterchangeDamageCatalogRequest(
            0, 2, "PUERTA GOLPEADA", "-1", "CAJA", null, "USR"), "USR"))
            .Error.Should().Be("Prioridad Requerido.");

        (await service.SaveInterchangeDamageCatalogLegacyAsync(2, new SaveTrailerInterchangeDamageCatalogRequest(
            0, 2, "PUERTA GOLPEADA", "ALTA", "-1", null, "USR"), "USR"))
            .Error.Should().Be("Sección del daño Requerido.");

        var saved = await service.SaveInterchangeDamageCatalogLegacyAsync(2, new SaveTrailerInterchangeDamageCatalogRequest(
            0, 2, "bisagra rota", "alta", "caja", "Revisar puerta derecha", "USR"), "USR");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Registro guardado.");
        saved.Value.DamageName.Should().Be("BISAGRA ROTA");
        saved.Value.Priority.Should().Be("ALTA");
        saved.Value.Section.Should().Be("CAJA");

        var otherGet = await service.GetInterchangeDamageCatalogLegacyByIdAsync(3, saved.Value.Id);
        otherGet.IsSuccess.Should().BeFalse();
        otherGet.Error.Should().Be("Ocurrio un Error. Favor de contactar Soporte.");

        var del = await service.DeleteInterchangeDamageCatalogLegacyAsync(2, saved.Value.Id, "USR");
        del.IsSuccess.Should().BeTrue();
        del.Value.Should().Be("Registro eliminado.");
        (await service.ListInterchangeDamageCatalogLegacyAsync(2, "BISAGRA")).Value.Should().BeEmpty();
    }
}
