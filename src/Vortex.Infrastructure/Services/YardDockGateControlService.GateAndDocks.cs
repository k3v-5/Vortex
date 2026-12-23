using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.YardDockGateControl.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class YardDockGateControlService
{
    public async Task<Result<GateAccessLogDto>> CreateGateAccessAsync(RegisterGateAccessPayload payload, CancellationToken ct = default)
    {
        var validation = await _gateValidator.ValidateAsync(payload, ct);
        if (!validation.IsValid)
        {
            return Result<GateAccessLogDto>.Failure(validation.Errors.First().ErrorMessage);
        }

        var companyId = GetCurrentCompanyId();
        var policy = _policyProvider.GetPolicy<IYardDockGateControlPolicy>(companyId);

        var yard = await _dbContext.YardDockFacilities
            .FirstOrDefaultAsync(y => y.Id == payload.YardLocationId && y.CompanyId == companyId, ct);

        if (yard == null)
        {
            return Result<GateAccessLogDto>.Failure("El patio indicado no existe.");
        }

        var countToday = await _dbContext.GateAccessLogs
            .CountAsync(g => g.CompanyId == companyId && g.AccessTimestampUtc.Date == DateTime.UtcNow.Date, ct);

        var prefix = payload.MovementType == GateMovementType.ENTRADA ? "ENT" : "SAL";
        var folio = $"{prefix}-{yard.Code}-{DateTime.UtcNow:yyyyMMdd}-{countToday + 1:D4}";

        var entity = new GateAccessLog
        {
            CompanyId = companyId,
            Folio = folio,
            YardDockFacilityId = payload.YardLocationId,
            MovementType = payload.MovementType,
            AccessTimestampUtc = DateTime.UtcNow,
            UnitId = 1,
            UnitEconomicNumber = payload.UnitEconomicNumber.Trim(),
            UnitPlate = payload.UnitPlate?.Trim() ?? string.Empty,
            Trailer1Number = payload.Trailer1Number?.Trim(),
            Trailer1Plate = payload.Trailer1Plate?.Trim(),
            Trailer2Number = payload.Trailer2Number?.Trim(),
            Trailer2Plate = payload.Trailer2Plate?.Trim(),
            DollyNumber = payload.DollyNumber?.Trim(),
            OperatorEmployeeId = payload.OperatorEmployeeId,
            OperatorName = payload.OperatorName.Trim(),
            GuardEmployeeId = payload.GuardEmployeeId,
            GuardName = payload.GuardName.Trim(),
            OdometerKm = payload.OdometerKm,
            FuelLevelPercentage = payload.FuelLevelPercentage,
            TripFolio = payload.TripFolio?.Trim(),
            AssignmentOrderId = payload.AssignmentOrderId,
            PhysicalConditionNotes = payload.PhysicalConditionNotes?.Trim() ?? string.Empty,
            HasDiscrepancies = payload.HasDiscrepancies,
            DiscrepancyDetails = payload.DiscrepancyDetails?.Trim()
        };

        var policyCheck = policy.ValidateGateAccess(entity);
        if (!policyCheck.IsValid)
        {
            return Result<GateAccessLogDto>.Failure(policyCheck.Message);
        }

        _dbContext.GateAccessLogs.Add(entity);

        if (payload.MovementType == GateMovementType.ENTRADA)
        {
            yard.OccupiedSlots = Math.Min(yard.TotalCapacity, yard.OccupiedSlots + 1);
            yard.AvailableSlots = Math.Max(0, yard.TotalCapacity - yard.OccupiedSlots);
        }
        else
        {
            yard.OccupiedSlots = Math.Max(0, yard.OccupiedSlots - 1);
            yard.AvailableSlots = Math.Min(yard.TotalCapacity, yard.TotalCapacity - yard.OccupiedSlots);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<GateAccessLogDto>.Success(new GateAccessLogDto(
            entity.Id, entity.CompanyId, entity.Folio, entity.YardDockFacilityId, yard.Name,
            entity.MovementType.ToString(), entity.AccessTimestampUtc, entity.UnitEconomicNumber,
            entity.UnitPlate, entity.Trailer1Number, entity.Trailer2Number, entity.DollyNumber,
            entity.OperatorName, entity.GuardName, entity.OdometerKm, entity.FuelLevelPercentage,
            entity.TripFolio, entity.HasDiscrepancies, entity.DiscrepancyDetails, 0
        ));
    }

    public async Task<Result<List<GateAccessLogDto>>> GetGateAccessLogsAsync(int? yardLocationId = null, int limit = 50, CancellationToken ct = default)
    {
        var companyId = GetCurrentCompanyId();
        var query = _dbContext.GateAccessLogs
            .Include(g => g.YardDockFacility)
            .Include(g => g.SealInspections)
            .Where(g => g.CompanyId == companyId);

        if (yardLocationId.HasValue && yardLocationId.Value > 0)
        {
            query = query.Where(g => g.YardDockFacilityId == yardLocationId.Value);
        }

        var list = await query
            .OrderByDescending(g => g.AccessTimestampUtc)
            .Take(limit)
            .Select(g => new GateAccessLogDto(
                g.Id, g.CompanyId, g.Folio, g.YardDockFacilityId, g.YardDockFacility != null ? g.YardDockFacility.Name : string.Empty,
                g.MovementType.ToString(), g.AccessTimestampUtc, g.UnitEconomicNumber,
                g.UnitPlate, g.Trailer1Number, g.Trailer2Number, g.DollyNumber,
                g.OperatorName, g.GuardName, g.OdometerKm, g.FuelLevelPercentage,
                g.TripFolio, g.HasDiscrepancies, g.DiscrepancyDetails, g.SealInspections.Count
            ))
            .ToListAsync(ct);

        return Result<List<GateAccessLogDto>>.Success(list);
    }

    public async Task<Result<YardManeuverDto>> CreateYardManeuverAsync(CreateYardManeuverPayload payload, CancellationToken ct = default)
    {
        var validation = await _maneuverValidator.ValidateAsync(payload, ct);
        if (!validation.IsValid)
        {
            return Result<YardManeuverDto>.Failure(validation.Errors.First().ErrorMessage);
        }

        var companyId = GetCurrentCompanyId();
        var yard = await _dbContext.YardDockFacilities
            .FirstOrDefaultAsync(y => y.Id == payload.YardLocationId && y.CompanyId == companyId, ct);

        if (yard == null)
        {
            return Result<YardManeuverDto>.Failure("El patio indicado no existe.");
        }

        var countToday = await _dbContext.YardManeuverAssignments
            .CountAsync(m => m.CompanyId == companyId && m.CreatedAtUtc.Date == DateTime.UtcNow.Date, ct);

        var folio = $"MAN-{yard.Code}-{DateTime.UtcNow:yyyyMMdd}-{countToday + 1:D4}";

        var entity = new YardManeuverAssignment
        {
            CompanyId = companyId,
            Folio = folio,
            YardDockFacilityId = payload.YardLocationId,
            YardDockBayId = payload.YardDockBayId,
            UnitEconomicNumber = payload.UnitEconomicNumber.Trim(),
            TrailerNumber = payload.TrailerNumber?.Trim(),
            ManeuverType = payload.ManeuverType.Trim().ToUpperInvariant(),
            AssignedCrewTeamName = payload.AssignedCrewTeamName?.Trim() ?? string.Empty,
            ManeuverOperatorName = payload.ManeuverOperatorName?.Trim() ?? string.Empty,
            ScheduledStartUtc = payload.ScheduledStartUtc,
            Status = ManeuverStatus.PENDIENTE,
            CostAmount = payload.CostAmount,
            Notes = payload.Notes
        };

        _dbContext.YardManeuverAssignments.Add(entity);

        if (payload.YardDockBayId.HasValue && payload.YardDockBayId.Value > 0)
        {
            var bay = await _dbContext.YardDockBays.FindAsync(new object[] { payload.YardDockBayId.Value }, ct);
            if (bay != null && bay.Status == DockBayStatus.DISPONIBLE)
            {
                bay.Status = DockBayStatus.ASIGNADO;
                bay.CurrentUnitNumber = payload.UnitEconomicNumber.Trim();
                bay.CurrentTrailerNumber = payload.TrailerNumber?.Trim();
            }
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<YardManeuverDto>.Success(new YardManeuverDto(
            entity.Id, entity.CompanyId, entity.Folio, entity.YardDockFacilityId, yard.Name,
            entity.YardDockBayId, null, entity.UnitEconomicNumber, entity.TrailerNumber,
            entity.ManeuverType, entity.AssignedCrewTeamName, entity.ManeuverOperatorName,
            entity.ScheduledStartUtc, entity.ActualStartUtc, entity.ActualEndUtc,
            entity.DurationMinutes, entity.Status.ToString(), entity.DemurrageMinutes,
            entity.IsDemurrageImputableToClient, entity.CostAmount, entity.Notes
        ));
    }

    public async Task<Result<YardManeuverDto>> UpdateManeuverStatusAsync(UpdateManeuverStatusPayload payload, CancellationToken ct = default)
    {
        var companyId = GetCurrentCompanyId();
        var entity = await _dbContext.YardManeuverAssignments
            .Include(m => m.YardDockFacility)
            .Include(m => m.YardDockBay)
            .FirstOrDefaultAsync(m => m.Id == payload.ManeuverId && m.CompanyId == companyId, ct);

        if (entity == null)
        {
            return Result<YardManeuverDto>.Failure("La maniobra especificada no fue encontrada.");
        }

        entity.Status = payload.NewStatus;
        if (payload.NewStatus == ManeuverStatus.EN_CURSO && entity.ActualStartUtc == null)
        {
            entity.ActualStartUtc = payload.TimestampUtc ?? DateTime.UtcNow;
            if (entity.YardDockBay != null)
            {
                entity.YardDockBay.Status = DockBayStatus.EN_MANIOBRA;
                entity.YardDockBay.OccupiedSinceUtc = entity.ActualStartUtc;
            }
        }
        else if (payload.NewStatus == ManeuverStatus.COMPLETADA || payload.NewStatus == ManeuverStatus.CANCELADA)
        {
            entity.ActualEndUtc = payload.TimestampUtc ?? DateTime.UtcNow;
            if (entity.ActualStartUtc.HasValue)
            {
                entity.DurationMinutes = (int)(entity.ActualEndUtc.Value - entity.ActualStartUtc.Value).TotalMinutes;
            }

            if (entity.YardDockBay != null)
            {
                entity.YardDockBay.Status = DockBayStatus.DISPONIBLE;
                entity.YardDockBay.CurrentUnitNumber = null;
                entity.YardDockBay.CurrentTrailerNumber = null;
                entity.YardDockBay.OccupiedSinceUtc = null;
            }
        }

        entity.DemurrageMinutes = payload.DemurrageMinutes;
        entity.IsDemurrageImputableToClient = payload.IsDemurrageImputableToClient;
        if (!string.IsNullOrWhiteSpace(payload.Notes))
        {
            entity.Notes = string.IsNullOrWhiteSpace(entity.Notes)
                ? payload.Notes.Trim()
                : $"{entity.Notes} | {payload.Notes.Trim()}";
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<YardManeuverDto>.Success(new YardManeuverDto(
            entity.Id, entity.CompanyId, entity.Folio, entity.YardDockFacilityId,
            entity.YardDockFacility != null ? entity.YardDockFacility.Name : string.Empty,
            entity.YardDockBayId, entity.YardDockBay != null ? entity.YardDockBay.BayNumber : null,
            entity.UnitEconomicNumber, entity.TrailerNumber, entity.ManeuverType,
            entity.AssignedCrewTeamName, entity.ManeuverOperatorName, entity.ScheduledStartUtc,
            entity.ActualStartUtc, entity.ActualEndUtc, entity.DurationMinutes,
            entity.Status.ToString(), entity.DemurrageMinutes, entity.IsDemurrageImputableToClient,
            entity.CostAmount, entity.Notes
        ));
    }

    public async Task<Result<List<YardManeuverDto>>> GetYardManeuversAsync(int? yardLocationId = null, CancellationToken ct = default)
    {
        var companyId = GetCurrentCompanyId();
        var query = _dbContext.YardManeuverAssignments
            .Include(m => m.YardDockFacility)
            .Include(m => m.YardDockBay)
            .Where(m => m.CompanyId == companyId);

        if (yardLocationId.HasValue && yardLocationId.Value > 0)
        {
            query = query.Where(m => m.YardDockFacilityId == yardLocationId.Value);
        }

        var list = await query
            .OrderByDescending(m => m.CreatedAtUtc)
            .Select(m => new YardManeuverDto(
                m.Id, m.CompanyId, m.Folio, m.YardDockFacilityId,
                m.YardDockFacility != null ? m.YardDockFacility.Name : string.Empty,
                m.YardDockBayId, m.YardDockBay != null ? m.YardDockBay.BayNumber : null,
                m.UnitEconomicNumber, m.TrailerNumber, m.ManeuverType,
                m.AssignedCrewTeamName, m.ManeuverOperatorName, m.ScheduledStartUtc,
                m.ActualStartUtc, m.ActualEndUtc, m.DurationMinutes,
                m.Status.ToString(), m.DemurrageMinutes, m.IsDemurrageImputableToClient,
                m.CostAmount, m.Notes
            ))
            .ToListAsync(ct);

        return Result<List<YardManeuverDto>>.Success(list);
    }
}
