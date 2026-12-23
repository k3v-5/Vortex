using System.Collections.Generic;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class TripSettlementAndFuelTests
{
    private readonly ITenantPolicyProvider _policyProvider;

    public TripSettlementAndFuelTests()
    {
        var tenantContextMock = new Mock<ITenantContext>();
        tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(1);
        tenantContextMock.Setup(t => t.CurrentUser).Returns("auditor@vortextransportes.mx");

        var serviceCollection = new ServiceCollection();
        serviceCollection.AddTransient<DefaultTripSettlementPolicy>();
        serviceCollection.AddTransient<StrictProfileTripSettlementPolicy>();
        var serviceProvider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(serviceCollection, 2).BuildServiceProvider();

        _policyProvider = new TenantPolicyProvider(serviceProvider);
    }

    [Fact]
    public void DefaultTripSettlementPolicy_WhenFuelEfficiencyWithinTolerance_ShouldBeConforming()
    {
        var policy = new DefaultTripSettlementPolicy();

        decimal totalKm = 960m;
        decimal totalLiters = 400m;
        decimal pricePerLiter = 24.50m;

        var result = policy.AuditFuelEfficiency(totalKm, totalLiters, pricePerLiter);

        result.IsConforming.Should().BeTrue();
        result.ActualEfficiencyKmPerLiter.Should().Be(2.40m);
        result.TargetEfficiencyKmPerLiter.Should().Be(2.40m);
        result.EfficiencyVariancePercent.Should().Be(0m);
        result.FuelDeductionAmount.Should().Be(0m);
        result.FuelBonusAmount.Should().Be(0m);
        result.Status.Should().Be("CONFORME");
    }

    [Fact]
    public void DefaultTripSettlementPolicy_WhenOverconsumptionExceedsTolerance_ShouldCalculatePenalization()
    {
        var policy = new DefaultTripSettlementPolicy();

        decimal totalKm = 960m;
        decimal totalLiters = 500m;
        decimal pricePerLiter = 24.50m;

        var result = policy.AuditFuelEfficiency(totalKm, totalLiters, pricePerLiter);

        result.IsConforming.Should().BeFalse();
        result.ActualEfficiencyKmPerLiter.Should().Be(1.92m);
        result.LitersVariance.Should().Be(100m);
        result.FuelDeductionAmount.Should().Be(1960.00m);
        result.Status.Should().Be("SOBRECONSUMO_PENALIZABLE");
    }

    [Fact]
    public void DefaultTripSettlementPolicy_AdvanceValidation_ShouldEnforceStandardCap5000()
    {
        var policy = new DefaultTripSettlementPolicy();

        var validResult = policy.ValidateAdvanceRequest(1500m, 3000m);
        validResult.IsAllowed.Should().BeTrue();

        var invalidResult = policy.ValidateAdvanceRequest(1500m, 4000m);
        invalidResult.IsAllowed.Should().BeFalse();
        invalidResult.Issues.Should().Contain(i => i.Contains("$5,000.00"));
    }

    [Fact]
    public void DefaultTripSettlementPolicy_ExpenseValidation_ShouldFlagMissingTicket()
    {
        var policy = new DefaultTripSettlementPolicy();
        var expenses = new List<TripSettlementExpense>
        {
            new() { ExpenseType = "CASETA_PEAJE", Amount = 500m, VoucherOrTicketNumber = "TK-123" },
            new() { ExpenseType = "MANIOBRA", Amount = 400m, VoucherOrTicketNumber = null }
        };

        var result = policy.ValidateExpensesCompliance(expenses);

        result.IsFullyCompliant.Should().BeFalse();
        result.CompliantAmount.Should().Be(500m);
        result.NonCompliantAmount.Should().Be(400m);
        result.Issues.Should().ContainSingle(i => i.Contains("MANIOBRA"));
    }

    [Fact]
    public void StrictProfileTripSettlementPolicy_WhenExcellenceEfficiency_ShouldAward50PercentFuelBonus()
    {
        var policy = new StrictProfileTripSettlementPolicy();

        decimal totalKm = 1400m;
        decimal totalLiters = 500m;
        decimal pricePerLiter = 24.50m;

        var result = policy.AuditFuelEfficiency(totalKm, totalLiters, pricePerLiter);

        result.IsConforming.Should().BeTrue();
        result.ActualEfficiencyKmPerLiter.Should().Be(2.80m);
        result.TargetEfficiencyKmPerLiter.Should().Be(2.60m);
        result.FuelBonusAmount.Should().Be(471.14m);
        result.FuelDeductionAmount.Should().Be(0m);
        result.Status.Should().Be("EXCELENCIA_BONIFICABLE");
    }

    [Fact]
    public void StrictProfileTripSettlementPolicy_WhenOverconsumption_ShouldEnforceStrict2PercentTolerancePenalty()
    {
        var policy = new StrictProfileTripSettlementPolicy();

        decimal totalKm = 1300m;
        decimal totalLiters = 550m;
        decimal pricePerLiter = 24.50m;

        var result = policy.AuditFuelEfficiency(totalKm, totalLiters, pricePerLiter);

        result.IsConforming.Should().BeFalse();
        result.ActualEfficiencyKmPerLiter.Should().Be(2.36m);
        result.FuelDeductionAmount.Should().Be(980.00m);
        result.FuelBonusAmount.Should().Be(0m);
        result.Status.Should().Be("SOBRECONSUMO_ESTRICTO");
    }

    [Fact]
    public void StrictProfileTripSettlementPolicy_AdvanceValidation_ShouldEnforceStrictCap3000()
    {
        var policy = new StrictProfileTripSettlementPolicy();

        var validResult = policy.ValidateAdvanceRequest(800m, 2000m);
        validResult.IsAllowed.Should().BeTrue();

        var invalidResult = policy.ValidateAdvanceRequest(1200m, 2000m);
        invalidResult.IsAllowed.Should().BeFalse();
        invalidResult.Issues.Should().Contain(i => i.Contains("$3,000.00"));
    }

    [Fact]
    public void StrictProfileTripSettlementPolicy_TollWithoutElectronicTagOrUuid_ShouldBeNonCompliant()
    {
        var policy = new StrictProfileTripSettlementPolicy();
        var expenses = new List<TripSettlementExpense>
        {
            new() { ExpenseType = "CASETA_PEAJE", Amount = 1200m, VoucherOrTicketNumber = "TK-CASETA-01", ElectronicTagOrUuid = null },
            new() { ExpenseType = "CASETA_PEAJE", Amount = 800m, VoucherOrTicketNumber = "TAG-IAVE-9988", ElectronicTagOrUuid = "TAG-IAVE-9988" }
        };

        var result = policy.ValidateExpensesCompliance(expenses);

        result.IsFullyCompliant.Should().BeFalse();
        result.NonCompliantAmount.Should().Be(1200m);
        result.CompliantAmount.Should().Be(800m);
        result.Issues.Should().ContainSingle(i => i.Contains("Tag electrónico IAVE/PASE o UUID"));
    }

    [Fact]
    public void TenantPolicyProvider_ShouldResolvePoliciesCorrectlyForCompany1AndCompany2()
    {
        var policy1 = _policyProvider.GetPolicy<ITripSettlementPolicy>(1);
        var policy2 = _policyProvider.GetPolicy<ITripSettlementPolicy>(2);

        policy1.Should().BeOfType<DefaultTripSettlementPolicy>();
        policy2.Should().BeOfType<StrictProfileTripSettlementPolicy>();
    }

    [Fact]
    public void TripSettlement_RecalculateTotals_ShouldCalculateNetAmountToPayAccurately()
    {
        var settlement = new TripSettlement(
            id: 1,
            companyId: 1,
            folio: "LIQ-2026-TEST",
            assignmentOrderId: 10,
            assignmentOrderFolio: "OA-1010",
            operatorId: 5,
            operatorName: "Operador Prueba",
            unitId: 3,
            unitEconomicNumber: "T-103",
            initialOdometerKm: 100000m,
            finalOdometerKm: 101000m)
        {
            BaseFreightAmount = 20000.00m,
            TotalBonusesAmount = 1500.00m,
            OtherDeductionsAmount = 500.00m
        };

        settlement.Expenses.Add(new TripSettlementExpense { Amount = 1200.00m, IsAuthorized = true });
        settlement.Expenses.Add(new TripSettlementExpense { Amount = 300.00m, IsAuthorized = false });
        settlement.Advances.Add(new TripSettlementAdvance { Amount = 4000.00m });
        settlement.FuelSummary = new TripSettlementFuelSummary { FuelDeductionAmount = 600.00m };

        settlement.RecalculateTotals();

        settlement.TotalExpensesAmount.Should().Be(1200.00m);
        settlement.TotalAdvancesAmount.Should().Be(4000.00m);
        settlement.FuelDeductionAmount.Should().Be(600.00m);
        settlement.NetAmountToPay.Should().Be(17600.00m);
    }

    [Fact]
    public void FuelLoad_FinancialCalculations_ShouldBeExact()
    {
        var load = new FuelLoad(
            id: 1,
            companyId: 1,
            folio: "CD-TEST-01",
            unitId: 2,
            unitEconomicNumber: "T-102",
            operatorId: 1,
            operatorName: "Juan Pérez",
            odometerKm: 150000m,
            liters: 200.00m,
            pricePerLiter: 24.50m);

        load.SubtotalAmount.Should().Be(4900.00m);
        load.TaxAmount.Should().Be(784.00m);
        load.TotalAmount.Should().Be(5684.00m);
    }
}
