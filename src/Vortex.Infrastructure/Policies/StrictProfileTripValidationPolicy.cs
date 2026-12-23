using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileTripValidationPolicy : ITripValidationPolicy
{
    private readonly DefaultTripValidationPolicy _basePolicy = new();

    public Result ValidateTripDispatch(AssignmentOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        var baseResult = _basePolicy.ValidateTripDispatch(order);
        if (!baseResult.IsSuccess)
        {
            return baseResult;
        }

        if (string.IsNullOrWhiteSpace(order.Resources?.Trailer1Number))
        {
            return Result.Failure(
                "La política de Vortex Logistics exige especificar el número de Remolque 1 obligatorio antes del despacho.",
                "POL_COMP2_TRAILER_REQUIRED");
        }

        if (order.Tracking is null ||
            string.IsNullOrWhiteSpace(order.Tracking.CartaPorteFolio) ||
            !string.Equals(order.Tracking.CartaPorteStatus, "TIMBRADO_OK", StringComparison.OrdinalIgnoreCase))
        {
            return Result.Failure(
                "La política fiscal de Vortex Logistics exige Carta Porte timbrada (TIMBRADO_OK) antes de autorizar la salida a ruta.",
                "POL_COMP2_CARTA_PORTE_TIMBRADA_REQUIRED");
        }

        return Result.Success();
    }
}
