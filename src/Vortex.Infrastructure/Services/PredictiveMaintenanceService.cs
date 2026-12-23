using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services
{
    public partial class PredictiveMaintenanceService : IPredictiveMaintenanceService
    {
        private readonly VortexDbContext _context;
        private readonly ITenantPolicyProvider _policyProvider;
        private readonly ITenantContext _tenantContext;
        private readonly ILogger<PredictiveMaintenanceService> _logger;

        private readonly IValidator<CreateMaintenanceWorkshopRequest> _workshopValidator;
        private readonly IValidator<CreateDiagnosticTroubleCodeRequest> _dtcValidator;
        private readonly IValidator<RecordEcmTelematicsRequest> _ecmValidator;
        private readonly IValidator<ReportWorkshopIncidentRequest> _incidentValidator;
        private readonly IValidator<CreatePredictiveMaintenancePlanRequest> _planValidator;

        public PredictiveMaintenanceService(
            VortexDbContext context,
            ITenantPolicyProvider policyProvider,
            ITenantContext tenantContext,
            ILogger<PredictiveMaintenanceService> logger,
            IValidator<CreateMaintenanceWorkshopRequest> workshopValidator,
            IValidator<CreateDiagnosticTroubleCodeRequest> dtcValidator,
            IValidator<RecordEcmTelematicsRequest> ecmValidator,
            IValidator<ReportWorkshopIncidentRequest> incidentValidator,
            IValidator<CreatePredictiveMaintenancePlanRequest> planValidator)
        {
            _context = context;
            _policyProvider = policyProvider;
            _tenantContext = tenantContext;
            _logger = logger;
            _workshopValidator = workshopValidator;
            _dtcValidator = dtcValidator;
            _ecmValidator = ecmValidator;
            _incidentValidator = incidentValidator;
            _planValidator = planValidator;
        }

        private int CurrentCompanyId => _tenantContext.CurrentCompanyId == 0 ? 1 : _tenantContext.CurrentCompanyId;
        private IPredictiveMaintenancePolicy Policy => _policyProvider.GetPolicy<IPredictiveMaintenancePolicy>(CurrentCompanyId);

        public async Task<Result<PredictiveMaintenanceSummaryDto>> GetSummaryAsync(CancellationToken cancellationToken = default)
        {
            var workshops = await _context.MaintenanceWorkshops.AsNoTracking().CountAsync(cancellationToken);
            var activeIncidents = await _context.WorkshopMaintenanceIncidents
                .AsNoTracking()
                .Where(i => i.Status == "ABIERTO" || i.Status == "EN_TALLER")
                .ToListAsync(cancellationToken);

            int blockedUnits = activeIncidents.Count(i => i.BlockDispatch);
            int criticalDtc = activeIncidents.Count(i => i.SeverityLevel == "CRITICA" || i.DashLamp == "RED_STOP_LAMP");

            var latestTelematics = await _context.EcmTelematicsIngestions
                .AsNoTracking()
                .GroupBy(e => e.UnitId)
                .Select(g => g.OrderByDescending(x => x.IngestionTimestampUtc).First())
                .ToListAsync(cancellationToken);

            decimal avgOdometer = latestTelematics.Any() ? latestTelematics.Average(t => t.OdometerKm) : 0m;
            int lowDefUnits = latestTelematics.Count(t => t.DefLevelPercentage <= Policy.CriticalDefThresholdPercentage);

            var plans = await _context.PredictiveMaintenancePlans
                .AsNoTracking()
                .Where(p => p.Status == "ACTIVO")
                .ToListAsync(cancellationToken);

            decimal defaultInterval = plans.FirstOrDefault()?.IntervalKm ?? 25000.0m;
            decimal defaultAdvance = plans.FirstOrDefault()?.AdvanceWarningKm ?? 2000.0m;

            int overdueCount = 0;
            int upcomingCount = 0;

            foreach (var telem in latestTelematics)
            {
                var evaluation = Policy.EvaluatePredictiveService(telem.OdometerKm, 0m, defaultInterval, defaultAdvance);
                if (evaluation.IsOverdue) overdueCount++;
                else if (evaluation.Status == "PROXIMO_A_VENCER") upcomingCount++;
            }

            var summary = new PredictiveMaintenanceSummaryDto(
                TotalWorkshops: workshops,
                ActiveIncidentsCount: activeIncidents.Count,
                BlockedUnitsCount: blockedUnits,
                CriticalDtcAlertsCount: criticalDtc,
                UnitsOverdueServiceCount: overdueCount,
                UnitsUpcomingServiceCount: upcomingCount,
                AverageFleetOdometerKm: Math.Round(avgOdometer, 1),
                FleetLowDefUnitsCount: lowDefUnits);

            return Result<PredictiveMaintenanceSummaryDto>.Success(summary);
        }

        public async Task<Result<IReadOnlyList<MaintenanceWorkshopDto>>> GetWorkshopsAsync(CancellationToken cancellationToken = default)
        {
            var workshops = await _context.MaintenanceWorkshops
                .AsNoTracking()
                .OrderBy(w => w.WorkshopCode)
                .Select(w => new MaintenanceWorkshopDto(
                    w.Id,
                    w.CompanyId,
                    w.WorkshopCode,
                    w.WorkshopName,
                    w.WorkshopType,
                    w.YardLocation,
                    w.Address,
                    w.ContactPhone,
                    w.ManagerName,
                    w.CapacityBays,
                    w.HourlyLaborRate,
                    w.IsActive,
                    w.Status))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<MaintenanceWorkshopDto>>.Success(workshops);
        }

        public async Task<Result<MaintenanceWorkshopDto>> GetWorkshopByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var w = await _context.MaintenanceWorkshops
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (w == null)
            {
                return Result<MaintenanceWorkshopDto>.Failure($"No se encontró el taller de mantenimiento con ID {id}.");
            }

            return Result<MaintenanceWorkshopDto>.Success(new MaintenanceWorkshopDto(
                w.Id,
                w.CompanyId,
                w.WorkshopCode,
                w.WorkshopName,
                w.WorkshopType,
                w.YardLocation,
                w.Address,
                w.ContactPhone,
                w.ManagerName,
                w.CapacityBays,
                w.HourlyLaborRate,
                w.IsActive,
                w.Status));
        }

        public async Task<Result<MaintenanceWorkshopDto>> CreateWorkshopAsync(CreateMaintenanceWorkshopRequest request, CancellationToken cancellationToken = default)
        {
            var validation = await _workshopValidator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
            {
                return Result<MaintenanceWorkshopDto>.Failure(string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage)));
            }

            var workshop = new MaintenanceWorkshop
            {
                CompanyId = CurrentCompanyId,
                WorkshopCode = request.WorkshopCode.Trim().ToUpperInvariant(),
                WorkshopName = request.WorkshopName.Trim(),
                WorkshopType = request.WorkshopType.Trim().ToUpperInvariant(),
                YardLocation = request.YardLocation?.Trim() ?? string.Empty,
                Address = request.Address?.Trim() ?? string.Empty,
                ContactPhone = request.ContactPhone?.Trim() ?? string.Empty,
                ManagerName = request.ManagerName?.Trim() ?? string.Empty,
                CapacityBays = request.CapacityBays,
                HourlyLaborRate = request.HourlyLaborRate,
                IsActive = true,
                Status = "ACTIVO",
                CreatedBy = "OPERADOR"
            };

            _context.MaintenanceWorkshops.Add(workshop);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Taller de mantenimiento registrado con éxito: {Code} ({Name})", workshop.WorkshopCode, workshop.WorkshopName);

            return await GetWorkshopByIdAsync(workshop.Id, cancellationToken);
        }
    }
}
