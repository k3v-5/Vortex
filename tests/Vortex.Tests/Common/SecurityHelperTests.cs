using Vortex.Common.Security;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Common;

public class SecurityHelperTests
{
    [Fact]
    public void EncodeForJavaScript_WithMaliciousInput_ShouldEscapeDangerousCharacters()
    {
        var input = "'); alert('XSS'); //";
        var encoded = SecurityHelper.EncodeForJavaScript(input);

        encoded.Should().NotContain("');");
        encoded.Should().Contain(@"\u0027"); 
    }

    [Fact]
    public void EncodeForHtml_WithScriptTag_ShouldEscapeTags()
    {
        var input = "<script>alert('pwned')</script>";
        var encoded = SecurityHelper.EncodeForHtml(input);

        encoded.Should().NotContain("<script>");
        encoded.Should().Contain("&lt;script&gt;");
    }

    [Fact]
    public void ComputeSha256Hash_WithKnownString_ShouldReturnExpectedHex()
    {
        var input = "Vortex_SecurePassword";
        var hash1 = SecurityHelper.ComputeSha256Hash(input);
        var hash2 = SecurityHelper.ComputeSha256Hash(input);

        hash1.Should().NotBeNullOrWhiteSpace();
        hash1.Length.Should().Be(64);
        hash1.Should().Be(hash2); 
    }

    [Fact]
    public void MaskSensitiveData_CardNumber_ShouldMaskCenterDigits()
    {
        var input = "4152313412345678";
        var masked = SecurityHelper.MaskSensitiveData(input, visiblePrefix: 4, visibleSuffix: 4);

        masked.Should().StartWith("4152");
        masked.Should().EndWith("5678");
        masked.Should().Contain("********");
        masked.Length.Should().Be(input.Length);
    }

    [Fact]
    public void SanitizeFileName_WithInvalidCharacters_ShouldReplaceWithUnderscores()
    {
        var dirtyName = "reporte:de*facturas?cfdi/2026.pdf";
        var clean = SecurityHelper.SanitizeFileName(dirtyName);

        clean.Should().NotContain(":");
        clean.Should().NotContain("*");
        clean.Should().NotContain("?");
        clean.Should().NotContain("/");
        clean.Should().EndWith(".pdf");
    }
}
