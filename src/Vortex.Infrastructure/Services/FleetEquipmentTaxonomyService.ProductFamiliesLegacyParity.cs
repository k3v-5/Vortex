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

public partial class FleetEquipmentTaxonomyService
{
    public async Task<Result<IReadOnlyList<ProductFamilyLegacyDto>>> GetProductFamiliesLegacyAsync(
        int companyId,
        int? id = null,
        CancellationToken ct = default)
    {
        var query = _dbContext.ProductFamilies
            .AsNoTracking()
            .Where(f => f.CompanyId == companyId && !f.IsDeleted);
        if (id.HasValue && id.Value > 0)
            query = query.Where(f => f.Id == id.Value);

        var families = await query.OrderBy(f => f.Name).ToListAsync(ct);
        var ids = families.Select(f => f.Id).ToList();
        var exts = await _dbContext.ProductFamilyLegacyExtensions
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && ids.Contains(e.ProductFamilyId) && !e.IsDeleted)
            .ToDictionaryAsync(e => e.ProductFamilyId, ct);

        var result = families.Select(f =>
        {
            exts.TryGetValue(f.Id, out var ext);
            return MapFamilyLegacyDto(f, ext, string.Empty);
        }).ToList();

        return Result<IReadOnlyList<ProductFamilyLegacyDto>>.Success(result);
    }

    public async Task<Result<ProductFamilyLegacyDto>> SaveProductFamilyLegacyAsync(
        SaveProductFamilyLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || string.IsNullOrWhiteSpace(request.Name))
            return Result<ProductFamilyLegacyDto>.Failure("No se pudo guardar, por favor contacte a soporte");

        if (request.Id > 0 && request.ParentFamilyId == request.Id)
            return Result<ProductFamilyLegacyDto>.Failure("Una familia no puede ser su propia familia padre.");

        var normalizedCode = (request.Code ?? string.Empty).Trim().ToUpperInvariant();
        if (!string.IsNullOrWhiteSpace(normalizedCode))
        {
            var duplicate = await _dbContext.ProductFamilies.AnyAsync(
                f => f.CompanyId == request.CompanyId && f.Code == normalizedCode && f.Id != request.Id && !f.IsDeleted, ct);
            if (duplicate)
                return Result<ProductFamilyLegacyDto>.Failure("No se pudo guardar, por favor contacte a soporte");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var rawCategory = (request.CategoryCode ?? string.Empty).Trim();
        var category = rawCategory == "0" || rawCategory == "-1" ? string.Empty : rawCategory.ToUpperInvariant();

        ProductFamily entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.ProductFamilies
                .FirstOrDefaultAsync(f => f.CompanyId == request.CompanyId && f.Id == request.Id && !f.IsDeleted, ct);
            if (existing == null)
                return Result<ProductFamilyLegacyDto>.Failure("No se pudo guardar, por favor contacte a soporte");
            entity = existing;
        }
        else
        {
            entity = new ProductFamily
            {
                CompanyId = request.CompanyId,
                IsActive = true,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.ProductFamilies.Add(entity);
        }

        entity.Name = request.Name.Trim().ToUpperInvariant();
        entity.Code = normalizedCode;
        entity.ClassificationGroup = string.IsNullOrWhiteSpace(request.FamilyType) ? "GENERAL" : request.FamilyType.Trim().ToUpperInvariant();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        var ext = await _dbContext.ProductFamilyLegacyExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.ProductFamilyId == entity.Id && !e.IsDeleted, ct);
        if (ext == null)
        {
            ext = new ProductFamilyLegacyExtension
            {
                CompanyId = request.CompanyId,
                ProductFamilyId = entity.Id,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.ProductFamilyLegacyExtensions.Add(ext);
        }

        ext.FamilyType = (request.FamilyType ?? string.Empty).Trim().ToUpperInvariant();
        ext.ParentFamilyId = request.ParentFamilyId > 0 ? request.ParentFamilyId : 0;
        ext.CategoryCode = category;
        ext.PreventiveAccountingAccountId = request.PreventiveAccountingAccountId;
        ext.PreventiveAccountingAccountName = request.PreventiveAccountingAccountName?.Trim();
        ext.CorrectiveAccountingAccountId = request.CorrectiveAccountingAccountId;
        ext.CorrectiveAccountingAccountName = request.CorrectiveAccountingAccountName?.Trim();
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<ProductFamilyLegacyDto>.Success(MapFamilyLegacyDto(entity, ext, "Guardado Correctamente"));
    }

    public async Task<Result<string>> DeleteProductFamilyLegacyAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken ct = default)
    {
        var family = await _dbContext.ProductFamilies
            .FirstOrDefaultAsync(f => f.CompanyId == companyId && f.Id == id && !f.IsDeleted, ct);
        if (family == null)
            return Result<string>.Failure("No se pudo eliminar, por favor contacte a soporte");

        var hasChildren = await _dbContext.ProductFamilyLegacyExtensions
            .AnyAsync(e => e.CompanyId == companyId && e.ParentFamilyId == id && e.ProductFamilyId != id && !e.IsDeleted, ct);
        if (hasChildren)
            return Result<string>.Failure("No se pudo eliminar, por favor contacte a soporte");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        family.IsActive = false;
        family.IsDeleted = true;
        family.DeletedAtUtc = DateTime.UtcNow;
        family.DeletedBy = actor;

        var ext = await _dbContext.ProductFamilyLegacyExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.ProductFamilyId == id && !e.IsDeleted, ct);
        if (ext != null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = DateTime.UtcNow;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Eliminado Correctamente");
    }

    private static ProductFamilyLegacyDto MapFamilyLegacyDto(ProductFamily f, ProductFamilyLegacyExtension? ext, string message) =>
        new(
            f.Id,
            f.CompanyId,
            f.Code,
            f.Name,
            ext?.FamilyType ?? f.ClassificationGroup,
            ext?.ParentFamilyId ?? 0,
            ext?.CategoryCode ?? string.Empty,
            ext?.PreventiveAccountingAccountId ?? 0,
            ext?.PreventiveAccountingAccountName,
            ext?.CorrectiveAccountingAccountId ?? 0,
            ext?.CorrectiveAccountingAccountName,
            message);
}
