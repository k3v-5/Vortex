using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.Authorization.DTOs;
using Vortex.Application.Features.Identity.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

/// <summary>
/// Authoritative implementation of RBAC & Multitenancy Administration - User Operations.
/// </summary>
public partial class RbacAdministrationService : IRbacAdministrationService
{
    private readonly VortexDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IPermissionService _permissionService;
    private readonly ILogger<RbacAdministrationService> _logger;
    private readonly ICurrentUserContext? _currentUserContext;

    public RbacAdministrationService(
        VortexDbContext dbContext,
        IPasswordHasher passwordHasher,
        IPermissionService permissionService,
        ILogger<RbacAdministrationService> logger,
        ICurrentUserContext? currentUserContext = null)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _permissionService = permissionService ?? throw new ArgumentNullException(nameof(permissionService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _currentUserContext = currentUserContext;
    }

    public async Task<Result<IReadOnlyList<SystemUserSummaryDto>>> GetUsersAsync(int? companyId = null, CancellationToken ct = default)
    {
        var callerScope = await EnsureAuthenticatedAndResolveCallerCompaniesAsync(ct);
        if (callerScope.IsFailure)
            return Result<IReadOnlyList<SystemUserSummaryDto>>.Failure(callerScope.Error, callerScope.ErrorCode);

        var callerCompanies = callerScope.Value;
        var usersQuery = _dbContext.SystemUsers
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(u => !u.IsDeleted);

        if (!IsCallerSuperAdmin)
        {
            if (companyId.HasValue && companyId.Value > 0 && !callerCompanies.Contains(companyId.Value))
                return Result<IReadOnlyList<SystemUserSummaryDto>>.Failure("No tiene acceso a la empresa solicitada.", ForbiddenErrorCode);

            var targetCompanyFilter = companyId.HasValue && companyId.Value > 0
                ? new HashSet<int> { companyId.Value }
                : callerCompanies;

            var scopedUserIds = await _dbContext.UserCompanyAccesses
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(uca => targetCompanyFilter.Contains(uca.CompanyId) && uca.IsActive && !uca.IsDeleted)
                .Select(uca => uca.UserId)
                .Distinct()
                .ToListAsync(ct);

            usersQuery = usersQuery.Where(u => !u.IsSuperAdmin && scopedUserIds.Contains(u.Id));
        }
        else if (companyId.HasValue && companyId.Value > 0)
        {
            var userIdsWithAccess = await _dbContext.UserCompanyAccesses
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(uca => uca.CompanyId == companyId.Value && uca.IsActive && !uca.IsDeleted)
                .Select(uca => uca.UserId)
                .ToListAsync(ct);

            usersQuery = usersQuery.Where(u => u.IsSuperAdmin || userIdsWithAccess.Contains(u.Id));
        }

        var users = await usersQuery.OrderBy(u => u.Username).ToListAsync(ct);
        var allCompanyAccesses = await _dbContext.UserCompanyAccesses
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(uca => uca.IsActive && !uca.IsDeleted)
            .ToListAsync(ct);

        var allRoles = await _dbContext.SecurityRoles
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => r.IsActive && !r.IsDeleted)
            .ToDictionaryAsync(r => r.Id, r => r.Code, ct);

        var allRoleAssignments = await _dbContext.UserRoleAssignments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(ura => !ura.IsDeleted)
            .ToListAsync(ct);

        var allCompanies = await _dbContext.Companies
            .IgnoreQueryFilters()
            .AsNoTracking()
            .ToDictionaryAsync(c => c.Id, c => c.BusinessName, ct);

        var result = users.Select(u =>
        {
            var userRoles = allRoleAssignments
                .Where(ra => ra.UserId == u.Id && allRoles.ContainsKey(ra.RoleId))
                .Select(ra => allRoles[ra.RoleId])
                .Distinct()
                .ToList();

            if (u.IsSuperAdmin && !userRoles.Contains("SUPER_ADMIN", StringComparer.OrdinalIgnoreCase))
            {
                userRoles.Insert(0, "SUPER_ADMIN");
            }

            var companyIds = allCompanyAccesses
                .Where(ca => ca.UserId == u.Id)
                .Select(ca => ca.CompanyId)
                .Distinct()
                .ToList();

            string defaultCompName = allCompanies.TryGetValue(u.DefaultCompanyId, out var cn) ? cn : $"Empresa {u.DefaultCompanyId}";

            return new SystemUserSummaryDto(
                u.Id,
                u.Username,
                u.Email,
                u.FullName,
                u.DefaultCompanyId,
                defaultCompName,
                u.IsSuperAdmin,
                u.IsActive,
                u.IsLockedOut,
                u.LastLoginAtUtc,
                userRoles,
                companyIds
            );
        }).ToList();

        return Result<IReadOnlyList<SystemUserSummaryDto>>.Success(result);
    }

