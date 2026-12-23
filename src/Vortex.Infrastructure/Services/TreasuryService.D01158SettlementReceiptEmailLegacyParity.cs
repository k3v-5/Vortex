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

public partial class TreasuryService
{
    public async Task<Result<List<SettlementReceiptEmailDispatchLegacyDto>>> ListSettlementReceiptEmailQueueLegacyAsync(
        int companyId,
        string? workerName = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? settlementId = null,
        string? folio = null,
        bool? emailSent = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<SettlementReceiptEmailDispatchLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.SettlementReceiptEmailDispatchRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(workerName))
            query = query.Where(x => x.WorkerName.Contains(workerName.Trim()));
        if (startDateUtc.HasValue)
            query = query.Where(x => x.SettlementDateUtc >= startDateUtc.Value);
        if (endDateUtc.HasValue)
            query = query.Where(x => x.SettlementDateUtc <= endDateUtc.Value);
        if (settlementId.HasValue && settlementId.Value > 0)
            query = query.Where(x => x.SettlementId == settlementId.Value);
        if (!string.IsNullOrWhiteSpace(folio))
            query = query.Where(x => x.SettlementFolio.Contains(folio.Trim()));
        if (emailSent.HasValue)
            query = query.Where(x => x.EmailSent == emailSent.Value);

        var rows = await query.OrderByDescending(x => x.SettlementDateUtc).ThenByDescending(x => x.SettlementId).ToListAsync(ct);
        return Result<List<SettlementReceiptEmailDispatchLegacyDto>>.Success(rows.Select(MapReceiptEmailDto).ToList());
    }

    public async Task<Result<SettlementReceiptEmailDispatchLegacyDto>> UpsertSettlementReceiptEmailLegacyAsync(
        UpsertSettlementReceiptEmailLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertSettlementReceiptEmailLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<SettlementReceiptEmailDispatchLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var entity = await _context.SettlementReceiptEmailDispatchRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.SettlementId == request.SettlementId, ct);

        if (entity == null)
        {
            entity = new SettlementReceiptEmailDispatchRecord
            {
                CompanyId = request.CompanyId,
                SettlementId = request.SettlementId,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _context.SettlementReceiptEmailDispatchRecords.Add(entity);
        }

        entity.SettlementFolio = request.SettlementFolio.Trim().ToUpperInvariant();
        entity.WorkerId = request.WorkerId;
        entity.PeriodId = request.PeriodId;
        entity.WorkerName = request.WorkerName.Trim();
        entity.WorkerEmail = request.WorkerEmail?.Trim();
        entity.SettlementDateUtc = request.SettlementDateUtc;
        entity.PdfAttachmentName = string.IsNullOrWhiteSpace(request.PdfAttachmentName)
            ? $"Recibo_Liquidacion_{request.SettlementId}.pdf"
            : request.PdfAttachmentName.Trim();
        entity.HasPdfGenerated = request.HasPdfGenerated;
        entity.UpdatedBy = request.User.Trim();
        entity.UpdatedAtUtc = nowUtc;

        await _context.SaveChangesAsync(ct);
        return Result<SettlementReceiptEmailDispatchLegacyDto>.Success(MapReceiptEmailDto(entity));
    }

    public async Task<Result<int>> SendSettlementReceiptsEmailLegacyAsync(
        SendSettlementReceiptsEmailLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SendSettlementReceiptsEmailLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var targetIds = request.SettlementIds.Distinct().ToList();
        var rows = await _context.SettlementReceiptEmailDispatchRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && targetIds.Contains(x.SettlementId))
            .ToListAsync(ct);

        int sentCount = 0;
        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();

        foreach (var row in rows)
        {
            if (string.IsNullOrWhiteSpace(row.WorkerEmail) || !row.HasPdfGenerated)
                continue;

            row.EmailSent = true;
            row.EmailSentAtUtc = nowUtc;
            row.SentBy = actor;
            row.UpdatedBy = actor;
            row.UpdatedAtUtc = nowUtc;
            sentCount++;
        }

        if (sentCount == 0)
            return Result<int>.Failure("Ninguno de los recibos seleccionados cuenta con correo válido y PDF generado.", "NO_ELIGIBLE_RECEIPTS");

        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(sentCount);
    }

    private static SettlementReceiptEmailDispatchLegacyDto MapReceiptEmailDto(SettlementReceiptEmailDispatchRecord x)
    {
        return new SettlementReceiptEmailDispatchLegacyDto(
            x.Id, x.CompanyId, x.SettlementId, x.SettlementFolio, x.WorkerId, x.PeriodId,
            x.WorkerName, x.WorkerEmail, x.SettlementDateUtc, x.PdfAttachmentName,
            x.HasPdfGenerated, x.EmailSent, x.EmailSentAtUtc);
    }
}
