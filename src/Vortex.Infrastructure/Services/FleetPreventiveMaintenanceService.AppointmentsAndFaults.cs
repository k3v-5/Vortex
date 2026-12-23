using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FleetPreventiveMaintenance.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FleetPreventiveMaintenanceService
{
    public async Task<Result<List<WorkshopAppointmentDto>>> GetAppointmentsAsync(int companyId, DateTime? fromDate = null, DateTime? toDate = null, CancellationToken ct = default)
    {
        var query = _dbContext.PreventiveWorkshopAppointments.Where(a => a.CompanyId == companyId || companyId <= 0);
        if (fromDate.HasValue) query = query.Where(a => a.ScheduledStartUtc >= fromDate.Value);
        if (toDate.HasValue) query = query.Where(a => a.ScheduledStartUtc <= toDate.Value);

        var appts = await query.OrderBy(a => a.ScheduledStartUtc).ToListAsync(ct);
        var planIds = appts.Select(a => a.PlanId).Distinct().ToList();
        var plans = await _dbContext.PreventiveMaintenancePlans
            .Where(p => planIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, ct);

        var list = appts.Select(a =>
        {
            plans.TryGetValue(a.PlanId, out var plan);
            return new WorkshopAppointmentDto(
                a.Id, a.CompanyId, a.AppointmentFolio, a.VehicleId, a.EconomicNumber, a.PlanId, plan?.PlanTitle ?? "Plan",
                a.WorkshopFacilityName, a.AssignedBaySlot, a.ScheduledStartUtc, a.ScheduledEndUtc, a.AssignedLeadMechanic,
                a.AppointmentStatus, a.Remarks);
        }).ToList();

        return Result<List<WorkshopAppointmentDto>>.Success(list);
    }

    public async Task<Result<WorkshopAppointmentDto>> ScheduleAppointmentAsync(int companyId, CreateWorkshopAppointmentDto dto, CancellationToken ct = default)
    {
        var count = await _dbContext.PreventiveWorkshopAppointments.CountAsync(ct);
        var folio = $"CITA-{DateTime.UtcNow:yyyyMM}-{(count + 1):D4}";

        var entity = new PreventiveWorkshopAppointment
        {
            CompanyId = companyId,
            AppointmentFolio = folio,
            VehicleId = dto.VehicleId,
            EconomicNumber = dto.EconomicNumber.ToUpperInvariant(),
            PlanId = dto.PlanId,
            WorkshopFacilityName = dto.WorkshopFacilityName,
            AssignedBaySlot = dto.AssignedBaySlot,
            ScheduledStartUtc = dto.ScheduledStartUtc,
            ScheduledEndUtc = dto.ScheduledEndUtc,
            AssignedLeadMechanic = dto.AssignedLeadMechanic,
            AppointmentStatus = "SCHEDULED",
            Remarks = dto.Remarks,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };
        await _dbContext.PreventiveWorkshopAppointments.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);

        var forecast = await _dbContext.PreventiveServiceForecasts
            .FirstOrDefaultAsync(f => f.VehicleId == dto.VehicleId && (f.CompanyId == companyId || companyId <= 0), ct);
        if (forecast != null)
        {
            forecast.IsServiceScheduled = true;
            forecast.ScheduledAppointmentId = entity.Id;
            forecast.UpdatedAtUtc = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(ct);
        }

        var plan = await _dbContext.PreventiveMaintenancePlans.FirstOrDefaultAsync(p => p.Id == dto.PlanId, ct);
        return Result<WorkshopAppointmentDto>.Success(new WorkshopAppointmentDto(
            entity.Id, entity.CompanyId, entity.AppointmentFolio, entity.VehicleId, entity.EconomicNumber, entity.PlanId,
            plan?.PlanTitle ?? "Plan", entity.WorkshopFacilityName, entity.AssignedBaySlot, entity.ScheduledStartUtc,
            entity.ScheduledEndUtc, entity.AssignedLeadMechanic, entity.AppointmentStatus, entity.Remarks));
    }

    public async Task<Result<WorkshopAppointmentDto>> UpdateAppointmentStatusAsync(int id, int companyId, string newStatus, CancellationToken ct = default)
    {
        var appt = await _dbContext.PreventiveWorkshopAppointments
            .FirstOrDefaultAsync(a => a.Id == id && (a.CompanyId == companyId || companyId <= 0), ct);
        if (appt == null) return Result<WorkshopAppointmentDto>.Failure($"Cita con ID {id} no encontrada.");

        appt.AppointmentStatus = newStatus.ToUpperInvariant();
        appt.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);

        var plan = await _dbContext.PreventiveMaintenancePlans.FirstOrDefaultAsync(p => p.Id == appt.PlanId, ct);
        return Result<WorkshopAppointmentDto>.Success(new WorkshopAppointmentDto(
            appt.Id, appt.CompanyId, appt.AppointmentFolio, appt.VehicleId, appt.EconomicNumber, appt.PlanId,
            plan?.PlanTitle ?? "Plan", appt.WorkshopFacilityName, appt.AssignedBaySlot, appt.ScheduledStartUtc,
            appt.ScheduledEndUtc, appt.AssignedLeadMechanic, appt.AppointmentStatus, appt.Remarks));
    }

    public async Task<Result<List<WorkshopNoticeOfFaultDto>>> GetFaultNoticesAsync(int companyId, string? status = null, CancellationToken ct = default)
    {
        var query = _dbContext.WorkshopNoticeOfFaults.Where(f => f.CompanyId == companyId || companyId <= 0);
        if (!string.IsNullOrWhiteSpace(status))
        {
            var normalizedStatus = status.ToUpperInvariant();
            query = query.Where(f => f.Status == normalizedStatus);
        }

        var notices = await query.OrderByDescending(f => f.CreatedAtUtc).ToListAsync(ct);
        var sysIds = notices.Where(f => f.SystemId.HasValue).Select(f => f.SystemId!.Value).Distinct().ToList();
        var systems = await _dbContext.MechanicalSystemCatalogs
            .Where(s => sysIds.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id, ct);

        var list = notices.Select(f =>
        {
            MechanicalSystemCatalog? sys = null;
            if (f.SystemId.HasValue) systems.TryGetValue(f.SystemId.Value, out sys);
            return new WorkshopNoticeOfFaultDto(
                f.Id, f.CompanyId, f.NoticeFolio, f.VehicleId, f.EconomicNumber, f.OperatorWorkerId, f.OperatorName,
                f.SystemId, sys?.Name, f.Severity, f.ReportedLocationDesc, f.Latitude, f.Longitude,
                f.DiagnosticTroubleCodes, f.OperatorComments, f.Status, f.RequiresRoadRescue, f.ResultingWorkOrderId, f.CreatedAtUtc);
        }).ToList();

        return Result<List<WorkshopNoticeOfFaultDto>>.Success(list);
    }

    public async Task<Result<WorkshopNoticeOfFaultDto>> ReportNoticeOfFaultAsync(int companyId, CreateWorkshopNoticeOfFaultDto dto, CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<IFleetPreventiveMaintenancePolicy>(companyId);
        if (policy.RequireGpsAndDtcOnFaultNotice())
        {
            if (dto.Latitude == 0 || dto.Longitude == 0)
                return Result<WorkshopNoticeOfFaultDto>.Failure("La política corporativa estricta exige coordenadas GPS válidas en el aviso previo.");
            if (string.IsNullOrWhiteSpace(dto.DiagnosticTroubleCodes))
                return Result<WorkshopNoticeOfFaultDto>.Failure("La política corporativa estricta exige código de falla DTC / J1939 del ECM.");
        }

        var count = await _dbContext.WorkshopNoticeOfFaults.CountAsync(ct);
        var folio = $"AVP-{DateTime.UtcNow:yyyyMM}-{(count + 1):D4}";

        var entity = new WorkshopNoticeOfFault
        {
            CompanyId = companyId,
            NoticeFolio = folio,
            VehicleId = dto.VehicleId,
            EconomicNumber = dto.EconomicNumber.ToUpperInvariant(),
            OperatorWorkerId = dto.OperatorWorkerId,
            OperatorName = dto.OperatorName,
            SystemId = dto.SystemId,
            Severity = dto.Severity.ToUpperInvariant(),
            ReportedLocationDesc = dto.ReportedLocationDesc,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            DiagnosticTroubleCodes = dto.DiagnosticTroubleCodes,
            OperatorComments = dto.OperatorComments,
            Status = "PENDIENTE",
            RequiresRoadRescue = dto.RequiresRoadRescue,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "OPERATOR"
        };
        await _dbContext.WorkshopNoticeOfFaults.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);

        var sys = await _dbContext.MechanicalSystemCatalogs.FirstOrDefaultAsync(s => s.Id == dto.SystemId, ct);
        return Result<WorkshopNoticeOfFaultDto>.Success(new WorkshopNoticeOfFaultDto(
            entity.Id, entity.CompanyId, entity.NoticeFolio, entity.VehicleId, entity.EconomicNumber, entity.OperatorWorkerId,
            entity.OperatorName, entity.SystemId, sys?.Name, entity.Severity, entity.ReportedLocationDesc,
            entity.Latitude, entity.Longitude, entity.DiagnosticTroubleCodes, entity.OperatorComments, entity.Status,
            entity.RequiresRoadRescue, null, entity.CreatedAtUtc));
    }

    public async Task<Result<WorkshopNoticeOfFaultDto>> UpdateFaultNoticeStatusAsync(int id, int companyId, string newStatus, int? workOrderId = null, CancellationToken ct = default)
    {
        var notice = await _dbContext.WorkshopNoticeOfFaults
            .FirstOrDefaultAsync(f => f.Id == id && (f.CompanyId == companyId || companyId <= 0), ct);
        if (notice == null) return Result<WorkshopNoticeOfFaultDto>.Failure($"Aviso previo con ID {id} no encontrado.");

        notice.Status = newStatus.ToUpperInvariant();
        if (workOrderId.HasValue) notice.ResultingWorkOrderId = workOrderId.Value;
        notice.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);

        var sys = await _dbContext.MechanicalSystemCatalogs.FirstOrDefaultAsync(s => s.Id == notice.SystemId, ct);
        return Result<WorkshopNoticeOfFaultDto>.Success(new WorkshopNoticeOfFaultDto(
            notice.Id, notice.CompanyId, notice.NoticeFolio, notice.VehicleId, notice.EconomicNumber, notice.OperatorWorkerId,
            notice.OperatorName, notice.SystemId, sys?.Name, notice.Severity, notice.ReportedLocationDesc,
            notice.Latitude, notice.Longitude, notice.DiagnosticTroubleCodes, notice.OperatorComments, notice.Status,
            notice.RequiresRoadRescue, notice.ResultingWorkOrderId, notice.CreatedAtUtc));
    }
}
