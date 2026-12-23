using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class AssignmentOrderService
{
    public async Task<Result<string>> SetTripLiquidationReadinessWave17Async(
        int companyId, TripLiquidationFlagWave17Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _context.AssignmentOrders
            .FirstOrDefaultAsync(x => x.Id == request.AssignmentOrderId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (order == null)
            return Result<string>.Failure("Orden de asignacion no encontrada.", "ASSIGNMENT_ORDER_NOT_FOUND");

        if (!string.IsNullOrWhiteSpace(request.NewOrigin) && !string.IsNullOrWhiteSpace(request.NewDestination))
        {
            order.SetTracking(order.Folio, "RUTA_MODIFICADA", $"{request.NewOrigin.Trim()}->{request.NewDestination.Trim()}");
        }

        order.UpdateStatus(request.ReadyToLiquidate ? "LISTA_LIQUIDAR" : "EN_REVISION", user);
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"Viaje {order.Folio} actualizado a estado {order.Status}.");
    }
}
