using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class BillingAndCfdiService
{
    public async Task<Result<StampedCfdisReportResultLegacyDto>> QueryStampedCfdisReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? folio = null,
        string? serie = null,
        string? tipoComprobante = null,
        string? uuid = null,
        string? rfcReceptor = null,
        string? nombreReceptor = null,
        string? estatus = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<StampedCfdisReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var today = DateTime.UtcNow.Date;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(today.Year, today.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? today.AddDays(1);
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = _dbContext.CfdiBillingDocuments
            .AsNoTracking()
            .Where(x => !x.IsDeleted
                && x.CompanyId == companyId
                && x.FechaEmision >= start
                && x.FechaEmision <= end);

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            query = query.Where(x => x.Folio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(serie))
        {
            var term = serie.Trim();
            query = query.Where(x => x.Serie.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(tipoComprobante))
        {
            var term = tipoComprobante.Trim().ToUpperInvariant();
            query = query.Where(x => x.TipoComprobante.ToUpper() == term);
        }

        if (!string.IsNullOrWhiteSpace(uuid))
        {
            var term = uuid.Trim();
            query = query.Where(x => x.UuidSat != null && x.UuidSat.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(rfcReceptor))
        {
            var term = rfcReceptor.Trim();
            query = query.Where(x => x.RfcReceptor.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(nombreReceptor))
        {
            var term = nombreReceptor.Trim();
            query = query.Where(x => x.RazonSocialReceptor.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(estatus) && !string.Equals(estatus, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var term = estatus.Trim();
            query = query.Where(x => x.EstadoTimbrado == term);
        }

        var items = await query
            .OrderByDescending(x => x.FechaTimbrado ?? x.FechaEmision)
            .ThenByDescending(x => x.Id)
            .Select(x => new StampedCfdiReportItemLegacyDto(
                x.Id,
                x.CompanyId,
                x.Serie,
                x.Folio,
                x.TipoComprobante,
                x.VersionCfdi,
                x.UuidSat ?? string.Empty,
                x.RfcReceptor,
                x.RazonSocialReceptor,
                x.RfcEmisor,
                x.RazonSocialEmisor,
                x.FechaEmision,
                x.FechaTimbrado,
                x.EstadoTimbrado,
                x.CancellationRequests
                    .Where(c => !c.IsDeleted)
                    .OrderByDescending(c => c.FechaSolicitud)
                    .Select(c => (DateTime?)c.FechaSolicitud)
                    .FirstOrDefault(),
                x.Subtotal,
                x.Total,
                x.Moneda))
            .ToListAsync(ct);

        return Result<StampedCfdisReportResultLegacyDto>.Success(
            new StampedCfdisReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Count(i => string.Equals(i.Estatus, "TimbradoSAT", StringComparison.OrdinalIgnoreCase) || !string.IsNullOrWhiteSpace(i.Uuid)),
                items.Count(i => i.Estatus.Contains("Cancel", StringComparison.OrdinalIgnoreCase)),
                items.Sum(i => i.Subtotal),
                items.Sum(i => i.Total),
                items));
    }
}
