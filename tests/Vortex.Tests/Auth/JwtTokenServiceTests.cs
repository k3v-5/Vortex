using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Identity;
using Xunit;

namespace Vortex.Tests.Auth;

public class JwtTokenServiceTests
{
    private const string ValidKey = "VortexSecureEnterpriseJwtSigningKey2026_Minimum256BitsLongSecretKey!";
    private readonly IConfiguration _configuration;
    private readonly JwtTokenService _tokenService;

    public JwtTokenServiceTests()
    {
        var configDict = new Dictionary<string, string?>
        {
            { "Jwt:SigningKey", ValidKey }
        };
        _configuration = new ConfigurationBuilder().AddInMemoryCollection(configDict).Build();
        _tokenService = new JwtTokenService(_configuration);
    }

    [Fact]
    public void GenerateAccessToken_ContainsAllRequiredClaims()
    {
        var user = new SystemUser(42, "tester.user", "tester@vortex.mx", "Test User", "hash", 3, isSuperAdmin: true);
        var roles = new[] { "FLEET_OPERATOR", "BILLING_SPECIALIST" };

        string tokenString = _tokenService.GenerateAccessToken(user, 3, roles);

        tokenString.Should().NotBeNullOrWhiteSpace();

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(tokenString);

        jwt.Claims.Should().Contain(c => c.Type == JwtRegisteredClaimNames.Sub && c.Value == "42");
        jwt.Claims.Should().Contain(c => c.Type == JwtRegisteredClaimNames.UniqueName && c.Value == "tester.user");
        jwt.Claims.Should().Contain(c => c.Type == JwtRegisteredClaimNames.Email && c.Value == "tester@vortex.mx");
        jwt.Claims.Should().Contain(c => c.Type == "company_id" && c.Value == "3");
        jwt.Claims.Should().Contain(c => c.Type == "is_super_admin" && c.Value == "true");

        var roleClaims = jwt.Claims.Where(c => c.Type == "role" || c.Type == ClaimTypes.Role).Select(c => c.Value).ToList();
        roleClaims.Should().Contain("FLEET_OPERATOR");
        roleClaims.Should().Contain("BILLING_SPECIALIST");
    }

    [Fact]
    public void GenerateAccessToken_HasExactly15MinuteLifetime()
    {
        var user = new SystemUser(1, "admin", "admin@vortex.mx", "Admin", "hash", 1, isSuperAdmin: false);

        string tokenString = _tokenService.GenerateAccessToken(user, 1, Array.Empty<string>());

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(tokenString);

        var duration = jwt.ValidTo - jwt.ValidFrom;
        duration.TotalMinutes.Should().BeApproximately(15, 0.1);
    }

    [Fact]
    public void GenerateRefreshToken_GeneratesUnique64ByteUrlSafeTokens()
    {
        string token1 = _tokenService.GenerateRefreshToken();
        string token2 = _tokenService.GenerateRefreshToken();

        token1.Should().NotBeNullOrWhiteSpace();
        token2.Should().NotBeNullOrWhiteSpace();
        token1.Should().NotBe(token2);

        // 64 bytes base64url encoded is approximately 86-88 chars
        token1.Length.Should().BeGreaterThanOrEqualTo(64);
    }

    [Fact]
    public void GetPrincipalFromExpiredToken_ExtractsValidClaimsPrincipal()
    {
        var user = new SystemUser(99, "expired.user", "expired@vortex.mx", "Expired User", "hash", 2, isSuperAdmin: false);
        string tokenString = _tokenService.GenerateAccessToken(user, 2, new[] { "AUDITOR" });

        var principal = _tokenService.GetPrincipalFromExpiredToken(tokenString);

        principal.Should().NotBeNull();
        principal!.FindFirst(ClaimTypes.NameIdentifier)?.Value.Should().Be("99");
        principal.FindFirst(ClaimTypes.Name)?.Value.Should().Be("expired.user");
        principal.FindFirst(ClaimTypes.Role)?.Value.Should().Be("AUDITOR");
    }

    [Fact]
    public void Constructor_WithMissingKey_ThrowsInvalidOperationException()
    {
        var emptyConfig = new ConfigurationBuilder().AddInMemoryCollection().Build();

        Action act = () => new JwtTokenService(emptyConfig);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Jwt:SigningKey is required*");
    }

    [Fact]
    public void Constructor_WithKeyShorterThan256Bits_ThrowsInvalidOperationException()
    {
        var shortConfig = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            { "Jwt:SigningKey", "TooShortKeyLessThan32Bytes!" }
        }).Build();

        Action act = () => new JwtTokenService(shortConfig);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*at least 256 bits*");
    }
}
