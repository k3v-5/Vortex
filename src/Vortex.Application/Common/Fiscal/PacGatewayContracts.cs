using System.Collections.Generic;

namespace Vortex.Application.Common.Fiscal;

/// <summary>
/// Configuración centralizada del proveedor PAC para timbrado/cancelación CFDI 4.0.
/// Permite cambiar de "Sandbox" a "HttpRest" ("SwSapien", "Digibox", "FacturaloPlus", "Finkok")
/// modificando únicamente la sección "Pac" en configuración o variables de entorno.
/// </summary>
public sealed class PacGatewayOptions
{
    public const string SectionName = "Pac";

    public string Provider { get; set; } = "Sandbox";
    public string Environment { get; set; } = "Sandbox";
    public string BaseUrl { get; set; } = string.Empty;
    public string StampPath { get; set; } = "/api/cfdi40/stamp";
    public string CancelPath { get; set; } = "/api/cfdi40/cancel";
    public string StatusPath { get; set; } = "/api/cfdi40/status/{uuid}";
    public string AuthScheme { get; set; } = "Bearer";
    public string ApiKeyHeader { get; set; } = "X-Api-Key";
    public string ApiKey { get; set; } = string.Empty;
    public string EmulatorApiKey { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 30;
    public bool StrictSatValidation { get; set; } = true;
    public string? CsdCerBase64 { get; set; }
    public string? CsdKeyBase64 { get; set; }
    public string? CsdPassword { get; set; }
    public string? CsdNoCertificado { get; set; }
    public Dictionary<string, string> ExtraHeaders { get; set; } = new(System.StringComparer.OrdinalIgnoreCase);
}

public sealed record PacProviderInfoDto(
    string ActiveProvider,
    string Environment,
    bool IsSandbox,
    bool IsConfigured,
    IReadOnlyList<string> RegisteredProviders);

public interface IPacProviderInfoService
{
    PacProviderInfoDto GetActiveProviderInfo();
}
