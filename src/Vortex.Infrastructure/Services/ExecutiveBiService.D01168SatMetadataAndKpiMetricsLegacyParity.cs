using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ExecutiveBiService
{
    public async Task<Result<SatDownloadedVoucherMetadataSummaryLegacyDto>> QuerySatVoucherMetadataLegacyAsync(
        int companyId,
        string? filter = null,
        string? satStatus = null,
        string? voucherType = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SatDownloadedVoucherMetadataSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.SatDownloadedVoucherMetadataRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim();
            query = query.Where(x =>
                x.Uuid.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.IssuerRfc.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.IssuerName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.ReceiverRfc.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(satStatus) && !string.Equals(satStatus, "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var status = satStatus.Trim().ToUpperInvariant();
            query = query.Where(x => x.SatStatus == status);
        }

        if (!string.IsNullOrWhiteSpace(voucherType) && !string.Equals(voucherType, "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var vt = voucherType.Trim().ToUpperInvariant();
            query = query.Where(x => x.VoucherType == vt);
        }

        var rows = await query.OrderByDescending(x => x.IssueDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        var items = rows.Select(MapSatMetadataDto).ToList();

        return Result<SatDownloadedVoucherMetadataSummaryLegacyDto>.Success(new SatDownloadedVoucherMetadataSummaryLegacyDto(
            items.Count,
            items.Where(i => i.SatStatus == "VIGENTE").Sum(i => i.TotalAmount),
            items.Where(i => i.SatStatus == "CANCELADO").Sum(i => i.TotalAmount),
            items));
    }

    public async Task<Result<SatDownloadedVoucherMetadataLegacyDto>> UpsertSatVoucherMetadataLegacyAsync(
        UpsertSatDownloadedVoucherMetadataLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertSatDownloadedVoucherMetadataLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<SatDownloadedVoucherMetadataLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var uuid = request.Uuid.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = await _dbContext.SatDownloadedVoucherMetadataRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Uuid == uuid, ct);

        if (entity == null)
        {
            entity = new SatDownloadedVoucherMetadataRecord
            {
                CompanyId = request.CompanyId,
                Uuid = uuid,
                CreatedBy = actor
            };
            _dbContext.SatDownloadedVoucherMetadataRecords.Add(entity);
        }

        entity.IssuerRfc = request.IssuerRfc.Trim().ToUpperInvariant();
        entity.IssuerName = request.IssuerName.Trim();
        entity.ReceiverRfc = request.ReceiverRfc.Trim().ToUpperInvariant();
        entity.IssueDateUtc = request.IssueDateUtc == default ? DateTime.UtcNow : request.IssueDateUtc;
        entity.TotalAmount = request.TotalAmount;
        entity.VoucherType = request.VoucherType.Trim().ToUpperInvariant();
        entity.SatStatus = request.SatStatus.Trim().ToUpperInvariant();
        entity.CancellationDateUtc = entity.SatStatus == "CANCELADO" ? (request.CancellationDateUtc ?? DateTime.UtcNow) : null;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<SatDownloadedVoucherMetadataLegacyDto>.Success(MapSatMetadataDto(entity));
    }

    public async Task<Result<ExecutiveKpiMetricCatalogResponseLegacyDto>> QueryExecutiveKpiMetricsLegacyAsync(
        int companyId,
        string? concept = null,
        int? year = null,
        int? month = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ExecutiveKpiMetricCatalogResponseLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var baseQuery = _dbContext.ExecutiveKpiMetricTargetRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        var years = await baseQuery.Select(x => x.TargetYear).Distinct().OrderByDescending(y => y).ToListAsync(ct);

        var query = baseQuery;
        if (!string.IsNullOrWhiteSpace(concept))
        {
            var term = concept.Trim();
            query = query.Where(x => x.Concept.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (year is > 0)
            query = query.Where(x => x.TargetYear == year.Value);

        if (month is > 0)
            query = query.Where(x => x.TargetMonth == month.Value);

        var rows = await query.OrderByDescending(x => x.TargetYear).ThenByDescending(x => x.TargetMonth).ThenBy(x => x.Concept).ToListAsync(ct);
        return Result<ExecutiveKpiMetricCatalogResponseLegacyDto>.Success(new ExecutiveKpiMetricCatalogResponseLegacyDto(
            years, rows.Select(MapKpiTargetDto).ToList()));
    }

    public async Task<Result<ExecutiveKpiMetricTargetLegacyDto>> GetExecutiveKpiMetricByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<ExecutiveKpiMetricTargetLegacyDto>.Failure("CompanyId y Id son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.ExecutiveKpiMetricTargetRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == id, ct);

        if (entity == null)
            return Result<ExecutiveKpiMetricTargetLegacyDto>.Failure($"Métrica KPI #{id} no encontrada.", "NOT_FOUND");

        return Result<ExecutiveKpiMetricTargetLegacyDto>.Success(MapKpiTargetDto(entity));
    }

    public async Task<Result<ExecutiveKpiMetricTargetLegacyDto>> SaveExecutiveKpiMetricTargetLegacyAsync(
        SaveExecutiveKpiMetricTargetLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveExecutiveKpiMetricTargetLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ExecutiveKpiMetricTargetLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var normalizedConcept = request.Concept.Trim();
        var duplicateExists = await _dbContext.ExecutiveKpiMetricTargetRecords
            .AnyAsync(x => !x.IsDeleted
                && x.CompanyId == request.CompanyId
                && x.TargetYear == request.TargetYear
                && x.TargetMonth == request.TargetMonth
                && x.Concept.Equals(normalizedConcept, StringComparison.OrdinalIgnoreCase)
                && x.Id != request.Id, ct);

        if (duplicateExists)
            return Result<ExecutiveKpiMetricTargetLegacyDto>.Failure("Ya existe una métrica registrada con el mismo concepto, mes y año.", "DUPLICATE_KPI_METRIC");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        ExecutiveKpiMetricTargetRecord entity;

        if (request.Id > 0)
        {
            var existing = await _dbContext.ExecutiveKpiMetricTargetRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);
            if (existing == null)
                return Result<ExecutiveKpiMetricTargetLegacyDto>.Failure($"Métrica KPI #{request.Id} no encontrada.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new ExecutiveKpiMetricTargetRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = actor
            };
            _dbContext.ExecutiveKpiMetricTargetRecords.Add(entity);
        }

        entity.Concept = normalizedConcept;
        entity.TargetYear = request.TargetYear;
        entity.TargetMonth = request.TargetMonth;
        entity.TargetGoal = request.TargetGoal;
        entity.NaturalDays = request.NaturalDays;
        entity.BusinessDays = request.BusinessDays;
        entity.UpdatedByUser = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<ExecutiveKpiMetricTargetLegacyDto>.Success(MapKpiTargetDto(entity));
    }

    private static SatDownloadedVoucherMetadataLegacyDto MapSatMetadataDto(SatDownloadedVoucherMetadataRecord x) => new(
        x.Id, x.CompanyId, x.Uuid, x.IssuerRfc, x.IssuerName, x.ReceiverRfc, x.IssueDateUtc,
        x.TotalAmount, x.VoucherType, x.SatStatus, x.CancellationDateUtc);

    private static ExecutiveKpiMetricTargetLegacyDto MapKpiTargetDto(ExecutiveKpiMetricTargetRecord x) => new(
        x.Id, x.CompanyId, x.Concept, x.TargetYear, x.TargetMonth, x.TargetGoal,
        x.NaturalDays, x.BusinessDays, x.UpdatedByUser);
}
