using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class UserGovernanceLegacyService
{
    public async Task<Result<IReadOnlyList<UserLegacyListItemDto>>> ListUsersAsync(
        int companyId,
        string? search,
        string? profileName,
        string? status,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<UserLegacyListItemDto>>.Failure("Empresa requerida.", "VALIDATION");

        var query = _db.UserLegacyAccountProfiles
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(u => u.CompanyId == companyId && !u.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(u => u.Status == st);
        }

        if (!string.IsNullOrWhiteSpace(profileName))
        {
            var prof = profileName.Trim().ToUpperInvariant();
            query = query.Where(u => u.ProfileName.ToUpper() == prof);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(u =>
                u.Username.ToUpper().Contains(term) ||
                u.FullName.ToUpper().Contains(term) ||
                u.Email.ToUpper().Contains(term));
        }

        var profiles = await query.OrderBy(u => u.FullName).ThenBy(u => u.Username).ToListAsync(ct);
        var userIds = profiles.Select(p => p.UserId).ToList();
        var secMap = userIds.Count == 0
            ? new Dictionary<int, UserLegacySecurityExtension>()
            : await _db.UserLegacySecurityExtensions
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(s => s.CompanyId == companyId && userIds.Contains(s.UserId) && !s.IsDeleted)
                .ToDictionaryAsync(s => s.UserId, ct);

        return Result<IReadOnlyList<UserLegacyListItemDto>>.Success(
            profiles.Select(p => MapListItemDto(p, secMap.GetValueOrDefault(p.UserId))).ToList());
    }

    public async Task<Result<UserLegacyV2DetailDto>> GetUserV2DetailAsync(
        int companyId,
        int userId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || userId <= 0)
            return Result<UserLegacyV2DetailDto>.Failure("Empresa y usuario requeridos.", "VALIDATION");

        var profile = await _db.UserLegacyAccountProfiles
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.UserId == userId && !p.IsDeleted, ct);

        if (profile == null)
            return Result<UserLegacyV2DetailDto>.Failure("Usuario no encontrado.", "NOT_FOUND");

        var sec = await _db.UserLegacySecurityExtensions.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.UserId == userId && !x.IsDeleted, ct);
        var disp = await _db.UserLegacyDispatchAndFleetFlags.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.UserId == userId && !x.IsDeleted, ct);
        var fin = await _db.UserLegacyFinancePermissionFlags.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.UserId == userId && !x.IsDeleted, ct);
        var bill = await _db.UserLegacyBillingAndAutoReportFlags.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.UserId == userId && !x.IsDeleted, ct);

        return Result<UserLegacyV2DetailDto>.Success(MapDetailDto(profile, sec, disp, fin, bill));
    }

    public async Task<Result<UserLegacyListItemDto>> SaveUserV1Async(
        SaveUserLegacyV1Request request,
        CancellationToken ct = default)
    {
        var vr = await _userV1Validator.ValidateAsync(request, ct);
        if (!vr.IsValid)
            return Result<UserLegacyListItemDto>.Failure(string.Join(" ", vr.Errors.Select(e => e.ErrorMessage)), "VALIDATION");

        var username = request.Username.Trim();
        var normUser = username.ToUpperInvariant();
        var actor = NormalizeActor(request.ActorUser);

        var (policy, resolvedRoleId) = await ResolveProfilePolicyAsync(request.CompanyId, request.ProfileRoleId, request.ProfileName, ct);
        var hasNewPassword = !string.IsNullOrWhiteSpace(request.Password);
        if (hasNewPassword)
        {
            var err = ValidatePasswordComplexity(request.Password!, policy);
            if (err != null)
                return Result<UserLegacyListItemDto>.Failure(err, "VALIDATION");
        }

        var dup = await _db.UserLegacyAccountProfiles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.CompanyId == request.CompanyId && u.Username.ToUpper() == normUser && u.UserId != request.UserId && !u.IsDeleted, ct);
        if (dup != null)
            return Result<UserLegacyListItemDto>.Failure($"El usuario '{username}' ya existe.", "CONFLICT");

        var expiresAt = DateTime.UtcNow.AddDays(policy.PasswordExpiryDays > 0 ? policy.PasswordExpiryDays : 30);
        int userId = request.UserId;
        string? passwordHash = hasNewPassword ? _passwordHasher.HashPassword(request.Password!) : null;

        if (userId <= 0)
        {
            var sysDup = await _db.SystemUsers.IgnoreQueryFilters().AnyAsync(u => u.Username.ToUpper() == normUser && !u.IsDeleted, ct);
            if (sysDup)
                return Result<UserLegacyListItemDto>.Failure($"El usuario '{username}' ya existe en el sistema.", "CONFLICT");

            var sysUser = new SystemUser
            {
                Username = username,
                Email = request.Email.Trim(),
                FullName = request.FullName.Trim(),
                PasswordHash = passwordHash!,
                DefaultCompanyId = request.CompanyId,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _db.SystemUsers.Add(sysUser);
            await _db.SaveChangesAsync(ct);
            userId = sysUser.Id;
        }
        else
        {
            var existingProfile = await _db.UserLegacyAccountProfiles
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.UserId == userId && !p.IsDeleted, ct);
            if (existingProfile == null)
                return Result<UserLegacyListItemDto>.Failure("Usuario no encontrado.", "NOT_FOUND");

            if (hasNewPassword && await IsPasswordReusedAsync(request.CompanyId, userId, request.Password!, ct))
                return Result<UserLegacyListItemDto>.Failure("La nueva contraseña no puede coincidir con contraseñas anteriores.", "PASSWORD_REUSED");

            var sysUser = await _db.SystemUsers.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted, ct);
            if (sysUser != null)
            {
                sysUser.Username = username;
                sysUser.Email = request.Email.Trim();
                sysUser.FullName = request.FullName.Trim();
                if (passwordHash != null) sysUser.PasswordHash = passwordHash;
                sysUser.UpdatedAtUtc = DateTime.UtcNow;
                sysUser.UpdatedBy = actor;
            }
        }

        await UpsertV1ProfileSatellitesAsync(request, userId, resolvedRoleId, passwordHash, expiresAt, actor, ct);
        var saved = await _db.UserLegacyAccountProfiles.IgnoreQueryFilters().AsNoTracking()
            .FirstAsync(p => p.CompanyId == request.CompanyId && p.UserId == userId && !p.IsDeleted, ct);
        var sec = await _db.UserLegacySecurityExtensions.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(s => s.CompanyId == request.CompanyId && s.UserId == userId && !s.IsDeleted, ct);

        return Result<UserLegacyListItemDto>.Success(MapListItemDto(saved, sec));
    }

    private async Task UpsertV1ProfileSatellitesAsync(
        SaveUserLegacyV1Request request,
        int userId,
        int? resolvedRoleId,
        string? passwordHash,
        DateTime expiresAt,
        string actor,
        CancellationToken ct)
    {
        var profile = await _db.UserLegacyAccountProfiles.IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.UserId == userId && !p.IsDeleted, ct);

        if (profile == null)
        {
            profile = new UserLegacyAccountProfile
            {
                CompanyId = request.CompanyId,
                UserId = userId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _db.UserLegacyAccountProfiles.Add(profile);
        }

        profile.Username = request.Username.Trim();
        profile.FullName = request.FullName.Trim();
        profile.Email = request.Email.Trim();
        profile.ProfileRoleId = resolvedRoleId;
        profile.ProfileName = request.ProfileName.Trim();
        profile.BaseLocationId = request.BaseLocationId;
        profile.RelatedEmployeeId = request.RelatedEmployeeId;
        profile.MinPurchaseAmount = request.MinPurchaseAmount;
        profile.MaxPurchaseAmount = request.MaxPurchaseAmount;
        profile.PasswordExpiresAtUtc = expiresAt;
        profile.Status = "ACTIVO";
        profile.UpdatedAtUtc = DateTime.UtcNow;
        profile.UpdatedBy = actor;

        var sec = await _db.UserLegacySecurityExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.CompanyId == request.CompanyId && s.UserId == userId && !s.IsDeleted, ct);
        if (sec == null)
        {
            sec = new UserLegacySecurityExtension
            {
                CompanyId = request.CompanyId,
                UserId = userId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _db.UserLegacySecurityExtensions.Add(sec);
        }
        if (passwordHash != null) sec.PasswordHash = passwordHash;
        sec.IsTemporaryPassword = request.IsTemporaryPassword;
        sec.Phone = request.Phone.Trim();
        sec.Extension = request.Extension.Trim();
        sec.MobilePhone = request.MobilePhone.Trim();
        sec.Observations = request.Observations.Trim();
        sec.UpdatedAtUtc = DateTime.UtcNow;
        sec.UpdatedBy = actor;

        var disp = await _db.UserLegacyDispatchAndFleetFlags.IgnoreQueryFilters()
            .FirstOrDefaultAsync(d => d.CompanyId == request.CompanyId && d.UserId == userId && !d.IsDeleted, ct);
        if (disp == null)
        {
            disp = new UserLegacyDispatchAndFleetFlags { CompanyId = request.CompanyId, UserId = userId, CreatedBy = actor };
            _db.UserLegacyDispatchAndFleetFlags.Add(disp);
        }
        disp.OthersAccess = request.OthersAccess;
        disp.WorkshopAccess = request.WorkshopAccess;
        disp.ReceiveCashierAccess = request.ReceiveCashierAccess;
        disp.MasterMaintenance = request.MasterMaintenance;
        disp.MasterBitacora = request.MasterBitacora;
        disp.CanAddRouteSegments = request.CanAddRouteSegments;
        disp.UpdatedAtUtc = DateTime.UtcNow;
        disp.UpdatedBy = actor;

        var fin = await _db.UserLegacyFinancePermissionFlags.IgnoreQueryFilters()
            .FirstOrDefaultAsync(f => f.CompanyId == request.CompanyId && f.UserId == userId && !f.IsDeleted, ct);
        if (fin == null)
        {
            fin = new UserLegacyFinancePermissionFlags { CompanyId = request.CompanyId, UserId = userId, CreatedBy = actor };
            _db.UserLegacyFinancePermissionFlags.Add(fin);
        }
        fin.CanModifyOrderAmount = request.CanModifyOrderAmount;
        fin.UpdatedAtUtc = DateTime.UtcNow;
        fin.UpdatedBy = actor;

        var bill = await _db.UserLegacyBillingAndAutoReportFlags.IgnoreQueryFilters()
            .FirstOrDefaultAsync(b => b.CompanyId == request.CompanyId && b.UserId == userId && !b.IsDeleted, ct);
        if (bill == null)
        {
            bill = new UserLegacyBillingAndAutoReportFlags { CompanyId = request.CompanyId, UserId = userId, CreatedBy = actor };
            _db.UserLegacyBillingAndAutoReportFlags.Add(bill);
        }
        bill.NotifyOnLogin = request.NotifyOnLogin;
        bill.UpdatedAtUtc = DateTime.UtcNow;
        bill.UpdatedBy = actor;

        if (passwordHash != null)
        {
            _db.UserPasswordHistoryLogs.Add(new UserPasswordHistoryLog
            {
                CompanyId = request.CompanyId,
                UserId = userId,
                Username = profile.Username,
                PasswordHash = passwordHash,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            });
        }

        await _db.SaveChangesAsync(ct);
    }
}
