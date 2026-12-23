using System.Collections.Generic;
using FluentAssertions;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Xunit;

namespace Vortex.Tests.Features;

public class PayrollExecutionPolicyTests : PayrollExecutionTestBase
{
    [Fact]
    public void DefaultPolicy_CalculateDriverEarnings_AppliesStandardRateAndBonuses()
    {
        var policy = new DefaultPayrollExecutionPolicy();

        var earnings = policy.CalculateDriverEarnings(
            baseSalary: 2500m,
            kilometers: 2000m,
            completedTrips: 2,
            fullSafetyInspectionPassed: true);

        earnings.BasePay.Should().Be(2500m);
        earnings.KilometerPay.Should().Be(3300m);
        earnings.TripBonus.Should().Be(1000m);
        earnings.SafetyBonus.Should().Be(300m);
        earnings.GrossTotal.Should().Be(7100m);
        earnings.SchemeApplied.Should().Contain("DefaultPayrollExecutionPolicy");
    }

    [Fact]
    public void DefaultPolicy_CalculateStatutoryDeductions_ComputesIsrAndImss()
    {
        var policy = new DefaultPayrollExecutionPolicy();
        var grossSalary = 7000m;
        var sdi = 450m;

        var result = policy.CalculateStatutoryDeductions(grossSalary, sdi);

        result.IsrWithholding.Should().Be(735.00m);
        result.ImssWorkerContribution.Should().BeGreaterThan(0);
        result.TotalStatutoryDeductions.Should().Be(result.IsrWithholding + result.ImssWorkerContribution);
    }

    [Fact]
    public void DefaultPolicy_ValidateLoanDeduction_Enforces30PercentLegalCeiling()
    {
        var policy = new DefaultPayrollExecutionPolicy();
        var netBeforeLoan = 10000m;

        var validResult = policy.ValidateLoanDeduction(netBeforeLoan, 2500m);
        validResult.IsAllowed.Should().BeTrue();
        validResult.AdjustedDeduction.Should().Be(2500m);

        var invalidResult = policy.ValidateLoanDeduction(netBeforeLoan, 3500m);
        invalidResult.IsAllowed.Should().BeFalse();
        invalidResult.AdjustedDeduction.Should().Be(3000m);
        invalidResult.Reason.Should().Contain("30%");
    }

    [Fact]
    public void DefaultPolicy_EvaluateReceiptForStamping_ValidatesMandatoryTaxFields()
    {
        var policy = new DefaultPayrollExecutionPolicy();
        var receipt = new PayrollReceipt
        {
            NetPay = 5000m,
            Rfc = "PEMJ820415HN8",
            Curp = "PEMJ820415HNLRRN02",
            Nss = "12984578901",
            Items = new List<PayrollReceiptItem>
            {
                new() { ItemType = "PERCEPCION", Amount = 5000m }
            }
        };

        var validEval = policy.EvaluateReceiptForStamping(receipt);
        validEval.CanBeStamped.Should().BeTrue();
        validEval.ValidationErrors.Should().BeEmpty();

        receipt.Nss = "";
        var invalidEval = policy.EvaluateReceiptForStamping(receipt);
        invalidEval.CanBeStamped.Should().BeFalse();
        invalidEval.ValidationErrors.Should().Contain(e => e.Contains("NSS"));
    }

    [Fact]
    public void SpecializedPolicy_CalculateDriverEarnings_AppliesCtpatHighBaseAndCrossingBonus()
    {
        var policy = new StrictProfilePayrollExecutionPolicy();

        var earnings = policy.CalculateDriverEarnings(
            baseSalary: 4500m,
            kilometers: 500m,
            completedTrips: 4,
            fullSafetyInspectionPassed: true);

        earnings.BasePay.Should().Be(4500m);
        earnings.KilometerPay.Should().Be(1050m);
        earnings.TripBonus.Should().Be(3600m);
        earnings.SafetyBonus.Should().Be(1000m);
        earnings.GrossTotal.Should().Be(10150m);
        earnings.SchemeApplied.Should().Contain("Vortex Logistics B-1 / FAST");
    }

    [Fact]
    public void SpecializedPolicy_ValidateLoanDeduction_EnforcesStrict20PercentCeiling()
    {
        var policy = new StrictProfilePayrollExecutionPolicy();
        var netBeforeLoan = 10000m;

        var validResult = policy.ValidateLoanDeduction(netBeforeLoan, 1500m);
        validResult.IsAllowed.Should().BeTrue();
        validResult.AdjustedDeduction.Should().Be(1500m);

        var invalidResult = policy.ValidateLoanDeduction(netBeforeLoan, 2500m);
        invalidResult.IsAllowed.Should().BeFalse();
        invalidResult.AdjustedDeduction.Should().Be(2000m);
        invalidResult.Reason.Should().Contain("20%");
    }

    [Fact]
    public void SpecializedPolicy_EvaluateReceiptForStamping_Enforces13CharRfcAnd18CharCurp()
    {
        var policy = new StrictProfilePayrollExecutionPolicy();
        var receipt = new PayrollReceipt
        {
            NetPay = 8000m,
            Rfc = "GASR870912TC3",
            Curp = "GASR870912HTSRNL04",
            Nss = "78912345678",
            Items = new List<PayrollReceiptItem> { new() { ItemType = "PERCEPCION", Amount = 8000m } }
        };

        var validEval = policy.EvaluateReceiptForStamping(receipt);
        validEval.CanBeStamped.Should().BeTrue();

        receipt.Rfc = "GAS870912TC3";
        var invalidEval = policy.EvaluateReceiptForStamping(receipt);
        invalidEval.CanBeStamped.Should().BeFalse();
        invalidEval.ValidationErrors.Should().Contain(e => e.Contains("RFC"));
    }

    [Fact]
    public void TenantPolicyProvider_ResolvesCorrectPolicyByCompany()
    {
        var policy1 = _policyProvider.GetPolicy<IPayrollExecutionPolicy>(1);
        policy1.Should().BeOfType<DefaultPayrollExecutionPolicy>();

        var policy2 = _policyProvider.GetPolicy<IPayrollExecutionPolicy>(2);
        policy2.Should().BeOfType<StrictProfilePayrollExecutionPolicy>();
    }
}
