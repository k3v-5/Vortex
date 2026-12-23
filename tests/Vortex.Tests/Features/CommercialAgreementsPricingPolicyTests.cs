using FluentAssertions;
using Xunit;
using Vortex.Infrastructure.Policies;

namespace Vortex.Tests.Features;

public class CommercialAgreementsPricingPolicyTests
{
    [Fact]
    public void Policy_Default_MarginRequirement_ValidatesCorrectly()
    {
        var policy = new DefaultCommercialAgreementsPricingPolicy();

        policy.MinimumRequiredProfitMarginPercentage.Should().Be(15.0m);
        policy.MaxAllowedDiscountWithoutExecutiveApproval.Should().Be(10.0m);
        policy.MaxQuoteValidityDays.Should().Be(15);
        policy.MandatoryTollInclusionInFreightCalculation.Should().BeFalse();

        policy.IsMarginAcceptable(18.0m).Should().BeTrue();
        policy.IsMarginAcceptable(12.0m).Should().BeFalse();
        policy.RequiresDualApproval(12.0m).Should().BeTrue();
        policy.RequiresDualApproval(8.0m).Should().BeFalse();
    }

    [Fact]
    public void Policy_Specialized_HighMarginRequirement_ValidatesCorrectly()
    {
        var policy = new StrictProfileCommercialAgreementsPricingPolicy();

        policy.MinimumRequiredProfitMarginPercentage.Should().Be(22.0m);
        policy.MaxAllowedDiscountWithoutExecutiveApproval.Should().Be(5.0m);
        policy.MaxQuoteValidityDays.Should().Be(30);
        policy.MandatoryTollInclusionInFreightCalculation.Should().BeTrue();

        policy.IsMarginAcceptable(24.0m).Should().BeTrue();
        policy.IsMarginAcceptable(18.0m).Should().BeFalse();
        policy.RequiresDualApproval(6.0m).Should().BeTrue();
        policy.RequiresDualApproval(4.0m).Should().BeFalse();
    }
}
