using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CfdiCartaPorteService
{
    public async Task<Result<CartaPorteManageResultWave15Dto>> ManageCartaPorteWave15Async(
        int companyId, CartaPorteManageWave15Request request, string user = "system", CancellationToken ct = default)
    {
        var cp = await _context.CartaPorteComprobantes
            .FirstOrDefaultAsync(x => x.Id == request.ComprobanteId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (cp == null)
            return Result<CartaPorteManageResultWave15Dto>.Failure("Carta Porte no encontrada.", "CARTA_PORTE_NOT_FOUND");

        var action = request.ActionType.Trim().ToUpperInvariant();
        var fmt = "JSON";
        if (action == "CANCEL")
        {
            cp.Status = CartaPorte31Status.Cancelado;
            cp.CancellationReasonSat = request.CancellationReason?.Trim() ?? "02";
            cp.CancelledAtUtc = DateTime.UtcNow;
            cp.CancelledByUser = user;
        }
        else if (action is "DOWNLOAD_PDF" or "PRINT")
        {
            fmt = "PDF";
        }
        else if (action == "DOWNLOAD_XML")
        {
            fmt = "XML";
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(request.FolioOverride))
                cp.Folio = request.FolioOverride.Trim();
            cp.Status = CartaPorte31Status.ValidadoListoTimbrar;
        }

        cp.UpdatedAtUtc = DateTime.UtcNow;
        cp.UpdatedBy = user;
        await _context.SaveChangesAsync(ct);

        return Result<CartaPorteManageResultWave15Dto>.Success(new CartaPorteManageResultWave15Dto(
            cp.Id, cp.Folio, cp.Status.ToString(), fmt, $"Carta Porte {cp.Folio} procesada ({action})."));
    }
}
