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

public partial class PhysicalInspectionService
{
    public async Task<Result<IReadOnlyList<PreTripFormatActivityLegacyDto>>> GetPreTripFormatActivitiesLegacyAsync(
        int companyId,
        int formatNumber = 3,
        CancellationToken ct = default)
    {
        if (companyId < 0)
            return Result<IReadOnlyList<PreTripFormatActivityLegacyDto>>.Failure("Empresa requerida.");

        int fmt = formatNumber > 0 ? formatNumber : 3;
        var activities = await _dbContext.PhysicalInspectionFormatActivities
            .IgnoreQueryFilters()
            .Where(a => !a.IsDeleted && a.IsActive && a.FormatNumber == fmt
                && (a.CompanyId == companyId || a.CompanyId == 0))
            .OrderBy(a => a.SequenceOrder)
            .ThenBy(a => a.Id)
            .Select(a => new PreTripFormatActivityLegacyDto(
                a.Id, a.FormatNumber, a.SequenceOrder, a.ActivityName, a.CategoryCode))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PreTripFormatActivityLegacyDto>>.Success(activities);
    }

    public async Task<Result<IReadOnlyList<PreTripInspectionLegacyDto>>> ListPreTripInspectionsLegacyAsync(
        int companyId,
        int? unitId = null,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PreTripInspectionLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.PreTripInspectionRecords
            .IgnoreQueryFilters()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted);

        if (unitId.HasValue && unitId.Value > 0)
            query = query.Where(r => r.UnitId == unitId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(r => r.PreTripFolio.Contains(term)
                || r.UnitEconomicNumber.Contains(term)
                || r.OperatorName.Contains(term));
        }

        var records = await query
            .OrderByDescending(r => r.InspectionDateTimeUtc)
            .ThenByDescending(r => r.Id)
            .Take(100)
            .ToListAsync(ct);

