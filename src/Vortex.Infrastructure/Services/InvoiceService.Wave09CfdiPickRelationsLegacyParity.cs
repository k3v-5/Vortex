using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class InvoiceService
{
    public async Task<Result<IReadOnlyList<CfdiFiscalSearchWave09Dto>>> SearchCfdiVouchersWave09Async(
        long companyId, string? status = null, string? search = null, CancellationToken ct = default)
    {
        var query = _context.CfdiBillingDocuments
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(d => d.EstadoTimbrado == status);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(d => d.Folio.Contains(search) || d.RfcReceptor.Contains(search) || (d.UuidSat != null && d.UuidSat.Contains(search)));

        var list = await query
            .OrderByDescending(d => d.FechaEmision)
            .Take(100)
            .Select(d => new CfdiFiscalSearchWave09Dto(d.Id, d.Serie, d.Folio, d.UuidSat, d.RfcReceptor, d.Total, d.EstadoTimbrado))
            .ToListAsync(ct);

        return Result<IReadOnlyList<CfdiFiscalSearchWave09Dto>>.Success(list);
    }

    public async Task<Result<string>> LinkCancelledReplacementCfdiWave09Async(
        long companyId, LinkCancelledCfdiReplacementWave09Request request, string user = "system", CancellationToken ct = default)
    {
        var doc = await _context.CfdiBillingDocuments
            .FirstOrDefaultAsync(d => d.Id == request.NewCfdiDocumentId && d.CompanyId == companyId && !d.IsDeleted, ct);
        if (doc == null)
            return Result<string>.Failure("Comprobante fiscal no encontrado.", "CFDI_NOT_FOUND");

        doc.MensajePac = $"RELACION_CANCELADA:{request.CancelledUuidSat.Trim()}";
        doc.UpdatedAtUtc = DateTime.UtcNow;
        doc.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"Relacionada factura cancelada {request.CancelledUuidSat} en {doc.Serie}-{doc.Folio}.");
    }
}
