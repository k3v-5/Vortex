using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateSecurityAndUserCredentialsService
{
    public async Task<Result<UserPasswordUpdateContextLegacyDto>> GetUserPasswordUpdateContextLegacyAsync(
        int companyId,
        int userId,
        bool isActorAdmin,
        bool isActorAdminVortex,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || userId <= 0)
            return Result<UserPasswordUpdateContextLegacyDto>.Failure("Empresa y usuario son requeridos.", "VALIDATION");

        var accountProfile = await _dbContext.UserLegacyAccountProfiles
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.UserId == userId && !p.IsDeleted, ct);

        var cred = await _dbContext.UserSecurityCredentials
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.UserId == userId && !c.IsDeleted, ct);

        if (accountProfile == null && cred == null)
            return Result<UserPasswordUpdateContextLegacyDto>.Failure("Usuario no encontrado para actualización de contraseña.", "NOT_FOUND");

        var secExt = await _dbContext.UserLegacySecurityExtensions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.UserId == userId && !s.IsDeleted, ct);

        var profilePref = await _dbContext.UserProfilePreferences
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.UserId == userId && !p.IsDeleted, ct);

        var domains = await ResolveCompanyAllowedEmailDomainsRawAsync(companyId, ct);

        return Result<UserPasswordUpdateContextLegacyDto>.Success(new UserPasswordUpdateContextLegacyDto(
            userId,
            companyId,
            accountProfile?.Username ?? cred?.Username ?? $"usuario_{userId}",
            accountProfile?.ProfileName ?? string.Empty,
            isActorAdminVortex || (secExt?.IsAdminVortex ?? false),
            isActorAdmin,
            accountProfile?.Email ?? profilePref?.Email ?? string.Empty,
            accountProfile?.IsEmailConfirmed ?? cred?.IsEmailConfirmed ?? false,
            accountProfile?.EmailConfirmedAtUtc,
            domains));
    }

    public async Task<Result<UpdatePasswordLegacyResultDto>> UpdatePasswordLegacyAsync(
        UpdatePasswordLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpdatePasswordLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<UpdatePasswordLegacyResultDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION");

        var accountProfile = await _dbContext.UserLegacyAccountProfiles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.UserId == request.TargetUserId && !p.IsDeleted, ct);
        var targetCred = await _dbContext.UserSecurityCredentials
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId && c.UserId == request.TargetUserId && !c.IsDeleted, ct);

        if (accountProfile == null && targetCred == null)
            return Result<UpdatePasswordLegacyResultDto>.Failure("Usuario objetivo no encontrado.", "NOT_FOUND");

        var verificationResult = await VerifyCurrentOrAdminPasswordAsync(request, targetCred, ct);
        if (!verificationResult.IsSuccess)
            return Result<UpdatePasswordLegacyResultDto>.Failure(verificationResult.Error, verificationResult.ErrorCode);

        var reused = await IsLegacyPasswordReusedAsync(request.CompanyId, request.TargetUserId, request.NewPassword, ct);
        if (reused)
            return Result<UpdatePasswordLegacyResultDto>.Failure(
                "No puede ingresar una contraseña que ya uso anteriormente!", "CONFLICT");

        var profileName = accountProfile?.ProfileName ?? string.Empty;
        var complexityError = await ValidateProfilePasswordComplexityAsync(
            request.CompanyId, accountProfile?.ProfileRoleId, profileName, request.NewPassword, ct);
        if (complexityError != null)
            return Result<UpdatePasswordLegacyResultDto>.Failure(complexityError, "VALIDATION");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var pbkdf2Hash = _passwordHasher.HashPassword(request.NewPassword);
        var username = accountProfile?.Username ?? targetCred?.Username ?? $"usuario_{request.TargetUserId}";

        if (targetCred != null)
        {
            var newSalt = Guid.NewGuid().ToString("N")[..16];
            targetCred.PasswordSalt = newSalt;
            targetCred.PasswordHash = SecurityHelper.ComputeSha256Hash($"{request.NewPassword}:{newSalt}");
            targetCred.LastPasswordChangedUtc = now;
            targetCred.MustChangePasswordOnLogin = false;
            targetCred.FailedLoginAttempts = 0;
            targetCred.IsLockedOut = false;
            targetCred.LockoutEndUtc = null;
            targetCred.UpdatedAtUtc = now;
            targetCred.UpdatedBy = actor;
        }

        var secExt = await _dbContext.UserLegacySecurityExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.CompanyId == request.CompanyId && s.UserId == request.TargetUserId && !s.IsDeleted, ct);
        if (secExt != null)
        {
            secExt.PasswordHash = pbkdf2Hash;
            secExt.IsTemporaryPassword = false;
            secExt.UpdatedAtUtc = now;
            secExt.UpdatedBy = actor;
        }

        var sysUser = await _dbContext.SystemUsers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Id == request.TargetUserId && !u.IsDeleted, ct);
        if (sysUser != null)
        {
            sysUser.PasswordHash = pbkdf2Hash;
            sysUser.LastLoginAtUtc = now;
            sysUser.UpdatedAtUtc = now;
            sysUser.UpdatedBy = actor;
        }

        _dbContext.UserPasswordHistoryLogs.Add(new UserPasswordHistoryLog
        {
            CompanyId = request.CompanyId,
            UserId = request.TargetUserId,
            Username = username,
            PasswordHash = pbkdf2Hash,
            CreatedAtUtc = now,
            CreatedBy = actor
        });

        await _dbContext.SaveChangesAsync(ct);

        return Result<UpdatePasswordLegacyResultDto>.Success(new UpdatePasswordLegacyResultDto(
            request.TargetUserId,
            username,
            profileName,
            now,
            "Clave guardada con éxito!"));
    }

    private async Task<Result<bool>> VerifyCurrentOrAdminPasswordAsync(
        UpdatePasswordLegacyRequest request,
        UserSecurityCredential? targetCred,
        CancellationToken ct)
    {
        if (request.IsActorAdminVortex)
            return Result<bool>.Success(true);

        var current = request.CurrentPassword ?? string.Empty;
        var verifierUserId = request.IsActorAdmin
            ? (request.ActorUserId ?? request.TargetUserId)
            : request.TargetUserId;

        var verifierCred = verifierUserId == request.TargetUserId
            ? targetCred
            : await _dbContext.UserSecurityCredentials
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId && c.UserId == verifierUserId && !c.IsDeleted, ct);

        var verifierExt = await _dbContext.UserLegacySecurityExtensions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.CompanyId == request.CompanyId && s.UserId == verifierUserId && !s.IsDeleted, ct);

        var verified = VerifyAnyStoredPassword(current, verifierCred, verifierExt);
        if (verified)
            return Result<bool>.Success(true);

        return request.IsActorAdmin
            ? Result<bool>.Failure("Para modificar la clave debe ingresar su clave de administrador.", "UNAUTHORIZED")
            : Result<bool>.Failure("Para modificar la clave debe ingresar correctamente la contraseña anterior.", "UNAUTHORIZED");
    }

    private bool VerifyAnyStoredPassword(
        string candidate,
        UserSecurityCredential? cred,
        UserLegacySecurityExtension? secExt)
    {
        if (secExt != null && !string.IsNullOrWhiteSpace(secExt.PasswordHash))
            return !string.IsNullOrWhiteSpace(candidate) && _passwordHasher.VerifyPassword(candidate, secExt.PasswordHash);

        if (cred != null && !string.IsNullOrWhiteSpace(cred.PasswordHash))
        {
            if (string.IsNullOrEmpty(cred.PasswordSalt) && _passwordHasher.VerifyPassword(candidate, cred.PasswordHash))
                return true;

            var expected = SecurityHelper.ComputeSha256Hash($"{candidate}:{cred.PasswordSalt}");
            return string.Equals(cred.PasswordHash, expected, StringComparison.OrdinalIgnoreCase);
        }

        return true;
    }

    private async Task<bool> IsLegacyPasswordReusedAsync(int companyId, int userId, string newPassword, CancellationToken ct)
    {
        var hashes = await _dbContext.UserPasswordHistoryLogs
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(h => h.CompanyId == companyId && h.UserId == userId && !h.IsDeleted)
            .OrderByDescending(h => h.CreatedAtUtc)
            .Select(h => h.PasswordHash)
            .ToListAsync(ct);

        return hashes.Any(hash => !string.IsNullOrWhiteSpace(hash) && _passwordHasher.VerifyPassword(newPassword, hash));
    }

    private async Task<string?> ValidateProfilePasswordComplexityAsync(
        int companyId,
        int? profileRoleId,
        string profileName,
        string password,
        CancellationToken ct)
    {
        SecurityProfileRole? role = null;
        if (profileRoleId.HasValue && profileRoleId.Value > 0)
        {
            role = await _dbContext.SecurityProfileRoles
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == profileRoleId.Value && !r.IsDeleted, ct);
        }
        else if (!string.IsNullOrWhiteSpace(profileName))
        {
            var norm = profileName.Trim().ToUpperInvariant();
            role = await _dbContext.SecurityProfileRoles
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.ProfileName.ToUpper() == norm && !r.IsDeleted, ct);
        }

        SecurityProfilePasswordPolicy? profilePolicy = role == null
            ? null
            : await _dbContext.SecurityProfilePasswordPolicies
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.SecurityProfileRoleId == role.Id && !p.IsDeleted, ct);

        if (profilePolicy == null)
        {
            var tenantPolicy = _policyProvider.GetPolicy<Domain.Policies.ICorporateSecurityAndUserCredentialsPolicy>(companyId);
            var (valid, reason) = tenantPolicy.ValidatePasswordComplexity(password, companyId);
            return valid ? null : reason;
        }

        if (profilePolicy.MinPasswordLength > password.Length)
            return $"La longitud para el Perfil {profileName} debe de ser de {profilePolicy.MinPasswordLength} caracteres como mínimo.";

        int digits = 0, lower = 0, upper = 0, special = 0;
        const string lowerChars = "abcdefghijklmnñopqrstuvwxyz";
        const string upperChars = "ABCDEFGHIJKLMNÑOPQRSTUVWXYZ";
        foreach (var ch in password)
        {
            if (ch >= '0' && ch <= '9') digits++;
            else if (lowerChars.Contains(ch)) lower++;
            else if (upperChars.Contains(ch)) upper++;
            else if (!char.IsWhiteSpace(ch)) special++;
        }

        if (profilePolicy.RequireNumericCount > 0 && profilePolicy.RequireNumericCount > digits)
            return $"Se requieren al menos {profilePolicy.RequireNumericCount} caracteres numéricos para el Perfil {profileName}.";
        if (profilePolicy.RequireLowercaseCount > 0 && profilePolicy.RequireLowercaseCount > lower)
            return $"Se requieren al menos {profilePolicy.RequireLowercaseCount} caracteres minúsculas para el Perfil {profileName}.";
        if (profilePolicy.RequireUppercaseCount > 0 && profilePolicy.RequireUppercaseCount > upper)
            return $"Se requieren al menos {profilePolicy.RequireUppercaseCount} caracteres mayúsculas para el Perfil {profileName}.";
        if (profilePolicy.RequireSpecialCount > 0 && profilePolicy.RequireSpecialCount > special)
            return $"Se requieren al menos {profilePolicy.RequireSpecialCount} caracteres especiales para el Perfil {profileName}.";

        return null;
    }
}
