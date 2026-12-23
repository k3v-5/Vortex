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

public partial class FleetUnitSpecialModesLegacyService
{
    public async Task<Result<IReadOnlyList<UnitLandfillLegacyDto>>> ListLandfillUnitsAsync(
        int companyId,
        string? search = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<UnitLandfillLegacyDto>>.Failure("La empresa es obligatoria.", "VALIDATION_ERROR");

        var query = from u in _context.Units.AsNoTracking()
                    join lf in _context.UnitLandfillAndFuelProfiles.AsNoTracking()
                        on u.Id equals lf.UnitId
                    where u.CompanyId == companyId && !u.IsDeleted && lf.CompanyId == companyId && !lf.IsDeleted && lf.IsLandfillUnit
                    select new { u, lf };

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(x => x.u.EconomicNumber.ToUpper().Contains(term) || x.u.Vin.ToUpper().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.u.Status == st);
        }

        var rows = await query.OrderBy(x => x.u.EconomicNumber).ToListAsync(ct);
        var extMap = await _context.UnitLegacyExtendedProfiles
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted)
            .ToDictionaryAsync(e => e.UnitId, ct);

        var items = rows.Select(r =>
        {
            extMap.TryGetValue(r.u.Id, out var ext);
            return MapLandfillDto(r.u, r.lf, ext);
        }).ToList();

        return Result<IReadOnlyList<UnitLandfillLegacyDto>>.Success(items);
    }

    public async Task<Result<UnitLandfillLegacyDto>> GetLandfillUnitByIdAsync(
        int companyId,
        int unitId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || unitId <= 0)
            return Result<UnitLandfillLegacyDto>.Failure("Empresa y unidad válidas son obligatorias.", "VALIDATION_ERROR");

        var unit = await _context.Units
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == unitId && u.CompanyId == companyId && !u.IsDeleted, ct);
        if (unit is null)
            return Result<UnitLandfillLegacyDto>.Failure($"Unidad {unitId} no encontrada en la empresa {companyId}.", "NOT_FOUND");

        var lf = await _context.UnitLandfillAndFuelProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.UnitId == unitId && !x.IsDeleted, ct);
        if (lf is null || !lf.IsLandfillUnit)
            return Result<UnitLandfillLegacyDto>.Failure($"Unidad de relleno sanitario {unitId} no encontrada.", "NOT_FOUND");

        var ext = await _context.UnitLegacyExtendedProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.UnitId == unitId && !e.IsDeleted, ct);

        return Result<UnitLandfillLegacyDto>.Success(MapLandfillDto(unit, lf, ext));
    }

    public async Task<Result<UnitLandfillLegacyDto>> SaveLandfillUnitAsync(
        SaveUnitLandfillLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        var validation = await _landfillValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<UnitLandfillLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var normalizedEco = request.EconomicNumber.Trim().ToUpperInvariant();
        var ecoConflict = await ValidateUniqueEconomicNumberAsync(request.CompanyId, normalizedEco, request.UnitId, ct);
        if (ecoConflict is not null)
            return Result<UnitLandfillLegacyDto>.Failure(ecoConflict, "CONFLICT");

        var vinConflict = await ValidateSameVinLegacyAsync(request.CompanyId, request.Vin, request.UnitId, ct);
        if (vinConflict is not null)
            return Result<UnitLandfillLegacyDto>.Failure(vinConflict, "CONFLICT");

        var plateConflict = await ValidatePlateUniquenessAsync(request.FrontPlate, request.UnitId, ct);
        if (plateConflict is not null)
            return Result<UnitLandfillLegacyDto>.Failure(plateConflict, "CONFLICT");

        var actor = ResolveActor(request.User, user);
        var now = DateTime.UtcNow;
        Unit unit;

        if (request.UnitId > 0)
        {
            var found = await _context.Units
                .FirstOrDefaultAsync(u => u.Id == request.UnitId && u.CompanyId == request.CompanyId && !u.IsDeleted, ct);
            if (found is null)
                return Result<UnitLandfillLegacyDto>.Failure($"Unidad {request.UnitId} no encontrada en la empresa {request.CompanyId}.", "NOT_FOUND");
            unit = found;
        }
        else
        {
            unit = new Unit
            {
                CompanyId = request.CompanyId,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.Units.Add(unit);
        }

        unit.EconomicNumber = normalizedEco;
        unit.Vin = request.Vin?.Trim().ToUpperInvariant() ?? string.Empty;
        unit.Plate = request.FrontPlate?.Trim().ToUpperInvariant() ?? string.Empty;
        unit.Brand = string.IsNullOrWhiteSpace(request.Brand) ? "RELLENO" : request.Brand.Trim();
        unit.ModelYear = request.ModelYear > 0 ? request.ModelYear : DateTime.UtcNow.Year;
        unit.UnitType = request.AssetType.Trim().ToUpperInvariant();
        unit.Status = request.IsInWorkshop ? "TALLER" : "DISPONIBLE";
        unit.UpdatedAtUtc = now;
        unit.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        var ext = await _context.UnitLegacyExtendedProfiles
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.UnitId == unit.Id && !x.IsDeleted, ct);
        if (ext is null)
        {
            ext = new UnitLegacyExtendedProfile
            {
                CompanyId = request.CompanyId,
                UnitId = unit.Id,
                PreviousOperationalStatus = "DISPONIBLE",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.UnitLegacyExtendedProfiles.Add(ext);
        }

        ext.UnitSubType = request.SubType?.Trim().ToUpperInvariant() ?? string.Empty;
        ext.UnitCategory = request.UnitClass.Trim().ToUpperInvariant();
        if (!request.IsInWorkshop)
            ext.PreviousOperationalStatus = "DISPONIBLE";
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

        lf.IsLandfillUnit = true;
        lf.BusinessLineId = request.BusinessLineId;
        lf.UsesFleetCategory = request.UsesFleetCategory;
        lf.LandfillPermitCode = request.LandfillPermitCode?.Trim();
        lf.ModelName = request.Model.Trim();
        lf.ColorName = request.Color?.Trim();
        lf.Observations = request.Description?.Trim();
        lf.BajaType = request.BajaType?.Trim();
        lf.BajaDateUtc = NormalizeUtc(request.BajaDateUtc);
        lf.BajaComment = request.BajaComment?.Trim();
        lf.Status = request.IsInWorkshop ? "TALLER" : "ACTIVO";
        lf.UpdatedAtUtc = now;
        lf.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<UnitLandfillLegacyDto>.Success(MapLandfillDto(unit, lf, ext));
    }

    public async Task<Result<UnitLandfillLegacyDto>> ToggleLandfillWorkshopStatusAsync(
        int companyId,
        int unitId,
        bool isInWorkshop,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || unitId <= 0)
            return Result<UnitLandfillLegacyDto>.Failure("Empresa y unidad válidas son obligatorias.", "VALIDATION_ERROR");

        var unit = await _context.Units
            .FirstOrDefaultAsync(u => u.Id == unitId && u.CompanyId == companyId && !u.IsDeleted, ct);
        if (unit is null)
            return Result<UnitLandfillLegacyDto>.Failure($"Unidad {unitId} no encontrada en la empresa {companyId}.", "NOT_FOUND");

        var lf = await _context.UnitLandfillAndFuelProfiles
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.UnitId == unitId && !x.IsDeleted && x.IsLandfillUnit, ct);
        if (lf is null)
            return Result<UnitLandfillLegacyDto>.Failure($"Unidad de relleno sanitario {unitId} no encontrada.", "NOT_FOUND");

        var actor = ResolveActor(user, "SYSTEM");
        var now = DateTime.UtcNow;
        var ext = await _context.UnitLegacyExtendedProfiles
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.UnitId == unitId && !e.IsDeleted, ct);

        string nextStatus;
        if (isInWorkshop)
        {
            if (ext is not null && !string.Equals(unit.Status, "TALLER", StringComparison.OrdinalIgnoreCase))
                ext.PreviousOperationalStatus = unit.Status;
            nextStatus = "TALLER";
        }
        else
        {
            var prev = ext?.PreviousOperationalStatus;
            nextStatus = string.IsNullOrWhiteSpace(prev) || prev == "TALLER" ? "DISPONIBLE" : prev;
        }

        unit.Status = nextStatus;
        unit.UpdatedAtUtc = now;
        unit.UpdatedBy = actor;
        lf.Status = isInWorkshop ? "TALLER" : "ACTIVO";
        lf.UpdatedAtUtc = now;
        lf.UpdatedBy = actor;
        if (ext is not null)
        {
            ext.Status = nextStatus;
            ext.UpdatedAtUtc = now;
            ext.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<UnitLandfillLegacyDto>.Success(MapLandfillDto(unit, lf, ext));
    }

    public Task<Result<string>> DeleteLandfillUnitAsync(int companyId, int unitId, string user, CancellationToken ct = default) =>
        SoftDeleteUnitCoreAsync(companyId, unitId, user, "Baja de unidad de relleno sanitario", ct);

    public async Task<Result<string>> DeleteLandfillUnitAttachmentAsync(
        int companyId,
        int unitId,
        int attachmentId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || unitId <= 0 || attachmentId <= 0)
            return Result<string>.Failure("Identificadores inválidos.", "VALIDATION_ERROR");

        var doc = await _context.UnitDocumentAttachments
            .FirstOrDefaultAsync(d => d.Id == attachmentId && d.CompanyId == companyId && d.UnitId == unitId && !d.IsDeleted, ct);
        if (doc is null)
            return Result<string>.Failure($"Documento adjunto {attachmentId} no encontrado.", "NOT_FOUND");

        doc.IsDeleted = true;
        doc.IsActive = false;
        doc.DeletedAtUtc = DateTime.UtcNow;
        doc.DeletedBy = ResolveActor(user, "SYSTEM");
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Documento eliminado correctamente.");
    }

    private static UnitLandfillLegacyDto MapLandfillDto(Unit u, UnitLandfillAndFuelProfile lf, UnitLegacyExtendedProfile? ext) =>
        new(
            u.Id,
            u.CompanyId,
            u.EconomicNumber,
            u.Vin,
            u.Plate,
            u.UnitType,
            ext?.UnitSubType,
            ext?.UnitCategory,
            u.Brand,
            lf.ModelName,
            u.ModelYear,
            lf.ColorName,
            lf.Observations,
            lf.BusinessLineId,
            lf.UsesFleetCategory,
            lf.LandfillPermitCode,
            string.Equals(u.Status, "TALLER", StringComparison.OrdinalIgnoreCase),
            lf.BajaType,
            lf.BajaDateUtc,
            lf.LastBajaDateUtc,
            lf.BajaComment,
            u.Status);
}
