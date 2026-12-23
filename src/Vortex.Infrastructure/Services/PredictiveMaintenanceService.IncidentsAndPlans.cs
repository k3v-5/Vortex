using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services
{
    public partial class PredictiveMaintenanceService
    {
        public async Task<Result<IReadOnlyList<WorkshopMaintenanceIncidentDto>>> GetIncidentsAsync(string? status = null, bool? onlyBlocked = null, CancellationToken cancellationToken = default)
        {
            var query = _context.WorkshopMaintenanceIncidents.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(i => i.Status == status);
            }

            if (onlyBlocked.HasValue && onlyBlocked.Value)
            {
                query = query.Where(i => i.BlockDispatch);
            }

            var list = await query
                .OrderByDescending(i => i.IncidentDateUtc)
                .Select(i => new WorkshopMaintenanceIncidentDto(
                    i.Id,
                    i.CompanyId,
                    i.IncidentFolio,
                    i.UnitId,
                    i.UnitEconomicNumber,
                    i.OperatorId,
                    i.OperatorName,
                    i.IncidentDateUtc,
                    i.DtcId,
                    i.SpnFmiCode,
                    i.SystemCategory,
                    i.SeverityLevel,
                    i.DashLamp,
                    i.IncidentDescription,
                    i.Latitude,
                    i.Longitude,
                    i.BlockDispatch,
                    i.BlockOrderCreation,
                    i.WorkshopId,
                    i.WorkshopName,
                    i.AssignedWorkOrderFolio,
                    i.EstimatedLaborCost,
                    i.EstimatedPartsCost,
                    i.EstimatedTowingCost,
                    i.EstimatedTotalCost,
                    i.IsDriverChargeable,
                    i.DriverChargeAmount,
                    i.Status,
                    i.ResolutionNotes,
                    i.ResolvedAtUtc,
                    i.ResolvedBy))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<WorkshopMaintenanceIncidentDto>>.Success(list);
        }

        public async Task<Result<WorkshopMaintenanceIncidentDto>> ReportIncidentAsync(ReportWorkshopIncidentRequest request, CancellationToken cancellationToken = default)
        {
            var validation = await _incidentValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return Result<WorkshopMaintenanceIncidentDto>.Failure(string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage)));
            }

            var dtcEval = Policy.EvaluateDtcSeverity(request.DashLamp, derateRisk: false, request.SystemCategory);

            string severity = dtcEval.Severity;
            if (request.SeverityLevel == "CRITICA" || dtcEval.Severity == "CRITICA")
            {
                severity = "CRITICA";
            }

            bool block = dtcEval.BlockDispatch || severity == "CRITICA";

            string workshopName = string.Empty;
            if (request.WorkshopId.HasValue && request.WorkshopId.Value > 0)
            {
                var ws = await _context.MaintenanceWorkshops.FindAsync(new object[] { request.WorkshopId.Value }, cancellationToken);
                workshopName = ws?.WorkshopName ?? string.Empty;
            }

            decimal totalCost = request.EstimatedLaborCost + request.EstimatedPartsCost + request.EstimatedTowingCost;

            var incident = new WorkshopMaintenanceIncident
            {
                CompanyId = CurrentCompanyId,
                IncidentFolio = $"INC-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                UnitId = request.UnitId,
                UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant(),
                OperatorId = request.OperatorId,
                OperatorName = request.OperatorName?.Trim() ?? string.Empty,
                IncidentDateUtc = DateTime.UtcNow,
                DtcId = request.DtcId,
                SpnFmiCode = request.SpnFmiCode?.Trim() ?? string.Empty,
                SystemCategory = request.SystemCategory.Trim().ToUpperInvariant(),
                SeverityLevel = severity,
                DashLamp = request.DashLamp.Trim().ToUpperInvariant(),
                IncidentDescription = request.IncidentDescription.Trim(),
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                BlockDispatch = block,
                BlockOrderCreation = block,
                WorkshopId = request.WorkshopId,
                WorkshopName = workshopName,
                EstimatedLaborCost = request.EstimatedLaborCost,
                EstimatedPartsCost = request.EstimatedPartsCost,
                EstimatedTowingCost = request.EstimatedTowingCost,
                EstimatedTotalCost = totalCost,
                IsDriverChargeable = request.IsDriverChargeable,
                DriverChargeAmount = request.DriverChargeAmount,
                Status = "ABIERTO",
                CreatedBy = "CONTROL_TOWER"
            };

            _context.WorkshopMaintenanceIncidents.Add(incident);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Incidencia de taller reportada: {Folio} para unidad {Unit}. Bloqueo despacho: {Blocked}", incident.IncidentFolio, incident.UnitEconomicNumber, incident.BlockDispatch);

            var dto = new WorkshopMaintenanceIncidentDto(
                incident.Id,
                incident.CompanyId,
                incident.IncidentFolio,
                incident.UnitId,
                incident.UnitEconomicNumber,
                incident.OperatorId,
                incident.OperatorName,
                incident.IncidentDateUtc,
                incident.DtcId,
                incident.SpnFmiCode,
                incident.SystemCategory,
                incident.SeverityLevel,
                incident.DashLamp,
                incident.IncidentDescription,
                incident.Latitude,
                incident.Longitude,
                incident.BlockDispatch,
                incident.BlockOrderCreation,
                incident.WorkshopId,
                incident.WorkshopName,
                incident.AssignedWorkOrderFolio,
                incident.EstimatedLaborCost,
                incident.EstimatedPartsCost,
                incident.EstimatedTowingCost,
                incident.EstimatedTotalCost,
                incident.IsDriverChargeable,
                incident.DriverChargeAmount,
                incident.Status,
                incident.ResolutionNotes,
                incident.ResolvedAtUtc,
                incident.ResolvedBy);

            return Result<WorkshopMaintenanceIncidentDto>.Success(dto);
        }

        public async Task<Result<WorkshopMaintenanceIncidentDto>> ResolveIncidentAsync(int incidentId, ResolveWorkshopIncidentRequest request, CancellationToken cancellationToken = default)
        {
            var incident = await _context.WorkshopMaintenanceIncidents.FirstOrDefaultAsync(i => i.Id == incidentId, cancellationToken);
            if (incident == null)
            {
                return Result<WorkshopMaintenanceIncidentDto>.Failure($"No se encontró la incidencia con ID {incidentId}.");
            }

            incident.Status = "RESUELTO";
            incident.AssignedWorkOrderFolio = request.AssignedWorkOrderFolio?.Trim() ?? string.Empty;
            incident.ResolutionNotes = request.ResolutionNotes?.Trim() ?? string.Empty;
            incident.BlockDispatch = false;
            incident.BlockOrderCreation = false;
            incident.ResolvedAtUtc = DateTime.UtcNow;
            incident.ResolvedBy = "JEFE_TALLER";
            incident.EstimatedLaborCost = request.ActualLaborCost > 0 ? request.ActualLaborCost : incident.EstimatedLaborCost;
            incident.EstimatedPartsCost = request.ActualPartsCost > 0 ? request.ActualPartsCost : incident.EstimatedPartsCost;
            incident.EstimatedTotalCost = incident.EstimatedLaborCost + incident.EstimatedPartsCost + incident.EstimatedTowingCost;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Incidencia {Folio} resuelta con éxito. Bloqueos levantados.", incident.IncidentFolio);

            var dto = new WorkshopMaintenanceIncidentDto(
                incident.Id,
                incident.CompanyId,
                incident.IncidentFolio,
                incident.UnitId,
                incident.UnitEconomicNumber,
                incident.OperatorId,
                incident.OperatorName,
                incident.IncidentDateUtc,
                incident.DtcId,
                incident.SpnFmiCode,
                incident.SystemCategory,
                incident.SeverityLevel,
                incident.DashLamp,
                incident.IncidentDescription,
                incident.Latitude,
                incident.Longitude,
                incident.BlockDispatch,
                incident.BlockOrderCreation,
                incident.WorkshopId,
                incident.WorkshopName,
                incident.AssignedWorkOrderFolio,
                incident.EstimatedLaborCost,
                incident.EstimatedPartsCost,
                incident.EstimatedTowingCost,
                incident.EstimatedTotalCost,
                incident.IsDriverChargeable,
                incident.DriverChargeAmount,
                incident.Status,
                incident.ResolutionNotes,
                incident.ResolvedAtUtc,
                incident.ResolvedBy);

            return Result<WorkshopMaintenanceIncidentDto>.Success(dto);
        }

        public async Task<Result<IReadOnlyList<PredictiveMaintenancePlanDto>>> GetPlansAsync(CancellationToken cancellationToken = default)
        {
            var plans = await _context.PredictiveMaintenancePlans
                .AsNoTracking()
                .OrderBy(p => p.PlanCode)
                .Select(p => new PredictiveMaintenancePlanDto(
                    p.Id,
                    p.CompanyId,
                    p.PlanCode,
                    p.PlanName,
                    p.VehicleModelFamily,
                    p.ServiceType,
                    p.IntervalKm,
                    p.IntervalHours,
                    p.AdvanceWarningKm,
                    p.AdvanceWarningHours,
                    p.GraceExcessKmAllowed,
                    p.EstimatedDurationHours,
                    p.ChecklistSummary,
                    p.Status))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<PredictiveMaintenancePlanDto>>.Success(plans);
        }

        public async Task<Result<PredictiveMaintenancePlanDto>> CreatePlanAsync(CreatePredictiveMaintenancePlanRequest request, CancellationToken cancellationToken = default)
        {
            var validation = await _planValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return Result<PredictiveMaintenancePlanDto>.Failure(string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage)));
            }

            var plan = new PredictiveMaintenancePlan
            {
                CompanyId = CurrentCompanyId,
                PlanCode = request.PlanCode.Trim().ToUpperInvariant(),
                PlanName = request.PlanName.Trim(),
                VehicleModelFamily = request.VehicleModelFamily.Trim(),
                ServiceType = request.ServiceType.Trim().ToUpperInvariant(),
                IntervalKm = request.IntervalKm,
                IntervalHours = request.IntervalHours,
                AdvanceWarningKm = request.AdvanceWarningKm,
                AdvanceWarningHours = request.AdvanceWarningHours,
                GraceExcessKmAllowed = request.GraceExcessKmAllowed,
                EstimatedDurationHours = request.EstimatedDurationHours,
                ChecklistSummary = request.ChecklistSummary?.Trim() ?? string.Empty,
                Status = "ACTIVO",
                CreatedBy = "ING_MANTENIMIENTO"
            };

            _context.PredictiveMaintenancePlans.Add(plan);
            await _context.SaveChangesAsync(cancellationToken);

            var dto = new PredictiveMaintenancePlanDto(
                plan.Id,
                plan.CompanyId,
                plan.PlanCode,
                plan.PlanName,
                plan.VehicleModelFamily,
                plan.ServiceType,
                plan.IntervalKm,
                plan.IntervalHours,
                plan.AdvanceWarningKm,
                plan.AdvanceWarningHours,
                plan.GraceExcessKmAllowed,
                plan.EstimatedDurationHours,
                plan.ChecklistSummary,
                plan.Status);

            return Result<PredictiveMaintenancePlanDto>.Success(dto);
        }

        public async Task<Result<IReadOnlyList<PredictiveUnitServiceProjectionDto>>> GetUnitServiceProjectionsAsync(CancellationToken cancellationToken = default)
        {
            var plans = await _context.PredictiveMaintenancePlans
                .AsNoTracking()
                .Where(p => p.Status == "ACTIVO")
                .ToListAsync(cancellationToken);

            var defaultPlan = plans.FirstOrDefault() ?? new PredictiveMaintenancePlan
            {
                PlanCode = "PLAN-ESTANDAR",
                ServiceType = "SERVICIO_A",
                IntervalKm = 25000.0m,
                AdvanceWarningKm = 2000.0m
            };

            var latestTelematics = await _context.EcmTelematicsIngestions
                .AsNoTracking()
                .GroupBy(e => e.UnitId)
                .Select(g => g.OrderByDescending(x => x.IngestionTimestampUtc).First())
                .ToListAsync(cancellationToken);

            var projections = new List<PredictiveUnitServiceProjectionDto>();

            foreach (var telem in latestTelematics)
            {
                var plan = plans.FirstOrDefault(p => p.VehicleModelFamily.Contains("Kenworth") || p.VehicleModelFamily.Contains("Freightliner")) ?? defaultPlan;

                decimal interval = plan.IntervalKm > 0 ? plan.IntervalKm : 25000.0m;
                long serviceCount = (long)(telem.OdometerKm / interval);
                decimal lastServiceOdo = serviceCount * interval;
                decimal nextServiceKm = (serviceCount + 1) * interval;

                var evaluation = Policy.EvaluatePredictiveService(telem.OdometerKm, lastServiceOdo, interval, plan.AdvanceWarningKm);

                projections.Add(new PredictiveUnitServiceProjectionDto(
                    UnitId: telem.UnitId,
                    UnitEconomicNumber: telem.UnitEconomicNumber,
                    CurrentOdometerKm: telem.OdometerKm,
                    LastServiceOdometerKm: lastServiceOdo,
                    NextServiceKm: nextServiceKm,
                    KmRemaining: evaluation.KmRemaining,
                    Status: evaluation.Status,
                    RequiresAppointment: evaluation.RequiresWorkshopAppointment,
                    IsOverdue: evaluation.IsOverdue,
                    PlanCode: plan.PlanCode,
                    ServiceType: plan.ServiceType));
            }

            return Result<IReadOnlyList<PredictiveUnitServiceProjectionDto>>.Success(projections.OrderBy(p => p.KmRemaining).ToList());
        }
    }
}
