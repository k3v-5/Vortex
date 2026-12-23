using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave22LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave22Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L50ToL91_EmptyTripGovernanceSavingsPettyCashPrintAndTrainingGrades_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        ctx.SavingsLoans.Add(new SavingsLoan { CompanyId = CompanyOne, LoanFolio = "SAV-22", SavingsAccountId = 1, EmployeeId = 1, EmployeeFullName = "Raul Gomez", PrincipalAmount = 3000m, Status = "SOLICITADO", CreatedBy = "seed" });
        var fund = new PettyCashFund { CompanyId = CompanyOne, FundCode = "CC-22", FundName = "Caja 22", AssignedLimitAmount = 10000m, CreatedBy = "seed" };
        ctx.PettyCashFunds.Add(fund);
        await ctx.SaveChangesAsync();

        var aoSvc = new AssignmentOrderService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<AssignmentOrderService>.Instance);
        (await aoSvc.SaveEmptyTripOrTollCategoryWave22Async(new EmptyTripTollYieldCategoryWave22Request(CompanyOne, "EMPTY_TRIP", "VAC-01", "Traslado Vacio")))
            .Value.Should().StartWith("Bitacora Guardada.");

        var govSvc = new CorporateGovernanceService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);
        (await govSvc.ManageGenericLayoutOrCostCenterWave22Async(new GovernanceGenericLayoutCostCenterWave22Request(CompanyOne, "CENTRO_COSTO", "CC-LOG", "Logistica")))
            .IsSuccess.Should().BeTrue();

        var savSvc = new EmployeeSavingsService(
            ctx, Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<IValidator<CreateSavingsFundCycleDto>>(),
            Mock.Of<IValidator<UpdateSavingsFundCycleDto>>(),
            Mock.Of<IValidator<EnrollEmployeeSavingsAccountDto>>(),
            Mock.Of<IValidator<UpdateEmployeeSavingsAccountDto>>(),
            Mock.Of<IValidator<CreateSavingsBeneficiaryDto>>(),
            Mock.Of<IValidator<CreateSavingsContributionDto>>(),
            Mock.Of<IValidator<RequestSavingsLoanDto>>(),
            Mock.Of<IValidator<AuthorizeSavingsLoanDto>>(),
            Mock.Of<IValidator<DisburseSavingsLoanDto>>(),
            Mock.Of<IValidator<RecordSavingsLoanPaymentDto>>());
        (await savSvc.GetSavingsWorkersRosterWave22Async(CompanyOne)).Value.Should().ContainSingle(x => x.Folio == "SAV-22");

        var pcSvc = new PettyCashService(ctx, Mock.Of<ITenantPolicyProvider>());
        (await pcSvc.ManagePettyCashOrLayoutPrintWave22Async(new PettyCashLayoutPrintWave22Request(CompanyOne, fund.Id, Array.Empty<int>())))
            .Error.Should().Be("Debe seleccionar al menos una poliza para mandar imprimir");
        (await pcSvc.ManagePettyCashOrLayoutPrintWave22Async(new PettyCashLayoutPrintWave22Request(CompanyOne, fund.Id, new List<int> { 101 })))
            .IsSuccess.Should().BeTrue();

        var paySvc = new PayrollService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(),
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
            Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
            Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
        (await paySvc.SaveCourseGradesOrTrainingWave22Async(new CourseGradesAndTrainingWave22Request(CompanyOne, 1, null, Array.Empty<int>(), 95m, "GRADE")))
            .Error.Should().Be("No se seleccionó Ningún registro. Seleccione alguno por favor. ");
        (await paySvc.SaveCourseGradesOrTrainingWave22Async(new CourseGradesAndTrainingWave22Request(CompanyOne, 1, null, new List<int> { 1 }, 95m, "TRAIN")))
            .Error.Should().Be("Debe seleccionar la Fecha de Inicio");
        (await paySvc.SaveCourseGradesOrTrainingWave22Async(new CourseGradesAndTrainingWave22Request(CompanyOne, 0, DateTime.UtcNow.Date, new List<int> { 1 }, 95m, "TRAIN")))
            .Error.Should().Be("Debe seleccionar un Trabajador");
        (await paySvc.SaveCourseGradesOrTrainingWave22Async(new CourseGradesAndTrainingWave22Request(CompanyOne, 1, DateTime.UtcNow.Date, new List<int> { 1 }, 95m, "GRADE")))
            .Value.Should().Be("Información almacenada correctamente!");

        new PettyCashLayoutPrintWave22RequestValidator()
            .Validate(new PettyCashLayoutPrintWave22Request(CompanyOne, fund.Id, Array.Empty<int>())).IsValid.Should().BeFalse();
    }
}
