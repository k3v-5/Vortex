using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Features.Identity.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Identity;

public partial class AuthService
{
    public async Task<Result<AuthTokenResponseDto>> RefreshTokenAsync(
        RefreshTokenRequestDto request,
        string ipAddress,
        CancellationToken ct = default)
    {
        var validator = new RefreshTokenRequestValidator();
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
        {
            var firstError = validationResult.Errors.First().ErrorMessage;
            return Result<AuthTokenResponseDto>.Failure(firstError, "VALIDATION_ERROR");
        }

        var tokenRecord = await _context.UserRefreshTokens
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken && !rt.IsDeleted, ct);

        if (tokenRecord == null)
        {
            _context.SecurityAuditLogs.Add(new SecurityAuditLog(
                0, null, null, null,
                "Identity.RefreshToken", "REFRESH_TOKEN_NOT_FOUND", 401, "POST", "/api/v1/auth/refresh",
                ipAddress, null, "Refresh token not found."));
            await _context.SaveChangesAsync(ct);

            return Result<AuthTokenResponseDto>.Failure("Invalid refresh token.", "AUTH_INVALID_REFRESH_TOKEN");
        }

        // Anti-Replay Breach Mitigation: If an already-revoked token is presented, revoke all sessions for this user!
        if (tokenRecord.IsRevoked)
        {
            var activeTokens = await _context.UserRefreshTokens
                .IgnoreQueryFilters()
                .Where(rt => rt.UserId == tokenRecord.UserId && !rt.IsRevoked && !rt.IsDeleted)
                .ToListAsync(ct);

            foreach (var activeToken in activeTokens)
            {
                activeToken.IsRevoked = true;
                activeToken.RevokedAtUtc = DateTime.UtcNow;
                activeToken.RevokedByIp = ipAddress;
            }

            _context.SecurityAuditLogs.Add(new SecurityAuditLog(
                0, tokenRecord.UserId, null, null,
                "Identity.RefreshToken", "TOKEN_REPLAY_ATTACK", 403, "POST", "/api/v1/auth/refresh",
                ipAddress, null,
                $"Revoked refresh token presented (re-use breach attempt). Revoked {activeTokens.Count} active sessions for user ID {tokenRecord.UserId}."));

            await _context.SaveChangesAsync(ct);
            return Result<AuthTokenResponseDto>.Failure("Refresh token has been revoked. All active sessions terminated.", "AUTH_TOKEN_REVOKED");
        }

        if (tokenRecord.IsExpired)
        {
            _context.SecurityAuditLogs.Add(new SecurityAuditLog(
                0, tokenRecord.UserId, null, null,
                "Identity.RefreshToken", "REFRESH_TOKEN_EXPIRED", 401, "POST", "/api/v1/auth/refresh",
                ipAddress, null, "Refresh token has expired."));
            await _context.SaveChangesAsync(ct);

            return Result<AuthTokenResponseDto>.Failure("Refresh token has expired.", "AUTH_TOKEN_EXPIRED");
        }

        var user = await _context.SystemUsers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Id == tokenRecord.UserId && !u.IsDeleted, ct);

        if (user == null || !user.IsActive || user.IsLockedOut)
        {
            return Result<AuthTokenResponseDto>.Failure("User account is inactive or locked.", "AUTH_USER_INVALID");
        }

        int targetCompanyId = await ResolveRefreshCompanyIdAsync(user, request.CompanyId, ct);

        // Fetch user roles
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

        // Token rotation: revoke old token and issue new token
        string newRefreshToken = _tokenService.GenerateRefreshToken();
        tokenRecord.IsRevoked = true;
        tokenRecord.RevokedAtUtc = DateTime.UtcNow;
        tokenRecord.RevokedByIp = ipAddress;
        tokenRecord.ReplacedByToken = newRefreshToken;

        var newRecord = new UserRefreshToken(0, user.Id, newRefreshToken, DateTime.UtcNow.AddDays(RefreshTokenLifetimeDays), ipAddress);
        _context.UserRefreshTokens.Add(newRecord);

        string newAccessToken = _tokenService.GenerateAccessToken(user, targetCompanyId, roles);

        _context.SecurityAuditLogs.Add(new SecurityAuditLog(
            0, user.Id, user.Username, targetCompanyId,
            "Identity.RefreshToken", "REFRESH_SUCCESS", 200, "POST", "/api/v1/auth/refresh",
            ipAddress, null, "Refresh token rotated successfully."));

        await _context.SaveChangesAsync(ct);

        var responseDto = new AuthTokenResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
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

    private async Task<int> ResolveRefreshCompanyIdAsync(SystemUser user, int? requestedCompanyId, CancellationToken ct)
    {
        if (!requestedCompanyId.HasValue || requestedCompanyId.Value <= 0)
        {
            return user.DefaultCompanyId;
        }

        int candidateId = requestedCompanyId.Value;
        bool companyActive = await _context.Companies
            .IgnoreQueryFilters()
            .AnyAsync(c => c.Id == candidateId && c.IsActive && !c.IsDeleted, ct);
        if (!companyActive)
        {
            return user.DefaultCompanyId;
        }

        if (user.IsSuperAdmin)
        {
            return candidateId;
        }

        bool hasAccess = await _context.UserCompanyAccesses
            .IgnoreQueryFilters()
            .AnyAsync(uca => uca.UserId == user.Id
                && uca.CompanyId == candidateId
                && uca.IsActive
                && !uca.IsDeleted, ct);

        return hasAccess ? candidateId : user.DefaultCompanyId;
    }
}
