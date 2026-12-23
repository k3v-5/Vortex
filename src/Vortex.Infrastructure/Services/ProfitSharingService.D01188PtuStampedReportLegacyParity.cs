using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class ProfitSharingService
{
    public async Task<Result<PtuStampedReportResultLegacyDto>> QueryPtuStampedReportLegacyAsync(
        int companyId,
        int? receiptId = null,
        string? employeeSearch = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? folio = null,
        string? series = null,
        string? stampType = "TIMBRADA",
        string? bankReference = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PtuStampedReportResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.ProfitSharingReceipts
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted);

        if (receiptId.HasValue && receiptId.Value > 0)
            query = query.Where(r => r.Id == receiptId.Value);
        if (!string.IsNullOrWhiteSpace(employeeSearch))
        {
            var emp = employeeSearch.Trim().ToUpperInvariant();
            query = query.Where(r => r.EmployeeFullName.ToUpper().Contains(emp) || r.EmployeeNumber.ToUpper().Contains(emp));
        }
        if (folio.HasValue && folio.Value > 0)
            query = query.Where(r => r.Folio == folio.Value);
        if (!string.IsNullOrWhiteSpace(series))
            query = query.Where(r => r.Series.ToUpper() == series.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(bankReference))
        {
            var br = bankReference.Trim().ToUpperInvariant();
            query = query.Where(r => (r.BankDispersalReference != null && r.BankDispersalReference.ToUpper().Contains(br))
                                     || (r.BankLayoutFolio != null && r.BankLayoutFolio.ToUpper().Contains(br)));
        }
        if (startDateUtc.HasValue)
            query = query.Where(r => r.CreatedAtUtc >= startDateUtc.Value.Date);
        if (endDateUtc.HasValue)
            query = query.Where(r => r.CreatedAtUtc < endDateUtc.Value.Date.AddDays(1));

        var effectiveType = string.IsNullOrWhiteSpace(stampType) ? string.Empty : stampType.Trim().ToUpperInvariant();
        if (effectiveType == "TIMBRADA")
            query = query.Where(r => r.FiscalUuid != null && r.FiscalUuid != string.Empty && r.Status != "CANCELADO");
        else if (effectiveType == "CANCELADA")
            query = query.Where(r => r.Status == "CANCELADO");
        else if (effectiveType == "PENDIENTE")
            query = query.Where(r => (r.FiscalUuid == null || r.FiscalUuid == string.Empty) && r.Status != "CANCELADO");

        var rows = await query.OrderByDescending(r => r.FiscalYear).ThenByDescending(r => r.Folio).ToListAsync(ct);

        bool showXmlPdf = effectiveType is "" or "TIMBRADA";
        bool showCancelCols = effectiveType is "" or "CANCELADA";
        bool showBatchCancel = effectiveType == "TIMBRADA";

        var items = rows.Select(r => MapReportItem(r, showXmlPdf)).ToList();
        return Result<PtuStampedReportResultLegacyDto>.Success(new PtuStampedReportResultLegacyDto(
            effectiveType, showXmlPdf, showCancelCols, showBatchCancel,
            items.Count, rows.Sum(r => r.NetPtuToPay), items));
    }

    public async Task<Result<PtuStampedReportItemLegacyDto>> RecordPtuStampErrorLegacyAsync(
        RecordPtuStampErrorLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.ReceiptId <= 0 || string.IsNullOrWhiteSpace(request.ErrorMessage))
            return Result<PtuStampedReportItemLegacyDto>.Failure("CompanyId, ReceiptId y ErrorMessage son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.ProfitSharingReceipts
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.Id == request.ReceiptId && !r.IsDeleted, ct);
        if (entity is null)
            return Result<PtuStampedReportItemLegacyDto>.Failure($"Recibo PTU #{request.ReceiptId} no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        entity.SubStatus = $"ERROR_TIMBRADO: {request.ErrorMessage.Trim()}";
        entity.SatStatus = "ERROR";
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<PtuStampedReportItemLegacyDto>.Success(MapReportItem(entity, !string.IsNullOrWhiteSpace(entity.FiscalUuid)));
    }

    public async Task<Result<BatchPtuReceiptActionResultLegacyDto>> ExecutePtuBatchActionLegacyAsync(
        BatchPtuReceiptActionLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<BatchPtuReceiptActionResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");
        if (request.ReceiptIds is null || request.ReceiptIds.Count == 0)
            return Result<BatchPtuReceiptActionResultLegacyDto>.Failure("Debe seleccionar al menos un recibo.", "EMPTY_SELECTION");

        var action = request.Action?.Trim().ToUpperInvariant() ?? string.Empty;
        if (action is not ("CANCELAR" or "PREPARAR_ZIP" or "ENVIAR_PDF"))
            return Result<BatchPtuReceiptActionResultLegacyDto>.Failure("Acción inválida. Use CANCELAR, PREPARAR_ZIP o ENVIAR_PDF.", "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var ids = request.ReceiptIds.Distinct().ToList();
        var receipts = await _dbContext.ProfitSharingReceipts
            .Where(r => r.CompanyId == request.CompanyId && !r.IsDeleted && ids.Contains(r.Id))
            .ToListAsync(ct);

        int processed = 0;
        var errors = new List<string>();
        foreach (var r in receipts)
        {
            if (action == "CANCELAR")
            {
                if (string.IsNullOrWhiteSpace(r.FiscalUuid))
                {
                    errors.Add($"Recibo #{r.Id} no está timbrado.");
                    continue;
                }
                r.Status = "CANCELADO";
                r.SubStatus = string.IsNullOrWhiteSpace(request.Reason) ? "CANCELADO_TIMBRADO" : request.Reason.Trim();
                r.SatStatus = "CANCELADO";
                r.UpdatedAtUtc = DateTime.UtcNow;
                r.UpdatedBy = actor;
                processed++;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(r.FiscalUuid))
                {
                    errors.Add($"Recibo #{r.Id} sin PDF/XML timbrado.");
                    continue;
                }
                processed++;
            }
        }

        if (action == "CANCELAR" && processed > 0)
            await _dbContext.SaveChangesAsync(ct);

        var msg = errors.Count == 0
            ? (action == "CANCELAR" ? "Proceso de Cancelación Completado" : "Documentos PTU preparados correctamente.")
            : $"Completado con {errors.Count} incidencia(s).";

        return Result<BatchPtuReceiptActionResultLegacyDto>.Success(new BatchPtuReceiptActionResultLegacyDto(
            action, processed, errors.Count, errors, msg));
    }

    private static PtuStampedReportItemLegacyDto MapReportItem(Domain.Entities.ProfitSharingReceipt r, bool hasDocs) => new(
        r.Id, r.CompanyId, r.FiscalYear, r.Series, r.Folio, r.EmployeeId, r.EmployeeNumber,
        r.EmployeeFullName, r.Status, r.SubStatus, r.FiscalUuid, r.StampedAtUtc, r.SatStatus,
        r.BankDispersalReference, hasDocs && !string.IsNullOrWhiteSpace(r.FiscalUuid),
        hasDocs && !string.IsNullOrWhiteSpace(r.FiscalUuid), r.Status != "CANCELADO" && !string.IsNullOrWhiteSpace(r.FiscalUuid));
}
