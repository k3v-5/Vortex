using System;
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
    public async Task<Result<AssetsBillingReportResultLegacyDto>> QueryAssetsBillingReportLegacyAsync(
        int companyId,
        long? documentId = null,
        string? customerNameOrRfc = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? folio = null,
        string? serie = null,
        string? createdByUser = null,
        bool includeMxn = true,
        bool includeUsd = true,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AssetsBillingReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.CfdiBillingDocuments
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (documentId is > 0)
            query = query.Where(x => x.Id == documentId.Value);

        if (!string.IsNullOrWhiteSpace(customerNameOrRfc))
        {
            var term = customerNameOrRfc.Trim();
            query = query.Where(x => x.RazonSocialReceptor.Contains(term) || x.RfcReceptor.Contains(term));
        }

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

        if (!string.IsNullOrWhiteSpace(createdByUser))
        {
            var term = createdByUser.Trim();
            query = query.Where(x => x.CreatedBy.Contains(term));
        }

        if (startDateUtc.HasValue)
        {
            var start = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(x => x.FechaEmision >= start);
        }

        if (endDateUtc.HasValue)
        {
            var end = DateTime.SpecifyKind(
                endDateUtc.Value.TimeOfDay == TimeSpan.Zero ? endDateUtc.Value.Date.AddDays(1).AddTicks(-1) : endDateUtc.Value,
                DateTimeKind.Utc);
            query = query.Where(x => x.FechaEmision <= end);
        }

        if (!includeMxn)
            query = query.Where(x => x.Moneda != "MXN");

        if (!includeUsd)
            query = query.Where(x => x.Moneda != "USD");

        var docs = await query
            .OrderByDescending(x => x.FechaEmision)
            .ThenByDescending(x => x.Id)
            .ToListAsync(ct);

        var items = docs.Select(x => new AssetsBillingReportItemLegacyDto(
            x.Id,
            x.Serie,
            x.Folio,
            x.TipoComprobante,
            x.RfcReceptor,
            x.RazonSocialReceptor,
            x.FechaEmision,
            x.FechaTimbrado,
            x.Moneda,
            x.TipoCambio,
            x.Subtotal,
            x.Total,
            x.EstadoTimbrado,
            x.UuidSat ?? string.Empty,
            string.Equals(x.EstadoTimbrado, "Cancelado", StringComparison.OrdinalIgnoreCase))).ToList();

        var totalMxn = items.Where(i => string.Equals(i.Currency, "MXN", StringComparison.OrdinalIgnoreCase)).Sum(i => i.Total);
        var totalUsd = items.Where(i => string.Equals(i.Currency, "USD", StringComparison.OrdinalIgnoreCase)).Sum(i => i.Total);

        return Result<AssetsBillingReportResultLegacyDto>.Success(
            new AssetsBillingReportResultLegacyDto(
                companyId,
                items.Count,
                totalMxn,
                totalUsd,
                items));
    }

    public async Task<Result<ReactivateCanceledAssetCfdiResultLegacyDto>> RecoverCanceledAssetCfdiPolicyLegacyAsync(
        int companyId,
        long documentId,
        string? performedBy = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || documentId <= 0)
            return Result<ReactivateCanceledAssetCfdiResultLegacyDto>.Failure("CompanyId y DocumentId son obligatorios.", "VALIDATION_ERROR");

        var doc = await _dbContext.CfdiBillingDocuments
            .Include(d => d.CancellationRequests)
            .FirstOrDefaultAsync(d => !d.IsDeleted && d.CompanyId == companyId && d.Id == documentId, ct);

        if (doc == null || !string.Equals(doc.EstadoTimbrado, "Cancelado", StringComparison.OrdinalIgnoreCase))
        {
            return Result<ReactivateCanceledAssetCfdiResultLegacyDto>.Failure(
                "El registro no fue Reactivado! verifique los periodos contables",
                "PERIOD_CLOSED_OR_INVALID");
        }

        // Legacy rule (brwReporteFacturacionActivos.aspx.cs L759-781): stp_PolizaFacturaCancelada_Select checks period lock
        var periodClosed = await _dbContext.GeneralLedgerPeriods
            .AsNoTracking()
            .AnyAsync(p => !p.IsDeleted
                && p.CompanyId == companyId
                && p.FiscalYear == doc.FechaEmision.Year
                && p.FiscalMonth == doc.FechaEmision.Month
                && p.Status == GeneralLedgerPeriodStatus.Closed, ct);

        if (periodClosed)
        {
            return Result<ReactivateCanceledAssetCfdiResultLegacyDto>.Failure(
                "El registro no fue Reactivado! verifique los periodos contables",
                "PERIOD_CLOSED_OR_INVALID");
        }

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(performedBy) ? "SYSTEM" : performedBy.Trim();

        doc.EstadoTimbrado = "TimbradoSAT";
        doc.MensajePac = "Póliza de cancelación recuperada";
        doc.UpdatedAtUtc = nowUtc;
        doc.UpdatedBy = actor;

        foreach (var req in doc.CancellationRequests.Where(c => !c.IsDeleted))
        {
            req.EstatusCancelacion = "Recuperado";
            req.UpdatedAtUtc = nowUtc;
            req.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<ReactivateCanceledAssetCfdiResultLegacyDto>.Success(
            new ReactivateCanceledAssetCfdiResultLegacyDto(
                doc.Id,
                doc.EstadoTimbrado,
                $"{doc.Id} Reactivada."));
    }
}
