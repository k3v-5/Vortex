using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Features.Identity.Interfaces;
using Vortex.Application.Features.Identity.Validators;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Identity;

/// <summary>
/// Domain authentication service implementing credential verification, account lockout protection,
/// rotating refresh token session management, and anti-replay mitigation.
/// </summary>
public partial class AuthService : IAuthService
{
    private const int DefaultMaxFailedLoginAttempts = 5;
    private const int DefaultLockoutDurationMinutes = 15;
    private const int RefreshTokenLifetimeDays = 7;

    private readonly VortexDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        VortexDbContext context,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        ITenantPolicyProvider tenantPolicyProvider,
        ILogger<AuthService> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _tokenService = tokenService ?? throw new ArgumentNullException(nameof(tokenService));
        _tenantPolicyProvider = tenantPolicyProvider ?? throw new ArgumentNullException(nameof(tenantPolicyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<AuthTokenResponseDto>> LoginAsync(
        LoginRequestDto request,
        string ipAddress,
        CancellationToken ct = default)
    {
        var validator = new LoginRequestValidator();
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
        {
            var firstError = validationResult.Errors.First().ErrorMessage;
            return Result<AuthTokenResponseDto>.Failure(firstError, "VALIDATION_ERROR");
        }

        var user = await _context.SystemUsers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Username == request.Username && !u.IsDeleted, ct);

        if (user == null)
        {
            _context.SecurityAuditLogs.Add(new SecurityAuditLog(
                0, null, request.Username, request.CompanyId,
                "Identity.Login", "LOGIN_FAILED", 401, "POST", "/api/v1/auth/login",
                ipAddress, null, "User not found."));
            await _context.SaveChangesAsync(ct);

            return Result<AuthTokenResponseDto>.Failure("Invalid username or password.", "AUTH_INVALID_CREDENTIALS");
        }

        // Account Lockout check
        if (user.IsLockedOut)
        {
            _context.SecurityAuditLogs.Add(new SecurityAuditLog(
                0, user.Id, user.Username, request.CompanyId ?? user.DefaultCompanyId,
                "Identity.Login", "ACCOUNT_LOCKED", 423, "POST", "/api/v1/auth/login",
                ipAddress, null, $"Attempted login on locked account. Lockout ends at {user.LockoutEndUtc:o} UTC."));
            await _context.SaveChangesAsync(ct);

            return Result<AuthTokenResponseDto>.Failure(
                $"Account is locked out until {user.LockoutEndUtc:yyyy-MM-dd HH:mm:ss} UTC due to excessive failed attempts.",
                "AUTH_ACCOUNT_LOCKED");
        }

        // Password verification
        bool isPasswordValid = _passwordHasher.VerifyPassword(request.Password, user.PasswordHash);
        if (!isPasswordValid)
        {
            user.FailedLoginCount++;

            int maxAttempts = await GetConfiguredRuleIntAsync(
                user.DefaultCompanyId, "Security.MaxFailedLoginAttempts", DefaultMaxFailedLoginAttempts, ct);
            int lockoutMinutes = await GetConfiguredRuleIntAsync(
                user.DefaultCompanyId, "Security.LockoutDurationMinutes", DefaultLockoutDurationMinutes, ct);

            if (user.FailedLoginCount >= maxAttempts)
            {
                user.LockoutEndUtc = DateTime.UtcNow.AddMinutes(lockoutMinutes);
                _context.SecurityAuditLogs.Add(new SecurityAuditLog(
                    0, user.Id, user.Username, request.CompanyId ?? user.DefaultCompanyId,
                    "Identity.Login", "ACCOUNT_LOCKED", 423, "POST", "/api/v1/auth/login",
                    ipAddress, null, $"Account locked out after {user.FailedLoginCount} failed attempts until {user.LockoutEndUtc:o} UTC."));
            }
            else
            {
                _context.SecurityAuditLogs.Add(new SecurityAuditLog(
                    0, user.Id, user.Username, request.CompanyId ?? user.DefaultCompanyId,
                    "Identity.Login", "LOGIN_FAILED", 401, "POST", "/api/v1/auth/login",
                    ipAddress, null, $"Failed login attempt {user.FailedLoginCount}/{maxAttempts}."));
            }

            await _context.SaveChangesAsync(ct);
            return Result<AuthTokenResponseDto>.Failure("Invalid username or password.", "AUTH_INVALID_CREDENTIALS");
        }

        if (!user.IsActive)
        {
            _context.SecurityAuditLogs.Add(new SecurityAuditLog(
                0, user.Id, user.Username, request.CompanyId ?? user.DefaultCompanyId,
                "Identity.Login", "LOGIN_INACTIVE", 403, "POST", "/api/v1/auth/login",
                ipAddress, null, "User account is inactive."));
            await _context.SaveChangesAsync(ct);

            return Result<AuthTokenResponseDto>.Failure("User account is inactive.", "AUTH_ACCOUNT_INACTIVE");
        }

        // Company access resolution & validation
        int targetCompanyId = request.CompanyId ?? user.DefaultCompanyId;
        if (!user.IsSuperAdmin)
        {
            bool hasAccess = await _context.UserCompanyAccesses
                .IgnoreQueryFilters()
                .AnyAsync(uca => uca.UserId == user.Id && uca.CompanyId == targetCompanyId && uca.IsActive && !uca.IsDeleted, ct);

            if (!hasAccess)
            {
                _context.SecurityAuditLogs.Add(new SecurityAuditLog(
                    0, user.Id, user.Username, targetCompanyId,
                    "Identity.Login", "COMPANY_ACCESS_DENIED", 403, "POST", "/api/v1/auth/login",
                    ipAddress, null, $"User does not have access to company {targetCompanyId}."));
                await _context.SaveChangesAsync(ct);

                return Result<AuthTokenResponseDto>.Failure("User does not have access to the requested company.", "AUTH_COMPANY_ACCESS_DENIED");
            }
        }

        // Reset failed login count and lockout on successful login
        user.FailedLoginCount = 0;
        user.LockoutEndUtc = null;
        user.LastLoginAtUtc = DateTime.UtcNow;

        // Fetch user roles for target company
        var roleAssignments = await _context.UserRoleAssignments
            .IgnoreQueryFilters()
            .Where(ura => ura.UserId == user.Id && (ura.CompanyId == null || ura.CompanyId == targetCompanyId) && !ura.IsDeleted)
            .ToListAsync(ct);

        var roleIds = roleAssignments.Select(ra => ra.RoleId).Distinct().ToList();
        var roles = await _context.SecurityRoles
            .IgnoreQueryFilters()
            .Where(r => roleIds.Contains(r.Id) && r.IsActive && !r.IsDeleted)
            .Select(r => r.Code)
            .ToListAsync(ct);

        if (user.IsSuperAdmin && !roles.Contains("SUPER_ADMIN", StringComparer.OrdinalIgnoreCase))
        {
            roles.Add("SUPER_ADMIN");
        }

        // Token generation & persistence
        string accessToken = _tokenService.GenerateAccessToken(user, targetCompanyId, roles);
        string refreshToken = _tokenService.GenerateRefreshToken();

        var tokenRecord = new UserRefreshToken(0, user.Id, refreshToken, DateTime.UtcNow.AddDays(RefreshTokenLifetimeDays), ipAddress);
        _context.UserRefreshTokens.Add(tokenRecord);

        _context.SecurityAuditLogs.Add(new SecurityAuditLog(
            0, user.Id, user.Username, targetCompanyId,
            "Identity.Login", "LOGIN_SUCCESS", 200, "POST", "/api/v1/auth/login",
            ipAddress, null, "User successfully authenticated."));

        await _context.SaveChangesAsync(ct);

        var responseDto = new AuthTokenResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = JwtTokenService.AccessTokenLifetimeMinutes * 60,
            TokenType = "Bearer",
            User = new UserInfoResponseDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                ActiveCompanyId = targetCompanyId,
                IsSuperAdmin = user.IsSuperAdmin,
                Roles = roles
            }
        };

