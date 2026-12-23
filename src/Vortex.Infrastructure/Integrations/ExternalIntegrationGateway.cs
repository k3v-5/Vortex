using Vortex.Application.Common.Integrations;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Integrations;

public sealed class ExternalIntegrationGateway : IExternalIntegrationGateway
{
    private static readonly string[] DomainKeys =
        ["Telemetry", "Tolls", "Banking", "Fuel", "Edi", "Maps", "Messaging"];

    private readonly IntegrationHttpClientBase _http;

    public ExternalIntegrationGateway(
        IntegrationHttpClientBase http,
        ITelemetryIntegrationClient telemetry,
        ITollIntegrationClient tolls,
        IBankingIntegrationClient banking,
        IFuelCardIntegrationClient fuel,
        IEdiIntegrationClient edi,
        IMapsRoutingIntegrationClient maps,
        IInstantMessagingIntegrationClient messaging)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        Telemetry = telemetry ?? throw new ArgumentNullException(nameof(telemetry));
        Tolls = tolls ?? throw new ArgumentNullException(nameof(tolls));
        Banking = banking ?? throw new ArgumentNullException(nameof(banking));
        Fuel = fuel ?? throw new ArgumentNullException(nameof(fuel));
        Edi = edi ?? throw new ArgumentNullException(nameof(edi));
        Maps = maps ?? throw new ArgumentNullException(nameof(maps));
        Messaging = messaging ?? throw new ArgumentNullException(nameof(messaging));
    }

    public ITelemetryIntegrationClient Telemetry { get; }
    public ITollIntegrationClient Tolls { get; }
    public IBankingIntegrationClient Banking { get; }
    public IFuelCardIntegrationClient Fuel { get; }
    public IEdiIntegrationClient Edi { get; }
    public IMapsRoutingIntegrationClient Maps { get; }
    public IInstantMessagingIntegrationClient Messaging { get; }

    public async Task<Result<IReadOnlyDictionary<string, bool>>> CheckHealthAsync(CancellationToken ct = default)
    {
        var results = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        var tasks = DomainKeys.Select(async domain => (domain, healthy: await _http.CheckHealthAsync(domain, ct)));
        var completed = await Task.WhenAll(tasks);
        foreach (var (domain, healthy) in completed)
            results[domain] = healthy;

        return Result<IReadOnlyDictionary<string, bool>>.Success(results);
    }
}
