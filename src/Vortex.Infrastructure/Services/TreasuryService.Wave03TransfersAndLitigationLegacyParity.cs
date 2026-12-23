using System;
using System.Collections.Generic;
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
    public async Task<Result<AccountTransfersReportWave03Dto>> QueryAccountTransfersReportWave03Async(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? referenceSearch = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AccountTransfersReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.BankMovements
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(m => !m.IsDeleted
                && m.CompanyId == companyId
                && (m.Category == "TRASPASO" || m.MovementType == "TRASPASO"));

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

        if (!string.IsNullOrWhiteSpace(referenceSearch))
        {
            var term = referenceSearch.Trim();
            query = query.Where(m => m.ReferenceNumber.Contains(term) || m.MovementFolio.Contains(term) || m.Concept.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(m => m.Status.ToUpper() == st);
        }

        var items = await query
            .OrderByDescending(m => m.MovementDateUtc)
            .ThenByDescending(m => m.Id)
            .Select(m => new AccountTransferItemWave03Dto(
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
                m.Status))
            .ToListAsync(ct);

        return Result<AccountTransfersReportWave03Dto>.Success(
            new AccountTransfersReportWave03Dto(companyId, items.Count, items.Sum(i => i.Amount), items));
    }

    public async Task<Result<CancelAccountTransferWave03Response>> CancelAccountTransferWave03Async(
        int companyId,
        int movementId,
        string? performedBy = null,
        CancellationToken ct = default)
    {
        var mov = await _context.BankMovements
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(m => !m.IsDeleted && m.CompanyId == companyId && m.Id == movementId, ct);

        if (mov is null || string.Equals(mov.Status, "CANCELADO", StringComparison.OrdinalIgnoreCase))
        {
            return Result<CancelAccountTransferWave03Response>.Failure(
                "El registro no fue actualizado! intente mas tarde o llame a soporte por favor.",
                "VALIDATION_ERROR");
        }

        var user = string.IsNullOrWhiteSpace(performedBy) ? "system" : performedBy.Trim();
        var now = DateTime.UtcNow;

        mov.Status = "CANCELADO";
        mov.IsDeleted = true;
        mov.DeletedBy = user;
        mov.DeletedAtUtc = now;
        mov.UpdatedBy = user;
        mov.UpdatedAtUtc = now;

        await _context.SaveChangesAsync(ct);

        return Result<CancelAccountTransferWave03Response>.Success(
            new CancelAccountTransferWave03Response(mov.Id, mov.MovementFolio, mov.Status, "Traspaso cancelado correctamente."));
    }

    public async Task<Result<InvoiceLitigationBalancesReportWave03Dto>> QueryInvoiceLitigationBalancesWave03Async(
        int companyId,
        string? customerSearch = null,
        string? folio = null,
        bool? onlyPending = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<InvoiceLitigationBalancesReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.FreightInvoices
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(i => !i.IsDeleted && i.CompanyId == companyId && i.Status != FreightInvoiceStatus.Cancelled);

        if (!string.IsNullOrWhiteSpace(customerSearch))
        {
            var term = customerSearch.Trim();
            query = query.Where(i => i.CustomerName.Contains(term) || i.CustomerRfc.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            query = query.Where(i => i.Folio.Contains(term) || i.Serie.Contains(term));
        }

        var invoices = await query.OrderByDescending(i => i.CreatedAtUtc).ToListAsync(ct);
        var ids = invoices.Select(i => i.Id).ToList();

        var paidMap = ids.Count == 0
            ? new Dictionary<int, decimal>()
            : await _context.CustomerPaymentApplicationItemRecords
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(p => ids.Contains(p.FacturaId))
                .GroupBy(p => p.FacturaId)
                .Select(g => new { g.Key, Paid = g.Sum(x => x.ImpPagado) })
                .ToDictionaryAsync(x => x.Key, x => x.Paid, ct);

        var items = invoices.Select(i =>
        {
            paidMap.TryGetValue(i.Id, out var paid);
            var outstanding = Math.Max(0m, i.TotalAmount - paid);
            return new InvoiceLitigationBalanceItemWave03Dto(
                i.Id,
                i.Serie,
                i.Folio,
                i.CustomerId,
                i.CustomerName,
                i.TimbradoAtUtc ?? i.CreatedAtUtc,
                i.TotalAmount,
                paid,
                outstanding,
                i.Status.ToString());
        }).Where(x => onlyPending != true || x.OutstandingBalance > 0m).ToList();

        return Result<InvoiceLitigationBalancesReportWave03Dto>.Success(
            new InvoiceLitigationBalancesReportWave03Dto(
                companyId,
                items.Count,
                items.Sum(i => i.TotalAmount),
                items.Sum(i => i.CollectedAmount),
                items.Sum(i => i.OutstandingBalance),
                items));
    }
}
