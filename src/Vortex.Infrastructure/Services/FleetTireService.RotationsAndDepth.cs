using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FleetTires.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetTireService
{
    public async Task<Result<RotateUnitTiresResponseDto>> RotateUnitTiresAsync(
        RotateUnitTiresPayload payload,
        string user,
        CancellationToken ct = default)
    {
        if (payload == null)
            return Result<RotateUnitTiresResponseDto>.Failure("Payload de rotación no proporcionado.");

        if (payload.UnitId <= 0)
            return Result<RotateUnitTiresResponseDto>.Failure("El identificador de la unidad debe ser mayor a cero.");

        var pos1 = payload.Position1?.Trim().ToUpperInvariant() ?? string.Empty;
        var pos2 = payload.Position2?.Trim().ToUpperInvariant() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(pos1) || string.IsNullOrWhiteSpace(pos2))
            return Result<RotateUnitTiresResponseDto>.Failure("Debe especificar la posición de origen y la posición de destino.");

        if (pos1 == pos2)
            return Result<RotateUnitTiresResponseDto>.Failure("Las posiciones origen y destino no pueden ser iguales.");

        var assignment1 = await _dbContext.FleetTireAssignments
            .FirstOrDefaultAsync(a => a.UnitId == payload.UnitId && a.WheelPosition == pos1 && a.IsActive, ct);

        if (assignment1 == null)
            return Result<RotateUnitTiresResponseDto>.Failure($"No existe un neumático asignado en la posición {pos1} de la unidad {payload.UnitId}.");

        var assignment2 = await _dbContext.FleetTireAssignments
            .FirstOrDefaultAsync(a => a.UnitId == payload.UnitId && a.WheelPosition == pos2 && a.IsActive, ct);

        var tire1 = await _dbContext.FleetTireMasters.FindAsync(new object[] { assignment1.TireId }, ct);
        var tire2 = assignment2 != null ? await _dbContext.FleetTireMasters.FindAsync(new object[] { assignment2.TireId }, ct) : null;

        var now = DateTime.UtcNow;

        assignment1.WheelPosition = pos2;
        assignment1.UpdatedAtUtc = now;
        assignment1.UpdatedBy = user;

        if (tire1 != null)
        {
            tire1.CurrentWheelPosition = pos2;
            tire1.UpdatedAtUtc = now;
            tire1.UpdatedBy = user;
        }

        if (assignment2 != null)
        {
            assignment2.WheelPosition = pos1;
            assignment2.UpdatedAtUtc = now;
            assignment2.UpdatedBy = user;

            if (tire2 != null)
            {
                tire2.CurrentWheelPosition = pos1;
                tire2.UpdatedAtUtc = now;
                tire2.UpdatedBy = user;
            }
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<RotateUnitTiresResponseDto>.Success(new RotateUnitTiresResponseDto(
            payload.UnitId,
            pos1,
            pos2,
            tire1?.TireCode ?? string.Empty,
            tire2?.TireCode ?? string.Empty,
            now,
            user));
    }

    public async Task<Result<FleetTireAssignmentDto>> UpdateUnitTireDepthAsync(
        UpdateUnitTireDepthPayload payload,
        string user,
        CancellationToken ct = default)
    {
        if (payload == null)
            return Result<FleetTireAssignmentDto>.Failure("Payload de actualización no proporcionado.");

        if (payload.WorkerId <= 0)
            return Result<FleetTireAssignmentDto>.Failure("Para actualizar, es necesario capturar un trabajador.");

        if (payload.TreadDepthMm < 0)
            return Result<FleetTireAssignmentDto>.Failure("La profundidad no puede ser negativa.");

        var pos = payload.WheelPosition?.Trim().ToUpperInvariant() ?? string.Empty;
        var assignment = await _dbContext.FleetTireAssignments
            .FirstOrDefaultAsync(a => a.UnitId == payload.UnitId && a.WheelPosition == pos && a.IsActive, ct);

        if (assignment == null)
            return Result<FleetTireAssignmentDto>.Failure($"No se encontró neumático activo en la posición {pos} para la unidad {payload.UnitId}.");

        var tire = await _dbContext.FleetTireMasters.FindAsync(new object[] { assignment.TireId }, ct);
        if (tire == null)
            return Result<FleetTireAssignmentDto>.Failure($"No se encontró el maestro del neumático (ID {assignment.TireId}).");

        var now = DateTime.UtcNow;
        assignment.MountTreadDepthMm = payload.TreadDepthMm;
        assignment.UpdatedAtUtc = now;
        assignment.UpdatedBy = user;

        tire.CurrentTreadDepthMm = payload.TreadDepthMm;
        tire.UpdatedAtUtc = now;
        tire.UpdatedBy = user;

        var inspectionLog = new FleetTireInspectionLog
        {
            CompanyId = CurrentCompanyId,
            TireId = tire.Id,
            TireCode = tire.TireCode,
            UnitId = payload.UnitId,
            UnitEconomicNumber = assignment.UnitEconomicNumber,
            WheelPosition = pos,
            InspectionDateUtc = now,
            UnitOdometerKm = assignment.MountOdometerKm,
            OuterTreadDepthMm = payload.TreadDepthMm,
            CenterTreadDepthMm = payload.TreadDepthMm,
            InnerTreadDepthMm = payload.TreadDepthMm,
            AverageTreadDepthMm = payload.TreadDepthMm,
            MeasuredPressurePsi = payload.PressurePsi ?? 100m,
            SemaphoreStatus = payload.TreadDepthMm > 4m ? TireWearSemaphoreStatus.VERDE_OPTIMO : TireWearSemaphoreStatus.ROJO_CAMBIO_URGENTE,
            ActionTaken = "ACTUALIZACION_PROFUNDIDAD",
            InspectorWorkerName = user,
            DamageDescription = payload.Remarks ?? string.Empty,
            CreatedAtUtc = now,
            CreatedBy = user
        };

        await _dbContext.FleetTireInspectionLogs.AddAsync(inspectionLog, ct);
        await _dbContext.SaveChangesAsync(ct);

        return Result<FleetTireAssignmentDto>.Success(MapToAssignmentDto(assignment));
    }

    public async Task<Result<FleetTireAssignmentDto>> AssignSpareTireAsync(
        AssignSpareTirePayload payload,
        string user,
        CancellationToken ct = default)
    {
        if (payload == null)
            return Result<FleetTireAssignmentDto>.Failure("Payload de refacción no proporcionado.");

        if (payload.UnitId <= 0)
            return Result<FleetTireAssignmentDto>.Failure("Identificador de unidad inválido.");

        if (payload.TireId <= 0)
            return Result<FleetTireAssignmentDto>.Failure("Identificador de neumático inválido.");

        var tire = await _dbContext.FleetTireMasters.FindAsync(new object[] { payload.TireId }, ct);
        if (tire == null)
            return Result<FleetTireAssignmentDto>.Failure($"No existe el neumático especificado (ID {payload.TireId}).");

        var now = DateTime.UtcNow;
        var assignment = new FleetTireAssignment
        {
            CompanyId = CurrentCompanyId,
            TireId = tire.Id,
            TireCode = tire.TireCode,
            UnitId = payload.UnitId,
            UnitEconomicNumber = $"UNIDAD-{payload.UnitId}",
            UnitType = "TRACTO",
            WheelPosition = "REFACCION",
            MountDateUtc = payload.InspectionDate != default ? payload.InspectionDate.ToUniversalTime() : now,
            MountOdometerKm = payload.OdometerKm,
            MountTreadDepthMm = tire.CurrentTreadDepthMm,
            IsActive = true,
            MountedByWorkerName = user,
            CreatedAtUtc = now,
            CreatedBy = user
        };

        tire.Status = FleetTireStatus.EN_UNIDAD;
        tire.CurrentUnitId = payload.UnitId;
        tire.CurrentUnitEconomicNumber = $"UNIDAD-{payload.UnitId}";
        tire.CurrentWheelPosition = "REFACCION";
        tire.WarehouseLocation = "REFACCION";
        tire.UpdatedAtUtc = now;
        tire.UpdatedBy = user;

        await _dbContext.FleetTireAssignments.AddAsync(assignment, ct);
        await _dbContext.SaveChangesAsync(ct);

        return Result<FleetTireAssignmentDto>.Success(MapToAssignmentDto(assignment));
    }
}
