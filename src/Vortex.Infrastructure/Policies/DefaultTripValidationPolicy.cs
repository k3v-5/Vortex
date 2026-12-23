using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultTripValidationPolicy : ITripValidationPolicy
{
    public Result ValidateTripDispatch(AssignmentOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        if (string.Equals(order.Status, "CANCELADO", StringComparison.OrdinalIgnoreCase))
        {
            return Result.Failure("No se puede despachar una orden en estatus CANCELADO.", "POL_ORDER_CANCELLED");
        }

        if (string.Equals(order.Status, "EN_RUTA", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(order.Status, "ENTREGADO", StringComparison.OrdinalIgnoreCase))
        {
            return Result.Failure($"La orden ya se encuentra en tránsito o entregada ({order.Status}).", "POL_INVALID_STATUS");
        }

        if (order.Resources is null || order.Resources.UnitId <= 0 || order.Resources.PrimaryDriverId <= 0)
        {
            return Result.Failure("La orden requiere tener asignados una Unidad tractora y un Operador principal para ser despachada.", "POL_RESOURCES_MISSING");
        }

        if (string.IsNullOrWhiteSpace(order.Origin) || string.IsNullOrWhiteSpace(order.Destination))
        {
            return Result.Failure("La orden debe especificar Origen y Destino válidos antes de salir a ruta.", "POL_ROUTE_INCOMPLETE");
        }

        return Result.Success();
    }
}
