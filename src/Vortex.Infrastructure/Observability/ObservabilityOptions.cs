namespace Vortex.Infrastructure.Observability;

public class ObservabilityOptions
{
    public const string SectionName = "Observability";

    public string ServiceName { get; set; } = "Vortex.Api";
    public string ServiceVersion { get; set; } = "1.0.0";
    public int SlowRequestThresholdMs { get; set; } = 200;
    public OtlpExporterOptions Otlp { get; set; } = new();
}

public class OtlpExporterOptions
{
    public bool Enabled { get; set; } = false;
    public string Endpoint { get; set; } = "http://127.0.0.1:4317";
    public string Protocol { get; set; } = "grpc";
}
