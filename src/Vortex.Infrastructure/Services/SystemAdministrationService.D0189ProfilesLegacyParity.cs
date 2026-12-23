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

public partial class SystemAdministrationService
{
    public async Task<Result<IReadOnlyList<SecurityProfileLegacyDto>>> GetLegacyProfilesAsync(
        int companyId,
        string? search,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<SecurityProfileLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _dbContext.SecurityProfileRoles
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.ProfileName.Contains(term) || p.ProfileCode.Contains(term));
        }

        var profiles = await query.OrderBy(p => p.ProfileName).ToListAsync(cancellationToken);
        var profileIds = profiles.Select(p => p.Id).ToList();

        var policies = await _dbContext.SecurityProfilePasswordPolicies
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && profileIds.Contains(x.SecurityProfileRoleId) && !x.IsDeleted)
            .ToDictionaryAsync(x => x.SecurityProfileRoleId, cancellationToken);

        var perms = await _dbContext.SecurityProfileModulePermissions
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && profileIds.Contains(x.SecurityProfileRoleId) && !x.IsDeleted)
            .ToListAsync(cancellationToken);

        var permsByProfile = perms.GroupBy(x => x.SecurityProfileRoleId)
            .ToDictionary(g => g.Key, g => g.OrderBy(m => m.ModuleNodeId).Select(MapPermissionDto).ToList());

        var dtos = profiles.Select(p =>
        {
            policies.TryGetValue(p.Id, out var policy);
            permsByProfile.TryGetValue(p.Id, out var modPerms);
            return MapProfileDto(p, policy, modPerms ?? new List<SecurityProfileModulePermissionLegacyDto>(), null);
        }).ToList();

        return Result<IReadOnlyList<SecurityProfileLegacyDto>>.Success(dtos);
    }

    public async Task<Result<SecurityProfileLegacyDto>> GetLegacyProfileByIdAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<SecurityProfileLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var profile = await _dbContext.SecurityProfileRoles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId && !p.IsDeleted, cancellationToken);

        if (profile is null)
            return Result<SecurityProfileLegacyDto>.Failure("Perfil de seguridad no encontrado.", "NOT_FOUND");

        var policy = await _dbContext.SecurityProfilePasswordPolicies
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.SecurityProfileRoleId == id && !x.IsDeleted, cancellationToken);

        var perms = await _dbContext.SecurityProfileModulePermissions
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.SecurityProfileRoleId == id && !x.IsDeleted)
            .OrderBy(x => x.ModuleNodeId)
            .Select(x => MapPermissionDto(x))
            .ToListAsync(cancellationToken);

        return Result<SecurityProfileLegacyDto>.Success(MapProfileDto(profile, policy, perms, null));
    }

    public async Task<Result<SecurityProfileLegacyDto>> SaveLegacyProfileAsync(
        SaveSecurityProfileLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<SecurityProfileLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var policyError = ValidateProfilePolicy(request);
        if (policyError is not null)
            return Result<SecurityProfileLegacyDto>.Failure(policyError, "VALIDATION_ERROR");

        var name = request.ProfileName.Trim();
        var duplicate = await _dbContext.SecurityProfileRoles
            .AnyAsync(p => p.CompanyId == request.CompanyId && !p.IsDeleted && p.Id != request.Id && p.ProfileName == name, cancellationToken);

        if (duplicate)
            return Result<SecurityProfileLegacyDto>.Failure($"El perfil '{name}' ya se encuentra registrado en esta empresa.", "DUPLICATE_PROFILE");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var isNew = request.Id <= 0;
        SecurityProfileRole? profile;

        if (isNew)
        {
            var code = string.IsNullOrWhiteSpace(request.ProfileCode)
                ? $"PERF-{Guid.NewGuid():N}".Substring(0, 12).ToUpperInvariant()
                : request.ProfileCode.Trim().ToUpperInvariant();

            profile = new SecurityProfileRole
            {
                CompanyId = request.CompanyId,
                ProfileCode = code,
                ProfileName = name,
                Description = request.Description?.Trim(),
                SecurityLevel = string.IsNullOrWhiteSpace(request.SecurityLevel) ? "OPERATIVO" : request.SecurityLevel.Trim().ToUpperInvariant(),
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.SecurityProfileRoles.Add(profile);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        else
        {
            profile = await _dbContext.SecurityProfileRoles
                .FirstOrDefaultAsync(p => p.Id == request.Id && p.CompanyId == request.CompanyId && !p.IsDeleted, cancellationToken);

            if (profile is null)
                return Result<SecurityProfileLegacyDto>.Failure("Perfil de seguridad no encontrado.", "NOT_FOUND");

            profile.ProfileName = name;
            if (!string.IsNullOrWhiteSpace(request.ProfileCode))
                profile.ProfileCode = request.ProfileCode.Trim().ToUpperInvariant();
            profile.Description = request.Description?.Trim();
            if (!string.IsNullOrWhiteSpace(request.SecurityLevel))
                profile.SecurityLevel = request.SecurityLevel.Trim().ToUpperInvariant();
            profile.UpdatedAtUtc = DateTime.UtcNow;
            profile.UpdatedBy = actor;
        }

        var passwordPolicy = await UpsertPasswordPolicyAsync(profile.Id, request, actor, cancellationToken);
        var savedPermissions = await ReplaceProfilePermissionsAsync(request.CompanyId, profile.Id, request.Permissions, actor, cancellationToken);

        if (!isNew && request.PropagateToAssignedUsers)
        {
            profile.AssignedUsersCount = await _dbContext.UserRoleAssignments
                .CountAsync(u => u.RoleId == profile.Id && (!u.CompanyId.HasValue || u.CompanyId == request.CompanyId) && !u.IsDeleted, cancellationToken);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var legacyMessage = isNew
            ? $"El Perfil {profile.ProfileName} fue Agregado!."
            : $"El Perfil {profile.ProfileName} fue Actualizado!.";

        var permissionDtos = savedPermissions.Select(MapPermissionDto).ToList();
        return Result<SecurityProfileLegacyDto>.Success(MapProfileDto(profile, passwordPolicy, permissionDtos, legacyMessage));
    }

    public async Task<Result<SecurityProfileLegacyDto>> AssignProfileBranchPermissionsLegacyAsync(
        AssignProfileBranchPermissionsLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<SecurityProfileLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        if (request.ProfileId <= 0)
            return Result<SecurityProfileLegacyDto>.Failure("El identificador del perfil es requerido.", "VALIDATION_ERROR");

        var profile = await _dbContext.SecurityProfileRoles
            .FirstOrDefaultAsync(p => p.Id == request.ProfileId && p.CompanyId == request.CompanyId && !p.IsDeleted, cancellationToken);

        if (profile is null)
            return Result<SecurityProfileLegacyDto>.Failure("Perfil de seguridad no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var existing = await _dbContext.SecurityProfileModulePermissions
            .Where(x => x.CompanyId == request.CompanyId && x.SecurityProfileRoleId == request.ProfileId && !x.IsDeleted)
            .ToListAsync(cancellationToken);

        var nodes = request.BranchNodes is { Count: > 0 }
            ? request.BranchNodes
            : new[]
            {
                new SaveSecurityProfilePermissionItemRequest(
                    request.RootModuleNodeId,
                    request.ParentModuleNodeId,
                    $"Nodo {request.RootModuleNodeId}",
                    request.CanAccess,
                    request.CanModify,
                    request.CanDelete)
            };

        foreach (var node in nodes)
        {
            var match = existing.FirstOrDefault(e => e.ModuleNodeId == node.ModuleNodeId);
            if (match is null)
            {
                _dbContext.SecurityProfileModulePermissions.Add(new SecurityProfileModulePermission
                {
                    CompanyId = request.CompanyId,
                    SecurityProfileRoleId = request.ProfileId,
                    ModuleNodeId = node.ModuleNodeId,
                    ParentModuleNodeId = node.ParentModuleNodeId ?? request.ParentModuleNodeId,
                    ModuleName = string.IsNullOrWhiteSpace(node.ModuleName) ? $"Nodo {node.ModuleNodeId}" : node.ModuleName.Trim(),
                    CanAccess = node.CanAccess || request.CanAccess,
                    CanModify = node.CanModify || request.CanModify,
                    CanDelete = node.CanDelete || request.CanDelete,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = actor
                });
            }
            else
            {
                match.CanAccess = node.CanAccess || request.CanAccess;
                match.CanModify = node.CanModify || request.CanModify;
                match.CanDelete = node.CanDelete || request.CanDelete;
                match.UpdatedAtUtc = DateTime.UtcNow;
                match.UpdatedBy = actor;
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetLegacyProfileByIdAsync(request.CompanyId, request.ProfileId, cancellationToken);
    }

    public async Task<Result<string>> DeleteLegacyProfileAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var profile = await _dbContext.SecurityProfileRoles
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId && !p.IsDeleted, cancellationToken);

        if (profile is null)
            return Result<string>.Failure("Perfil de seguridad no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        profile.IsActive = false;
        profile.IsDeleted = true;
        profile.DeletedAtUtc = now;
        profile.DeletedBy = actor;

        var policy = await _dbContext.SecurityProfilePasswordPolicies
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.SecurityProfileRoleId == id && !x.IsDeleted, cancellationToken);

        if (policy is not null)
        {
            policy.IsDeleted = true;
            policy.DeletedAtUtc = now;
            policy.DeletedBy = actor;
        }

        var perms = await _dbContext.SecurityProfileModulePermissions
            .Where(x => x.CompanyId == companyId && x.SecurityProfileRoleId == id && !x.IsDeleted)
            .ToListAsync(cancellationToken);

        foreach (var perm in perms)
        {
            perm.IsDeleted = true;
            perm.DeletedAtUtc = now;
            perm.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Perfil eliminado correctamente.");
    }
}
