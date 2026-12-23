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
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01163OvertimeAndTravelReportTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01163_PrTr_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L860_L861_OvertimeAuthorization_ShouldComputeMultiplierAndDualStageFlags()
    {
        await using var db = CreateDbContext();
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(t => t.CurrentCompanyId).Returns(1);

        var payrollSvc = new PayrollService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object,
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
            Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
            Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());

        var saved = await payrollSvc.UpsertOvertimeAuthorizationLegacyAsync(new UpsertOvertimeAuthorizationLegacyRequest(
            0, 1, "HE-100", 501, "NOM-501", "LUIS TORRES", "TALLER", "DOBLE", DateTime.UtcNow, "18:00", "21:00", 3m, 150m, "Reparación urgente", "supervisor"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.TotalAmountMxn.Should().Be(900m);
        saved.Value.ApprovalStatus.Should().Be("PENDING");

        var jefe = await payrollSvc.ProcessOvertimeAuthorizationLegacyAsync(
            new ProcessOvertimeAuthorizationLegacyRequest(1, saved.Value.Id, "JEFE", true, "jefe1"));
        jefe.Value!.ApprovalStatus.Should().Be("SUPERVISOR_APPROVED");
        jefe.Value.CanSupervisorRevoke.Should().BeTrue();

        var rh = await payrollSvc.ProcessOvertimeAuthorizationLegacyAsync(
            new ProcessOvertimeAuthorizationLegacyRequest(1, saved.Value.Id, "RH", true, "rhadmin"));
        rh.Value!.ApprovalStatus.Should().Be("APPROVED");
        rh.Value.CanHrRevoke.Should().BeTrue();
    }

    [Fact]
    public async Task L863_TravelExpenseInformative_ShouldDetectOverCapLinesAndComputeBalance()
    {
        await using var db = CreateDbContext();
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(t => t.CurrentCompanyId).Returns(1);

        var treasurySvc = new TreasuryService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object, Mock.Of<IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(),
            Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
            Mock.Of<IValidator<CreatePaymentComplementRequest>>());

        var report = await treasurySvc.UpsertTravelExpenseInformativeReportLegacyAsync(new UpsertTravelExpenseInformativeReportLegacyRequest(
            0, 1, "VIA-88", "PEDRO SOTO", "Viaje Nuevo Laredo", "Revisión aduana", 3500m,
            DateTime.UtcNow.AddDays(-2), DateTime.UtcNow, "COMPROBADO",
            [
                new SaveTravelExpenseInformativeLineInput("Hospedaje", 1800m, 1500m),
                new SaveTravelExpenseInformativeLineInput("Alimentos", 900m, 1000m)
            ], "tesorero"));
        report.IsSuccess.Should().BeTrue();
        report.Value!.TotalVouchedAmount.Should().Be(2700m);
        report.Value.TotalCapAmount.Should().Be(2500m);
        report.Value.RemainingBalance.Should().Be(800m);
        report.Value.Lines.Should().ContainSingle(l => l.Concept == "Hospedaje" && l.ExceedsCap && l.OverCapAmount == 300m);
    }
}
