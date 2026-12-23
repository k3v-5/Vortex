using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.PacEmulator.Contracts;
using Vortex.PacEmulator.Models;
using Vortex.PacEmulator.Validation;

namespace Vortex.PacEmulator.Services;

public class PacTimbradoEmulatorService : IPacTimbradoService
{
    private static readonly HashSet<string> ValidCancelMotives = new(StringComparer.Ordinal) { "01", "02", "03", "04" };
    private readonly PacTimbradoEngine _engine;

    public PacTimbradoEmulatorService() : this(null)
    {
    }

    public PacTimbradoEmulatorService(PacCsdOptions? csdOptions)
    {
        _engine = new PacTimbradoEngine(csdOptions);
    }

    public Task<Result<PacTimbradoResult>> TimbrarCfdiAsync(PacTimbradoRequest request, CancellationToken cancellationToken = default)
        => TimbrarCfdiInternalAsync(request, strictValidation: true, companyId: null, cancellationToken);

    public Task<Result<PacTimbradoResult>> TimbrarCfdiAsync(
        PacTimbradoRequest request,
        int? companyId,
        CancellationToken cancellationToken = default)
        => TimbrarCfdiInternalAsync(request, strictValidation: true, companyId, cancellationToken);

    public Task<Result<PacTimbradoResult>> TimbrarCfdiInternalAsync(
        PacTimbradoRequest request,
        bool strictValidation,
        CancellationToken cancellationToken = default)
        => TimbrarCfdiInternalAsync(request, strictValidation, companyId: null, cancellationToken);

    public Task<Result<PacTimbradoResult>> TimbrarCfdiInternalAsync(
        PacTimbradoRequest request,
        bool strictValidation,
        int? companyId,
        CancellationToken cancellationToken = default)
    {
        if (request == null)
            return Task.FromResult(Result<PacTimbradoResult>.Failure("La solicitud de timbrado PAC es obligatoria.", "VALIDATION_ERROR"));

        if (string.IsNullOrWhiteSpace(request.RfcEmisor))
            return Task.FromResult(Result<PacTimbradoResult>.Failure("El RFC del Emisor es requerido para timbrado SAT.", "RFC_EMISOR_REQUIRED"));

        if (string.IsNullOrWhiteSpace(request.RfcReceptor))
            return Task.FromResult(Result<PacTimbradoResult>.Failure("El RFC del Receptor es requerido para timbrado SAT.", "RFC_RECEPTOR_REQUIRED"));

        if (request.Conceptos == null || request.Conceptos.Count == 0)
            return Task.FromResult(Result<PacTimbradoResult>.Failure("El comprobante debe contener al menos un concepto.", "CONCEPTOS_REQUIRED"));

        if (request.Total <= 0 && request.TipoDeComprobante != "T" && request.TipoDeComprobante != "P")
            return Task.FromResult(Result<PacTimbradoResult>.Failure("El importe total del CFDI debe ser mayor a cero para comprobantes de ingreso o egreso.", "TOTAL_INVALID"));

        if (strictValidation)
        {
            var validation = SatCfdiValidator.ValidateRequest(request);
            if (validation.IsFailure)
                return Task.FromResult(Result<PacTimbradoResult>.Failure(validation.Error!, validation.ErrorCode));
        }

        try
        {
            var result = _engine.Timbrar(request, validateXml: strictValidation, companyId: companyId);
            return Task.FromResult(Result<PacTimbradoResult>.Success(result));
        }
        catch (InvalidOperationException ex)
        {
            return Task.FromResult(Result<PacTimbradoResult>.Failure(ex.Message, "SAT_VALIDATION_ERROR"));
        }
    }

    public Task<Result<PacCancelacionResult>> CancelarCfdiAsync(PacCancelacionRequest request, CancellationToken cancellationToken = default)
        => CancelarCfdiInternalAsync(request, strictValidation: true, cancellationToken);

    public Task<Result<PacCancelacionResult>> CancelarCfdiInternalAsync(
        PacCancelacionRequest request,
        bool strictValidation,
        CancellationToken cancellationToken = default)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Uuid))
            return Task.FromResult(Result<PacCancelacionResult>.Failure("El UUID del comprobante a cancelar es requerido.", "UUID_REQUIRED"));

        string motive = (request.MotivoCancelacion ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(motive))
            return Task.FromResult(Result<PacCancelacionResult>.Failure("El motivo de cancelación SAT (01, 02, 03, 04) es obligatorio.", "MOTIVO_REQUIRED"));

        if (strictValidation)
        {
            if (!ValidCancelMotives.Contains(motive))
                return Task.FromResult(Result<PacCancelacionResult>.Failure($"El motivo de cancelación '{motive}' no es válido para el catálogo SAT (01-04).", "MOTIVO_INVALID"));

            if (motive == "01" && string.IsNullOrWhiteSpace(request.FolioSustitucion))
                return Task.FromResult(Result<PacCancelacionResult>.Failure("El motivo de cancelación 01 requiere especificar el UUID de FolioSustitucion.", "FOLIO_SUSTITUCION_REQUIRED"));
        }

        var result = _engine.Cancelar(request);
        return Task.FromResult(Result<PacCancelacionResult>.Success(result));
    }

    public Task<Result<PacStatusResult>> ConsultarEstatusAsync(string uuid, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(uuid))
            return Task.FromResult(Result<PacStatusResult>.Failure("UUID no provisto.", "UUID_REQUIRED"));

        string normalized = uuid.Trim();
        if (PacTimbradoEngine.SharedStatusRegistry.TryGetValue(normalized, out var status))
            return Task.FromResult(Result<PacStatusResult>.Success(status));

        return Task.FromResult(Result<PacStatusResult>.Success(new PacStatusResult(
            Uuid: normalized,
            EstadoSat: "No Encontrado",
            EsCancelable: "N/A",
            EstatusCancelacion: "Desconocido en Sandbox",
            FechaConsultaUtc: DateTime.UtcNow)));
    }
}
