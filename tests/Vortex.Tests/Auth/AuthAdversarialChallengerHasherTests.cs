using System;
using System.Text;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Auth;

public class AuthAdversarialChallengerHasherTests : AuthAdversarialChallengerTestBase
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData("\t")]
    [InlineData("\n")]
    [InlineData("\r\n")]
    [InlineData(null)]
    public void Pbkdf2_HashPassword_WithEmptyOrWhitespace_ThrowsArgumentException(string? invalidPassword)
    {
        Action act = () => Hasher.HashPassword(invalidPassword!);
        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData("\t")]
    [InlineData("\n")]
    [InlineData(null)]
    public void Pbkdf2_VerifyPassword_WithEmptyOrWhitespacePassword_ReturnsFalseWithoutThrowing(string? invalidPassword)
    {
        string validHash = Hasher.HashPassword("ValidPassword123!");
        bool result = Hasher.VerifyPassword(invalidPassword!, validHash);
        result.Should().BeFalse();
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(5_000)]
    [InlineData(25_000)]
    public void Pbkdf2_VeryLongPasswords_HashAndVerifyCorrectly(int length)
    {
        var sb = new StringBuilder(length);
        for (int i = 0; i < length; i++)
        {
            sb.Append((char)('A' + (i % 26)));
        }
        string longPassword = sb.ToString();

        string hash = Hasher.HashPassword(longPassword);
        hash.Should().NotBeNullOrWhiteSpace();

        bool verifyCorrect = Hasher.VerifyPassword(longPassword, hash);
        verifyCorrect.Should().BeTrue();

        char[] mutated = longPassword.ToCharArray();
        mutated[length / 2] = mutated[length / 2] == 'Z' ? 'A' : 'Z';
        string wrongLongPassword = new(mutated);

        bool verifyWrong = Hasher.VerifyPassword(wrongLongPassword, hash);
        verifyWrong.Should().BeFalse();
    }

    [Fact]
    public void Pbkdf2_Unicode_MultiByte_And_EmojiPasswords_HashAndVerifyAccurately()
    {
        string complexPassword = "🔐Vortex_Contraseña_Ñandú_2026_日本語_🚀_ääööüñ!";

        string hash = Hasher.HashPassword(complexPassword);
        hash.Should().NotBeNullOrWhiteSpace();

        Hasher.VerifyPassword(complexPassword, hash).Should().BeTrue();
        Hasher.VerifyPassword(complexPassword + " ", hash).Should().BeFalse();
    }

    [Fact]
    public void Pbkdf2_WhitespacePreservation_DoesNotAccidentallyTrim()
    {
        const string passwordWithSpaces = "   SecretWithSurroundingSpaces   ";

        string hash = Hasher.HashPassword(passwordWithSpaces);

        Hasher.VerifyPassword(passwordWithSpaces, hash).Should().BeTrue();
        Hasher.VerifyPassword("SecretWithSurroundingSpaces", hash).Should().BeFalse();
    }

    [Theory]
    [InlineData("password", null)]
    [InlineData("password", "")]
    [InlineData("password", "   ")]
    [InlineData("password", "onlyOneSegment")]
    [InlineData("password", "salt:hash")]
    [InlineData("password", ":")]
    [InlineData("password", "::")]
    [InlineData("password", ":::")]
    [InlineData("password", "salt:350000:hash:extraSegment")]
    [InlineData("password", "a:b:c:d:e")]
    [InlineData("password", "c2FsdA==:notAnInt:aGFzaA==")]
    [InlineData("password", "c2FsdA==:0:aGFzaA==")]
    [InlineData("password", "c2FsdA==:-350000:aGFzaA==")]
    [InlineData("password", "c2FsdA==:99999999999999999999999999999999:aGFzaA==")]
    [InlineData("password", "not_valid_base64!@#:350000:dGVzdA==")]
    [InlineData("password", "dGVzdA==:350000:not_valid_base64!@#")]
    public void Pbkdf2_VerifyPassword_WithCorruptedHashFormats_SafelyReturnsFalse(string password, string? malformedHash)
    {
        bool result = Hasher.VerifyPassword(password, malformedHash!);
        result.Should().BeFalse();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(8)]
    [InlineData(15)]
    [InlineData(17)]
    [InlineData(32)]
    public void Pbkdf2_VerifyPassword_WithInvalidSaltLengths_SafelyReturnsFalse(int saltByteCount)
    {
        byte[] salt = new byte[saltByteCount];
        byte[] hash = new byte[32];
        string saltB64 = Convert.ToBase64String(salt);
        string hashB64 = Convert.ToBase64String(hash);
        string malformedHash = $"{saltB64}:350000:{hashB64}";

        bool result = Hasher.VerifyPassword("password", malformedHash);
        result.Should().BeFalse();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(16)]
    [InlineData(31)]
    [InlineData(33)]
    [InlineData(64)]
    public void Pbkdf2_VerifyPassword_WithInvalidHashLengths_SafelyReturnsFalse(int hashByteCount)
    {
        byte[] salt = new byte[16];
        byte[] hash = new byte[hashByteCount];
        string saltB64 = Convert.ToBase64String(salt);
        string hashB64 = Convert.ToBase64String(hash);
        string malformedHash = $"{saltB64}:350000:{hashB64}";

        bool result = Hasher.VerifyPassword("password", malformedHash);
        result.Should().BeFalse();
    }

    [Fact]
    public void Pbkdf2_ConstantTimeVerification_BitFlipAttacks_SafelyFailAtAllByteOffsets()
    {
        const string password = "ConstantTimeVerificationTest2026!";
        string validHash = Hasher.HashPassword(password);
        string[] parts = validHash.Split(':');
        byte[] salt = Convert.FromBase64String(parts[0]);
        int iterations = int.Parse(parts[1]);
        byte[] correctHashBytes = Convert.FromBase64String(parts[2]);

        for (int i = 0; i < correctHashBytes.Length; i++)
        {
            byte[] tamperedHashBytes = (byte[])correctHashBytes.Clone();
            tamperedHashBytes[i] ^= 0x01;

            string tamperedHash = $"{parts[0]}:{parts[1]}:{Convert.ToBase64String(tamperedHashBytes)}";
            bool result = Hasher.VerifyPassword(password, tamperedHash);
            result.Should().BeFalse($"tampering byte at offset {i} must fail verification");
        }
    }
}
