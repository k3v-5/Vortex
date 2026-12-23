using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Vortex.Application.Common.Fiscal;
using Vortex.Common.Results;
using Vortex.PacEmulator.Contracts;
using Vortex.PacEmulator.Models;

namespace Vortex.Infrastructure.Fiscal.Pac;

/// <summary>
/// Enrutador desacoplado de timbrado PAC (Strategy Pattern).
/// Permite alternar en caliente entre PAC Sandbox y cualquier PAC comercial vía PacGatewayOptions.
/// </summary>
public sealed class PacGatewayTimbradoService : IPacTimbradoService, IPacProviderInfoService
{
    private readonly IReadOnlyList<IPacProviderAdapter> _adapters;
    private readonly IOptionsMonitor<PacGatewayOptions> _options;

    public PacGatewayTimbradoService(
        IEnumerable<IPacProviderAdapter> adapters,
        IOptionsMonitor<PacGatewayOptions> options)
    {
        _adapters = (adapters ?? throw new ArgumentNullException(nameof(adapters))).ToList();
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public Task<Result<PacTimbradoResult>> TimbrarCfdiAsync(
        PacTimbradoRequest request,
        CancellationToken cancellationToken = default)
    {
        var adapter = ResolveAdapter(out var error);
        if (adapter == null)
            return Task.FromResult(Result<PacTimbradoResult>.Failure(error!, "PAC_PROVIDER_UNKNOWN"));

        return adapter.TimbrarCfdiAsync(request, cancellationToken);
    }

    public Task<Result<PacCancelacionResult>> CancelarCfdiAsync(
        PacCancelacionRequest request,
        CancellationToken cancellationToken = default)
    {
        var adapter = ResolveAdapter(out var error);
        if (adapter == null)
            return Task.FromResult(Result<PacCancelacionResult>.Failure(error!, "PAC_PROVIDER_UNKNOWN"));

        return adapter.CancelarCfdiAsync(request, cancellationToken);
    }

    public Task<Result<PacStatusResult>> ConsultarEstatusAsync(
        string uuid,
        CancellationToken cancellationToken = default)
    {
        var adapter = ResolveAdapter(out var error);
        if (adapter == null)
            return Task.FromResult(Result<PacStatusResult>.Failure(error!, "PAC_PROVIDER_UNKNOWN"));

        return adapter.ConsultarEstatusAsync(uuid, cancellationToken);
    }

    public PacProviderInfoDto GetActiveProviderInfo()
    {
        var opts = _options.CurrentValue;
        var adapter = ResolveAdapter(out _);
        var registered = _adapters
            .SelectMany(a => new[] { a.ProviderKey }.Concat(a.Aliases))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return new PacProviderInfoDto(
            ActiveProvider: opts.Provider,
            Environment: opts.Environment,
            IsSandbox: adapter?.IsSandbox ?? true,
            IsConfigured: adapter?.IsConfigured(opts) ?? false,
            RegisteredProviders: registered);
    }

    private IPacProviderAdapter? ResolveAdapter(out string? error)
    {
        string requested = string.IsNullOrWhiteSpace(_options.CurrentValue.Provider)
            ? "Sandbox"
            : _options.CurrentValue.Provider.Trim();

        var adapter = _adapters.FirstOrDefault(a =>
            string.Equals(a.ProviderKey, requested, StringComparison.OrdinalIgnoreCase) ||
            a.Aliases.Any(alias => string.Equals(alias, requested, StringComparison.OrdinalIgnoreCase)));

        if (adapter == null)
        {
            error = $"El proveedor PAC '{requested}' no está registrado en el Gateway.";
            return null;
        }

        error = null;
        return adapter;
    }
}
