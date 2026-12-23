using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FleetPreventiveMaintenance;
using Vortex.Application.Features.FleetPreventiveMaintenance.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class FleetPreventiveMaintenanceService : IFleetPreventiveMaintenanceService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;

    public FleetPreventiveMaintenanceService(VortexDbContext dbContext, ITenantPolicyProvider policyProvider)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
    }

    public async Task<Result<PreventiveMaintenanceKpiDto>> GetKpiSummaryAsync(int companyId, CancellationToken ct = default)
    {
        var forecastQuery = _dbContext.PreventiveServiceForecasts
            .AsNoTracking()
            .Where(f => companyId <= 0 || f.CompanyId == companyId);

        var totalVehicles = await forecastQuery.CountAsync(ct);
        var upToDate = await forecastQuery.CountAsync(f => f.AlertStatus == "OK", ct);
        var dueSoon = await forecastQuery.CountAsync(f => f.AlertStatus == "PROXIMO", ct);
        var overdue = await forecastQuery.CountAsync(f => f.AlertStatus == "VENCIDO" || f.AlertStatus == "URGENTE", ct);

        var activeAppointments = await _dbContext.PreventiveWorkshopAppointments
            .AsNoTracking()
            .CountAsync(a => (companyId <= 0 || a.CompanyId == companyId) && a.AppointmentStatus != "CANCELLED" && a.AppointmentStatus != "COMPLETED", ct);

        var pendingFaults = await _dbContext.WorkshopNoticeOfFaults
            .AsNoTracking()
            .CountAsync(f => (companyId <= 0 || f.CompanyId == companyId) && f.Status == "PENDIENTE", ct);

        var billablesQuery = _dbContext.MaintenanceBillableOrders
            .AsNoTracking()
            .Where(b => (companyId <= 0 || b.CompanyId == companyId) && b.BillingStatus == "PENDIENTE");

        var billableCount = await billablesQuery.CountAsync(ct);
        var billableTotal = await billablesQuery.SumAsync(b => (decimal?)b.TotalAmount, ct) ?? 0m;

        var kpis = new PreventiveMaintenanceKpiDto(
            TotalActiveVehicles: totalVehicles,
            UpToDateVehicles: upToDate,
            DueSoonVehicles: dueSoon,
            OverdueVehicles: overdue,
            ActiveWorkshopAppointments: activeAppointments,
            PendingFaultNotices: pendingFaults,
            PendingBillableOrdersCount: billableCount,
            PendingBillableOrdersTotalAmount: billableTotal
        );

        return Result<PreventiveMaintenanceKpiDto>.Success(kpis);
    }
}
