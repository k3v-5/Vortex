using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class AssignmentOrderService
{
    public async Task<Result<string>> UpdateRouteSegmentsOrBitacoraWave16Async(
        int companyId, RouteSegmentsBitacoraWave16Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _context.AssignmentOrders
            .FirstOrDefaultAsync(x => x.Id == request.AssignmentOrderId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (order == null)
            return Result<string>.Failure("Orden de asignacion no encontrada.", "ASSIGNMENT_ORDER_NOT_FOUND");

        var action = request.ActionType.Trim().ToUpperInvariant();
        if (action == "REGENERATE_CP" && string.IsNullOrWhiteSpace(request.CartaPorteFolio))
            return Result<string>.Failure("No se generó ninguna Carta Porte", "CARTA_PORTE_NOT_GENERATED");

        if (!string.IsNullOrWhiteSpace(request.CartaPorteFolio))
            order.SetTracking(request.CartaPorteFolio.Trim(), action, request.TrackingNotes?.Trim() ?? "TRANSITO");
        order.UpdateStatus(action == "ACTIVATE_TRANSIT" ? "EN_TRANSITO" : order.Status, user);
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"Bitacora {order.Folio} actualizada ({action}).");
    }
}
