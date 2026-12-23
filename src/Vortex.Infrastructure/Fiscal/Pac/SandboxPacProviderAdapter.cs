using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Vortex.Application.Common.Fiscal;
using Vortex.Common.Results;
using Vortex.PacEmulator.Models;
using Vortex.PacEmulator.Services;

namespace Vortex.Infrastructure.Fiscal.Pac;

/// <summary>
/// Adaptador PAC Sandbox / Pruebas para CFDI 4.0, Carta Porte 3.1 y REP 2.0.
/// Delega en el motor y registro compartido de Vortex.PacEmulator manteniendo
/// validaciones fiscales estrictas y estado unificado de folios/UUIDs.
/// </summary>
public sealed class SandboxPacProviderAdapter : IPacProviderAdapter
{
    private readonly IOptionsMonitor<PacGatewayOptions> _options;
    private readonly object _sync = new();
    private string _cachedCsdFingerprint = string.Empty;
    private PacTimbradoEmulatorService _emulatorService;

    public SandboxPacProviderAdapter(IOptionsMonitor<PacGatewayOptions> options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _emulatorService = CreateEmulatorService(_options.CurrentValue);
    }

    public string ProviderKey => "Sandbox";
    public IReadOnlyList<string> Aliases { get; } = ["Emulator", "TestPac"];
    public bool IsSandbox => true;

    public bool IsConfigured(PacGatewayOptions options) => true;

    public Task<Result<PacTimbradoResult>> TimbrarCfdiAsync(
        PacTimbradoRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request == null)
            return Task.FromResult(Result<PacTimbradoResult>.Failure("La solicitud de timbrado PAC es obligatoria.", "VALIDATION_ERROR"));

        var opts = _options.CurrentValue;
        if (opts.StrictSatValidation)
        {
            string rfcReceptor = (request.RfcReceptor ?? string.Empty).Trim().ToUpperInvariant();
            if (string.Equals(request.Serie?.Trim(), "ERRPAC", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(rfcReceptor, "XEXX010101999", StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(Result<PacTimbradoResult>.Failure(
                    "CFDI40145: Rechazo simulado por PAC Sandbox para validación de flujo de errores.",
                    "PAC_REJECTED_CFDI40145"));
            }
        }

        return GetEmulatorService(opts).TimbrarCfdiInternalAsync(request, opts.StrictSatValidation, cancellationToken);
    }

    public Task<Result<PacCancelacionResult>> CancelarCfdiAsync(
        PacCancelacionRequest request,
        CancellationToken cancellationToken = default)
    {
        var opts = _options.CurrentValue;
        return GetEmulatorService(opts).CancelarCfdiInternalAsync(request, opts.StrictSatValidation, cancellationToken);
    }

    public Task<Result<PacStatusResult>> ConsultarEstatusAsync(
        string uuid,
        CancellationToken cancellationToken = default)
        => GetEmulatorService(_options.CurrentValue).ConsultarEstatusAsync(uuid, cancellationToken);

    private PacTimbradoEmulatorService GetEmulatorService(PacGatewayOptions opts)
    {
        string fingerprint = $"{opts.CsdCerBase64}|{opts.CsdKeyBase64}|{opts.CsdNoCertificado}";
        if (string.Equals(fingerprint, _cachedCsdFingerprint, StringComparison.Ordinal))
            return _emulatorService;

        lock (_sync)
        {
            if (!string.Equals(fingerprint, _cachedCsdFingerprint, StringComparison.Ordinal))
            {
                _emulatorService = CreateEmulatorService(opts);
                _cachedCsdFingerprint = fingerprint;
            }

            return _emulatorService;
        }
    }

    private static PacTimbradoEmulatorService CreateEmulatorService(PacGatewayOptions opts)
    {
        if (string.IsNullOrWhiteSpace(opts.CsdCerBase64) || string.IsNullOrWhiteSpace(opts.CsdKeyBase64))
            return new PacTimbradoEmulatorService();

        var csdOptions = new PacCsdOptions
        {
            EmisorCerBase64 = opts.CsdCerBase64,
            EmisorKeyBase64 = opts.CsdKeyBase64,
            EmisorKeyPassword = opts.CsdPassword,
            EmisorNoCertificado = opts.CsdNoCertificado
        };
        return new PacTimbradoEmulatorService(csdOptions);
    }
}
