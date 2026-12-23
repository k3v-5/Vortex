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
    public async Task<Result<List<BatchCxpAccountingResultRowLegacyDto>>> ListBatchCxpAccountingQueueLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? status = null,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var query = _dbContext.BatchCxpAccountingQueueRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId);

        if (startDateUtc.HasValue)
            query = query.Where(x => x.InvoiceDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.InvoiceDateUtc <= endDateUtc.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.AccountingStatus == status.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.InvoiceDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<BatchCxpAccountingResultRowLegacyDto>>.Success(rows.Select(MapBatchCxpRowDto).ToList());
    }

    public async Task<Result<BatchCxpAccountingResultRowLegacyDto>> UpsertBatchCxpQueueItemLegacyAsync(
        UpsertBatchCxpQueueItemLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertBatchCxpQueueItemLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<BatchCxpAccountingResultRowLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var series = request.Series?.Trim() ?? string.Empty;
        var folio = request.Folio.Trim();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = new BatchCxpAccountingQueueRecord
        {
            CompanyId = request.CompanyId,
            SupplierName = request.SupplierName.Trim(),
            Series = series,
            Folio = folio,
            FiscalUuid = request.FiscalUuid?.Trim() ?? string.Empty,
            PolicyId = string.IsNullOrWhiteSpace(request.PolicyId) ? null : request.PolicyId.Trim(),
            InvoiceDateUtc = request.InvoiceDateUtc,
            TotalAmount = request.TotalAmount,
            AccountingStatus = "PENDIENTE",
            CreatedAtUtc = nowUtc,
            CreatedBy = actor
        };

        _dbContext.BatchCxpAccountingQueueRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<BatchCxpAccountingResultRowLegacyDto>.Success(MapBatchCxpRowDto(entity));
    }

    public async Task<Result<BatchCxpAccountingSummaryLegacyDto>> ProcessBatchCxpAccountingLegacyAsync(
        ProcessBatchCxpAccountingLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ProcessBatchCxpAccountingLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<BatchCxpAccountingSummaryLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var distinctIds = request.QueueItemIds.Where(x => x > 0).Distinct().ToList();
        if (distinctIds.Count == 0)
            return Result<BatchCxpAccountingSummaryLegacyDto>.Failure("No se seleccionó ninguna factura para procesar.", "VALIDATION_ERROR");

        var entities = await _dbContext.BatchCxpAccountingQueueRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && distinctIds.Contains(x.Id))
            .OrderBy(x => x.Id)
            .ToListAsync(ct);

        if (entities.Count == 0)
            return Result<BatchCxpAccountingSummaryLegacyDto>.Failure("No se seleccionó ninguna factura para procesar.", "NOT_FOUND");

        // Dynamic accounting enable flag from CompanyParameterSettings (default true unless explicitly false)
        var accountingParam = await _dbContext.CompanyParameterSettings
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.ParameterKey == "ACCOUNTING_MODULE_ENABLED")
            .Select(x => x.ParameterValue)
            .FirstOrDefaultAsync(ct);

        var accountingEnabled = !string.Equals(accountingParam?.Trim(), "false", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(accountingParam?.Trim(), "0", StringComparison.OrdinalIgnoreCase);

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;
        var results = new List<BatchCxpAccountingResultRowLegacyDto>(entities.Count);
        var successCount = 0;

        foreach (var entity in entities)
        {
            if (accountingEnabled)
            {
                if (!string.IsNullOrWhiteSpace(entity.PolicyId))
                {
                    entity.AccountingStatus = "PROCESADO";
                    entity.LastProcessMessage = "Póliza aplicada correctamente.";
                    successCount++;
                }
                else
                {
                    entity.AccountingStatus = "ERROR";
                    entity.LastProcessMessage = "Póliza no se pudo aplicar: Póliza no asignada.";
                }
            }
            else
            {
                entity.AccountingStatus = "ERROR";
                entity.LastProcessMessage = "Póliza no se pudo aplicar (Contabilidad no habilitada).";
                successCount++;
            }

            entity.ProcessedAtUtc = nowUtc;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
            results.Add(MapBatchCxpRowDto(entity));
        }

        await _dbContext.SaveChangesAsync(ct);

        var summaryMsg = $"Procesamiento finalizado. {successCount} de {results.Count} facturas procesadas con éxito. Revise los resultados.";
        return Result<BatchCxpAccountingSummaryLegacyDto>.Success(
            new BatchCxpAccountingSummaryLegacyDto(results.Count, successCount, summaryMsg, results));
    }

    private static BatchCxpAccountingResultRowLegacyDto MapBatchCxpRowDto(BatchCxpAccountingQueueRecord x) =>
        new(x.Id, x.SupplierName, x.Series, x.Folio, x.FiscalUuid, x.PolicyId, x.AccountingStatus, x.LastProcessMessage ?? string.Empty);
}
