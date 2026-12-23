using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TireLifecycleService
{
    public async Task<Result<SaveTireInspectionLegacyResultDto>> SaveTireInspectionLegacyAsync(
        int companyId,
        SaveTireInspectionLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SaveTireInspectionLegacyResultDto>.Failure("Empresa requerida.");

        if (request.UnitOdometerKm <= 0m)
        {
            return Result<SaveTireInspectionLegacyResultDto>.Failure(
                "No se puede hacer una inspeccion si el Odometro esta en 0 o no esta establecido, porfavor modifiquelo e intentelo nuevamente.");
        }

        var tire = await _dbContext.TireMasters
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == request.TireId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (tire == null)
            return Result<SaveTireInspectionLegacyResultDto>.Failure("Llanta no encontrada.");

        var movement = NormalizeMovementType(request.MovementType);
        var posCode = request.PositionNumber > 0 ? request.PositionNumber.ToString() : string.Empty;
        var unit = request.UnitId > 0
            ? await _dbContext.Units.IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.Id == request.UnitId && u.CompanyId == companyId && !u.IsDeleted, ct)
            : null;
        var unitEco = !string.IsNullOrWhiteSpace(request.UnitName)
            ? request.UnitName.Trim()
            : (unit?.EconomicNumber ?? tire.CurrentUnitEconomicNumber);

        var validationError = await ValidateTireInspectionMovementAsync(
            companyId, tire, movement, request, posCode, unitEco, ct);
        if (validationError != null)
            return Result<SaveTireInspectionLegacyResultDto>.Failure(validationError);

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = request.InspectionDateUtc ?? DateTime.UtcNow;

        var (successMsg, effectiveUnitId, effectiveUnitEco, effectivePos) =
            await ApplyTireMovementSideEffectsAsync(companyId, tire, movement, request, posCode, unitEco, actor, now, ct);

        var inspection = await UpsertTireInspectionRecordAsync(
            companyId, tire, request, movement, effectiveUnitId, effectiveUnitEco, effectivePos, actor, now, ct);

        await _dbContext.SaveChangesAsync(ct);

        var detailResult = await GetTireInspectionLegacyByIdAsync(companyId, inspection.Id, ct);
        var detail = detailResult.IsSuccess
            ? detailResult.Value!
            : MapInspectionLegacyDto(inspection, null, tire.Status);

        return Result<SaveTireInspectionLegacyResultDto>.Success(
            new SaveTireInspectionLegacyResultDto(inspection.Id, movement, tire.Status, successMsg, detail));
    }

    private async Task<string?> ValidateTireInspectionMovementAsync(
        int companyId,
        TireMaster tire,
        string movement,
        SaveTireInspectionLegacyRequest request,
        string posCode,
        string unitEco,
        CancellationToken ct)
    {
        if (movement == "ASIGNACION")
        {
            if (request.UnitId <= 0 || string.IsNullOrWhiteSpace(unitEco))
                return "Para asignar una llanta debe seleccionar una unidad.";
            if (request.PositionNumber <= 0)
                return "Favor de seleccionar una posición .";

            bool positionAssigned = await _dbContext.TireMasters
                .IgnoreQueryFilters()
                .AnyAsync(t => t.CompanyId == companyId && !t.IsDeleted
                    && t.Id != tire.Id
                    && t.CurrentUnitId == request.UnitId
                    && t.CurrentPosition == posCode, ct);
            if (positionAssigned)
                return "Posición asignada a otra llanta. Favor de revisar.";

            bool activeMountConflict = await _dbContext.TireAssignmentMounts
                .IgnoreQueryFilters()
                .AnyAsync(m => m.CompanyId == companyId && !m.IsDeleted
                    && m.UnitId == request.UnitId
                    && m.PositionCode == posCode
                    && m.IsCurrentlyMounted
                    && m.TireId != tire.Id, ct);
            if (activeMountConflict)
                return "La posición que eligio ya esta ocupada por otra llanta, porfavor rectifiquelo e intentelo de nuevo.";

            if (request.InspectorEmployeeId <= 0)
                return "Favor de seleccionar Personal que reviso.";

            bool tireAlreadyMounted = (tire.CurrentUnitId.HasValue && tire.CurrentUnitId.Value > 0)
                || (!string.IsNullOrWhiteSpace(tire.CurrentPosition) && tire.CurrentPosition != "0");
            if (tireAlreadyMounted)
                return "No se puede asignar la llanta a otra Posición/Unidad sin antes desasignarla. Favor de Revisar.";

            return null;
        }

        if (movement == "REPARACION")
        {
            if (tire.CurrentUnitId != request.UnitId || tire.CurrentPosition != posCode)
                return "Para generar una reparación, no se debe de cambiar unidad y posicion. Favor de Revisar";
            if (!request.ProviderId.HasValue || request.ProviderId.Value <= 0)
                return "Favor de seleccionar un Proveedor.";
            if (request.InspectorEmployeeId <= 0)
                return "Favor de seleccionar Personal que reviso.";
            return null;
        }

        if (movement == "DISPONIBLE")
        {
            if (!tire.CurrentUnitId.HasValue || tire.CurrentUnitId.Value <= 0)
                return "Llanta sin Unidad Asignada. Favor de Revisar.";
            if (!request.WarehouseId.HasValue || request.WarehouseId.Value <= 0)
                return "Favor de seleccionar un Almacén. Favor de Revisar.";
            if (request.InspectorEmployeeId <= 0)
                return "Favor de seleccionar Personal que reviso.";
            return null;
        }

        if (movement == "DESECHO")
            return null;

        // INSPECCION
        if (!tire.CurrentUnitId.HasValue || tire.CurrentUnitId.Value <= 0)
            return "Llanta sin Unidad Asignada. Favor de Revisar.";
        if (tire.CurrentUnitId != request.UnitId || tire.CurrentPosition != posCode)
            return "Para generar una Inspección, no se debe de cambiar unidad y posicion. Favor de Revisar";
        if (request.InspectorEmployeeId <= 0)
            return "Favor de seleccionar Personal que reviso.";

        return null;
    }

    private async Task<(string Message, int EffectiveUnitId, string EffectiveUnitEco, string EffectivePos)>
        ApplyTireMovementSideEffectsAsync(
            int companyId,
            TireMaster tire,
            string movement,
            SaveTireInspectionLegacyRequest request,
            string posCode,
            string unitEco,
            string actor,
            DateTime now,
            CancellationToken ct)
    {
        if (movement == "ASIGNACION")
        {
            var mount = new TireAssignmentMount
            {
                TireId = tire.Id,
                TireEconomicNumber = tire.EconomicNumber,
                UnitId = request.UnitId,
                UnitEconomicNumber = unitEco,
                PositionCode = posCode,
                AxleNumber = Math.Max(1, (request.PositionNumber + 1) / 2),
                MountDateUtc = now,
                MountOdometerKm = request.UnitOdometerKm,
                MountTreadDepthMm = request.DepthValue > 0 ? request.DepthValue : tire.CurrentTreadDepthMm,
                IsCurrentlyMounted = true,
                CompanyId = companyId,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.TireAssignmentMounts.Add(mount);

            tire.Status = "MONTADA";
            tire.CurrentUnitId = request.UnitId;
            tire.CurrentUnitEconomicNumber = unitEco;
            tire.CurrentPosition = posCode;
            tire.CurrentPressurePsi = request.PressurePsi;
            if (request.DepthValue > 0)
                tire.CurrentTreadDepthMm = request.DepthValue;
            tire.UpdatedAtUtc = now;
            tire.UpdatedBy = actor;
            return ("La inspeccion se realizó correctamente.", request.UnitId, unitEco, posCode);
        }

        if (movement is "DISPONIBLE" or "DESECHO")
        {
            int oldUnitId = tire.CurrentUnitId ?? request.UnitId;
            string oldUnitEco = !string.IsNullOrWhiteSpace(tire.CurrentUnitEconomicNumber)
                ? tire.CurrentUnitEconomicNumber
                : unitEco;
            string oldPos = tire.CurrentPosition;

            var activeMounts = await _dbContext.TireAssignmentMounts
                .IgnoreQueryFilters()
                .Where(m => m.CompanyId == companyId && !m.IsDeleted && m.TireId == tire.Id && m.IsCurrentlyMounted)
                .ToListAsync(ct);

            foreach (var mount in activeMounts)
            {
                mount.IsCurrentlyMounted = false;
                mount.UnmountDateUtc = now;
                mount.UnmountOdometerKm = request.UnitOdometerKm;
                mount.UnmountTreadDepthMm = request.DepthValue;
                mount.UnmountReason = movement;
                mount.UpdatedAtUtc = now;
                mount.UpdatedBy = actor;
                tire.AccumulatedKilometers += Math.Max(0m, request.UnitOdometerKm - mount.MountOdometerKm);
            }

            tire.Status = movement == "DESECHO" ? "DESECHO" : "ALMACEN";
            tire.CurrentUnitId = null;
            tire.CurrentUnitEconomicNumber = string.Empty;
            tire.CurrentPosition = string.Empty;
            if (request.WarehouseId.HasValue && request.WarehouseId.Value > 0)
                tire.WarehouseId = request.WarehouseId.Value;
            if (request.DepthValue > 0)
                tire.CurrentTreadDepthMm = request.DepthValue;
            tire.CurrentPressurePsi = request.PressurePsi;
            tire.UpdatedAtUtc = now;
            tire.UpdatedBy = actor;

            return ("Se desasigno la llanta correctamente.", oldUnitId, oldUnitEco, oldPos);
        }

        // INSPECCION / REPARACION
        tire.CurrentPressurePsi = request.PressurePsi;
        if (request.DepthValue > 0)
            tire.CurrentTreadDepthMm = request.DepthValue;
        tire.UpdatedAtUtc = now;
        tire.UpdatedBy = actor;
        return ("La inspeccion se realizó correctamente.", request.UnitId, unitEco, posCode);
    }

    private async Task<TireLifecycleInspection> UpsertTireInspectionRecordAsync(
        int companyId,
        TireMaster tire,
        SaveTireInspectionLegacyRequest request,
        string movement,
        int effectiveUnitId,
        string effectiveUnitEco,
        string effectivePos,
        string actor,
        DateTime now,
        CancellationToken ct)
    {
        var policy = _policyProvider?.GetPolicy<ITireLifecyclePolicy>(companyId);
        var wearStatus = policy != null
            ? policy.DetermineWearStatus(request.DepthValue, companyId)
            : (request.DepthValue <= 4m ? "ROJO_CAMBIO" : "VERDE_OPTIMO");

        var inspectorName = !string.IsNullOrWhiteSpace(request.InspectorName)
            ? request.InspectorName.Trim()
            : (await _dbContext.Employees.IgnoreQueryFilters()
                .Where(e => e.Id == request.InspectorEmployeeId && e.CompanyId == companyId)
                .Select(e => e.FullName)
                .FirstOrDefaultAsync(ct) ?? actor);

        TireLifecycleInspection? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.TireLifecycleInspections
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(i => i.Id == request.Id.Value && i.CompanyId == companyId && !i.IsDeleted, ct);
        }

        if (entity == null)
        {
            entity = new TireLifecycleInspection { CompanyId = companyId, CreatedAtUtc = now, CreatedBy = actor };
            _dbContext.TireLifecycleInspections.Add(entity);
        }

        entity.TireId = tire.Id;
        entity.TireEconomicNumber = tire.EconomicNumber;
        entity.UnitId = effectiveUnitId;
        entity.UnitEconomicNumber = effectiveUnitEco;
        entity.PositionCode = effectivePos;
        entity.InspectionDateUtc = now;
        entity.PressurePsi = request.PressurePsi;
        entity.DepthInternalMm = request.DepthValue;
        entity.DepthCenterMm = request.DepthValue;
        entity.DepthExternalMm = request.DepthValue;
        entity.AverageDepthMm = request.DepthValue;
        entity.WearStatus = wearStatus;
        entity.HasDamage = request.DamageId.HasValue && request.DamageId.Value > 0;
        entity.DamageTypeId = request.DamageId is > 0 ? request.DamageId : null;
        entity.DamageNotes = request.Observations?.Trim() ?? string.Empty;
        entity.InspectorName = inspectorName;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        var ext = await _dbContext.TireInspectionLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.TireLifecycleInspectionId == entity.Id && x.CompanyId == companyId, ct);
        if (ext == null)
        {
            ext = new TireInspectionLegacyExtension
            {
                CompanyId = companyId,
                TireLifecycleInspectionId = entity.Id,
                CreatedBy = actor
            };
            _dbContext.TireInspectionLegacyExtensions.Add(ext);
        }

        ext.MovementType = movement;
        ext.BranchId = request.BranchId is > 0 ? request.BranchId : null;
        ext.WarehouseId = request.WarehouseId is > 0 ? request.WarehouseId : null;
        ext.PositionNumber = request.PositionNumber;
        ext.DepthValue = request.DepthValue;
        ext.UnitOdometerKm = request.UnitOdometerKm;
        ext.TireOdometerKm = request.TireOdometerKm;
        ext.KilometersTraveled = request.KilometersTraveled;
        ext.InspectorEmployeeId = request.InspectorEmployeeId > 0 ? request.InspectorEmployeeId : null;
        ext.OperatorEmployeeId = request.OperatorEmployeeId is > 0 ? request.OperatorEmployeeId : null;
        ext.ProviderId = request.ProviderId is > 0 ? request.ProviderId : null;
        ext.ProviderName = request.ProviderName?.Trim() ?? string.Empty;
        ext.AssignmentDateUtc = movement == "ASIGNACION" ? now : ext.AssignmentDateUtc;
        ext.LegacyStatus = "ACTIVO";
        ext.IsDeleted = false;
        ext.UpdatedBy = actor;
        return entity;
    }

    private static string NormalizeMovementType(string? raw)
    {
        var val = (raw ?? "INSPECCION").Trim().ToUpperInvariant();
        return val switch
        {
            "ASIGNACIÓN" or "ASIGNACION" => "ASIGNACION",
            "REPARACIÓN" or "REPARACION" => "REPARACION",
            "DISPONIBLE" or "RETIRO" => "DISPONIBLE",
            "DESECHO" => "DESECHO",
            _ => "INSPECCION"
        };
    }
}
