using FluentValidation;
using Vortex.Application.Common.Integrations;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Integrations;

public sealed class MapsRoutingIntegrationClient : IMapsRoutingIntegrationClient
{
    private const string DomainKey = "Maps";
    private readonly IntegrationHttpClientBase _http;
    private readonly IValidator<MapsRouteRequest> _routeValidator;
    private readonly IValidator<MapsReverseGeocodeRequest> _geocodeValidator;
    private readonly IValidator<MapsTollEstimateRequest> _tollValidator;

    public MapsRoutingIntegrationClient(
        IntegrationHttpClientBase http,
        IValidator<MapsRouteRequest>? routeValidator = null,
        IValidator<MapsReverseGeocodeRequest>? geocodeValidator = null,
        IValidator<MapsTollEstimateRequest>? tollValidator = null)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _routeValidator = routeValidator ?? new MapsRouteRequestValidator();
        _geocodeValidator = geocodeValidator ?? new MapsReverseGeocodeRequestValidator();
        _tollValidator = tollValidator ?? new MapsTollEstimateRequestValidator();
    }

    public Task<Result<MapsRouteResult>> CalculateRouteAsync(MapsRouteRequest request, CancellationToken ct = default)
    {
        var validation = IntegrationValidationRunner.Validate(_routeValidator, request);
        if (validation.IsFailure)
            return Task.FromResult(Result<MapsRouteResult>.Failure(validation.Error, validation.ErrorCode));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<MapsRouteResult>.Failure("Integración de mapas deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            string provider = _http.ResolveProvider(DomainKey, request.Provider);
            return Task.FromResult(Result<MapsRouteResult>.Success(
                InProcessIntegrationSimulatorsPart2.SimulateMapsRoute(request, provider)));
        }

        return _http.PostAsync<MapsRouteRequest, MapsRouteResult>(
            DomainKey, "/api/integrations/maps/route/calculate", request, request.CompanyId, idempotent: true, ct: ct);
    }

    public Task<Result<MapsReverseGeocodeResult>> ReverseGeocodeAsync(MapsReverseGeocodeRequest request, CancellationToken ct = default)
    {
        var validation = IntegrationValidationRunner.Validate(_geocodeValidator, request);
        if (validation.IsFailure)
            return Task.FromResult(Result<MapsReverseGeocodeResult>.Failure(validation.Error, validation.ErrorCode));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<MapsReverseGeocodeResult>.Failure("Integración de mapas deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            string provider = _http.ResolveProvider(DomainKey, request.Provider);
            return Task.FromResult(Result<MapsReverseGeocodeResult>.Success(
                InProcessIntegrationSimulatorsPart2.SimulateReverseGeocode(request, provider)));
        }

        return _http.PostAsync<MapsReverseGeocodeRequest, MapsReverseGeocodeResult>(
            DomainKey, "/api/integrations/maps/geocode/reverse", request, request.CompanyId, idempotent: true, ct: ct);
    }

    public Task<Result<MapsTollEstimateResult>> EstimateTollsAsync(MapsTollEstimateRequest request, CancellationToken ct = default)
    {
        var validation = IntegrationValidationRunner.Validate(_tollValidator, request);
        if (validation.IsFailure)
            return Task.FromResult(Result<MapsTollEstimateResult>.Failure(validation.Error, validation.ErrorCode));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<MapsTollEstimateResult>.Failure("Integración de mapas deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            string provider = _http.ResolveProvider(DomainKey, request.Provider);
            return Task.FromResult(Result<MapsTollEstimateResult>.Success(
                InProcessIntegrationSimulatorsPart2.SimulateMapsTolls(request, provider)));
        }

        return _http.PostAsync<MapsTollEstimateRequest, MapsTollEstimateResult>(
            DomainKey, "/api/integrations/maps/tolls/estimate", request, request.CompanyId, idempotent: true, ct: ct);
    }
}
