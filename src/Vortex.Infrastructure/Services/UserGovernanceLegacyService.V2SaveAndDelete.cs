using System;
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
    public async Task<Result<UserLegacyV2DetailDto>> SaveUserV2Async(
        SaveUserLegacyV2Request request,
        CancellationToken ct = default)
    {
        var vr = await _userV2Validator.ValidateAsync(request, ct);
        if (!vr.IsValid)
            return Result<UserLegacyV2DetailDto>.Failure(string.Join(" ", vr.Errors.Select(e => e.ErrorMessage)), "VALIDATION");

        var username = request.Username.Trim();
        var normUser = username.ToUpperInvariant();
        var actor = NormalizeActor(request.ActorUser);

        if (normUser.StartsWith("ADMIN_", StringComparison.Ordinal) && !await IsActorAdminVortexAsync(request.CompanyId, actor, ct))
            return Result<UserLegacyV2DetailDto>.Failure("Solo un administrador Vortex puede gestionar usuarios con prefijo ADMIN_.", "FORBIDDEN");

        if (request.BillingAutoReportFlags.CanModifyOperatorPayAmount)
        {
            var payRule = await _db.CompanyParameterSettings.IgnoreQueryFilters().AsNoTracking()
                .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.ParameterKey == "VALIDA_MODIFICAR_IMPORTE_DE_PAGO_OPERADOR" && !p.IsDeleted, ct);
            if (payRule != null && (payRule.ParameterValue == "0" || string.Equals(payRule.ParameterValue, "FALSE", StringComparison.OrdinalIgnoreCase)))
                return Result<UserLegacyV2DetailDto>.Failure("La empresa restringe modificar el importe de pago a operadores.", "VALIDATION");
        }

        var (policy, resolvedRoleId) = await ResolveProfilePolicyAsync(request.CompanyId, request.ProfileRoleId, request.ProfileName, ct);
        var hasNewPassword = !string.IsNullOrWhiteSpace(request.Password);
        if (hasNewPassword && !request.IsAdminVortex)
        {
            var err = ValidatePasswordComplexity(request.Password!, policy);
            if (err != null)
                return Result<UserLegacyV2DetailDto>.Failure(err, "VALIDATION");
        }

        var existingAny = await _db.UserLegacyAccountProfiles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.CompanyId == request.CompanyId && u.Username.ToUpper() == normUser, ct);

        if (existingAny != null && existingAny.IsDeleted)
        {
            if (!request.ReactivateIfDeleted)
                return Result<UserLegacyV2DetailDto>.Failure($"El usuario '{username}' está eliminado y puede reactivarse.", "USER_DELETED_REACTIVATABLE");

            existingAny.IsDeleted = false;
            existingAny.DeletedAtUtc = null;
            existingAny.DeletedBy = null;
            existingAny.Status = "ACTIVO";
            var deletedSys = await _db.SystemUsers.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == existingAny.UserId, ct);
            if (deletedSys != null)
            {
                deletedSys.IsDeleted = false;
                deletedSys.DeletedAtUtc = null;
                deletedSys.DeletedBy = null;
                deletedSys.IsActive = true;
            }
            var reactExpires = DateTime.UtcNow.AddDays(policy.PasswordExpiryDays > 0 ? policy.PasswordExpiryDays : 30);
            var reactHash = hasNewPassword ? _passwordHasher.HashPassword(request.Password!) : null;
            await _db.SaveChangesAsync(ct);
            await UpsertV2SatellitesAsync(request, existingAny.UserId, resolvedRoleId, reactHash, reactExpires, actor, ct);
            return await GetUserV2DetailAsync(request.CompanyId, existingAny.UserId, ct);
        }

        if (existingAny != null && existingAny.UserId != request.UserId)
            return Result<UserLegacyV2DetailDto>.Failure($"El usuario '{username}' ya existe.", "CONFLICT");

        string? passwordHash = hasNewPassword ? _passwordHasher.HashPassword(request.Password!) : null;
        int userId = request.UserId;

        if (userId <= 0)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
                return Result<UserLegacyV2DetailDto>.Failure("Debe capturar una contraseña.", "VALIDATION");

            var sysDup = await _db.SystemUsers.IgnoreQueryFilters().AnyAsync(u => u.Username.ToUpper() == normUser && !u.IsDeleted, ct);
            if (sysDup)
                return Result<UserLegacyV2DetailDto>.Failure($"El usuario '{username}' ya existe en el sistema.", "CONFLICT");

            var sysUser = new SystemUser
            {
                Username = username,
                Email = request.Email.Trim(),
                FullName = request.FullName.Trim(),
                PasswordHash = passwordHash,
                DefaultCompanyId = request.CompanyId,
                IsSuperAdmin = request.IsAdminVortex,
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
            var foundProfile = await _db.UserLegacyAccountProfiles.IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.UserId == userId && !p.IsDeleted, ct);
            if (foundProfile == null)
                return Result<UserLegacyV2DetailDto>.Failure("Usuario no encontrado.", "NOT_FOUND");

            if (foundProfile.IsEmailConfirmed && !string.Equals(foundProfile.Email.Trim(), request.Email.Trim(), StringComparison.OrdinalIgnoreCase))
                return Result<UserLegacyV2DetailDto>.Failure("No se puede modificar el correo una vez confirmado.", "EMAIL_LOCKED");

            if (hasNewPassword && await IsPasswordReusedAsync(request.CompanyId, userId, request.Password!, ct))
                return Result<UserLegacyV2DetailDto>.Failure("La nueva contraseña no puede coincidir con contraseñas anteriores.", "PASSWORD_REUSED");

            var sysUser = await _db.SystemUsers.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted, ct);
            if (sysUser != null)
            {
                sysUser.Username = username;
                sysUser.Email = request.Email.Trim();
                sysUser.FullName = request.FullName.Trim();
                sysUser.IsSuperAdmin = request.IsAdminVortex;
                if (passwordHash != null) sysUser.PasswordHash = passwordHash;
                sysUser.UpdatedAtUtc = DateTime.UtcNow;
                sysUser.UpdatedBy = actor;
            }
        }

        var expiresAt = DateTime.UtcNow.AddDays(policy.PasswordExpiryDays > 0 ? policy.PasswordExpiryDays : 30);
        await UpsertV2SatellitesAsync(request, userId, resolvedRoleId, passwordHash, expiresAt, actor, ct);
        return await GetUserV2DetailAsync(request.CompanyId, userId, ct);
    }

    public async Task<Result<bool>> DeleteUserAsync(
        int companyId,
        int userId,
        int? actorUserId,
        string actorUser,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || userId <= 0)
            return Result<bool>.Failure("Empresa y usuario requeridos.", "VALIDATION");

        if (actorUserId.HasValue && actorUserId.Value == userId)
            return Result<bool>.Failure("No puede eliminar su propio usuario.", "SELF_DELETE_FORBIDDEN");

        var profile = await _db.UserLegacyAccountProfiles.IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.UserId == userId && !p.IsDeleted, ct);
        if (profile == null)
            return Result<bool>.Failure("Usuario no encontrado.", "NOT_FOUND");

        var actor = NormalizeActor(actorUser);
        if (string.Equals(profile.Username, actor, StringComparison.OrdinalIgnoreCase))
            return Result<bool>.Failure("No puede eliminar su propio usuario.", "SELF_DELETE_FORBIDDEN");

        profile.IsDeleted = true;
        profile.Status = "ELIMINADO";
        profile.DeletedAtUtc = DateTime.UtcNow;
        profile.DeletedBy = actor;

        var sysUser = await _db.SystemUsers.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted, ct);
        if (sysUser != null)
        {
            sysUser.IsDeleted = true;
            sysUser.IsActive = false;
            sysUser.DeletedAtUtc = DateTime.UtcNow;
            sysUser.DeletedBy = actor;
        }

        await _db.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
