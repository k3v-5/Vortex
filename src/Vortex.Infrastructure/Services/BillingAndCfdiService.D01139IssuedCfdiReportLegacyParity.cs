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

public partial class BillingAndCfdiService
{
    // =========================================================================
    // L718: brwCFDIEmitidos.aspx (IssuedCfdiCounterReportRecords)
    // Legacy: stp_reporte_contadores_CFDI_emitidos_v4 / brwCFDIEmitidos.aspx.cs
    // =========================================================================

    public async Task<Result<IssuedCfdiCounterReportResultLegacyDto>> GetIssuedCfdiCounterReportAsync(
        IssuedCfdiCounterReportFilterLegacyRequest filter,
        CancellationToken ct = default)
    {
        try
        {
            if (filter.CompanyId <= 0)
                return Result<IssuedCfdiCounterReportResultLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

            var start = filter.StartDateUtc ?? DateTime.UtcNow.AddDays(-30);
            var end = filter.EndDateUtc ?? DateTime.UtcNow;

            var query = _dbContext.IssuedCfdiCounterReportRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == filter.CompanyId
                    && x.IssuedDateUtc >= start && x.IssuedDateUtc <= end);

            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                var st = filter.Status.Trim().ToUpperInvariant();
                query = query.Where(x => x.Status.ToUpper() == st);
            }

            if (!string.IsNullOrWhiteSpace(filter.DocumentType))
            {
                var dt = filter.DocumentType.Trim().ToUpperInvariant();
                query = query.Where(x => x.DocumentType.ToUpper() == dt);
            }

            if (filter.InvoiceId.HasValue && filter.InvoiceId.Value > 0)
                query = query.Where(x => x.InvoiceId == filter.InvoiceId.Value);

            if (filter.CustomerId.HasValue && filter.CustomerId.Value > 0)
                query = query.Where(x => x.CustomerId == filter.CustomerId.Value);

            if (!string.IsNullOrWhiteSpace(filter.Folio))
            {
                var fl = filter.Folio.Trim().ToUpperInvariant();
                query = query.Where(x => x.Folio.ToUpper().Contains(fl));
            }

            if (!string.IsNullOrWhiteSpace(filter.Series))
            {
                var sr = filter.Series.Trim().ToUpperInvariant();
                query = query.Where(x => x.Series.ToUpper() == sr);
            }

            if (!string.IsNullOrWhiteSpace(filter.FiscalUuid))
            {
                var uu = filter.FiscalUuid.Trim().ToUpperInvariant();
                query = query.Where(x => x.FiscalUuid.ToUpper().Contains(uu));
            }

            if (!string.IsNullOrWhiteSpace(filter.CustomerName))
            {
                var cn = filter.CustomerName.Trim().ToUpperInvariant();
                query = query.Where(x => x.CustomerName.ToUpper().Contains(cn));
            }

            var entities = await query
                .OrderByDescending(x => x.IssuedDateUtc)
                .ThenByDescending(x => x.Id)
                .ToListAsync(ct);

            var items = entities.Select(MapIssuedCfdiItemDto).ToList();

            var result = new IssuedCfdiCounterReportResultLegacyDto(
                Items: items,
                TotalSubtotal: items.Sum(i => i.SubtotalAmount),
                TotalIva: items.Sum(i => i.IvaAmount),
                TotalIvaRetained: items.Sum(i => i.IvaRetainedAmount),
                TotalNet: items.Sum(i => i.NetAmount));

            return Result<IssuedCfdiCounterReportResultLegacyDto>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<IssuedCfdiCounterReportResultLegacyDto>.Failure(
                $"Error al consultar reporte de CFDIs emitidos: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    private static IssuedCfdiCounterReportItemLegacyDto MapIssuedCfdiItemDto(IssuedCfdiCounterReportRecord x)
    {
        bool isMxn = string.Equals(x.CurrencyCode, "MXN", StringComparison.OrdinalIgnoreCase)
            || string.Equals(x.CurrencyCode, "PESOS", StringComparison.OrdinalIgnoreCase)
            || string.Equals(x.CurrencyCode, "P", StringComparison.OrdinalIgnoreCase);
        decimal factor = isMxn ? 1m : (x.ExchangeRate > 0m ? x.ExchangeRate : 1m);

        return new IssuedCfdiCounterReportItemLegacyDto(
            x.Id,
            x.CompanyId,
            x.InvoiceId,
            x.CustomerId,
            x.Series,
            x.Folio,
            x.FiscalUuid,
            x.CustomerName,
            x.IssuerRfc,
            x.ReceiverRfc,
            x.DocumentType,
            x.IssuedDateUtc,
            x.StampedDateUtc,
            x.CurrencyCode,
            x.ExchangeRate,
            x.SubtotalAmount,
            x.IvaAmount,
            x.IvaRetainedAmount,
            x.NetAmount,
            Math.Round(x.SubtotalAmount * factor, 4),
            Math.Round(x.IvaAmount * factor, 4),
            Math.Round(x.NetAmount * factor, 4),
            x.Status,
            string.Equals(x.Status, "CANCELADA", StringComparison.OrdinalIgnoreCase) ? "#fa8072" : string.Empty);
    }
}