        var ids = records.Select(r => r.Id).ToList();
        var extensions = await _dbContext.PreTripInspectionLegacyExtensions
            .IgnoreQueryFilters()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted && ids.Contains(e.PreTripInspectionRecordId))
            .ToDictionaryAsync(e => e.PreTripInspectionRecordId, ct);

        var allItems = await _dbContext.PreTripChecklistItems
            .IgnoreQueryFilters()
            .Where(i => i.CompanyId == companyId && !i.IsDeleted && ids.Contains(i.PreTripInspectionRecordId))
            .OrderBy(i => i.ActivitySequence)
            .ThenBy(i => i.Id)
            .ToListAsync(ct);

        var itemsByHeader = allItems.GroupBy(i => i.PreTripInspectionRecordId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var dtos = records.Select(r => MapPreTripLegacyDto(
            r,
            extensions.GetValueOrDefault(r.Id),
            itemsByHeader.GetValueOrDefault(r.Id) ?? [])).ToList();

        return Result<IReadOnlyList<PreTripInspectionLegacyDto>>.Success(dtos);
    }

    public async Task<Result<PreTripInspectionLegacyDto>> GetPreTripInspectionLegacyByIdAsync(
        int companyId,
        int inspectionId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || inspectionId <= 0)
            return Result<PreTripInspectionLegacyDto>.Failure("Se detecto un error al recuperar datos de la cabecera.");

        var header = await _dbContext.PreTripInspectionRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.Id == inspectionId && r.CompanyId == companyId && !r.IsDeleted, ct);
        if (header == null)
            return Result<PreTripInspectionLegacyDto>.Failure("Se detecto un error al recuperar datos de la cabecera.");

        var ext = await _dbContext.PreTripInspectionLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.PreTripInspectionRecordId == header.Id && e.CompanyId == companyId && !e.IsDeleted, ct);

        var items = await _dbContext.PreTripChecklistItems
            .IgnoreQueryFilters()
            .Where(i => i.PreTripInspectionRecordId == header.Id && i.CompanyId == companyId && !i.IsDeleted)
            .OrderBy(i => i.ActivitySequence)
            .ThenBy(i => i.Id)
            .ToListAsync(ct);

        return Result<PreTripInspectionLegacyDto>.Success(MapPreTripLegacyDto(header, ext, items));
    }

    public async Task<Result<SavePreTripInspectionLegacyResultDto>> SavePreTripInspectionLegacyAsync(
        int companyId,
        SavePreTripInspectionLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.UnitId <= 0)
            return Result<SavePreTripInspectionLegacyResultDto>.Failure("Se detecto un error, favor de contactar a soporte.");

        var itemsInput = request.Items ?? [];
        var (statusReg, hasNg) = ComputeLegacyStatusReg(itemsInput);
        var semaphore = string.IsNullOrWhiteSpace(request.SemaphoreChoice)
            ? (statusReg == 2 ? "ROJO" : (statusReg == 1 ? "VERDE" : "AMARILLO"))
            : request.SemaphoreChoice.Trim().ToUpperInvariant();
        var trafficLight = statusReg == 2 ? "ROJO" : (statusReg == 1 ? "VERDE" : semaphore);
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = request.InspectionDateTimeUtc ?? DateTime.UtcNow;

        var unitEco = !string.IsNullOrWhiteSpace(request.UnitEconomicNumber)
            ? request.UnitEconomicNumber.Trim()
            : (await _dbContext.Units.IgnoreQueryFilters()
                .Where(u => u.Id == request.UnitId && u.CompanyId == companyId)
                .Select(u => u.EconomicNumber)
                .FirstOrDefaultAsync(ct) ?? string.Empty);

        var opName = !string.IsNullOrWhiteSpace(request.OperatorName)
            ? request.OperatorName.Trim()
            : (await _dbContext.Employees.IgnoreQueryFilters()
                .Where(e => e.Id == request.OperatorId && e.CompanyId == companyId)
                .Select(e => e.FullName)
                .FirstOrDefaultAsync(ct) ?? string.Empty);

        PreTripInspectionRecord? record = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            record = await _dbContext.PreTripInspectionRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => r.Id == request.Id.Value && r.CompanyId == companyId && !r.IsDeleted, ct);
        }

        if (record == null)
        {
            var folio = $"PTV-{now:yyyy}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
            record = new PreTripInspectionRecord
            {
                CompanyId = companyId,
                PreTripFolio = folio,
                CreatedBy = actor
            };
            _dbContext.PreTripInspectionRecords.Add(record);
        }

        record.UnitId = request.UnitId;
        record.UnitEconomicNumber = unitEco;
        record.OperatorId = request.OperatorId;
        record.OperatorName = opName;
        record.InspectionDateTimeUtc = now;
        record.OdometerKm = request.OdometerKm;
        record.TrafficLightStatus = trafficLight;
        record.IsApprovedForDispatch = statusReg != 2;
        record.RequiresImmediateShopWorkOrder = hasNg;
        record.Comments = request.Comments?.Trim() ?? string.Empty;
        record.PreTripSignatureSha256 = ComputeSha256($"{companyId}|{record.PreTripFolio}|{unitEco}|{statusReg}");
        record.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        int formatNo = request.FormatNumber is > 0 ? request.FormatNumber.Value : 3;
        var ext = await _dbContext.PreTripInspectionLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.PreTripInspectionRecordId == record.Id && e.CompanyId == companyId, ct);
        if (ext == null)
        {
            ext = new PreTripInspectionLegacyExtension
            {
                CompanyId = companyId,
                PreTripInspectionRecordId = record.Id,
                CreatedBy = actor
            };
            _dbContext.PreTripInspectionLegacyExtensions.Add(ext);
        }

        ext.FormatNumber = formatNo;
        ext.LegacyStatusReg = statusReg;
        ext.SemaphoreChoice = semaphore;
        ext.IsDeleted = false;
        ext.UpdatedBy = actor;

        var existingItems = await _dbContext.PreTripChecklistItems
            .IgnoreQueryFilters()
            .Where(i => i.PreTripInspectionRecordId == record.Id && i.CompanyId == companyId && !i.IsDeleted)
            .ToListAsync(ct);

        foreach (var existing in existingItems)
        {
            existing.IsDeleted = true;
            existing.DeletedAtUtc = DateTime.UtcNow;
            existing.DeletedBy = actor;
        }

        int seq = 1;
        foreach (var itemReq in itemsInput)
        {
            _dbContext.PreTripChecklistItems.Add(new PreTripChecklistItem
            {
                CompanyId = companyId,
                PreTripInspectionRecordId = record.Id,
                ActivitySequence = itemReq.ActivitySequence is > 0 ? itemReq.ActivitySequence.Value : seq,
                ActivityName = !string.IsNullOrWhiteSpace(itemReq.ActivityName)
                    ? itemReq.ActivityName.Trim()
                    : $"Actividad {itemReq.ActivityId}",
                IsOk = itemReq.IsOk,
                IsNotGoodNg = itemReq.IsNotGoodNg,
                AssociatedWorkOrderId = itemReq.IsNotGoodNg ? 20000 + record.Id : null,
                Comments = itemReq.Comments?.Trim() ?? string.Empty,
                CreatedBy = actor
            });
            seq++;
        }

        await _dbContext.SaveChangesAsync(ct);
        var saved = await GetPreTripInspectionLegacyByIdAsync(companyId, record.Id, ct);
        return Result<SavePreTripInspectionLegacyResultDto>.Success(new SavePreTripInspectionLegacyResultDto(
            record.Id,
            statusReg,
            trafficLight,
            "¡Se agrego correctamente la Inspección!",
            saved.Value!));
    }

    public async Task<Result<string>> DeletePreTripInspectionLegacyAsync(
        int companyId,
        int inspectionId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || inspectionId <= 0)
            return Result<string>.Failure("¡Error al Eliminar Inspección, intente nuevamente o llame a soporte por favor!");

        var header = await _dbContext.PreTripInspectionRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.Id == inspectionId && r.CompanyId == companyId && !r.IsDeleted, ct);
        if (header == null)
            return Result<string>.Failure("¡Error al Eliminar Inspección, intente nuevamente o llame a soporte por favor!");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        header.IsDeleted = true;
        header.DeletedAtUtc = now;
        header.DeletedBy = actor;

        var ext = await _dbContext.PreTripInspectionLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.PreTripInspectionRecordId == inspectionId && e.CompanyId == companyId && !e.IsDeleted, ct);
        if (ext != null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
        }

        var items = await _dbContext.PreTripChecklistItems
            .IgnoreQueryFilters()
            .Where(i => i.PreTripInspectionRecordId == inspectionId && i.CompanyId == companyId && !i.IsDeleted)
            .ToListAsync(ct);
        foreach (var item in items)
        {
            item.IsDeleted = true;
            item.DeletedAtUtc = now;
            item.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("¡Inspección eliminada correctamente!");
    }

    private static (int StatusReg, bool HasNg) ComputeLegacyStatusReg(
        IReadOnlyList<SavePreTripChecklistItemLegacyRequest> items)
    {
        if (items.Count == 0)
            return (0, false);

        int countUnchecked = 0;
        int countOkOnly = 0;
        int countNg = 0;

        foreach (var item in items)
        {
            if (!item.IsOk && !item.IsNotGoodNg)
                countUnchecked++;
            else if (item.IsOk && !item.IsNotGoodNg)
                countOkOnly++;
            else if (item.IsNotGoodNg)
                countNg++;
        }

        if (countUnchecked == items.Count)
            return (0, false);

        if (countOkOnly > 0 && countNg == 0)
            return (1, false);

        return (2, true);
    }

    private static PreTripInspectionLegacyDto MapPreTripLegacyDto(
        PreTripInspectionRecord r,
        PreTripInspectionLegacyExtension? ext,
        List<PreTripChecklistItem> items) =>
        new(
            r.Id,
            r.CompanyId,
            r.PreTripFolio,
            r.UnitId,
            r.UnitEconomicNumber,
            r.OperatorId,
            r.OperatorName,
            r.InspectionDateTimeUtc,
            r.OdometerKm,
            ext?.FormatNumber ?? 3,
            ext?.LegacyStatusReg ?? 0,
            ext?.SemaphoreChoice ?? r.TrafficLightStatus,
            r.TrafficLightStatus,
            r.IsApprovedForDispatch,
            r.RequiresImmediateShopWorkOrder,
            r.Comments,
            items.Select(i => new PreTripChecklistRowLegacyDto(
                i.Id,
                i.ActivitySequence,
                i.ActivitySequence,
                i.ActivityName,
                i.IsOk,
                i.IsNotGoodNg,
                i.Comments)).ToList());
}