    public async Task<Result<SystemUserDetailDto>> GetUserByIdAsync(int id, CancellationToken ct = default)
    {
        var callerScope = await EnsureAuthenticatedAndResolveCallerCompaniesAsync(ct);
        if (callerScope.IsFailure)
            return Result<SystemUserDetailDto>.Failure(callerScope.Error, callerScope.ErrorCode);

        var user = await _dbContext.SystemUsers
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted, ct);

        if (user == null)
            return Result<SystemUserDetailDto>.Failure("Usuario no encontrado.", "USER_NOT_FOUND");

        var accessCheck = await EnsureCanManageTargetUserAsync(user, callerScope.Value, requireFullScopeOwnership: false, ct);
        if (accessCheck.IsFailure)
            return Result<SystemUserDetailDto>.Failure(accessCheck.Error, accessCheck.ErrorCode);

        var companies = await _dbContext.Companies
            .IgnoreQueryFilters()
            .AsNoTracking()
            .ToDictionaryAsync(c => c.Id, ct);

        var roles = await _dbContext.SecurityRoles
            .IgnoreQueryFilters()
            .AsNoTracking()
            .ToDictionaryAsync(r => r.Id, ct);

        var accesses = await _dbContext.UserCompanyAccesses
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(uca => uca.UserId == id && !uca.IsDeleted)
            .Select(uca => new UserCompanyAccessItemDto(
                uca.Id,
                uca.UserId,
                uca.CompanyId,
                companies.ContainsKey(uca.CompanyId) ? companies[uca.CompanyId].BusinessName : $"Empresa {uca.CompanyId}",
                companies.ContainsKey(uca.CompanyId) ? companies[uca.CompanyId].Rfc : "",
                uca.IsActive
            )).ToListAsync(ct);

        var roleAssignments = await _dbContext.UserRoleAssignments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(ura => ura.UserId == id && !ura.IsDeleted)
            .Select(ura => new UserRoleAssignmentDto(
                ura.Id,
                ura.UserId,
                ura.RoleId,
                roles.ContainsKey(ura.RoleId) ? roles[ura.RoleId].Code : "UNKNOWN",
                roles.ContainsKey(ura.RoleId) ? roles[ura.RoleId].NameEs : "Rol Desconocido",
                ura.CompanyId,
                ura.CompanyId.HasValue && companies.ContainsKey(ura.CompanyId.Value) ? companies[ura.CompanyId.Value].BusinessName : null
            )).ToListAsync(ct);

        string defaultCompName = companies.TryGetValue(user.DefaultCompanyId, out var dc) ? dc.BusinessName : $"Empresa {user.DefaultCompanyId}";

        var detail = new SystemUserDetailDto(
            user.Id,
            user.Username,
            user.Email,
            user.FullName,
            user.DefaultCompanyId,
            defaultCompName,
            user.IsSuperAdmin,
            user.IsActive,
            user.IsLockedOut,
            user.LockoutEndUtc,
            user.LastLoginAtUtc,
            user.CreatedAtUtc,
            accesses,
            roleAssignments
        );

