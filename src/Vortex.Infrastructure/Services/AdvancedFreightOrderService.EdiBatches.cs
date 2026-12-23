using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.AdvancedFreightOrders.DTOs;
using Vortex.Application.Features.AdvancedFreightOrders.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class AdvancedFreightOrderService
{
    public async Task<Result<List<EdiTransactionBatchDto>>> GetEdiBatchesAsync(
        int? companyId = null,
        EdiTransactionType? transactionType = null,
        EdiBatchStatus? status = null,
        CancellationToken ct = default)
    {
        try
        {
            var cid = companyId ?? 1;
            var query = _context.EdiTransactionBatches.AsNoTracking().Where(b => b.CompanyId == cid);

            if (transactionType.HasValue)
                query = query.Where(b => b.TransactionType == transactionType.Value);

            if (status.HasValue)
                query = query.Where(b => b.Status == status.Value);

            var list = await query
                .OrderByDescending(b => b.IngestionTimestampUtc)
                .Select(b => new EdiTransactionBatchDto(
                    b.Id,
                    b.CompanyId,
                    b.BatchFolio,
                    b.TradingPartnerCode,
                    b.TradingPartnerName,
                    b.TransactionType,
                    b.OriginalFileName,
                    b.StorageUrl,
                    b.FileSha256Checksum,
                    b.TotalRecordsCount,
                    b.SuccessfulOrdersGeneratedCount,
                    b.ErrorRecordsCount,
                    b.Status,
                    b.ProcessingSummary,
                    b.IngestionTimestampUtc,
                    b.ProcessedAtUtc,
                    b.CreatedAtUtc
                ))
                .ToListAsync(ct);

            return Result<List<EdiTransactionBatchDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar lotes EDI para empresa {CompanyId}", companyId);
            return Result<List<EdiTransactionBatchDto>>.Failure($"Error al consultar lotes EDI: {ex.Message}");
        }
    }

    public async Task<Result<EdiTransactionBatchDto>> UploadEdiBatchAsync(
        UploadEdiBatchRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IAdvancedFreightOrderPolicy>(companyId);

            if (policy.RequiresStrictEdiHashValidation && string.IsNullOrWhiteSpace(request.FileSha256Checksum))
            {
                return Result<EdiTransactionBatchDto>.Failure("Validación de integridad estricta fallida: El hash Integridad es obligatorio.");
            }

            var nextSeq = await _context.EdiTransactionBatches.CountAsync(b => b.CompanyId == companyId, ct) + 1;
            var batchFolio = $"EDI-{DateTime.UtcNow:yyyyMMdd}-{nextSeq:D4}";

            var errorCount = request.ErrorRecords?.Count ?? request.ErrorRecordsCount;
            var totalCount = request.TotalRecordsCount;
            var successCount = Math.Max(0, totalCount - errorCount);

            var status = EdiBatchStatus.ProcessedOk;
            if (errorCount > 0)
            {
                var errorRate = totalCount > 0 ? (errorCount * 100) / totalCount : 100;
                status = errorRate > policy.MaximumAllowedEdiErrorThresholdPercentage
                    ? (errorRate == 100 ? EdiBatchStatus.Rejected : EdiBatchStatus.ProcessedWithErrors)
                    : EdiBatchStatus.ProcessedWithErrors;
            }

            var batch = new EdiTransactionBatch
            {
                CompanyId = companyId,
                BatchFolio = batchFolio,
                TradingPartnerCode = request.TradingPartnerCode.Trim().ToUpperInvariant(),
                TradingPartnerName = request.TradingPartnerName.Trim(),
                TransactionType = request.TransactionType,
                OriginalFileName = request.OriginalFileName.Trim(),
                StorageUrl = request.StorageUrl?.Trim() ?? string.Empty,
                FileSha256Checksum = request.FileSha256Checksum.Trim().ToLowerInvariant(),
                TotalRecordsCount = totalCount,
                SuccessfulOrdersGeneratedCount = successCount,
                ErrorRecordsCount = errorCount,
                Status = status,
                ProcessingSummary = request.ProcessingSummary ?? $"Lote procesado. Exitosos: {successCount}, Errores: {errorCount}.",
                IngestionTimestampUtc = DateTime.UtcNow,
                ProcessedAtUtc = DateTime.UtcNow,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            if (request.ErrorRecords != null && request.ErrorRecords.Any())
            {
                foreach (var err in request.ErrorRecords)
                {
                    batch.ErrorRecords.Add(new EdiTransactionError
                    {
                        CompanyId = companyId,
                        RecordLineNumber = err.RecordLineNumber,
                        SegmentIdentifier = err.SegmentIdentifier.Trim(),
                        ErrorCode = err.ErrorCode.Trim(),
                        ErrorDescription = err.ErrorDescription.Trim(),
                        RawSegmentContent = err.RawSegmentContent,
                        IsResolved = false,
                        CreatedBy = user,
                        CreatedAtUtc = DateTime.UtcNow
                    });
                }
            }

            _context.EdiTransactionBatches.Add(batch);
            await _context.SaveChangesAsync(ct);

            var dto = new EdiTransactionBatchDto(
                batch.Id,
                batch.CompanyId,
                batch.BatchFolio,
                batch.TradingPartnerCode,
                batch.TradingPartnerName,
                batch.TransactionType,
                batch.OriginalFileName,
                batch.StorageUrl,
                batch.FileSha256Checksum,
                batch.TotalRecordsCount,
                batch.SuccessfulOrdersGeneratedCount,
                batch.ErrorRecordsCount,
                batch.Status,
                batch.ProcessingSummary,
                batch.IngestionTimestampUtc,
                batch.ProcessedAtUtc,
                batch.CreatedAtUtc
            );

            return Result<EdiTransactionBatchDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar lote EDI para empresa {CompanyId}", companyId);
            return Result<EdiTransactionBatchDto>.Failure($"Error al registrar lote EDI: {ex.Message}");
        }
    }

    public async Task<Result<List<EdiTransactionErrorDto>>> GetEdiErrorsAsync(
        int? batchId = null,
        bool? isResolved = null,
        int? companyId = null,
        CancellationToken ct = default)
    {
        try
        {
            var cid = companyId ?? 1;
            var query = _context.EdiTransactionErrors.AsNoTracking().Where(e => e.CompanyId == cid);

            if (batchId.HasValue)
                query = query.Where(e => e.EdiBatchId == batchId.Value);

            if (isResolved.HasValue)
                query = query.Where(e => e.IsResolved == isResolved.Value);

            var list = await query
                .OrderBy(e => e.RecordLineNumber)
                .Select(e => new EdiTransactionErrorDto(
                    e.Id,
                    e.CompanyId,
                    e.EdiBatchId,
                    e.RecordLineNumber,
                    e.SegmentIdentifier,
                    e.ErrorCode,
                    e.ErrorDescription,
                    e.RawSegmentContent,
                    e.IsResolved,
                    e.ResolutionNotes,
                    e.ResolvedAtUtc,
                    e.CreatedAtUtc
                ))
                .ToListAsync(ct);

            return Result<List<EdiTransactionErrorDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar errores de EDI para empresa {CompanyId}", companyId);
            return Result<List<EdiTransactionErrorDto>>.Failure($"Error al consultar errores EDI: {ex.Message}");
        }
    }

    public async Task<Result<EdiTransactionErrorDto>> ResolveEdiErrorAsync(
        int errorId,
        ResolveEdiErrorRequest request,
        int companyId,
        CancellationToken ct = default)
    {
        try
        {
            var error = await _context.EdiTransactionErrors
                .FirstOrDefaultAsync(e => e.Id == errorId && e.CompanyId == companyId, ct);

            if (error == null)
                return Result<EdiTransactionErrorDto>.Failure($"No se encontró el error EDI con identificador {errorId}.");

            error.IsResolved = true;
            error.ResolutionNotes = request.ResolutionNotes.Trim();
            error.ResolvedAtUtc = DateTime.UtcNow;
            error.UpdatedBy = request.ResolvedBy;
            error.UpdatedAtUtc = DateTime.UtcNow;

            var unresolvedErrorsCount = await _context.EdiTransactionErrors
                .CountAsync(e => e.EdiBatchId == error.EdiBatchId && e.Id != errorId && !e.IsResolved, ct);

            if (unresolvedErrorsCount == 0)
            {
                var batch = await _context.EdiTransactionBatches.FirstOrDefaultAsync(b => b.Id == error.EdiBatchId, ct);
                if (batch != null && batch.Status == EdiBatchStatus.ProcessedWithErrors)
                {
                    batch.Status = EdiBatchStatus.ProcessedOk;
                    batch.ProcessingSummary = (batch.ProcessingSummary ?? "") + " [Todos los errores fueron solventados manualmente].";
                    batch.UpdatedAtUtc = DateTime.UtcNow;
                }
            }

            await _context.SaveChangesAsync(ct);

            var dto = new EdiTransactionErrorDto(
                error.Id,
                error.CompanyId,
                error.EdiBatchId,
                error.RecordLineNumber,
                error.SegmentIdentifier,
                error.ErrorCode,
                error.ErrorDescription,
                error.RawSegmentContent,
                error.IsResolved,
                error.ResolutionNotes,
                error.ResolvedAtUtc,
                error.CreatedAtUtc
            );

            return Result<EdiTransactionErrorDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al solventar error EDI {ErrorId} para empresa {CompanyId}", errorId, companyId);
            return Result<EdiTransactionErrorDto>.Failure($"Error al solventar error EDI: {ex.Message}");
        }
    }
}
