using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Identity;
using Xunit;

namespace Vortex.Tests.Auth;

public class AuthAdversarialChallengerServiceTests : AuthAdversarialChallengerTestBase
{
    [Fact]
    public async Task AuthService_AccountLockout_After5ConsecutiveFailures_BlocksLoginEvenWithCorrectPassword()
    {
        using var context = CreateInMemoryDbContext();
        string password = "CorrectPassword2026!";
        string hash = Hasher.HashPassword(password);
        var user = new SystemUser(300, "lockout.target", "lock@vortex.mx", "Lockout Target", hash, 1, isSuperAdmin: false);
        context.SystemUsers.Add(user);
        await context.SaveChangesAsync();

        var authService = new AuthService(
            context,
            Hasher,
            ServiceA,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<ILogger<AuthService>>());

        for (int i = 1; i <= 5; i++)
        {
            var failResult = await authService.LoginAsync(new LoginRequestDto
            {
                Username = "lockout.target",
                Password = "WrongPassword!",
                CompanyId = 1
            }, "192.168.1.100");

            failResult.IsFailure.Should().BeTrue();
            failResult.ErrorCode.Should().Be("AUTH_INVALID_CREDENTIALS");
        }

        var lockedUser = await context.SystemUsers.FindAsync(300);
        lockedUser!.IsLockedOut.Should().BeTrue();
        lockedUser.LockoutEndUtc.Should().NotBeNull();
        lockedUser.LockoutEndUtc.Should().BeAfter(DateTime.UtcNow);

        var lockedAttempt = await authService.LoginAsync(new LoginRequestDto
        {
            Username = "lockout.target",
            Password = password,
            CompanyId = 1
        }, "192.168.1.100");

        lockedAttempt.IsFailure.Should().BeTrue();
        lockedAttempt.ErrorCode.Should().Be("AUTH_ACCOUNT_LOCKED");
    }

    [Fact]
    public async Task AuthService_AntiReplay_RevokingReplayedToken_TerminatesAllActiveSessions()
    {
        using var context = CreateInMemoryDbContext();
        string password = "StrongPassword2026!";
        string hash = Hasher.HashPassword(password);
        var user = new SystemUser(400, "anti.replay", "replay@vortex.mx", "Anti Replay", hash, 1, isSuperAdmin: false);
        context.SystemUsers.Add(user);
        context.UserCompanyAccesses.Add(new UserCompanyAccess(0, 400, 1, isActive: true));
        await context.SaveChangesAsync();

        var authService = new AuthService(
            context,
            Hasher,
            ServiceA,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<ILogger<AuthService>>());

        var login1 = await authService.LoginAsync(new LoginRequestDto
        {
            Username = "anti.replay",
            Password = password,
            CompanyId = 1
        }, "10.0.0.1");
        login1.IsSuccess.Should().BeTrue();
        string refreshToken1 = login1.Value.RefreshToken;

        var login2 = await authService.LoginAsync(new LoginRequestDto
        {
            Username = "anti.replay",
            Password = password,
            CompanyId = 1
        }, "10.0.0.2");
        login2.IsSuccess.Should().BeTrue();
        string refreshToken2 = login2.Value.RefreshToken;

        var refreshResult = await authService.RefreshTokenAsync(new RefreshTokenRequestDto
        {
            RefreshToken = refreshToken1
        }, "10.0.0.1");
        refreshResult.IsSuccess.Should().BeTrue();
        string refreshToken3 = refreshResult.Value.RefreshToken;

        var tokenRecord1 = await context.UserRefreshTokens.FirstAsync(r => r.Token == refreshToken1);
        tokenRecord1.IsRevoked.Should().BeTrue();

        var tokenRecord2 = await context.UserRefreshTokens.FirstAsync(r => r.Token == refreshToken2);
        tokenRecord2.IsActive.Should().BeTrue();

        var tokenRecord3 = await context.UserRefreshTokens.FirstAsync(r => r.Token == refreshToken3);
        tokenRecord3.IsActive.Should().BeTrue();

        var replayAttackResult = await authService.RefreshTokenAsync(new RefreshTokenRequestDto
        {
            RefreshToken = refreshToken1
        }, "192.168.66.66");

        replayAttackResult.IsFailure.Should().BeTrue();
        replayAttackResult.ErrorCode.Should().Be("AUTH_TOKEN_REVOKED");

        var allTokens = await context.UserRefreshTokens.Where(r => r.UserId == 400).ToListAsync();
        allTokens.Should().OnlyContain(r => r.IsRevoked);

        var audit = await context.SecurityAuditLogs.FirstOrDefaultAsync(l => l.Action == "TOKEN_REPLAY_ATTACK");
        audit.Should().NotBeNull();
        audit!.StatusCode.Should().Be(403);
        audit.UserId.Should().Be(400);
    }

    [Fact]
    public async Task AuthService_CompanyAccessSpoofing_RejectedForNonSuperAdmin()
    {
        using var context = CreateInMemoryDbContext();
        string password = "SecretPassword123!";
        string hash = Hasher.HashPassword(password);
        var user = new SystemUser(500, "restricted.user", "restricted@vortex.mx", "Restricted", hash, defaultCompanyId: 1, isSuperAdmin: false);
        context.SystemUsers.Add(user);

        context.UserCompanyAccesses.Add(new UserCompanyAccess(0, 500, 1, isActive: true));
        await context.SaveChangesAsync();

        var authService = new AuthService(
            context,
            Hasher,
            ServiceA,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<ILogger<AuthService>>());

        var unauthorizedLogin = await authService.LoginAsync(new LoginRequestDto
        {
            Username = "restricted.user",
            Password = password,
            CompanyId = 99
        }, "10.0.0.1");

        unauthorizedLogin.IsFailure.Should().BeTrue();
        unauthorizedLogin.ErrorCode.Should().Be("AUTH_COMPANY_ACCESS_DENIED");

        var audit = await context.SecurityAuditLogs.FirstOrDefaultAsync(l => l.Action == "COMPANY_ACCESS_DENIED");
        audit.Should().NotBeNull();
        audit!.StatusCode.Should().Be(403);
    }
}
