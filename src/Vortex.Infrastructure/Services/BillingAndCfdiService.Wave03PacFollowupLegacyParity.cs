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
    public async Task<Result<PacStampingFollowupReportWave03Dto>> QueryPacStampingFollowupWave03Async(
        long companyId,
        string? status = null,
        string? pacProvider = null,
        string? folio = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PacStampingFollowupReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.CfdiBillingDocuments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(d => d.EstadoTimbrado == status.Trim());

        if (!string.IsNullOrWhiteSpace(pacProvider))
            query = query.Where(d => d.PacTimbrado != null && d.PacTimbrado.Contains(pacProvider.Trim()));

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            query = query.Where(d => d.Folio.Contains(term) || d.Serie.Contains(term));
        }

        if (startDateUtc.HasValue)
        {
            var s = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(d => d.FechaEmision >= s);
        }

        if (endDateUtc.HasValue)
        {
            var e = DateTime.SpecifyKind(endDateUtc.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            query = query.Where(d => d.FechaEmision <= e);
        }

        var items = await query
            .OrderByDescending(d => d.FechaEmision)
            .ThenByDescending(d => d.Id)
            .Select(d => new PacStampingFollowupItemWave03Dto(
                d.Id,
                d.Serie,
                d.Folio,
                d.TipoComprobante,
                d.UuidSat,
                d.RfcReceptor,
                d.RazonSocialReceptor,
                d.FechaEmision,
                d.FechaTimbrado,
                d.Total,
                d.EstadoTimbrado,
                d.PacTimbrado))
            .ToListAsync(ct);

        return Result<PacStampingFollowupReportWave03Dto>.Success(
            new PacStampingFollowupReportWave03Dto(companyId, items.Count, items.Sum(i => i.Total), items));
    }
}
