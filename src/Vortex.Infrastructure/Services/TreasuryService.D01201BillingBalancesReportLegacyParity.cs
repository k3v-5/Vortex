using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<IReadOnlyList<string>>> GetBillingSeriesOptionsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<string>>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var series = await _context.FreightInvoices
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Serie != string.Empty)
            .Select(x => x.Serie)
            .Distinct()
            .OrderBy(s => s)
            .ToListAsync(ct);

        return Result<IReadOnlyList<string>>.Success(series);
    }

    public async Task<Result<BillingBalancesReportResultLegacyDto>> QueryBillingBalancesReportLegacyAsync(
        int companyId,
        int? customerId = null,
        string? customerNameFilter = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int balanceFilterMode = 0,
        string? alias = null,
        string? serie = null,
        bool includeInTransit = false,
        bool? contraReceiptFilter = null,
        bool includeCreditNotes = false,
        bool includeCancelled = false,
        DateTime? paymentStartDateUtc = null,
        DateTime? paymentEndDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<BillingBalancesReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default window (brwReporteFacturacionSaldo*.aspx.cs): Today-30d .. Today
        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? nowUtc.AddDays(-30)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(
            rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd,
            DateTimeKind.Utc);

        var availableSeries = await _context.FreightInvoices
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Serie != string.Empty)
            .Select(x => x.Serie)
            .Distinct()
            .OrderBy(s => s)
            .ToListAsync(ct);

        var query = _context.FreightInvoices
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.CreatedAtUtc >= start && x.CreatedAtUtc <= end);

        if (!includeCancelled)
            query = query.Where(x => x.Status != FreightInvoiceStatus.Cancelled);

        if (!includeInTransit)
            query = query.Where(x => x.Status == FreightInvoiceStatus.Stamped);

        if (customerId is > 0)
            query = query.Where(x => x.CustomerId == customerId.Value);

        if (!string.IsNullOrWhiteSpace(customerNameFilter))
        {
            var term = customerNameFilter.Trim();
            query = query.Where(x => x.CustomerName.Contains(term) || x.CustomerRfc.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(alias))
        {
            var term = alias.Trim();
            query = query.Where(x => x.CustomerName.Contains(term) || x.Folio.Contains(term) || x.Serie.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(serie))
        {
            var term = serie.Trim();
            query = query.Where(x => x.Serie == term);
        }

        var invoices = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .ToListAsync(ct);

        var invoiceIds = invoices.Select(i => i.Id).ToList();

        var payQuery = from item in _context.CustomerPaymentApplicationItemRecords.AsNoTracking()
                       join app in _context.CustomerPaymentApplicationRecords.AsNoTracking() on item.AplicacionId equals app.Id
                       where !app.IsDeleted && app.CompanyId == companyId && invoiceIds.Contains(item.FacturaId)
                       select new { item, app };

        if (paymentStartDateUtc.HasValue)
        {
            var pStart = DateTime.SpecifyKind(paymentStartDateUtc.Value.Date, DateTimeKind.Utc);
            payQuery = payQuery.Where(x => x.app.FechaAplicacion >= pStart);
        }

        if (paymentEndDateUtc.HasValue)
        {
            var pEnd = DateTime.SpecifyKind(
                paymentEndDateUtc.Value.TimeOfDay == TimeSpan.Zero ? paymentEndDateUtc.Value.Date.AddDays(1).AddTicks(-1) : paymentEndDateUtc.Value,
                DateTimeKind.Utc);
            payQuery = payQuery.Where(x => x.app.FechaAplicacion <= pEnd);
        }

        var payRows = invoiceIds.Count == 0 ? new() : await payQuery.OrderBy(x => x.app.FechaAplicacion).ToListAsync(ct);

        var payLookup = payRows
            .GroupBy(x => x.item.FacturaId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => new BillingInvoicePaymentBreakdownLegacyDto(
                    x.app.Id,
                    x.app.Folio,
                    x.app.FechaAplicacion,
                    x.item.NumParcialidad,
                    x.item.ImpPagado,
                    x.item.ImpSaldoInsoluto,
                    x.app.Estatus)).ToList());

        var crLookup = invoiceIds.Count == 0
            ? new Dictionary<int, string>()
            : (await (
                from link in _context.CustomerContraReceiptInvoices.AsNoTracking()
                join cr in _context.CustomerContraReceipts.AsNoTracking() on link.CustomerContraReceiptId equals cr.Id
                where !link.IsDeleted && !cr.IsDeleted && link.CompanyId == companyId && invoiceIds.Contains(link.FreightInvoiceId) && cr.Status == "ACTIVO"
                orderby cr.Id descending
                select new { link.FreightInvoiceId, cr.ContraReceiptFolio }
            ).ToListAsync(ct))
            .GroupBy(x => x.FreightInvoiceId)
            .ToDictionary(g => g.Key, g => g.First().ContraReceiptFolio);

        var mapped = invoices.Select(inv =>
        {
            var apps = payLookup.TryGetValue(inv.Id, out var list) ? list : new List<BillingInvoicePaymentBreakdownLegacyDto>();
            var paid = apps.Sum(a => a.PaidAmount);
            var outstanding = Math.Max(0m, inv.TotalAmount - paid);
            var hasCr = crLookup.TryGetValue(inv.Id, out var crFolio);

            return new BillingBalanceReportItemLegacyDto(
                inv.Id,
                inv.Serie,
                inv.Folio,
                inv.CustomerId,
                inv.CustomerName,
                inv.CustomerRfc,
                inv.Currency,
                inv.CreatedAtUtc,
                inv.TimbradoAtUtc,
                inv.Subtotal,
                inv.VatAmount,
                inv.RetentionVatAmount,
                inv.TotalAmount,
                paid,
                outstanding,
                hasCr,
                crFolio ?? string.Empty,
                inv.Status == FreightInvoiceStatus.CancellationRequested,
                inv.Status.ToString(),
                inv.FiscalUuid ?? string.Empty,
                apps);
        }).ToList();

        if (contraReceiptFilter.HasValue)
            mapped = mapped.Where(i => i.HasContraReceipt == contraReceiptFilter.Value).ToList();

        mapped = balanceFilterMode switch
        {
            1 => mapped.Where(i => i.OutstandingBalance > 0m).ToList(),
            2 => mapped.Where(i => i.OutstandingBalance <= 0m).ToList(),
            _ => mapped
        };

        return Result<BillingBalancesReportResultLegacyDto>.Success(
            new BillingBalancesReportResultLegacyDto(
                companyId,
                start,
                end,
                availableSeries,
                mapped.Count,
                mapped.Sum(i => i.Subtotal),
                mapped.Sum(i => i.VatAmount),
                mapped.Sum(i => i.RetentionVatAmount),
                mapped.Sum(i => i.TotalAmount),
                mapped.Sum(i => i.PaidAmount),
                mapped.Sum(i => i.OutstandingBalance),
                mapped));
    }
}
