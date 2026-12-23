using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class SavingsAndLoansService
{
    public async Task<Result<IReadOnlyList<string>>> GetSupportAgreementConceptOptionsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<string>>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var concepts = await _dbContext.OperatorEconomicSupports
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == companyId && !string.IsNullOrEmpty(s.SupportType))
            .Select(s => s.SupportType)
            .Distinct()
            .OrderBy(s => s)
            .ToListAsync(ct);

        return Result<IReadOnlyList<string>>.Success(concepts);
    }

    public async Task<Result<SupportAgreementReportResultLegacyDto>> QuerySupportAgreementsReportLegacyAsync(
        int companyId,
        string? supportCode = null,
        string? workerName = null,
        string? concept = null,
        string? status = null,
        string? searchFilter = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SupportAgreementReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.OperatorEconomicSupports
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == companyId);

        if (startDateUtc.HasValue)
        {
            var start = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(s => s.ApprovalDate >= start);
        }

        if (endDateUtc.HasValue)
        {
            var end = DateTime.SpecifyKind(
                endDateUtc.Value.TimeOfDay == TimeSpan.Zero ? endDateUtc.Value.Date.AddDays(1).AddTicks(-1) : endDateUtc.Value,
                DateTimeKind.Utc);
            query = query.Where(s => s.ApprovalDate <= end);
        }

        if (!string.IsNullOrWhiteSpace(supportCode))
        {
            var term = supportCode.Trim();
            query = query.Where(s => s.SupportCode.Contains(term) || s.Id.ToString() == term);
        }

        if (!string.IsNullOrWhiteSpace(workerName))
        {
            var term = workerName.Trim();
            query = query.Where(s => s.WorkerFullName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(concept) && !string.Equals(concept, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var term = concept.Trim();
            query = query.Where(s => s.SupportType.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(s => s.Status.ToUpper() == st);
        }

        if (!string.IsNullOrWhiteSpace(searchFilter))
        {
            var term = searchFilter.Trim();
            query = query.Where(s =>
                s.SupportCode.Contains(term) ||
                s.WorkerFullName.Contains(term) ||
                s.SupportType.Contains(term) ||
                (s.Justification != null && s.Justification.Contains(term)));
        }

        var items = await query
            .OrderByDescending(s => s.ApprovalDate)
            .ThenByDescending(s => s.Id)
            .Select(s => new SupportAgreementItemLegacyDto(
                s.Id,
                s.SupportCode,
                s.WorkerId,
                s.WorkerFullName,
                s.SupportType,
                s.ApprovalDate,
                s.ApprovedBy,
                s.TotalAmountApproved,
                s.RecoveredAmount,
                s.BalanceDue,
                s.MonthlyRecoveryAmount,
                s.Status,
                s.Justification ?? string.Empty))
            .ToListAsync(ct);

        return Result<SupportAgreementReportResultLegacyDto>.Success(
            new SupportAgreementReportResultLegacyDto(
                companyId,
                items.Count,
                items.Sum(i => i.TotalAmountApproved),
                items.Sum(i => i.RecoveredAmount),
                items.Sum(i => i.BalanceDue),
                items));
    }

    public async Task<Result<DeleteSupportAgreementResultLegacyDto>> DeleteSupportAgreementLegacyAsync(
        int companyId,
        int supportId,
        string? performedBy = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || supportId <= 0)
            return Result<DeleteSupportAgreementResultLegacyDto>.Failure("CompanyId y SupportId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.OperatorEconomicSupports
            .FirstOrDefaultAsync(s => !s.IsDeleted && s.CompanyId == companyId && s.Id == supportId, ct);

        if (entity == null)
            return Result<DeleteSupportAgreementResultLegacyDto>.Failure("Convenio no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(performedBy) ? "SYSTEM" : performedBy.Trim();
        var nowUtc = DateTime.UtcNow;

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = nowUtc;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);

        return Result<DeleteSupportAgreementResultLegacyDto>.Success(
            new DeleteSupportAgreementResultLegacyDto(
                entity.Id,
                "El Convenio fue Eliminado!."));
    }
}
