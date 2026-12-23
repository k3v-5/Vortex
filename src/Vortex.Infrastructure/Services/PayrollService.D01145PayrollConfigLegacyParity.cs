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

public partial class PayrollService
{
    public async Task<Result<List<CompanyPayrollConfigSettingLegacyDto>>> ListCompanyPayrollConfigSettingsLegacyAsync(
        int companyId,
        string? configType = null,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = ResolveCompanyId(companyId > 0 ? companyId : null);
        var query = _dbContext.CompanyPayrollConfigSettingRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId);

        if (!string.IsNullOrWhiteSpace(configType))
        {
            var typeNorm = configType.Trim().ToUpperInvariant();
            query = query.Where(x => x.ConfigType == typeNorm);
        }

        var rows = await query
            .OrderBy(x => x.ConfigType)
            .ThenBy(x => x.DisplayOrder)
            .ThenBy(x => x.ItemCode)
            .ToListAsync(ct);

        return Result<List<CompanyPayrollConfigSettingLegacyDto>>.Success(rows.Select(MapPayrollConfigDto).ToList());
    }

    public async Task<Result<CompanyPayrollConfigSettingLegacyDto>> UpsertCompanyPayrollConfigSettingLegacyAsync(
        UpsertCompanyPayrollConfigSettingLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertCompanyPayrollConfigSettingLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CompanyPayrollConfigSettingLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = ResolveCompanyId(request.CompanyId > 0 ? request.CompanyId : null);
        var typeNorm = request.ConfigType.Trim().ToUpperInvariant();
        var codeNorm = request.ItemCode.Trim().ToUpperInvariant();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _dbContext.CompanyPayrollConfigSettingRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.ConfigType == typeNorm && x.ItemCode == codeNorm, ct);

        if (entity == null)
        {
            entity = new CompanyPayrollConfigSettingRecord
            {
                CompanyId = companyId,
                ConfigType = typeNorm,
                ItemCode = codeNorm,
                ItemName = request.ItemName.Trim(),
                IsEnabled = request.IsEnabled,
                DisplayOrder = request.DisplayOrder,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.CompanyPayrollConfigSettingRecords.Add(entity);
        }
        else
        {
            entity.ItemName = request.ItemName.Trim();
            entity.IsEnabled = request.IsEnabled;
            entity.DisplayOrder = request.DisplayOrder;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<CompanyPayrollConfigSettingLegacyDto>.Success(MapPayrollConfigDto(entity));
    }

    public async Task<Result<CompanyPayrollConfigSettingLegacyDto>> ToggleCompanyPayrollConfigSettingLegacyAsync(
        ToggleCompanyPayrollConfigSettingLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ToggleCompanyPayrollConfigSettingLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CompanyPayrollConfigSettingLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = ResolveCompanyId(request.CompanyId > 0 ? request.CompanyId : null);
        var entity = await _dbContext.CompanyPayrollConfigSettingRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == request.SettingId, ct);
        if (entity == null)
            return Result<CompanyPayrollConfigSettingLegacyDto>.Failure("Configuración de nómina no encontrada.", "NOT_FOUND");

        entity.IsEnabled = request.IsEnabled;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<CompanyPayrollConfigSettingLegacyDto>.Success(MapPayrollConfigDto(entity));
    }

    private static CompanyPayrollConfigSettingLegacyDto MapPayrollConfigDto(CompanyPayrollConfigSettingRecord x) => new(
        x.Id, x.CompanyId, x.ConfigType, x.ItemCode, x.ItemName, x.IsEnabled, x.DisplayOrder);
}
