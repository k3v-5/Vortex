using FluentAssertions;
using Vortex.Domain.Policies;
using Xunit;

namespace Vortex.Tests.Features;

public class EmployeePersonalLoanPolicyTests
{
    [Fact]
    public void DefaultPersonalLoanPolicy_ShouldFollow_LFT110_AndStandardRates()
    {
        var policy = new DefaultPersonalLoanPolicy();

        policy.GetMaxDebtCapacityPercentage("OPERADOR").Should().Be(30.0m);
        policy.GetDefaultAnnualInterestRate("PREST-ORD").Should().Be(0.0m);
        policy.GetDefaultAnnualInterestRate("PREST-MED").Should().Be(0.0m);
        policy.GetDefaultAnnualInterestRate("CONV-SIND").Should().Be(18.0m);
        policy.GetMaxInstallmentTermQuincenas("PREST-ORD").Should().Be(24);
        policy.RequiresDualApproval(15000.00m).Should().BeFalse();
        policy.RequiresDualApproval(25000.00m).Should().BeTrue();
        policy.GetMaxSalaryAdvanceAmount(500.00m).Should().Be(5000.00m);
    }

    [Fact]
    public void StrictProfilePersonalLoanPolicy_ShouldEnforce_PrudentialAndDualApproval()
    {
        var policy = new StrictProfilePersonalLoanPolicy();

        policy.GetMaxDebtCapacityPercentage("OPERADOR").Should().Be(25.0m);
        policy.GetDefaultAnnualInterestRate("PREST-MED").Should().Be(0.0m);
        policy.GetDefaultAnnualInterestRate("PREST-ESC").Should().Be(0.0m);
        policy.GetDefaultAnnualInterestRate("PREST-CORP").Should().Be(12.0m);
        policy.GetMaxInstallmentTermQuincenas("PREST-CORP").Should().Be(16);
        policy.RequiresDualApproval(5000.00m).Should().BeTrue();
        policy.RequiresDualApproval(30000.00m).Should().BeTrue();
        policy.GetMaxSalaryAdvanceAmount(600.00m).Should().Be(9000.00m);
    }
}
