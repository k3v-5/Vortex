using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<CxpOrderApplicationsGridDto>> GetCxpOrderApplicationsGridLegacyAsync(
        int companyId,
        int? vendorInvoiceId = null,
        int? serviceOrderId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CxpOrderApplicationsGridDto>.Failure("Empresa requerida.");

        CxpOrderHeaderSummaryDto? header = null;
        if (vendorInvoiceId.HasValue && vendorInvoiceId.Value > 0)
        {
            var invoice = await _context.VendorInvoices
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.CompanyId == companyId && v.Id == vendorInvoiceId.Value && !v.IsDeleted, ct);
            if (invoice is null)
                return Result<CxpOrderApplicationsGridDto>.Failure("Factura CXP no encontrada.", "NOT_FOUND");

            header = await BuildCxpOrderHeaderAsync(companyId, invoice, ct);
        }

        var appsQuery = _context.CxpOrderApplicationRecords
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && a.Status == "ACTIVO");

        if (vendorInvoiceId.HasValue && vendorInvoiceId.Value > 0)
            appsQuery = appsQuery.Where(a => a.VendorInvoiceId == vendorInvoiceId.Value);

        if (serviceOrderId.HasValue && serviceOrderId.Value > 0)
            appsQuery = appsQuery.Where(a => a.ServiceOrderId == serviceOrderId.Value);

        var apps = await appsQuery
            .OrderByDescending(a => a.AppliedAtUtc)
            .ThenByDescending(a => a.Id)
            .ToListAsync(ct);

        var orderIds = apps.Select(a => a.ServiceOrderId).Distinct().ToList();
        var orderFolios = orderIds.Count == 0
            ? new Dictionary<int, string>()
            : await _context.CustomerFreightOrders
                .AsNoTracking()
                .Where(o => o.CompanyId == companyId && orderIds.Contains(o.Id))
                .ToDictionaryAsync(o => o.Id, o => o.Folio, ct);

        var rows = apps.Select(a => new CxpOrderApplicationRowDto(
            a.Id,
            a.CompanyId,
            a.VendorInvoiceId,
            a.ServiceOrderId,
            orderFolios.TryGetValue(a.ServiceOrderId, out var folio) ? folio : $"PED-{a.ServiceOrderId}",
            a.AppliedAmount,
            a.SourceScreen,
            a.AppliedAtUtc,
            a.Status)).ToList();

        return Result<CxpOrderApplicationsGridDto>.Success(new CxpOrderApplicationsGridDto(header, rows));
    }

    public async Task<Result<ApplyCxpToOrderResponseDto>> ApplyCxpToOrderLegacyAsync(
        int companyId,
        ApplyCxpToOrderRequest request,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ApplyCxpToOrderResponseDto>.Failure("Empresa requerida.");
        if (request.ServiceOrderId <= 0)
            return Result<ApplyCxpToOrderResponseDto>.Failure("Se debe seleccionar el pedido antes de relacionar una CXP.");
        if (request.VendorInvoiceId <= 0)
            return Result<ApplyCxpToOrderResponseDto>.Failure("Favor de seleccionar una CXP.");
        if (request.AppliedAmount <= 0m)
            return Result<ApplyCxpToOrderResponseDto>.Failure("El monto debe de ser mayor a 0.");

        var invoice = await _context.VendorInvoices
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.CompanyId == companyId && v.Id == request.VendorInvoiceId && !v.IsDeleted, ct);
        if (invoice is null)
            return Result<ApplyCxpToOrderResponseDto>.Failure("Factura CXP no encontrada.", "NOT_FOUND");

        var order = await _context.CustomerFreightOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.CompanyId == companyId && o.Id == request.ServiceOrderId && !o.IsDeleted, ct);
        if (order is null)
            return Result<ApplyCxpToOrderResponseDto>.Failure("Pedido no encontrado.", "NOT_FOUND");

        var existingApplied = await _context.CxpOrderApplicationRecords
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && a.VendorInvoiceId == invoice.Id && !a.IsDeleted && a.Status == "ACTIVO")
            .SumAsync(a => a.AppliedAmount, ct);

        var available = invoice.TotalAmount - existingApplied;
        if (request.AppliedAmount > available)
            return Result<ApplyCxpToOrderResponseDto>.Failure("El monto excede el saldo disponible.");

        var normalizedActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        var now = DateTime.UtcNow;
        var entity = new CxpOrderApplicationRecord
        {
            CompanyId = companyId,
            VendorInvoiceId = invoice.Id,
            ServiceOrderId = order.Id,
            AppliedAmount = request.AppliedAmount,
            SourceScreen = "AplicaCxpPedido",
            AppliedAtUtc = now,
            Status = "ACTIVO",
            Notes = (request.Notes ?? string.Empty).Trim(),
            CreatedAtUtc = now,
            CreatedBy = normalizedActor,
            UpdatedAtUtc = now,
            UpdatedBy = normalizedActor
        };
        _context.CxpOrderApplicationRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        var header = await BuildCxpOrderHeaderAsync(companyId, invoice, ct);
        var dto = new CxpOrderApplicationRowDto(
            entity.Id,
            entity.CompanyId,
            entity.VendorInvoiceId,
            entity.ServiceOrderId,
            order.Folio,
            entity.AppliedAmount,
            entity.SourceScreen,
            entity.AppliedAtUtc,
            entity.Status);

        return Result<ApplyCxpToOrderResponseDto>.Success(
            new ApplyCxpToOrderResponseDto("Se aplicó el monto correctamente.", dto, header));
    }

    public async Task<Result<string>> RemoveCxpOrderApplicationLegacyAsync(
        int companyId,
        int applicationId,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _context.CxpOrderApplicationRecords
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == applicationId && !a.IsDeleted && a.Status == "ACTIVO", ct);
        if (entity is null)
            return Result<string>.Failure("No fue posible quitar el pedido. Por favor intente de nuevo.", "NOT_FOUND");

        var now = DateTime.UtcNow;
        var normalizedActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        entity.Status = "CANCELADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = now;
        entity.DeletedBy = normalizedActor;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = normalizedActor;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Se quitó el pedido correctamente.");
    }

    public async Task<Result<InvoicePaymentApplicationsReportDto>> QueryInvoicePaymentApplicationsLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? clientFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<InvoicePaymentApplicationsReportDto>.Failure("Empresa requerida.");

        var rows = await LoadInvoicePaymentApplicationRowsAsync(companyId, startDateUtc, endDateUtc, clientFilter, ct);
        var totals = ComputeInvoicePaymentApplicationTotals(rows);
        return Result<InvoicePaymentApplicationsReportDto>.Success(new InvoicePaymentApplicationsReportDto(rows, totals));
    }

    public async Task<Result<InvoicePaymentApplicationsExportDto>> ExportInvoicePaymentApplicationsLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? clientFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<InvoicePaymentApplicationsExportDto>.Failure("Empresa requerida.");

        var rows = await LoadInvoicePaymentApplicationRowsAsync(companyId, startDateUtc, endDateUtc, clientFilter, ct);
        var totals = ComputeInvoicePaymentApplicationTotals(rows);
        var esMx = CultureInfo.GetCultureInfo("es-MX");

        var sb = new StringBuilder();
        sb.Append("<table><thead><tr><th>Folio</th><th>Deposito</th><th>Fecha</th><th>Factura</th><th>Cliente</th><th>Saldo Anterior</th><th>Monto Pagado</th><th>Saldo Insoluto</th><th>IVA 16%</th><th>Ret IVA 4%</th></tr></thead><tbody>");
        foreach (var r in rows)
        {
            sb.Append("<tr>")
              .Append($"<td>{WebUtility.HtmlEncode(r.ApplicationFolio)}</td>")
              .Append($"<td>{WebUtility.HtmlEncode(r.DepositFolio)}</td>")
              .Append($"<td>{r.ApplicationDateUtc:yyyy-MM-dd}</td>")
              .Append($"<td>{WebUtility.HtmlEncode($"{r.Series}-{r.Folio}")}</td>")
              .Append($"<td>{WebUtility.HtmlEncode(r.ClientName)}</td>")
              .Append($"<td>{r.PreviousBalance.ToString("C2", esMx)}</td>")
              .Append($"<td>{r.PaidAmount.ToString("C2", esMx)}</td>")
              .Append($"<td>{r.RemainingBalance.ToString("C2", esMx)}</td>")
              .Append($"<td>{r.Iva16Amount.ToString("C2", esMx)}</td>")
              .Append($"<td>{r.RetentionIva4Amount.ToString("C2", esMx)}</td>")
              .Append("</tr>");
        }
        sb.Append($"<tr><td colspan='5'><strong>TOTALES ({totals.TotalRows})</strong></td><td>{totals.TotalPreviousBalance.ToString("C2", esMx)}</td><td>{totals.TotalPaidAmount.ToString("C2", esMx)}</td><td>{totals.TotalRemainingBalance.ToString("C2", esMx)}</td><td>{totals.TotalIva16Amount.ToString("C2", esMx)}</td><td>{totals.TotalRetentionIva4Amount.ToString("C2", esMx)}</td></tr>");
        sb.Append("</tbody></table>");

        return Result<InvoicePaymentApplicationsExportDto>.Success(new InvoicePaymentApplicationsExportDto(
            $"AplicacionesDePagoAFacturas{Guid.NewGuid():N}.xls",
            "application/vnd.ms-excel",
            sb.ToString(),
            totals));
    }

    private async Task<CxpOrderHeaderSummaryDto> BuildCxpOrderHeaderAsync(
        int companyId,
        VendorInvoice invoice,
        CancellationToken ct)
    {
        var applied = await _context.CxpOrderApplicationRecords
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && a.VendorInvoiceId == invoice.Id && !a.IsDeleted && a.Status == "ACTIVO")
            .SumAsync(a => a.AppliedAmount, ct);

        return new CxpOrderHeaderSummaryDto(
            invoice.Id,
            invoice.VendorLegalName,
            invoice.Uuid,
            invoice.InvoiceNumber,
            invoice.TotalAmount,
            applied,
            invoice.TotalAmount - applied);
    }

    private async Task<IReadOnlyList<InvoicePaymentApplicationRowDto>> LoadInvoicePaymentApplicationRowsAsync(
        int companyId,
        DateTime? startDateUtc,
        DateTime? endDateUtc,
        string? clientFilter,
        CancellationToken ct)
    {
        var query = from item in _context.CustomerPaymentApplicationItemRecords.AsNoTracking()
                    join app in _context.CustomerPaymentApplicationRecords.AsNoTracking() on item.AplicacionId equals app.Id
                    join dep in _context.CustomerBankDepositRecords.AsNoTracking() on app.DepositoId equals dep.Id into depGroup
                    from dep in depGroup.DefaultIfEmpty()
                    where app.CompanyId == companyId && !app.IsDeleted
                    select new { item, app, dep };

        if (startDateUtc.HasValue)
        {
            var start = startDateUtc.Value.Date;
            query = query.Where(x => x.app.FechaAplicacion >= start);
        }

        if (endDateUtc.HasValue)
        {
            var end = endDateUtc.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(x => x.app.FechaAplicacion <= end);
        }

        if (!string.IsNullOrWhiteSpace(clientFilter))
        {
            string f = clientFilter.Trim().ToUpperInvariant();
            query = query.Where(x => x.app.ClienteNombre.ToUpper().Contains(f));
        }

        return await query
            .OrderByDescending(x => x.app.FechaAplicacion)
            .ThenByDescending(x => x.item.Id)
            .Select(x => new InvoicePaymentApplicationRowDto(
                x.item.Id,
                x.app.Id,
                x.app.Folio,
                x.dep != null ? x.dep.Folio : string.Empty,
                x.dep != null ? x.dep.ReferenciaSpei : string.Empty,
                x.app.FechaAplicacion,
                x.item.FacturaId,
                x.item.SerieDR,
                x.item.FolioDR,
                x.item.UuidFactura,
                x.app.ClienteNombre,
                x.item.MonedaDR,
                x.item.EquivalenciaDR,
                x.item.NumParcialidad,
                x.item.ImpSaldoAnt,
                x.item.ImpPagado,
                x.item.ImpSaldoInsoluto,
                x.item.BaseIva16,
                x.item.ImporteIva16,
                x.item.RetencionIva4,
                x.app.Estatus))
            .ToListAsync(ct);
    }

    private static InvoicePaymentApplicationsTotalsDto ComputeInvoicePaymentApplicationTotals(IReadOnlyList<InvoicePaymentApplicationRowDto> rows)
    {
        var esMx = CultureInfo.GetCultureInfo("es-MX");
        var totalPaid = rows.Sum(r => r.PaidAmount);
        return new InvoicePaymentApplicationsTotalsDto(
            rows.Count,
            rows.Sum(r => r.PreviousBalance),
            totalPaid,
            rows.Sum(r => r.RemainingBalance),
            rows.Sum(r => r.BaseIva16),
            rows.Sum(r => r.Iva16Amount),
            rows.Sum(r => r.RetentionIva4Amount),
            totalPaid.ToString("C2", esMx));
    }
}
