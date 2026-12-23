using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Vortex.Application.Features.Identity.Interfaces;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Identity;

/// <summary>
/// Enterprise JWT token issuance service adhering to HMAC-SHA256, 15-minute access token lifespan,
/// and cryptographically random 64-byte rotating refresh tokens.
/// </summary>
public class JwtTokenService : ITokenService
{
    public const int AccessTokenLifetimeMinutes = 15;
    public const int RefreshTokenSizeBytes = 64;

    private readonly byte[] _signingKeyBytes;
    private readonly bool _validateIssuer;
    private readonly string? _validIssuer;
    private readonly bool _validateAudience;
    private readonly string? _validAudience;

    public JwtTokenService(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        string? signingKey = configuration["Jwt:SigningKey"];
        if (string.IsNullOrWhiteSpace(signingKey))
        {
            throw new InvalidOperationException("Jwt:SigningKey is required in configuration or environment.");
        }

        byte[] keyBytes = Encoding.UTF8.GetBytes(signingKey);
        if (keyBytes.Length < 32)
        {
            throw new InvalidOperationException("Jwt:SigningKey must be at least 256 bits (32 bytes) long.");
        }

        _signingKeyBytes = keyBytes;
        _validateIssuer = bool.TryParse(configuration["Jwt:ValidateIssuer"], out bool vi) && vi;
        _validIssuer = string.IsNullOrWhiteSpace(configuration["Jwt:ValidIssuer"]) ? null : configuration["Jwt:ValidIssuer"]!.Trim();
        _validateAudience = bool.TryParse(configuration["Jwt:ValidateAudience"], out bool va) && va;
        _validAudience = string.IsNullOrWhiteSpace(configuration["Jwt:ValidAudience"]) ? null : configuration["Jwt:ValidAudience"]!.Trim();
    }

    public string GenerateAccessToken(SystemUser user, int companyId, IEnumerable<string> roles)
    {
        ArgumentNullException.ThrowIfNull(user, nameof(user));

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, user.Username),
            new(ClaimTypes.Name, user.Username),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new("company_id", companyId.ToString()),
            new("is_super_admin", user.IsSuperAdmin ? "true" : "false"),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        foreach (var role in roles)
        {
            if (!string.IsNullOrWhiteSpace(role))
            {
                claims.Add(new Claim("role", role));
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
        }

        var securityKey = new SymmetricSecurityKey(_signingKeyBytes);
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _validIssuer,
            Audience = _validAudience,
            NotBefore = DateTime.UtcNow,
            Expires = DateTime.UtcNow.AddMinutes(AccessTokenLifetimeMinutes),
            SigningCredentials = credentials
        };

        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateToken(tokenDescriptor);
        return handler.WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        byte[] randomBytes = RandomNumberGenerator.GetBytes(RefreshTokenSizeBytes);
        return Convert.ToBase64String(randomBytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');
    }

    public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return null;
        }

        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = _validateAudience,
            ValidAudience = _validAudience,
            ValidateIssuer = _validateIssuer,
            ValidIssuer = _validIssuer,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(_signingKeyBytes),
            ValidateLifetime = false // Needed when validating token during refresh
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        try
        {
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);
            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                return null;
            }

            return principal;
        }
        catch (Exception)
        {
            return null;
        }
    }
}
