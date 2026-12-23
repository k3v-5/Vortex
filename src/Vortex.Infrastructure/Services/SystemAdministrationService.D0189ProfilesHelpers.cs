using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SystemAdministrationService
{
    private static string? ValidateProfilePolicy(SaveSecurityProfileLegacyRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ProfileName))
            return "El nombre del perfil es obligatorio.";
        if (request.MinPasswordLength < 6 || request.MinPasswordLength > 64)
            return "La longitud mínima de contraseña debe estar entre 6 y 64 caracteres.";
        if (request.RequireUppercaseCount < 0 || request.RequireLowercaseCount < 0 ||
            request.RequireNumericCount < 0 || request.RequireSpecialCount < 0)
            return "Las cantidades de complejidad de contraseña no pueden ser negativas.";

        var complexitySum = request.RequireUppercaseCount + request.RequireLowercaseCount +
                            request.RequireNumericCount + request.RequireSpecialCount;
        if (complexitySum > request.MinPasswordLength)
            return "La suma de requisitos mínimos (mayúsculas, minúsculas, números y especiales) excede la longitud de la contraseña.";
        if (request.PasswordExpiryDays <= 0)
            return "Los días de vigencia de la contraseña deben ser mayores a cero.";

        return null;
    }

    private async Task<SecurityProfilePasswordPolicy> UpsertPasswordPolicyAsync(
        int profileId,
        SaveSecurityProfileLegacyRequest request,
        string actor,
        CancellationToken cancellationToken)
    {
        var policy = await _dbContext.SecurityProfilePasswordPolicies
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.SecurityProfileRoleId == profileId && !x.IsDeleted, cancellationToken);

        if (policy is null)
        {
            policy = new SecurityProfilePasswordPolicy
            {
                CompanyId = request.CompanyId,
                SecurityProfileRoleId = profileId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.SecurityProfilePasswordPolicies.Add(policy);
        }
        else
        {
            policy.UpdatedAtUtc = DateTime.UtcNow;
            policy.UpdatedBy = actor;
        }

        policy.MinPasswordLength = request.MinPasswordLength;
        policy.RequireUppercaseCount = request.RequireUppercaseCount;
        policy.RequireLowercaseCount = request.RequireLowercaseCount;
        policy.RequireNumericCount = request.RequireNumericCount;
        policy.RequireSpecialCount = request.RequireSpecialCount;
        policy.PasswordExpiryDays = request.PasswordExpiryDays;
        policy.PropagateToAssignedUsers = request.PropagateToAssignedUsers;
        return policy;
    }

    private async Task<List<SecurityProfileModulePermission>> ReplaceProfilePermissionsAsync(
        int companyId,
        int profileId,
        IReadOnlyList<SaveSecurityProfilePermissionItemRequest>? permissions,
        string actor,
        CancellationToken cancellationToken)
    {
        var existing = await _dbContext.SecurityProfileModulePermissions
            .Where(x => x.CompanyId == companyId && x.SecurityProfileRoleId == profileId && !x.IsDeleted)
            .ToListAsync(cancellationToken);

        var now = DateTime.UtcNow;
        foreach (var oldPerm in existing)
        {
            oldPerm.IsDeleted = true;
            oldPerm.DeletedAtUtc = now;
            oldPerm.DeletedBy = actor;
        }

        var inserted = new List<SecurityProfileModulePermission>();
        if (permissions is { Count: > 0 })
        {
            foreach (var item in permissions.GroupBy(p => p.ModuleNodeId).Select(g => g.First()))
            {
                var entity = new SecurityProfileModulePermission
                {
                    CompanyId = companyId,
                    SecurityProfileRoleId = profileId,
                    ModuleNodeId = item.ModuleNodeId,
                    ParentModuleNodeId = item.ParentModuleNodeId,
                    ModuleName = string.IsNullOrWhiteSpace(item.ModuleName) ? $"Módulo {item.ModuleNodeId}" : item.ModuleName.Trim(),
                    CanAccess = item.CanAccess,
                    CanModify = item.CanModify,
                    CanDelete = item.CanDelete,
                    CreatedAtUtc = now,
                    CreatedBy = actor
                };
                _dbContext.SecurityProfileModulePermissions.Add(entity);
                inserted.Add(entity);
            }
        }

        return inserted;
    }

    private static SecurityProfileModulePermissionLegacyDto MapPermissionDto(SecurityProfileModulePermission x) =>
        new(x.Id, x.ModuleNodeId, x.ParentModuleNodeId, x.ModuleName, x.CanAccess, x.CanModify, x.CanDelete);

    private static SecurityProfileLegacyDto MapProfileDto(
        SecurityProfileRole profile,
        SecurityProfilePasswordPolicy? policy,
        IReadOnlyList<SecurityProfileModulePermissionLegacyDto> permissions,
        string? legacyMessage) =>
        new(
            profile.Id,
            profile.CompanyId,
            profile.ProfileCode,
            profile.ProfileName,
            profile.Description,
            profile.SecurityLevel,
            policy?.MinPasswordLength ?? 6,
            policy?.RequireUppercaseCount ?? 0,
            policy?.RequireLowercaseCount ?? 0,
            policy?.RequireNumericCount ?? 0,
            policy?.RequireSpecialCount ?? 0,
            policy?.PasswordExpiryDays ?? 30,
            profile.AssignedUsersCount,
            profile.IsActive,
            permissions,
            legacyMessage);
}
