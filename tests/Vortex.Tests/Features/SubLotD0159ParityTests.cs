using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.Validators;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0159ParityTests
{
    private static VortexDbContext CreateDb(string name) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);

    private static TreasuryService CreateTreasuryService(VortexDbContext db, int companyId)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenant.Setup(t => t.CurrentUser).Returns("TESORERIA");
        return new TreasuryService(
            db, pp.Object, tenant.Object, new PacTimbradoEmulatorService(),
            NullLogger<TreasuryService>.Instance,
            new CreateBankAccountValidator(), new CreateBankMovementValidator(),
            new ReconcileBankMovementValidator(), new CreatePaymentComplementValidator());
    }

    private static EmployeeTrainingService CreateTrainingService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<ITrainingPolicy>(It.IsAny<int>())).Returns(new DefaultTrainingPolicy());
        return new EmployeeTrainingService(db, pp.Object, NullLogger<EmployeeTrainingService>.Instance);
    }

    private static TrailerInterchangeService CreateInterchangeService(VortexDbContext db) =>
        new(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            new CreateTrailerInterchangeValidator(),
            new AddTrailerDamageValidator(),
            new CreateTrailerLineOwnerValidator(),
            new RegisterYardMovementValidator(),
            new RegisterAuthorizedTractorValidator());

    [Fact]
    public async Task IngresosFlujoEfectivo_LegacyParity_ValidatesUppercaseAntiDuplicateAndSoftDelete()
    {
        using var db = CreateDb("D0159_CashFlowIncome");
        var svc = CreateTreasuryService(db, 1);

        var empty = await svc.SaveCashFlowIncomeCategoryLegacyAsync(
            new SaveCashFlowIncomeCategoryLegacyRequest(null, 1, "   ", "FINANZAS"));
        empty.IsSuccess.Should().BeFalse();
        empty.Error.Should().Be("El nombre del ingreso es requerido.");

        var created = await svc.SaveCashFlowIncomeCategoryLegacyAsync(
            new SaveCashFlowIncomeCategoryLegacyRequest(null, 1, "cobranza clientes nacionales", "FINANZAS"));
        created.IsSuccess.Should().BeTrue();
        created.Value!.Nombre.Should().Be("COBRANZA CLIENTES NACIONALES");
        created.Value.Estatus.Should().Be("ACTIVO");
        created.Value.Message.Should().Be("Ingreso registrado correctamente.");

        var duplicate = await svc.SaveCashFlowIncomeCategoryLegacyAsync(
            new SaveCashFlowIncomeCategoryLegacyRequest(null, 1, "Cobranza Clientes Nacionales", "FINANZAS"));
        duplicate.IsSuccess.Should().BeFalse();

        var updated = await svc.SaveCashFlowIncomeCategoryLegacyAsync(
            new SaveCashFlowIncomeCategoryLegacyRequest(created.Value.Id, 1, "cobranza fletes nacionales", "FINANZAS"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Nombre.Should().Be("COBRANZA FLETES NACIONALES");

        var deleted = await svc.DeleteCashFlowIncomeCategoryLegacyAsync(1, created.Value.Id, "FINANZAS");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Ingreso eliminado correctamente.");

        var activeList = await svc.GetCashFlowIncomeCategoriesLegacyAsync(1);
        activeList.IsSuccess.Should().BeTrue();
        activeList.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task InscripcionCursos_LegacyParity_HandlesEligibleSearchBulkEnrollReportValidationAndRemove()
    {
        using var db = CreateDb("D0159_CourseEnrollment");
        var course = new TrainingCourse
        {
            CompanyId = 1,
            CourseCode = "SEG-2026",
            CourseName = "Manejo Defensivo Tracto",
            ScheduledStartDateUtc = new DateTime(2026, 9, 1, 0, 0, 0, DateTimeKind.Utc),
            ScheduledEndDateUtc = new DateTime(2026, 9, 3, 0, 0, 0, DateTimeKind.Utc),
            InstructorName = "Ing. Marcos Ruiz",
            InstructorRfc = "RUMM800101AA1",
            MaxAttendeesCapacity = 2
        };
        var emp1 = new Employee(101, "EMP-101", "Carlos Gomez", "GOCA850101AA1", "GOCA850101HNLR01", "OPERADOR", "LIC-1", 1);
        var emp2 = new Employee(102, "EMP-102", "Luis Hernandez", "HELU860202BB2", "HELU860202HNLR02", "OPERADOR", "LIC-2", 1);
        var emp3 = new Employee(103, "EMP-103", "Mario Vega", "VEMA870303CC3", "VEMA870303HNLR03", "OPERADOR", "LIC-3", 1);
        db.TrainingCourses.Add(course);
        db.Employees.AddRange(emp1, emp2, emp3);
        await db.SaveChangesAsync();

        var svc = CreateTrainingService(db);

        var emptyReport = await svc.GetCourseProgramReportLegacyAsync(1, course.Id, "REPORTE_CAPACITACION");
        emptyReport.IsSuccess.Should().BeFalse();
        emptyReport.Error.Should().Be("Deben existir registros para poder generar el reporte.");

        var eligibleBefore = await svc.SearchEligibleCourseAttendeesLegacyAsync(1, course.Id, null, null, null, null);
        eligibleBefore.IsSuccess.Should().BeTrue();
        eligibleBefore.Value.Should().HaveCount(3);

        var capacityExceeded = await svc.BulkEnrollCourseAttendeesLegacyAsync(
            1, new BulkEnrollCourseAttendeesLegacyRequest(course.Id, 1, [emp1.Id, emp2.Id, emp3.Id], "RH"), "RH");
        capacityExceeded.IsSuccess.Should().BeFalse();

        var enrolled = await svc.BulkEnrollCourseAttendeesLegacyAsync(
            1, new BulkEnrollCourseAttendeesLegacyRequest(course.Id, 1, [emp1.Id, emp2.Id, emp1.Id], "RH"), "RH");
        enrolled.IsSuccess.Should().BeTrue();
        enrolled.Value!.EnrolledCount.Should().Be(2);
        enrolled.Value.Message.Should().Be("¡Asistentes registrados correctamente al Curso!");

        var report = await svc.GetCourseProgramReportLegacyAsync(1, course.Id, "PROGRAMACION_PERSONAL");
        report.IsSuccess.Should().BeTrue();
        report.Value!.AttendeesCount.Should().Be(2);

        var eligibleAfter = await svc.SearchEligibleCourseAttendeesLegacyAsync(1, course.Id);
        eligibleAfter.Value.Should().ContainSingle(x => x.EmployeeId == emp3.Id);

        var screen = await svc.GetCourseEnrollmentLegacyAsync(1, course.Id);
        screen.IsSuccess.Should().BeTrue();
        var remove = await svc.RemoveAttendeeFromCourseAsync(screen.Value!.Attendees[0].EnrollmentId, 1, "RH");
        remove.IsSuccess.Should().BeTrue();
        remove.Value.Should().Be("Se elimino el Trabajador Correctamente.");
    }

    [Fact]
    public async Task InspeccionCaja_LegacyParity_ValidatesTirePositionsAnd20PhotoSlotsAndSoftDeletes()
    {
        using var db = CreateDb("D0159_BoxInspection");
        db.TireBrands.Add(new TireBrand { CompanyId = 1, BrandCode = "MICH", Name = "MICHELIN", IsActive = true });
        db.TireSizes.Add(new TireSize { CompanyId = 1, SizeCode = "295/75R22.5", IsActive = true });
        await db.SaveChangesAsync();

        var svc = CreateInterchangeService(db);

        var catalogs = await svc.GetBoxInspectionCatalogsLegacyAsync(1);
        catalogs.IsSuccess.Should().BeTrue();
        catalogs.Value!.TireBrands.Should().ContainSingle(b => b.Name == "MICHELIN");

        var badTirePos = await svc.SaveBoxInspectionLegacyAsync(1, new SaveTrailerBoxInspectionLegacyRequest(
            null, 1, "ENTRADA", "ACTIVO", 10, "T-10", 20, "C-530", "PL-99", "WABASH", "SER-9",
            55, "Operador Prueba", 90, "Cliente Demo", null, "SEL-11", 1000m, 80m, 40m, -2.5m, null, "Obs",
            [new BoxInspectionTirePositionRequest(9, null, "MICHELIN", null, "295/75R22.5", 10m, 100m, "ALUMINIO", false, "Mal")],
            null, "INSP1"), "INSP1");
        badTirePos.IsSuccess.Should().BeFalse();
        badTirePos.Error.Should().Contain("[SETINLLA01]");

        var saved = await svc.SaveBoxInspectionLegacyAsync(1, new SaveTrailerBoxInspectionLegacyRequest(
            null, 1, "ENTRADA", "ACTIVO", 10, "T-10", 20, "C-530", "PL-99", "WABASH", "SER-9",
            55, "Operador Prueba", 90, "Cliente Demo", null, "SEL-11", 1000m, 80m, 40m, -2.5m, null, "Entrada patio",
            [
                new BoxInspectionTirePositionRequest(1, null, "MICHELIN", null, "295/75R22.5", 12m, 105m, "ALUMINIO", false, "OK"),
                new BoxInspectionTirePositionRequest(8, null, "MICHELIN", null, "295/75R22.5", 6m, 90m, "ACERO", true, "Desgaste")
            ],
            [
                new BoxInspectionSlotMediaRequest("IZQ", 2, null, "GOLPE COSTADO", "https://cdn.vortex/ev1.jpg", "Rayón"),
                new BoxInspectionSlotMediaRequest("VINT", 4, null, "PISO", "https://cdn.vortex/ev2.jpg", "Tabla suelta")
            ],
            "INSP1"), "INSP1");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Tires.Should().HaveCount(2);
        saved.Value.Slots.Should().HaveCount(2);
        saved.Value.TrailerBrand.Should().Be("WABASH");

        var delSlot = await svc.DeleteBoxInspectionSlotMediaLegacyAsync(1, saved.Value.Id, "IZQ", 2, "INSP1");
        delSlot.IsSuccess.Should().BeTrue();

        var reloaded = await svc.GetBoxInspectionByIdLegacyAsync(1, saved.Value.Id);
        reloaded.IsSuccess.Should().BeTrue();
        reloaded.Value!.Slots.Should().ContainSingle(s => s.SectionReference == "VINT" && s.PositionNumber == 4);

        var delAll = await svc.DeleteBoxInspectionLegacyAsync(1, saved.Value.Id, "INSP1");
        delAll.IsSuccess.Should().BeTrue();

        var listed = await svc.ListBoxInspectionsLegacyAsync(1);
        listed.Value.Should().BeEmpty();
    }
}
