using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.OperatorCompensation.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public class OperatorCompensationPhase129Tests
{
    private class MockTenantPolicyProvider : ITenantPolicyProvider
    {
        public TPolicy GetPolicy<TPolicy>(int companyId) where TPolicy : class
        {
            if (typeof(TPolicy) == typeof(IOperatorCompensationPolicy))
            {
                return (companyId == TenantPolicyDefaults.SpecializedProfileId
                    ? new OperatorCompensationStrictPolicy() as TPolicy
                    : new OperatorCompensationDefaultPolicy() as TPolicy)!;
            }

            throw new NotSupportedException();
        }
    }

    private VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        var db = new VortexDbContext(options);
        OperatorCompensationCatalogSeeder.SeedAsync(db, 1).GetAwaiter().GetResult();
        OperatorCompensationCatalogSeeder.SeedAsync(db, 2).GetAwaiter().GetResult();
        return db;
    }

    [Fact]
    public void CalculateTripCompensation_StandardPolicy_ComputesAccuratePayPerKm()
    {
        var policy = new OperatorCompensationDefaultPolicy();
        var rule = new OperatorWageMatrixRule
        {
            LoadedRatePerKmPrimaryOperator = 3.50m,
            EmptyRatePerKmPrimaryOperator = 2.00m,
            HazMatLoadedSurchargePerKm = 0.50m,
            FullDoubleTrailerSurchargePerKm = 0.60m,
            BorderTransferFixedBonus = 500.00m
        };

        var pay = policy.CalculateTripCompensation(rule, 500, 100, false, false, false, true);

        pay.Should().Be(1950.00m);

        var payHazmat = policy.CalculateTripCompensation(rule, 500, 100, true, false, false, true);
        payHazmat.Should().Be(2200.00m);
    }

    [Fact]
    public void CalculateTripCompensation_StrictPolicy_AppliesTelematicsAndHazMatIncentive()
    {
        var policy = new OperatorCompensationStrictPolicy();
        var rule = new OperatorWageMatrixRule
        {
            LoadedRatePerKmPrimaryOperator = 4.00m,
            EmptyRatePerKmPrimaryOperator = 2.50m,
            HazMatLoadedSurchargePerKm = 0.85m,
            FullDoubleTrailerSurchargePerKm = 0.60m,
            BorderTransferFixedBonus = 1200.00m
        };

        var pay = policy.CalculateTripCompensation(rule, 1000, 200, false, false, false, true);
        pay.Should().Be(4500.00m);
    }

    [Fact]
    public void ValidateDebtHold_StandardPolicy_AllowsUnder5000OrRestructured()
    {
        var policy = new OperatorCompensationDefaultPolicy();

        var (isAllowed1, reason1) = policy.ValidateDebtHoldForDispatch(3500.00m, false);
        isAllowed1.Should().BeTrue();
        reason1.Should().BeNull();

        var (isAllowed2, reason2) = policy.ValidateDebtHoldForDispatch(6500.00m, false);
        isAllowed2.Should().BeFalse();
        reason2.Should().Contain("saldo deudor acumulado");

        var (isAllowed3, reason3) = policy.ValidateDebtHoldForDispatch(8000.00m, true);
        isAllowed3.Should().BeTrue();
    }

    [Fact]
    public void ValidateDebtHold_StrictPolicy_BlocksAnyUnrestructuredDebt()
    {
        var policy = new OperatorCompensationStrictPolicy();

        var (isAllowed1, reason1) = policy.ValidateDebtHoldForDispatch(250.00m, false);
        isAllowed1.Should().BeFalse();
        reason1.Should().Contain("adeudo activo");

        var (isAllowed2, reason2) = policy.ValidateDebtHoldForDispatch(15000.00m, true);
        isAllowed2.Should().BeTrue();
    }

    [Fact]
    public void ValidateSuaMovement_StrictPolicy_ValidatesCurpAndNssLength()
    {
        var policy = new OperatorCompensationStrictPolicy();

        var invalidCurp = new OperatorSuaAffiliationMovement
        {
            EmployeeId = 1,
            Curp = "INVALID_SHORT",
            SocialSecurityNumber = "12345678901",
            NewContributionWageSbc = 750.00m
        };
        var (isValid1, err1) = policy.ValidateSuaMovement(invalidCurp);
        isValid1.Should().BeFalse();
        err1.Should().Contain("CURP inválida");

        var validMovement = new OperatorSuaAffiliationMovement
        {
            EmployeeId = 1,
            Curp = "RAGC850315HNLMR010",
            SocialSecurityNumber = "12345678901",
            NewContributionWageSbc = 850.00m
        };
        var (isValid2, err2) = policy.ValidateSuaMovement(validMovement);
        isValid2.Should().BeTrue();
        err2.Should().BeNull();
    }

    [Fact]
    public async Task CreateWageCategory_PersistsCategoryCorrectly()
    {
        using var db = CreateInMemoryDbContext("Db_CreateWageCat_" + Guid.NewGuid());
        var policyProvider = new MockTenantPolicyProvider();
        var service = new OperatorCompensationService(db, policyProvider);

        var request = new CreateWageCategoryRequest(
            CompanyId: 1,
            CategoryCode: "CAT-TRANSFER-01",
            Name: "Operador Transfer B1 Laredo",
            Description: "Cruce fronterizo Nuevo Laredo - Laredo TX",
            GeneralLedgerAccountId: 5101
        );

        var created = await service.CreateWageCategoryAsync(request);
        created.Should().NotBeNull();
        created.CategoryCode.Should().Be("CAT-TRANSFER-01");
        created.Name.Should().Be("Operador Transfer B1 Laredo");

        var list = await service.GetWageCategoriesAsync(1);
        list.Should().Contain(c => c.CategoryCode == "CAT-TRANSFER-01");
    }

    [Fact]
    public async Task CreateWageScaleAndMatrixRule_AssociatesAndQueriesCorrectly()
    {
        using var db = CreateInMemoryDbContext("Db_ScaleRule_" + Guid.NewGuid());
        var policyProvider = new MockTenantPolicyProvider();
        var service = new OperatorCompensationService(db, policyProvider);

        var scaleReq = new CreateWageScaleRequest(
            CompanyId: 1,
            Code: "TAB-BAJIO-2026",
            Name: "Tabulador Bajío - Centro",
            Description: "Corredor industrial Querétaro / Guanajuato",
            ScaleType: "KILOMETER",
            EffectiveDate: new DateTime(2026, 1, 1)
        );
        var scale = await service.CreateWageScaleAsync(scaleReq);
        scale.Should().NotBeNull();
        scale.Code.Should().Be("TAB-BAJIO-2026");

        var ruleReq = new CreateMatrixRuleRequest(
            CompanyId: 1,
            WageScaleId: scale.Id,
            WageCategoryId: null,
            RuleName: "Bajío Corto 0 - 300 KM",
            MinKilometers: 0,
            MaxKilometers: 300,
            LoadedRatePerKmPrimaryOperator: 4.20m,
            EmptyRatePerKmPrimaryOperator: 2.80m,
            LoadedRatePerKmSecondaryOperator: 2.10m,
            EmptyRatePerKmSecondaryOperator: 1.40m,
            HazMatLoadedSurchargePerKm: 0.50m,
            FullDoubleTrailerSurchargePerKm: 0.70m,
            BorderTransferFixedBonus: 0,
            EffectiveFrom: new DateTime(2026, 1, 1)
        );

        var rule = await service.CreateMatrixRuleAsync(ruleReq);
        rule.Should().NotBeNull();
        rule.RuleName.Should().Be("Bajío Corto 0 - 300 KM");
        rule.LoadedRatePerKmPrimaryOperator.Should().Be(4.20m);

        var rules = await service.GetMatrixRulesAsync(1, scale.Id);
        rules.Should().ContainSingle(r => r.RuleName == "Bajío Corto 0 - 300 KM");
    }

    [Fact]
    public async Task RegisterSuaMovement_And_ExportBatchFile_ProducesValidFormat()
    {
        using var db = CreateInMemoryDbContext("Db_SuaMov_" + Guid.NewGuid());
        var policyProvider = new MockTenantPolicyProvider();
        var service = new OperatorCompensationService(db, policyProvider);

        var req = new RegisterSuaMovementRequest(
            CompanyId: 1,
            EmployeeId: 10,
            EmployeeNumber: "OP-5501",
            FullName: "Mateo Hernandez Garza",
            SocialSecurityNumber: "88990011223",
            Curp: "HEGM800101HNLMR010",
            MovementType: "WAGE_MODIFICATION",
            PreviousContributionWageSbc: 700.00m,
            NewContributionWageSbc: 850.00m,
            MovementDate: new DateTime(2026, 3, 1),
            Notes: "Revisión contractual colectiva"
        );

        var mov = await service.RegisterSuaMovementAsync(req);
        mov.Should().NotBeNull();
        mov.Status.Should().Be("REGISTERED");

        string batchContent = await service.ExportSuaBatchFileAsync(1, new List<int> { mov.Id });
        batchContent.Should().NotBeNullOrEmpty();
        batchContent.Should().Contain("88990011223");
        batchContent.Should().Contain("07"); 
        batchContent.Should().Contain("01032026"); 
    }

    [Fact]
    public async Task RegisterDebt_And_ApplyPayment_DecreasesBalanceRemaining()
    {
        using var db = CreateInMemoryDbContext("Db_DebtPay_" + Guid.NewGuid());
        var policyProvider = new MockTenantPolicyProvider();
        var service = new OperatorCompensationService(db, policyProvider);

        var debtReq = new RegisterOperatorDebtRequest(
            CompanyId: 1,
            EmployeeId: 5,
            EmployeeNumber: "OP-2005",
            DebtType: "TRAFFIC_FINE",
            FolioReference: "MULTA-GUARDIA-091",
            Amount: 4000.00m,
            MaxDeductionPerSettlement: 1000.00m,
            IsRestructured: true,
            SettlementHoldReason: null
        );

        var debt = await service.RegisterOperatorDebtAsync(debtReq);
        debt.BalanceRemaining.Should().Be(4000.00m);
        debt.Status.Should().Be("ACTIVE");

        var updated = await service.ApplyDebtPaymentAsync(new ApplyDebtPaymentRequest(1, debt.Id, 1500.00m, "PAGO-LIQ-01"));
        updated.BalanceRemaining.Should().Be(2500.00m);
        updated.Status.Should().Be("ACTIVE");

        var paidOff = await service.ApplyDebtPaymentAsync(new ApplyDebtPaymentRequest(1, debt.Id, 2500.00m, "PAGO-LIQ-02"));
        paidOff.BalanceRemaining.Should().Be(0.00m);
        paidOff.Status.Should().Be("FULLY_PAID");
    }

    [Fact]
    public async Task CalculateOperatorTripPay_DetectsDebtHold_WhenStrictPolicyActive()
    {
        using var db = CreateInMemoryDbContext("Db_TripPayDebt_" + Guid.NewGuid());
        var policyProvider = new MockTenantPolicyProvider();
        var service = new OperatorCompensationService(db, policyProvider);

        var kpis = await service.GetDashboardKpisAsync(2);
        kpis.TotalActiveWageScales.Should().BeGreaterThan(0);

        var scales = await service.GetWageScalesAsync(2);
        var scale = scales[0];

        await service.RegisterOperatorDebtAsync(new RegisterOperatorDebtRequest(
            CompanyId: 2,
            EmployeeId: 99,
            EmployeeNumber: "OP-9999",
            DebtType: "DIESEL_DEFICIT",
            FolioReference: "DEFICIT-001",
            Amount: 1800.00m,
            MaxDeductionPerSettlement: 500.00m,
            IsRestructured: false, 
            SettlementHoldReason: "Falta comprobante"
        ));

        var calcReq = new CalculateOperatorTripPayRequest(
            CompanyId: 2,
            WageScaleId: scale.Id,
            LoadedKilometers: 600,
            EmptyKilometers: 100,
            IsHazMat: false,
            IsFullDouble: false,
            IsBorderTransfer: false,
            IsPrimaryOperator: true,
            EmployeeId: 99
        );

        var result = await service.CalculateOperatorTripPayAsync(calcReq);
        result.Should().NotBeNull();
        result.TotalPay.Should().BeGreaterThan(0);
        result.HasDebtHold.Should().BeTrue();
        result.DebtHoldMessage.Should().Contain("adeudo activo");
        result.AuditDigest.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task UpdateBaseSalaryConfiguration_UpdatesAndReflectsValues()
    {
        using var db = CreateInMemoryDbContext("Db_BaseConfig_" + Guid.NewGuid());
        var policyProvider = new MockTenantPolicyProvider();
        var service = new OperatorCompensationService(db, policyProvider);

        var updateReq = new UpdateBaseSalaryConfigRequest(
            CompanyId: 1,
            WorkerType: "OPERATOR_LOCAL",
            TripType: "LOCAL_TRANSFER",
            GuaranteedWeeklySalary: 4200.00m,
            MinimumDailyWage: 700.00m,
            PunctualityBonusWeekly: 600.00m,
            SafetyFuelPerformanceBonusPerKm: 0.30m
        );

        var config = await service.UpdateBaseSalaryConfigurationAsync(updateReq);
        config.Should().NotBeNull();
        config.GuaranteedWeeklySalary.Should().Be(4200.00m);
        config.MinimumDailyWage.Should().Be(700.00m);

        var list = await service.GetBaseSalaryConfigurationsAsync(1);
        list.Should().Contain(c => c.WorkerType == "OPERATOR_LOCAL" && c.GuaranteedWeeklySalary == 4200.00m);
    }
}
