using FluentAssertions;
using Vortex.Common.Security;
using Xunit;

namespace Vortex.Tests.Common;

public class AuditDigestHelperTests
{
    [Fact]
    public void ComputeHexLowerAndUpperAndBase64_ShouldReturnDeterministicFormats()
    {
        const string input = "VTX|TEST|2026|100.00";
        var lower = AuditDigestHelper.ComputeHexLower(input);
        var upper = AuditDigestHelper.ComputeHexUpper(input);
        var b64 = AuditDigestHelper.ComputeBase64(input);

        lower.Should().HaveLength(64).And.Be(lower.ToLowerInvariant());
        upper.Should().HaveLength(64).And.Be(upper.ToUpperInvariant());
        lower.ToUpperInvariant().Should().Be(upper);
        b64.Should().NotBeNullOrWhiteSpace();
    }
}
