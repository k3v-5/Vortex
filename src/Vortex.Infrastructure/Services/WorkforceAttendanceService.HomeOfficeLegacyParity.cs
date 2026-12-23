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
    public async Task<Result<IReadOnlyList<HomeOfficeLegacyRecordDto>>> GetHomeOfficeHistoryLegacyAsync(
        int companyId,
        int? employeeId,
        int? year,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.TeleworkHomeOfficeRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted);

        if (employeeId.HasValue && employeeId.Value > 0)
            query = query.Where(r => r.EmployeeId == employeeId.Value);

        if (year.HasValue && year.Value > 0)
            query = query.Where(r => r.WorkDate.Year == year.Value);

        var parents = await query.OrderByDescending(r => r.WorkDate).ThenByDescending(r => r.Id).ToListAsync(cancellationToken);
        var ids = parents.Select(p => p.Id).ToList();
        var extensions = await _dbContext.TeleworkHomeOfficeLegacyExtensions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted && ids.Contains(e.TeleworkHomeOfficeRecordId))
            .ToDictionaryAsync(e => e.TeleworkHomeOfficeRecordId, cancellationToken);

        return Result<IReadOnlyList<HomeOfficeLegacyRecordDto>>.Success(
            parents.Select(p => MapHomeOfficeDto(p, extensions.GetValueOrDefault(p.Id))).ToList());
    }

    public async Task<Result<HomeOfficeLegacyRecordDto>> SaveHomeOfficeLegacyAsync(
        int companyId,
        SaveHomeOfficeLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.EmployeeId <= 0 || !request.WorkDateUtc.HasValue || request.WorkDateUtc.Value == default)
            return Result<HomeOfficeLegacyRecordDto>.Failure("Asegúrese de registrar correctamente la información");

        if (!TryValidateHourWindow(request.StartHour, request.EndHour, out var totalHours, out var hourError))
            return Result<HomeOfficeLegacyRecordDto>.Failure(hourError);

        var workDate = DateTime.SpecifyKind(request.WorkDateUtc.Value.Date, DateTimeKind.Utc);
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        if (!request.Id.HasValue || request.Id.Value <= 0)
        {
            var sameDayExists = await _dbContext.TeleworkHomeOfficeRecords
                .IgnoreQueryFilters()
                .AnyAsync(
                    r => r.CompanyId == companyId
                        && !r.IsDeleted
                        && r.EmployeeId == request.EmployeeId
                        && r.ApprovalStatus != "CANCELLED"
                        && r.WorkDate.Date == workDate.Date,
                    cancellationToken);

            if (sameDayExists)
                return Result<HomeOfficeLegacyRecordDto>.Failure("No puedes dar de alta otro permiso de Home Office hoy");
        }

        TeleworkHomeOfficeRecord? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.TeleworkHomeOfficeRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => r.Id == request.Id.Value && r.CompanyId == companyId && !r.IsDeleted, cancellationToken);
            if (entity is null)
                return Result<HomeOfficeLegacyRecordDto>.Failure("No se pudo guardar la solicitud de Home Office, favor de contactar a soporte.");
        }

        if (entity is null)
        {
            entity = new TeleworkHomeOfficeRecord
            {
                CompanyId = companyId,
                Folio = $"HO-{workDate:yyyyMMdd}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 10000:D4}",
                EmployeeId = request.EmployeeId,
                EmployeeNumber = request.EmployeeNumber?.Trim() ?? string.Empty,
                EmployeeFullName = string.IsNullOrWhiteSpace(request.EmployeeFullName) ? $"EMP-{request.EmployeeId}" : request.EmployeeFullName.Trim(),
                Department = request.Department?.Trim() ?? string.Empty,
                WorkDate = workDate,
                Reason = request.Reason?.Trim() ?? string.Empty,
                ApprovalStatus = "PENDING",
                HasSignedAgreement = true,
                DeliverablesSummary = request.Activities?.Trim() ?? string.Empty,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.TeleworkHomeOfficeRecords.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        else
        {
            entity.Department = request.Department?.Trim() ?? entity.Department;
            entity.WorkDate = workDate;
            entity.Reason = request.Reason?.Trim() ?? string.Empty;
            entity.DeliverablesSummary = request.Activities?.Trim() ?? string.Empty;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        var ext = await _dbContext.TeleworkHomeOfficeLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.TeleworkHomeOfficeRecordId == entity.Id && !e.IsDeleted, cancellationToken);

        var mailBody = $"Solicitud Home Office #{entity.Id} - {entity.EmployeeFullName} ({workDate:dd/MM/yyyy}, {totalHours} hrs)";
        if (ext is null)
        {
            ext = new TeleworkHomeOfficeLegacyExtension
            {
                CompanyId = companyId,
                TeleworkHomeOfficeRecordId = entity.Id,
                PositionTitle = request.PositionTitle?.Trim() ?? string.Empty,
                StartHour = request.StartHour,
                EndHour = request.EndHour,
                TotalHours = totalHours,
                Activities = request.Activities?.Trim() ?? string.Empty,
                ContactPhone = request.ContactPhone?.Trim() ?? string.Empty,
                ContactEmail = request.ContactEmail?.Trim() ?? string.Empty,
                ComputerAssetTag = request.ComputerAssetTag?.Trim() ?? string.Empty,
                AuthorizerEmailId = request.AuthorizerEmailId,
                AuthorizerEmails = request.AuthorizerEmails?.Trim() ?? string.Empty,
                AuthorizerCopyEmails = request.AuthorizerCopyEmails?.Trim() ?? string.Empty,
                NotificationMessage = mailBody,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.TeleworkHomeOfficeLegacyExtensions.Add(ext);
        }
        else
        {
            ext.PositionTitle = request.PositionTitle?.Trim() ?? string.Empty;
            ext.StartHour = request.StartHour;
            ext.EndHour = request.EndHour;
            ext.TotalHours = totalHours;
            ext.Activities = request.Activities?.Trim() ?? string.Empty;
            ext.ContactPhone = request.ContactPhone?.Trim() ?? string.Empty;
            ext.ContactEmail = request.ContactEmail?.Trim() ?? string.Empty;
            ext.ComputerAssetTag = request.ComputerAssetTag?.Trim() ?? string.Empty;
            ext.AuthorizerEmailId = request.AuthorizerEmailId;
            ext.AuthorizerEmails = request.AuthorizerEmails?.Trim() ?? string.Empty;
            ext.AuthorizerCopyEmails = request.AuthorizerCopyEmails?.Trim() ?? string.Empty;
            ext.NotificationMessage = mailBody;
            ext.UpdatedAtUtc = now;
            ext.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<HomeOfficeLegacyRecordDto>.Success(MapHomeOfficeDto(entity, ext));
    }

    public async Task<Result<string>> DeauthorizeOrDeleteHomeOfficeLegacyAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.TeleworkHomeOfficeRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId && !r.IsDeleted, cancellationToken);

        if (entity is null)
            return Result<string>.Failure("No se pudo eliminar, por favor contacte a soporte.");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.IsDeleted = true;
        entity.ApprovalStatus = "CANCELLED";
        entity.DeletedAtUtc = now;
        entity.DeletedBy = actor;

        var ext = await _dbContext.TeleworkHomeOfficeLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.TeleworkHomeOfficeRecordId == id && !e.IsDeleted, cancellationToken);
        if (ext is not null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Solicitud de Home Office eliminada correctamente.");
    }

    public async Task<Result<SendWorkforceAuthorizationEmailResultDto>> SendHomeOfficeAuthorizationEmailLegacyAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken cancellationToken = default)
    {
        var ext = await _dbContext.TeleworkHomeOfficeLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.TeleworkHomeOfficeRecordId == id && e.CompanyId == companyId && !e.IsDeleted, cancellationToken);

        if (ext is null)
            return Result<SendWorkforceAuthorizationEmailResultDto>.Failure("No se encontró la solicitud de Home Office.");

        ext.AuthorizationSentCount += 1;
        ext.LastNotificationSentAtUtc = DateTime.UtcNow;
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<SendWorkforceAuthorizationEmailResultDto>.Success(
            new SendWorkforceAuthorizationEmailResultDto(id, "Autorización de Home Office", ext.AuthorizerEmails, ext.AuthorizerCopyEmails, ext.AuthorizationSentCount, "Correo Enviado"));
    }

    internal static bool TryValidateHourWindow(int startHour, int endHour, out int totalHours, out string error)
    {
        totalHours = 0;
        if (startHour > 23 || endHour > 23)
        {
            error = "El valor ingresado no debe ser mayor a 23.";
            return false;
        }
        if (startHour < 0 || endHour < 0)
        {
            error = "Ingrese una hora válida (00 a 23)";
            return false;
        }
        if (endHour <= startHour)
        {
            error = "La hora de fin debe ser mayor a la hora de inicio.";
            return false;
        }
        totalHours = endHour - startHour;
        error = string.Empty;
        return true;
    }

    private static HomeOfficeLegacyRecordDto MapHomeOfficeDto(
        TeleworkHomeOfficeRecord r,
        TeleworkHomeOfficeLegacyExtension? ext) =>
        new(
            r.Id, r.CompanyId, r.Folio, r.EmployeeId, r.EmployeeNumber, r.EmployeeFullName,
            ext?.PositionTitle ?? string.Empty, r.Department, r.WorkDate,
            ext?.StartHour ?? 9, ext?.EndHour ?? 18, ext?.TotalHours ?? 9,
            r.Reason, ext?.Activities ?? r.DeliverablesSummary,
            ext?.ContactPhone ?? string.Empty, ext?.ContactEmail ?? string.Empty,
            ext?.ComputerAssetTag ?? string.Empty, ext?.AuthorizerEmailId,
            ext?.AuthorizerEmails ?? string.Empty, ext?.AuthorizerCopyEmails ?? string.Empty,
            r.ApprovalStatus, ext?.AuthorizationSentCount ?? 0, ext?.LastNotificationSentAtUtc);
}
