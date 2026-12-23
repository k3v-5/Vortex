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
    public async Task<Result<UploadedCfdiBrowserWave04ResponseDto>> GetUploadedExternalCfdisWave04Async(
        int companyId, string? tipoComprobante = null, string? search = null,
        DateTime? fromUtc = null, DateTime? toUtc = null, CancellationToken ct = default)
    {
        var query = _dbContext.CfdiBillingDocuments.AsNoTracking()
            .Where(d => d.CompanyId == (long)companyId && !d.IsDeleted);

        if (!string.IsNullOrWhiteSpace(tipoComprobante))
        {
            var tp = tipoComprobante.Trim().ToUpperInvariant();
            query = query.Where(d => d.TipoComprobante.ToUpper() == tp);
        }
        if (fromUtc.HasValue)
            query = query.Where(d => d.FechaEmision >= fromUtc.Value);
        if (toUtc.HasValue)
            query = query.Where(d => d.FechaEmision <= toUtc.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(d =>
                d.Folio.ToLower().Contains(term) ||
                (d.UuidSat != null && d.UuidSat.ToLower().Contains(term)) ||
                d.RfcEmisor.ToLower().Contains(term) ||
                d.RfcReceptor.ToLower().Contains(term));
        }

        var rows = await query.OrderByDescending(d => d.Id).Take(300)
            .Select(d => new UploadedCfdiRowWave04Dto(
                d.Id, d.Serie, d.Folio, d.TipoComprobante, d.UuidSat,
                d.RfcEmisor, d.RfcReceptor, d.FechaEmision,
                d.Subtotal, d.ImpuestosTrasladados, d.ImpuestosRetenidos,
                d.Total, d.Moneda, d.EstadoTimbrado))
            .ToListAsync(ct);

        return Result<UploadedCfdiBrowserWave04ResponseDto>.Success(
            new UploadedCfdiBrowserWave04ResponseDto(rows.Count, rows.Sum(r => r.Total), rows));
    }

    public async Task<Result<ExternalCfdiUploadResultWave04Dto>> UploadExternalCfdiWave04Async(
        int companyId, UploadExternalCfdiWave04Request request, string user = "system", CancellationToken ct = default)
    {
        var company = await _dbContext.Companies.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == companyId && !c.IsDeleted, ct);
        if (company is not null && !string.IsNullOrWhiteSpace(company.Rfc) &&
            !string.Equals(company.Rfc.Trim(), request.RfcEmisor.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return Result<ExternalCfdiUploadResultWave04Dto>.Failure($"Factura no pertenece al Emisor {company.Rfc}");
        }

        var closedPeriod = await _dbContext.GeneralLedgerPeriods.AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && !p.IsDeleted &&
                p.FiscalYear == request.FechaEmision.Year && p.FiscalMonth == request.FechaEmision.Month &&
                (p.Status == GeneralLedgerPeriodStatus.Closed || p.IsBillingClosed), ct);
        if (closedPeriod is not null)
            return Result<ExternalCfdiUploadResultWave04Dto>.Failure("El periodo contable se encuentra cerrado para el comprobante fiscal.");

        var normalizedUuid = request.UuidSat.Trim();
        var duplicate = await _dbContext.CfdiBillingDocuments.AsNoTracking()
            .AnyAsync(d => d.CompanyId == (long)companyId && !d.IsDeleted && d.UuidSat == normalizedUuid, ct);
        if (duplicate)
            return Result<ExternalCfdiUploadResultWave04Dto>.Failure($"El UUID {normalizedUuid} ya se encuentra registrado en el sistema.");

        if (!string.IsNullOrWhiteSpace(request.RelatedUuid))
        {
            var rel = request.RelatedUuid.Trim();
            var relExists = await _dbContext.CfdiBillingDocuments.AsNoTracking()
                .AnyAsync(d => d.CompanyId == (long)companyId && !d.IsDeleted && d.UuidSat == rel, ct);
            if (!relExists)
                return Result<ExternalCfdiUploadResultWave04Dto>.Failure($"{rel} No se encuentra registrado en sistema. Favor de Revisar ");
        }

        var doc = new CfdiBillingDocument
        {
            CompanyId = companyId,
            Serie = string.IsNullOrWhiteSpace(request.Serie) ? "EXT" : request.Serie.Trim(),
            Folio = request.Folio.Trim(),
            TipoComprobante = string.IsNullOrWhiteSpace(request.TipoComprobante) ? "I" : request.TipoComprobante.Trim().ToUpperInvariant(),
            VersionCfdi = "4.0",
            FechaEmision = request.FechaEmision,
            FechaTimbrado = DateTime.UtcNow,
            UuidSat = normalizedUuid,
            RfcEmisor = request.RfcEmisor.Trim().ToUpperInvariant(),
            RazonSocialEmisor = request.RazonSocialEmisor.Trim(),
            RegimenFiscalEmisor = "601",
            RfcReceptor = request.RfcReceptor.Trim().ToUpperInvariant(),
            RazonSocialReceptor = request.RazonSocialReceptor.Trim(),
            DomicilioFiscalReceptorCp = "64000",
            RegimenFiscalReceptor = "601",
            UsoCfdi = "G03",
            Subtotal = request.Subtotal,
            ImpuestosTrasladados = request.ImpuestosTrasladados,
            ImpuestosRetenidos = request.ImpuestosRetenidos,
            Total = request.Total,
            Moneda = string.IsNullOrWhiteSpace(request.Moneda) ? "MXN" : request.Moneda.Trim(),
            TipoCambio = 1m,
            FormaPago = "99",
            MetodoPago = "PPD",
            Exportacion = "01",
            EstadoTimbrado = "CARGADO_EXTERNO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _dbContext.CfdiBillingDocuments.Add(doc);
        await _dbContext.SaveChangesAsync(ct);

        return Result<ExternalCfdiUploadResultWave04Dto>.Success(
            new ExternalCfdiUploadResultWave04Dto(doc.Id, normalizedUuid, doc.EstadoTimbrado, "Comprobante externo cargado correctamente."));
    }
}
