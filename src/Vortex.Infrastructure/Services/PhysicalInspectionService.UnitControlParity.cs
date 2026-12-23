using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.PhysicalInspection;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PhysicalInspectionService
{
    public async Task<Result<UnitControlTireCatalogsDto>> GetUnitControlTireCatalogsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<UnitControlTireCatalogsDto>.Failure("Empresa requerida.");

        var damages = await _dbContext.TireDamageTypes
            .AsNoTracking()
            .Where(d => (d.CompanyId == companyId || d.CompanyId == 0) && d.IsActive && !d.IsDeleted)
            .OrderBy(d => d.Name)
            .Select(d => new UnitControlTireCatalogItemDto(d.Id, d.DamageCode, d.Name, "DAMAGE"))
            .ToListAsync(ct);

        var rims = await _dbContext.CommercialPricingLookupItems
            .AsNoTracking()
            .Where(l => (l.CompanyId == companyId || l.CompanyId == 0) && l.LookupType == "RIM_TYPE" && l.IsActive && !l.IsDeleted)
            .OrderBy(l => l.Name)
            .Select(l => new UnitControlTireCatalogItemDto(l.Id, l.Code, l.Name, "RIM_TYPE"))
            .ToListAsync(ct);

        return Result<UnitControlTireCatalogsDto>.Success(new UnitControlTireCatalogsDto(damages, rims));
    }

    public async Task<Result<UnitControlInspectionLegacyDto>> GetUnitControlInspectionByIdLegacyAsync(
        int companyId,
        int idInspeccion,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<UnitControlInspectionLegacyDto>.Failure("Empresa requerida.");

        var inspection = await _dbContext.Nom068PhysicalMechanicalInspections
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == idInspeccion && i.CompanyId == companyId && !i.IsDeleted, ct);

        if (inspection == null)
        {
            return Result<UnitControlInspectionLegacyDto>.Failure(
                "Se detecto un error al recuperar datos de la cabecera.");
        }

        return Result<UnitControlInspectionLegacyDto>.Success(await BuildUnitControlDtoAsync(inspection, string.Empty, ct));
    }

    public async Task<Result<UnitControlInspectionLegacyDto>> SaveUnitControlInspectionLegacyAsync(
        int companyId,
        SaveUnitControlInspectionLegacyRequest request,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<UnitControlInspectionLegacyDto>.Failure("Empresa requerida.");

        if (request.IdUnidad <= 0 || string.IsNullOrWhiteSpace(request.NoEconomico))
            return Result<UnitControlInspectionLegacyDto>.Failure("La unidad es obligatoria.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        Nom068PhysicalMechanicalInspection? inspection = null;
        if (request.IdInspeccion > 0)
        {
            inspection = await _dbContext.Nom068PhysicalMechanicalInspections
                .FirstOrDefaultAsync(i => i.Id == request.IdInspeccion && i.CompanyId == companyId && !i.IsDeleted, ct);
        }

        if (inspection == null)
        {
            inspection = new Nom068PhysicalMechanicalInspection
            {
                CompanyId = companyId,
                InspectionFolio = $"INSP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                ExpirationDateUtc = DateTime.UtcNow.AddMonths(6),
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.Nom068PhysicalMechanicalInspections.Add(inspection);
        }

        inspection.InspectionFormatId = request.IdFormatoInspeccion > 0 ? request.IdFormatoInspeccion : 2;
        inspection.UnitId = request.IdUnidad;
        inspection.UnitEconomicNumber = request.NoEconomico.Trim();
        inspection.LicensePlate = request.Placa?.Trim() ?? string.Empty;
        inspection.Trailer1Id = request.IdRemolque;
        inspection.Trailer1Number = request.NoRemolque?.Trim();
        inspection.OperatorId = request.IdOperador > 0 ? request.IdOperador : null;
        inspection.OperatorName = request.NombreOperador?.Trim() ?? string.Empty;
        inspection.InspectorUserId = request.IdSupervisor;
        inspection.InspectorName = request.NombreInspector?.Trim() ?? string.Empty;
        inspection.InspectionDateUtc = request.Fecha == default ? DateTime.UtcNow : request.Fecha.ToUniversalTime();
        inspection.OdometerKm = request.Odometro;
        inspection.UpdatedBy = actor;
        inspection.UpdatedAtUtc = DateTime.UtcNow;

        var badCount = request.Details?.Count(d => d.Mala) ?? 0;
        inspection.MinorDefectsCount = badCount;
        inspection.OverallResult = badCount > 0 ? InspectionOverallResult.PassedWithObservations : InspectionOverallResult.Passed;
        inspection.InspectionSignatureSha256 = ComputeSha256($"{companyId}|{inspection.UnitId}|{inspection.OdometerKm}|{inspection.InspectionDateUtc:O}");

        await _dbContext.SaveChangesAsync(ct);

        await SyncUnitControlChecklistItemsAsync(companyId, inspection.Id, request.Details, actor, ct);
        await SyncUnitControlTiresAsync(companyId, inspection.Id, 1, request.IdUnidad, request.TractorTires, actor, ct);
        if (request.IdRemolque.HasValue && request.IdRemolque.Value > 0)
            await SyncUnitControlTiresAsync(companyId, inspection.Id, 2, request.IdRemolque.Value, request.TrailerTires, actor, ct);

        await _dbContext.SaveChangesAsync(ct);

        return Result<UnitControlInspectionLegacyDto>.Success(
            await BuildUnitControlDtoAsync(inspection, "¡Se agrego correctamente la Inspeccion!", ct));
    }

    private async Task SyncUnitControlChecklistItemsAsync(
        int companyId,
        int inspectionId,
        List<UnitControlInspectionItemInput>? items,
        string actor,
        CancellationToken ct)
    {
        if (items == null) return;

        var existing = await _dbContext.PhysicalInspectionChecklistItems
            .Where(x => x.CompanyId == companyId && x.PhysicalMechanicalInspectionId == inspectionId && !x.IsDeleted)
            .ToListAsync(ct);

        foreach (var e in existing)
        {
            e.IsDeleted = true;
            e.DeletedBy = actor;
            e.DeletedAtUtc = DateTime.UtcNow;
        }

        foreach (var row in items)
        {
            if (!row.Buena && !row.Mala && string.IsNullOrEmpty(row.Observaciones))
                continue;

            _dbContext.PhysicalInspectionChecklistItems.Add(new PhysicalInspectionChecklistItem
            {
                CompanyId = companyId,
                PhysicalMechanicalInspectionId = inspectionId,
                Category = InspectionComponentCategory.SafetyEquipment,
                ItemNumber = row.RefaccionId,
                ItemName = string.IsNullOrWhiteSpace(row.ItemName) ? $"Refacción #{row.RefaccionId}" : row.ItemName.Trim(),
                IsCompliant = row.Buena && !row.Mala,
                DefectSeverity = row.Mala ? InspectionDefectSeverity.MinorTypeB : InspectionDefectSeverity.None,
                DefectDescription = row.Observaciones?.Trim() ?? string.Empty,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            });
        }
    }

    private async Task SyncUnitControlTiresAsync(
        int companyId,
        int inspectionId,
        int unitRole,
        int unitId,
        List<UnitControlTireCheckInput>? rows,
        string actor,
        CancellationToken ct)
    {
        if (rows == null) return;

        var existing = await _dbContext.PhysicalInspectionTireChecks
            .Where(x => x.CompanyId == companyId && x.PhysicalMechanicalInspectionId == inspectionId && x.UnitRole == unitRole && !x.IsDeleted)
            .ToListAsync(ct);

        foreach (var e in existing)
        {
            e.IsDeleted = true;
            e.DeletedBy = actor;
            e.DeletedAtUtc = DateTime.UtcNow;
        }

        foreach (var row in rows)
        {
            if (row.Profundidad <= 0 && (row.IdDanio ?? 0) <= 0 && (row.IdTipoRin ?? 0) <= 0)
                continue;

            _dbContext.PhysicalInspectionTireChecks.Add(new PhysicalInspectionTireCheck
            {
                CompanyId = companyId,
                PhysicalMechanicalInspectionId = inspectionId,
                UnitId = row.UnitId > 0 ? row.UnitId : unitId,
                UnitRole = unitRole,
                Position = row.Posicion,
                TreadDepthMm = row.Profundidad,
                TireDamageId = row.IdDanio > 0 ? row.IdDanio : null,
                DamageDescription = row.DamageDescription?.Trim() ?? string.Empty,
                RimTypeId = row.IdTipoRin > 0 ? row.IdTipoRin : null,
                RimTypeName = row.RimTypeName?.Trim() ?? string.Empty,
                Status = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            });
        }
    }

    private async Task<UnitControlInspectionLegacyDto> BuildUnitControlDtoAsync(
        Nom068PhysicalMechanicalInspection inspection,
        string message,
        CancellationToken ct)
    {
        var items = await _dbContext.PhysicalInspectionChecklistItems
            .AsNoTracking()
            .Where(x => x.PhysicalMechanicalInspectionId == inspection.Id && !x.IsDeleted)
            .OrderBy(x => x.ItemNumber)
            .Select(x => new UnitControlInspectionItemDto(x.Id, x.ItemNumber, x.ItemName, x.IsCompliant, !x.IsCompliant, x.DefectDescription))
            .ToListAsync(ct);

        var tires = await _dbContext.PhysicalInspectionTireChecks
            .AsNoTracking()
            .Where(t => t.PhysicalMechanicalInspectionId == inspection.Id && !t.IsDeleted)
            .OrderBy(t => t.UnitRole).ThenBy(t => t.Position)
            .Select(t => new UnitControlTireCheckDto(t.Id, t.UnitId, t.UnitRole, t.Position, t.TreadDepthMm, t.TireDamageId, t.DamageDescription, t.RimTypeId, t.RimTypeName))
            .ToListAsync(ct);

        return new UnitControlInspectionLegacyDto(
            inspection.Id,
            inspection.CompanyId,
            inspection.InspectionFormatId,
            inspection.InspectionFolio,
            inspection.UnitId,
            inspection.UnitEconomicNumber,
            inspection.OperatorId ?? 0,
            inspection.OperatorName,
            inspection.InspectorUserId,
            inspection.InspectorName,
            inspection.Trailer1Id,
            inspection.Trailer1Number,
            inspection.InspectionDateUtc,
            inspection.OdometerKm,
            inspection.OverallResult.ToString(),
            message,
            items,
            tires.Where(t => t.UnitRole == 1).ToList(),
            tires.Where(t => t.UnitRole == 2).ToList());
    }
}
