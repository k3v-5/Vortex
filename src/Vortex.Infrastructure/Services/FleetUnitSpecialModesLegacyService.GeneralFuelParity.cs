using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetUnitSpecialModesLegacyService
{
    public async Task<Result<UnitGeneralFuelProfileLegacyDto>> GetUnitGeneralFuelProfileAsync(
        int companyId,
        int unitId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || unitId <= 0)
            return Result<UnitGeneralFuelProfileLegacyDto>.Failure("Empresa y unidad válidas son obligatorias.", "VALIDATION_ERROR");

        var unit = await _context.Units
            .Include(u => u.Specification)
            .Include(u => u.Telemetry)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == unitId && u.CompanyId == companyId && !u.IsDeleted, ct);
        if (unit is null)
            return Result<UnitGeneralFuelProfileLegacyDto>.Failure($"Unidad {unitId} no encontrada en la empresa {companyId}.", "NOT_FOUND");

        var ext = await _context.UnitLegacyExtendedProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.UnitId == unitId && !x.IsDeleted, ct);
        var fuel = await _context.UnitLandfillAndFuelProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.UnitId == unitId && !x.IsDeleted, ct);

        return Result<UnitGeneralFuelProfileLegacyDto>.Success(MapGeneralFuelDto(unit, ext, fuel));
    }

    public async Task<Result<UnitGeneralFuelProfileLegacyDto>> SaveUnitGeneralFuelEfficiencyAsync(
        SaveUnitGeneralFuelEfficiencyRequest request,
        string user,
        CancellationToken ct = default)
    {
        var validation = await _generalFuelValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<UnitGeneralFuelProfileLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var unit = await _context.Units
            .Include(u => u.Specification)
            .Include(u => u.Telemetry)
            .FirstOrDefaultAsync(u => u.Id == request.UnitId && u.CompanyId == request.CompanyId && !u.IsDeleted, ct);
        if (unit is null)
            return Result<UnitGeneralFuelProfileLegacyDto>.Failure($"Unidad {request.UnitId} no encontrada en la empresa {request.CompanyId}.", "NOT_FOUND");

        var actor = ResolveActor(request.User, user);
        var now = DateTime.UtcNow;

        var fuel = await _context.UnitLandfillAndFuelProfiles
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.UnitId == request.UnitId && !x.IsDeleted, ct);
        if (fuel is null)
        {
            fuel = new UnitLandfillAndFuelProfile
            {
                CompanyId = request.CompanyId,
                UnitId = request.UnitId,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.UnitLandfillAndFuelProfiles.Add(fuel);
        }

        fuel.LoadedFuelEfficiencyKmL = request.LoadedFuelEfficiencyKmL;
        fuel.EmptyFuelEfficiencyKmL = request.EmptyFuelEfficiencyKmL;
        if (request.TrailerAxleCount.HasValue)
            fuel.TrailerAxleCount = request.TrailerAxleCount.Value;
        if (request.PurchaseDateUtc.HasValue)
            fuel.PurchaseDateUtc = NormalizeUtc(request.PurchaseDateUtc);
        fuel.Status = "ACTIVO";
        fuel.UpdatedAtUtc = now;
        fuel.UpdatedBy = actor;

        if (unit.Telemetry is not null)
            unit.Telemetry.FuelEfficiencyKmPerLiter = request.LoadedFuelEfficiencyKmL;

        unit.UpdatedAtUtc = now;
        unit.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        var ext = await _context.UnitLegacyExtendedProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.UnitId == request.UnitId && !x.IsDeleted, ct);

        return Result<UnitGeneralFuelProfileLegacyDto>.Success(MapGeneralFuelDto(unit, ext, fuel));
    }

    private static UnitGeneralFuelProfileLegacyDto MapGeneralFuelDto(
        Unit unit,
        UnitLegacyExtendedProfile? ext,
        UnitLandfillAndFuelProfile? fuel) =>
        new(
            unit.Id,
            unit.CompanyId,
            unit.EconomicNumber,
            unit.Vin,
            unit.UnitType,
            ext?.UnitSubType,
            unit.Brand,
            fuel?.ModelName,
            unit.ModelYear,
            fuel?.ColorName,
            fuel?.TrailerAxleCount > 0 ? fuel.TrailerAxleCount : null,
            fuel?.TrailerAxleCount ?? 0,
            fuel?.PurchaseDateUtc,
            null,
            !string.IsNullOrWhiteSpace(ext?.ExternalCopilotGpsId) ? ext.ExternalCopilotGpsId : unit.Telemetry?.GpsProvider,
            fuel?.Observations,
            ext?.FuelType,
            fuel?.TankCount > 0 ? fuel.TankCount : null,
            unit.Specification?.FuelTankCapacityLiters ?? 0m,
            fuel?.LoadedFuelEfficiencyKmL ?? unit.Telemetry?.FuelEfficiencyKmPerLiter ?? 0m,
            fuel?.EmptyFuelEfficiencyKmL ?? 0m,
            unit.Status,
            !unit.IsDeleted && unit.Status != "BAJA");
}
