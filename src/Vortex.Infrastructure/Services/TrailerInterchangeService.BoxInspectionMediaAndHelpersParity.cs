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

public partial class TrailerInterchangeService
{
    public async Task<Result<string>> DeleteBoxInspectionSlotMediaLegacyAsync(
        int companyId,
        int inspectionId,
        string sectionReference,
        int positionNumber,
        string user,
        CancellationToken ct = default)
    {
        var refNorm = (sectionReference ?? string.Empty).Trim().ToUpperInvariant();
        if (!ValidBoxInspectionSections.Contains(refNorm) || positionNumber < 1 || positionNumber > 4)
            return Result<string>.Failure("[DEL01] Referencia o posición inválida.");

        var slots = await _context.TrailerBoxInspectionSlotMediaItems
            .IgnoreQueryFilters()
            .Where(s => s.CompanyId == companyId &&
                        s.TrailerInterchangeRecordId == inspectionId &&
                        s.SectionReference == refNorm &&
                        s.PositionNumber == positionNumber &&
                        !s.IsDeleted)
            .ToListAsync(ct);

        if (slots.Count == 0)
            return Result<string>.Failure("No se encontró evidencia fotográfica para esa posición.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        foreach (var s in slots)
        {
            s.IsDeleted = true;
            s.DeletedAtUtc = now;
            s.DeletedBy = actor;
        }
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Documento eliminado correctamente.");
    }

    public async Task<Result<string>> DeleteBoxInspectionLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("[DEL01] Debe seleccionar una inspección válida para eliminar.");

        var parent = await _context.TrailerInterchangeRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(i => i.Id == id && i.CompanyId == companyId && !i.IsDeleted, ct);

        if (parent == null)
            return Result<string>.Failure($"[DEL01] Inspección de caja {id} no encontrada.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        parent.IsDeleted = true;
        parent.DeletedAtUtc = now;
        parent.DeletedBy = actor;
        parent.Status = "INACTIVO";

        var ext = await _context.TrailerBoxInspectionLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.TrailerInterchangeRecordId == id && !e.IsDeleted, ct);
        if (ext != null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Inspección eliminada correctamente.");
    }

    private async Task SyncBoxInspectionTiresAndSlotsAsync(
        int companyId,
        int parentId,
        IReadOnlyList<BoxInspectionTirePositionRequest>? tires,
        IReadOnlyList<BoxInspectionSlotMediaRequest>? slots,
        string actor,
        DateTime now,
        CancellationToken ct)
    {
        if (tires != null)
        {
            var oldTires = await _context.TrailerBoxInspectionTireItems
                .IgnoreQueryFilters()
                .Where(t => t.TrailerInterchangeRecordId == parentId && !t.IsDeleted)
                .ToListAsync(ct);
            foreach (var old in oldTires)
            {
                old.IsDeleted = true;
                old.DeletedAtUtc = now;
                old.DeletedBy = actor;
            }
            foreach (var t in tires)
            {
                _context.TrailerBoxInspectionTireItems.Add(new TrailerBoxInspectionTireItem
                {
                    CompanyId = companyId,
                    TrailerInterchangeRecordId = parentId,
                    PositionNumber = t.PositionNumber,
                    TireBrandId = t.TireBrandId,
                    TireBrandName = t.TireBrandName?.Trim() ?? string.Empty,
                    TireSizeId = t.TireSizeId,
                    TireSizeCode = t.TireSizeCode?.Trim() ?? string.Empty,
                    TreadDepthMm = t.TreadDepthMm ?? 0m,
                    PressurePsi = t.PressurePsi ?? 0m,
                    RimType = t.RimType?.Trim() ?? string.Empty,
                    HasDamage = t.HasDamage,
                    Observations = t.Observations?.Trim() ?? string.Empty,
                    CreatedAtUtc = now,
                    CreatedBy = actor
                });
            }
        }

        if (slots == null) return;

        var oldSlots = await _context.TrailerBoxInspectionSlotMediaItems
            .IgnoreQueryFilters()
            .Where(s => s.TrailerInterchangeRecordId == parentId && !s.IsDeleted)
            .ToListAsync(ct);
        foreach (var old in oldSlots)
        {
            old.IsDeleted = true;
            old.DeletedAtUtc = now;
            old.DeletedBy = actor;
        }
        foreach (var s in slots)
        {
            _context.TrailerBoxInspectionSlotMediaItems.Add(new TrailerBoxInspectionSlotMediaItem
            {
                CompanyId = companyId,
                TrailerInterchangeRecordId = parentId,
                SectionReference = s.SectionReference.Trim().ToUpperInvariant(),
                PositionNumber = s.PositionNumber,
                DamageTypeId = s.DamageTypeId,
                DamageTypeName = s.DamageTypeName?.Trim() ?? string.Empty,
                ImageContentOrUrl = s.ImageContentOrUrl?.Trim() ?? string.Empty,
                Comments = s.Comments?.Trim() ?? string.Empty,
                CreatedAtUtc = now,
                CreatedBy = actor
            });
        }
    }

    private async Task<int> ResolveTrailerLineOwnerIdAsync(int companyId, int? requestedId, string actor, CancellationToken ct)
    {
        if (requestedId is > 0)
        {
            var exists = await _context.TrailerLineOwners
                .IgnoreQueryFilters().AsNoTracking()
                .AnyAsync(l => l.Id == requestedId.Value && l.CompanyId == companyId && !l.IsDeleted, ct);
            if (exists) return requestedId.Value;
        }

        var existingId = await _context.TrailerLineOwners
            .IgnoreQueryFilters().AsNoTracking()
            .Where(l => l.CompanyId == companyId && !l.IsDeleted)
            .Select(l => l.Id)
            .FirstOrDefaultAsync(ct);
        if (existingId > 0) return existingId;

        var fallback = new TrailerLineOwner
        {
            CompanyId = companyId,
            LineCode = "PROPIA",
            LineName = "Flota Propia",
            ScacCode = "PROP",
            Country = "MX",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };
        _context.TrailerLineOwners.Add(fallback);
        await _context.SaveChangesAsync(ct);
        return fallback.Id;
    }

    private async Task<TrailerBoxInspectionLegacyDto> BuildBoxInspectionDtoAsync(
        TrailerInterchangeRecord parent,
        string message,
        CancellationToken ct)
    {
        var ext = await _context.TrailerBoxInspectionLegacyExtensions
            .IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(e => e.TrailerInterchangeRecordId == parent.Id && !e.IsDeleted, ct);

        var tires = await _context.TrailerBoxInspectionTireItems
            .IgnoreQueryFilters().AsNoTracking()
            .Where(t => t.TrailerInterchangeRecordId == parent.Id && !t.IsDeleted)
            .OrderBy(t => t.PositionNumber)
            .Select(t => new BoxInspectionTirePositionDto(
                t.Id, t.PositionNumber, t.TireBrandId, t.TireBrandName, t.TireSizeId, t.TireSizeCode,
                t.TreadDepthMm, t.PressurePsi, t.RimType, t.HasDamage, t.Observations))
            .ToListAsync(ct);

        var slots = await _context.TrailerBoxInspectionSlotMediaItems
            .IgnoreQueryFilters().AsNoTracking()
            .Where(s => s.TrailerInterchangeRecordId == parent.Id && !s.IsDeleted)
            .OrderBy(s => s.SectionReference).ThenBy(s => s.PositionNumber)
            .Select(s => new BoxInspectionSlotMediaDto(
                s.Id, s.SectionReference, s.PositionNumber, s.DamageTypeId, s.DamageTypeName,
                s.ImageContentOrUrl, s.Comments))
            .ToListAsync(ct);

        return new TrailerBoxInspectionLegacyDto(
            parent.Id, parent.CompanyId, parent.InterchangeFolio,
            ext?.DirectionType ?? "ENTRADA", ext?.LegacyStatus ?? parent.Status,
            ext?.TractorUnitId ?? parent.TractorId, parent.TractorEconomicNumber,
            ext?.TrailerUnitId, parent.TrailerNumber, parent.PlateNumber,
            ext?.TrailerBrand ?? string.Empty, ext?.TrailerSerialNumber ?? string.Empty,
            parent.DriverId, parent.DriverFullName,
            ext?.BeneficiaryClientId, ext?.BeneficiaryClientName ?? string.Empty,
            parent.TrailerLineOwnerId, ext?.SealCode ?? parent.SealNumber1,
            ext?.MileageKm ?? 0m, ext?.FuelLevel ?? 0m,
            ext?.ThermoKingHours ?? 0m, ext?.ThermoKingTemperature ?? 0m,
            ext?.InspectionDateTimeUtc ?? parent.InterchangeDateUtc,
            ext?.GeneralComments ?? parent.Notes ?? string.Empty,
            tires, slots, message);
    }
}
