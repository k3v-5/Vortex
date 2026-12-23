using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AutomatedReportsBiService
{
    public async Task<Result<AutomaticReportScheduleLegacyDto>> GetAutomaticReportV1LegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AutomaticReportScheduleLegacyDto>.Failure("Empresa requerida.");

        var schedule = await _dbContext.AutomatedReportSchedules.IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => !s.IsDeleted && s.CompanyId == companyId && s.Id == id, ct);

        if (schedule is null)
            return Result<AutomaticReportScheduleLegacyDto>.Failure("Reporte automático no encontrado.");

        return await BuildAutomaticReportLegacyDtoAsync(companyId, schedule, string.Empty, ct);
    }

    public async Task<Result<AutomaticReportScheduleLegacyDto>> SaveAutomaticReportV1LegacyAsync(
        int companyId,
        SaveAutomaticReportV1Request request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AutomaticReportScheduleLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.ReportName))
            return Result<AutomaticReportScheduleLegacyDto>.Failure("El nombre del reporte es obligatorio.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var isUpdate = request.Id.HasValue && request.Id.Value > 0;
        AutomatedReportSchedule? schedule;

        if (isUpdate)
        {
            schedule = await _dbContext.AutomatedReportSchedules.IgnoreQueryFilters()
                .FirstOrDefaultAsync(s => !s.IsDeleted && s.CompanyId == companyId && s.Id == request.Id!.Value, ct);
            if (schedule is null)
                return Result<AutomaticReportScheduleLegacyDto>.Failure("Reporte automático no encontrado.");
        }
        else
        {
            schedule = new AutomatedReportSchedule
            {
                CompanyId = companyId,
                ScheduleCode = $"RPT-V1-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
                ReportType = "OPERATIVO",
                Frequency = "DIARIO",
                ExecutionTime = "06:00",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.AutomatedReportSchedules.Add(schedule);
        }

        schedule.ReportName = request.ReportName.Trim();
        schedule.NextExecutionUtc = request.NextExecutionUtc;
        schedule.Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant();
        schedule.IsActive = schedule.Status == "ACTIVO";
        schedule.UpdatedBy = actor;
        schedule.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        var ext = await _dbContext.AutomatedReportScheduleLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.AutomatedReportScheduleId == schedule.Id, ct);

        if (ext is null)
        {
            ext = new AutomatedReportScheduleLegacyExtension
            {
                CompanyId = companyId,
                AutomatedReportScheduleId = schedule.Id,
                VersionTag = "V1",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.AutomatedReportScheduleLegacyExtensions.Add(ext);
        }

        ext.SenderEmail = request.SenderEmail?.Trim() ?? string.Empty;
        ext.InternetAccessEnabled = request.InternetAccessEnabled;
        ext.PortalUsername = request.PortalUsername?.Trim() ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(request.PortalPassword))
            ext.PortalPasswordSha256 = SecurityHelper.ComputeSha256Hash(request.PortalPassword.Trim());
        ext.IntervalDays = request.IntervalDays;
        ext.ReportByStatus = request.ReportByStatus;
        ext.IncludeUnassigned = request.IncludeUnassigned;
        ext.DayMaskFlags = request.DayMaskFlags?.Trim() ?? string.Empty;
        ext.UpdatedBy = actor;
        ext.UpdatedAtUtc = DateTime.UtcNow;

        await ReplaceEmailRecipientsAsync(companyId, schedule.Id, actor, "TO", request.ToRecipients, ct);
        await ReplaceEmailRecipientsAsync(companyId, schedule.Id, actor, "CC", request.CcRecipients, ct);
        await ReplaceEmailRecipientsAsync(companyId, schedule.Id, actor, "BCC", request.BccRecipients, ct);

        await _dbContext.SaveChangesAsync(ct);

        var message = isUpdate
            ? $"El registro <b>{schedule.Id}</b> fue actualizado!."
            : "Reporte automático registrado correctamente.";

        return await BuildAutomaticReportLegacyDtoAsync(companyId, schedule, message, ct);
    }

    public async Task<Result<AutomaticReportRelationDto>> AddAutomaticReportRelationLegacyAsync(
        int companyId,
        AddAutomaticReportRelationRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AutomaticReportRelationDto>.Failure("Empresa requerida.");
        if (request.TableType != "e_convenio_venta" && request.TableType != "e_Beneficiarios")
            return Result<AutomaticReportRelationDto>.Failure("Tipo de relación inválido.");
        if (request.ReferenceId <= 0)
            return Result<AutomaticReportRelationDto>.Failure("Referencia obligatoria.");

        var existsSchedule = await _dbContext.AutomatedReportSchedules.IgnoreQueryFilters()
            .AnyAsync(s => !s.IsDeleted && s.CompanyId == companyId && s.Id == request.ScheduleId, ct);
        if (!existsSchedule)
            return Result<AutomaticReportRelationDto>.Failure("Reporte automático no encontrado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var recipientType = request.TableType == "e_convenio_venta" ? "CONVENIO" : "BENEFICIARIO";
        var recipient = new AutomatedReportRecipient
        {
            CompanyId = companyId,
            ScheduleId = request.ScheduleId,
            RecipientType = recipientType,
            ClientOrDepartmentReference = $"{request.TableType}:{request.ReferenceId}",
            RecipientName = request.ReferenceName?.Trim() ?? string.Empty,
            EmailAddress = request.EmailAddress?.Trim() ?? string.Empty,
            IsActive = true,
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow
        };
        _dbContext.AutomatedReportRecipients.Add(recipient);
        await _dbContext.SaveChangesAsync(ct);

        return Result<AutomaticReportRelationDto>.Success(new AutomaticReportRelationDto(
            recipient.Id,
            request.TableType,
            request.ReferenceId,
            recipient.RecipientName,
            recipient.EmailAddress));
    }

    public async Task<Result<string>> RemoveAutomaticReportRelationLegacyAsync(
        int companyId,
        int relationId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var relation = await _dbContext.AutomatedReportRecipients.IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == relationId, ct);
        if (relation is null)
            return Result<string>.Failure("Relación no encontrada.");

        relation.IsDeleted = true;
        relation.DeletedAtUtc = DateTime.UtcNow;
        relation.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Relación eliminada correctamente.");
    }

    public async Task<Result<AutomaticReportScheduleSlotDto>> AddAutomaticReportSlotLegacyAsync(
        int companyId,
        AddAutomaticReportSlotRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AutomaticReportScheduleSlotDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.DayOfWeekName))
            return Result<AutomaticReportScheduleSlotDto>.Failure("Día requerido.");
        if (request.ExecutionHour < 0 || request.ExecutionHour > 23 || request.ExecutionMinute < 0 || request.ExecutionMinute > 59)
            return Result<AutomaticReportScheduleSlotDto>.Failure("Hora o minutos fuera de rango.");

        var existsSchedule = await _dbContext.AutomatedReportSchedules.IgnoreQueryFilters()
            .AnyAsync(s => !s.IsDeleted && s.CompanyId == companyId && s.Id == request.ScheduleId, ct);
        if (!existsSchedule)
            return Result<AutomaticReportScheduleSlotDto>.Failure("Reporte automático no encontrado.");

        var dayName = request.DayOfWeekName.Trim().ToUpperInvariant();
        var duplicate = await _dbContext.AutomatedReportScheduleSlots.IgnoreQueryFilters()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.ScheduleId == request.ScheduleId
                && x.DayOfWeekName == dayName && x.ExecutionHour == request.ExecutionHour
                && x.ExecutionMinute == request.ExecutionMinute, ct);
        if (duplicate)
            return Result<AutomaticReportScheduleSlotDto>.Failure("El horario ya se encuentra registrado.");

        var slot = new AutomatedReportScheduleSlot
        {
            CompanyId = companyId,
            ScheduleId = request.ScheduleId,
            DayOfWeekName = dayName,
            ExecutionHour = request.ExecutionHour,
            ExecutionMinute = request.ExecutionMinute,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };
        _dbContext.AutomatedReportScheduleSlots.Add(slot);
        await _dbContext.SaveChangesAsync(ct);

        return Result<AutomaticReportScheduleSlotDto>.Success(
            new AutomaticReportScheduleSlotDto(slot.Id, slot.DayOfWeekName, slot.ExecutionHour, slot.ExecutionMinute));
    }

    public async Task<Result<string>> RemoveAutomaticReportSlotLegacyAsync(
        int companyId,
        int slotId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var slot = await _dbContext.AutomatedReportScheduleSlots.IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == slotId, ct);
        if (slot is null)
            return Result<string>.Failure("Horario no encontrado.");

        slot.IsDeleted = true;
        slot.DeletedAtUtc = DateTime.UtcNow;
        slot.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Horario eliminado.");
    }

    public async Task<Result<string>> DeleteAutomaticReportLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var schedule = await _dbContext.AutomatedReportSchedules.IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => !s.IsDeleted && s.CompanyId == companyId && s.Id == id, ct);
        if (schedule is null)
            return Result<string>.Failure("Reporte automático no encontrado.");

        schedule.IsDeleted = true;
        schedule.IsActive = false;
        schedule.Status = "CANCELADO";
        schedule.DeletedAtUtc = DateTime.UtcNow;
        schedule.DeletedBy = actor;

        var ext = await _dbContext.AutomatedReportScheduleLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.AutomatedReportScheduleId == id, ct);
        if (ext is not null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = DateTime.UtcNow;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("El Registro fue eliminado exitosamente");
    }

    private async Task ReplaceEmailRecipientsAsync(
        int companyId,
        int scheduleId,
        string actor,
        string recipientType,
        string? rawEmails,
        CancellationToken ct)
    {
        var existing = await _dbContext.AutomatedReportRecipients.IgnoreQueryFilters()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId && r.ScheduleId == scheduleId && r.RecipientType == recipientType)
            .ToListAsync(ct);
        foreach (var item in existing)
        {
            item.IsDeleted = true;
            item.DeletedAtUtc = DateTime.UtcNow;
            item.DeletedBy = actor;
        }

        if (string.IsNullOrWhiteSpace(rawEmails))
            return;

        foreach (var email in rawEmails.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            _dbContext.AutomatedReportRecipients.Add(new AutomatedReportRecipient
            {
                CompanyId = companyId,
                ScheduleId = scheduleId,
                RecipientType = recipientType,
                RecipientName = email,
                EmailAddress = email,
                IsActive = true,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            });
        }
    }
}