        return Result<AuthTokenResponseDto>.Success(responseDto);
    }

    public async Task<Result> LogoutAsync(string refreshToken, string ipAddress, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return Result.Success();
        }

        var tokenRecord = await _context.UserRefreshTokens
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(rt => rt.Token == refreshToken && !rt.IsDeleted, ct);

        if (tokenRecord != null && !tokenRecord.IsRevoked)
        {
            tokenRecord.IsRevoked = true;
            tokenRecord.RevokedAtUtc = DateTime.UtcNow;
            tokenRecord.RevokedByIp = ipAddress;

            _context.SecurityAuditLogs.Add(new SecurityAuditLog(
                0, tokenRecord.UserId, null, null,
                "Identity.Logout", "LOGOUT_SUCCESS", 200, "POST", "/api/v1/auth/logout",
                ipAddress, null, "User successfully logged out."));

            await _context.SaveChangesAsync(ct);
        }

        return Result.Success();
    }

    private async Task<int> GetConfiguredRuleIntAsync(int companyId, string ruleKey, int defaultValue, CancellationToken ct)
    {
        try
        {
            string? ruleVal = await _tenantPolicyProvider.GetRuleValueAsync(companyId, ruleKey, ct);
            if (!string.IsNullOrWhiteSpace(ruleVal) && int.TryParse(ruleVal, out int val) && val > 0)
            {
                return val;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to resolve rule {RuleKey} for company {CompanyId}, falling back to {DefaultValue}.", ruleKey, companyId, defaultValue);
        }

        return defaultValue;
    }
}
