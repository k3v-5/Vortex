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
    private static readonly string[] ValidBoxInspectionSections = ["IZQ", "DER", "VDEL", "VTRA", "VINT"];

    public async Task<Result<BoxInspectionCatalogsLegacyDto>> GetBoxInspectionCatalogsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<BoxInspectionCatalogsLegacyDto>.Failure("Empresa requerida.");

        var brands = await _context.TireBrands
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(b => (b.CompanyId == companyId || b.CompanyId == 0) && b.IsActive && !b.IsDeleted)
            .OrderBy(b => b.Name)
            .Select(b => new BoxInspectionCatalogOptionDto(b.Id, b.BrandCode, b.Name, "TIRE_BRAND"))
            .ToListAsync(ct);

        var sizes = await _context.TireSizes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(s => (s.CompanyId == companyId || s.CompanyId == 0) && s.IsActive && !s.IsDeleted)
            .OrderBy(s => s.SizeCode)
            .Select(s => new BoxInspectionCatalogOptionDto(s.Id, s.SizeCode, s.SizeCode, "TIRE_SIZE"))
            .ToListAsync(ct);

        var damages = await _context.TrailerInterchangeDamageCatalogItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted)
            .OrderBy(d => d.DamageName)
            .Select(d => new BoxInspectionCatalogOptionDto(d.Id, d.Section, d.DamageName, "DAMAGE_TYPE"))
            .ToListAsync(ct);

        return Result<BoxInspectionCatalogsLegacyDto>.Success(
            new BoxInspectionCatalogsLegacyDto(brands, sizes, damages));
    }

    public async Task<Result<IReadOnlyList<TrailerBoxInspectionSummaryItemDto>>> ListBoxInspectionsLegacyAsync(
        int companyId,
        string? filter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TrailerBoxInspectionSummaryItemDto>>.Failure("Empresa requerida.");

        var query = from ext in _context.TrailerBoxInspectionLegacyExtensions.IgnoreQueryFilters().AsNoTracking()
                    join parent in _context.TrailerInterchangeRecords.IgnoreQueryFilters().AsNoTracking()
                        on ext.TrailerInterchangeRecordId equals parent.Id
                    where ext.CompanyId == companyId && !ext.IsDeleted && !parent.IsDeleted
                    select new { ext, parent };

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLowerInvariant();
            query = query.Where(x =>
                x.parent.InterchangeFolio.ToLower().Contains(term) ||
                x.parent.TrailerNumber.ToLower().Contains(term) ||
                x.parent.TractorEconomicNumber.ToLower().Contains(term) ||
                x.parent.DriverFullName.ToLower().Contains(term) ||
                x.ext.BeneficiaryClientName.ToLower().Contains(term));
        }

        var rows = await query
            .OrderByDescending(x => x.ext.InspectionDateTimeUtc)
            .ToListAsync(ct);

        var parentIds = rows.Select(r => r.parent.Id).ToList();
        var tireCounts = await _context.TrailerBoxInspectionTireItems
            .IgnoreQueryFilters().AsNoTracking()
            .Where(t => parentIds.Contains(t.TrailerInterchangeRecordId) && !t.IsDeleted)
            .GroupBy(t => t.TrailerInterchangeRecordId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.Key, g => g.Count, ct);

        var slotCounts = await _context.TrailerBoxInspectionSlotMediaItems
            .IgnoreQueryFilters().AsNoTracking()
            .Where(s => parentIds.Contains(s.TrailerInterchangeRecordId) && !s.IsDeleted)
            .GroupBy(s => s.TrailerInterchangeRecordId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.Key, g => g.Count, ct);

        var list = rows.Select(x => new TrailerBoxInspectionSummaryItemDto(
            x.parent.Id,
            x.parent.CompanyId,
            x.parent.InterchangeFolio,
            x.ext.DirectionType,
            x.ext.LegacyStatus,
            x.parent.TrailerNumber,
            x.parent.TractorEconomicNumber,
            x.parent.DriverFullName,
            x.ext.BeneficiaryClientName,
            x.ext.InspectionDateTimeUtc,
            tireCounts.GetValueOrDefault(x.parent.Id),
            slotCounts.GetValueOrDefault(x.parent.Id))).ToList();

        return Result<IReadOnlyList<TrailerBoxInspectionSummaryItemDto>>.Success(list);
    }

    public async Task<Result<TrailerBoxInspectionLegacyDto>> GetBoxInspectionByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<TrailerBoxInspectionLegacyDto>.Failure("Inspección de caja inválida.");

        var parent = await _context.TrailerInterchangeRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id && i.CompanyId == companyId && !i.IsDeleted, ct);

        if (parent == null)
            return Result<TrailerBoxInspectionLegacyDto>.Failure($"Inspección de caja {id} no encontrada.");

        return Result<TrailerBoxInspectionLegacyDto>.Success(await BuildBoxInspectionDtoAsync(parent, string.Empty, ct));
    }

    public async Task<Result<TrailerBoxInspectionLegacyDto>> SaveBoxInspectionLegacyAsync(
        int companyId,
        SaveTrailerBoxInspectionLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TrailerBoxInspectionLegacyDto>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.TrailerNumber))
            return Result<TrailerBoxInspectionLegacyDto>.Failure("[SETINTCAJ01] El número económico de la caja es requerido.");

        var tires = request.Tires ?? [];
        if (tires.Any(t => t.PositionNumber < 1 || t.PositionNumber > 8))
            return Result<TrailerBoxInspectionLegacyDto>.Failure("[SETINLLA01] La posición de llanta debe estar entre 1 y 8.");

        var slots = request.Slots ?? [];
        foreach (var slot in slots)
        {
            var refNorm = (slot.SectionReference ?? string.Empty).Trim().ToUpperInvariant();
            if (!ValidBoxInspectionSections.Contains(refNorm) || slot.PositionNumber < 1 || slot.PositionNumber > 4)
                return Result<TrailerBoxInspectionLegacyDto>.Failure("[SETINTCAJ01] Referencia (IZQ/DER/VDEL/VTRA/VINT) o posición (1..4) de daño inválida.");
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        var direction = string.IsNullOrWhiteSpace(request.DirectionType) ? "ENTRADA" : request.DirectionType.Trim().ToUpperInvariant();
        var legacyStatus = string.IsNullOrWhiteSpace(request.LegacyStatus) ? "ACTIVO" : request.LegacyStatus.Trim().ToUpperInvariant();

        TrailerInterchangeRecord? parent = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            parent = await _context.TrailerInterchangeRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(i => i.Id == request.Id.Value && i.CompanyId == companyId && !i.IsDeleted, ct);

            if (parent == null)
                return Result<TrailerBoxInspectionLegacyDto>.Failure($"[SETINTCAJ01] Inspección de caja {request.Id.Value} no encontrada.");
        }

        var lineOwnerId = await ResolveTrailerLineOwnerIdAsync(companyId, request.TrailerLineOwnerId, actor, ct);
        if (parent == null)
        {
            parent = new TrailerInterchangeRecord
            {
                CompanyId = companyId,
                InterchangeFolio = $"EIR-CAJA-{now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                TrailerLineOwnerId = lineOwnerId,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.TrailerInterchangeRecords.Add(parent);
        }

        parent.InterchangeType = direction == "SALIDA" ? "SALIDA_PATIO" : "ENTRADA_PATIO";
        parent.InterchangeDateUtc = request.InspectionDateTimeUtc ?? now;
        parent.TrailerNumber = request.TrailerNumber.Trim().ToUpperInvariant();
        parent.PlateNumber = request.PlateNumber?.Trim().ToUpperInvariant() ?? string.Empty;
        parent.TractorId = request.TractorUnitId;
        parent.TractorEconomicNumber = request.TractorEconomicNumber?.Trim().ToUpperInvariant() ?? string.Empty;
        parent.DriverId = request.OperatorId;
        parent.DriverFullName = request.OperatorName?.Trim() ?? string.Empty;
        parent.SealNumber1 = request.SealCode?.Trim() ?? string.Empty;
        parent.InspectorName = actor;
        parent.Status = legacyStatus;
        parent.Notes = request.GeneralComments?.Trim();
        parent.HasPreExistingDamage = slots.Count > 0 || tires.Any(t => t.HasDamage);
        parent.TotalDamagesCount = slots.Count + tires.Count(t => t.HasDamage);
        parent.UpdatedAtUtc = now;
        parent.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        var ext = await _context.TrailerBoxInspectionLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.TrailerInterchangeRecordId == parent.Id && !e.IsDeleted, ct);

        if (ext == null)
        {
            ext = new TrailerBoxInspectionLegacyExtension
            {
                CompanyId = companyId,
                TrailerInterchangeRecordId = parent.Id,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.TrailerBoxInspectionLegacyExtensions.Add(ext);
        }

        ext.LegacyStatus = legacyStatus;
        ext.DirectionType = direction;
        ext.BeneficiaryClientId = request.BeneficiaryClientId;
        ext.BeneficiaryClientName = request.BeneficiaryClientName?.Trim() ?? string.Empty;
        ext.TractorUnitId = request.TractorUnitId;
        ext.TrailerUnitId = request.TrailerUnitId;
        ext.TrailerBrand = request.TrailerBrand?.Trim().ToUpperInvariant() ?? string.Empty;
        ext.TrailerSerialNumber = request.TrailerSerialNumber?.Trim().ToUpperInvariant() ?? string.Empty;
        ext.SealCode = request.SealCode?.Trim() ?? string.Empty;
        ext.MileageKm = request.MileageKm ?? 0m;
        ext.FuelLevel = request.FuelLevel ?? 0m;
        ext.ThermoKingHours = request.ThermoKingHours ?? 0m;
        ext.ThermoKingTemperature = request.ThermoKingTemperature ?? 0m;
        ext.InspectionDateTimeUtc = request.InspectionDateTimeUtc ?? now;
        ext.GeneralComments = request.GeneralComments?.Trim() ?? string.Empty;
        ext.UpdatedAtUtc = now;
        ext.UpdatedBy = actor;

        await SyncBoxInspectionTiresAndSlotsAsync(
            companyId, parent.Id, request.Tires, request.Slots, actor, now, ct);

        await _context.SaveChangesAsync(ct);
        return Result<TrailerBoxInspectionLegacyDto>.Success(
            await BuildBoxInspectionDtoAsync(parent, "Inspección de caja guardada correctamente.", ct));
    }
}
