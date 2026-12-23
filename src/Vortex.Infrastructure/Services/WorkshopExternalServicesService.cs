using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopExternalServicesService : IWorkshopExternalServicesService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<WorkshopExternalServicesService> _logger;

    private readonly IValidator<CreateExternalRepairWorkOrderDto> _createOrderValidator;
    private readonly IValidator<AuthorizeExternalWorkOrderDto> _authOrderValidator;
    private readonly IValidator<CompleteExternalWorkOrderDto> _completeOrderValidator;
    private readonly IValidator<CreateShopBayAppointmentDto> _createApptValidator;
    private readonly IValidator<ConfirmShopBayAppointmentDto> _confirmApptValidator;
    private readonly IValidator<ReceiveUnitAtShopBayDto> _receiveUnitValidator;
    private readonly IValidator<CreatePreventativeScheduleDto> _createScheduleValidator;
    private readonly IValidator<CreateMaintenanceTaskStandardDto> _createTaskValidator;
    private readonly IValidator<CreateTaskRequiredSupplyDto> _createSupplyValidator;

    public WorkshopExternalServicesService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger<WorkshopExternalServicesService> logger,
        IValidator<CreateExternalRepairWorkOrderDto> createOrderValidator,
        IValidator<AuthorizeExternalWorkOrderDto> authOrderValidator,
        IValidator<CompleteExternalWorkOrderDto> completeOrderValidator,
        IValidator<CreateShopBayAppointmentDto> createApptValidator,
        IValidator<ConfirmShopBayAppointmentDto> confirmApptValidator,
        IValidator<ReceiveUnitAtShopBayDto> receiveUnitValidator,
        IValidator<CreatePreventativeScheduleDto> createScheduleValidator,
        IValidator<CreateMaintenanceTaskStandardDto> createTaskValidator,
        IValidator<CreateTaskRequiredSupplyDto> createSupplyValidator)
    {
        _context = context;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _logger = logger;
        _createOrderValidator = createOrderValidator;
        _authOrderValidator = authOrderValidator;
        _completeOrderValidator = completeOrderValidator;
        _createApptValidator = createApptValidator;
        _confirmApptValidator = confirmApptValidator;
        _receiveUnitValidator = receiveUnitValidator;
        _createScheduleValidator = createScheduleValidator;
        _createTaskValidator = createTaskValidator;
        _createSupplyValidator = createSupplyValidator;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1;
    private IWorkshopExternalServicesPolicy Policy => _policyProvider.GetPolicy<IWorkshopExternalServicesPolicy>(CurrentCompanyId);

    public async Task<Result<WorkshopExternalDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken ct = default)
    {
        try
        {
            var cid = CurrentCompanyId;
            var orders = await _context.ExternalRepairWorkOrders
                .Where(o => o.CompanyId == cid && !o.IsDeleted)
                .ToListAsync(ct);

            var appointments = await _context.ShopBayAppointmentCalendars
                .Where(a => a.CompanyId == cid && !a.IsDeleted)
                .ToListAsync(ct);

            var schedules = await _context.PreventativeMaintenanceSchedules
                .Where(s => s.CompanyId == cid && !s.IsDeleted)
                .ToListAsync(ct);

            var tasks = await _context.MaintenanceTaskStandards
                .Where(t => t.CompanyId == cid && !t.IsDeleted)
                .ToListAsync(ct);

            var totalOrders = orders.Count;
            var pendingApproval = orders.Count(o => o.Status == "GENERADA");
            var activeOutside = orders.Count(o => o.Status == "EN_TALLER_EXTERNO");
            var scheduledAppts = appointments.Count(a => a.Status == "PROGRAMADA" || a.Status == "CONFIRMADA");
            var overduePM = schedules.Count(s => s.Status == "VENCIDO_CRITICO");
            var monthlyCost = orders.Where(o => o.Status == "CONCLUIDA" || o.Status == "CONCILIADA_CXP").Sum(o => o.ActualCostMxn > 0 ? o.ActualCostMxn : o.AuthorizedBudgetMxn);
            var blockedUnits = schedules.Count(s => s.IsOverdue && Policy.BlocksDispatchOnOverduePreventative());

            var summary = new WorkshopExternalDashboardSummaryDto(
                TotalExternalOrders: totalOrders,
                PendingApprovalOrders: pendingApproval,
                ActiveInOutsideShop: activeOutside,
                ScheduledAppointmentsCount: scheduledAppts,
                OverduePreventativesCount: overduePM,
                MonthlyExternalMaintenanceCostMxn: monthlyCost,
                CriticalDispatchBlockedUnits: blockedUnits);

            return Result<WorkshopExternalDashboardSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener dashboard de servicios externos de taller para empresa {CompanyId}", CurrentCompanyId);
            return Result<WorkshopExternalDashboardSummaryDto>.Failure($"Error al calcular métricas de servicios externos: {ex.Message}");
        }
    }
}
