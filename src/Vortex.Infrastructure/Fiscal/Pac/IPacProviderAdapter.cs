using System.Collections.Generic;
using Vortex.Application.Common.Fiscal;
using Vortex.PacEmulator.Contracts;

namespace Vortex.Infrastructure.Fiscal.Pac;

/// <summary>
/// Contrato de adaptador PAC conectable al Gateway unificado de timbrado/cancelación.
/// </summary>
public interface IPacProviderAdapter : IPacTimbradoService
{
    string ProviderKey { get; }
    IReadOnlyList<string> Aliases { get; }
    bool IsSandbox { get; }
    bool IsConfigured(PacGatewayOptions options);
}
