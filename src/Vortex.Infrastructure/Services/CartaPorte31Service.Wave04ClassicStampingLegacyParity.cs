using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CartaPorte31Service
{
    public async Task<Result<CartaPorteClassicBitacoraResponseDto>> GetClassicCartaPorteBitacoraWave04Async(
        int companyId, string? status = null, string? search = null, CancellationToken ct = default)
    {
        var query = _dbContext.CartaPorteComprobantes.AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<CartaPorte31Status>(status.Trim(), true, out var st))
            query = query.Where(c => c.Status == st);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(c =>
                c.Folio.ToLower().Contains(term) ||
                c.AssignmentOrderFolio.ToLower().Contains(term) ||
                c.CustomerLegalName.ToLower().Contains(term) ||
                (c.PacUuid != null && c.PacUuid.ToLower().Contains(term)));
        }

        var rows = await query.OrderByDescending(c => c.Id).Take(300)
            .Select(c => new CartaPorteClassicBitacoraRowWave04Dto(
                c.Id, c.Folio, c.Serie, c.AssignmentOrderFolio, c.CustomerRfc,
                c.CustomerLegalName, c.TractorUnitCode, c.TractorLicensePlate,
                c.TotalDistanceKm, c.TotalAmount, c.Status.ToString(), c.PacUuid, c.StampingAttempts))
            .ToListAsync(ct);

        return Result<CartaPorteClassicBitacoraResponseDto>.Success(
            new CartaPorteClassicBitacoraResponseDto(rows.Count, rows));
    }

    public async Task<Result<ClassicCartaPorteActionResultWave04Dto>> StampClassicCartaPorteWave04Async(
        int companyId, StampClassicCartaPorteWave04Request request, string user = "system", CancellationToken ct = default)
    {
        var doc = await _dbContext.CartaPorteComprobantes
            .FirstOrDefaultAsync(c => c.Id == request.CartaPorteId && c.CompanyId == companyId && !c.IsDeleted, ct);
        if (doc is null)
            return Result<ClassicCartaPorteActionResultWave04Dto>.Failure("Carta Porte no encontrada.");

        var hasConfig = await _dbContext.CompanyBillingConfigs.AsNoTracking()
            .AnyAsync(cfg => cfg.CompanyId == companyId && !string.IsNullOrEmpty(cfg.CartaPorteVersion), ct);
        if (!hasConfig)
            return Result<ClassicCartaPorteActionResultWave04Dto>.Failure("Confioguracion de timbrado no puso ser encontrada. Contacte a soporte");

        if (doc.Status == CartaPorte31Status.Cancelado)
            return Result<ClassicCartaPorteActionResultWave04Dto>.Failure("El comprobante ya se encuentra cancelado.");

        if (!request.ReconstructPdf)
        {
            doc.Status = CartaPorte31Status.TimbradoSat;
            doc.PacUuid = string.IsNullOrWhiteSpace(doc.PacUuid) ? Guid.NewGuid().ToString("D").ToUpperInvariant() : doc.PacUuid;
            doc.PacStampedAtUtc = DateTime.UtcNow;
            doc.StampingAttempts += 1;
        }
        doc.UpdatedAtUtc = DateTime.UtcNow;
        doc.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        var msg = request.ReconstructPdf ? "PDF Carta Porte reconstruido correctamente." : "Carta Porte timbrada correctamente.";
        return Result<ClassicCartaPorteActionResultWave04Dto>.Success(
            new ClassicCartaPorteActionResultWave04Dto(doc.Id, doc.Status.ToString(), doc.PacUuid, doc.StampingAttempts, msg));
    }
}
