using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<SecurityGroupDirectoryLegacyDto>> CreateSecurityGroupDirectoryLegacyAsync(
        CreateSecurityGroupDirectoryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new CreateSecurityGroupDirectoryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<SecurityGroupDirectoryLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var code = request.GroupCode.Trim().ToUpperInvariant();
        var exists = await _dbContext.SecurityGroupDirectoryLegacyRecords
            .AnyAsync(g => g.CompanyId == request.CompanyId && g.GroupCode == code, ct);
        if (exists)
            return Result<SecurityGroupDirectoryLegacyDto>.Failure($"El grupo '{code}' ya existe.", "DUPLICATE_GROUP_CODE");

        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        var group = new SecurityGroupDirectoryLegacyRecord
        {
            CompanyId = request.CompanyId,
            GroupCode = code,
            GroupName = request.GroupName.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            IsActive = true,
            CreatedBy = actor
        };
        _dbContext.SecurityGroupDirectoryLegacyRecords.Add(group);
        await _dbContext.SaveChangesAsync(ct);

        return Result<SecurityGroupDirectoryLegacyDto>.Success(MapSecurityGroupDto(group));
    }

    public async Task<Result<UserGroupPermissionSummaryLegacyDto>> QueryUserGroupPermissionsLegacyAsync(
        int companyId,
        string? userLogin,
        string? filter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<UserGroupPermissionSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(userLogin))
            return Result<UserGroupPermissionSummaryLegacyDto>.Failure("Debe seleccionar primero un Usuario.", "MISSING_USER");

        return Result<UserGroupPermissionSummaryLegacyDto>.Success(
            await BuildUserGroupSummaryAsync(companyId, userLogin.Trim(), filter, ct));
    }

    public async Task<Result<ModifyUserGroupPermissionsResultLegacyDto>> AssignUserGroupPermissionsLegacyAsync(
        ModifyUserGroupPermissionsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<ModifyUserGroupPermissionsResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(request.UserLogin))
            return Result<ModifyUserGroupPermissionsResultLegacyDto>.Failure("Debe seleccionar primero un Usuario.", "MISSING_USER");

        if (!request.ApplyAll && (request.SecurityGroupIds is null || request.SecurityGroupIds.Count == 0))
            return Result<ModifyUserGroupPermissionsResultLegacyDto>.Failure("Debe seleccionar al menos un grupo de seguridad.", "EMPTY_GROUP_SELECTION");

        var normalizedUser = request.UserLogin.Trim();
        var allGroups = await _dbContext.SecurityGroupDirectoryLegacyRecords
            .AsNoTracking()
            .Where(g => g.CompanyId == request.CompanyId && g.IsActive)
            .OrderBy(g => g.GroupName)
            .ToListAsync(ct);

        var targets = request.ApplyAll
            ? allGroups
            : allGroups.Where(g => request.SecurityGroupIds!.Contains(g.Id)).ToList();

        var existingIds = new HashSet<int>(await _dbContext.UserGroupMembershipPermissionLegacyRecords
            .Where(m => m.CompanyId == request.CompanyId && m.UserLogin == normalizedUser)
            .Select(m => m.SecurityGroupId)
            .ToListAsync(ct));

        if (request.RejectIfAlreadyAssigned && targets.Any(t => existingIds.Contains(t.Id)))
            return Result<ModifyUserGroupPermissionsResultLegacyDto>.Failure("El grupo seleccionado ya se encuentra asignado al usuario.", "DUPLICATE_GROUP_PERMISSION");

        int added = 0;
        int skipped = 0;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();

        foreach (var grp in targets)
        {
            if (existingIds.Contains(grp.Id))
            {
                skipped++;
                continue;
            }

            _dbContext.UserGroupMembershipPermissionLegacyRecords.Add(new UserGroupMembershipPermissionLegacyRecord
            {
                CompanyId = request.CompanyId,
                UserLogin = normalizedUser,
                SecurityGroupId = grp.Id,
                GroupCode = grp.GroupCode,
                GroupName = grp.GroupName,
                GrantedByUser = actor,
                CreatedBy = actor
            });
            existingIds.Add(grp.Id);
            added++;
        }

        await _dbContext.SaveChangesAsync(ct);
        var summary = await BuildUserGroupSummaryAsync(request.CompanyId, normalizedUser, null, ct);
        return Result<ModifyUserGroupPermissionsResultLegacyDto>.Success(new ModifyUserGroupPermissionsResultLegacyDto(
            normalizedUser, added, skipped, summary.UniverseGroups, summary.PermittedGroups));
    }

    public async Task<Result<ModifyUserGroupPermissionsResultLegacyDto>> RemoveUserGroupPermissionsLegacyAsync(
        ModifyUserGroupPermissionsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<ModifyUserGroupPermissionsResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(request.UserLogin))
            return Result<ModifyUserGroupPermissionsResultLegacyDto>.Failure("Debe seleccionar primero un Usuario.", "MISSING_USER");

        if (!request.ApplyAll && (request.SecurityGroupIds is null || request.SecurityGroupIds.Count == 0))
            return Result<ModifyUserGroupPermissionsResultLegacyDto>.Failure("Debe seleccionar al menos un grupo de seguridad.", "EMPTY_GROUP_SELECTION");

        var normalizedUser = request.UserLogin.Trim();
        var memberships = await _dbContext.UserGroupMembershipPermissionLegacyRecords
            .Where(m => m.CompanyId == request.CompanyId && m.UserLogin == normalizedUser)
            .ToListAsync(ct);

        var toRemove = request.ApplyAll
            ? memberships
            : memberships.Where(m => request.SecurityGroupIds!.Contains(m.SecurityGroupId)).ToList();

        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        foreach (var item in toRemove)
        {
            item.IsDeleted = true;
            item.DeletedAtUtc = DateTime.UtcNow;
            item.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        var summary = await BuildUserGroupSummaryAsync(request.CompanyId, normalizedUser, null, ct);
        return Result<ModifyUserGroupPermissionsResultLegacyDto>.Success(new ModifyUserGroupPermissionsResultLegacyDto(
            normalizedUser, toRemove.Count, 0, summary.UniverseGroups, summary.PermittedGroups));
    }

    public async Task<Result<ModifyUserGroupPermissionsResultLegacyDto>> CloneUserGroupPermissionsLegacyAsync(
        CloneUserGroupPermissionsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<ModifyUserGroupPermissionsResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(request.SourceUserLogin))
            return Result<ModifyUserGroupPermissionsResultLegacyDto>.Failure("Debe seleccionar el Usuario origen a clonar.", "MISSING_SOURCE_USER");

        if (string.IsNullOrWhiteSpace(request.TargetUserLogin))
            return Result<ModifyUserGroupPermissionsResultLegacyDto>.Failure("Debe seleccionar el Usuario destino.", "MISSING_TARGET_USER");

        var src = request.SourceUserLogin.Trim();
        var dst = request.TargetUserLogin.Trim();
        if (string.Equals(src, dst, StringComparison.OrdinalIgnoreCase))
            return Result<ModifyUserGroupPermissionsResultLegacyDto>.Failure("El usuario origen y destino no pueden ser iguales.", "SAME_SOURCE_AND_TARGET_USER");

        var mode = string.IsNullOrWhiteSpace(request.CloneMode) ? "REPLACE" : request.CloneMode.Trim().ToUpperInvariant();
        var sourceMemberships = await _dbContext.UserGroupMembershipPermissionLegacyRecords
            .AsNoTracking()
            .Where(m => m.CompanyId == request.CompanyId && m.UserLogin == src)
            .ToListAsync(ct);

        var targetMemberships = await _dbContext.UserGroupMembershipPermissionLegacyRecords
            .Where(m => m.CompanyId == request.CompanyId && m.UserLogin == dst)
            .ToListAsync(ct);

        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        var existingTargetGroupIds = new HashSet<int>();

        if (mode == "REPLACE")
        {
            foreach (var tm in targetMemberships)
            {
                tm.IsDeleted = true;
                tm.DeletedAtUtc = DateTime.UtcNow;
                tm.DeletedBy = actor;
            }
        }
        else
        {
            foreach (var tm in targetMemberships)
                existingTargetGroupIds.Add(tm.SecurityGroupId);
        }

        int added = 0;
        int skipped = 0;
        foreach (var sm in sourceMemberships)
        {
            if (existingTargetGroupIds.Contains(sm.SecurityGroupId))
            {
                skipped++;
                continue;
            }

            _dbContext.UserGroupMembershipPermissionLegacyRecords.Add(new UserGroupMembershipPermissionLegacyRecord
            {
                CompanyId = request.CompanyId,
                UserLogin = dst,
                SecurityGroupId = sm.SecurityGroupId,
                GroupCode = sm.GroupCode,
                GroupName = sm.GroupName,
                GrantedByUser = actor,
                CreatedBy = actor
            });
            existingTargetGroupIds.Add(sm.SecurityGroupId);
            added++;
        }

        await _dbContext.SaveChangesAsync(ct);
        var summary = await BuildUserGroupSummaryAsync(request.CompanyId, dst, null, ct);
        return Result<ModifyUserGroupPermissionsResultLegacyDto>.Success(new ModifyUserGroupPermissionsResultLegacyDto(
            dst, added, skipped, summary.UniverseGroups, summary.PermittedGroups));
    }

    private async Task<UserGroupPermissionSummaryLegacyDto> BuildUserGroupSummaryAsync(
        int companyId, string normalizedUser, string? filter, CancellationToken ct)
    {
        var groups = await _dbContext.SecurityGroupDirectoryLegacyRecords
            .AsNoTracking()
            .Where(g => g.CompanyId == companyId && g.IsActive)
            .OrderBy(g => g.GroupName)
            .ToListAsync(ct);

        var permittedIds = new HashSet<int>(await _dbContext.UserGroupMembershipPermissionLegacyRecords
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId && m.UserLogin == normalizedUser)
            .Select(m => m.SecurityGroupId)
            .ToListAsync(ct));

        IEnumerable<SecurityGroupDirectoryLegacyRecord> filtered = groups;
        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToUpperInvariant();
            filtered = filtered.Where(g =>
                g.GroupCode.ToUpperInvariant().Contains(term) ||
                g.GroupName.ToUpperInvariant().Contains(term));
        }

        var list = filtered.ToList();
        var universe = list.Where(g => !permittedIds.Contains(g.Id)).Select(MapSecurityGroupDto).ToList();
        var permitted = list.Where(g => permittedIds.Contains(g.Id)).Select(MapSecurityGroupDto).ToList();
        return new UserGroupPermissionSummaryLegacyDto(normalizedUser, universe, permitted);
    }

    private static SecurityGroupDirectoryLegacyDto MapSecurityGroupDto(SecurityGroupDirectoryLegacyRecord g) => new(
        g.Id, g.CompanyId, g.GroupCode, g.GroupName, g.Description, g.IsActive);
}
