using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Treasury.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<RemittanceReportWave02Dto>> QueryRemittanceReportWave02Async(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? category = null,
        string? referenceSearch = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RemittanceReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.BankMovements
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(m => !m.IsDeleted && m.CompanyId == companyId);

        if (startDateUtc.HasValue)
        {
            var s = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(m => m.MovementDateUtc >= s);
        }

        if (endDateUtc.HasValue)
        {
            var e = DateTime.SpecifyKind(endDateUtc.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            query = query.Where(m => m.MovementDateUtc <= e);
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var term = category.Trim();
            query = query.Where(m => m.Category.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(referenceSearch))
        {
            var term = referenceSearch.Trim();
            query = query.Where(m => m.ReferenceNumber.Contains(term) || m.MovementFolio.Contains(term) || m.Concept.Contains(term));
        }

        var items = await query
            .OrderByDescending(m => m.MovementDateUtc)
            .ThenByDescending(m => m.Id)
            .Select(m => new RemittanceReportItemWave02Dto(
                m.Id,
                m.BankAccountId,
                m.MovementFolio,
                m.MovementType,
                m.Category,
                m.Amount,
                m.Currency,
                m.MovementDateUtc,
                m.ReferenceNumber,
                m.Concept,
                m.BeneficiaryOrClientName,
                m.Status))
            .ToListAsync(ct);

        var message = items.Count == 0 ? "No se encontraron registros." : null;
        return Result<RemittanceReportWave02Dto>.Success(
            new RemittanceReportWave02Dto(companyId, items.Count, items.Sum(i => i.Amount), message, items));
    }

    public async Task<Result<OverdueCollectedAgingReportWave02Dto>> QueryOverdueCollectedBalanceWave02Async(
        int companyId,
        DateTime? cutoffDateUtc = null,
        int intervalDays = 30,
        string? customerSearch = null,
        bool includeDetail = true,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<OverdueCollectedAgingReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var interval = intervalDays <= 0 ? 30 : intervalDays;
        var cutoff = DateTime.SpecifyKind((cutoffDateUtc ?? DateTime.UtcNow).Date, DateTimeKind.Utc);

        var query = _context.FreightInvoices
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(i => !i.IsDeleted && i.CompanyId == companyId && i.Status != FreightInvoiceStatus.Cancelled);

        if (!string.IsNullOrWhiteSpace(customerSearch))
        {
            var term = customerSearch.Trim();
            query = query.Where(i => i.CustomerName.Contains(term) || i.CustomerRfc.Contains(term));
        }

        var invoices = await query.OrderByDescending(i => i.CreatedAtUtc).ToListAsync(ct);
        var invoiceIds = invoices.Select(i => i.Id).ToList();

        var paymentsByInvoice = invoiceIds.Count == 0
            ? new System.Collections.Generic.Dictionary<int, decimal>()
            : await _context.CustomerPaymentApplicationItemRecords
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(p => invoiceIds.Contains(p.FacturaId))
                .GroupBy(p => p.FacturaId)
                .Select(g => new { FacturaId = g.Key, Paid = g.Sum(x => x.ImpPagado) })
                .ToDictionaryAsync(x => x.FacturaId, x => x.Paid, ct);

        var items = invoices.Select(i =>
        {
            var issued = (i.TimbradoAtUtc ?? i.CreatedAtUtc).Date;
            var days = Math.Max(0, (int)(cutoff - issued).TotalDays);
            var collected = paymentsByInvoice.TryGetValue(i.Id, out var paid) ? paid : 0m;
            var outstanding = Math.Max(0m, i.TotalAmount - collected);
            var bucket = days <= interval
                ? $"0-{interval}"
                : days <= interval * 2
                    ? $"{interval + 1}-{interval * 2}"
                    : days <= interval * 3
                        ? $"{interval * 2 + 1}-{interval * 3}"
                        : $">{interval * 3}";

            return new OverdueCollectedAgingItemWave02Dto(
                i.Id,
                i.Folio,
                i.CustomerId,
                i.CustomerName,
                i.TimbradoAtUtc ?? i.CreatedAtUtc,
                i.TotalAmount,
                collected,
                outstanding,
                days,
                bucket,
                i.Status.ToString());
        }).ToList();

        var totalInvoiced = items.Sum(x => x.TotalAmount);
        var totalCollected = items.Sum(x => x.CollectedAmount);
        var totalOutstanding = items.Sum(x => x.OutstandingBalance);
        var returnedItems = includeDetail ? items : new System.Collections.Generic.List<OverdueCollectedAgingItemWave02Dto>();

        return Result<OverdueCollectedAgingReportWave02Dto>.Success(
            new OverdueCollectedAgingReportWave02Dto(
                companyId,
                cutoff,
                interval,
                items.Count,
                totalInvoiced,
                totalCollected,
                totalOutstanding,
                returnedItems));
    }
}
