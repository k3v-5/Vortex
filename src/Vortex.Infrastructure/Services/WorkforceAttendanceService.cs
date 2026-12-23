using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.WorkforceAttendance.DTOs;
using Vortex.Application.Features.WorkforceAttendance.Services;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Infrastructure.Services;

public partial class WorkforceAttendanceService : IWorkforceAttendanceService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;

    public WorkforceAttendanceService(VortexDbContext dbContext, ITenantPolicyProvider policyProvider)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
    }

    public async Task<Result<WorkforceAttendanceKpisDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var pendingOvertime = await _dbContext.OvertimeWorkRecords
            .Where(x => x.CompanyId == companyId && x.ApprovalStatus == "PENDING" && !x.IsDeleted)
            .ToListAsync(cancellationToken);

        var activeHomeOffice = await _dbContext.TeleworkHomeOfficeRecords
            .CountAsync(x => x.CompanyId == companyId && x.ApprovalStatus == "APPROVED" && x.WorkDate.Date == DateTime.UtcNow.Date && !x.IsDeleted, cancellationToken);

        var onTimeOff = await _dbContext.TimeOffRequestRecords
            .CountAsync(x => x.CompanyId == companyId && x.ApprovalStatus == "APPROVED" && x.StartDate <= DateTime.UtcNow.Date && x.EndDate >= DateTime.UtcNow.Date && !x.IsDeleted, cancellationToken);

        var todayPunches = await _dbContext.BiometricAttendanceLogs
            .CountAsync(x => x.CompanyId == companyId && x.CheckTimestampUtc.Date == DateTime.UtcNow.Date && !x.IsDeleted, cancellationToken);

        var openIncidents = await _dbContext.OperationalIncidentRecords
            .CountAsync(x => x.CompanyId == companyId && (x.Status == "OPEN" || x.Status == "INVESTIGATING") && !x.IsDeleted, cancellationToken);

        var wageTabulator = await _dbContext.MinimumWageTabulators
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.EffectiveDate)
            .FirstOrDefaultAsync(cancellationToken);

        var kpis = new WorkforceAttendanceKpisDto(
            TotalPendingOvertimeRequests: pendingOvertime.Count,
            TotalPendingOvertimeHours: pendingOvertime.Sum(x => x.HoursRequested),
            ActiveHomeOfficeWorkersToday: activeHomeOffice,
            WorkersOnTimeOffToday: onTimeOff,
            TotalBiometricPunchesToday: todayPunches,
            OpenOperationalIncidents: openIncidents,
            CurrentGeneralMinimumWageMxn: wageTabulator?.GeneralMinimumWageMxn ?? 248.93m,
            CurrentNorthernBorderWageMxn: wageTabulator?.NorthernBorderMinimumWageMxn ?? 374.89m
        );

        return Result<WorkforceAttendanceKpisDto>.Success(kpis);
    }
}
