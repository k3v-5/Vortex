using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Identity;
using Xunit;

namespace Vortex.Tests.Auth;

public class AuthAdversarialChallengerJwtTests : AuthAdversarialChallengerTestBase
{
    [Fact]
    public void Jwt_Expiration_CalculatesExactly15Minutes_AndEnforcesLifetime()
    {
        var user = new SystemUser(101, "jwt.tester", "jwt@vortex.mx", "JWT Tester", "hash", 1, isSuperAdmin: false);
        string token = ServiceA.GenerateAccessToken(user, 1, new[] { "FLEET_OPERATOR" });

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);

        var duration = jwt.ValidTo - jwt.ValidFrom;
        duration.TotalMinutes.Should().BeApproximately(15.0, 0.05);

        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(MasterKeyA)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        var principal = handler.ValidateToken(token, validationParameters, out var validatedToken);
        principal.Should().NotBeNull();
        validatedToken.Should().NotBeNull();
    }

    [Fact]
    public void Jwt_ExpiredToken_FailsStrictValidation_WhenValidateLifetimeIsTrue()
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(MasterKeyA));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, "101") }),
            NotBefore = DateTime.UtcNow.AddMinutes(-30),
            Expires = DateTime.UtcNow.AddMinutes(-15),
            SigningCredentials = credentials
        };

        var handler = new JwtSecurityTokenHandler();
        var expiredToken = handler.CreateJwtSecurityToken(tokenDescriptor);
        string expiredTokenString = handler.WriteToken(expiredToken);

        var strictParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = securityKey,
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        Action act = () => handler.ValidateToken(expiredTokenString, strictParameters, out _);
        act.Should().Throw<SecurityTokenExpiredException>();
    }

    [Fact]
    public void Jwt_TamperingPayload_FailsSignatureValidation_AndGetPrincipalReturnsNull()
    {
        var user = new SystemUser(55, "regular.user", "user@vortex.mx", "Regular User", "hash", 2, isSuperAdmin: false);
        string genuineToken = ServiceA.GenerateAccessToken(user, 2, new[] { "FLEET_VIEWER" });

        string[] parts = genuineToken.Split('.');
        parts.Should().HaveCount(3);

        string payloadJson = Encoding.UTF8.GetString(Base64UrlEncoder.DecodeBytes(parts[1]));
        payloadJson.Should().Contain("\"is_super_admin\":\"false\"");

        string tamperedPayloadJson = payloadJson.Replace("\"is_super_admin\":\"false\"", "\"is_super_admin\":\"true\"");
        string tamperedPayloadB64 = Base64UrlEncoder.Encode(Encoding.UTF8.GetBytes(tamperedPayloadJson));

        string tamperedToken = $"{parts[0]}.{tamperedPayloadB64}.{parts[2]}";

        var principal = ServiceA.GetPrincipalFromExpiredToken(tamperedToken);
        principal.Should().BeNull("tampered payload must fail signature verification");

        var handler = new JwtSecurityTokenHandler();
        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(MasterKeyA)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = false
        };

        Action act = () => handler.ValidateToken(tamperedToken, validationParameters, out _);
        act.Should().Throw<SecurityTokenInvalidSignatureException>();
    }

    [Fact]
    public void Jwt_TamperingSignature_FailsValidation_AndGetPrincipalReturnsNull()
    {
        var user = new SystemUser(77, "audit.user", "audit@vortex.mx", "Audit User", "hash", 1, isSuperAdmin: false);
        string genuineToken = ServiceA.GenerateAccessToken(user, 1, new[] { "AUDITOR" });

        string[] parts = genuineToken.Split('.');
        parts.Should().HaveCount(3);

        char[] sigChars = parts[2].ToCharArray();
        sigChars[0] = sigChars[0] == 'X' ? 'Y' : 'X';
        string tamperedSigToken = $"{parts[0]}.{parts[1]}.{new string(sigChars)}";

        ServiceA.GetPrincipalFromExpiredToken(tamperedSigToken).Should().BeNull();

        string truncatedSigToken = $"{parts[0]}.{parts[1]}.{parts[2][..10]}";
        ServiceA.GetPrincipalFromExpiredToken(truncatedSigToken).Should().BeNull();

        string strippedSigToken = $"{parts[0]}.{parts[1]}.";
        ServiceA.GetPrincipalFromExpiredToken(strippedSigToken).Should().BeNull();
    }

    [Fact]
    public void Jwt_AlgorithmSubstitutionAttack_SafelyRejected()
    {
        var user = new SystemUser(88, "none.attack", "attack@vortex.mx", "Attack User", "hash", 1, isSuperAdmin: false);
        string genuineToken = ServiceA.GenerateAccessToken(user, 1, new[] { "ATTACKER" });

        string[] parts = genuineToken.Split('.');

        string headerNoneJson = "{\"alg\":\"none\",\"typ\":\"JWT\"}";
        string headerNoneB64 = Base64UrlEncoder.Encode(Encoding.UTF8.GetBytes(headerNoneJson));
        string noneAlgToken = $"{headerNoneB64}.{parts[1]}.";

        ServiceA.GetPrincipalFromExpiredToken(noneAlgToken).Should().BeNull();

        string headerHs384Json = "{\"alg\":\"HS384\",\"typ\":\"JWT\"}";
        string headerHs384B64 = Base64UrlEncoder.Encode(Encoding.UTF8.GetBytes(headerHs384Json));
        string hs384AlgToken = $"{headerHs384B64}.{parts[1]}.{parts[2]}";

        ServiceA.GetPrincipalFromExpiredToken(hs384AlgToken).Should().BeNull();
    }

    [Fact]
    public void Jwt_DifferentKeys_RejectCrossSignatures()
    {
        var user = new SystemUser(12, "cross.key", "cross@vortex.mx", "Cross User", "hash", 1, isSuperAdmin: false);

        string tokenFromServiceA = ServiceA.GenerateAccessToken(user, 1, new[] { "ROLE_A" });

        var principalOnB = ServiceB.GetPrincipalFromExpiredToken(tokenFromServiceA);
        principalOnB.Should().BeNull("service with different key must reject foreign signatures");

        string tokenFromServiceB = ServiceB.GenerateAccessToken(user, 1, new[] { "ROLE_B" });

        var principalOnA = ServiceA.GetPrincipalFromExpiredToken(tokenFromServiceB);
        principalOnA.Should().BeNull("service with different key must reject foreign signatures");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("TooShortKeyUnder32Bytes!")]
    [InlineData("1234567890123456789012345678901")]
    public void Jwt_Constructor_WithInvalidOrShortKeys_ThrowsInvalidOperationException(string shortKey)
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            { "Jwt:SigningKey", shortKey }
        }).Build();

        Action act = () => new JwtTokenService(config);
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Jwt_Constructor_WithExact32BytesAnd64Bytes_Succeeds()
    {
        string key32Bytes = new('X', 32);
        string key64Bytes = new('Y', 64);

        var config32 = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            { "Jwt:SigningKey", key32Bytes }
        }).Build();

        var config64 = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            { "Jwt:SigningKey", key64Bytes }
        }).Build();

        var service32 = new JwtTokenService(config32);
        var service64 = new JwtTokenService(config64);

        service32.Should().NotBeNull();
        service64.Should().NotBeNull();
    }

    [Fact]
    public void Jwt_GetPrincipalFromExpiredToken_BehaviorWithActiveExpiredAndMalformedTokens()
    {
        var user = new SystemUser(999, "lifecycle.user", "life@vortex.mx", "Lifecycle", "hash", 4, isSuperAdmin: false);

        string activeToken = ServiceA.GenerateAccessToken(user, 4, new[] { "WORKSHOP_TECH" });
        var activePrincipal = ServiceA.GetPrincipalFromExpiredToken(activeToken);
        activePrincipal.Should().NotBeNull();
        activePrincipal!.FindFirst(ClaimTypes.NameIdentifier)?.Value.Should().Be("999");
        activePrincipal.FindFirst("company_id")?.Value.Should().Be("4");

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(MasterKeyA));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, "999"),
                new Claim(ClaimTypes.NameIdentifier, "999"),
                new Claim(ClaimTypes.Name, "lifecycle.user"),
                new Claim("company_id", "4")
            }),
            NotBefore = DateTime.UtcNow.AddMinutes(-60),
            Expires = DateTime.UtcNow.AddMinutes(-45),
            SigningCredentials = credentials
        };
        var handler = new JwtSecurityTokenHandler();
        var expiredToken = handler.CreateJwtSecurityToken(tokenDescriptor);
        string expiredTokenString = handler.WriteToken(expiredToken);

        var expiredPrincipal = ServiceA.GetPrincipalFromExpiredToken(expiredTokenString);
        expiredPrincipal.Should().NotBeNull("valid expired token must yield claims principal during refresh");
        expiredPrincipal!.FindFirst(ClaimTypes.NameIdentifier)?.Value.Should().Be("999");

        ServiceA.GetPrincipalFromExpiredToken(null!).Should().BeNull();
        ServiceA.GetPrincipalFromExpiredToken("").Should().BeNull();
        ServiceA.GetPrincipalFromExpiredToken("   ").Should().BeNull();
        ServiceA.GetPrincipalFromExpiredToken("this.is.not.a.jwt").Should().BeNull();
        ServiceA.GetPrincipalFromExpiredToken("totallyMalformedGarbage").Should().BeNull();
    }
}
