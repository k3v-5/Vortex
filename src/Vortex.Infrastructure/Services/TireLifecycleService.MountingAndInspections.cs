using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.TireLifecycle.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TireLifecycleService
{
    public async Task<Result<TireAssignmentMount>> MountTireAsync(MountTireRequest request, CancellationToken ct = default)
    {
        var validation = await _mountTireValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<TireAssignmentMount>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = CurrentCompanyId;
        var tire = await _dbContext.TireMasters.FirstOrDefaultAsync(t => t.Id == request.TireId && t.CompanyId == companyId, ct);
        if (tire == null)
            return Result<TireAssignmentMount>.Failure("Neumático no encontrado.");

        if (tire.Status != "ALMACEN")
            return Result<TireAssignmentMount>.Failure($"El neumático no está disponible para montaje (Estatus actual: {tire.Status}).");

        var policy = _policyProvider.GetPolicy<ITireLifecyclePolicy>(companyId);

        if (request.AxleNumber == 1 && tire.RetreadCount > 0 && !policy.AllowRetreadOnSteerAxles(companyId))
        {
            return Result<TireAssignmentMount>.Failure("Por normativa NOM-012/SCT y política de seguridad, no se permite montar neumáticos renovados en ejes direccionales.");
        }

        if (request.IsDualPosition && request.DualMateTireId.HasValue)
        {
            var mate = await _dbContext.TireMasters.FirstOrDefaultAsync(t => t.Id == request.DualMateTireId.Value && t.CompanyId == companyId, ct);
            if (mate != null)
            {
                if (!policy.ValidateDualPairing(request.MountTreadDepthMm, mate.CurrentTreadDepthMm, companyId, out var variance))
                {
                    return Result<TireAssignmentMount>.Failure($"La variación de profundidad de dibujo ({variance:F1} mm) entre neumáticos gemelos excede el máximo permitido de {policy.GetMaxDualMateDepthVarianceMm(companyId):F1} mm.");
                }
            }
        }

        var mount = new TireAssignmentMount
        {
            TireId = tire.Id,
            TireEconomicNumber = tire.EconomicNumber,
            UnitId = request.UnitId,
            UnitEconomicNumber = request.UnitEconomicNumber?.Trim() ?? string.Empty,
            PositionCode = request.PositionCode.Trim().ToUpper(),
            AxleNumber = request.AxleNumber,
            IsDualPosition = request.IsDualPosition,
            DualMateTireId = request.DualMateTireId,
            DualMateEconomicNumber = request.DualMateEconomicNumber?.Trim() ?? string.Empty,
            MountDateUtc = DateTime.UtcNow,
            MountOdometerKm = request.MountOdometerKm,
            MountTreadDepthMm = request.MountTreadDepthMm,
            IsCurrentlyMounted = true,
            CompanyId = companyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TIRE_MANAGER"
        };

        tire.Status = "MONTADA";
        tire.CurrentUnitId = request.UnitId;
        tire.CurrentUnitEconomicNumber = request.UnitEconomicNumber?.Trim() ?? string.Empty;
        tire.CurrentPosition = request.PositionCode.Trim().ToUpper();
        tire.CurrentTreadDepthMm = request.MountTreadDepthMm;
        tire.UpdatedAtUtc = DateTime.UtcNow;
        tire.UpdatedBy = "TIRE_MANAGER";

        _dbContext.TireAssignmentMounts.Add(mount);
        await _dbContext.SaveChangesAsync(ct);
        return Result<TireAssignmentMount>.Success(mount);
    }

    public async Task<Result<TireAssignmentMount>> UnmountTireAsync(UnmountTireRequest request, CancellationToken ct = default)
    {
        var validation = await _unmountTireValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<TireAssignmentMount>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = CurrentCompanyId;
        var mount = await _dbContext.TireAssignmentMounts.FirstOrDefaultAsync(m => m.Id == request.MountId && m.CompanyId == companyId, ct);
        if (mount == null)
            return Result<TireAssignmentMount>.Failure("Registro de montaje no encontrado.");

        if (!mount.IsCurrentlyMounted)
            return Result<TireAssignmentMount>.Failure("El neumático ya se encuentra desmontado de la unidad.");

        var tire = await _dbContext.TireMasters.FirstOrDefaultAsync(t => t.Id == mount.TireId && t.CompanyId == companyId, ct);
        if (tire == null)
            return Result<TireAssignmentMount>.Failure("Neumático asociado no encontrado.");

        mount.IsCurrentlyMounted = false;
        mount.UnmountDateUtc = DateTime.UtcNow;
        mount.UnmountOdometerKm = request.UnmountOdometerKm;
        mount.UnmountTreadDepthMm = request.UnmountTreadDepthMm;
        mount.UnmountReason = request.UnmountReason.Trim().ToUpper();
        mount.UpdatedAtUtc = DateTime.UtcNow;
        mount.UpdatedBy = "TIRE_MANAGER";

        var runKm = Math.Max(0.0m, request.UnmountOdometerKm - mount.MountOdometerKm);
        tire.AccumulatedKilometers += runKm;
        tire.CurrentTreadDepthMm = request.UnmountTreadDepthMm;
        tire.CurrentUnitId = null;
        tire.CurrentUnitEconomicNumber = string.Empty;
        tire.CurrentPosition = string.Empty;
        tire.WarehouseId = request.TargetWarehouseId > 0 ? request.TargetWarehouseId : 1;
        tire.WarehouseName = request.TargetWarehouseName?.Trim() ?? "ALMACEN CENTRAL";

        if (request.UnmountReason.Contains("DESECHO", StringComparison.OrdinalIgnoreCase))
            tire.Status = "DESECHO";
        else if (request.UnmountReason.Contains("RENOVADO", StringComparison.OrdinalIgnoreCase))
            tire.Status = "EN_RENOVADO";
        else
            tire.Status = "ALMACEN";

        if (tire.AccumulatedKilometers > 0)
            tire.CostPerKilometer = Math.Round(tire.TotalCost / tire.AccumulatedKilometers, 4);

        tire.UpdatedAtUtc = DateTime.UtcNow;
        tire.UpdatedBy = "TIRE_MANAGER";

        await _dbContext.SaveChangesAsync(ct);
        return Result<TireAssignmentMount>.Success(mount);
    }

    public async Task<Result<IReadOnlyList<TireAssignmentMount>>> GetMountHistoryAsync(int tireId, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var list = await _dbContext.TireAssignmentMounts
            .Where(m => m.TireId == tireId && m.CompanyId == companyId)
            .OrderByDescending(m => m.MountDateUtc)
            .ToListAsync(ct);
        return Result<IReadOnlyList<TireAssignmentMount>>.Success(list);
    }

    public async Task<Result<IReadOnlyList<TireAssignmentMount>>> GetCurrentUnitTiresAsync(int unitId, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var list = await _dbContext.TireAssignmentMounts
            .Where(m => m.UnitId == unitId && m.IsCurrentlyMounted && m.CompanyId == companyId)
            .OrderBy(m => m.AxleNumber)
            .ThenBy(m => m.PositionCode)
            .ToListAsync(ct);
        return Result<IReadOnlyList<TireAssignmentMount>>.Success(list);
    }

    public async Task<Result<TireLifecycleInspection>> CreateInspectionAsync(RecordTireLifecycleInspectionRequest request, CancellationToken ct = default)
    {
        var validation = await _inspectionValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<TireLifecycleInspection>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = CurrentCompanyId;
        var tire = await _dbContext.TireMasters.FirstOrDefaultAsync(t => t.Id == request.TireId && t.CompanyId == companyId, ct);
        if (tire == null)
            return Result<TireLifecycleInspection>.Failure("Neumático no encontrado.");

        var policy = _policyProvider.GetPolicy<ITireLifecyclePolicy>(companyId);
        var averageDepth = Math.Round((request.DepthInternalMm + request.DepthCenterMm + request.DepthExternalMm) / 3.0m, 2);
        var wearStatus = policy.DetermineWearStatus(averageDepth, companyId);

        var inspection = new TireLifecycleInspection
        {
            TireId = tire.Id,
            TireEconomicNumber = tire.EconomicNumber,
            UnitId = request.UnitId,
            UnitEconomicNumber = request.UnitEconomicNumber?.Trim() ?? string.Empty,
            PositionCode = request.PositionCode?.Trim().ToUpper() ?? string.Empty,
            InspectionDateUtc = DateTime.UtcNow,
            PressurePsi = request.PressurePsi,
            DepthInternalMm = request.DepthInternalMm,
            DepthCenterMm = request.DepthCenterMm,
            DepthExternalMm = request.DepthExternalMm,
            AverageDepthMm = averageDepth,
            WearStatus = wearStatus,
            HasDamage = request.HasDamage,
            DamageTypeId = request.DamageTypeId,
            DamageNotes = request.DamageNotes?.Trim() ?? string.Empty,
            InspectorName = request.InspectorName?.Trim() ?? "INSPECTOR_TECNICO",
            CompanyId = companyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TIRE_MANAGER"
        };

        tire.CurrentPressurePsi = request.PressurePsi;
        tire.CurrentTreadDepthMm = averageDepth;
        tire.UpdatedAtUtc = DateTime.UtcNow;
        tire.UpdatedBy = "TIRE_MANAGER";

        _dbContext.TireLifecycleInspections.Add(inspection);
        await _dbContext.SaveChangesAsync(ct);
        return Result<TireLifecycleInspection>.Success(inspection);
    }

    public async Task<Result<IReadOnlyList<TireLifecycleInspection>>> GetTireInspectionsAsync(int tireId, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var list = await _dbContext.TireLifecycleInspections
            .Where(i => i.TireId == tireId && i.CompanyId == companyId)
            .OrderByDescending(i => i.InspectionDateUtc)
            .ToListAsync(ct);
        return Result<IReadOnlyList<TireLifecycleInspection>>.Success(list);
    }
}
