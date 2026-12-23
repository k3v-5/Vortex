using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave24LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave24Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L245ToL388_PayrollTablesSeveranceWorkshopOrdersSatBlacklistAndAssignmentOrder_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();

        var paySvc = new PayrollService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(),
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
            Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
            Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
        (await paySvc.ManagePayrollTablesSeveranceOrTreasuryWave24Async(new PayrollSeveranceTablesTreasuryWave24Request(CompanyOne, "TABLA_ISR", 1, "ISR-2026", 1250m)))
            .IsSuccess.Should().BeTrue();

        var woSvc = new WorkshopService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(),
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
            Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
            Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());
        (await woSvc.ManageWorkshopOrderFamilyOrExternalCxpWave24Async(new WorkshopOrderFamilyExternalCxpWave24Request(CompanyOne, "ORDEN_MTTO", "OM-24", 1, 2400m)))
            .IsSuccess.Should().BeTrue();

        var govSvc = new CorporateGovernanceService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);
        (await govSvc.ManageSatBlacklistLabelOrFormulaWave24Async(new GovernanceSatBlacklistLabelFormulaWave24Request(CompanyOne, "LISTA_69B_DOF", "DOF-2026", "Listado SAT 69-B")))
            .IsSuccess.Should().BeTrue();

        var aoSvc = new AssignmentOrderService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<AssignmentOrderService>.Instance);
        (await aoSvc.CreateQuickAssignmentOrderWave24Async(new AssignmentOrderCreateUpdateWave24Request(CompanyOne, "OA-W24-01", "MTY", "QRO")))
            .IsSuccess.Should().BeTrue();

        new AssignmentOrderCreateUpdateWave24RequestValidator()
            .Validate(new AssignmentOrderCreateUpdateWave24Request(CompanyOne, "", "MTY", "QRO")).IsValid.Should().BeFalse();
    }
}
