using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TireManagementService
{
    public async Task<Result<TirePositionAssignmentDto>> MountTireAsync(MountTireRequest request, CancellationToken cancellationToken = default)
    {
        var tire = await _context.VehicleTireAssets
            .FirstOrDefaultAsync(t => t.Id == request.TireAssetId && t.CompanyId == CurrentCompanyId && !t.IsDeleted, cancellationToken);

        if (tire == null)
            return Result<TirePositionAssignmentDto>.Failure($"Neumático con ID {request.TireAssetId} no encontrado.");

        if (tire.Status == "MONTADA_UNIDAD")
            return Result<TirePositionAssignmentDto>.Failure($"El neumático {tire.TireCode} ya está montado actualmente en la unidad {tire.CurrentUnitEconomicNumber} posición {tire.CurrentPositionCode}. Debe desmontarse primero.");

        var eligibility = CurrentPolicy.ValidateMountingEligibility(tire, request.AxleType);
        if (!eligibility.IsAllowed)
            return Result<TirePositionAssignmentDto>.Failure(eligibility.Reason);

        var occupied = await _context.TirePositionAssignments
            .AnyAsync(a => a.CompanyId == CurrentCompanyId && a.UnitId == request.UnitId && a.PositionCode == request.PositionCode && a.IsActive && !a.IsDeleted, cancellationToken);

        if (occupied)
            return Result<TirePositionAssignmentDto>.Failure($"La posición {request.PositionCode} de la unidad {request.UnitEconomicNumber} ya está ocupada por otro neumático. Desmóntelo antes de montar el nuevo.");

        var assignment = new TirePositionAssignment
        {
            CompanyId = CurrentCompanyId,
            TireAssetId = tire.Id,
            TireCode = tire.TireCode,
            UnitId = request.UnitId,
            UnitEconomicNumber = request.UnitEconomicNumber.Trim(),
            AxleNumber = request.AxleNumber,
            PositionCode = request.PositionCode.Trim(),
            AxleType = request.AxleType.Trim(),
            MountDateUtc = DateTime.UtcNow,
            MountOdometerKm = request.MountOdometerKm,
            MountTreadDepthMm = tire.CurrentTreadDepthMm,
            MountedByTechnician = request.MountedByTechnician.Trim(),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.MountedByTechnician.Trim()
        };

        tire.Status = "MONTADA_UNIDAD";
        tire.CurrentUnitId = request.UnitId;
        tire.CurrentUnitEconomicNumber = request.UnitEconomicNumber.Trim();
        tire.CurrentAxleNumber = request.AxleNumber;
        tire.CurrentPositionCode = request.PositionCode.Trim();
        tire.MountDateUtc = DateTime.UtcNow;
        tire.MountOdometerKm = request.MountOdometerKm;
        tire.UpdatedAtUtc = DateTime.UtcNow;
        tire.UpdatedBy = request.MountedByTechnician.Trim();

        _context.TirePositionAssignments.Add(assignment);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<TirePositionAssignmentDto>.Success(MapToDto(assignment));
    }

    public async Task<Result<TirePositionAssignmentDto>> DismountTireAsync(int tireId, DismountTireRequest request, CancellationToken cancellationToken = default)
    {
        var tire = await _context.VehicleTireAssets
            .FirstOrDefaultAsync(t => t.Id == tireId && t.CompanyId == CurrentCompanyId && !t.IsDeleted, cancellationToken);

        if (tire == null)
            return Result<TirePositionAssignmentDto>.Failure($"Neumático con ID {tireId} no encontrado.");

        if (tire.Status != "MONTADA_UNIDAD")
            return Result<TirePositionAssignmentDto>.Failure($"El neumático {tire.TireCode} no se encuentra montado en ninguna unidad.");

        var assignment = await _context.TirePositionAssignments
            .FirstOrDefaultAsync(a => a.TireAssetId == tire.Id && a.IsActive && a.CompanyId == CurrentCompanyId && !a.IsDeleted, cancellationToken);

        if (assignment == null)
            return Result<TirePositionAssignmentDto>.Failure("No se encontró registro de asignación activa para este neumático.");

        int kmRodados = Math.Max(0, request.DismountOdometerKm - assignment.MountOdometerKm);

        assignment.DismountDateUtc = DateTime.UtcNow;
        assignment.DismountOdometerKm = request.DismountOdometerKm;
        assignment.DismountTreadDepthMm = request.DismountTreadDepthMm;
        assignment.DismountReason = request.DismountReason.Trim();
        assignment.DismountedByTechnician = request.DismountedByTechnician.Trim();
        assignment.IsActive = false;
        assignment.UpdatedAtUtc = DateTime.UtcNow;
        assignment.UpdatedBy = request.DismountedByTechnician.Trim();

        tire.AccumulatedKm += kmRodados;
        tire.CurrentTreadDepthMm = request.DismountTreadDepthMm;
        if (tire.AccumulatedKm > 0)
        {
            tire.CostPerKm = Math.Round(tire.PurchaseCost / tire.AccumulatedKm, 4);
        }

        if (request.DismountReason == "ENVIO_RENOVADO")
            tire.Status = "EN_RENOVADO";
        else if (request.DismountReason == "FIN_VIDA_UTIL")
            tire.Status = "DESECHO_RECHAZADO";
        else if (tire.CurrentTreadDepthMm <= CurrentPolicy.MinimumTreadDepthMmForRetirement)
            tire.Status = "RETIRO_PENDIENTE";
        else
            tire.Status = "STOCK_ALMACEN";

        tire.CurrentUnitId = null;
        tire.CurrentUnitEconomicNumber = null;
        tire.CurrentAxleNumber = null;
        tire.CurrentPositionCode = null;
        tire.MountDateUtc = null;
        tire.MountOdometerKm = null;
        tire.UpdatedAtUtc = DateTime.UtcNow;
        tire.UpdatedBy = request.DismountedByTechnician.Trim();

        await _context.SaveChangesAsync(cancellationToken);

        return Result<TirePositionAssignmentDto>.Success(MapToDto(assignment));
    }

    public async Task<Result<IReadOnlyList<TirePositionAssignmentDto>>> GetActiveAssignmentsAsync(int? unitId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.TirePositionAssignments
            .AsNoTracking()
            .Where(a => a.CompanyId == CurrentCompanyId && a.IsActive && !a.IsDeleted);

        if (unitId.HasValue)
        {
            query = query.Where(a => a.UnitId == unitId.Value);
        }

        var list = await query
            .OrderBy(a => a.UnitEconomicNumber)
            .ThenBy(a => a.AxleNumber)
            .ThenBy(a => a.PositionCode)
            .Select(a => MapToDto(a))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TirePositionAssignmentDto>>.Success(list);
    }

    private static TirePositionAssignmentDto MapToDto(TirePositionAssignment a) => new(
        a.Id,
        a.CompanyId,
        a.TireAssetId,
        a.TireCode,
        a.UnitId,
        a.UnitEconomicNumber,
        a.AxleNumber,
        a.PositionCode,
        a.AxleType,
        a.MountDateUtc,
        a.MountOdometerKm,
        a.MountTreadDepthMm,
        a.MountedByTechnician,
        a.DismountDateUtc,
        a.DismountOdometerKm,
        a.DismountTreadDepthMm,
        a.DismountReason,
        a.DismountedByTechnician,
        a.IsActive
    );
}
