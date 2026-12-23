using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetUnitSpecialModesLegacyService
{
    public async Task<Result<UnitCfdiStampingLegacyDto>> GetCfdiStampingUnitAsync(
        int companyId,
        int unitId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || unitId <= 0)
            return Result<UnitCfdiStampingLegacyDto>.Failure("Empresa y unidad válidas son obligatorias.", "VALIDATION_ERROR");

        var unit = await _context.Units
            .Include(u => u.Specification)
            .Include(u => u.Insurance)
            .Include(u => u.SctInspection)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == unitId && u.CompanyId == companyId && !u.IsDeleted, ct);

        if (unit is null)
            return Result<UnitCfdiStampingLegacyDto>.Failure($"Unidad {unitId} no encontrada en la empresa {companyId}.", "NOT_FOUND");

        var ext = await _context.UnitLegacyExtendedProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.UnitId == unitId && !e.IsDeleted, ct);

        var lf = await _context.UnitLandfillAndFuelProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.UnitId == unitId && !x.IsDeleted, ct);

        var archiveCount = await _context.UnitDocumentAttachments
            .AsNoTracking()
            .CountAsync(d => d.CompanyId == companyId && d.UnitId == unitId && !d.IsDeleted, ct);

        return Result<UnitCfdiStampingLegacyDto>.Success(MapCfdiStampingDto(unit, ext, lf, archiveCount));
    }

    public async Task<Result<UnitCfdiStampingLegacyDto>> SaveCfdiStampingUnitAsync(
        SaveUnitCfdiStampingLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        var validation = await _cfdiValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<UnitCfdiStampingLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var assetType = request.AssetType.Trim().ToUpperInvariant();
        var sctCfg = request.SctConfiguration?.Trim().ToUpperInvariant() ?? string.Empty;

        var requireSctRule = await _context.CompanyParameterSettings
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(p => p.CompanyId == request.CompanyId && !p.IsDeleted &&
                p.ParameterKey == "VALIDA_UNIDAD_CONFIGURACION_SCT" &&
                (p.ParameterValue == "1" || p.ParameterValue.ToUpper() == "TRUE"), ct);

        if (requireSctRule && !assetType.Equals("DOLLY", StringComparison.OrdinalIgnoreCase) &&
            (string.IsNullOrWhiteSpace(sctCfg) || sctCfg == "0"))
        {
            return Result<UnitCfdiStampingLegacyDto>.Failure("Especifique la configuración SCT", "VALIDATION_ERROR");
        }

        var normalizedEco = request.EconomicNumber.Trim().ToUpperInvariant();
        var ecoConflict = await ValidateUniqueEconomicNumberAsync(request.CompanyId, normalizedEco, request.UnitId, ct);
        if (ecoConflict is not null)
            return Result<UnitCfdiStampingLegacyDto>.Failure(ecoConflict, "CONFLICT");

        var vinConflict = await ValidateSameVinLegacyAsync(request.CompanyId, request.Vin, request.UnitId, ct);
        if (vinConflict is not null)
            return Result<UnitCfdiStampingLegacyDto>.Failure(vinConflict, "CONFLICT");

        var plateConflict = await ValidatePlateUniquenessAsync(request.FrontPlate, request.UnitId, ct);
        if (plateConflict is not null)
            return Result<UnitCfdiStampingLegacyDto>.Failure(plateConflict, "CONFLICT");

        var actor = ResolveActor(request.User, user);
        var now = DateTime.UtcNow;
        Unit unit;

        if (request.UnitId > 0)
        {
            var existing = await _context.Units
                .Include(u => u.Specification)
                .Include(u => u.Insurance)
                .Include(u => u.SctInspection)
                .FirstOrDefaultAsync(u => u.Id == request.UnitId && u.CompanyId == request.CompanyId && !u.IsDeleted, ct);
            if (existing is null)
                return Result<UnitCfdiStampingLegacyDto>.Failure($"Unidad {request.UnitId} no encontrada en la empresa {request.CompanyId}.", "NOT_FOUND");
            unit = existing;
        }
        else
        {
            unit = new Unit
            {
                CompanyId = request.CompanyId,
                Brand = "ESTANDAR",
                ModelYear = now.Year,
                Status = "DISPONIBLE",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.Units.Add(unit);
        }

        unit.EconomicNumber = normalizedEco;
        unit.Vin = request.Vin.Trim().ToUpperInvariant();
        unit.Plate = request.FrontPlate.Trim().ToUpperInvariant();
        unit.UnitType = assetType;
        unit.UpdatedAtUtc = now;
        unit.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        unit.Specification ??= new UnitSpecification { UnitId = unit.Id };
        unit.Specification.SctVehicleConfiguration = string.IsNullOrWhiteSpace(sctCfg) || sctCfg == "0" ? string.Empty : sctCfg;
        unit.Specification.GrossVehicleWeightKg = request.GrossVehicleWeight;

        unit.SctInspection ??= new UnitSctInspection { UnitId = unit.Id };
        unit.SctInspection.SctPermitType = request.SctPermitType.Trim().ToUpperInvariant();
        unit.SctInspection.SctPermitNumber = request.SctPermitNumber.Trim().ToUpperInvariant();

        unit.Insurance ??= new UnitInsurance { UnitId = unit.Id };
        unit.Insurance.CivilInsuranceCompany = request.CivilInsuranceCompany.Trim();
        unit.Insurance.CivilPolicyNumber = request.CivilPolicyNumber.Trim();
        unit.Insurance.EnvironmentalInsuranceCompany = request.EnvironmentalInsuranceCompany?.Trim() ?? string.Empty;
        unit.Insurance.EnvironmentalPolicyNumber = request.EnvironmentalPolicyNumber?.Trim() ?? string.Empty;

        var ext = await _context.UnitLegacyExtendedProfiles
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.UnitId == unit.Id && !x.IsDeleted, ct);
        if (ext is null)
        {
            ext = new UnitLegacyExtendedProfile
            {
                CompanyId = request.CompanyId,
                UnitId = unit.Id,
                PreviousOperationalStatus = unit.Status,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.UnitLegacyExtendedProfiles.Add(ext);
        }

        ext.UnitSubType = request.SubType?.Trim().ToUpperInvariant() ?? string.Empty;
        ext.OwnerName = request.OwnerName.Trim();
        ext.Status = unit.Status;
        ext.UpdatedAtUtc = now;
        ext.UpdatedBy = actor;

        var lf = await _context.UnitLandfillAndFuelProfiles
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.UnitId == unit.Id && !x.IsDeleted, ct);
        if (lf is null)
        {
            lf = new UnitLandfillAndFuelProfile
            {
                CompanyId = request.CompanyId,
                UnitId = unit.Id,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.UnitLandfillAndFuelProfiles.Add(lf);
        }

        lf.EnvironmentalInsurerId = request.EnvironmentalInsurerId;
        lf.IsCfdiStampingCompliant = true;
        lf.SctConfigValidatedAtUtc = now;
        lf.UpdatedAtUtc = now;
        lf.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        var archiveCount = await _context.UnitDocumentAttachments
            .AsNoTracking()
            .CountAsync(d => d.CompanyId == request.CompanyId && d.UnitId == unit.Id && !d.IsDeleted, ct);

        return Result<UnitCfdiStampingLegacyDto>.Success(MapCfdiStampingDto(unit, ext, lf, archiveCount));
    }

    public Task<Result<string>> DeleteCfdiStampingUnitAsync(int companyId, int unitId, string user, CancellationToken ct = default) =>
        SoftDeleteUnitCoreAsync(companyId, unitId, user, "Baja desde módulo de timbrado CFDI Carta Porte", ct);

    private static UnitCfdiStampingLegacyDto MapCfdiStampingDto(
        Unit unit,
        UnitLegacyExtendedProfile? ext,
        UnitLandfillAndFuelProfile? lf,
        int archiveCount) =>
        new(
            unit.Id,
            unit.CompanyId,
            unit.EconomicNumber,
            unit.Vin,
            unit.Plate,
            unit.UnitType,
            ext?.UnitSubType,
            unit.Specification?.SctVehicleConfiguration ?? string.Empty,
            unit.SctInspection?.SctPermitType ?? string.Empty,
            unit.SctInspection?.SctPermitNumber ?? string.Empty,
            unit.Specification?.GrossVehicleWeightKg ?? 0m,
            unit.Insurance?.CivilInsuranceCompany ?? string.Empty,
            unit.Insurance?.CivilPolicyNumber ?? string.Empty,
            lf?.EnvironmentalInsurerId,
            unit.Insurance?.EnvironmentalInsuranceCompany,
            unit.Insurance?.EnvironmentalPolicyNumber,
            ext?.OwnerName,
            lf?.IsCfdiStampingCompliant ?? false,
            lf?.SctConfigValidatedAtUtc,
            archiveCount,
            unit.Status);
}
