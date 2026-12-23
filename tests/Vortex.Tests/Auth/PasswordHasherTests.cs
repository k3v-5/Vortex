using System;
using FluentAssertions;
using Vortex.Infrastructure.Identity;
using Xunit;

namespace Vortex.Tests.Auth;

public class PasswordHasherTests
{
    private readonly Pbkdf2PasswordHasher _hasher = new();

    [Fact]
    public void HashPassword_ProducesExpectedFormat_With16ByteSaltAnd32ByteHash()
    {
        const string password = "TestPassword123!";

        string hash = _hasher.HashPassword(password);

        hash.Should().NotBeNullOrWhiteSpace();
        string[] parts = hash.Split(':');
        parts.Should().HaveCount(3);

        byte[] salt = Convert.FromBase64String(parts[0]);
        salt.Should().HaveCount(16);

        parts[1].Should().Be("350000");

        byte[] hashBytes = Convert.FromBase64String(parts[2]);
        hashBytes.Should().HaveCount(32);
    }

    [Fact]
    public void VerifyPassword_WithCorrectPassword_ReturnsTrue()
    {
        const string password = "CorrectPassword2026!";
        string hash = _hasher.HashPassword(password);

        bool result = _hasher.VerifyPassword(password, hash);

        result.Should().BeTrue();
    }

    [Fact]
    public void VerifyPassword_WithIncorrectPassword_ReturnsFalse()
    {
        const string password = "CorrectPassword2026!";
        string hash = _hasher.HashPassword(password);

        bool result = _hasher.VerifyPassword("WrongPassword2026!", hash);

        result.Should().BeFalse();
    }

    [Fact]
    public void HashPassword_CalledTwice_GeneratesDifferentSaltsAndHashes()
    {
        const string password = "IdenticalPassword!";

        string hash1 = _hasher.HashPassword(password);
        string hash2 = _hasher.HashPassword(password);

        hash1.Should().NotBe(hash2);
        _hasher.VerifyPassword(password, hash1).Should().BeTrue();
        _hasher.VerifyPassword(password, hash2).Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void HashPassword_WithNullOrWhitespace_ThrowsArgumentException(string? invalidPassword)
    {
        Action act = () => _hasher.HashPassword(invalidPassword!);

        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData("", "dummyHash")]
    [InlineData("password", "")]
    [InlineData(null, "dummyHash")]
    [InlineData("password", null)]
    [InlineData("password", "invalidFormatWithoutColons")]
    [InlineData("password", "only:twoParts")]
    [InlineData("password", "notBase64:350000:notBase64")]
    [InlineData("password", "dGVzdFNhbHQ=:notAnInt:dGVzdEhhc2g=")]
    public void VerifyPassword_WithMalformedInputs_ReturnsFalseSafely(string? password, string? hash)
    {
        bool result = _hasher.VerifyPassword(password!, hash!);

        result.Should().BeFalse();
    }
}
