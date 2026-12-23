using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class SecurityEscortService
{
    private static readonly HashSet<string> ExtendedTeltonikaModels = new(StringComparer.OrdinalIgnoreCase)
    {
        "FM4100", "FM4200", "FM5300", "FM6300", "FM6320", "FMB630", "FMB640"
    };

    public async Task<Result<IReadOnlyList<EngineCutProtocolExecutionLegacyDto>>> ListEngineCutProtocolDispatchesLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
        {
            return Result<IReadOnlyList<EngineCutProtocolExecutionLegacyDto>>.Failure("Empresa requerida.");
        }

        var rows = await (
            from d in _dbContext.RemoteEngineCutDispatchLogs.AsNoTracking()
            join p in _dbContext.RemoteEngineCutProtocols.AsNoTracking() on d.ProtocolId equals p.Id
            where d.CompanyId == companyId && !d.IsDeleted
            orderby d.Id descending
            select new EngineCutProtocolExecutionLegacyDto(
                p.Id,
                d.Id,
                d.CompanyId,
                p.Folio,
                p.UnitId,
                p.TractorEconomicNumber,
                d.Imei,
                d.ActionType,
                d.CommandText,
                p.ExecutionType,
                d.Notes,
                p.Status,
                d.SpeedKmH,
                d.AuthorizedBy,
                d.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<EngineCutProtocolExecutionLegacyDto>>.Success(rows);
    }

    public async Task<Result<EngineCutProtocolExecutionLegacyDto>> ExecuteEngineCutProtocolLegacyAsync(
        ExecuteEngineCutProtocolLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<EngineCutProtocolExecutionLegacyDto>.Failure("Empresa requerida.");
        }

        if (string.IsNullOrWhiteSpace(request.Imei) || string.IsNullOrWhiteSpace(request.Autoriza))
        {
            return Result<EngineCutProtocolExecutionLegacyDto>.Failure(
                "El IMEI y la persona que autoriza el protocolo son obligatorios.");
        }

        var isActivate = !string.Equals(request.Accion?.Trim(), "Desactivar", StringComparison.OrdinalIgnoreCase);
        var normalizedAction = isActivate ? "Activar" : "Desactivar";
        var reason = string.IsNullOrWhiteSpace(request.Comentario) ? "SOLICITUD_SEGURIDAD" : request.Comentario.Trim();
        var actor = string.IsNullOrWhiteSpace(request.User) ? request.Autoriza.Trim() : request.User.Trim();

        var policy = _policyProvider.GetPolicy<ISecurityEscortAndRiskPolicy>(request.CompanyId);
        var safetyEval = policy.EvaluateEngineCutSafety(request.Velocidad, reason);

        if (isActivate && !safetyEval.IsAllowed)
        {
            return Result<EngineCutProtocolExecutionLegacyDto>.Failure(safetyEval.Message);
        }

        var model = request.DeviceModel?.Trim() ?? string.Empty;
        var bitmask = ExtendedTeltonikaModels.Contains(model)
            ? (isActivate ? "1111" : "0000")
            : (isActivate ? "11" : "00");
        var commandText = $"setdigout {bitmask}";

        var protocol = await _dbContext.RemoteEngineCutProtocols
            .Where(p => p.CompanyId == request.CompanyId && p.UnitId == request.UnitId && !p.IsDeleted)
            .OrderByDescending(p => p.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (protocol == null || isActivate)
        {
            protocol = new RemoteEngineCutProtocol
            {
                CompanyId = request.CompanyId,
                Folio = $"PM-{request.CompanyId}-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
                UnitId = request.UnitId,
                TractorEconomicNumber = request.Unidad?.Trim() ?? string.Empty,
                TriggerReason = reason,
                RequestedBy = actor,
                AuthorizedBy = request.Autoriza.Trim(),
                ExecutionType = safetyEval.SafetyProtocol,
                CurrentSpeedKmHAtExecution = request.Velocidad,
                LocationDescriptionAtExecution = $"{request.Latitud},{request.Longitud}".Trim(','),
                Status = isActivate ? "COMANDO_ENVIADO_AVL" : "RESTABLECIDO_OPERACION",
                ExecutedAtUtc = isActivate ? DateTime.UtcNow : null,
                RestoredAtUtc = isActivate ? null : DateTime.UtcNow,
                RestoredBy = isActivate ? null : actor,
                Notes = $"{request.Autoriza.Trim()} , {reason} . {commandText}",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.RemoteEngineCutProtocols.Add(protocol);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        else
        {
            protocol.Status = "RESTABLECIDO_OPERACION";
            protocol.RestoredAtUtc = DateTime.UtcNow;
            protocol.RestoredBy = actor;
            protocol.UpdatedAtUtc = DateTime.UtcNow;
            protocol.UpdatedBy = actor;
            protocol.Notes = $"{protocol.Notes} | RESTORE: {request.Autoriza.Trim()} {commandText}";
        }

        var dispatchLog = new RemoteEngineCutDispatchLog
        {
            CompanyId = request.CompanyId,
            ProtocolId = protocol.Id,
            Imei = request.Imei.Trim(),
            DeviceModel = model,
            DevicePhone = request.DevicePhone?.Trim() ?? string.Empty,
            ActionType = normalizedAction,
            CommandText = commandText,
            Voltage = request.Voltaje?.Trim() ?? string.Empty,
            GpsSignal = request.SenalGps?.Trim() ?? string.Empty,
            SpeedKmH = request.Velocidad,
            Latitude = request.Latitud?.Trim() ?? string.Empty,
            Longitude = request.Longitud?.Trim() ?? string.Empty,
            PositionTimestampUtc = request.FechaPosicion ?? DateTime.UtcNow,
            AuthorizedBy = request.Autoriza.Trim(),
            DispatchStatus = "ACTIVO",
            Notes = safetyEval.Message,
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.RemoteEngineCutDispatchLogs.Add(dispatchLog);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<EngineCutProtocolExecutionLegacyDto>.Success(new EngineCutProtocolExecutionLegacyDto(
            protocol.Id,
            dispatchLog.Id,
            protocol.CompanyId,
            protocol.Folio,
            protocol.UnitId,
            protocol.TractorEconomicNumber,
            dispatchLog.Imei,
            dispatchLog.ActionType,
            dispatchLog.CommandText,
            protocol.ExecutionType,
            safetyEval.Message,
            protocol.Status,
            dispatchLog.SpeedKmH,
            dispatchLog.AuthorizedBy,
            dispatchLog.CreatedAtUtc));
    }
}
