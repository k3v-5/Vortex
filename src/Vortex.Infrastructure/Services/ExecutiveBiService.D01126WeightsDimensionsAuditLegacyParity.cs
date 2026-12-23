using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ExecutiveBiService
{
    public async Task<Result<PagedResult<WeightsDimensionsAuditDto>>> ListWeightsDimensionsAuditsLegacyAsync(
        int companyId,
        WeightsDimensionsAuditFilterDto filter,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.Nom012WeightsAndDimensionsAuditRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == companyId && !r.IsDeleted);

            if (filter.UnitId.HasValue && filter.UnitId.Value > 0)
            {
                query = query.Where(r => r.UnitId == filter.UnitId.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.ConfigurationType))
            {
                query = query.Where(r => r.ConfigurationType == filter.ConfigurationType.Trim());
            }

            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                query = query.Where(r => r.Status == filter.Status.Trim());
            }

            if (filter.StartDate.HasValue)
            {
                query = query.Where(r => r.AuditDate >= filter.StartDate.Value);
            }

            if (filter.EndDate.HasValue)
            {
                query = query.Where(r => r.AuditDate <= filter.EndDate.Value);
            }

            var totalCount = await query.CountAsync(ct);
            var page = filter.Page > 0 ? filter.Page : 1;
            var pageSize = filter.PageSize > 0 ? filter.PageSize : 25;

            var items = await query
                .OrderByDescending(r => r.AuditDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new WeightsDimensionsAuditDto(
                    r.Id,
                    r.CompanyId,
                    r.Folio,
                    r.UnitId,
                    r.Trailer1Id,
                    r.Trailer2Id,
                    r.DollyId,
                    r.ConfigurationType,
                    r.GrossWeightKg,
                    r.AllowedWeightKg,
                    r.WeightOverloadKg,
                    r.TotalLengthMeters,
                    r.AllowedLengthMeters,
                    r.LengthExcessMeters,
                    r.AuditDate,
                    r.AuditLocation,
                    r.InspectorName,
                    r.Status,
                    r.FineAmount,
                    r.Notes
                ))
                .ToListAsync(ct);

            return Result<PagedResult<WeightsDimensionsAuditDto>>.Success(
                new PagedResult<WeightsDimensionsAuditDto>(items, totalCount, page, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing NOM-012 weights and dimensions audits for CompanyId {CompanyId}", companyId);
            return Result<PagedResult<WeightsDimensionsAuditDto>>.Failure("Error al consultar auditorías de pesos y dimensiones NOM-012.");
        }
    }

    public async Task<Result<WeightsDimensionsAuditDto>> CreateWeightsDimensionsAuditLegacyAsync(
        int companyId,
        CreateWeightsDimensionsAuditRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            var configVal = await ValidateNom012ConfigurationLegacyAsync(
                request.ConfigurationType,
                request.GrossWeightKg,
                request.TotalLengthMeters,
                ct);

            var allowedWeight = configVal.Value?.AllowedWeightKg ?? 46500m;
            var allowedLength = configVal.Value?.AllowedLengthMeters ?? 23.00m;

            var overloadKg = Math.Max(0m, request.GrossWeightKg - allowedWeight);
            var excessLength = Math.Max(0m, request.TotalLengthMeters - allowedLength);

            string status = "CUMPLE";
            decimal fineAmount = 0m;

            if (overloadKg > 0m && excessLength > 0m)
            {
                status = "INFRACCION";
                fineAmount = (overloadKg * 0.15m) + (excessLength * 250m);
            }
            else if (overloadKg > 0m)
            {
                status = "EXCESO_PESO";
                fineAmount = overloadKg * 0.15m;
            }
            else if (excessLength > 0m)
            {
                status = "EXCESO_DIMENSION";
                fineAmount = excessLength * 250m;
            }

            var record = new Nom012WeightsAndDimensionsAuditRecord
            {
                CompanyId = companyId,
                Folio = request.Folio.Trim(),
                UnitId = request.UnitId,
                Trailer1Id = request.Trailer1Id,
                Trailer2Id = request.Trailer2Id,
                DollyId = request.DollyId,
                ConfigurationType = request.ConfigurationType.Trim().ToUpperInvariant(),
                GrossWeightKg = request.GrossWeightKg,
                AllowedWeightKg = allowedWeight,
                WeightOverloadKg = overloadKg,
                TotalLengthMeters = request.TotalLengthMeters,
                AllowedLengthMeters = allowedLength,
                LengthExcessMeters = excessLength,
                AuditDate = request.AuditDate,
                AuditLocation = request.AuditLocation?.Trim() ?? string.Empty,
                InspectorName = request.InspectorName?.Trim() ?? string.Empty,
                Status = status,
                FineAmount = fineAmount,
                Notes = request.Notes?.Trim() ?? string.Empty,
                CreatedBy = username,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.Nom012WeightsAndDimensionsAuditRecords.Add(record);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new WeightsDimensionsAuditDto(
                record.Id,
                record.CompanyId,
                record.Folio,
                record.UnitId,
                record.Trailer1Id,
                record.Trailer2Id,
                record.DollyId,
                record.ConfigurationType,
                record.GrossWeightKg,
                record.AllowedWeightKg,
                record.WeightOverloadKg,
                record.TotalLengthMeters,
                record.AllowedLengthMeters,
                record.LengthExcessMeters,
                record.AuditDate,
                record.AuditLocation,
                record.InspectorName,
                record.Status,
                record.FineAmount,
                record.Notes
            );

            return Result<WeightsDimensionsAuditDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating NOM-012 audit record for CompanyId {CompanyId}, UnitId {UnitId}", companyId, request.UnitId);
            return Result<WeightsDimensionsAuditDto>.Failure("Error al registrar auditoría de pesos y dimensiones NOM-012.");
        }
    }

    public Task<Result<Nom012ConfigValidationDto>> ValidateNom012ConfigurationLegacyAsync(
        string configType,
        decimal grossWeightKg,
        decimal totalLengthMeters,
        CancellationToken ct = default)
    {
        var normalizedConfig = (configType ?? string.Empty).Trim().ToUpperInvariant();

        decimal allowedWeightKg;
        decimal allowedLengthMeters;
        bool isAllowedOnRoad = true;

        switch (normalizedConfig)
        {
            case "T3S2":
                allowedWeightKg = 46500m;
                allowedLengthMeters = 23.00m;
                break;
            case "T3S3":
                allowedWeightKg = 54000m;
                allowedLengthMeters = 23.00m;
                break;
            case "T3S2R4":
                allowedWeightKg = 66500m;
                allowedLengthMeters = 31.00m;
                break;
            case "T3S2R2":
                allowedWeightKg = 58500m;
                allowedLengthMeters = 31.00m;
                break;
            case "T2S1":
                allowedWeightKg = 27500m;
                allowedLengthMeters = 15.00m;
                break;
            case "C2":
                allowedWeightKg = 17500m;
                allowedLengthMeters = 14.00m;
                break;
            case "C3":
                allowedWeightKg = 26000m;
                allowedLengthMeters = 14.00m;
                break;
            default:
                allowedWeightKg = 40000m;
                allowedLengthMeters = 21.00m;
                isAllowedOnRoad = false;
                break;
        }

        var result = new Nom012ConfigValidationDto(
            normalizedConfig,
            allowedWeightKg,
            allowedLengthMeters,
            isAllowedOnRoad);

        return Task.FromResult(Result<Nom012ConfigValidationDto>.Success(result));
    }
}
