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
    public async Task<Result<bool>> UpdateCompanyCoreIdentityLegacyAsync(
        UpdateCompanyCoreIdentityLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpdateCompanyCoreIdentityLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<bool>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var company = await _dbContext.Companies
            .Include(c => c.BillingConfig)
            .FirstOrDefaultAsync(c => !c.IsDeleted && c.Id == companyId, ct);
        if (company == null)
            return Result<bool>.Failure("Empresa no encontrada.", "NOT_FOUND");

        var rfc = request.Rfc.Trim().ToUpperInvariant();
        if (rfc.Length != 12 && rfc.Length != 13)
            return Result<bool>.Failure("El RFC capturado no es válido.", "INVALID_RFC");

        company.TradeName = request.ShortName.Trim();
        company.BusinessName = request.BusinessName.Trim();
        company.Rfc = rfc;
        company.UpdatedAtUtc = DateTime.UtcNow;
        company.UpdatedBy = request.User.Trim();

        if (company.BillingConfig != null)
        {
            if (!string.IsNullOrWhiteSpace(request.PrimaryEmail))
                company.BillingConfig.PrimaryContactEmail = request.PrimaryEmail.Trim();
            if (!string.IsNullOrWhiteSpace(request.PrimaryPhone))
                company.BillingConfig.PrimaryContactPhone = request.PrimaryPhone.Trim();
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<List<CompanyPaymentCutoffDayLegacyDto>>> ListCompanyPaymentCutoffDaysLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var rows = await _dbContext.CompanyPaymentCutoffDayRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);

        return Result<List<CompanyPaymentCutoffDayLegacyDto>>.Success(rows.Select(MapCutoffDayDto).ToList());
    }

    public async Task<Result<CompanyPaymentCutoffDayLegacyDto>> AddCompanyPaymentCutoffDayLegacyAsync(
        AddCompanyPaymentCutoffDayLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new AddCompanyPaymentCutoffDayLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CompanyPaymentCutoffDayLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var dayNorm = request.CutoffDayName.Trim().ToUpperInvariant();
        var ruleNorm = request.RuleName?.Trim() ?? string.Empty;

        var existing = await _dbContext.CompanyPaymentCutoffDayRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId)
            .ToListAsync(ct);

        if (existing.Any(x => string.Equals(x.CutoffDayName, dayNorm, StringComparison.OrdinalIgnoreCase)))
            return Result<CompanyPaymentCutoffDayLegacyDto>.Failure("El día ya ha sido agregado anteriormente.", "DUPLICATE_CUTOFF_DAY");

        if (existing.Count == 0 && !string.IsNullOrWhiteSpace(ruleNorm))
            return Result<CompanyPaymentCutoffDayLegacyDto>.Failure("El primer día para agregar debe ser sin regla.", "FIRST_DAY_MUST_HAVE_NO_RULE");

        var entity = new CompanyPaymentCutoffDayRecord
        {
            CompanyId = companyId,
            CutoffDayName = dayNorm,
            RuleName = ruleNorm,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.User.Trim()
        };

        _dbContext.CompanyPaymentCutoffDayRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<CompanyPaymentCutoffDayLegacyDto>.Success(MapCutoffDayDto(entity));
    }

    public async Task<Result<bool>> DeleteCompanyPaymentCutoffDayLegacyAsync(
        int companyId,
        int cutoffDayId,
        string user,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var allDays = await _dbContext.CompanyPaymentCutoffDayRecords
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId)
            .ToListAsync(ct);

        var target = allDays.FirstOrDefault(x => x.Id == cutoffDayId);
        if (target == null)
            return Result<bool>.Failure("Día corte de pago no encontrado.", "NOT_FOUND");

        var remaining = allDays.Where(x => x.Id != cutoffDayId).ToList();
        if (string.IsNullOrWhiteSpace(target.RuleName)
            && remaining.Count > 0
            && !remaining.Any(x => string.IsNullOrWhiteSpace(x.RuleName)))
        {
            return Result<bool>.Failure("No es posible eliminar este día. Debe existir un día sin regla.", "RULELESS_DAY_REQUIRED");
        }

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        target.IsDeleted = true;
        target.DeletedAtUtc = nowUtc;
        target.DeletedBy = actor;
        target.UpdatedAtUtc = nowUtc;
        target.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<List<CompanyUnitMileageTypeLegacyDto>>> ListCompanyUnitMileageTypesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var rows = await _dbContext.CompanyUnitMileageTypeConfigRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId)
            .OrderBy(x => x.UnitType)
            .ThenBy(x => x.MileageType)
            .ToListAsync(ct);

        return Result<List<CompanyUnitMileageTypeLegacyDto>>.Success(rows.Select(MapMileageTypeDto).ToList());
    }

    public async Task<Result<CompanyUnitMileageTypeLegacyDto>> AddCompanyUnitMileageTypeLegacyAsync(
        AddCompanyUnitMileageTypeLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new AddCompanyUnitMileageTypeLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CompanyUnitMileageTypeLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var kmType = request.MileageType.Trim();
        var unitType = request.UnitType.Trim();
        var subType = request.UnitSubtype?.Trim() ?? string.Empty;

        var dup = await _dbContext.CompanyUnitMileageTypeConfigRecords
            .AsNoTracking()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == companyId
                && x.MileageType == kmType && x.UnitType == unitType && x.UnitSubtype == subType, ct);
        if (dup)
            return Result<CompanyUnitMileageTypeLegacyDto>.Failure("La relación de tipo de kilometraje ya existe para esta unidad.", "DUPLICATE_MILEAGE_TYPE");

        var entity = new CompanyUnitMileageTypeConfigRecord
        {
            CompanyId = companyId,
            MileageType = kmType,
            UnitType = unitType,
            UnitSubtype = subType,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.User.Trim()
        };

        _dbContext.CompanyUnitMileageTypeConfigRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<CompanyUnitMileageTypeLegacyDto>.Success(MapMileageTypeDto(entity));
    }

    public async Task<Result<bool>> DeleteCompanyUnitMileageTypeLegacyAsync(
        int companyId,
        int mileageTypeId,
        string user,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var entity = await _dbContext.CompanyUnitMileageTypeConfigRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId && x.Id == mileageTypeId, ct);
        if (entity == null)
            return Result<bool>.Failure("No se pudo Eliminar el registro", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.IsDeleted = true;
        entity.DeletedAtUtc = nowUtc;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<CompanyFrontendColorLegacyDto>> UpdateCompanyFrontendColorLegacyAsync(
        UpdateCompanyFrontendColorLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpdateCompanyFrontendColorLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CompanyFrontendColorLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var code = request.Code.Trim().ToUpperInvariant();
        var color = request.ColorHex.Trim();
        var paramKey = $"FRONTEND_COLOR_{code}";

        await UpsertCompanyParamAsync(companyId, paramKey, $"Color UI {code}", color, "UI_THEME", request.User.Trim(), ct);
        await _dbContext.SaveChangesAsync(ct);
        return Result<CompanyFrontendColorLegacyDto>.Success(new CompanyFrontendColorLegacyDto(companyId, code, color));
    }

    public async Task<Result<bool>> UpdateCompanyStampingAndCcpLegacyAsync(
        UpdateCompanyStampingAndCcpLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpdateCompanyStampingAndCcpLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<bool>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var actor = request.User.Trim();

        await UpsertCompanyParamAsync(companyId, "PAC_PROVIDER", "Proveedor PAC", request.PacProvider.Trim(), "TIMBRADO", actor, ct);
        await UpsertCompanyParamAsync(companyId, "STAMPING_VERSION", "Versión Timbrado", request.StampingVersion.Trim(), "TIMBRADO", actor, ct);
        await UpsertCompanyParamAsync(companyId, "STAMPING_ENVIRONMENT", "Ambiente Timbrado", request.IsProduction ? "Produccion" : "Test", "TIMBRADO", actor, ct);
        await UpsertCompanyParamAsync(companyId, "VERSION_CCP", "Versión Carta Porte", request.CcpVersion.Trim(), "CARTA_PORTE", actor, ct);
        await UpsertCompanyParamAsync(companyId, "esMigracionCCP", "Migración CCP", request.IsCcpMigration ? "true" : "false", "CARTA_PORTE", actor, ct);
        await UpsertCompanyParamAsync(companyId, "sinConvivencia", "Sin Convivencia CCP", request.NoCoexistence ? "true" : "false", "CARTA_PORTE", actor, ct);

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private async Task UpsertCompanyParamAsync(int companyId, string key, string name, string value, string category, string actor, CancellationToken ct)
    {
        var existing = await _dbContext.CompanyParameterSettings
            .FirstOrDefaultAsync(p => !p.IsDeleted && p.CompanyId == companyId && p.ParameterKey == key, ct);
        var nowUtc = DateTime.UtcNow;
        if (existing == null)
        {
            _dbContext.CompanyParameterSettings.Add(new CompanyParameterSetting
            {
                CompanyId = companyId,
                ParameterKey = key,
                ParameterName = name,
                ParameterValue = value,
                Category = category,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            });
        }
        else
        {
            existing.ParameterValue = value;
            existing.UpdatedAtUtc = nowUtc;
            existing.UpdatedBy = actor;
        }
    }

    private static CompanyPaymentCutoffDayLegacyDto MapCutoffDayDto(CompanyPaymentCutoffDayRecord x) => new(
        x.Id, x.CompanyId, x.CutoffDayName, x.RuleName);

    private static CompanyUnitMileageTypeLegacyDto MapMileageTypeDto(CompanyUnitMileageTypeConfigRecord x) => new(
        x.Id, x.CompanyId, x.MileageType, x.UnitType, x.UnitSubtype);
}
