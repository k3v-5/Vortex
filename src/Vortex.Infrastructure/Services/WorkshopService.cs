using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService : IWorkshopService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CreateMaintenanceRoutinePlanRequest> _routineValidator;
    private readonly IValidator<CreateWorkshopStandardTaskRequest> _taskValidator;
    private readonly IValidator<CreateWorkshopAppointmentRequest> _appointmentValidator;
    private readonly IValidator<CreateExternalWorkshopOrderRequest> _externalOrderValidator;
    private readonly IValidator<AuthorizeExternalWorkshopOrderRequest> _authorizeExternalValidator;
    private readonly IValidator<StartWorkshopTaskTimeLogRequest> _timeLogValidator;
    private readonly IValidator<UpdateWorkshopStandardTaskRequest>? _updateTaskValidator;

    public WorkshopService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        IValidator<CreateMaintenanceRoutinePlanRequest> routineValidator,
        IValidator<CreateWorkshopStandardTaskRequest> taskValidator,
        IValidator<CreateWorkshopAppointmentRequest> appointmentValidator,
        IValidator<CreateExternalWorkshopOrderRequest> externalOrderValidator,
        IValidator<AuthorizeExternalWorkshopOrderRequest> authorizeExternalValidator,
        IValidator<StartWorkshopTaskTimeLogRequest> timeLogValidator,
        IValidator<UpdateWorkshopStandardTaskRequest>? updateTaskValidator = null)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _routineValidator = routineValidator;
        _taskValidator = taskValidator;
        _appointmentValidator = appointmentValidator;
        _externalOrderValidator = externalOrderValidator;
        _authorizeExternalValidator = authorizeExternalValidator;
        _timeLogValidator = timeLogValidator;
        _updateTaskValidator = updateTaskValidator;
    }

    private int ResolveCompanyId(int? companyId)
    {
        if (companyId.HasValue && companyId.Value > 0)
            return companyId.Value;
        return _tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 0;
    }

    public async Task<Result<WorkshopAppointmentDto>> CreateAppointmentAsync(CreateWorkshopAppointmentRequest request, int? companyId = null, CancellationToken ct = default)
    {
        var validation = await _appointmentValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<WorkshopAppointmentDto>.Failure($"Validación fallida: {errors}");
        }

        int targetCompanyId = ResolveCompanyId(companyId);

        string folio = $"CITA-{DateTime.UtcNow.Year}-{DateTime.UtcNow.Ticks % 100000:D5}";

        var appointment = new WorkshopAppointment
        {
            CompanyId = targetCompanyId,
            AppointmentFolio = folio,
            UnitId = request.UnitId,
            EconomicNumber = request.EconomicNumber.Trim().ToUpperInvariant(),
            VehicleType = request.VehicleType.Trim(),
            WorkshopFacilityId = request.WorkshopFacilityId,
            WorkshopName = request.WorkshopName.Trim(),
            ScheduledDateTimeUtc = request.ScheduledDateTimeUtc,
            ServiceType = request.ServiceType,
            RoutinePlanId = request.RoutinePlanId,
            BayAssigned = request.BayAssigned.Trim(),
            OperatorName = request.OperatorName?.Trim() ?? string.Empty,
            ReasonForVisit = request.ReasonForVisit?.Trim() ?? string.Empty,
            Status = WorkshopAppointmentStatus.Programada,
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedBy = "SYSTEM"
        };

        _dbContext.WorkshopAppointments.Add(appointment);
        await _dbContext.SaveChangesAsync(ct);

        return Result<WorkshopAppointmentDto>.Success(MapToAppointmentDto(appointment));
    }

    public async Task<Result<IReadOnlyList<WorkshopAppointmentDto>>> GetAppointmentsAsync(int? companyId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);

        var list = await _dbContext.WorkshopAppointments
            .AsNoTracking()
            .Where(a => a.CompanyId == targetCompanyId)
            .OrderByDescending(a => a.ScheduledDateTimeUtc)
            .ToListAsync(ct);

        return Result<IReadOnlyList<WorkshopAppointmentDto>>.Success(list.Select(MapToAppointmentDto).ToList());
    }

    public async Task<Result<WorkshopAppointmentDto>> UpdateAppointmentStatusAsync(int id, UpdateWorkshopAppointmentStatusRequest request, int? companyId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);

        var appointment = await _dbContext.WorkshopAppointments
            .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == targetCompanyId, ct);

        if (appointment == null)
            return Result<WorkshopAppointmentDto>.Failure($"La cita con ID {id} no existe.");

        appointment.Status = request.Status;
        if (request.GeneratedWorkOrderId.HasValue)
        {
            appointment.GeneratedWorkOrderId = request.GeneratedWorkOrderId.Value;
        }
        if (!string.IsNullOrWhiteSpace(request.Notes))
        {
            appointment.Notes = request.Notes.Trim();
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<WorkshopAppointmentDto>.Success(MapToAppointmentDto(appointment));
    }

    public async Task<Result<WorkshopDashboardSummaryDto>> GetDashboardSummaryAsync(int? companyId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);

        int appointmentsCount = await _dbContext.WorkshopAppointments
            .CountAsync(a => a.CompanyId == targetCompanyId && a.Status == WorkshopAppointmentStatus.Programada, ct);

        int externalOrdersCount = await _dbContext.ExternalWorkshopOrders
            .CountAsync(o => o.CompanyId == targetCompanyId && (o.Status == ExternalWorkOrderStatus.Cotizado || o.Status == ExternalWorkOrderStatus.Autorizado || o.Status == ExternalWorkOrderStatus.EnReparacion), ct);

        int activeMechanicsCount = await _dbContext.WorkshopMechanicTimeLogs
            .CountAsync(l => l.CompanyId == targetCompanyId && l.TaskStatus == WorkshopTaskStatus.EnProceso, ct);

        int openWorkOrdersCount = await _dbContext.WorkOrders
            .CountAsync(w => w.CompanyId == targetCompanyId && w.Status != "COMPLETADA" && w.Status != "CANCELADA", ct);

        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var completedOrders = await _dbContext.WorkOrders
            .Include(w => w.Costs)
            .Include(w => w.Schedule)
            .Where(w => w.CompanyId == targetCompanyId && w.Status == "COMPLETADA" && w.Schedule != null && w.Schedule.ClosedDate >= startOfMonth)
            .ToListAsync(ct);

        decimal internalCost = completedOrders.Sum(w => w.Costs != null ? w.Costs.TotalCost : 0m);

        decimal totalExternalCost = await _dbContext.ExternalWorkshopOrders
            .Where(o => o.CompanyId == targetCompanyId && o.Status == ExternalWorkOrderStatus.RecibidoConforme && (o.ActualReceivedDateUtc >= startOfMonth || o.ServiceDateUtc >= startOfMonth))
            .SumAsync(o => o.InvoicedAmountFinal, ct);

        int overduePreventiveCount = await _dbContext.PreventiveServiceForecasts
            .CountAsync(f => f.CompanyId == targetCompanyId && (f.AlertStatus == "VENCIDO" || f.RemainingKilometers <= 0 || f.RemainingDays <= 0), ct);

        return Result<WorkshopDashboardSummaryDto>.Success(new WorkshopDashboardSummaryDto(
            CompanyId: targetCompanyId,
            OpenWorkOrdersCount: openWorkOrdersCount,
            ScheduledAppointmentsCount: appointmentsCount,
            ActiveExternalOrdersCount: externalOrdersCount,
            ActiveMechanicsInServiceCount: activeMechanicsCount,
            TotalMaintenanceCostMonth: internalCost + totalExternalCost,
            OverduePreventiveVehiclesCount: overduePreventiveCount
        ));
    }

    private static WorkshopAppointmentDto MapToAppointmentDto(WorkshopAppointment a) => new(
        a.Id,
        a.CompanyId,
        a.AppointmentFolio,
        a.UnitId,
        a.EconomicNumber,
        a.VehicleType,
        a.WorkshopFacilityId,
        a.WorkshopName,
        a.ScheduledDateTimeUtc,
        a.ServiceType,
        a.RoutinePlanId,
        a.BayAssigned,
        a.OperatorName,
        a.ReasonForVisit,
        a.Status,
        a.GeneratedWorkOrderId,
        a.Notes
    );
}
