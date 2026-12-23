using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.WorkforceAttendance.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class WorkforceAttendanceService
{
    public async Task<Result<IReadOnlyList<OvertimeWorkDto>>> GetPendingOvertimeAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var records = await _dbContext.OvertimeWorkRecords
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.ShiftDate)
            .Select(x => new OvertimeWorkDto(
                x.Id,
                x.Folio,
                x.CompanyId,
                x.EmployeeId,
                x.EmployeeNumber,
                x.EmployeeFullName,
                x.Department,
                x.ShiftDate,
                x.HoursRequested,
                x.OvertimeType,
                x.HourlyRateMxn,
                x.TotalAmountMxn,
                x.Reason,
                x.ApprovalStatus,
                x.ApprovedBy,
                x.ApprovedAtUtc,
                x.RejectionReason
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<OvertimeWorkDto>>.Success(records);
    }

    public async Task<Result<OvertimeWorkDto>> RequestOvertimeAsync(int companyId, CreateOvertimeRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _policyProvider.GetPolicy<IWorkforceAttendancePolicy>(companyId);

        var weekStart = request.ShiftDate.Date.AddDays(-(int)request.ShiftDate.DayOfWeek);
        var weekEnd = weekStart.AddDays(7);

        var currentWeeklyHours = await _dbContext.OvertimeWorkRecords
            .Where(x => x.CompanyId == companyId && x.EmployeeId == request.EmployeeId &&
                        x.ShiftDate >= weekStart && x.ShiftDate < weekEnd &&
                        x.ApprovalStatus != "REJECTED" && !x.IsDeleted)
            .SumAsync(x => x.HoursRequested, cancellationToken);

        if (currentWeeklyHours + request.HoursRequested > policy.MaxOvertimeHoursPerWeek)
        {
            return Result<OvertimeWorkDto>.Failure(
                "MAX_OVERTIME_EXCEEDED",
                $"La solicitud excede el límite máximo de horas extras semanales ({policy.MaxOvertimeHoursPerWeek} hrs). Horas acumuladas: {currentWeeklyHours} hrs.");
        }

        var multiplier = request.OvertimeType == "TRIPLE" ? 3.0m : 2.0m;
        var totalAmount = request.HoursRequested * request.HourlyRateMxn * multiplier;
        var folio = $"OT-{companyId}-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}";

        var entity = new OvertimeWorkRecord
        {
            Folio = folio,
            CompanyId = companyId,
            EmployeeId = request.EmployeeId,
            EmployeeNumber = request.EmployeeNumber,
            EmployeeFullName = request.EmployeeFullName,
            Department = request.Department,
            ShiftDate = request.ShiftDate,
            HoursRequested = request.HoursRequested,
            OvertimeType = request.OvertimeType,
            HourlyRateMxn = request.HourlyRateMxn,
            TotalAmountMxn = totalAmount,
            Reason = request.Reason,
            ApprovalStatus = "PENDING"
        };

        _dbContext.OvertimeWorkRecords.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new OvertimeWorkDto(
            entity.Id, entity.Folio, entity.CompanyId, entity.EmployeeId, entity.EmployeeNumber,
            entity.EmployeeFullName, entity.Department, entity.ShiftDate, entity.HoursRequested,
            entity.OvertimeType, entity.HourlyRateMxn, entity.TotalAmountMxn, entity.Reason,
            entity.ApprovalStatus, entity.ApprovedBy, entity.ApprovedAtUtc, entity.RejectionReason
        );

        return Result<OvertimeWorkDto>.Success(dto);
    }

    public async Task<Result<bool>> AuthorizeOvertimeAsync(int companyId, AuthorizeOvertimeRequest request, CancellationToken cancellationToken = default)
    {
        var record = await _dbContext.OvertimeWorkRecords
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (record == null)
            return Result<bool>.Failure("OVERTIME_NOT_FOUND", "Solicitud de tiempo extra no encontrada.");

        record.ApprovalStatus = request.Approved ? "APPROVED" : "REJECTED";
        record.ApprovedBy = request.ApprovedBy;
        record.ApprovedAtUtc = DateTime.UtcNow;
        if (!request.Approved)
            record.RejectionReason = request.RejectionReason ?? "Rechazado por supervisión operativa.";

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }
}
