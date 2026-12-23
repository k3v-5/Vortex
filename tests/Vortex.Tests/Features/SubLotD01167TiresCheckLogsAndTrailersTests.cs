using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01167TiresCheckLogsAndTrailersTests
{
    private static VortexDbContext CreateDbContext()
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01167B_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    [Fact]
    public async Task L886_And_L889_TiresTreadAndTrailerMaintenance_ShouldComputeSemaphoresAndOpenTotals()
    {
        await using var ctx = CreateDbContext();
        var workshop = new WorkshopService(
            ctx,
            new Mock<ITenantPolicyProvider>().Object,
            new Mock<ITenantContext>().Object,
            new Mock<IValidator<CreateMaintenanceRoutinePlanRequest>>().Object,
            new Mock<IValidator<CreateWorkshopStandardTaskRequest>>().Object,
            new Mock<IValidator<CreateWorkshopAppointmentRequest>>().Object,
            new Mock<IValidator<CreateExternalWorkshopOrderRequest>>().Object,
            new Mock<IValidator<AuthorizeExternalWorkshopOrderRequest>>().Object,
            new Mock<IValidator<StartWorkshopTaskTimeLogRequest>>().Object);

        var critical = await workshop.UpsertTireTreadInventoryLegacyAsync(new(
            1, "LL-100", "DOT-100", "Michelin", "XZE", "295/75R22.5", "DIRECCIONAL", "T-101", "Eje 1 Izq", 2.5m, 3.0m, 0, "admin"));
        var optima = await workshop.UpsertTireTreadInventoryLegacyAsync(new(
            1, "LL-101", "DOT-101", "Bridgestone", "R268", "295/75R22.5", "TRACCION", "T-102", "Eje 2 Der", 11.0m, 3.0m, 1, "admin"));

        critical.IsSuccess.Should().BeTrue();
        critical.Value!.ConditionStatus.Should().Be("CRITICO_RETIRO");
        optima.Value!.ConditionStatus.Should().Be("OPTIMA");

        var summary = await workshop.QueryTireTreadInventoryLegacyAsync(1, conditionStatus: "CRITICO_RETIRO");
        summary.IsSuccess.Should().BeTrue();
        summary.Value!.CriticalCount.Should().Be(1);

        var o1 = await workshop.UpsertTrailerMaintenanceOrderBrowserLegacyAsync(new(
            1, "MTTO-R-1", "R-501", "Caja Seca 53", "PREVENTIVO", "ALTA", "Taller Norte", "J. Perez", "PROGRAMADA", 4200m, DateTime.UtcNow, "admin"));
        var o2 = await workshop.UpsertTrailerMaintenanceOrderBrowserLegacyAsync(new(
            1, "MTTO-R-2", "R-502", "Plataforma", "CORRECTIVO", "MEDIA", "Taller Sur", "M. Ruiz", "TERMINADA", 1800m, DateTime.UtcNow, "admin"));

        o1.IsSuccess.Should().BeTrue();
        o2.IsSuccess.Should().BeTrue();

        var mSummary = await workshop.QueryTrailerMaintenanceOrdersBrowserLegacyAsync(1);
        mSummary.IsSuccess.Should().BeTrue();
        mSummary.Value!.TotalOrders.Should().Be(2);
        mSummary.Value.OpenOrders.Should().Be(1);
        mSummary.Value.TotalEstimatedCost.Should().Be(6000m);
    }

    [Fact]
    public async Task L887_BiometricAttendancePunches_ShouldFilterByDeviceSentinelUserAndDateWindow()
    {
        await using var ctx = CreateDbContext();
        var payroll = new PayrollService(
            ctx,
            new Mock<ITenantPolicyProvider>().Object,
            new Mock<ITenantContext>().Object,
            new Mock<IValidator<CreatePayrollEnginePeriodRequest>>().Object,
            new Mock<IValidator<AuthorizePayrollEnginePeriodRequest>>().Object,
            new Mock<IValidator<CalculatePayrollEngineReceiptRequest>>().Object,
            new Mock<IValidator<CreatePayrollEnginePerceptionRequest>>().Object,
            new Mock<IValidator<CreatePayrollEngineDeductionRequest>>().Object,
            new Mock<IValidator<PayrollEngineGrossNetSimulationRequest>>().Object);

        var now = DateTime.UtcNow;
        var punch = await payroll.RecordBiometricAttendancePunchLegacyAsync(new(
            1, 14, 2, 770, "Reloj Patio Monterrey", "EMP-770", "Roberto Diaz", "ENTRADA", "HUELLA", false, now, "admin"));
        punch.IsSuccess.Should().BeTrue();

        var found = await payroll.QueryBiometricAttendancePunchesLegacyAsync(1, deviceId: 14, sentinelId: 2, deviceUserId: 770);
        found.IsSuccess.Should().BeTrue();
        found.Value!.Count.Should().Be(1);
        found.Value[0].EmployeeNumber.Should().Be("EMP-770");

        var badDates = await payroll.QueryBiometricAttendancePunchesLegacyAsync(1, startDateUtc: now.AddDays(2), endDateUtc: now);
        badDates.IsFailure.Should().BeTrue();
        badDates.ErrorCode.Should().Be("INVALID_DATE_RANGE");
    }
}
