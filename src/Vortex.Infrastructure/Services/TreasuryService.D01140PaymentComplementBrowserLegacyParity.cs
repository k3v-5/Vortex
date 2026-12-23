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
    public async Task<Result<List<PaymentComplementBrowserItemLegacyDto>>> BrowsePaymentComplementsAsync(
        PaymentComplementBrowserFilterLegacyRequest filter,
        CancellationToken ct = default)
    {
        var val = await new PaymentComplementBrowserFilterLegacyRequestValidator().ValidateAsync(filter, ct);
        if (!val.IsValid)
            return Result<List<PaymentComplementBrowserItemLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var query = _context.PaymentComplements
            .Include(x => x.Stamp)
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == filter.CompanyId);

        if (!string.IsNullOrWhiteSpace(filter.Status) && !string.Equals(filter.Status.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var statusNorm = filter.Status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Status.ToUpper() == statusNorm);
        }

        if (!string.IsNullOrWhiteSpace(filter.ClientRfc))
        {
            var rfcNorm = filter.ClientRfc.Trim().ToUpperInvariant();
            query = query.Where(x => x.ClientRfc.ToUpper().Contains(rfcNorm));
        }

        if (filter.StartDateUtc.HasValue)
            query = query.Where(x => x.PaymentDateUtc >= filter.StartDateUtc.Value);

        if (filter.EndDateUtc.HasValue)
            query = query.Where(x => x.PaymentDateUtc <= filter.EndDateUtc.Value);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim().ToLowerInvariant();
            query = query.Where(x =>
                x.Folio.ToLower().Contains(term) ||
                x.Series.ToLower().Contains(term) ||
                x.ClientBusinessName.ToLower().Contains(term) ||
                x.ClientRfc.ToLower().Contains(term) ||
                (x.Stamp != null && x.Stamp.SatUuid.ToLower().Contains(term)));
        }

        var items = await query.OrderByDescending(x => x.Id).ToListAsync(ct);

        var uuids = items
            .Where(i => i.Stamp != null && !string.IsNullOrWhiteSpace(i.Stamp.SatUuid))
            .Select(i => i.Stamp!.SatUuid.ToUpperInvariant())
            .Distinct()
            .ToList();

        var satLogs = uuids.Count == 0
            ? new Dictionary<string, PaymentComplementSatCheckLogRecord>()
            : (await _context.PaymentComplementSatCheckLogRecords
                    .AsNoTracking()
                    .Where(l => !l.IsDeleted && l.CompanyId == filter.CompanyId && uuids.Contains(l.FiscalUuid.ToUpper()))
                    .OrderByDescending(l => l.Id)
                    .ToListAsync(ct))
                .GroupBy(l => l.FiscalUuid.ToUpperInvariant())
                .ToDictionary(g => g.Key, g => g.First());

        var dtos = items.Select(x =>
        {
            var uuid = x.Stamp?.SatUuid;
            satLogs.TryGetValue(uuid?.ToUpperInvariant() ?? string.Empty, out var satLog);
            return MapBrowserComplementDto(x, satLog);
        }).ToList();

        return Result<List<PaymentComplementBrowserItemLegacyDto>>.Success(dtos);
    }

    public async Task<Result<PaymentComplementBrowserItemLegacyDto>> UpdatePaymentComplementSatCheckStatusAsync(
        UpdatePaymentComplementSatCheckStatusLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpdatePaymentComplementSatCheckStatusLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PaymentComplementBrowserItemLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var uuidNorm = request.FiscalUuid.Trim().ToUpperInvariant();
        var complement = await _context.PaymentComplements
            .Include(x => x.Stamp)
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId &&
                x.Stamp != null && x.Stamp.SatUuid.ToUpper() == uuidNorm, ct);

        if (complement == null)
            return Result<PaymentComplementBrowserItemLegacyDto>.Failure("Complemento de pago con el UUID especificado no encontrado.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();

        var previousLog = await _context.PaymentComplementSatCheckLogRecords
            .Where(l => !l.IsDeleted && l.CompanyId == request.CompanyId && l.PaymentComplementId == complement.Id)
            .OrderByDescending(l => l.Id)
            .FirstOrDefaultAsync(ct);

        var log = new PaymentComplementSatCheckLogRecord
        {
            CompanyId = request.CompanyId,
            PaymentComplementId = complement.Id,
            FiscalUuid = request.FiscalUuid.Trim(),
            StatusCode = request.StatusCode?.Trim() ?? string.Empty,
            SatState = request.SatState?.Trim() ?? string.Empty,
            CancelableState = request.CancelableState?.Trim() ?? string.Empty,
            CancellationStatus = request.CancellationStatus?.Trim() ?? string.Empty,
            EfosValidation = request.EfosValidation?.Trim() ?? string.Empty,
            SatMessage = request.Comment?.Trim() ?? string.Empty,
            RegistrationStatus = request.RegistrationStatus.Trim(),
            SentForCancellationAtUtc = previousLog?.SentForCancellationAtUtc,
            CancelledAtUtc = previousLog?.CancelledAtUtc,
            LastCheckedAtUtc = nowUtc,
            RequiresSatStatusRefresh = false,
            CreatedAtUtc = nowUtc,
            CreatedBy = actor
        };

        // Paridad exacta contra usp_Billing_UpdateInvoiceCheckStatusCFDIComplementoPago_Update
        if (request.NotFound)
        {
            complement.Status = request.RegistrationStatus.Trim();
        }
        else if (request.UpdateToCancel)
        {
            log.CancelledAtUtc ??= nowUtc;
            complement.Status = request.RegistrationStatus.Trim();
        }
        else if (string.Equals(log.CancellationStatus, "Solicitud rechazada", StringComparison.OrdinalIgnoreCase) &&
                 string.Equals(log.SatState, "Vigente", StringComparison.OrdinalIgnoreCase))
        {
            log.CancelledAtUtc = null;
            log.SentForCancellationAtUtc = null;
            complement.Status = "TIMBRADO";
        }

        if (request.UpdateToFollowUp || request.UpdateToOtherStatus)
        {
            complement.Status = request.RegistrationStatus.Trim();
        }

        complement.UpdatedAtUtc = nowUtc;
        complement.UpdatedBy = actor;

        _context.PaymentComplementSatCheckLogRecords.Add(log);
        await _context.SaveChangesAsync(ct);

        return Result<PaymentComplementBrowserItemLegacyDto>.Success(MapBrowserComplementDto(complement, log));
    }

    public async Task<Result<bool>> UpdatePaymentComplementRelDocSatFieldsAsync(
        UpdatePaymentComplementRelDocSatFieldsLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpdatePaymentComplementRelDocSatFieldsLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<bool>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        // Paridad exacta contra usp_Billing_SetinfoDocRelcomplementopagoComprobantesFiscalesDepositos_List
        var relDoc = await _context.PaymentComplementDoctoRelacionados
            .FirstOrDefaultAsync(d => d.Id == request.RelatedDocId, ct);

        if (relDoc == null)
            return Result<bool>.Failure("Documento relacionado de complemento de pago no encontrado.", "NOT_FOUND");

        var parentComplement = await _context.CfdiPaymentComplementReps
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == relDoc.ComplementoId && !c.IsDeleted, ct);

        if (parentComplement == null || parentComplement.CompanyId != request.CompanyId)
            return Result<bool>.Failure("Documento relacionado de complemento de pago no encontrado para la empresa indicada.", "NOT_FOUND");

        relDoc.IdDocumentoDR = request.DocumentUuid.Trim();
        relDoc.SerieDR = request.Series?.Trim() ?? string.Empty;
        relDoc.FolioDR = request.Folio?.Trim() ?? string.Empty;
        relDoc.MonedaDR = request.CurrencyCode.Trim().ToUpperInvariant();
        relDoc.ObjetoImpDR = request.TaxObjectCode.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private static PaymentComplementBrowserItemLegacyDto MapBrowserComplementDto(
        PaymentComplement x,
        PaymentComplementSatCheckLogRecord? satLog)
        => new(
            x.Id,
            x.CompanyId,
            x.Folio,
            x.Series,
            x.PaymentDateUtc,
            x.PaymentForm,
            x.Currency,
            x.TotalAmountPaid,
            x.Status,
            x.ClientId,
            x.ClientRfc,
            x.ClientBusinessName,
            x.Stamp?.SatUuid,
            satLog?.SatState,
            satLog?.CancellationStatus,
            satLog?.EfosValidation,
            satLog?.SatMessage,
            satLog?.LastCheckedAtUtc);
}
