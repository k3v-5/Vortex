using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ImssIdse.DTOs;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ImssIdseAndUserSecurityService
{
    public async Task<Result<PagedResult<AppUserDto>>> GetAppUsersPagedAsync(
        int companyId,
        string? role,
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = _dbContext.AppUserSecurityProfiles
            .AsNoTracking()
            .Where(u => companyId == 0 || u.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(role))
            query = query.Where(u => u.ProfileRole == role);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.ToLower();
            query = query.Where(u => u.Username.ToLower().Contains(s) || u.FullName.ToLower().Contains(s) || u.Email.ToLower().Contains(s));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(u => u.Username)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new AppUserDto(
                u.Id,
                u.CompanyId,
                u.Username,
                u.Email,
                u.FullName,
                u.ProfileRole,
                u.IsActive,
                u.PasswordExpiresAtUtc,
                u.MustChangePassword,
                u.RequiresTwoFactor,
                u.LastLoginUtc,
                u.DepartmentName,
                u.LinkedWorkerId
            ))
            .ToListAsync(ct);

        return new PagedResult<AppUserDto>(items, total, pageNumber, pageSize);
    }

    public async Task<Result<AppUserDto>> GetAppUserByIdAsync(int id, CancellationToken ct = default)
    {
        var u = await _dbContext.AppUserSecurityProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (u == null)
            return Result<AppUserDto>.Failure("Usuario no encontrado.", "NOT_FOUND");

        var dto = new AppUserDto(
            u.Id,
            u.CompanyId,
            u.Username,
            u.Email,
            u.FullName,
            u.ProfileRole,
            u.IsActive,
            u.PasswordExpiresAtUtc,
            u.MustChangePassword,
            u.RequiresTwoFactor,
            u.LastLoginUtc,
            u.DepartmentName,
            u.LinkedWorkerId
        );

        return dto;
    }

    public async Task<Result<AppUserDto>> CreateOrUpdateAppUserAsync(
        CreateOrUpdateAppUserRequest request,
        string user,
        CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<IImssIdseAndUserSecurityPolicy>(request.CompanyId);
        var expiryDays = policy.GetPasswordExpiryDays(request.CompanyId);

        AppUserSecurityProfile profile;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _dbContext.AppUserSecurityProfiles.FirstOrDefaultAsync(u => u.Id == request.Id.Value, ct);
            if (existing == null)
                return Result<AppUserDto>.Failure("El usuario especificado no existe.", "NOT_FOUND");

            profile = existing;
            profile.Email = request.Email;
            profile.FullName = request.FullName;
            profile.ProfileRole = request.ProfileRole;
            profile.DepartmentName = request.DepartmentName;
            profile.LinkedWorkerId = request.LinkedWorkerId;
            profile.RequiresTwoFactor = request.RequiresTwoFactor;
            profile.IsActive = request.IsActive;
            profile.UpdatedAtUtc = DateTime.UtcNow;
            profile.UpdatedBy = user;

            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                profile.PasswordHash = SecurityHelper.ComputeSha256Hash(request.Password);
                profile.PasswordExpiresAtUtc = DateTime.UtcNow.AddDays(expiryDays);
                profile.MustChangePassword = false;
            }
        }
        else
        {
            var exists = await _dbContext.AppUserSecurityProfiles
                .AnyAsync(u => (request.CompanyId == 0 || u.CompanyId == request.CompanyId) && u.Username.ToLower() == request.Username.ToLower(), ct);

            if (exists)
                return Result<AppUserDto>.Failure("El nombre de usuario ya se encuentra registrado.", "DUPLICATE_USERNAME");

            var pass = !string.IsNullOrWhiteSpace(request.Password) ? request.Password : "VortexInitial2026!";
            profile = new AppUserSecurityProfile
            {
                CompanyId = request.CompanyId,
                Username = request.Username,
                Email = request.Email,
                FullName = request.FullName,
                ProfileRole = request.ProfileRole,
                DepartmentName = request.DepartmentName,
                LinkedWorkerId = request.LinkedWorkerId,
                RequiresTwoFactor = request.RequiresTwoFactor,
                IsActive = request.IsActive,
                PasswordHash = SecurityHelper.ComputeSha256Hash(pass),
                PasswordExpiresAtUtc = DateTime.UtcNow.AddDays(expiryDays),
                MustChangePassword = true,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.AppUserSecurityProfiles.Add(profile);
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = new AppUserDto(
            profile.Id,
            profile.CompanyId,
            profile.Username,
            profile.Email,
            profile.FullName,
            profile.ProfileRole,
            profile.IsActive,
            profile.PasswordExpiresAtUtc,
            profile.MustChangePassword,
            profile.RequiresTwoFactor,
            profile.LastLoginUtc,
            profile.DepartmentName,
            profile.LinkedWorkerId
        );

        return dto;
    }

    public async Task<Result<bool>> ToggleUserActiveStatusAsync(int id, string user, CancellationToken ct = default)
    {
        var profile = await _dbContext.AppUserSecurityProfiles.FirstOrDefaultAsync(u => u.Id == id, ct);
        if (profile == null)
            return Result<bool>.Failure("Usuario no encontrado.", "NOT_FOUND");

        profile.IsActive = !profile.IsActive;
        profile.UpdatedAtUtc = DateTime.UtcNow;
        profile.UpdatedBy = user;

        await _dbContext.SaveChangesAsync(ct);
        return profile.IsActive;
    }
}
