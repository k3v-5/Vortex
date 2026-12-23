using Vortex.Common.Utilities;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Common;

public class SafeConvertTests
{
    [Theory]
    [InlineData("123", 123)]
    [InlineData("-456", -456)]
    [InlineData(789, 789)]
    [InlineData((short)42, 42)]
    [InlineData(100L, 100)]
    public void TryInt32_ValidInputs_ShouldReturnTrueAndValue(object input, int expected)
    {
        var success = SafeConvert.TryInt32(input, out var result);

        success.Should().BeTrue();
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    [InlineData("123.45")]
    [InlineData("9999999999999999999999999")] 
    public void TryInt32_InvalidInputs_ShouldReturnFalse(object? input)
    {
        var success = SafeConvert.TryInt32(input, out var result);

        success.Should().BeFalse();
        result.Should().Be(0);
    }

    [Fact]
    public void ToInt32OrDefault_InvalidInput_ShouldReturnCustomDefault()
    {
        var result = SafeConvert.ToInt32OrDefault("invalido", 99);
        result.Should().Be(99);
    }

    [Fact]
    public void ToInt32_ValidInput_ShouldReturnSuccessResult()
    {
        var result = SafeConvert.ToInt32("500", "Cantidad");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(500);
    }

    [Fact]
    public void ToInt32_InvalidInput_ShouldReturnFailureWithFieldName()
    {
        var result = SafeConvert.ToInt32("no_numero", "Cantidad");

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("Cantidad");
    }

    [Theory]
    [InlineData("1250.50", 1250.50)]
    [InlineData("$1,250.50", 1250.50)]
    [InlineData(" -500.25 ", -500.25)]
    [InlineData(100, 100.0)]
    public void TryDecimal_ValidMonetaryInputs_ShouldParseCorrectly(object input, decimal expected)
    {
        var success = SafeConvert.TryDecimal(input, out var result);

        success.Should().BeTrue();
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("1", true)]
    [InlineData("true", true)]
    [InlineData("TRUE", true)]
    [InlineData("si", true)]
    [InlineData("verdadero", true)]
    [InlineData(1, true)]
    [InlineData("0", false)]
    [InlineData("false", false)]
    [InlineData("no", false)]
    [InlineData("falso", false)]
    [InlineData(0, false)]
    public void TryBool_ValidInputs_ShouldParseCorrectly(object input, bool expected)
    {
        var success = SafeConvert.TryBool(input, out var result);

        success.Should().BeTrue();
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData("2026-10-13", 2026, 10, 13)]
    [InlineData("13/10/2026", 2026, 10, 13)]
    [InlineData("2026-10-13T15:30:00", 2026, 10, 13)]
    public void TryDateTime_MexicanAndIsoFormats_ShouldParseCorrectly(string input, int year, int month, int day)
    {
        var success = SafeConvert.TryDateTime(input, out var result);

        success.Should().BeTrue();
        result.Year.Should().Be(year);
        result.Month.Should().Be(month);
        result.Day.Should().Be(day);
    }

    [Fact]
    public void ToStringOrEmpty_NullAndDbNull_ShouldReturnEmptyString()
    {
        SafeConvert.ToStringOrEmpty(null).Should().Be(string.Empty);
        SafeConvert.ToStringOrEmpty(DBNull.Value).Should().Be(string.Empty);
    }
}
