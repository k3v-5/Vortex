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
    public async Task<Result<PricingSystemParameterCatalogsLegacyDto>> GetPricingSystemParameterCatalogsLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<PricingSystemParameterCatalogsLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var units = await _dbContext.LegacyMeasurementUnits
            .AsNoTracking()
            .Where(u => !u.IsDeleted && u.Status == "ACTIVO" && (u.CompanyId == null || u.CompanyId == companyId))
            .OrderBy(u => u.Code)
            .Select(u => new PricingLookupOptionLegacyDto(u.Id, u.Code, u.Description))
            .ToListAsync(cancellationToken);

        IReadOnlyList<PricingLookupOptionLegacyDto> parameterTypes =
        [
            new(1, "FIJO", "Costo Fijo"),
            new(2, "RUTA", "Factor por Ruta"),
            new(3, "TIEMPO", "Factor por Tiempo"),
            new(4, "OPERATIVO", "Operativo")
        ];

        IReadOnlyList<PricingLookupOptionLegacyDto> parameterSubTypes =
        [
            new(1, "KMS", "Kilometros"),
            new(2, "HRS", "Horas"),
            new(3, "CARGA", "Carga / Descarga"),
            new(4, "GENERAL", "General")
        ];

        return Result<PricingSystemParameterCatalogsLegacyDto>.Success(
            new PricingSystemParameterCatalogsLegacyDto(units, parameterTypes, parameterSubTypes));
    }

    public async Task<Result<IReadOnlyList<PricingSystemParameterExtendedLegacyDto>>> ListPricingSystemParametersExtendedLegacyAsync(
        int companyId,
        string? code = null,
        string? name = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PricingSystemParameterExtendedLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        await EnsureDefaultPricingSystemParametersSeededAsync(companyId, cancellationToken);

        var query = _dbContext.PricingSystemParameterExtendedRecords
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted && p.StatusReg == 1);

        if (!string.IsNullOrWhiteSpace(code))
        {
            string trimmedCode = code.Trim();
            query = query.Where(p => p.Code.Contains(trimmedCode));
        }

        if (!string.IsNullOrWhiteSpace(name))
        {
            string trimmedName = name.Trim();
            query = query.Where(p => p.Name.Contains(trimmedName));
        }

        var rows = await query
            .OrderBy(p => p.Id)
            .Select(p => MapPricingSystemParameterDto(p))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<PricingSystemParameterExtendedLegacyDto>>.Success(rows);
    }

    public async Task<Result<PricingSystemParameterExtendedLegacyDto>> SavePricingSystemParameterExtendedLegacyAsync(
        int companyId,
        SavePricingSystemParameterExtendedRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        var effectiveRequest = request with
        {
            CompanyId = companyId > 0 ? companyId : request.CompanyId,
            User = string.IsNullOrWhiteSpace(user) ? request.User : user.Trim()
        };

        var validation = await new SavePricingSystemParameterExtendedRequestValidator().ValidateAsync(effectiveRequest, cancellationToken);
        if (!validation.IsValid)
            return Result<PricingSystemParameterExtendedLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        string normalizedCode = effectiveRequest.Code.Trim().ToUpperInvariant();
        bool duplicateCode = await _dbContext.PricingSystemParameterExtendedRecords
            .AsNoTracking()
            .AnyAsync(
                p => p.CompanyId == effectiveRequest.CompanyId &&
                     !p.IsDeleted &&
                     p.StatusReg == 1 &&
                     p.Code.ToUpper() == normalizedCode &&
                     p.Id != effectiveRequest.Id,
                cancellationToken);

        if (duplicateCode)
            return Result<PricingSystemParameterExtendedLegacyDto>.Failure("Ya existe un parámetro con ese código en la empresa.", "BUSINESS_RULE");

        var now = DateTime.UtcNow;
        var actor = effectiveRequest.User.Trim();
        PricingSystemParameterExtendedRecord entity;

        if (effectiveRequest.Id > 0)
        {
            var existing = await _dbContext.PricingSystemParameterExtendedRecords
                .FirstOrDefaultAsync(p => p.CompanyId == effectiveRequest.CompanyId && p.Id == effectiveRequest.Id && !p.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<PricingSystemParameterExtendedLegacyDto>.Failure("Parámetro de pricing no encontrado.", "NOT_FOUND");

            if (!existing.IsEditable)
                return Result<PricingSystemParameterExtendedLegacyDto>.Failure("Los parámetros predeterminados del sistema no son editables.", "BUSINESS_RULE");

            ApplySystemParameterValues(existing, effectiveRequest, normalizedCode);
            existing.UpdatedBy = actor;
            existing.UpdatedAtUtc = now;
            entity = existing;
        }
        else
        {
            entity = new PricingSystemParameterExtendedRecord
            {
                CompanyId = effectiveRequest.CompanyId,
                IsDefaultConfig = false,
                IsEditable = true,
                StatusReg = 1,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            ApplySystemParameterValues(entity, effectiveRequest, normalizedCode);
            _dbContext.PricingSystemParameterExtendedRecords.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<PricingSystemParameterExtendedLegacyDto>.Success(MapPricingSystemParameterDto(entity));
    }

    public async Task<Result<string>> DeletePricingSystemParameterExtendedLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificador y empresa son requeridos.", "VALIDATION_ERROR");

        var entity = await _dbContext.PricingSystemParameterExtendedRecords
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == id && !p.IsDeleted && p.StatusReg == 1, cancellationToken);

        if (entity == null)
            return Result<string>.Failure("Parámetro de pricing no encontrado.", "NOT_FOUND");

        if (!entity.IsEditable)
            return Result<string>.Failure("Los parámetros predeterminados del sistema no se pueden eliminar.", "BUSINESS_RULE");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.StatusReg = 4;
        entity.IsDeleted = true;
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = now;
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Eliminado con exito");
    }

    private async Task EnsureDefaultPricingSystemParametersSeededAsync(int companyId, CancellationToken cancellationToken)
    {
        var existingCodes = await _dbContext.PricingSystemParameterExtendedRecords
            .IgnoreQueryFilters()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted)
            .Select(p => p.Code)
            .ToListAsync(cancellationToken);

        var now = DateTime.UtcNow;
        var toAdd = new List<PricingSystemParameterExtendedRecord>();

        if (!existingCodes.Contains("KMS_RUTA"))
        {
            toAdd.Add(new PricingSystemParameterExtendedRecord
            {
                CompanyId = companyId,
                Code = "KMS_RUTA",
                Name = "Kilometros de Ruta",
                Description = "Parametro base del sistema para calculo por distancia de ruta.",
                ParameterTypeId = 2,
                ParameterSubTypeId = 1,
                IsRequired = true,
                DivideRouteKmsFactor = 1m,
                IsDefaultConfig = true,
                IsEditable = false,
                StatusReg = 1,
                CreatedBy = "SYSTEM",
                CreatedAtUtc = now
            });
        }

        if (!existingCodes.Contains("HRS_RUTA"))
        {
            toAdd.Add(new PricingSystemParameterExtendedRecord
            {
                CompanyId = companyId,
                Code = "HRS_RUTA",
                Name = "Horas de Ruta",
                Description = "Parametro base del sistema para calculo por tiempo de recorrido.",
                ParameterTypeId = 3,
                ParameterSubTypeId = 2,
                IsRequired = true,
                DivideRouteHrsFactor = 1m,
                IsDefaultConfig = true,
                IsEditable = false,
                StatusReg = 1,
                CreatedBy = "SYSTEM",
                CreatedAtUtc = now
            });
        }

        if (toAdd.Count > 0)
        {
            _dbContext.PricingSystemParameterExtendedRecords.AddRange(toAdd);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private static void ApplySystemParameterValues(
        PricingSystemParameterExtendedRecord target,
        SavePricingSystemParameterExtendedRequest req,
        string normalizedCode)
    {
        target.Code = normalizedCode;
        target.Name = req.Name.Trim();
        target.Description = req.Description.Trim();
        target.MeasurementUnitId = req.MeasurementUnitId;
        target.FinalMeasurementUnitId = req.FinalMeasurementUnitId;
        target.ParameterTypeId = req.ParameterTypeId;
        target.ParameterSubTypeId = req.ParameterSubTypeId;
        target.IsRequired = req.IsRequired;
        target.SumLoadFactor = req.SumLoadFactor;
        target.SumUnloadFactor = req.SumUnloadFactor;
        target.DivideRouteKmsFactor = req.DivideRouteKmsFactor;
        target.DivideRouteHrsFactor = req.DivideRouteHrsFactor;
        target.HideInQuotation = req.HideInQuotation;
        target.TrailerMode = req.TrailerMode;
        target.CalculationRule = req.CalculationRule.Trim();
        target.StatusReg = 1;
    }

    private static PricingSystemParameterExtendedLegacyDto MapPricingSystemParameterDto(PricingSystemParameterExtendedRecord p) =>
        new(
            p.Id,
            p.CompanyId,
            p.Code,
            p.Name,
            p.Description,
            p.MeasurementUnitId,
            p.FinalMeasurementUnitId,
            p.ParameterTypeId,
            p.ParameterSubTypeId,
            p.IsRequired,
            p.SumLoadFactor,
            p.SumUnloadFactor,
            p.DivideRouteKmsFactor,
            p.DivideRouteHrsFactor,
            p.IsDefaultConfig,
            p.IsEditable,
            p.HideInQuotation,
            p.TrailerMode,
            p.CalculationRule,
            p.StatusReg);
}