        return Result<SystemUserDetailDto>.Success(detail);
    }

    public async Task<Result<SystemUserDetailDto>> CreateUserAsync(CreateSystemUserCommand command, CancellationToken ct = default)
    {
        var callerScope = await EnsureAuthenticatedAndResolveCallerCompaniesAsync(ct);
        if (callerScope.IsFailure)
            return Result<SystemUserDetailDto>.Failure(callerScope.Error, callerScope.ErrorCode);

        if (command.IsSuperAdmin && !IsCallerSuperAdmin)
            return Result<SystemUserDetailDto>.Failure("Solo un Super Administrador puede crear usuarios SuperAdmin.", ForbiddenErrorCode);

        if (string.IsNullOrWhiteSpace(command.Username))
            return Result<SystemUserDetailDto>.Failure("El nombre de usuario es obligatorio.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(command.Password) || command.Password.Length < 8)
            return Result<SystemUserDetailDto>.Failure("La contraseña es obligatoria y debe tener al menos 8 caracteres.", "VALIDATION_ERROR");

        int effectiveDefaultCompanyId = command.DefaultCompanyId > 0 ? command.DefaultCompanyId : 1;
        var companyIds = (command.CompanyIds ?? new List<int>()).Distinct().ToList();
        if (!companyIds.Contains(effectiveDefaultCompanyId))
        {
            companyIds.Add(effectiveDefaultCompanyId);
        }

        var companiesScopeCheck = ValidateCompaniesSubset(companyIds, callerScope.Value);
        if (companiesScopeCheck.IsFailure)
            return Result<SystemUserDetailDto>.Failure(companiesScopeCheck.Error, companiesScopeCheck.ErrorCode);

        var rolesScopeCheck = await ValidateRoleAssignmentsScopeAsync(command.Roles, callerScope.Value, ct);
        if (rolesScopeCheck.IsFailure)
            return Result<SystemUserDetailDto>.Failure(rolesScopeCheck.Error, rolesScopeCheck.ErrorCode);

        string normalizedUsername = command.Username.Trim().ToLowerInvariant();
        bool exists = await _dbContext.SystemUsers
            .IgnoreQueryFilters()
            .AnyAsync(u => u.Username.ToLower() == normalizedUsername && !u.IsDeleted, ct);

        if (exists)
            return Result<SystemUserDetailDto>.Failure($"El usuario '{command.Username}' ya existe en el sistema.", "USER_ALREADY_EXISTS");

        var user = new SystemUser(
            0,
            normalizedUsername,
            command.Email.Trim(),
            command.FullName.Trim(),
            _passwordHasher.HashPassword(command.Password),
            effectiveDefaultCompanyId,
            command.IsSuperAdmin,
            isActive: true
        );

        _dbContext.SystemUsers.Add(user);
        await _dbContext.SaveChangesAsync(ct);

        foreach (var cId in companyIds)
        {
            _dbContext.UserCompanyAccesses.Add(new UserCompanyAccess(0, user.Id, cId, true));
        }

        if (command.Roles != null && command.Roles.Count > 0)
        {
            foreach (var r in command.Roles)
            {
                _dbContext.UserRoleAssignments.Add(new UserRoleAssignment(0, user.Id, r.RoleId, r.CompanyId));
            }
        }

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Usuario {Username} creado exitosamente con ID {UserId}.", user.Username, user.Id);

        return await GetUserByIdAsync(user.Id, ct);
    }

    public async Task<Result<SystemUserDetailDto>> UpdateUserAsync(int id, UpdateSystemUserCommand command, CancellationToken ct = default)
    {
        var callerScope = await EnsureAuthenticatedAndResolveCallerCompaniesAsync(ct);
        if (callerScope.IsFailure)
            return Result<SystemUserDetailDto>.Failure(callerScope.Error, callerScope.ErrorCode);

        var user = await _dbContext.SystemUsers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted, ct);

        if (user == null)
            return Result<SystemUserDetailDto>.Failure("Usuario no encontrado.", "USER_NOT_FOUND");

        var accessCheck = await EnsureCanManageTargetUserAsync(user, callerScope.Value, requireFullScopeOwnership: true, ct);
        if (accessCheck.IsFailure)
            return Result<SystemUserDetailDto>.Failure(accessCheck.Error, accessCheck.ErrorCode);

        if (command.IsSuperAdmin && !IsCallerSuperAdmin)
            return Result<SystemUserDetailDto>.Failure("Solo un Super Administrador puede otorgar privilegios SuperAdmin.", ForbiddenErrorCode);

        if (!IsCallerSuperAdmin && command.DefaultCompanyId > 0 && !callerScope.Value.Contains(command.DefaultCompanyId))
            return Result<SystemUserDetailDto>.Failure("No puede asignar una empresa predeterminada fuera de su alcance.", ForbiddenErrorCode);

        user.Email = command.Email.Trim();
        user.FullName = command.FullName.Trim();
        user.DefaultCompanyId = command.DefaultCompanyId > 0 ? command.DefaultCompanyId : user.DefaultCompanyId;
        user.IsSuperAdmin = IsCallerSuperAdmin ? command.IsSuperAdmin : user.IsSuperAdmin;
        user.IsActive = command.IsActive;
        user.UpdatedAtUtc = DateTime.UtcNow;
        user.UpdatedBy = CallerActorName;

        await _dbContext.SaveChangesAsync(ct);
        await _permissionService.InvalidateUserCacheAsync(user.Id, null, ct);

        return await GetUserByIdAsync(user.Id, ct);
    }

    public async Task<Result<bool>> DeleteUserAsync(int id, CancellationToken ct = default)
    {
        var callerScope = await EnsureAuthenticatedAndResolveCallerCompaniesAsync(ct);
        if (callerScope.IsFailure)
            return Result<bool>.Failure(callerScope.Error, callerScope.ErrorCode);

        var user = await _dbContext.SystemUsers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted, ct);

        if (user == null)
            return Result<bool>.Failure("Usuario no encontrado.", "USER_NOT_FOUND");

        var accessCheck = await EnsureCanManageTargetUserAsync(user, callerScope.Value, requireFullScopeOwnership: true, ct);
        if (accessCheck.IsFailure)
            return Result<bool>.Failure(accessCheck.Error, accessCheck.ErrorCode);

        if (user.IsSuperAdmin && await _dbContext.SystemUsers.IgnoreQueryFilters().CountAsync(u => u.IsSuperAdmin && !u.IsDeleted, ct) <= 1)
        {
            return Result<bool>.Failure("No se puede eliminar el único Super Administrador del sistema.", "CANNOT_DELETE_LAST_ADMIN");
        }

        user.IsDeleted = true;
        user.DeletedAtUtc = DateTime.UtcNow;
        user.DeletedBy = CallerActorName;
        user.IsActive = false;

        await _dbContext.SaveChangesAsync(ct);
        await _permissionService.InvalidateUserCacheAsync(user.Id, null, ct);

        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> ResetUserPasswordAsync(int id, AdminResetUserPasswordCommand command, CancellationToken ct = default)
    {
        var callerScope = await EnsureAuthenticatedAndResolveCallerCompaniesAsync(ct);
        if (callerScope.IsFailure)
            return Result<bool>.Failure(callerScope.Error, callerScope.ErrorCode);

        if (string.IsNullOrWhiteSpace(command.NewPassword) || command.NewPassword.Length < 8)
            return Result<bool>.Failure("La nueva contraseña debe tener al menos 8 caracteres.", "INVALID_PASSWORD");

        var user = await _dbContext.SystemUsers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted, ct);

        if (user == null)
            return Result<bool>.Failure("Usuario no encontrado.", "USER_NOT_FOUND");

        var accessCheck = await EnsureCanManageTargetUserAsync(user, callerScope.Value, requireFullScopeOwnership: true, ct);
        if (accessCheck.IsFailure)
            return Result<bool>.Failure(accessCheck.Error, accessCheck.ErrorCode);

        user.PasswordHash = _passwordHasher.HashPassword(command.NewPassword);
        user.FailedLoginCount = 0;
        user.LockoutEndUtc = null;
        user.UpdatedAtUtc = DateTime.UtcNow;
        user.UpdatedBy = CallerActorName;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
