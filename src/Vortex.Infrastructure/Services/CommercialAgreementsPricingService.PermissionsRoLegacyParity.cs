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

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<IReadOnlyList<PricingAuthHierarchyUserOptionLegacyDto>>> GetPricingAuthUsersLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PricingAuthHierarchyUserOptionLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var users = await _dbContext.SystemUsers
            .AsNoTracking()
            .Where(u => !u.IsDeleted && u.IsActive && (u.DefaultCompanyId == companyId || u.IsSuperAdmin))
            .OrderBy(u => u.FullName)
            .ThenBy(u => u.Username)
            .Select(u => new PricingAuthHierarchyUserOptionLegacyDto(u.Id, u.Username, u.FullName))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<PricingAuthHierarchyUserOptionLegacyDto>>.Success(users);
    }

    public async Task<Result<IReadOnlyList<PricingAuthHierarchyPermissionLegacyDto>>> ListPricingAuthPermissionsLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PricingAuthHierarchyPermissionLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var rows = await (
            from p in _dbContext.PricingAuthorizationHierarchyPermissionRecords.AsNoTracking()
            join u in _dbContext.SystemUsers.AsNoTracking() on p.UserId equals u.Id
            where p.CompanyId == companyId && !p.IsDeleted && p.StatusReg == 1
            orderby p.AllowedValue, p.Id
            select new PricingAuthHierarchyPermissionLegacyDto(
                p.Id,
                p.CompanyId,
                p.UserId,
                u.Username,
                u.FullName,
                p.AllowedValue,
                p.Observations,
                p.StatusReg)
        ).ToListAsync(cancellationToken);

        return Result<IReadOnlyList<PricingAuthHierarchyPermissionLegacyDto>>.Success(rows);
    }

    public async Task<Result<PricingAuthHierarchyPermissionLegacyDto>> SavePricingAuthPermissionLegacyAsync(
        int companyId,
        SavePricingAuthPermissionLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        var effectiveRequest = request with
        {
            CompanyId = companyId > 0 ? companyId : request.CompanyId,
            User = string.IsNullOrWhiteSpace(user) ? request.User : user.Trim()
        };

        var validation = await new SavePricingAuthPermissionLegacyRequestValidator().ValidateAsync(effectiveRequest, cancellationToken);
        if (!validation.IsValid)
            return Result<PricingAuthHierarchyPermissionLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var targetUser = await _dbContext.SystemUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == effectiveRequest.UserId && !u.IsDeleted && u.IsActive, cancellationToken);

        if (targetUser == null)
            return Result<PricingAuthHierarchyPermissionLegacyDto>.Failure("Usuario seleccionado no encontrado o inactivo.", "NOT_FOUND");

        bool duplicate = await _dbContext.PricingAuthorizationHierarchyPermissionRecords
            .AsNoTracking()
            .AnyAsync(
                p => p.CompanyId == effectiveRequest.CompanyId &&
                     !p.IsDeleted &&
                     p.StatusReg == 1 &&
                     p.UserId == effectiveRequest.UserId &&
                     p.Id != effectiveRequest.Id,
                cancellationToken);

        if (duplicate)
            return Result<PricingAuthHierarchyPermissionLegacyDto>.Failure("El usuario ya cuenta con un permiso de autorización configurado.", "BUSINESS_RULE");

        var now = DateTime.UtcNow;
        var actor = effectiveRequest.User.Trim();
        PricingAuthorizationHierarchyPermissionRecord entity;

        if (effectiveRequest.Id > 0)
        {
            var existing = await _dbContext.PricingAuthorizationHierarchyPermissionRecords
                .FirstOrDefaultAsync(p => p.CompanyId == effectiveRequest.CompanyId && p.Id == effectiveRequest.Id && !p.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<PricingAuthHierarchyPermissionLegacyDto>.Failure("Permiso de autorización no encontrado.", "NOT_FOUND");

            existing.UserId = effectiveRequest.UserId;
            existing.AllowedValue = effectiveRequest.AllowedValue;
            existing.Observations = effectiveRequest.Observations.Trim();
            existing.StatusReg = 1;
            existing.UpdatedBy = actor;
            existing.UpdatedAtUtc = now;
            entity = existing;
        }
        else
        {
            entity = new PricingAuthorizationHierarchyPermissionRecord
            {
                CompanyId = effectiveRequest.CompanyId,
                UserId = effectiveRequest.UserId,
                AllowedValue = effectiveRequest.AllowedValue,
                Observations = effectiveRequest.Observations.Trim(),
                StatusReg = 1,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _dbContext.PricingAuthorizationHierarchyPermissionRecords.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<PricingAuthHierarchyPermissionLegacyDto>.Success(new PricingAuthHierarchyPermissionLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.UserId,
            targetUser.Username,
            targetUser.FullName,
            entity.AllowedValue,
            entity.Observations,
            entity.StatusReg));
    }

    public async Task<Result<string>> DeletePricingAuthPermissionLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificador y empresa son requeridos.", "VALIDATION_ERROR");

        var entity = await _dbContext.PricingAuthorizationHierarchyPermissionRecords
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == id && !p.IsDeleted && p.StatusReg == 1, cancellationToken);

        if (entity == null)
            return Result<string>.Failure("Permiso de autorización no encontrado.", "NOT_FOUND");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.StatusReg = 4;
        entity.IsDeleted = true;
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = now;
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Eliminado correctamente");
    }
}
