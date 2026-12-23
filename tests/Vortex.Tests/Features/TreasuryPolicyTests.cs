using Xunit;
using FluentAssertions;
using Vortex.Infrastructure.Policies;

namespace Vortex.Tests.Features;

public class TreasuryPolicyTests
{
    [Fact]
    public void Policy_Default_Has5MxnTolerance_And_100kDualAuthThreshold()
    {
        var policy = new DefaultTreasuryReconciliationPolicy();

        policy.GetMaxUnreconciledToleranceThreshold().Should().Be(5.00m);
        policy.GetDualAuthorizationTransferThreshold().Should().Be(100000.00m);
        policy.RequireImssCertificateAttachment(2).Should().BeFalse();
        policy.RequireImssCertificateAttachment(4).Should().BeTrue();
        policy.EnforceDailyTreasuryCutoff().Should().BeFalse();
        policy.RequireInvestigationForDevolucionSpei(5000.00m).Should().BeFalse();
        policy.RequireInvestigationForDevolucionSpei(15000.00m).Should().BeTrue();
    }

    [Fact]
    public void Policy_StrictProfile_HasZeroTolerance_And_25kDualAuthThreshold()
    {
        var policy = new StrictProfileTreasuryReconciliationPolicy();

        policy.GetMaxUnreconciledToleranceThreshold().Should().Be(0.00m);
        policy.GetDualAuthorizationTransferThreshold().Should().Be(25000.00m);
        policy.RequireImssCertificateAttachment(1).Should().BeTrue();
        policy.EnforceDailyTreasuryCutoff().Should().BeTrue();
        policy.RequireInvestigationForDevolucionSpei(100.00m).Should().BeTrue();
    }
}
