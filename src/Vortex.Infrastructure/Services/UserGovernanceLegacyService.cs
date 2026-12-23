using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.Interfaces;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class UserGovernanceLegacyService : IUserGovernanceLegacyService
{
    private readonly VortexDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<UserGovernanceLegacyService> _logger;
    private readonly IValidator<SaveUserExpenseComplementRequest> _expenseValidator;
    private readonly IValidator<SaveUserLegacyV1Request> _userV1Validator;
    private readonly IValidator<SaveUserLegacyV2Request> _userV2Validator;
    private readonly IValidator<SaveDistributorPortalCredentialRequest> _distributorValidator;

    public UserGovernanceLegacyService(
        VortexDbContext db,
        IPasswordHasher passwordHasher,
        ILogger<UserGovernanceLegacyService> logger,
        IValidator<SaveUserExpenseComplementRequest> expenseValidator,
        IValidator<SaveUserLegacyV1Request> userV1Validator,
        IValidator<SaveUserLegacyV2Request> userV2Validator,
        IValidator<SaveDistributorPortalCredentialRequest> distributorValidator)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _logger = logger;
        _expenseValidator = expenseValidator;
        _userV1Validator = userV1Validator;
        _userV2Validator = userV2Validator;
        _distributorValidator = distributorValidator;
    }

    private static string NormalizeActor(string? actor) =>
        string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();

    private async Task<(SecurityProfilePasswordPolicy Policy, int? ProfileRoleId)> ResolveProfilePolicyAsync(
        int companyId,
        int? profileRoleId,
        string profileName,
        CancellationToken ct)
    {
        SecurityProfileRole? role = null;
        if (profileRoleId.HasValue && profileRoleId.Value > 0)
        {
            role = await _db.SecurityProfileRoles
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == profileRoleId.Value && !r.IsDeleted, ct);
        }

        if (role == null && !string.IsNullOrWhiteSpace(profileName))
        {
            var normalized = profileName.Trim().ToUpperInvariant();
            role = await _db.SecurityProfileRoles
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => r.CompanyId == companyId && !r.IsDeleted &&
                    (r.ProfileCode.ToUpper() == normalized || r.ProfileName.ToUpper() == normalized), ct);
        }

        if (role != null)
        {
            var policy = await _db.SecurityProfilePasswordPolicies
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.SecurityProfileRoleId == role.Id && !p.IsDeleted, ct);
            if (policy != null)
                return (policy, role.Id);
        }

        return (new SecurityProfilePasswordPolicy
        {
            CompanyId = companyId,
            MinPasswordLength = 6,
            RequireUppercaseCount = 0,
            RequireLowercaseCount = 0,
            RequireNumericCount = 0,
            RequireSpecialCount = 0,
            PasswordExpiryDays = 30
        }, role?.Id ?? profileRoleId);
    }

    private static string? ValidatePasswordComplexity(string password, SecurityProfilePasswordPolicy policy)
    {
        var minLen = policy.MinPasswordLength > 0 ? policy.MinPasswordLength : 6;
        if (password.Length < minLen)
            return $"La contraseña debe tener al menos {minLen} caracteres.";

        int upper = 0, lower = 0, digit = 0, special = 0;
        foreach (var ch in password)
        {
            if (char.IsUpper(ch)) upper++;
            else if (char.IsLower(ch)) lower++;
            else if (char.IsDigit(ch)) digit++;
            else special++;
        }

        if (upper < policy.RequireUppercaseCount)
            return $"La contraseña requiere al menos {policy.RequireUppercaseCount} mayúscula(s).";
        if (lower < policy.RequireLowercaseCount)
            return $"La contraseña requiere al menos {policy.RequireLowercaseCount} minúscula(s).";
        if (digit < policy.RequireNumericCount)
            return $"La contraseña requiere al menos {policy.RequireNumericCount} número(s).";
        if (special < policy.RequireSpecialCount)
            return $"La contraseña requiere al menos {policy.RequireSpecialCount} carácter(es) especial(es).";

        return null;
    }

    private async Task<bool> IsPasswordReusedAsync(int companyId, int userId, string plainPassword, CancellationToken ct)
    {
        var history = await _db.UserPasswordHistoryLogs
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(h => h.CompanyId == companyId && h.UserId == userId && !h.IsDeleted)
            .OrderByDescending(h => h.CreatedAtUtc)
            .Select(h => h.PasswordHash)
            .ToListAsync(ct);

        foreach (var hash in history)
        {
            if (!string.IsNullOrEmpty(hash) && _passwordHasher.VerifyPassword(plainPassword, hash))
                return true;
        }
        return false;
    }

    private async Task<bool> IsActorAdminVortexAsync(int companyId, string actor, CancellationToken ct)
    {
        var norm = actor.Trim().ToUpperInvariant();
        if (norm == "ADMIN" || norm == "SYSTEM")
            return true;

        var secExt = await _db.UserLegacySecurityExtensions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Join(
                _db.UserLegacyAccountProfiles.IgnoreQueryFilters().AsNoTracking(),
                s => new { s.CompanyId, s.UserId },
                p => new { p.CompanyId, p.UserId },
                (s, p) => new { s.IsAdminVortex, p.CompanyId, p.Username, p.IsDeleted })
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && !x.IsDeleted && x.Username.ToUpper() == norm, ct);

        if (secExt != null && secExt.IsAdminVortex)
            return true;

        var sysUser = await _db.SystemUsers
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => !u.IsDeleted && u.Username.ToUpper() == norm, ct);

        return sysUser != null && sysUser.IsSuperAdmin;
    }

    private static UserOperationalFlagsPayload DefaultDispatchFlags() =>
        new(false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false);

    private static UserFinanceFlagsPayload DefaultFinanceFlags() =>
        new(false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false);

    private static UserBillingAutoReportPayload DefaultBillingFlags() =>
        new(false, false, false, false, false, false, false, false, false, false, false, false, false, string.Empty, string.Empty, string.Empty);
}
