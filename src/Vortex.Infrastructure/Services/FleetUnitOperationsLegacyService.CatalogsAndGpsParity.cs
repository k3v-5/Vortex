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

public partial class FleetUnitOperationsLegacyService
{
    public async Task<Result<IReadOnlyList<ForeignUnitLegacyDto>>> ListForeignUnitsLegacyAsync(
        int companyId,
        string? origin = null,
        string? filter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ForeignUnitLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _context.ForeignUnitLegacyCatalogs
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(f => f.CompanyId == companyId && !f.IsDeleted);

        if (!string.IsNullOrWhiteSpace(origin))
        {
            var org = origin.Trim().ToUpperInvariant();
            query = query.Where(f => f.OriginState.ToUpper() == org || f.AssetType.ToUpper() == org);
        }

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToUpperInvariant();
            query = query.Where(f =>
                f.EconomicNumber.ToUpper().Contains(term)
                || f.Vin.ToUpper().Contains(term)
                || f.FrontPlate.ToUpper().Contains(term)
                || f.AmericanCarrierLineName.ToUpper().Contains(term));
        }

        var rows = await query.OrderBy(f => f.EconomicNumber).ToListAsync(ct);
        return Result<IReadOnlyList<ForeignUnitLegacyDto>>.Success(rows.Select(MapForeignUnit).ToList());
    }

    public async Task<Result<ForeignUnitLegacyDto>> GetForeignUnitLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ForeignUnitLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _context.ForeignUnitLegacyCatalogs
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(f => f.CompanyId == companyId && f.Id == id && !f.IsDeleted, ct);

        return entity is null
            ? Result<ForeignUnitLegacyDto>.Failure("Unidad extranjera no encontrada.", "NOT_FOUND")
            : Result<ForeignUnitLegacyDto>.Success(MapForeignUnit(entity));
    }

    public async Task<Result<ForeignUnitLegacyDto>> SaveForeignUnitLegacyAsync(
        SaveForeignUnitLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<ForeignUnitLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");
        if (string.IsNullOrWhiteSpace(request.EconomicNumber)
            || string.IsNullOrWhiteSpace(request.VehicleType) || request.VehicleType.Trim() == "0"
            || string.IsNullOrWhiteSpace(request.SctConfiguration) || request.SctConfiguration.Trim() == "0")
        {
            return Result<ForeignUnitLegacyDto>.Failure("Favor de llenar todos los campos requeridos", "VALIDATION_ERROR");
        }

        var eco = request.EconomicNumber.Trim().ToUpperInvariant();
        var vin = request.Vin?.Trim().ToUpperInvariant() ?? string.Empty;

        bool duplicate = await _context.ForeignUnitLegacyCatalogs
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(f => f.CompanyId == request.CompanyId && !f.IsDeleted && f.Id != request.Id
                && (f.EconomicNumber.ToUpper() == eco || (!string.IsNullOrEmpty(vin) && f.Vin.ToUpper() == vin)), ct);
        if (duplicate)
            return Result<ForeignUnitLegacyDto>.Failure("La unidad extranjera (económico o serie) ya se encuentra registrada.", "CONFLICT");

        var actor = NormalizeActor(user);
        var now = DateTime.UtcNow;
        ForeignUnitLegacyCatalogRecord entity;

        if (request.Id > 0)
        {
            var existing = await _context.ForeignUnitLegacyCatalogs
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(f => f.CompanyId == request.CompanyId && f.Id == request.Id && !f.IsDeleted, ct);
            if (existing is null)
                return Result<ForeignUnitLegacyDto>.Failure("Unidad extranjera no encontrada.", "NOT_FOUND");
            entity = existing;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new ForeignUnitLegacyCatalogRecord
            {
                CompanyId = request.CompanyId,
                AssetType = "REMOLQUE",
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.ForeignUnitLegacyCatalogs.Add(entity);
        }

        entity.UnitId = request.UnitId is > 0 ? request.UnitId : null;
        entity.EconomicNumber = eco;
        entity.BrandId = request.BrandId;
        entity.BrandName = request.BrandName?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.ModelName = request.ModelName?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.ModelYear = request.ModelYear?.Trim() ?? string.Empty;
        entity.Vin = vin;
        entity.FrontPlate = request.FrontPlate?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.VehicleType = request.VehicleType.Trim().ToUpperInvariant();
        entity.UnitSubType = request.UnitSubType?.Trim().ToUpperInvariant() ?? entity.VehicleType;
        entity.TrailerSize = request.TrailerSize?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.HourMeter = request.HourMeter;
        entity.OriginState = request.OriginState?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.AmericanCarrierLineId = request.AmericanCarrierLineId;
        entity.AmericanCarrierLineName = request.AmericanCarrierLineName?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.SctConfiguration = request.SctConfiguration.Trim().ToUpperInvariant();
        entity.UsDotNumber = request.UsDotNumber?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.McNumber = request.McNumber?.Trim().ToUpperInvariant() ?? string.Empty;

        await _context.SaveChangesAsync(ct);
        return Result<ForeignUnitLegacyDto>.Success(MapForeignUnit(entity));
    }

    public async Task<Result<string>> DeleteForeignUnitLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _context.ForeignUnitLegacyCatalogs
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(f => f.CompanyId == companyId && f.Id == id && !f.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure("Para eliminar seleccione un registro", "NOT_FOUND");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = NormalizeActor(user);
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("El registro fue Eliminado correctamente");
    }

    public async Task<Result<UnitExternalGpsLinkDto>> GetUnitExternalGpsLinkAsync(
        int companyId,
        int unitId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<UnitExternalGpsLinkDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var unit = await _context.Units
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.CompanyId == companyId && u.Id == unitId && !u.IsDeleted, ct);
        if (unit is null)
            return Result<UnitExternalGpsLinkDto>.Failure("Unidad no encontrada.", "NOT_FOUND");

        var profile = await _context.UnitLegacyExtendedProfiles
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.UnitId == unit.Id && !p.IsDeleted, ct);

        return Result<UnitExternalGpsLinkDto>.Success(new UnitExternalGpsLinkDto(
            unit.Id, unit.CompanyId, unit.EconomicNumber, unit.Vin,
            profile?.ExternalCopilotGpsId ?? string.Empty,
            profile?.UpdatedBy, profile?.UpdatedAtUtc));
    }

    public async Task<Result<UnitExternalGpsLinkDto>> SaveUnitExternalGpsLinkAsync(
        SaveUnitExternalGpsLinkRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<UnitExternalGpsLinkDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");
        if (string.IsNullOrWhiteSpace(request.ExternalCopilotGpsId))
            return Result<UnitExternalGpsLinkDto>.Failure("El campo ID GPS Externo no puede estar vacío.", "VALIDATION_ERROR");

        var unit = await _context.Units
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.CompanyId == request.CompanyId && u.Id == request.UnitId && !u.IsDeleted, ct);
        if (unit is null)
            return Result<UnitExternalGpsLinkDto>.Failure("Unidad no encontrada.", "NOT_FOUND");

        var gpsId = request.ExternalCopilotGpsId.Trim();
        bool duplicateOnOtherUnit = await _context.UnitLegacyExtendedProfiles
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(p => p.CompanyId == request.CompanyId && !p.IsDeleted
                && p.UnitId != unit.Id && p.ExternalCopilotGpsId == gpsId, ct);
        if (duplicateOnOtherUnit)
            return Result<UnitExternalGpsLinkDto>.Failure("Este ID GPS Externo ya está asignado a otra unidad.", "CONFLICT");

        var actor = NormalizeActor(user);
        var now = DateTime.UtcNow;
        var profile = await _context.UnitLegacyExtendedProfiles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.UnitId == unit.Id && !p.IsDeleted, ct);

        if (profile is null)
        {
            profile = new UnitLegacyExtendedProfile
            {
                CompanyId = unit.CompanyId,
                UnitId = unit.Id,
                PreviousOperationalStatus = unit.Status,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _context.UnitLegacyExtendedProfiles.Add(profile);
        }

        profile.ExternalCopilotGpsId = gpsId;
        profile.UpdatedBy = actor;
        profile.UpdatedAtUtc = now;
        await _context.SaveChangesAsync(ct);

        return Result<UnitExternalGpsLinkDto>.Success(new UnitExternalGpsLinkDto(
            unit.Id, unit.CompanyId, unit.EconomicNumber, unit.Vin,
            profile.ExternalCopilotGpsId, profile.UpdatedBy, profile.UpdatedAtUtc));
    }

    public async Task<Result<IReadOnlyList<ExternalGpsSatelliteOptionDto>>> PickExternalGpsSatellitesAsync(
        int companyId,
        int? id = null,
        string? alias = null,
        string? name = null,
        string? provider = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ExternalGpsSatelliteOptionDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var hardwares = await _context.GpsExternalDeviceHardwares
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(h => h.CompanyId == companyId && !h.IsDeleted)
            .Select(h => new ExternalGpsSatelliteOptionDto(
                h.Id, h.SerialNumber, h.Imei, h.ProviderName, h.UnitId, h.UnitEconomicNumber, h.InstallationDateUtc))
            .ToListAsync(ct);

        var details = await _context.UnitGpsDeviceDetails
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted)
            .Select(d => new ExternalGpsSatelliteOptionDto(
                d.Id, d.DeviceId, d.EquipmentType, d.ProviderCompany, d.UnitId, string.Empty, d.InstallationDateUtc))
            .ToListAsync(ct);

        IEnumerable<ExternalGpsSatelliteOptionDto> combined = hardwares.Concat(details);
        if (id is > 0)
            combined = combined.Where(x => x.Id == id.Value);
        if (!string.IsNullOrWhiteSpace(alias))
            combined = combined.Where(x => x.Alias.Contains(alias.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(name))
            combined = combined.Where(x => x.Name.Contains(name.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(provider))
            combined = combined.Where(x => x.Provider.Contains(provider.Trim(), StringComparison.OrdinalIgnoreCase));

        return Result<IReadOnlyList<ExternalGpsSatelliteOptionDto>>.Success(combined.ToList());
    }

    private static ForeignUnitLegacyDto MapForeignUnit(ForeignUnitLegacyCatalogRecord f) =>
        new(f.Id, f.CompanyId, f.UnitId, f.EconomicNumber, f.BrandId, f.BrandName, f.ModelName, f.ModelYear,
            f.Vin, f.FrontPlate, f.AssetType, f.VehicleType, f.UnitSubType, f.TrailerSize, f.HourMeter,
            f.OriginState, f.AmericanCarrierLineId, f.AmericanCarrierLineName, f.SctConfiguration,
            f.UsDotNumber, f.McNumber, f.Status, f.CreatedAtUtc, f.CreatedBy);
}
