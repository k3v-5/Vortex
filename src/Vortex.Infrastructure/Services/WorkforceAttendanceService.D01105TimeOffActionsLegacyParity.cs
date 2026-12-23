using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkforceAttendanceService
{
    public async Task<Result<TimeOffLegacyRecordDto>> SaveTimeOffLegacyAsync(
        int companyId,
        SaveTimeOffLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<TimeOffLegacyRecordDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (!TryValidateHourWindow(request.StartHour, request.EndHour, out var totalHours, out var hourError))
            return Result<TimeOffLegacyRecordDto>.Failure(hourError, "VALIDATION");

        var emp = await _dbContext.Employees
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(e => e.Employment)
            .Include(e => e.DriverProfile)
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == request.EmployeeId && !e.IsDeleted, cancellationToken);

        if (emp is null)
            return Result<TimeOffLegacyRecordDto>.Failure("El colaborador no existe en la empresa.", "NOT_FOUND");

        if (IsOperatorEmployee(emp))
            return Result<TimeOffLegacyRecordDto>.Failure("El trabajador es operador y no aplica para permisos Time-OFF", "OPERATOR_NOT_ELIGIBLE");

        var permissionDate = (request.PermissionDateUtc ?? DateTime.UtcNow).Date;
        var editingId = request.Id ?? 0;

        var duplicateMonthlyExists = await _dbContext.TimeOffRequestRecords
            .IgnoreQueryFilters()
            .AnyAsync(r =>
                r.CompanyId == companyId &&
                !r.IsDeleted &&
                r.Id != editingId &&
                r.EmployeeId == request.EmployeeId &&
                r.LeaveType == TimeOffLeaveType &&
                r.ApprovalStatus != "CANCELLED" &&
                r.StartDate.Year == permissionDate.Year &&
                r.StartDate.Month == permissionDate.Month,
                cancellationToken);

        if (duplicateMonthlyExists)
            return Result<TimeOffLegacyRecordDto>.Failure("No puedes dar de alta otro permiso Time OFF en este mes", "MONTHLY_TIMEOFF_LIMIT");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var employeeNumber = string.IsNullOrWhiteSpace(request.EmployeeNumber) ? emp.EmployeeNumber : request.EmployeeNumber.Trim();
        var fullName = string.IsNullOrWhiteSpace(request.EmployeeFullName) ? emp.FullName : request.EmployeeFullName.Trim();
        var reason = request.Reason?.Trim() ?? string.Empty;

        TimeOffRequestRecord? record;
        if (editingId > 0)
        {
            record = await _dbContext.TimeOffRequestRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => r.Id == editingId && r.CompanyId == companyId && !r.IsDeleted && r.LeaveType == TimeOffLeaveType, cancellationToken);
            if (record is null)
                return Result<TimeOffLegacyRecordDto>.Failure("Solicitud Time OFF no encontrada.", "NOT_FOUND");

            record.StartDate = permissionDate;
            record.EndDate = permissionDate;
            record.TotalDays = Math.Max(1, (int)Math.Ceiling(totalHours / 24m));
            record.Reason = reason;
            record.UpdatedAtUtc = now;
            record.UpdatedBy = actor;
        }
        else
        {
            record = new TimeOffRequestRecord
            {
                CompanyId = companyId,
                Folio = $"TOFF-{companyId}-{permissionDate:yyyyMMdd}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 10000:D4}",
                EmployeeId = emp.Id,
                EmployeeNumber = employeeNumber,
                EmployeeFullName = fullName,
                LeaveType = TimeOffLeaveType,
                StartDate = permissionDate,
                EndDate = permissionDate,
                TotalDays = Math.Max(1, (int)Math.Ceiling(totalHours / 24m)),
                IsPaid = true,
                ApprovalStatus = "PENDING",
                Reason = reason,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.TimeOffRequestRecords.Add(record);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        var ext = await _dbContext.TimeOffLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.TimeOffRequestRecordId == record.Id && !e.IsDeleted, cancellationToken);

        var positionTitle = string.IsNullOrWhiteSpace(request.PositionTitle) ? (emp.Employment?.Position ?? emp.JobTitle) : request.PositionTitle.Trim();
        var department = string.IsNullOrWhiteSpace(request.Department) ? (emp.Employment?.Department ?? string.Empty) : request.Department.Trim();
        var mailBody = $"Solicitud Time OFF #{record.Id} - {fullName} ({permissionDate:dd/MM/yyyy}, {totalHours} hrs)";

        if (ext is null)
        {
            ext = new TimeOffLegacyExtension
            {
                CompanyId = companyId,
                TimeOffRequestRecordId = record.Id,
                HireDateUtc = request.HireDateUtc ?? emp.Employment?.HireDate,
                PositionTitle = positionTitle,
                Department = department,
                SubType = TimeOffLeaveType,
                StartHour = request.StartHour,
                EndHour = request.EndHour,
                TotalHours = totalHours,
                AuthorizerEmailId = request.AuthorizerEmailId,
                AuthorizerEmails = request.AuthorizerEmails?.Trim() ?? string.Empty,
                AuthorizerCopyEmails = request.AuthorizerCopyEmails?.Trim() ?? string.Empty,
                NotificationMessage = mailBody,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.TimeOffLegacyExtensions.Add(ext);
        }
        else
        {
            ext.HireDateUtc = request.HireDateUtc ?? ext.HireDateUtc ?? emp.Employment?.HireDate;
            ext.PositionTitle = positionTitle;
            ext.Department = department;
            ext.StartHour = request.StartHour;
            ext.EndHour = request.EndHour;
            ext.TotalHours = totalHours;
            ext.AuthorizerEmailId = request.AuthorizerEmailId;
            ext.AuthorizerEmails = request.AuthorizerEmails?.Trim() ?? string.Empty;
            ext.AuthorizerCopyEmails = request.AuthorizerCopyEmails?.Trim() ?? string.Empty;
            ext.NotificationMessage = mailBody;
            ext.UpdatedAtUtc = now;
            ext.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<TimeOffLegacyRecordDto>.Success(MapTimeOffLegacyDto(record, ext));
    }

    public async Task<Result<TimeOffLegacyRecordDto>> DeauthorizeTimeOffLegacyAsync(
        DeauthorizeTimeOffLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<TimeOffLegacyRecordDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var record = await _dbContext.TimeOffRequestRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.Id == request.Id && r.CompanyId == request.CompanyId && !r.IsDeleted && r.LeaveType == TimeOffLeaveType, cancellationToken);
        if (record is null)
            return Result<TimeOffLegacyRecordDto>.Failure("Solicitud Time OFF no encontrada.", "NOT_FOUND");

        var ext = await _dbContext.TimeOffLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.TimeOffRequestRecordId == record.Id && !e.IsDeleted, cancellationToken);

        var level = string.IsNullOrWhiteSpace(request.AuthorizationLevel)
            ? "JEFE"
            : request.AuthorizationLevel.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        if (ext is not null)
        {
            if (level == "RH") ext.HrAuthorized = false;
            else ext.ChiefAuthorized = false;
            ext.UpdatedAtUtc = now;
            ext.UpdatedBy = actor;
        }

        record.ApprovalStatus = "PENDING";
        record.ApprovedBy = string.Empty;
        record.ApprovedAtUtc = null;
        record.UpdatedAtUtc = now;
        record.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<TimeOffLegacyRecordDto>.Success(MapTimeOffLegacyDto(record, ext));
    }

    public async Task<Result<string>> DeleteTimeOffLegacyAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var record = await _dbContext.TimeOffRequestRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId && !r.IsDeleted && r.LeaveType == TimeOffLeaveType, cancellationToken);
        if (record is null)
            return Result<string>.Failure("No se pudo eliminar, por favor contacte a soporte.", "NOT_FOUND");

        var ext = await _dbContext.TimeOffLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.TimeOffRequestRecordId == record.Id && !e.IsDeleted, cancellationToken);

        if (record.ApprovalStatus == "APPROVED" || ext?.ChiefAuthorized == true || ext?.HrAuthorized == true)
            return Result<string>.Failure("No se puede eliminar un permiso Time OFF autorizado; desautorícelo primero.", "ALREADY_AUTHORIZED");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        record.IsDeleted = true;
        record.ApprovalStatus = "CANCELLED";
        record.DeletedAtUtc = now;
        record.DeletedBy = actor;

        if (ext is not null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Permiso Time OFF eliminado correctamente.");
    }

    public async Task<Result<SendWorkforceAuthorizationEmailResultDto>> SendTimeOffAuthorizationEmailLegacyAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<SendWorkforceAuthorizationEmailResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var ext = await _dbContext.TimeOffLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.TimeOffRequestRecordId == id && !e.IsDeleted, cancellationToken);

        if (ext is null)
            return Result<SendWorkforceAuthorizationEmailResultDto>.Failure("No se encontró la solicitud Time OFF.", "NOT_FOUND");

        ext.AuthorizationSentCount += 1;
        ext.LastNotificationSentAtUtc = DateTime.UtcNow;
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<SendWorkforceAuthorizationEmailResultDto>.Success(
            new SendWorkforceAuthorizationEmailResultDto(id, "Autorización de Time OFF", ext.AuthorizerEmails, ext.AuthorizerCopyEmails, ext.AuthorizationSentCount, "Correo Enviado"));
    }
}
