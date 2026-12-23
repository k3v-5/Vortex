using Vortex.Application.Common.Integrations;

namespace Vortex.Infrastructure.Integrations;

public sealed class IntegrationsOptions
{
    public const string SectionName = "Integrations";

    public IntegrationServiceMode Mode { get; set; } = IntegrationServiceMode.InProcessSimulator;
    public string ServiceKeyHeader { get; set; } = "X-Vortex-Service-Key";
    public string ServiceKey { get; set; } = string.Empty;
    public int DefaultTimeoutSeconds { get; set; } = 15;
    public int MaxRetries { get; set; } = 2;

    public IntegrationEndpointOptions Telemetry { get; set; } = new() { Provider = "Simulator" };
    public IntegrationEndpointOptions Tolls { get; set; } = new() { Provider = "Simulator" };
    public IntegrationEndpointOptions Banking { get; set; } = new() { Provider = "Simulator" };
    public IntegrationEndpointOptions Fuel { get; set; } = new() { Provider = "Simulator" };
    public IntegrationEndpointOptions Edi { get; set; } = new() { Provider = "Simulator" };
    public IntegrationEndpointOptions Maps { get; set; } = new() { Provider = "Simulator" };
    public IntegrationEndpointOptions Messaging { get; set; } = new() { Provider = "Simulator" };

    public IntegrationEndpointOptions GetDomainOptions(string domainKey) => domainKey.ToUpperInvariant() switch
    {
        "TELEMETRY" => Telemetry,
        "TOLLS" => Tolls,
        "BANKING" => Banking,
        "FUEL" => Fuel,
        "EDI" => Edi,
        "MAPS" => Maps,
        "MESSAGING" => Messaging,
        _ => throw new ArgumentOutOfRangeException(nameof(domainKey), $"Dominio de integración desconocido: '{domainKey}'.")
    };
}

public sealed class IntegrationEndpointOptions
{
    public bool Enabled { get; set; } = true;
    public IntegrationServiceMode? Mode { get; set; }
    public string Provider { get; set; } = "Simulator";
    public string BaseUrl { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string HeaderName { get; set; } = string.Empty;
    public int? TimeoutSeconds { get; set; }
}
