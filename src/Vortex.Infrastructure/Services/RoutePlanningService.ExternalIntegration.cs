using Vortex.Application.Common.Integrations;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class RoutePlanningService
{
    public Task<Result<MapsRouteResult>> CalculateExternalRouteAsync(
        MapsRouteRequest request,
        CancellationToken cancellationToken = default)
    {
        if (_mapsClient is null)
            return Task.FromResult(Result<MapsRouteResult>.Failure(
                "El cliente de integración de mapas y rutas no está registrado.",
                "INTEGRATION_NOT_CONFIGURED"));

        return _mapsClient.CalculateRouteAsync(request, cancellationToken);
    }

    public Task<Result<MapsReverseGeocodeResult>> ReverseGeocodeExternalAsync(
        MapsReverseGeocodeRequest request,
        CancellationToken cancellationToken = default)
    {
        if (_mapsClient is null)
            return Task.FromResult(Result<MapsReverseGeocodeResult>.Failure(
                "El cliente de integración de mapas y rutas no está registrado.",
                "INTEGRATION_NOT_CONFIGURED"));

        return _mapsClient.ReverseGeocodeAsync(request, cancellationToken);
    }

    public Task<Result<MapsTollEstimateResult>> EstimateExternalTollsAsync(
        MapsTollEstimateRequest request,
        CancellationToken cancellationToken = default)
    {
        if (_mapsClient is null)
            return Task.FromResult(Result<MapsTollEstimateResult>.Failure(
                "El cliente de integración de mapas y rutas no está registrado.",
                "INTEGRATION_NOT_CONFIGURED"));

        return _mapsClient.EstimateTollsAsync(request, cancellationToken);
    }
}
