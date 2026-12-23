using Xunit;
using FluentAssertions;
using Vortex.Infrastructure.Policies;

namespace Vortex.Tests.Features;

public class SavingsAndLoansPhase155PolicyTests
{
    [Fact]
    public void Policy_Default_ValidateLoanApplication_WithinLimits_ReturnsTrue()
    {
        var policy = new DefaultSavingsAndLoansPolicy();

        bool valid = policy.ValidateLoanApplication(
            requestedAmount: 15000.0m,
            currentSavingsBalance: 10000.0m,
            installments: 12,
            out decimal calculatedRate,
            out string error);

        valid.Should().BeTrue();
        error.Should().BeEmpty();
        calculatedRate.Should().Be(18.0m);
    }

    [Fact]
    public void Policy_Default_ValidateLoanApplication_ExceedsLimit_ReturnsFalse()
    {
        var policy = new DefaultSavingsAndLoansPolicy();

        bool valid = policy.ValidateLoanApplication(
            requestedAmount: 25000.0m,
            currentSavingsBalance: 5000.0m,
            installments: 12,
            out decimal calculatedRate,
            out string error);

        valid.Should().BeFalse();
        error.Should().Contain("excede el límite autorizado");
    }

    [Fact]
    public void Policy_Specialized_ValidateLoanApplication_Allows300PercentAndPreferentialRate()
    {
        var policy = new StrictProfileSavingsAndLoansPolicy();

        bool valid = policy.ValidateLoanApplication(
            requestedAmount: 28000.0m,
            currentSavingsBalance: 10000.0m,
            installments: 24,
            out decimal calculatedRate,
            out string error);

        valid.Should().BeTrue();
        error.Should().BeEmpty();
        calculatedRate.Should().Be(12.0m);
    }

    [Fact]
    public void Policy_Default_ValidateEconomicSupport_DefuncionWithinLimit_ReturnsTrue()
    {
        var policy = new DefaultSavingsAndLoansPolicy();
        bool valid = policy.ValidateEconomicSupport(
            supportType: "DEFUNCION",
            amount: 15000.0m,
            isNonRefundable: true,
            out string error);

        valid.Should().BeTrue();
        error.Should().BeEmpty();
    }

    [Fact]
    public void Policy_Default_ValidateEconomicSupport_DefuncionExceedsLimit_ReturnsFalse()
    {
        var policy = new DefaultSavingsAndLoansPolicy();
        bool valid = policy.ValidateEconomicSupport(
            supportType: "DEFUNCION",
            amount: 20000.0m,
            isNonRefundable: true,
            out string error);

        valid.Should().BeFalse();
        error.Should().Contain("no puede exceder $15,000.00 MXN");
    }

    [Fact]
    public void Policy_Specialized_ValidateEconomicSupport_SolidarityAllowsHigherLimit()
    {
        var policy = new StrictProfileSavingsAndLoansPolicy();

        bool valid = policy.ValidateEconomicSupport(
            supportType: "DEFUNCION",
            amount: 30000.0m,
            isNonRefundable: true,
            out string error);

        valid.Should().BeTrue();
        error.Should().BeEmpty();
    }

    [Fact]
    public void Policy_Default_ValidateBiweeklyContribution_Within20Percent_ReturnsTrue()
    {
        var policy = new DefaultSavingsAndLoansPolicy();

        bool valid = policy.ValidateBiweeklyContribution(
            biweeklyAmount: 1500.0m,
            workerSalary: 12000.0m,
            out string error);

        valid.Should().BeTrue();
        error.Should().BeEmpty();
    }

    [Fact]
    public void Policy_Default_ValidateBiweeklyContribution_Exceeds20Percent_ReturnsFalse()
    {
        var policy = new DefaultSavingsAndLoansPolicy();

        bool valid = policy.ValidateBiweeklyContribution(
            biweeklyAmount: 3000.0m,
            workerSalary: 10000.0m,
            out string error);

        valid.Should().BeFalse();
        error.Should().Contain("supera el 20% permitido");
    }
}
