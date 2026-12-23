using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0121ParityTests
{
    private VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    private PettyCashService CreatePettyCashService(VortexDbContext context)
    {
        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<IPettyCashPolicy>(It.IsAny<int>()))
            .Returns(new DefaultPettyCashPolicy());

        return new PettyCashService(context, policyProvider.Object);
    }

    private EmployeeTrainingService CreateTrainingService(VortexDbContext context)
    {
        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<ITrainingPolicy>(It.IsAny<int>()))
            .Returns(new DefaultTrainingPolicy());

        return new EmployeeTrainingService(context, policyProvider.Object, NullLogger<EmployeeTrainingService>.Instance);
    }

    [Fact]
    public async Task AbcCajaChica_EnforcesMutuallyExclusiveResponsibleAndPersistsDebtorFlag()
    {
        using var context = CreateInMemoryDbContext(nameof(AbcCajaChica_EnforcesMutuallyExclusiveResponsibleAndPersistsDebtorFlag));
        var service = CreatePettyCashService(context);

        var neitherReq = new SavePettyCashFundLegacyRequest(
            null, 1, "CC-PATIO-01", "Caja Patio Central", 0, 0, "Sin Responsable",
            5000m, 10, "1105-001", true, "ACTIVA", "TesoreriaUser");

        var neitherRes = await service.SaveFundWithResponsibleAsync(neitherReq);
        neitherRes.IsSuccess.Should().BeFalse();
        neitherRes.Error.Should().Be("Se requiere al menos un Responsable (Trabajador o Beneficiario).");

        var bothReq = neitherReq with { CustodianEmployeeId = 42, ResponsibleBeneficiaryId = 88, CustodianFullName = "Ambos" };
        var bothRes = await service.SaveFundWithResponsibleAsync(bothReq);
        bothRes.IsSuccess.Should().BeFalse();
        bothRes.Error.Should().Be("No puedes seleccionar operador y beneficiario a la vez.");

        var beneficiaryOnlyReq = neitherReq with { ResponsibleBeneficiaryId = 88, CustodianFullName = "Proveedor Maniobras SA" };
        var okRes = await service.SaveFundWithResponsibleAsync(beneficiaryOnlyReq);
        okRes.IsSuccess.Should().BeTrue();
        okRes.Value.FundName.Should().Be("CAJA PATIO CENTRAL");

        var entity = await context.PettyCashFunds.FindAsync(okRes.Value.Id);
        entity!.ResponsibleBeneficiaryId.Should().Be(88);
        entity.CustodianEmployeeId.Should().Be(0);
        entity.IsDebtorAccount.Should().BeTrue();
    }

    [Fact]
    public async Task AbcCajaChica_ValidatesFundIncreaseAmountAndCreatesMovement()
    {
        using var context = CreateInMemoryDbContext(nameof(AbcCajaChica_ValidatesFundIncreaseAmountAndCreatesMovement));
        var service = CreatePettyCashService(context);

        var fund = new PettyCashFund
        {
            CompanyId = 1,
            FundCode = "CC-TALLER",
            FundName = "CAJA TALLER",
            CustodianEmployeeId = 15,
            CustodianFullName = "Carlos Ruiz",
            AssignedLimitAmount = 10000m,
            CurrentBalance = 2000m
        };
        context.PettyCashFunds.Add(fund);
        await context.SaveChangesAsync();

        var blankRes = await service.IncreaseFundAmountFromBankAsync(new IncreasePettyCashFundAmountRequest(fund.Id, 1, "   ", 5, "CTA-001", "Tesorero"));
        blankRes.IsSuccess.Should().BeFalse();
        blankRes.Error.Should().Be("Favor de capturar un importe");

        var invalidRes = await service.IncreaseFundAmountFromBankAsync(new IncreasePettyCashFundAmountRequest(fund.Id, 1, "abc", 5, "CTA-001", "Tesorero"));
        invalidRes.IsSuccess.Should().BeFalse();
        invalidRes.Error.Should().Be("Favor de capturar un importe numérico válido");

        var zeroRes = await service.IncreaseFundAmountFromBankAsync(new IncreasePettyCashFundAmountRequest(fund.Id, 1, "0", 5, "CTA-001", "Tesorero"));
        zeroRes.IsSuccess.Should().BeFalse();
        zeroRes.Error.Should().Be("El importe no puede ser cero");

        var okRes = await service.IncreaseFundAmountFromBankAsync(new IncreasePettyCashFundAmountRequest(fund.Id, 1, "3500.50", 5, "CTA-001", "Tesorero"));
        okRes.IsSuccess.Should().BeTrue();
        okRes.Value.CurrentBalance.Should().Be(5500.50m);
        okRes.Value.AssignedLimitAmount.Should().Be(13500.50m);

        var txExists = await context.PettyCashTransactions.AnyAsync(t => t.PettyCashFundId == fund.Id && t.TransactionType == "FONDEO_BANCO" && t.TotalAmount == 3500.50m);
        txExists.Should().BeTrue();
    }

    [Fact]
    public async Task CajaChicaLayOut_GeneratesVortexFormatAndBlocksUndoWhenReferenced()
    {
        using var context = CreateInMemoryDbContext(nameof(CajaChicaLayOut_GeneratesVortexFormatAndBlocksUndoWhenReferenced));
        var service = CreatePettyCashService(context);

        var fund = new PettyCashFund
        {
            CompanyId = 1,
            FundCode = "CC-01",
            FundName = "Caja Principal",
            CustodianEmployeeId = 7,
            CustodianFullName = "Laura Gomez",
            AssignedLimitAmount = 15000m,
            CurrentBalance = 5000m
        };
        context.PettyCashFunds.Add(fund);
        await context.SaveChangesAsync();

        var rep = new PettyCashReplenishment
        {
            CompanyId = 1,
            PettyCashFundId = fund.Id,
            ReplenishmentFolio = "REP-CC-001",
            RequestedBy = "Auxiliar",
            TotalExpensesCount = 3,
            TotalReplenishmentAmount = 4000m,
            Status = "SOLICITADA"
        };
        context.PettyCashReplenishments.Add(rep);
        await context.SaveChangesAsync();

        var layoutRes = await service.GenerateBankReplenishmentLayoutAsync(new GeneratePettyCashBankLayoutDto(rep.Id, 1, "BANORTE", "Tesorero", "Pago"));
        layoutRes.IsSuccess.Should().BeTrue();
        layoutRes.Value.LayoutContent.Should().Contain("01|VORTEX|");
        layoutRes.Value.LayoutContent.Should().NotContain("TRANS_NORTE");

        var undoOk = await service.UndoBankLayoutByTokenAsync(new UndoPettyCashLayoutByTokenRequest(1, layoutRes.Value.LayoutToken, "Tesorero"));
        undoOk.IsSuccess.Should().BeTrue();
        undoOk.Value.Should().Be($"Layout con token : {layoutRes.Value.LayoutToken} deshecho");

        // Re-apply token & disburse with reference -> Undo must be blocked!
        var layout2 = await service.GenerateBankReplenishmentLayoutAsync(new GeneratePettyCashBankLayoutDto(rep.Id, 1, "SANTANDER", "Tesorero", "Pago 2"));
        layout2.Value.LayoutContent.Should().Contain("SAN|01|VORTEX|");

        await service.DisburseReplenishmentAsync(new DisbursePettyCashReplenishmentDto(rep.Id, "Tesorero", "SPEI-998877", "POL-100", "Dispersado"), 1);

        var undoBlocked = await service.UndoBankLayoutByTokenAsync(new UndoPettyCashLayoutByTokenRequest(1, layout2.Value.LayoutToken, "Tesorero"));
        undoBlocked.IsSuccess.Should().BeFalse();
        undoBlocked.Error.Should().Be("Existe por lo menos un deposito con este Token que ya tiene referencia, NO se realiza la acción");

        var cancelRef = await service.CancelDisbursementReferenceAsync(new CancelPettyCashDisbursementReferenceRequest(rep.Id, 1, "Auditor"));
        cancelRef.IsSuccess.Should().BeTrue();
        cancelRef.Value.Should().Be("Referencia Eliminada Correctamente.");
    }

    [Fact]
    public async Task CalificacionesCurso_BatchGradesAndDismissesAttendee()
    {
        using var context = CreateInMemoryDbContext(nameof(CalificacionesCurso_BatchGradesAndDismissesAttendee));
        var service = CreateTrainingService(context);

        var course = new TrainingCourse
        {
            CompanyId = 1,
            CourseCode = "SEG-VIAL-01",
            CourseName = "Seguridad Vial SCT",
            ScheduledStartDateUtc = DateTime.UtcNow,
            ScheduledEndDateUtc = DateTime.UtcNow.AddDays(1)
        };
        context.TrainingCourses.Add(course);
        await context.SaveChangesAsync();

        var e1 = new CourseEnrollment { CompanyId = 1, TrainingCourseId = course.Id, EmployeeId = 101, EmployeeNumber = "101", EmployeeName = "Juan Perez", Status = EnrollmentStatus.Inscrito };
        var e2 = new CourseEnrollment { CompanyId = 1, TrainingCourseId = course.Id, EmployeeId = 102, EmployeeNumber = "102", EmployeeName = "Mario Cruz", Status = EnrollmentStatus.Inscrito };
        context.CourseEnrollments.AddRange(e1, e2);
        await context.SaveChangesAsync();

        var emptyRes = await service.BatchGradeEnrollmentsAsync(new BatchCourseGradeRequest(course.Id, 1, new List<BatchCourseGradeItemRequest>(), "Instructor"));
        emptyRes.IsSuccess.Should().BeFalse();
        emptyRes.Error.Should().Be("No se seleccionó Ningún registro. Seleccione alguno por favor.");

        var batchRes = await service.BatchGradeEnrollmentsAsync(new BatchCourseGradeRequest(
            course.Id,
            1,
            new List<BatchCourseGradeItemRequest>
            {
                new(e1.Id, 92.5m, 100m, null, "Aprobado excelente"),
                new(e2.Id, 55.0m, 85m, null, "Reprobado examen teórico")
            },
            "InstructorSCT"));
        batchRes.IsSuccess.Should().BeTrue();
        batchRes.Value.Should().Be("¡Información almacenada correctamente!");

        (await context.CourseEnrollments.FindAsync(e1.Id))!.HasPassedCourse.Should().BeTrue();
        (await context.CourseEnrollments.FindAsync(e2.Id))!.HasPassedCourse.Should().BeFalse();

        var delRes = await service.RemoveAttendeeFromCourseAsync(e2.Id, 1, "RHAdmin");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be("Se elimino el Trabajador Correctamente.");

        var removed = await context.CourseEnrollments.FindAsync(e2.Id);
        removed!.IsDeleted.Should().BeTrue();
        removed.Status.Should().Be(EnrollmentStatus.BajaODesercion);
    }
}
