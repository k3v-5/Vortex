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

public partial class TreasuryService
{
    public async Task<Result<List<VendorInvoiceBrowserRowLegacyDto>>> BrowseVendorInvoicesLegacyAsync(
        VendorInvoiceBrowserFilterLegacyRequest filter,
        CancellationToken ct = default)
    {
        var val = await new VendorInvoiceBrowserFilterLegacyRequestValidator().ValidateAsync(filter, ct);
        if (!val.IsValid)
            return Result<List<VendorInvoiceBrowserRowLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var query = _context.VendorInvoices
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == filter.CompanyId);

        if (filter.OnlyPending)
            query = query.Where(x => x.CurrentBalance > 0m && x.Status != "CANCELADA");

        if (filter.VendorId is > 0)
            query = query.Where(x => x.VendorId == filter.VendorId.Value);

        if (!string.IsNullOrWhiteSpace(filter.Status) && !string.Equals(filter.Status.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var statusNorm = filter.Status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Status.ToUpper() == statusNorm);
        }

        if (filter.StartDateUtc.HasValue)
            query = query.Where(x => x.IssueDateUtc >= filter.StartDateUtc.Value);

        if (filter.EndDateUtc.HasValue)
            query = query.Where(x => x.IssueDateUtc <= filter.EndDateUtc.Value);

        if (!string.IsNullOrWhiteSpace(filter.Filter))
        {
            var term = filter.Filter.Trim().ToLowerInvariant();
            query = query.Where(x =>
                x.Folio.ToLower().Contains(term) ||
                x.Series.ToLower().Contains(term) ||
                x.VendorLegalName.ToLower().Contains(term) ||
                x.VendorRfc.ToLower().Contains(term) ||
                x.Uuid.ToLower().Contains(term));
        }

        var rows = await query
            .OrderByDescending(x => x.IssueDateUtc)
            .ThenByDescending(x => x.Id)
            .ToListAsync(ct);

        var dtos = rows.Select(x => new VendorInvoiceBrowserRowLegacyDto(
            x.Id,
            x.CompanyId,
            x.VendorId,
            x.InvoiceNumber,
            x.VendorRfc,
            x.VendorLegalName,
            x.Uuid,
            x.IssueDateUtc,
            x.Subtotal,
            x.VatRetentionAmount,
            x.TotalAmount,
            x.CurrentBalance,
            x.Status,
            x.DueDateUtc,
            x.IsThreeWayMatched,
            x.IsSatCompliant)).ToList();

        return Result<List<VendorInvoiceBrowserRowLegacyDto>>.Success(dtos);
    }

    public async Task<Result<List<DepositCollectionApplicationRowLegacyDto>>> BrowseDepositCollectionApplicationsAsync(
        DepositCollectionApplicationFilterLegacyRequest filter,
        CancellationToken ct = default)
    {
        var val = await new DepositCollectionApplicationFilterLegacyRequestValidator().ValidateAsync(filter, ct);
        if (!val.IsValid)
            return Result<List<DepositCollectionApplicationRowLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var query = _context.CustomerPaymentApplicationRecords
            .Include(a => a.Deposito)
            .Include(a => a.Partidas)
            .Include(a => a.ComplementoPago)
            .AsNoTracking()
            .Where(a => !a.IsDeleted && a.CompanyId == filter.CompanyId);

        if (!string.IsNullOrWhiteSpace(filter.Status) && !string.Equals(filter.Status.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var stNorm = filter.Status.Trim().ToUpperInvariant();
            query = query.Where(a => a.Estatus.ToUpper() == stNorm);
        }

        if (filter.StartDateUtc.HasValue)
            query = query.Where(a => a.FechaAplicacion >= filter.StartDateUtc.Value);

        if (filter.EndDateUtc.HasValue)
            query = query.Where(a => a.FechaAplicacion <= filter.EndDateUtc.Value);

        var applications = await query
            .OrderByDescending(a => a.FechaAplicacion)
            .ThenByDescending(a => a.Id)
            .ToListAsync(ct);

        var rows = new List<DepositCollectionApplicationRowLegacyDto>();

        foreach (var app in applications)
        {
            var paymentMethod = app.ComplementoPago?.FormaPagoSat ?? app.Deposito?.TipoDeposito ?? "03";
            var referenceKey = !string.IsNullOrWhiteSpace(app.Deposito?.ClaveRastreo)
                ? app.Deposito.ClaveRastreo
                : (app.Deposito?.ReferenciaSpei ?? app.Folio);

            if (!string.IsNullOrWhiteSpace(filter.PaymentMethodSat) &&
                !string.Equals(filter.PaymentMethodSat.Trim(), "TODAS", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(paymentMethod, filter.PaymentMethodSat.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (app.Partidas.Count == 0)
            {
                rows.Add(new DepositCollectionApplicationRowLegacyDto(
                    app.Id,
                    0,
                    app.CompanyId,
                    app.Folio,
                    app.ClienteNombre,
                    string.Empty,
                    string.Empty,
                    app.FechaAplicacion,
                    app.MontoTotalAplicado + app.SaldoRestanteDeposito,
                    app.MontoTotalAplicado,
                    app.SaldoRestanteDeposito,
                    1,
                    paymentMethod,
                    referenceKey,
                    app.Estatus));
                continue;
            }

            foreach (var item in app.Partidas)
            {
                var invoiceFolio = string.IsNullOrWhiteSpace(item.SerieDR) ? item.FolioDR : $"{item.SerieDR}-{item.FolioDR}";
                rows.Add(new DepositCollectionApplicationRowLegacyDto(
                    app.Id,
                    item.Id,
                    app.CompanyId,
                    app.Folio,
                    app.ClienteNombre,
                    invoiceFolio,
                    item.UuidFactura,
                    app.FechaAplicacion,
                    item.ImpSaldoAnt,
                    item.ImpPagado,
                    item.ImpSaldoInsoluto,
                    item.NumParcialidad,
                    paymentMethod,
                    referenceKey,
                    app.Estatus));
            }
        }

        if (!string.IsNullOrWhiteSpace(filter.Filter))
        {
            var term = filter.Filter.Trim().ToLowerInvariant();
            rows = rows.Where(r =>
                r.ApplicationFolio.ToLower().Contains(term) ||
                r.CustomerName.ToLower().Contains(term) ||
                r.InvoiceFolio.ToLower().Contains(term) ||
                r.InvoiceUuid.ToLower().Contains(term) ||
                r.ReferenceOrTrackingKey.ToLower().Contains(term)).ToList();
        }

        return Result<List<DepositCollectionApplicationRowLegacyDto>>.Success(rows);
    }
}
