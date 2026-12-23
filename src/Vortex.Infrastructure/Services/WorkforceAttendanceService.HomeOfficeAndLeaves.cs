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
    public async Task<Result<IReadOnlyList<TeleworkHomeOfficeDto>>> GetPendingHomeOfficeAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var records = await _dbContext.TeleworkHomeOfficeRecords
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.WorkDate)
            .Select(x => new TeleworkHomeOfficeDto(
                x.Id,
                x.Folio,
                x.CompanyId,
                x.EmployeeId,
                x.EmployeeNumber,
                x.EmployeeFullName,
                x.Department,
                x.WorkDate,
                x.Reason,
                x.ApprovalStatus,
                x.ApprovedBy,
                x.ApprovedAtUtc,
                x.IpAddress,
                x.HasSignedAgreement,
                x.DeliverablesSummary
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TeleworkHomeOfficeDto>>.Success(records);
    }

    public async Task<Result<TeleworkHomeOfficeDto>> RequestHomeOfficeAsync(int companyId, CreateHomeOfficeRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _policyProvider.GetPolicy<IWorkforceAttendancePolicy>(companyId);

        if (policy.RequiresVpnAuditForHomeOffice && string.IsNullOrWhiteSpace(request.IpAddress))
        {
            return Result<TeleworkHomeOfficeDto>.Failure(
                "VPN_IP_REQUIRED",
                "La política institucional requiere IP corporativa o VPN auditada para solicitudes de Home Office.");
        }

        var folio = $"HO-{companyId}-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}";

        var entity = new TeleworkHomeOfficeRecord
        {
            Folio = folio,
            CompanyId = companyId,
            EmployeeId = request.EmployeeId,
            EmployeeNumber = request.EmployeeNumber,
            EmployeeFullName = request.EmployeeFullName,
            Department = request.Department,
            WorkDate = request.WorkDate,
            Reason = request.Reason,
            ApprovalStatus = "PENDING",
            IpAddress = request.IpAddress,
            HasSignedAgreement = request.HasSignedAgreement,
            DeliverablesSummary = request.DeliverablesSummary
        };

        _dbContext.TeleworkHomeOfficeRecords.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new TeleworkHomeOfficeDto(
            entity.Id, entity.Folio, entity.CompanyId, entity.EmployeeId, entity.EmployeeNumber,
            entity.EmployeeFullName, entity.Department, entity.WorkDate, entity.Reason,
            entity.ApprovalStatus, entity.ApprovedBy, entity.ApprovedAtUtc, entity.IpAddress,
            entity.HasSignedAgreement, entity.DeliverablesSummary
        );

        return Result<TeleworkHomeOfficeDto>.Success(dto);
    }

    public async Task<Result<bool>> AuthorizeHomeOfficeAsync(int companyId, AuthorizeHomeOfficeRequest request, CancellationToken cancellationToken = default)
    {
        var record = await _dbContext.TeleworkHomeOfficeRecords
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (record == null)
            return Result<bool>.Failure("HOME_OFFICE_NOT_FOUND", "Solicitud de Home Office no encontrada.");

        record.ApprovalStatus = request.Approved ? "APPROVED" : "REJECTED";
        record.ApprovedBy = request.ApprovedBy;
        record.ApprovedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }

    public async Task<Result<IReadOnlyList<TimeOffRequestDto>>> GetPendingTimeOffAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var records = await _dbContext.TimeOffRequestRecords
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.StartDate)
            .Select(x => new TimeOffRequestDto(
                x.Id,
                x.Folio,
                x.CompanyId,
                x.EmployeeId,
                x.EmployeeNumber,
                x.EmployeeFullName,
                x.LeaveType,
                x.StartDate,
                x.EndDate,
                x.TotalDays,
                x.IsPaid,
                x.ApprovalStatus,
                x.ApprovedBy,
                x.ApprovedAtUtc,
                x.Reason
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TimeOffRequestDto>>.Success(records);
    }

    public async Task<Result<TimeOffRequestDto>> RequestTimeOffAsync(int companyId, CreateTimeOffRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _policyProvider.GetPolicy<IWorkforceAttendancePolicy>(companyId);

        var advanceDays = (request.StartDate.Date - DateTime.UtcNow.Date).TotalDays;
        if (advanceDays < policy.MinimumAdvanceNoticeDaysTimeOff)
        {
            return Result<TimeOffRequestDto>.Failure(
                "ADVANCE_NOTICE_INSUFFICIENT",
                $"Se requiere una anticipación mínima de {policy.MinimumAdvanceNoticeDaysTimeOff} días para solicitar permisos.");
        }

        var hasOverlap = await _dbContext.TimeOffRequestRecords
            .AnyAsync(x => x.CompanyId == companyId && x.EmployeeId == request.EmployeeId &&
                           x.ApprovalStatus != "REJECTED" && !x.IsDeleted &&
                           x.StartDate <= request.EndDate && x.EndDate >= request.StartDate, cancellationToken);

        if (hasOverlap)
        {
            return Result<TimeOffRequestDto>.Failure(
                "TIME_OFF_OVERLAP",
                "El colaborador ya cuenta con una solicitud o permiso aprobado que coincide con estas fechas.");
        }

        var folio = $"TO-{companyId}-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}";

        var entity = new TimeOffRequestRecord
        {
            Folio = folio,
            CompanyId = companyId,
            EmployeeId = request.EmployeeId,
            EmployeeNumber = request.EmployeeNumber,
            EmployeeFullName = request.EmployeeFullName,
            LeaveType = request.LeaveType,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            TotalDays = request.TotalDays,
            IsPaid = request.IsPaid,
            ApprovalStatus = "PENDING",
            Reason = request.Reason
        };

        _dbContext.TimeOffRequestRecords.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new TimeOffRequestDto(
            entity.Id, entity.Folio, entity.CompanyId, entity.EmployeeId, entity.EmployeeNumber,
            entity.EmployeeFullName, entity.LeaveType, entity.StartDate, entity.EndDate,
            entity.TotalDays, entity.IsPaid, entity.ApprovalStatus, entity.ApprovedBy,
            entity.ApprovedAtUtc, entity.Reason
        );

        return Result<TimeOffRequestDto>.Success(dto);
    }

    public async Task<Result<bool>> AuthorizeTimeOffAsync(int companyId, AuthorizeTimeOffRequest request, CancellationToken cancellationToken = default)
    {
        var record = await _dbContext.TimeOffRequestRecords
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (record == null)
            return Result<bool>.Failure("TIME_OFF_NOT_FOUND", "Solicitud de permiso no encontrada.");

        record.ApprovalStatus = request.Approved ? "APPROVED" : "REJECTED";
        record.ApprovedBy = request.ApprovedBy;
        record.ApprovedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }
}
