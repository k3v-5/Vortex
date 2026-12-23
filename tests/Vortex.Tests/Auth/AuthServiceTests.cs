using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Identity;
using Xunit;

namespace Vortex.Tests.Auth;

public class AuthServiceTests
{
    private const string JwtKey = "VortexSecureEnterpriseJwtSigningKey2026_Minimum256BitsLongSecretKey!";
    private readonly Pbkdf2PasswordHasher _passwordHasher;
    private readonly JwtTokenService _tokenService;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly Mock<ILogger<AuthService>> _loggerMock;

    public AuthServiceTests()
    {
        _passwordHasher = new Pbkdf2PasswordHasher();
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            { "Jwt:SigningKey", JwtKey }
        }).Build();
        _tokenService = new JwtTokenService(config);
        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _loggerMock = new Mock<ILogger<AuthService>>();
    }

    private VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new VortexDbContext(options);
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsSuccessAndAuthTokens()
    {
        using var context = CreateInMemoryDbContext();
        string password = "StrongPassword2026!";
        string hash = _passwordHasher.HashPassword(password);
        var user = new SystemUser(1, "valid.user", "valid@vortex.mx", "Valid User", hash, 3, isSuperAdmin: true);
        context.SystemUsers.Add(user);
        await context.SaveChangesAsync();

        var authService = new AuthService(context, _passwordHasher, _tokenService, _policyProviderMock.Object, _loggerMock.Object);

        var request = new LoginRequestDto
        {
            Username = "valid.user",
            Password = password,
            CompanyId = 3
        };

        var result = await authService.LoginAsync(request, "127.0.0.1");

        result.IsSuccess.Should().BeTrue();
        result.Value.AccessToken.Should().NotBeNullOrWhiteSpace();
        result.Value.RefreshToken.Should().NotBeNullOrWhiteSpace();
        result.Value.ExpiresIn.Should().Be(900);
        result.Value.User.Username.Should().Be("valid.user");

        var updatedUser = await context.SystemUsers.FindAsync(1);
        updatedUser!.FailedLoginCount.Should().Be(0);
        updatedUser.LastLoginAtUtc.Should().NotBeNull();

        var auditLog = await context.SecurityAuditLogs.FirstOrDefaultAsync(l => l.Action == "LOGIN_SUCCESS");
        auditLog.Should().NotBeNull();
        auditLog!.StatusCode.Should().Be(200);

        var refreshToken = await context.UserRefreshTokens.FirstOrDefaultAsync(rt => rt.Token == result.Value.RefreshToken);
        refreshToken.Should().NotBeNull();
        refreshToken!.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task LoginAsync_WithInvalidPassword_IncrementsFailedCount()
    {
        using var context = CreateInMemoryDbContext();
        string hash = _passwordHasher.HashPassword("CorrectPassword2026!");
        var user = new SystemUser(2, "user.fail", "fail@vortex.mx", "User Fail", hash, 3, isSuperAdmin: false);
        context.SystemUsers.Add(user);
        await context.SaveChangesAsync();

        var authService = new AuthService(context, _passwordHasher, _tokenService, _policyProviderMock.Object, _loggerMock.Object);

        var request = new LoginRequestDto
        {
            Username = "user.fail",
            Password = "WrongPassword!",
            CompanyId = 3
        };

        var result = await authService.LoginAsync(request, "127.0.0.1");

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("AUTH_INVALID_CREDENTIALS");

        var updatedUser = await context.SystemUsers.FindAsync(2);
        updatedUser!.FailedLoginCount.Should().Be(1);
        updatedUser.IsLockedOut.Should().BeFalse();
    }

    [Fact]
    public async Task LoginAsync_With5FailedAttempts_LocksAccountFor15Minutes()
    {
        using var context = CreateInMemoryDbContext();
        string hash = _passwordHasher.HashPassword("CorrectPassword2026!");
        var user = new SystemUser(3, "lockout.user", "lock@vortex.mx", "Lock User", hash, 3, isSuperAdmin: false)
        {
            FailedLoginCount = 4
        };
        context.SystemUsers.Add(user);
        await context.SaveChangesAsync();

        var authService = new AuthService(context, _passwordHasher, _tokenService, _policyProviderMock.Object, _loggerMock.Object);

        var request = new LoginRequestDto
        {
            Username = "lockout.user",
            Password = "WrongPassword5thTime!",
            CompanyId = 3
        };

        var result = await authService.LoginAsync(request, "127.0.0.1");

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("AUTH_INVALID_CREDENTIALS");

        var updatedUser = await context.SystemUsers.FindAsync(3);
        updatedUser!.FailedLoginCount.Should().Be(5);
        updatedUser.IsLockedOut.Should().BeTrue();
        updatedUser.LockoutEndUtc.Should().BeAfter(DateTime.UtcNow.AddMinutes(14));

        var lockoutAudit = await context.SecurityAuditLogs.FirstOrDefaultAsync(l => l.Action == "ACCOUNT_LOCKED");
        lockoutAudit.Should().NotBeNull();
        lockoutAudit!.StatusCode.Should().Be(423);

        // Immediate subsequent attempt should return AUTH_ACCOUNT_LOCKED
        var subsequentResult = await authService.LoginAsync(request, "127.0.0.1");
        subsequentResult.IsFailure.Should().BeTrue();
        subsequentResult.ErrorCode.Should().Be("AUTH_ACCOUNT_LOCKED");
        subsequentResult.Error.Should().Contain("locked out");
    }

    [Fact]
    public async Task RefreshTokenAsync_WithValidToken_RotatesTokenAndRevokesOld()
    {
        using var context = CreateInMemoryDbContext();
        var user = new SystemUser(10, "refresh.user", "ref@vortex.mx", "Refresh User", "hash", 3, isSuperAdmin: false);
        context.SystemUsers.Add(user);

        string oldToken = _tokenService.GenerateRefreshToken();
        var tokenRecord = new UserRefreshToken(1, 10, oldToken, DateTime.UtcNow.AddDays(7), "127.0.0.1");
        context.UserRefreshTokens.Add(tokenRecord);
        await context.SaveChangesAsync();

        var authService = new AuthService(context, _passwordHasher, _tokenService, _policyProviderMock.Object, _loggerMock.Object);

        var request = new RefreshTokenRequestDto { RefreshToken = oldToken };
        var result = await authService.RefreshTokenAsync(request, "127.0.0.1");

        result.IsSuccess.Should().BeTrue();
        result.Value.AccessToken.Should().NotBeNullOrWhiteSpace();
        result.Value.RefreshToken.Should().NotBe(oldToken);

        var oldRecord = await context.UserRefreshTokens.FirstOrDefaultAsync(rt => rt.Token == oldToken);
        oldRecord!.IsRevoked.Should().BeTrue();
        oldRecord.ReplacedByToken.Should().Be(result.Value.RefreshToken);

        var newRecord = await context.UserRefreshTokens.FirstOrDefaultAsync(rt => rt.Token == result.Value.RefreshToken);
        newRecord.Should().NotBeNull();
        newRecord!.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task RefreshTokenAsync_WhenRevokedTokenReplayed_RevokesAllUserSessions()
    {
        using var context = CreateInMemoryDbContext();
        var user = new SystemUser(20, "hacked.user", "hacked@vortex.mx", "Hacked User", "hash", 3, isSuperAdmin: false);
        context.SystemUsers.Add(user);

        // Already revoked token
        string compromisedToken = "revoked_stolen_token";
        var revokedTokenRecord = new UserRefreshToken(1, 20, compromisedToken, DateTime.UtcNow.AddDays(7), "127.0.0.1")
        {
            IsRevoked = true,
            RevokedAtUtc = DateTime.UtcNow.AddHours(-1)
        };
        context.UserRefreshTokens.Add(revokedTokenRecord);

        // Active sibling tokens for same user
        string activeToken1 = "legitimate_active_session_1";
        string activeToken2 = "legitimate_active_session_2";
        context.UserRefreshTokens.Add(new UserRefreshToken(2, 20, activeToken1, DateTime.UtcNow.AddDays(7), "127.0.0.1"));
        context.UserRefreshTokens.Add(new UserRefreshToken(3, 20, activeToken2, DateTime.UtcNow.AddDays(7), "127.0.0.1"));
        await context.SaveChangesAsync();

        var authService = new AuthService(context, _passwordHasher, _tokenService, _policyProviderMock.Object, _loggerMock.Object);

        var request = new RefreshTokenRequestDto { RefreshToken = compromisedToken };
        var result = await authService.RefreshTokenAsync(request, "attacker_ip");

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("AUTH_TOKEN_REVOKED");

        // Verify breach mitigation: ALL active tokens for user 20 must now be revoked!
        var remainingActive = await context.UserRefreshTokens
            .Where(rt => rt.UserId == 20 && !rt.IsRevoked)
            .ToListAsync();
        remainingActive.Should().BeEmpty();

        var replayAudit = await context.SecurityAuditLogs.FirstOrDefaultAsync(l => l.Action == "TOKEN_REPLAY_ATTACK");
        replayAudit.Should().NotBeNull();
        replayAudit!.StatusCode.Should().Be(403);
    }

    [Fact]
    public async Task LogoutAsync_RevokesActiveRefreshToken()
    {
        using var context = CreateInMemoryDbContext();
        string token = "token_to_logout";
        var tokenRecord = new UserRefreshToken(1, 30, token, DateTime.UtcNow.AddDays(7), "127.0.0.1");
        context.UserRefreshTokens.Add(tokenRecord);
        await context.SaveChangesAsync();

        var authService = new AuthService(context, _passwordHasher, _tokenService, _policyProviderMock.Object, _loggerMock.Object);

        var result = await authService.LogoutAsync(token, "127.0.0.1");

        result.IsSuccess.Should().BeTrue();
        var record = await context.UserRefreshTokens.FirstOrDefaultAsync(rt => rt.Token == token);
        record!.IsRevoked.Should().BeTrue();
        record.RevokedAtUtc.Should().NotBeNull();
    }
}
