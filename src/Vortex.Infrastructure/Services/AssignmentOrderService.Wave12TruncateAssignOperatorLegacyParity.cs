using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class AssignmentOrderService
{
    public async Task<Result<string>> TruncateTripRouteWithReasonWave12Async(
        int companyId, TruncateTripRouteWave12Request request, string user = "system", CancellationToken ct = default)
    {
        var trip = await _context.TripLogs
            .FirstOrDefaultAsync(t => t.Id == request.TripLogId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (trip == null)
            return Result<string>.Failure("Bitacora de viaje no encontrada.", "TRIPLOG_NOT_FOUND");

        var now = DateTime.UtcNow;
        trip.IsTruncated = true;
        trip.TruncatedReason = request.ReasonComment.Trim();
        trip.TruncatedAtUtc = now;
        trip.UpdatedAtUtc = now;
        trip.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"Ruta de bitacora {trip.AssignmentOrderFolio} marcada como truncada.");
    }

    public async Task<Result<string>> AssignOperatorUnitAndTrailerToOrderWave12Async(
        int companyId, AssignOperatorToOrderWave12Request request, string user = "system", CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Trailer1Number))
            return Result<string>.Failure("Seleccione el remolque que transportará el pedido", "TRAILER_REQUIRED");

        if (request.ValidateContainerSize && !string.Equals(request.ContainerSizeCode, "40HC", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(request.ContainerSizeCode, "53FT", StringComparison.OrdinalIgnoreCase))
        {
            return Result<string>.Failure("El tamaño del contenedor no es correcto.", "INVALID_CONTAINER_SIZE");
        }

        var order = await _context.AssignmentOrders
            .FirstOrDefaultAsync(o => o.Id == request.AssignmentOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (order == null)
            return Result<string>.Failure("No se pudo agregar el pedido, por favor contacte a soporte.", "ORDER_NOT_FOUND");

        order.AssignResources(request.UnitId, request.DriverEmployeeId, request.Trailer1Number.Trim());
        order.UpdatedAtUtc = DateTime.UtcNow;
        order.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"Operador {request.DriverEmployeeId} y remolque {request.Trailer1Number} asignados a {order.Folio}.");
    }
}
