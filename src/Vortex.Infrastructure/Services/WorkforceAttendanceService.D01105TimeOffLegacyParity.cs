using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkforceAttendanceService
{
    private const string TimeOffLeaveType = "TIME-OFF";

    public async Task<Result<IReadOnlyList<IncidentAuthorizationEmailOptionDto>>> GetIncidentAuthorizationEmailsLegacyAsync(
        int companyId,
        string? positionFilter = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<IncidentAuthorizationEmailOptionDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _dbContext.IncidentAuthorizationEmailRecipients
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.Status == "ACTIVO");

        if (!string.IsNullOrWhiteSpace(positionFilter))
        {
            var term = positionFilter.Trim().ToUpperInvariant();
            query = query.Where(x => x.PositionTitle.ToUpper().Contains(term));
        }

        IReadOnlyList<IncidentAuthorizationEmailOptionDto> list = await query
            .OrderBy(x => x.PositionTitle)
            .Select(x => new IncidentAuthorizationEmailOptionDto(x.Id, x.PositionTitle, x.EmailsCsv, x.CopyOnAutomatic))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<IncidentAuthorizationEmailOptionDto>>.Success(list);
    }

    public async Task<Result<IncidentAuthorizationEmailOptionDto>> SaveIncidentAuthorizationEmailLegacyAsync(
        SaveIncidentAuthorizationEmailRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<IncidentAuthorizationEmailOptionDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        if (string.IsNullOrWhiteSpace(request.PositionTitle) || string.IsNullOrWhiteSpace(request.EmailsCsv))
            return Result<IncidentAuthorizationEmailOptionDto>.Failure("Puesto y correos de autorización requeridos.", "VALIDATION");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        IncidentAuthorizationEmailRecipient? entity;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.IncidentAuthorizationEmailRecipients
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken);
            if (entity is null)
                return Result<IncidentAuthorizationEmailOptionDto>.Failure("Registro de correos no encontrado.", "NOT_FOUND");

            entity.PositionTitle = request.PositionTitle.Trim();
            entity.EmailsCsv = request.EmailsCsv.Trim();
            entity.CopyOnAutomatic = request.CopyOnAutomatic;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new IncidentAuthorizationEmailRecipient
            {
                CompanyId = request.CompanyId,
                PositionTitle = request.PositionTitle.Trim(),
                EmailsCsv = request.EmailsCsv.Trim(),
                CopyOnAutomatic = request.CopyOnAutomatic,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.IncidentAuthorizationEmailRecipients.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<IncidentAuthorizationEmailOptionDto>.Success(
            new IncidentAuthorizationEmailOptionDto(entity.Id, entity.PositionTitle, entity.EmailsCsv, entity.CopyOnAutomatic));
    }

    public async Task<Result<TimeOffEmployeeInfoDto>> GetTimeOffEmployeeInfoLegacyAsync(
        int companyId,
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<TimeOffEmployeeInfoDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var emp = await _dbContext.Employees
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(e => e.Employment)
            .Include(e => e.DriverProfile)
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == employeeId && !e.IsDeleted, cancellationToken);

        if (emp is null)
            return Result<TimeOffEmployeeInfoDto>.Failure("Trabajador no encontrado.", "NOT_FOUND");

        var isOperator = IsOperatorEmployee(emp);
        var position = emp.Employment?.Position ?? emp.JobTitle;
        var department = emp.Employment?.Department ?? string.Empty;
        var showHrGrid = !isOperator && department.Contains("RH", StringComparison.OrdinalIgnoreCase);
        var message = isOperator
            ? "El trabajador es operador y no aplica para permisos Time-OFF"
            : string.Empty;

        return Result<TimeOffEmployeeInfoDto>.Success(new TimeOffEmployeeInfoDto(
            isOperator ? -1 : emp.Id,
            emp.EmployeeNumber,
            emp.FullName,
            emp.Employment?.HireDate,
            position,
            department,
            !isOperator,
            showHrGrid,
            message));
    }

    public async Task<Result<IReadOnlyList<TimeOffLegacyRecordDto>>> GetTimeOffHistoryLegacyAsync(
        int companyId,
        int? employeeId = null,
        int? year = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TimeOffLegacyRecordDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _dbContext.TimeOffRequestRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted && r.LeaveType == TimeOffLeaveType);

        if (employeeId.HasValue && employeeId.Value > 0)
            query = query.Where(r => r.EmployeeId == employeeId.Value);

        if (year.HasValue && year.Value > 0)
            query = query.Where(r => r.StartDate.Year == year.Value);

        var records = await query.OrderByDescending(r => r.StartDate).ThenByDescending(r => r.Id).ToListAsync(cancellationToken);
        var recordIds = records.Select(r => r.Id).ToList();
        var extMap = recordIds.Count == 0
            ? new Dictionary<int, TimeOffLegacyExtension>()
            : await _dbContext.TimeOffLegacyExtensions
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(e => e.CompanyId == companyId && !e.IsDeleted && recordIds.Contains(e.TimeOffRequestRecordId))
                .ToDictionaryAsync(e => e.TimeOffRequestRecordId, cancellationToken);

        IReadOnlyList<TimeOffLegacyRecordDto> items = records
            .Select(r => MapTimeOffLegacyDto(r, extMap.GetValueOrDefault(r.Id)))
            .ToList();
        return Result<IReadOnlyList<TimeOffLegacyRecordDto>>.Success(items);
    }

    private static bool IsOperatorEmployee(Employee emp) =>
        emp.DriverProfile?.IsDriver == true ||
        emp.JobTitle.Contains("OPERADOR", StringComparison.OrdinalIgnoreCase) ||
        (emp.Employment?.Position.Contains("OPERADOR", StringComparison.OrdinalIgnoreCase) ?? false);

    private static TimeOffLegacyRecordDto MapTimeOffLegacyDto(TimeOffRequestRecord r, TimeOffLegacyExtension? ext) =>
        new(
            r.Id, r.CompanyId, r.Folio, r.EmployeeId, r.EmployeeNumber, r.EmployeeFullName,
            ext?.PositionTitle ?? string.Empty, ext?.Department ?? string.Empty, ext?.HireDateUtc,
            r.StartDate, ext?.SubType ?? r.LeaveType, r.Reason,
            ext?.StartHour ?? 9, ext?.EndHour ?? 18, ext?.TotalHours ?? Math.Max(1, r.TotalDays * 24),
            ext?.AuthorizerEmailId, ext?.AuthorizerEmails ?? string.Empty, ext?.AuthorizerCopyEmails ?? string.Empty,
            r.ApprovalStatus, ext?.ChiefAuthorized ?? false, ext?.HrAuthorized ?? false,
            ext?.AuthorizationSentCount ?? 0, ext?.LastNotificationSentAtUtc);
}
