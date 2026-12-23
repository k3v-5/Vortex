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
    public async Task<Result<List<ModuleDynamicGridColumnConfigLegacyDto>>> ListModuleDynamicGridColumnsLegacyAsync(
        int companyId,
        string? moduleName = null,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var query = _dbContext.ModuleDynamicGridColumnConfigRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId);

        if (!string.IsNullOrWhiteSpace(moduleName))
        {
            var mod = moduleName.Trim().ToLowerInvariant();
            query = query.Where(x => x.ModuleName.ToLower() == mod);
        }

        var rows = await query
            .OrderBy(x => x.ModuleName)
            .ThenBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .ToListAsync(ct);

        return Result<List<ModuleDynamicGridColumnConfigLegacyDto>>.Success(rows.Select(MapDynamicGridColDto).ToList());
    }

    public async Task<Result<ModuleDynamicGridColumnConfigLegacyDto>> UpsertModuleDynamicGridColumnLegacyAsync(
        UpsertModuleDynamicGridColumnLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertModuleDynamicGridColumnLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ModuleDynamicGridColumnConfigLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var mod = request.ModuleName.Trim();
        var colKey = request.ColumnKey.Trim();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _dbContext.ModuleDynamicGridColumnConfigRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.ModuleName == mod && x.ColumnKey == colKey, ct);

        if (entity == null)
        {
            entity = new ModuleDynamicGridColumnConfigRecord
            {
                CompanyId = companyId,
                ModuleName = mod,
                ColumnKey = colKey,
                ComponentNameText = request.ComponentNameText.Trim(),
                IsVisible = request.IsVisible,
                DisplayOrder = request.DisplayOrder,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.ModuleDynamicGridColumnConfigRecords.Add(entity);
        }
        else
        {
            entity.ComponentNameText = request.ComponentNameText.Trim();
            entity.IsVisible = request.IsVisible;
            entity.DisplayOrder = request.DisplayOrder;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<ModuleDynamicGridColumnConfigLegacyDto>.Success(MapDynamicGridColDto(entity));
    }

    public async Task<Result<ModuleDynamicGridColumnConfigLegacyDto>> ToggleModuleDynamicGridColumnVisibilityLegacyAsync(
        ToggleModuleDynamicGridColumnVisibilityLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ToggleModuleDynamicGridColumnVisibilityLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ModuleDynamicGridColumnConfigLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var entity = await _dbContext.ModuleDynamicGridColumnConfigRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == request.ColumnConfigId, ct);
        if (entity == null)
            return Result<ModuleDynamicGridColumnConfigLegacyDto>.Failure("Columna dinámica no encontrada.", "NOT_FOUND");

        entity.IsVisible = request.IsVisible;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<ModuleDynamicGridColumnConfigLegacyDto>.Success(MapDynamicGridColDto(entity));
    }

    public async Task<Result<ModuleDynamicGridColumnConfigLegacyDto>> UpdateModuleDynamicGridColumnLabelLegacyAsync(
        UpdateModuleDynamicGridColumnLabelLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpdateModuleDynamicGridColumnLabelLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ModuleDynamicGridColumnConfigLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var entity = await _dbContext.ModuleDynamicGridColumnConfigRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == request.ColumnConfigId, ct);
        if (entity == null)
            return Result<ModuleDynamicGridColumnConfigLegacyDto>.Failure("Columna dinámica no encontrada.", "NOT_FOUND");

        entity.ComponentNameText = request.ComponentNameText.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<ModuleDynamicGridColumnConfigLegacyDto>.Success(MapDynamicGridColDto(entity));
    }

    private static ModuleDynamicGridColumnConfigLegacyDto MapDynamicGridColDto(ModuleDynamicGridColumnConfigRecord x) => new(
        x.Id, x.CompanyId, x.ModuleName, x.ColumnKey, x.ComponentNameText, x.IsVisible, x.DisplayOrder);
}
