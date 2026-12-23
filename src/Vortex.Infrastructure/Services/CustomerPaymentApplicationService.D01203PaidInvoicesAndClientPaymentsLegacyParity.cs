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

public partial class CustomerPaymentApplicationService
{
    public async Task<Result<PaidInvoicesVsRepReportResultLegacyDto>> QueryPaidInvoicesVsRepReportLegacyAsync(
        int companyId,
        int complementStatusFilter = -1,
        string? customerSearch = null,
        string? serie = null,
        string? folio = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PaidInvoicesVsRepReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var invQuery = _context.FreightInvoices
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Status != FreightInvoiceStatus.Cancelled);

        if (!string.IsNullOrWhiteSpace(customerSearch))
        {
            var term = customerSearch.Trim();
            invQuery = invQuery.Where(x => x.CustomerName.Contains(term) || x.CustomerRfc.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(serie))
        {
            var term = serie.Trim();
            invQuery = invQuery.Where(x => x.Serie.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            invQuery = invQuery.Where(x => x.Folio.Contains(term));
        }

        var invoices = await invQuery.OrderByDescending(x => x.Id).ToListAsync(ct);
        var invIds = invoices.Select(i => i.Id).ToList();

        var payRows = invIds.Count == 0
            ? new()
            : await (
                from p in _context.CustomerPaymentApplicationItemRecords.AsNoTracking()
                join a in _context.CustomerPaymentApplicationRecords.AsNoTracking() on p.AplicacionId equals a.Id
                where !a.IsDeleted && a.CompanyId == companyId && invIds.Contains(p.FacturaId)
                select new { p.FacturaId, p.AplicacionId, p.ImpPagado }
            ).ToListAsync(ct);

        var paidByInvoice = payRows
            .GroupBy(x => x.FacturaId)
            .ToDictionary(
                g => g.Key,
                g => (Paid: g.Sum(x => x.ImpPagado), AppIds: g.Select(x => x.AplicacionId).Distinct().ToList()));

        var allAppIds = payRows.Select(x => x.AplicacionId).Distinct().ToList();
        var repList = allAppIds.Count == 0
            ? new List<CfdiPaymentComplementRep>()
            : await _context.CfdiPaymentComplementReps
                .AsNoTracking()
                .Where(r => !r.IsDeleted && r.CompanyId == companyId && r.EstatusTimbrado != "Cancelado" && allAppIds.Contains(r.AplicacionId))
                .ToListAsync(ct);

        var repByAppId = repList.GroupBy(r => r.AplicacionId).ToDictionary(g => g.Key, g => g.First());

        var items = new List<PaidInvoiceVsRepItemLegacyDto>();
        foreach (var inv in invoices)
        {
            if (!paidByInvoice.TryGetValue(inv.Id, out var payInfo) || payInfo.Paid <= 0m)
                continue;

            CfdiPaymentComplementRep? matchedRep = null;
            foreach (var appId in payInfo.AppIds)
            {
                if (repByAppId.TryGetValue(appId, out matchedRep))
                    break;
            }

            items.Add(new PaidInvoiceVsRepItemLegacyDto(
                inv.Id,
                inv.Serie,
                inv.Folio,
                inv.CustomerId,
                inv.CustomerName,
                inv.TotalAmount,
                payInfo.Paid,
                matchedRep != null,
                matchedRep?.Id,
                matchedRep?.UuidSat ?? string.Empty,
                matchedRep?.EstatusTimbrado ?? "PENDIENTE"));
        }

        // EstatusComprobante (brwReporteFacturasPagadasComplemento.aspx.cs L47): -1=Todas, 0=Sin REP, 1=Con REP
        if (complementStatusFilter == 0)
            items = items.Where(i => !i.HasPaymentComplementRep).ToList();
        else if (complementStatusFilter == 1)
            items = items.Where(i => i.HasPaymentComplementRep).ToList();

        return Result<PaidInvoicesVsRepReportResultLegacyDto>.Success(
            new PaidInvoicesVsRepReportResultLegacyDto(
                companyId,
                items.Count,
                items.Count(i => i.HasPaymentComplementRep),
                items.Count(i => !i.HasPaymentComplementRep),
                items.Sum(i => i.PaidAmount),
                items));
    }

    public async Task<Result<ClientPaymentsRepReportResultLegacyDto>> QueryClientPaymentsRepReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int statusFilter = 0,
        int? invoiceId = null,
        string? invoiceFolio = null,
        int? depositId = null,
        string? depositFolio = null,
        string? customerName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ClientPaymentsRepReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default window (brwReporteFacturasPagosCliente.aspx.cs L40-41): Today-1mo .. Today
        var nowUtc = DateTime.UtcNow;
        var start = NormalizeUtcStart(startDateUtc ?? nowUtc.AddMonths(-1).Date);
        var end = NormalizeUtcEnd(endDateUtc ?? nowUtc.Date);

        var query = from item in _context.CustomerPaymentApplicationItemRecords.AsNoTracking()
                    join app in _context.CustomerPaymentApplicationRecords.AsNoTracking() on item.AplicacionId equals app.Id
                    where !app.IsDeleted
                        && app.CompanyId == companyId
                        && app.FechaAplicacion >= start
                        && app.FechaAplicacion <= end
                    select new { item, app };

        if (invoiceId is > 0)
            query = query.Where(x => x.item.FacturaId == invoiceId.Value);

        if (!string.IsNullOrWhiteSpace(invoiceFolio))
        {
            var term = invoiceFolio.Trim();
            query = query.Where(x => x.item.FolioDR.Contains(term) || (x.item.SerieDR + x.item.FolioDR).Contains(term));
        }

        if (depositId is > 0)
            query = query.Where(x => x.app.DepositoId == depositId.Value);

        if (!string.IsNullOrWhiteSpace(depositFolio))
        {
            var term = depositFolio.Trim();
            query = query.Where(x => x.app.Folio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(customerName))
        {
            var term = customerName.Trim();
            query = query.Where(x => x.app.ClienteNombre.Contains(term));
        }

        var rawRows = await query
            .OrderByDescending(x => x.app.FechaAplicacion)
            .ThenByDescending(x => x.item.Id)
            .ToListAsync(ct);

        var appIds = rawRows.Select(r => r.app.Id).Distinct().ToList();
        var repLookup = appIds.Count == 0
            ? new Dictionary<int, CfdiPaymentComplementRep>()
            : (await _context.CfdiPaymentComplementReps
                .AsNoTracking()
                .Where(r => !r.IsDeleted && r.CompanyId == companyId && appIds.Contains(r.AplicacionId))
                .ToListAsync(ct))
            .GroupBy(r => r.AplicacionId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(c => c.Id).First());

        var items = rawRows.Select(r =>
        {
            repLookup.TryGetValue(r.app.Id, out var rep);
            return new ClientPaymentRepReportItemLegacyDto(
                r.app.Id,
                r.item.Id,
                r.app.DepositoId,
                rep?.Id,
                rep?.Folio ?? r.app.Folio,
                rep?.UuidSat ?? string.Empty,
                rep?.EstatusTimbrado ?? r.app.Estatus,
                r.app.FechaAplicacion,
                r.app.BeneficiarioId,
                r.app.ClienteNombre,
                r.item.SerieDR,
                r.item.FolioDR,
                r.item.ImpSaldoAnt,
                r.item.ImpPagado,
                r.item.ImpSaldoInsoluto,
                r.item.ImporteIva16,
                r.item.RetencionIva4);
        }).ToList();

        if (statusFilter == 1)
            items = items.Where(i => i.ComplementRepId.HasValue && !string.Equals(i.ComplementStatus, "Cancelado", StringComparison.OrdinalIgnoreCase)).ToList();
        else if (statusFilter == 2)
            items = items.Where(i => !i.ComplementRepId.HasValue).ToList();
        else if (statusFilter == 3)
            items = items.Where(i => string.Equals(i.ComplementStatus, "Cancelado", StringComparison.OrdinalIgnoreCase)).ToList();

        return Result<ClientPaymentsRepReportResultLegacyDto>.Success(
            new ClientPaymentsRepReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Sum(i => i.InvoiceTotalAmount),
                items.Sum(i => i.PaidAmount),
                items.Sum(i => i.PendingBalance),
                items.Sum(i => i.PaidVatAmount),
                items.Sum(i => i.RetainedVatAmount),
                items));
    }

    public async Task<Result<ClientPaymentRepActionResultLegacyDto>> CancelClientPaymentRepLegacyAsync(
        CancelClientPaymentRepLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new CancelClientPaymentRepLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<ClientPaymentRepActionResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var rep = await _context.CfdiPaymentComplementReps
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == request.CompanyId && r.Id == request.ComplementId, ct);

        if (rep == null)
            return Result<ClientPaymentRepActionResultLegacyDto>.Failure("Complemento de pago no encontrado.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();

        rep.EstatusTimbrado = "Cancelado";
        rep.AcuseCancelacion = $"MOTIVO-{request.CancellationReason}-{nowUtc:yyyyMMddHHmmss}";
        rep.UpdatedAtUtc = nowUtc;
        rep.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<ClientPaymentRepActionResultLegacyDto>.Success(
            new ClientPaymentRepActionResultLegacyDto(rep.Id, rep.EstatusTimbrado, "Complemento de pago cancelado."));
    }
}
