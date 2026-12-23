using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<List<AssignmentOrderContainerEditLegacyDto>>> QueryAssignmentOrderContainersLegacyAsync(
        int companyId,
        int? assignmentId = null,
        string? search = null,
        string? orderStatus = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<AssignmentOrderContainerEditLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.AssignmentOrderContainerEditRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (assignmentId.HasValue && assignmentId.Value > 0)
            query = query.Where(x => x.AssignmentId == assignmentId.Value);

        if (!string.IsNullOrWhiteSpace(orderStatus))
        {
            var st = orderStatus.Trim().ToUpperInvariant();
            query = query.Where(x => x.OrderStatus == st);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.ContainerNumber.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.PedimentoNumber.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.UnitEconomicNumber.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var items = await query.OrderByDescending(x => x.AssignmentId).ThenBy(x => x.OrderId).ToListAsync(ct);
        return Result<List<AssignmentOrderContainerEditLegacyDto>>.Success(items.Select(MapOrderContainerDto).ToList());
    }

    public async Task<Result<AssignmentOrderContainerEditLegacyDto>> SaveAssignmentOrderContainerEditLegacyAsync(
        SaveAssignmentOrderContainerEditLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveAssignmentOrderContainerEditLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<AssignmentOrderContainerEditLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = await _dbContext.AssignmentOrderContainerEditRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.AssignmentId == request.AssignmentId && x.OrderId == request.OrderId, ct);

        if (entity == null)
        {
            entity = new AssignmentOrderContainerEditRecord
            {
                CompanyId = request.CompanyId,
                AssignmentId = request.AssignmentId,
                OrderId = request.OrderId,
                UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant(),
                DollyCode = request.DollyCode.Trim().ToUpperInvariant(),
                Trailer1Code = request.Trailer1Code.Trim().ToUpperInvariant(),
                Trailer2Code = request.Trailer2Code.Trim().ToUpperInvariant(),
                IsTrailer2TandemJoined = request.IsTrailer2TandemJoined,
                ContainerNumber = request.ContainerNumber.Trim().ToUpperInvariant(),
                ContainerSizeCode = string.IsNullOrWhiteSpace(request.ContainerSizeCode) ? "40HC" : request.ContainerSizeCode.Trim().ToUpperInvariant(),
                SealNumber = request.SealNumber.Trim().ToUpperInvariant(),
                PedimentoNumber = request.PedimentoNumber.Trim().ToUpperInvariant(),
                CargoWeightKg = request.CargoWeightKg,
                OrderStatus = string.IsNullOrWhiteSpace(request.OrderStatus) ? "EN_TRANSITO" : request.OrderStatus.Trim().ToUpperInvariant(),
                HasStatusModifyPermission = request.GrantModifyPermission,
                ObservationLogNote = request.ObservationLogNote.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.AssignmentOrderContainerEditRecords.Add(entity);
        }
        else
        {
            // Legacy stp_Pedido_PermisoParaModificarEstatus must evaluate to "SI" for updates.
            if (!entity.HasStatusModifyPermission && !request.GrantModifyPermission)
                return Result<AssignmentOrderContainerEditLegacyDto>.Failure(
                    "El pedido no cuenta con permiso vigente para modificar estatus o contenedor.",
                    "ORDER_STATUS_EDIT_FORBIDDEN");

            entity.UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant();
            entity.DollyCode = request.DollyCode.Trim().ToUpperInvariant();
            entity.Trailer1Code = request.Trailer1Code.Trim().ToUpperInvariant();
            entity.Trailer2Code = request.Trailer2Code.Trim().ToUpperInvariant();
            entity.IsTrailer2TandemJoined = request.IsTrailer2TandemJoined;
            entity.ContainerNumber = request.ContainerNumber.Trim().ToUpperInvariant();
            entity.ContainerSizeCode = string.IsNullOrWhiteSpace(request.ContainerSizeCode) ? entity.ContainerSizeCode : request.ContainerSizeCode.Trim().ToUpperInvariant();
            entity.SealNumber = request.SealNumber.Trim().ToUpperInvariant();
            entity.PedimentoNumber = request.PedimentoNumber.Trim().ToUpperInvariant();
            entity.CargoWeightKg = request.CargoWeightKg;
            entity.OrderStatus = string.IsNullOrWhiteSpace(request.OrderStatus) ? entity.OrderStatus : request.OrderStatus.Trim().ToUpperInvariant();
            entity.HasStatusModifyPermission = request.GrantModifyPermission;
            entity.ObservationLogNote = request.ObservationLogNote.Trim();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<AssignmentOrderContainerEditLegacyDto>.Success(MapOrderContainerDto(entity));
    }

    public async Task<Result<AssignmentOrderContainerEditLegacyDto>> RebuildAssignmentCartaPortePdfLegacyAsync(
        int companyId,
        int recordId,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<AssignmentOrderContainerEditLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.AssignmentOrderContainerEditRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == recordId, ct);

        if (entity == null)
            return Result<AssignmentOrderContainerEditLegacyDto>.Failure("No se encontró el registro de pedido en asignación.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.CartaPortePdfRebuildCount += 1;
        entity.RebuiltByUser = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<AssignmentOrderContainerEditLegacyDto>.Success(MapOrderContainerDto(entity));
    }

    public async Task<Result<ColdChainMonitorSummaryLegacyDto>> QueryColdChainTemperatureMonitorLegacyAsync(
        int companyId,
        string? folio = null,
        bool? onlyExcursions = null,
        string? temperatureZone = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ColdChainMonitorSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.ColdChainTemperatureMonitorRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            query = query.Where(x =>
                x.AssignmentOrderFolio.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.ReeferEquipmentCode.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.OperatorName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (onlyExcursions == true)
            query = query.Where(x => x.HasActiveThermalExcursion);

        if (!string.IsNullOrWhiteSpace(temperatureZone))
        {
            var zone = temperatureZone.Trim().ToUpperInvariant();
            query = query.Where(x => x.TemperatureZone == zone);
        }

        var rows = await query.OrderByDescending(x => x.HasActiveThermalExcursion).ThenByDescending(x => x.Id).ToListAsync(ct);
        var dtos = rows.Select(MapColdChainDto).ToList();
        return Result<ColdChainMonitorSummaryLegacyDto>.Success(
            new ColdChainMonitorSummaryLegacyDto(dtos.Count, dtos.Count(d => d.HasActiveThermalExcursion), dtos));
    }

    public async Task<Result<ColdChainTemperatureMonitorLegacyDto>> RecordColdChainTemperatureReadingLegacyAsync(
        RecordColdChainTemperatureLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new RecordColdChainTemperatureLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ColdChainTemperatureMonitorLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var folio = request.AssignmentOrderFolio.Trim().ToUpperInvariant();
        var reefer = request.ReeferEquipmentCode.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var tolerance = request.ToleranceCelsius > 0m ? request.ToleranceCelsius : 2.5m;
        var hasExcursion = Math.Abs(request.CurrentReturnAirTempCelsius - request.TargetSetPointCelsius) > tolerance;
        var status = hasExcursion ? "ALERTA_TERMICA" : "EN_RANGO";

        var entity = await _dbContext.ColdChainTemperatureMonitorRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.AssignmentOrderFolio == folio && x.ReeferEquipmentCode == reefer, ct);

        if (entity == null)
        {
            entity = new ColdChainTemperatureMonitorRecord
            {
                CompanyId = request.CompanyId,
                AssignmentOrderFolio = folio,
                ReeferEquipmentCode = reefer,
                UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant(),
                TrailerEconomicNumber = request.TrailerEconomicNumber.Trim().ToUpperInvariant(),
                OperatorName = request.OperatorName.Trim(),
                CargoType = request.CargoType.Trim(),
                TemperatureZone = string.IsNullOrWhiteSpace(request.TemperatureZone) ? "CONGELADO" : request.TemperatureZone.Trim().ToUpperInvariant(),
                TargetSetPointCelsius = request.TargetSetPointCelsius,
                CurrentReturnAirTempCelsius = request.CurrentReturnAirTempCelsius,
                CurrentFuelLevelPercent = request.CurrentFuelLevelPercent,
                HasActiveThermalExcursion = hasExcursion,
                ColdChainStatus = status,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.ColdChainTemperatureMonitorRecords.Add(entity);
        }
        else
        {
            entity.UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant();
            entity.TrailerEconomicNumber = request.TrailerEconomicNumber.Trim().ToUpperInvariant();
            entity.OperatorName = request.OperatorName.Trim();
            entity.CargoType = request.CargoType.Trim();
            entity.TemperatureZone = string.IsNullOrWhiteSpace(request.TemperatureZone) ? entity.TemperatureZone : request.TemperatureZone.Trim().ToUpperInvariant();
            entity.TargetSetPointCelsius = request.TargetSetPointCelsius;
            entity.CurrentReturnAirTempCelsius = request.CurrentReturnAirTempCelsius;
            entity.CurrentFuelLevelPercent = request.CurrentFuelLevelPercent;
            entity.HasActiveThermalExcursion = hasExcursion;
            entity.ColdChainStatus = status;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<ColdChainTemperatureMonitorLegacyDto>.Success(MapColdChainDto(entity));
    }

    private static AssignmentOrderContainerEditLegacyDto MapOrderContainerDto(AssignmentOrderContainerEditRecord e) =>
        new(
            e.Id,
            e.CompanyId,
            e.AssignmentId,
            e.OrderId,
            e.UnitEconomicNumber,
            e.DollyCode,
            e.Trailer1Code,
            e.Trailer2Code,
            e.IsTrailer2TandemJoined,
            e.ContainerNumber,
            e.ContainerSizeCode,
            e.SealNumber,
            e.PedimentoNumber,
            e.CargoWeightKg,
            e.OrderStatus,
            e.HasStatusModifyPermission,
            e.ObservationLogNote,
            e.CartaPortePdfRebuildCount,
            e.RebuiltByUser);

    private static ColdChainTemperatureMonitorLegacyDto MapColdChainDto(ColdChainTemperatureMonitorRecord e) =>
        new(
            e.Id,
            e.CompanyId,
            e.AssignmentOrderFolio,
            e.ReeferEquipmentCode,
            e.UnitEconomicNumber,
            e.TrailerEconomicNumber,
            e.OperatorName,
            e.CargoType,
            e.TemperatureZone,
            e.TargetSetPointCelsius,
            e.CurrentReturnAirTempCelsius,
            Math.Abs(e.CurrentReturnAirTempCelsius - e.TargetSetPointCelsius),
            e.CurrentFuelLevelPercent,
            e.HasActiveThermalExcursion,
            e.ColdChainStatus);
}
