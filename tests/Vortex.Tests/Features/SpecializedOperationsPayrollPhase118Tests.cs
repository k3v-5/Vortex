using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;
using System;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public partial class SpecializedOperationsPayrollPhase118Tests
{
    internal VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var db = new VortexDbContext(options);
        Vortex.Tests.Helpers.TenantTestRuleHelper.SeedStrictProfile(db, 2);
        return db;
    }

    [Fact]
    public async Task EnsureSeeded_ShouldSeedInitialPeriodsAndTariffs_ForTcu()
    {
        using var context = CreateInMemoryDbContext("Phase118_Seed_Standard");
        var service = new SpecializedOperationsPayrollService(context);

        await SpecializedOperationsPayrollCatalogSeeder.SeedAsync(context, 1, 2026);

        var periods = await service.GetOperatorSchoolPeriodsAsync(1, 2026);
        periods.Should().NotBeEmpty();

        var tariffs = await service.GetOperatorSchoolTariffsAsync(1, 2026);
        tariffs.Should().NotBeEmpty();
        tariffs[0].DailyStipendAmount.Should().Be(250.00m);

        var lashingTariffs = await service.GetCargoLashingTariffsAsync(1, 2026);
        lashingTariffs.Should().NotBeEmpty();
        lashingTariffs[0].MinimumWeeklyGuaranteedWage.Should().Be(1800.00m);
    }

    [Fact]
    public async Task EnsureSeeded_ShouldSeedInitialPeriodsAndTariffs_ForRlo()
    {
        using var context = CreateInMemoryDbContext("Phase118_Seed_Specialized");
        var service = new SpecializedOperationsPayrollService(context);

        await SpecializedOperationsPayrollCatalogSeeder.SeedAsync(context, 2, 2026);

        var tariffs = await service.GetOperatorSchoolTariffsAsync(2, 2026);
        tariffs.Should().NotBeEmpty();
        tariffs[0].DailyStipendAmount.Should().Be(400.00m);
        tariffs[0].RequiresSimulatorApproval.Should().BeTrue();

        var lashingTariffs = await service.GetCargoLashingTariffsAsync(2, 2026);
        lashingTariffs.Should().NotBeEmpty();
        lashingTariffs[0].HazmatRiskSurchargeRate.Should().Be(0.25m);
        lashingTariffs[0].MinimumWeeklyGuaranteedWage.Should().Be(2500.00m);
    }

    [Fact]
    public async Task CalculateCadetPayroll_WithAttendanceIncentive_ShouldIncludeBonus()
    {
        using var context = CreateInMemoryDbContext("Phase118_Cadet_Bonus");
        var service = new SpecializedOperationsPayrollService(context);
        await SpecializedOperationsPayrollCatalogSeeder.SeedAsync(context, 1, 2026);

        var periods = await service.GetOperatorSchoolPeriodsAsync(1, 2026);
        var periodId = periods[0].Id;

        var request = new CalculateCadetPayrollRequest(
            PeriodId: periodId,
            OperatorId: 991,
            OperatorName: "Cadete Modelo",
            OperatorEmployeeNumber: "CAD-991",
            DaysAttended: 6,
            DaysAbsentUnjustified: 0,
            DaysSuspended: 0,
            DaysMedicalLeave: 0,
            SimulatorEvaluationScore: 95,
            BankClabe: "012180009919919911"
        );

        var receipt = await service.CalculateCadetPayrollAsync(1, request);

        receipt.Should().NotBeNull();
        receipt.MeetsAttendanceIncentive.Should().BeTrue();
        receipt.AttendanceBonus.Should().Be(350.00m);
        receipt.GrossPerceptions.Should().BeGreaterThan(receipt.NetPayment);
    }

    [Fact]
    public async Task CalculateCadetPayroll_WithoutSimulatorApproval_InRlo_ShouldNotIncludeBonus()
    {
        using var context = CreateInMemoryDbContext("Phase118_Cadet_Specialized_Fail");
        var service = new SpecializedOperationsPayrollService(context);
        await SpecializedOperationsPayrollCatalogSeeder.SeedAsync(context, 2, 2026);

        var periods = await service.GetOperatorSchoolPeriodsAsync(2, 2026);
        var periodId = periods[0].Id;

        var request = new CalculateCadetPayrollRequest(
            PeriodId: periodId,
            OperatorId: 992,
            OperatorName: "Cadete Reprobado Simulador",
            OperatorEmployeeNumber: "CAD-992",
            DaysAttended: 6,
            DaysAbsentUnjustified: 0,
            DaysSuspended: 0,
            DaysMedicalLeave: 0,
            SimulatorEvaluationScore: 65, 
            BankClabe: "012180009929929922"
        );

        var receipt = await service.CalculateCadetPayrollAsync(2, request);

        receipt.Should().NotBeNull();
        receipt.MeetsAttendanceIncentive.Should().BeFalse();
        receipt.AttendanceBonus.Should().Be(0.00m);
    }

    [Fact]
    public async Task AuthorizeOperatorSchoolPeriod_WithoutSoxToken_InRlo_ShouldThrowException()
    {
        using var context = CreateInMemoryDbContext("Phase118_Cadet_Specialized_Sox_Fail");
        var service = new SpecializedOperationsPayrollService(context);
        await SpecializedOperationsPayrollCatalogSeeder.SeedAsync(context, 2, 2026);

        var periods = await service.GetOperatorSchoolPeriodsAsync(2, 2026);
        var periodId = periods[0].Id;

        var act = async () => await service.AuthorizeOperatorSchoolPeriodAsync(2, new AuthorizeBatchRequest(periodId, null));
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Gobernanza Control Interno: Token de seguridad*");
    }

    [Fact]
    public async Task AuthorizeOperatorSchoolPeriod_WithSoxToken_InRlo_ShouldAuthorizeSuccessfully()
    {
        using var context = CreateInMemoryDbContext("Phase118_Cadet_Specialized_Sox_Ok");
        var service = new SpecializedOperationsPayrollService(context);
        await SpecializedOperationsPayrollCatalogSeeder.SeedAsync(context, 2, 2026);

        var periods = await service.GetOperatorSchoolPeriodsAsync(2, 2026);
        var periodId = periods[0].Id;

        var authorized = await service.AuthorizeOperatorSchoolPeriodAsync(2, new AuthorizeBatchRequest(periodId, "AUTH-VTX-SPEC-TOKEN-2026"));

        authorized.Should().NotBeNull();
        authorized.Status.Should().Be("AUTHORIZED");
        authorized.AuthorizationToken.Should().Be("AUTH-VTX-SPEC-TOKEN-2026");
    }

    [Fact]
    public async Task AuthorizeOperatorSchoolPeriod_InStandard_ShouldAuthorizeWithoutSoxToken()
    {
        using var context = CreateInMemoryDbContext("Phase118_Cadet_Standard_Ok");
        var service = new SpecializedOperationsPayrollService(context);
        await SpecializedOperationsPayrollCatalogSeeder.SeedAsync(context, 1, 2026);

        var periods = await service.GetOperatorSchoolPeriodsAsync(1, 2026);
        var periodId = periods[0].Id;

        var authorized = await service.AuthorizeOperatorSchoolPeriodAsync(1, new AuthorizeBatchRequest(periodId, null));

        authorized.Should().NotBeNull();
        authorized.Status.Should().Be("AUTHORIZED");
        authorized.AuthorizationToken.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task CalculateCargoLashingPayroll_ShouldApplyRatesAndUnionDeduction()
    {
        using var context = CreateInMemoryDbContext("Phase118_Lashing_Standard");
        var service = new SpecializedOperationsPayrollService(context);
        await SpecializedOperationsPayrollCatalogSeeder.SeedAsync(context, 1, 2026);

        var periods = await service.GetCargoLashingPeriodsAsync(1, 2026);
        var periodId = periods[0].Id;

        var request = new CalculateCargoLashingPayrollRequest(
            PeriodId: periodId,
            WorkerId: 881,
            WorkerName: "Trincador Exprés",
            EmployeeNumber: "AMR-881",
            DayShiftsCompleted: 5,
            NightShiftsCompleted: 2,
            HolidayShiftsCompleted: 1,
            HazmatLashingsCompleted: 0,
            BankClabe: "012180008818818811"
        );

        var receipt = await service.CalculateCargoLashingPayrollAsync(1, request);

        receipt.Should().NotBeNull();
        receipt.GrossPerceptions.Should().BeGreaterThan(2000m);
        receipt.TotalDeductions.Should().BeGreaterThan(0);
        receipt.NetPayment.Should().Be(receipt.GrossPerceptions - receipt.TotalDeductions);
    }

}
