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
    public async Task<Result<IReadOnlyList<OvertimeLegacyRecordDto>>> GetOvertimeHistoryLegacyAsync(
        int companyId,
        int? employeeId,
        int? year,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.OvertimeWorkRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted);

        if (employeeId.HasValue && employeeId.Value > 0)
            query = query.Where(r => r.EmployeeId == employeeId.Value);

        if (year.HasValue && year.Value > 0)
            query = query.Where(r => r.ShiftDate.Year == year.Value);

        var parents = await query.OrderByDescending(r => r.ShiftDate).ThenByDescending(r => r.Id).ToListAsync(cancellationToken);
        var ids = parents.Select(p => p.Id).ToList();
        var extensions = await _dbContext.OvertimeWorkLegacyExtensions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted && ids.Contains(e.OvertimeWorkRecordId))
            .ToDictionaryAsync(e => e.OvertimeWorkRecordId, cancellationToken);

        return Result<IReadOnlyList<OvertimeLegacyRecordDto>>.Success(
            parents.Select(p => MapOvertimeDto(p, extensions.GetValueOrDefault(p.Id))).ToList());
    }

    public async Task<Result<OvertimeLegacyRecordDto>> SaveOvertimeLegacyAsync(
        int companyId,
        SaveOvertimeLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.EmployeeId <= 0 || !request.ShiftDateUtc.HasValue || request.ShiftDateUtc.Value == default || string.IsNullOrWhiteSpace(request.AbsenceTypeCode))
            return Result<OvertimeLegacyRecordDto>.Failure("Asegúrese de registrar correctamente la información");

        if (!TryValidateHourWindow(request.StartHour, request.EndHour, out var totalHours, out var hourError))
            return Result<OvertimeLegacyRecordDto>.Failure(hourError);

        var shiftDate = DateTime.SpecifyKind(request.ShiftDateUtc.Value.Date, DateTimeKind.Utc);
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        var overlapsVacation = await _dbContext.TimeOffRequestRecords
            .IgnoreQueryFilters()
            .AnyAsync(
                v => v.CompanyId == companyId
                    && !v.IsDeleted
                    && v.EmployeeId == request.EmployeeId
                    && v.ApprovalStatus != "REJECTED"
                    && v.ApprovalStatus != "CANCELLED"
                    && v.StartDate.Date <= shiftDate.Date
                    && v.EndDate.Date >= shiftDate.Date,
                cancellationToken);

        var overlapsOvertime = !request.Id.HasValue || request.Id.Value <= 0
            ? await _dbContext.OvertimeWorkRecords
                .IgnoreQueryFilters()
                .AnyAsync(
                    o => o.CompanyId == companyId
                        && !o.IsDeleted
                        && o.EmployeeId == request.EmployeeId
                        && o.ApprovalStatus != "CANCELLED"
                        && o.ShiftDate.Date == shiftDate.Date,
                    cancellationToken)
            : false;

        if (overlapsVacation || overlapsOvertime)
            return Result<OvertimeLegacyRecordDto>.Failure(
                "La fecha de las vacaciones se empalman con una fecha de incidencia, por favor verifique las fechas e intentelo de nuevo.");

        OvertimeWorkRecord? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.OvertimeWorkRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(o => o.Id == request.Id.Value && o.CompanyId == companyId && !o.IsDeleted, cancellationToken);
            if (entity is null)
                return Result<OvertimeLegacyRecordDto>.Failure("No se pudo guardar la incidencia, favor de contactar a soporte.");
        }

        var hourlyRate = request.HourlyRateMxn < 0m ? 0m : request.HourlyRateMxn;
        var totalAmount = Math.Round(hourlyRate * totalHours, 2, MidpointRounding.AwayFromZero);

        if (entity is null)
        {
            entity = new OvertimeWorkRecord
            {
                CompanyId = companyId,
                Folio = $"HE-{shiftDate:yyyyMMdd}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 10000:D4}",
                EmployeeId = request.EmployeeId,
                EmployeeNumber = request.EmployeeNumber?.Trim() ?? string.Empty,
                EmployeeFullName = string.IsNullOrWhiteSpace(request.EmployeeFullName) ? $"EMP-{request.EmployeeId}" : request.EmployeeFullName.Trim(),
                Department = request.Department?.Trim() ?? string.Empty,
                ShiftDate = shiftDate,
                HoursRequested = totalHours,
                OvertimeType = string.IsNullOrWhiteSpace(request.OvertimeType) ? "DOUBLE" : request.OvertimeType.Trim().ToUpperInvariant(),
                HourlyRateMxn = hourlyRate,
                TotalAmountMxn = totalAmount,
                Reason = request.Reason?.Trim() ?? string.Empty,
                ApprovalStatus = "PENDING",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.OvertimeWorkRecords.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        else
        {
            entity.ShiftDate = shiftDate;
            entity.HoursRequested = totalHours;
            entity.HourlyRateMxn = hourlyRate;
            entity.TotalAmountMxn = totalAmount;
            entity.Reason = request.Reason?.Trim() ?? string.Empty;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        var ext = await _dbContext.OvertimeWorkLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.OvertimeWorkRecordId == entity.Id && !e.IsDeleted, cancellationToken);

        var mailBody = $"Solicitud Tiempo Extra #{entity.Id} - {entity.EmployeeFullName} ({shiftDate:dd/MM/yyyy}, {totalHours} hrs)";
        if (ext is null)
        {
            ext = new OvertimeWorkLegacyExtension
            {
                CompanyId = companyId,
                OvertimeWorkRecordId = entity.Id,
                HireDateUtc = request.HireDateUtc,
                PositionTitle = request.PositionTitle?.Trim() ?? string.Empty,
                AbsenceTypeCode = request.AbsenceTypeCode.Trim(),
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
            _dbContext.OvertimeWorkLegacyExtensions.Add(ext);
        }
        else
        {
            ext.HireDateUtc = request.HireDateUtc;
            ext.PositionTitle = request.PositionTitle?.Trim() ?? string.Empty;
            ext.AbsenceTypeCode = request.AbsenceTypeCode.Trim();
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
        return Result<OvertimeLegacyRecordDto>.Success(MapOvertimeDto(entity, ext));
    }

    public async Task<Result<string>> DeauthorizeOrDeleteOvertimeLegacyAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.OvertimeWorkRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(o => o.Id == id && o.CompanyId == companyId && !o.IsDeleted, cancellationToken);

        if (entity is null)
            return Result<string>.Failure("No se pudo eliminar la incidencia por favor contacte a soporte.");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.IsDeleted = true;
        entity.ApprovalStatus = "CANCELLED";
        entity.DeletedAtUtc = now;
        entity.DeletedBy = actor;

        var ext = await _dbContext.OvertimeWorkLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.OvertimeWorkRecordId == id && !e.IsDeleted, cancellationToken);
        if (ext is not null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Horas extras eliminadas correctamente.");
    }

    public async Task<Result<SendWorkforceAuthorizationEmailResultDto>> SendOvertimeAuthorizationEmailLegacyAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken cancellationToken = default)
    {
        var ext = await _dbContext.OvertimeWorkLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.OvertimeWorkRecordId == id && e.CompanyId == companyId && !e.IsDeleted, cancellationToken);

        if (ext is null)
            return Result<SendWorkforceAuthorizationEmailResultDto>.Failure("No se encontró la solicitud de tiempo extra.");

        ext.AuthorizationSentCount += 1;
        ext.LastNotificationSentAtUtc = DateTime.UtcNow;
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<SendWorkforceAuthorizationEmailResultDto>.Success(
            new SendWorkforceAuthorizationEmailResultDto(id, "Autorización de Horas Extras", ext.AuthorizerEmails, ext.AuthorizerCopyEmails, ext.AuthorizationSentCount, "Correo Enviado"));
    }

    private static OvertimeLegacyRecordDto MapOvertimeDto(
        OvertimeWorkRecord r,
        OvertimeWorkLegacyExtension? ext) =>
        new(
            r.Id, r.CompanyId, r.Folio, r.EmployeeId, r.EmployeeNumber, r.EmployeeFullName,
            ext?.HireDateUtc, ext?.PositionTitle ?? string.Empty,
            ext?.AbsenceTypeCode ?? "HORAS EXTRA", r.OvertimeType, r.ShiftDate,
            ext?.StartHour ?? 18, ext?.EndHour ?? 20, ext?.TotalHours ?? (int)r.HoursRequested,
            r.HourlyRateMxn, r.TotalAmountMxn, r.Reason, ext?.AuthorizerEmailId,
            ext?.AuthorizerEmails ?? string.Empty, ext?.AuthorizerCopyEmails ?? string.Empty,
            r.ApprovalStatus, ext?.AuthorizationSentCount ?? 0, ext?.LastNotificationSentAtUtc);
}
