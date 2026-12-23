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

public partial class TireLifecycleService
{
    private static readonly string[] LegacyMovementTypes =
    [
        "INSPECCION",
        "ASIGNACION",
        "REPARACION",
        "DISPONIBLE",
        "DESECHO"
    ];

    public async Task<Result<TireInspectionLegacyCatalogsDto>> GetTireInspectionLegacyCatalogsAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TireInspectionLegacyCatalogsDto>.Failure("Empresa requerida.");

        var branches = await _dbContext.OperatingBases
            .IgnoreQueryFilters()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted && b.Status == "ACTIVO")
            .OrderBy(b => b.Order)
            .ThenBy(b => b.Name)
            .Select(b => new TireInspectionLegacyLookupItemDto(b.Id, b.Name, b.Code))
            .ToListAsync(ct);

        var warehouses = await _dbContext.WarehouseMasters
            .IgnoreQueryFilters()
            .Where(w => w.CompanyId == companyId && !w.IsDeleted && w.IsActive)
            .OrderBy(w => w.Name)
            .Select(w => new TireInspectionLegacyLookupItemDto((int)w.Id, w.Name, w.WarehouseCode))
            .ToListAsync(ct);

        var damages = await _dbContext.TireDamageTypes
            .IgnoreQueryFilters()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted)
            .OrderBy(d => d.Name)
            .Select(d => new TireInspectionLegacyLookupItemDto(d.Id, d.Name, null))
            .ToListAsync(ct);

        var odometerRule = await _dbContext.CompanyParameterSettings
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p =>
                p.CompanyId == companyId
                && !p.IsDeleted
                && p.ParameterKey == "NO_PERMITIR_MODIFICAR_ODOMETRO_EN_INSPECCION_DE_LLANTAS",
                ct);

        bool odometerReadOnly = odometerRule != null
            && !bool.TryParse(odometerRule.ParameterValue, out var allowed)
            ? odometerRule.ParameterValue == "0"
            : odometerRule != null && bool.TryParse(odometerRule.ParameterValue, out var allowFlag) && !allowFlag;

        return Result<TireInspectionLegacyCatalogsDto>.Success(new TireInspectionLegacyCatalogsDto(
            branches,
            warehouses,
            damages,
            LegacyMovementTypes,
            Enumerable.Range(0, 11).ToList(),
            Enumerable.Range(0, 33).ToList(),
            odometerReadOnly));
    }

    public async Task<Result<TireLastSnapshotLegacyDto>> GetTireLastSnapshotLegacyAsync(
        int companyId,
        int tireId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TireLastSnapshotLegacyDto>.Failure("Empresa requerida.");

        var tire = await _dbContext.TireMasters
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == tireId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (tire == null)
            return Result<TireLastSnapshotLegacyDto>.Failure("Llanta no encontrada.");

        var lastExt = await (from i in _dbContext.TireLifecycleInspections.IgnoreQueryFilters()
                             join e in _dbContext.TireInspectionLegacyExtensions.IgnoreQueryFilters()
                                on i.Id equals e.TireLifecycleInspectionId into extGroup
                             from ext in extGroup.DefaultIfEmpty()
                             where i.CompanyId == companyId && !i.IsDeleted && i.TireId == tireId
                             orderby i.InspectionDateUtc descending, i.Id descending
                             select new
                             {
                                 LastUnitOdometerKm = ext != null ? ext.UnitOdometerKm : 0m
                             })
            .FirstOrDefaultAsync(ct);

        int.TryParse(tire.CurrentPosition, out var posNum);

        return Result<TireLastSnapshotLegacyDto>.Success(new TireLastSnapshotLegacyDto(
            tire.Id,
            tire.EconomicNumber,
            tire.SerialNumber,
            tire.Status,
            tire.CurrentUnitId,
            tire.CurrentUnitEconomicNumber,
            posNum,
            tire.CurrentTreadDepthMm,
            tire.CurrentPressurePsi,
            lastExt?.LastUnitOdometerKm ?? 0m,
            tire.AccumulatedKilometers));
    }

    public async Task<Result<IReadOnlyList<TireInspectionLegacyDetailDto>>> ListTireInspectionsLegacyAsync(
        int companyId,
        int? unitId = null,
        int? tireId = null,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TireInspectionLegacyDetailDto>>.Failure("Empresa requerida.");

        var query = from i in _dbContext.TireLifecycleInspections.IgnoreQueryFilters()
                    join t in _dbContext.TireMasters.IgnoreQueryFilters()
                        on i.TireId equals t.Id into tireGroup
                    from t in tireGroup.DefaultIfEmpty()
                    join e in _dbContext.TireInspectionLegacyExtensions.IgnoreQueryFilters()
                        on i.Id equals e.TireLifecycleInspectionId into extGroup
                    from ext in extGroup.DefaultIfEmpty()
                    where i.CompanyId == companyId && !i.IsDeleted
                    select new { Inspection = i, Tire = t, Ext = ext };

        if (unitId.HasValue && unitId.Value > 0)
            query = query.Where(x => x.Inspection.UnitId == unitId.Value);

        if (tireId.HasValue && tireId.Value > 0)
            query = query.Where(x => x.Inspection.TireId == tireId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.Inspection.TireEconomicNumber.Contains(term)
                || x.Inspection.UnitEconomicNumber.Contains(term)
                || x.Inspection.InspectorName.Contains(term));
        }

        var rows = await query
            .OrderByDescending(x => x.Inspection.InspectionDateUtc)
            .ThenByDescending(x => x.Inspection.Id)
            .Take(200)
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireInspectionLegacyDetailDto>>.Success(
            rows.Select(r => MapInspectionLegacyDto(r.Inspection, r.Ext, r.Tire?.Status ?? string.Empty)).ToList());
    }

    public async Task<Result<TireInspectionLegacyDetailDto>> GetTireInspectionLegacyByIdAsync(
        int companyId,
        int inspectionId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TireInspectionLegacyDetailDto>.Failure("Empresa requerida.");

        var row = await (from i in _dbContext.TireLifecycleInspections.IgnoreQueryFilters()
                         join t in _dbContext.TireMasters.IgnoreQueryFilters()
                            on i.TireId equals t.Id into tireGroup
                         from t in tireGroup.DefaultIfEmpty()
                         join e in _dbContext.TireInspectionLegacyExtensions.IgnoreQueryFilters()
                            on i.Id equals e.TireLifecycleInspectionId into extGroup
                         from ext in extGroup.DefaultIfEmpty()
                         where i.CompanyId == companyId && !i.IsDeleted && i.Id == inspectionId
                         select new { Inspection = i, Tire = t, Ext = ext })
            .FirstOrDefaultAsync(ct);

        if (row == null)
            return Result<TireInspectionLegacyDetailDto>.Failure("Inspección de llanta no encontrada.");

        return Result<TireInspectionLegacyDetailDto>.Success(
            MapInspectionLegacyDto(row.Inspection, row.Ext, row.Tire?.Status ?? string.Empty));
    }

    public async Task<Result<string>> DeleteTireInspectionLegacyAsync(
        int companyId,
        int inspectionId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || inspectionId <= 0)
            return Result<string>.Failure("No se ha podido eliminar la inspeccion, por favor intentelo de nuevo o llame a soporte");

        var inspection = await _dbContext.TireLifecycleInspections
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(i => i.Id == inspectionId && i.CompanyId == companyId && !i.IsDeleted, ct);
        if (inspection == null)
            return Result<string>.Failure("No se ha podido eliminar la inspeccion, por favor intentelo de nuevo o llame a soporte");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        inspection.IsDeleted = true;
        inspection.DeletedAtUtc = now;
        inspection.DeletedBy = actor;
        inspection.UpdatedAtUtc = now;
        inspection.UpdatedBy = actor;

        var ext = await _dbContext.TireInspectionLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.TireLifecycleInspectionId == inspectionId && e.CompanyId == companyId && !e.IsDeleted, ct);
        if (ext != null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
            ext.LegacyStatus = "INACTIVO";
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Se ha eliminado la inspeccion con exito");
    }

    private static TireInspectionLegacyDetailDto MapInspectionLegacyDto(
        TireLifecycleInspection i,
        TireInspectionLegacyExtension? ext,
        string tireStatus)
    {
        int.TryParse(i.PositionCode, out var fallbackPos);
        return new TireInspectionLegacyDetailDto(
            i.Id,
            i.CompanyId,
            i.TireId,
            i.TireEconomicNumber,
            i.UnitId,
            i.UnitEconomicNumber,
            ext?.MovementType ?? "INSPECCION",
            ext?.PositionNumber ?? fallbackPos,
            ext?.DepthValue ?? i.AverageDepthMm,
            i.PressurePsi,
            ext?.UnitOdometerKm ?? 0m,
            ext?.TireOdometerKm ?? 0m,
            ext?.KilometersTraveled ?? 0m,
            ext?.BranchId,
            ext?.WarehouseId,
            i.DamageTypeId,
            ext?.InspectorEmployeeId,
            i.InspectorName,
            ext?.OperatorEmployeeId,
            ext?.ProviderId,
            ext?.ProviderName ?? string.Empty,
            i.DamageNotes,
            i.InspectionDateUtc,
            tireStatus);
    }
}
