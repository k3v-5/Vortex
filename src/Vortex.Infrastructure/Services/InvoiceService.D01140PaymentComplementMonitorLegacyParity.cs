using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class InvoiceService
{
    public async Task<Result<List<PaymentComplementMonitorItemLegacyDto>>> MonitorPaymentComplementsAsync(
        PaymentComplementMonitorFilterLegacyRequest filter,
        CancellationToken ct = default)
    {
        var val = await new PaymentComplementMonitorFilterLegacyRequestValidator().ValidateAsync(filter, ct);
        if (!val.IsValid)
            return Result<List<PaymentComplementMonitorItemLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var receiptComplements = await _context.PaymentReceiptComplements
            .Include(r => r.RelatedDocuments)
            .AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == filter.CompanyId)
            .ToListAsync(ct);

        var repComplements = await _context.CfdiPaymentComplementReps
            .Include(c => c.DocumentosRelacionados)
            .AsNoTracking()
            .Where(c => !c.IsDeleted && c.CompanyId == filter.CompanyId)
            .ToListAsync(ct);

        var unified = new List<PaymentComplementMonitorItemLegacyDto>();

        unified.AddRange(receiptComplements.Select(r => new PaymentComplementMonitorItemLegacyDto(
            r.Id,
            r.CompanyId,
            "REP_COBRANZA",
            r.Folio,
            r.Serie,
            r.CustomerName,
            r.CustomerRfc,
            r.PaymentDateUtc,
            r.PaymentFormSat,
            r.Currency,
            r.TotalAmountPaid,
            r.Status.ToString(),
            r.IsReconciled,
            r.FiscalUuid,
            r.RelatedDocuments.Count)));

        unified.AddRange(repComplements.Select(c => new PaymentComplementMonitorItemLegacyDto(
            c.Id,
            c.CompanyId,
            "CFDI_PAGOS",
            c.Folio,
            c.Serie,
            c.NombreReceptor,
            c.RfcReceptor,
            c.FechaPago,
            c.FormaPagoSat,
            c.MonedaPago,
            c.MontoTotal,
            c.EstatusTimbrado,
            c.AplicacionId > 0,
            c.UuidSat,
            c.DocumentosRelacionados.Count)));

        var filtered = ApplyMonitorFilters(unified, filter)
            .OrderByDescending(x => x.PaymentDateUtc)
            .ThenByDescending(x => x.Id)
            .ToList();

        return Result<List<PaymentComplementMonitorItemLegacyDto>>.Success(filtered);
    }

    public async Task<Result<List<PendingSatCheckComplementItemLegacyDto>>> GetPendingSatStatusCheckComplementsAsync(
        int companyId,
        string? fiscalUuid = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<PendingSatCheckComplementItemLegacyDto>>.Failure("CompanyId inválido.", "VALIDATION_ERROR");

        var targetUuid = string.IsNullOrWhiteSpace(fiscalUuid) || fiscalUuid.Trim() == "-"
            ? null
            : fiscalUuid.Trim().ToUpperInvariant();

        var nowUtc = DateTime.UtcNow;

        var complements = await _context.PaymentComplements
            .Include(x => x.Stamp)
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Stamp != null && !string.IsNullOrEmpty(x.Stamp.SatUuid))
            .ToListAsync(ct);

        var latestLogs = (await _context.PaymentComplementSatCheckLogRecords
                .AsNoTracking()
                .Where(l => !l.IsDeleted && l.CompanyId == companyId)
                .OrderByDescending(l => l.Id)
                .ToListAsync(ct))
            .GroupBy(l => l.PaymentComplementId)
            .ToDictionary(g => g.Key, g => g.First());

        var issuerCompany = await _context.Companies
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == companyId, ct);
        var issuerRfc = issuerCompany?.Rfc ?? string.Empty;

        var results = new List<PendingSatCheckComplementItemLegacyDto>();

        // Paridad tvf_Billing_GetInvoiceCheckStatusCFDIComplementoPago_List
        foreach (var item in complements)
        {
            var uuid = item.Stamp!.SatUuid.Trim();
            latestLogs.TryGetValue(item.Id, out var satLog);
            var satState = satLog?.SatState;
            var isNotCancelled = !string.Equals(satState, "CANCELADO", StringComparison.OrdinalIgnoreCase);

            var matches = targetUuid != null
                ? string.Equals(uuid, targetUuid, StringComparison.OrdinalIgnoreCase)
                : isNotCancelled &&
                  ((satLog?.SentForCancellationAtUtc != null &&
                    nowUtc >= satLog.SentForCancellationAtUtc.Value &&
                    nowUtc <= satLog.SentForCancellationAtUtc.Value.AddDays(5)) ||
                   satLog?.SentForCancellationAtUtc != null ||
                   satLog?.RequiresSatStatusRefresh == true);

            if (matches)
            {
                results.Add(new PendingSatCheckComplementItemLegacyDto(
                    item.Id,
                    uuid,
                    issuerRfc,
                    item.ClientRfc,
                    item.TotalAmountPaid,
                    satState,
                    "P",
                    satLog?.SentForCancellationAtUtc));
            }
        }

        if (targetUuid != null && results.Count == 0)
        {
            var rep = await _context.CfdiPaymentComplementReps
                .AsNoTracking()
                .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId &&
                    r.UuidSat != null && r.UuidSat.ToUpper() == targetUuid, ct);

            if (rep != null)
            {
                results.Add(new PendingSatCheckComplementItemLegacyDto(
                    rep.Id,
                    rep.UuidSat!,
                    rep.RfcEmisor,
                    rep.RfcReceptor,
                    rep.MontoTotal,
                    rep.EstatusTimbrado,
                    "P",
                    null));
            }
        }

        return Result<List<PendingSatCheckComplementItemLegacyDto>>.Success(results);
    }

    private static IEnumerable<PaymentComplementMonitorItemLegacyDto> ApplyMonitorFilters(
        IEnumerable<PaymentComplementMonitorItemLegacyDto> source,
        PaymentComplementMonitorFilterLegacyRequest filter)
    {
        var result = source;

        if (!string.IsNullOrWhiteSpace(filter.Folio))
        {
            var f = filter.Folio.Trim();
            result = result.Where(x => x.Folio.Contains(f, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(filter.Series))
        {
            var s = filter.Series.Trim();
            result = result.Where(x => x.Series.Contains(s, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(filter.CustomerName))
        {
            var c = filter.CustomerName.Trim();
            result = result.Where(x => x.CustomerName.Contains(c, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(filter.CustomerRfc))
        {
            var r = filter.CustomerRfc.Trim();
            result = result.Where(x => x.CustomerRfc.Contains(r, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(filter.FiscalUuid))
        {
            var u = filter.FiscalUuid.Trim();
            result = result.Where(x => x.FiscalUuid != null && x.FiscalUuid.Contains(u, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(filter.Status) && !string.Equals(filter.Status.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var st = filter.Status.Trim();
            result = result.Where(x => x.Status.Equals(st, StringComparison.OrdinalIgnoreCase));
        }

        if (filter.IsReconciled.HasValue)
            result = result.Where(x => x.IsReconciled == filter.IsReconciled.Value);

        return result;
    }
}
