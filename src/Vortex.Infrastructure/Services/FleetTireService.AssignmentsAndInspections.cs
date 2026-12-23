using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.FleetTires.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetTireService
{
    public async Task<IReadOnlyList<FleetTireAssignmentDto>> GetAssignmentsAsync(int? tireId, int? unitId, bool? activeOnly, CancellationToken ct = default)
    {
        var query = _dbContext.FleetTireAssignments.AsNoTracking();

        if (tireId.HasValue && tireId.Value > 0)
            query = query.Where(a => a.TireId == tireId.Value);

        if (unitId.HasValue && unitId.Value > 0)
            query = query.Where(a => a.UnitId == unitId.Value);

        if (activeOnly.HasValue)
            query = query.Where(a => a.IsActive == activeOnly.Value);

        var list = await query
            .OrderByDescending(a => a.MountDateUtc)
            .ToListAsync(ct);

        return list.Select(MapToAssignmentDto).ToList();
    }

    public async Task<Result<FleetTireAssignmentDto>> MountTireAsync(AssignTirePayload payload, CancellationToken ct = default)
    {
        var val = await _assignValidator.ValidateAsync(payload, ct);
        if (!val.IsValid)
            return Result<FleetTireAssignmentDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var tire = await _dbContext.FleetTireMasters.FindAsync(new object[] { payload.TireId }, ct);
        if (tire == null)
            return Result<FleetTireAssignmentDto>.Failure($"No existe el neumático especificado (ID {payload.TireId}).");

        if (tire.Status == FleetTireStatus.EN_UNIDAD)
            return Result<FleetTireAssignmentDto>.Failure($"El neumático {tire.TireCode} ya se encuentra montado en la unidad {tire.CurrentUnitEconomicNumber} (Posición {tire.CurrentWheelPosition}). Desmóntelo antes de reasignar.");

        if (tire.Status == FleetTireStatus.DESECHO)
            return Result<FleetTireAssignmentDto>.Failure($"El neumático {tire.TireCode} está dictaminado como DESECHO y no puede ser montado en unidades de rodado.");

        var existingOccupant = await _dbContext.FleetTireAssignments
            .FirstOrDefaultAsync(a => a.UnitId == payload.UnitId && a.WheelPosition == payload.WheelPosition && a.IsActive, ct);

        if (existingOccupant != null)
        {
            return Result<FleetTireAssignmentDto>.Failure($"La posición {payload.WheelPosition} de la unidad {payload.UnitEconomicNumber} ya está ocupada por el neumático {existingOccupant.TireCode}. Debe desmontarlo primero.");
        }

        var assignment = new FleetTireAssignment
        {
            CompanyId = CurrentCompanyId,
            TireId = tire.Id,
            TireCode = tire.TireCode,
            UnitId = payload.UnitId,
            UnitEconomicNumber = payload.UnitEconomicNumber.Trim(),
            UnitType = payload.UnitType.Trim(),
            WheelPosition = payload.WheelPosition.Trim().ToUpperInvariant(),
            MountDateUtc = DateTime.UtcNow,
            MountOdometerKm = payload.MountOdometerKm,
            MountTreadDepthMm = tire.CurrentTreadDepthMm,
            IsActive = true,
            MountedByWorkerName = payload.MountedByWorkerName.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        tire.Status = FleetTireStatus.EN_UNIDAD;
        tire.CurrentUnitId = payload.UnitId;
        tire.CurrentUnitEconomicNumber = payload.UnitEconomicNumber.Trim();
        tire.CurrentWheelPosition = payload.WheelPosition.Trim().ToUpperInvariant();
        tire.WarehouseLocation = $"MONTADA_EN_{payload.UnitEconomicNumber.Trim()}_{payload.WheelPosition.Trim()}";
        tire.UpdatedAtUtc = DateTime.UtcNow;
        tire.UpdatedBy = "SYSTEM";

        await _dbContext.FleetTireAssignments.AddAsync(assignment, ct);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Neumático {Code} montado exitosamente en unidad {Unit} pos {Pos}", tire.TireCode, assignment.UnitEconomicNumber, assignment.WheelPosition);
        return Result<FleetTireAssignmentDto>.Success(MapToAssignmentDto(assignment));
    }

    public async Task<Result<FleetTireAssignmentDto>> DismountTireAsync(DismountTirePayload payload, CancellationToken ct = default)
    {
        var val = await _dismountValidator.ValidateAsync(payload, ct);
        if (!val.IsValid)
            return Result<FleetTireAssignmentDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var assignment = await _dbContext.FleetTireAssignments.FindAsync(new object[] { payload.AssignmentId }, ct);
        if (assignment == null)
            return Result<FleetTireAssignmentDto>.Failure($"No se encontró el registro de asignación (ID {payload.AssignmentId}).");

        if (!assignment.IsActive)
            return Result<FleetTireAssignmentDto>.Failure($"La asignación seleccionada ya fue cerrada previamente.");

        var tire = await _dbContext.FleetTireMasters.FindAsync(new object[] { assignment.TireId }, ct);
        if (tire == null)
            return Result<FleetTireAssignmentDto>.Failure($"No se encontró el maestro del neumático (ID {assignment.TireId}).");

        assignment.DismountDateUtc = DateTime.UtcNow;
        assignment.DismountOdometerKm = payload.DismountOdometerKm;
        assignment.DismountTreadDepthMm = payload.DismountTreadDepthMm;
        assignment.DismountReason = payload.DismountReason.Trim().ToUpperInvariant();
        assignment.IsActive = false;
        assignment.UpdatedAtUtc = DateTime.UtcNow;
        assignment.UpdatedBy = "SYSTEM";

        var runKm = Math.Max(0, payload.DismountOdometerKm - assignment.MountOdometerKm);
        tire.AccumulatedKm += runKm;
        tire.CurrentTreadDepthMm = payload.DismountTreadDepthMm;
        tire.CurrentUnitId = null;
        tire.CurrentUnitEconomicNumber = string.Empty;
        tire.CurrentWheelPosition = string.Empty;
        tire.WarehouseLocation = payload.NewWarehouseLocation.Trim();

        if (payload.DismountReason.Contains("RENOVADO", StringComparison.OrdinalIgnoreCase))
        {
            tire.Status = FleetTireStatus.EN_RENOVADO;
        }
        else if (payload.DismountReason.Contains("DESECHO", StringComparison.OrdinalIgnoreCase))
        {
            tire.Status = FleetTireStatus.DESECHO;
        }
        else if (payload.DismountReason.Contains("REPARACION", StringComparison.OrdinalIgnoreCase))
        {
            tire.Status = FleetTireStatus.EN_REPARACION;
        }
        else
        {
            tire.Status = FleetTireStatus.EN_ALMACEN;
        }

        tire.UpdatedAtUtc = DateTime.UtcNow;
        tire.UpdatedBy = "SYSTEM";

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Neumático {Code} desmontado de unidad {Unit}. Km rodados: {Km}", tire.TireCode, assignment.UnitEconomicNumber, runKm);

        return Result<FleetTireAssignmentDto>.Success(MapToAssignmentDto(assignment));
    }

    public async Task<IReadOnlyList<FleetTireInspectionLogDto>> GetInspectionsAsync(int? tireId, int? unitId, string? semaphoreStatus, CancellationToken ct = default)
    {
        var query = _dbContext.FleetTireInspectionLogs.AsNoTracking();

        if (tireId.HasValue && tireId.Value > 0)
            query = query.Where(i => i.TireId == tireId.Value);

        if (unitId.HasValue && unitId.Value > 0)
            query = query.Where(i => i.UnitId == unitId.Value);

        if (!string.IsNullOrWhiteSpace(semaphoreStatus) && semaphoreStatus != "ALL")
        {
            if (Enum.TryParse<TireWearSemaphoreStatus>(semaphoreStatus, true, out var parsedSemaphore))
            {
                query = query.Where(i => i.SemaphoreStatus == parsedSemaphore);
            }
        }

        var list = await query
            .OrderByDescending(i => i.InspectionDateUtc)
            .ToListAsync(ct);

        return list.Select(MapToInspectionLogDto).ToList();
    }

    public async Task<Result<FleetTireInspectionLogDto>> CreateInspectionAsync(RegisterInspectionPayload payload, CancellationToken ct = default)
    {
        var val = await _inspectionValidator.ValidateAsync(payload, ct);
        if (!val.IsValid)
            return Result<FleetTireInspectionLogDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var tire = await _dbContext.FleetTireMasters.FindAsync(new object[] { payload.TireId }, ct);
        if (tire == null)
            return Result<FleetTireInspectionLogDto>.Failure($"No se encontró el neumático con identificador {payload.TireId}.");

        var avgDepth = Math.Round((payload.OuterTreadDepthMm + payload.CenterTreadDepthMm + payload.InnerTreadDepthMm) / 3.0m, 2);
        var position = !string.IsNullOrWhiteSpace(payload.WheelPosition) ? payload.WheelPosition : tire.CurrentWheelPosition;
        var (semaphore, canContinue, alertMsg) = Policy.EvaluateTireSafetyThreshold(avgDepth, payload.MeasuredPressurePsi, position);

        var action = "CONSERVAR_EN_RODADO";
        if (!canContinue)
        {
            action = "PROGRAMAR_RETIRO_URGENTE";
        }
        else if (semaphore == TireWearSemaphoreStatus.AMARILLO_PREVENCION)
        {
            action = "PROGRAMAR_RETIRO_PREVENTIVO_O_ROTACION";
        }

        var inspectionFolio = $"INSP-LL-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        var log = new FleetTireInspectionLog
        {
            CompanyId = CurrentCompanyId,
            InspectionFolio = inspectionFolio,
            InspectionDateUtc = DateTime.UtcNow,
            TireId = tire.Id,
            TireCode = tire.TireCode,
            UnitId = payload.UnitId ?? tire.CurrentUnitId,
            UnitEconomicNumber = !string.IsNullOrWhiteSpace(payload.UnitEconomicNumber) ? payload.UnitEconomicNumber.Trim() : tire.CurrentUnitEconomicNumber,
            WheelPosition = position,
            UnitOdometerKm = payload.UnitOdometerKm,
            OuterTreadDepthMm = payload.OuterTreadDepthMm,
            CenterTreadDepthMm = payload.CenterTreadDepthMm,
            InnerTreadDepthMm = payload.InnerTreadDepthMm,
            AverageTreadDepthMm = avgDepth,
            SemaphoreStatus = semaphore,
            MeasuredPressurePsi = payload.MeasuredPressurePsi,
            HasIrregularWear = payload.HasIrregularWear,
            HasSidewallCutOrBulge = payload.HasSidewallCutOrBulge,
            DamageDescription = payload.DamageDescription,
            InspectorWorkerName = payload.InspectorWorkerName.Trim(),
            ActionTaken = action,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        tire.CurrentTreadDepthMm = avgDepth;
        tire.CurrentPressurePsi = payload.MeasuredPressurePsi;
        tire.UpdatedAtUtc = DateTime.UtcNow;
        tire.UpdatedBy = "SYSTEM";

        await _dbContext.FleetTireInspectionLogs.AddAsync(log, ct);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Inspección de llanta registrada: {Folio}, Semáforo: {Semaphore}, Acción: {Action}", log.InspectionFolio, log.SemaphoreStatus, log.ActionTaken);
        return Result<FleetTireInspectionLogDto>.Success(MapToInspectionLogDto(log));
    }
}
