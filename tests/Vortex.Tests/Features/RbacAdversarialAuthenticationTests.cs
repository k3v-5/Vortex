using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Identity;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class RbacAdversarialAuthenticationTests : RbacAdversarialTestBase
{
    public RbacAdversarialAuthenticationTests(Vortex.Tests.ApiWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task AuthService_BruteForceLockout_Exactly5FailedAttemptsTriggers15MinuteLockout_And6thAttemptWithCorrectPasswordIsLockedOut()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        const string correctPassword = "AdversarialCorrectPass2026!";
        const string wrongPassword = "WrongPasswordAttempt!";
        string passwordHash = _passwordHasher.HashPassword(correctPassword);

        var user = new SystemUser(100, "adversarial.target", "target@vortex.mx", "Target User", passwordHash, 3, isSuperAdmin: false)
        {
            FailedLoginCount = 0,
            LockoutEndUtc = null
        };
        context.SystemUsers.Add(user);
        context.Companies.Add(new Company(3, "Company 3", "Company 3", "COM123456789"));
        context.UserCompanyAccesses.Add(new UserCompanyAccess(1, 100, 3, isActive: true));
        await context.SaveChangesAsync();

        var authService = new AuthService(context, _passwordHasher, _tokenService, _policyProviderMock.Object, _loggerMock.Object);

        // Act - Attempt 1 to 4: Failures increment count without locking
        for (int i = 1; i <= 4; i++)
        {
            var failResult = await authService.LoginAsync(new LoginRequestDto
            {
                Username = "adversarial.target",
                Password = wrongPassword,
                CompanyId = 3
            }, "192.168.1.50");

            failResult.IsFailure.Should().BeTrue();
            failResult.ErrorCode.Should().Be("AUTH_INVALID_CREDENTIALS");

            var checkUser = await context.SystemUsers.FindAsync(100);
            checkUser!.FailedLoginCount.Should().Be(i, $"after attempt {i}, failed count must be exactly {i}");
            checkUser.IsLockedOut.Should().BeFalse($"account must not be locked out at attempt {i}");
            checkUser.LockoutEndUtc.Should().BeNull();
        }

        // Attempt 5: Exactly 5th failed attempt must trigger 15-minute lockout
        DateTime before5thAttempt = DateTime.UtcNow;
        var fifthResult = await authService.LoginAsync(new LoginRequestDto
        {
            Username = "adversarial.target",
            Password = wrongPassword,
            CompanyId = 3
        }, "192.168.1.50");

        fifthResult.IsFailure.Should().BeTrue();
        fifthResult.ErrorCode.Should().Be("AUTH_INVALID_CREDENTIALS");

        var lockedUser = await context.SystemUsers.FindAsync(100);
        lockedUser!.FailedLoginCount.Should().Be(5);
        lockedUser.IsLockedOut.Should().BeTrue("5 failed attempts must set IsLockedOut to true");
        lockedUser.LockoutEndUtc.Should().NotBeNull();
        lockedUser.LockoutEndUtc.Should().BeAfter(before5thAttempt.AddMinutes(14));
        lockedUser.LockoutEndUtc.Should().BeBefore(DateTime.UtcNow.AddMinutes(16));

        // Verify audit log recorded for ACCOUNT_LOCKED
        var lockoutAudit = await context.SecurityAuditLogs
            .FirstOrDefaultAsync(l => l.UserId == 100 && l.Action == "ACCOUNT_LOCKED");
        lockoutAudit.Should().NotBeNull();
        lockoutAudit!.StatusCode.Should().Be(423);

        // Attempt 6: User now provides the CORRECT PASSWORD, but is locked out
        var sixthResult = await authService.LoginAsync(new LoginRequestDto
        {
            Username = "adversarial.target",
            Password = correctPassword,
            CompanyId = 3
        }, "192.168.1.50");

        sixthResult.IsFailure.Should().BeTrue("6th attempt must be rejected even with the correct password due to active lockout");
        sixthResult.ErrorCode.Should().Be("AUTH_ACCOUNT_LOCKED");
        sixthResult.Error.Should().Contain("locked out");

        var stillLockedUser = await context.SystemUsers.FindAsync(100);
        stillLockedUser!.FailedLoginCount.Should().Be(5);
        stillLockedUser.IsLockedOut.Should().BeTrue();
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public async Task AuthService_ResetOnSuccess_FailedAttemptsLessThan5_ResetToZeroOnSuccessfulLogin(int priorFailures)
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        const string correctPassword = "ValidPassword2026!";
        string passwordHash = _passwordHasher.HashPassword(correctPassword);

        var user = new SystemUser(200 + priorFailures, $"user.reset.{priorFailures}", "reset@vortex.mx", "Reset User", passwordHash, 3, isSuperAdmin: false)
        {
            FailedLoginCount = 0
        };
        context.SystemUsers.Add(user);
        context.Companies.Add(new Company(3, "Company 3", "Company 3", "COM123456789"));
        context.UserCompanyAccesses.Add(new UserCompanyAccess(priorFailures, 200 + priorFailures, 3, isActive: true));
        await context.SaveChangesAsync();

        var authService = new AuthService(context, _passwordHasher, _tokenService, _policyProviderMock.Object, _loggerMock.Object);

        // Simulate N failed attempts
        for (int i = 0; i < priorFailures; i++)
        {
            await authService.LoginAsync(new LoginRequestDto
            {
                Username = $"user.reset.{priorFailures}",
                Password = "BadPassword!",
                CompanyId = 3
            }, "127.0.0.1");
        }

        var userBeforeSuccess = await context.SystemUsers.FindAsync(200 + priorFailures);
        userBeforeSuccess!.FailedLoginCount.Should().Be(priorFailures);

        // Act: Successful login with correct password
        DateTime beforeSuccess = DateTime.UtcNow;
        var successResult = await authService.LoginAsync(new LoginRequestDto
        {
            Username = $"user.reset.{priorFailures}",
            Password = correctPassword,
            CompanyId = 3
        }, "127.0.0.1");

        // Assert
        successResult.IsSuccess.Should().BeTrue();
        successResult.Value.AccessToken.Should().NotBeNullOrWhiteSpace();
        successResult.Value.RefreshToken.Should().NotBeNullOrWhiteSpace();

        var userAfterSuccess = await context.SystemUsers.FindAsync(200 + priorFailures);
        userAfterSuccess!.FailedLoginCount.Should().Be(0, "failed attempts must be reset to 0 after successful login");
        userAfterSuccess.LockoutEndUtc.Should().BeNull();
        userAfterSuccess.LastLoginAtUtc.Should().NotBeNull();
        userAfterSuccess.LastLoginAtUtc.Should().BeOnOrAfter(beforeSuccess);
    }

    [Fact]
    public async Task AuthService_RefreshTokenRotation_InvalidatesOldToken_AndIssuesNewActiveToken()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var user = new SystemUser(400, "rotation.user", "rot@vortex.mx", "Rotation User", "dummyhash", 3, isSuperAdmin: false);
        context.SystemUsers.Add(user);

        string originalToken = _tokenService.GenerateRefreshToken();
        var originalRecord = new UserRefreshToken(1, 400, originalToken, DateTime.UtcNow.AddDays(7), "192.168.1.10");
        context.UserRefreshTokens.Add(originalRecord);
        await context.SaveChangesAsync();

        var authService = new AuthService(context, _passwordHasher, _tokenService, _policyProviderMock.Object, _loggerMock.Object);

        // Act: Rotate token
        var rotateResult = await authService.RefreshTokenAsync(new RefreshTokenRequestDto
        {
            RefreshToken = originalToken
        }, "192.168.1.20");

        // Assert
        rotateResult.IsSuccess.Should().BeTrue();
        rotateResult.Value.RefreshToken.Should().NotBe(originalToken);
        rotateResult.Value.AccessToken.Should().NotBeNullOrWhiteSpace();

        // Verify old token is marked revoked and points to the replacement
        var oldInDb = await context.UserRefreshTokens.FirstOrDefaultAsync(rt => rt.Token == originalToken);
        oldInDb!.IsRevoked.Should().BeTrue();
        oldInDb.RevokedAtUtc.Should().NotBeNull();
        oldInDb.RevokedByIp.Should().Be("192.168.1.20");
        oldInDb.ReplacedByToken.Should().Be(rotateResult.Value.RefreshToken);

        // Verify new token exists and is active
        var newInDb = await context.UserRefreshTokens.FirstOrDefaultAsync(rt => rt.Token == rotateResult.Value.RefreshToken);
        newInDb.Should().NotBeNull();
        newInDb!.IsRevoked.Should().BeFalse();
        newInDb.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task AuthService_AntiReplayBreachDetection_ReplayingRevokedToken_RevokesAllUserSessionsAndLogsAttack()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var user = new SystemUser(500, "victim.user", "victim@vortex.mx", "Victim User", "dummyhash", 3, isSuperAdmin: false);
        context.SystemUsers.Add(user);

        // Already revoked/stolen token
        string stolenRevokedToken = "stolen_compromised_token_xyz";
        var revokedRecord = new UserRefreshToken(10, 500, stolenRevokedToken, DateTime.UtcNow.AddDays(7), "10.0.0.1")
        {
            IsRevoked = true,
            RevokedAtUtc = DateTime.UtcNow.AddMinutes(-30),
            RevokedByIp = "10.0.0.1"
        };
        context.UserRefreshTokens.Add(revokedRecord);

        // Legitimate concurrent active sessions for the same user
        string activeSessionToken1 = "legitimate_active_session_1";
        string activeSessionToken2 = "legitimate_active_session_2";
        string activeSessionToken3 = "legitimate_active_session_3";

        context.UserRefreshTokens.Add(new UserRefreshToken(11, 500, activeSessionToken1, DateTime.UtcNow.AddDays(7), "10.0.0.2"));
        context.UserRefreshTokens.Add(new UserRefreshToken(12, 500, activeSessionToken2, DateTime.UtcNow.AddDays(7), "10.0.0.3"));
        context.UserRefreshTokens.Add(new UserRefreshToken(13, 500, activeSessionToken3, DateTime.UtcNow.AddDays(7), "10.0.0.4"));

        // Another innocent user's active session (must NOT be touched!)
        var otherUser = new SystemUser(501, "other.user", "other@vortex.mx", "Other User", "dummyhash", 3, isSuperAdmin: false);
        context.SystemUsers.Add(otherUser);
        string otherUserActiveToken = "other_user_active_token";
        context.UserRefreshTokens.Add(new UserRefreshToken(14, 501, otherUserActiveToken, DateTime.UtcNow.AddDays(7), "10.0.0.5"));

        await context.SaveChangesAsync();

        var authService = new AuthService(context, _passwordHasher, _tokenService, _policyProviderMock.Object, _loggerMock.Object);

        // Act: Attacker replays the revoked token
        var replayResult = await authService.RefreshTokenAsync(new RefreshTokenRequestDto
        {
            RefreshToken = stolenRevokedToken
        }, "198.51.100.99");

        // Assert: Request is immediately rejected
        replayResult.IsFailure.Should().BeTrue();
        replayResult.ErrorCode.Should().Be("AUTH_TOKEN_REVOKED");
        replayResult.Error.Should().Contain("All active sessions terminated");

        // Verify Anti-Replay Breach Mitigation: ALL sessions belonging to user 500 must now be revoked
        var user500Tokens = await context.UserRefreshTokens.Where(rt => rt.UserId == 500).ToListAsync();
        user500Tokens.Should().HaveCount(4);
        user500Tokens.Should().OnlyContain(rt => rt.IsRevoked, "every single token for user 500 must be revoked upon breach detection");
        user500Tokens.Where(rt => rt.Token != stolenRevokedToken).Should().OnlyContain(rt => rt.RevokedByIp == "198.51.100.99");

        // Verify innocent user 501's session was unaffected
        var otherUserTokenInDb = await context.UserRefreshTokens.FirstOrDefaultAsync(rt => rt.Token == otherUserActiveToken);
        otherUserTokenInDb!.IsRevoked.Should().BeFalse("other user's sessions must not be impacted");

        // Verify security audit log recorded TOKEN_REPLAY_ATTACK with status 403
        var audit = await context.SecurityAuditLogs
            .FirstOrDefaultAsync(l => l.UserId == 500 && l.Action == "TOKEN_REPLAY_ATTACK");
        audit.Should().NotBeNull();
        audit!.StatusCode.Should().Be(403);
        audit.IpAddress.Should().Be("198.51.100.99");
    }

    [Fact]
    public async Task AuthService_RefreshToken_ExpiredToken_ReturnsAuthTokenExpired()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var user = new SystemUser(600, "expired.user", "exp@vortex.mx", "Expired User", "hash", 3);
        context.SystemUsers.Add(user);

        string expiredToken = "expired_refresh_token_123";
        var expiredRecord = new UserRefreshToken(1, 600, expiredToken, DateTime.UtcNow.AddMinutes(-5), "127.0.0.1");
        context.UserRefreshTokens.Add(expiredRecord);
        await context.SaveChangesAsync();

        var authService = new AuthService(context, _passwordHasher, _tokenService, _policyProviderMock.Object, _loggerMock.Object);

        // Act
        var result = await authService.RefreshTokenAsync(new RefreshTokenRequestDto { RefreshToken = expiredToken }, "127.0.0.1");

        // Assert
        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("AUTH_TOKEN_EXPIRED");
    }

    [Fact]
    public async Task AuthService_RefreshToken_InvalidToken_ReturnsAuthInvalidRefreshToken()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var authService = new AuthService(context, _passwordHasher, _tokenService, _policyProviderMock.Object, _loggerMock.Object);

        // Act
        var result = await authService.RefreshTokenAsync(new RefreshTokenRequestDto { RefreshToken = "non_existent_token_garbage" }, "127.0.0.1");

        // Assert
        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("AUTH_INVALID_REFRESH_TOKEN");
    }
}
