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
    [Fact]
    public async Task CalculateCargoLashingPayroll_InRlo_ShouldApplyHazmatSurcharge()
    {
        using var context = CreateInMemoryDbContext("Phase118_Lashing_Specialized_Hazmat");
        var service = new SpecializedOperationsPayrollService(context);
        await SpecializedOperationsPayrollCatalogSeeder.SeedAsync(context, 2, 2026);

        var periods = await service.GetCargoLashingPeriodsAsync(2, 2026);
        var periodId = periods[0].Id;

        var request = new CalculateCargoLashingPayrollRequest(
            PeriodId: periodId,
            WorkerId: 882,
            WorkerName: "Trincador Químico HazMat",
            EmployeeNumber: "AMR-882",
            DayShiftsCompleted: 3,
            NightShiftsCompleted: 1,
            HolidayShiftsCompleted: 0,
            HazmatLashingsCompleted: 4, 
            BankClabe: "012180008828828822"
        );

        var receipt = await service.CalculateCargoLashingPayrollAsync(2, request);

        receipt.Should().NotBeNull();
        receipt.HazmatLashingsCompleted.Should().Be(4);
        receipt.GrossPerceptions.Should().BeGreaterThan(2500m);
    }

    [Fact]
    public async Task CalculateCargoLashingPayroll_WithLowEarnings_ShouldApplyGuaranteedMinimumWage()
    {
        using var context = CreateInMemoryDbContext("Phase118_Lashing_MinimumWage");
        var service = new SpecializedOperationsPayrollService(context);
        await SpecializedOperationsPayrollCatalogSeeder.SeedAsync(context, 1, 2026);

        var periods = await service.GetCargoLashingPeriodsAsync(1, 2026);
        var periodId = periods[0].Id;

        var request = new CalculateCargoLashingPayrollRequest(
            PeriodId: periodId,
            WorkerId: 883,
            WorkerName: "Trincador Poca Actividad",
            EmployeeNumber: "AMR-883",
            DayShiftsCompleted: 1,
            NightShiftsCompleted: 0,
            HolidayShiftsCompleted: 0,
            HazmatLashingsCompleted: 0,
            BankClabe: "012180008838838833"
        );

        var receipt = await service.CalculateCargoLashingPayrollAsync(1, request);

        receipt.Should().NotBeNull();
        receipt.GuaranteedMinimumAdjustment.Should().BeGreaterThan(0);
        receipt.GrossPerceptions.Should().Be(1800.00m); 
    }

    [Fact]
    public async Task UpsertProductivityBonusRule_ShouldCreateOrUpdateRule()
    {
        using var context = CreateInMemoryDbContext("Phase118_Bonus_Upsert");
        var service = new SpecializedOperationsPayrollService(context);

        var request = new UpsertProductivityBonusRequest(
            BonusCode: "BON-TEST-01",
            BonusName: "Bono de Prueba Cero Infracciones",
            PositionCategory: "OPERATOR_ROAD",
            CalculationMetric: "ZERO_FINES",
            TargetThreshold: 100,
            BaseBonusAmount: 1800m,
            OverachievementBonusAmount: 2400m,
            IsTaxable: true,
            IsActive: true
        );

        var created = await service.UpsertProductivityBonusRuleAsync(1, request);
        created.Should().NotBeNull();
        created.BonusCode.Should().Be("BON-TEST-01");
        created.BaseBonusAmount.Should().Be(1800m);

        var updateReq = request with { BaseBonusAmount = 2100m };
        var updated = await service.UpsertProductivityBonusRuleAsync(1, updateReq);
        updated.BaseBonusAmount.Should().Be(2100m);
    }

    [Fact]
    public async Task UpsertCorporateBenefitPackage_ShouldCreateOrUpdatePackage()
    {
        using var context = CreateInMemoryDbContext("Phase118_Benefit_Upsert");
        var service = new SpecializedOperationsPayrollService(context);

        var request = new UpsertBenefitPackageRequest(
            PackageCode: "PREST-TEST-01",
            PackageName: "Paquete Ejecutivo Mantenimiento",
            ApplicableCategory: "MECHANIC_LEAD",
            GroceryVoucherMonthlyAmount: 2800m,
            SavingsFundEmployerMatchPercentage: 9.5m,
            LifeInsuranceCoverageAmount: 600000m,
            TransportationStipendDailyAmount: 70m,
            MajorMedicalInsuranceCoverage: 900000m,
            IsActive: true
        );

        var created = await service.UpsertCorporateBenefitPackageAsync(1, request);
        created.Should().NotBeNull();
        created.PackageCode.Should().Be("PREST-TEST-01");
        created.GroceryVoucherMonthlyAmount.Should().Be(2800m);
    }

    [Fact]
    public async Task UpsertFleetGroupDeduction_InRlo_WithoutSoxToken_ShouldThrowException()
    {
        using var context = CreateInMemoryDbContext("Phase118_Deduction_Sox_Fail");
        var service = new SpecializedOperationsPayrollService(context);

        var request = new UpsertFleetGroupDeductionRequest(
            DeductionCode: "DED-TEST-Control Interno",
            DeductionName: "Deducción de Prueba",
            TargetGroup: "ALL_OPERATORS",
            DeductionType: "FIXED_AMOUNT",
            AmountOrPercentage: 100m,
            Frequency: "WEEKLY",
            SatDeductionKey: "004",
            AccountingAccountCode: "2105-001-099",
            RequiresSoxTokenToModify: true,
            IsActive: true,
            SoxSecurityToken: null
        );

        var act = async () => await service.UpsertFleetGroupDeductionAsync(2, request);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Gobernanza Control Interno: Token de seguridad*");
    }

    [Fact]
    public async Task UpsertFleetGroupDeduction_InRlo_WithSoxToken_ShouldSucceed()
    {
        using var context = CreateInMemoryDbContext("Phase118_Deduction_Sox_Ok");
        var service = new SpecializedOperationsPayrollService(context);

        var request = new UpsertFleetGroupDeductionRequest(
            DeductionCode: "DED-TEST-Control Interno-OK",
            DeductionName: "Deducción Autorizada",
            TargetGroup: "ALL_OPERATORS",
            DeductionType: "FIXED_AMOUNT",
            AmountOrPercentage: 100m,
            Frequency: "WEEKLY",
            SatDeductionKey: "004",
            AccountingAccountCode: "2105-001-099",
            RequiresSoxTokenToModify: true,
            IsActive: true,
            SoxSecurityToken: "AUTH-VTX-SPEC-TOKEN"
        );

        var result = await service.UpsertFleetGroupDeductionAsync(2, request);
        result.Should().NotBeNull();
        result.DeductionCode.Should().Be("DED-TEST-Control Interno-OK");
    }

    [Fact]
    public async Task CreateExtraordinaryReceipt_Over10k_InRlo_WithoutToken_ShouldThrowException()
    {
        using var context = CreateInMemoryDbContext("Phase118_Extraordinary_Specialized_Fail");
        var service = new SpecializedOperationsPayrollService(context);

        var request = new CreateExtraordinaryReceiptRequest(
            EmployeeId: 777,
            EmployeeName: "Operador Especial",
            EmployeeNumber: "OPE-777",
            ReceiptType: "TRIP_LIQUIDATION_LINKED",
            LinkedTripLiquidationId: 5001,
            LinkedLogbookId: null,
            TotalPerceptions: 15000m,
            TotalDeductions: 1000m, 
            ReasonDescription: "Bono extraordinario fin de proyecto",
            SoxSecurityToken: null
        );

        var act = async () => await service.CreateExtraordinaryReceiptAsync(2, request);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Gobernanza Control Interno: Token de seguridad HMAC-SHA256 obligatorio*");
    }

    [Fact]
    public async Task CreateAndAuthorizeExtraordinaryReceipt_ShouldAssignCfdiUuid()
    {
        using var context = CreateInMemoryDbContext("Phase118_Extraordinary_Authorize");
        var service = new SpecializedOperationsPayrollService(context);

        var request = new CreateExtraordinaryReceiptRequest(
            EmployeeId: 778,
            EmployeeName: "Operador Autorizado",
            EmployeeNumber: "OPE-778",
            ReceiptType: "LOGBOOK_HOURS_LINKED",
            LinkedTripLiquidationId: null,
            LinkedLogbookId: 8820,
            TotalPerceptions: 5000m,
            TotalDeductions: 500m,
            ReasonDescription: "Horas de maniobra en aduana",
            SoxSecurityToken: null
        );

        var receipt = await service.CreateExtraordinaryReceiptAsync(1, request);
        receipt.Should().NotBeNull();
        receipt.Status.Should().Be("PENDING_AUTHORIZATION");

        var authorized = await service.AuthorizeExtraordinaryReceiptAsync(1, receipt.Id, "AUTH-TOKEN-123");
        authorized.Status.Should().Be("AUTHORIZED");
        authorized.CfdiUuid.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GetDashboardSummary_ShouldReturnConsistentKpis()
    {
        using var context = CreateInMemoryDbContext("Phase118_Dashboard");
        var service = new SpecializedOperationsPayrollService(context);
        await SpecializedOperationsPayrollCatalogSeeder.SeedAsync(context, 1, 2026);

        var summary = await service.GetDashboardSummaryAsync(1);
        summary.Should().NotBeNull();
        summary.ActiveCadetsCount.Should().BeGreaterThan(0);
        summary.ActiveLashersCount.Should().BeGreaterThan(0);
        summary.ActiveBonusRulesCount.Should().BeGreaterThan(0);
        summary.ActiveFleetDeductionsCount.Should().BeGreaterThan(0);
    }
}
