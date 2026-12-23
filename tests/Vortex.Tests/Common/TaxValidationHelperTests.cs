using Vortex.Common.Validation;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Common;

public class TaxValidationHelperTests
{
    [Theory]
    [InlineData("GME9410115T2")] 
    [InlineData("PASA800101XYZ")] 
    [InlineData("XAXX010101000")] 
    [InlineData("XEXX010101000")] 
    public void ValidateRfc_ValidRFCs_ShouldReturnSuccess(string rfc)
    {
        var result = TaxValidationHelper.ValidateRfc(rfc);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(rfc);
    }

    [Theory]
    [InlineData("INVALID_RFC")]
    [InlineData("123456789012")]
    [InlineData("ABC12")]
    [InlineData("")]
    [InlineData(null)]
    public void ValidateRfc_InvalidRFCs_ShouldReturnFailure(string? rfc)
    {
        var result = TaxValidationHelper.ValidateRfc(rfc);

        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void NormalizeRfc_WithHyphensAndSpaces_ShouldCleanProperly()
    {
        var dirty = "  gme-941011-5t2 ";
        var clean = TaxValidationHelper.NormalizeRfc(dirty);

        clean.Should().Be("GME9410115T2");
    }

    [Theory]
    [InlineData("64000", true)]
    [InlineData("01000", true)]
    [InlineData("6400", false)] 
    [InlineData("640000", false)] 
    [InlineData("6400A", false)] 
    public void IsValidPostalCode_Tests(string? cp, bool expected)
    {
        var isValid = TaxValidationHelper.IsValidPostalCode(cp);
        isValid.Should().Be(expected);
    }
}
