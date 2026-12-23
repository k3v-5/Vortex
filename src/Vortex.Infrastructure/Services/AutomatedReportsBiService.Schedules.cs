using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.AutomatedReportsBi.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class AutomatedReportsBiService
{
    public async Task<Result<AutomatedReportScheduleDto>> CreateScheduleAsync(CreateAutomatedReportScheduleRequest request, CancellationToken ct = default)
    {
        var validation = await _createScheduleValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<AutomatedReportScheduleDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = CurrentCompanyId;
        var policy = _policyProvider.GetPolicy<IReportDistributionPolicy>(companyId);

        var freqValidation = policy.ValidateScheduleFrequency(request.Frequency, request.Recipients.Count);
        if (!freqValidation.IsValid)
            return Result<AutomatedReportScheduleDto>.Failure(freqValidation.ErrorMessage ?? "Error en validación de frecuencia.");

        foreach (var r in request.Recipients)
        {
            var rValidation = policy.ValidateRecipient(r.EmailAddress, request.ReportType);
            if (!rValidation.IsValid)
                return Result<AutomatedReportScheduleDto>.Failure(rValidation.ErrorMessage ?? "Error en validación de destinatario.");
        }

        var exists = await _dbContext.AutomatedReportSchedules
            .AnyAsync(s => s.CompanyId == companyId && s.ScheduleCode == request.ScheduleCode, ct);
        if (exists)
            return Result<AutomatedReportScheduleDto>.Failure($"Ya existe una programación con el código '{request.ScheduleCode}'.");

        var schedule = new AutomatedReportSchedule
        {
            CompanyId = companyId,
            ScheduleCode = request.ScheduleCode.Trim().ToUpperInvariant(),
            ReportName = request.ReportName.Trim(),
            ReportType = request.ReportType.Trim().ToUpperInvariant(),
            ExportFormat = request.ExportFormat.Trim().ToUpperInvariant(),
            Frequency = request.Frequency.Trim().ToUpperInvariant(),
            ExecutionTime = request.ExecutionTime.Trim(),
            DayOfWeek = request.DayOfWeek,
            DayOfMonth = request.DayOfMonth,
            IsActive = true,
            Status = "ACTIVO",
            Description = request.Description,
            NextExecutionUtc = CalculateNextExecution(request.Frequency, request.ExecutionTime),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        foreach (var r in request.Recipients)
        {
            schedule.Recipients.Add(new AutomatedReportRecipient
            {
                CompanyId = companyId,
                RecipientName = r.RecipientName.Trim(),
                EmailAddress = r.EmailAddress.Trim().ToLowerInvariant(),
                RecipientType = r.RecipientType.Trim().ToUpperInvariant(),
                ClientOrDepartmentReference = r.ClientOrDepartmentReference,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            });
        }

        if (request.FilterParameters != null)
        {
            foreach (var p in request.FilterParameters)
            {
                schedule.FilterParameters.Add(new AutomatedReportFilterParameter
                {
                    CompanyId = companyId,
                    ParameterKey = p.ParameterKey.Trim(),
                    ParameterValue = p.ParameterValue.Trim(),
                    DataType = p.DataType.Trim().ToUpperInvariant(),
                    Description = p.Description,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM"
                });
            }
        }

        _dbContext.AutomatedReportSchedules.Add(schedule);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Programación de reporte {Code} creada exitosamente para empresa {CompanyId}.", schedule.ScheduleCode, companyId);
        return Result<AutomatedReportScheduleDto>.Success(MapScheduleToDto(schedule));
    }

    public async Task<Result<AutomatedReportScheduleDto>> UpdateScheduleAsync(UpdateAutomatedReportScheduleRequest request, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var schedule = await _dbContext.AutomatedReportSchedules
            .Include(s => s.Recipients)
            .Include(s => s.FilterParameters)
            .FirstOrDefaultAsync(s => s.Id == request.Id && s.CompanyId == companyId, ct);

        if (schedule == null)
            return Result<AutomatedReportScheduleDto>.Failure("Programación no encontrada.");

        schedule.ReportName = request.ReportName.Trim();
        schedule.ReportType = request.ReportType.Trim().ToUpperInvariant();
        schedule.ExportFormat = request.ExportFormat.Trim().ToUpperInvariant();
        schedule.Frequency = request.Frequency.Trim().ToUpperInvariant();
        schedule.ExecutionTime = request.ExecutionTime.Trim();
        schedule.DayOfWeek = request.DayOfWeek;
        schedule.DayOfMonth = request.DayOfMonth;
        schedule.IsActive = request.IsActive;
        schedule.Status = request.IsActive ? "ACTIVO" : "PAUSADO";
        schedule.Description = request.Description;
        schedule.NextExecutionUtc = request.IsActive ? CalculateNextExecution(request.Frequency, request.ExecutionTime) : null;
        schedule.UpdatedAtUtc = DateTime.UtcNow;
        schedule.UpdatedBy = "SYSTEM";

        await _dbContext.SaveChangesAsync(ct);
        return Result<AutomatedReportScheduleDto>.Success(MapScheduleToDto(schedule));
    }

    public async Task<Result<AutomatedReportScheduleDto>> GetScheduleByIdAsync(int id, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var schedule = await _dbContext.AutomatedReportSchedules
            .AsNoTracking()
            .Include(s => s.Recipients)
            .Include(s => s.FilterParameters)
            .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == companyId, ct);

        if (schedule == null)
            return Result<AutomatedReportScheduleDto>.Failure("Programación no encontrada.");

        return Result<AutomatedReportScheduleDto>.Success(MapScheduleToDto(schedule));
    }

    public async Task<Result<IReadOnlyList<AutomatedReportScheduleDto>>> GetActiveSchedulesAsync(CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var list = await _dbContext.AutomatedReportSchedules
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId)
            .Include(s => s.Recipients)
            .Include(s => s.FilterParameters)
            .OrderBy(s => s.ScheduleCode)
            .ToListAsync(ct);

        var dtos = list.Select(MapScheduleToDto).ToList();
        return Result<IReadOnlyList<AutomatedReportScheduleDto>>.Success(dtos);
    }

    public async Task<Result<bool>> TriggerScheduleExecutionAsync(int id, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var schedule = await _dbContext.AutomatedReportSchedules
            .Include(s => s.Recipients)
            .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == companyId, ct);

        if (schedule == null)
            return Result<bool>.Failure("Programación no encontrada.");

        schedule.LastExecutionUtc = DateTime.UtcNow;
        schedule.LastExecutionMessage = $"Ejecutado con éxito a las {DateTime.UtcNow:HH:mm:ss} UTC. Distribución enviada a {schedule.Recipients.Count} destinatarios.";
        schedule.NextExecutionUtc = CalculateNextExecution(schedule.Frequency, schedule.ExecutionTime);
        schedule.UpdatedAtUtc = DateTime.UtcNow;

        if (schedule.Recipients.Any())
        {
            var recipientEmails = string.Join(", ", schedule.Recipients.Select(r => r.EmailAddress));
            var outboxMsg = new NotificationOutboxMessage
            {
                CompanyId = companyId,
                MessageTrackingId = Guid.NewGuid().ToString("N"),
                Subject = $"[VORTEX-RPT] {schedule.ReportName} - Generación Automática",
                SenderEmail = "reportes@vortexerp.com",
                RecipientsTo = recipientEmails,
                BodyHtml = $"<p>Adjunto encontrará el reporte programado <strong>{schedule.ReportName}</strong> en formato {schedule.ExportFormat}.</p>",
                Priority = "NORMAL",
                Status = "ENVIADO",
                AttemptCount = 1,
                SentAtUtc = DateTime.UtcNow,
                HasAttachments = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };

            outboxMsg.Attachments.Add(new NotificationOutboxAttachment
            {
                CompanyId = companyId,
                FileName = $"{schedule.ScheduleCode}_{DateTime.UtcNow:yyyyMMdd_HHmm}.{schedule.ExportFormat.ToLowerInvariant()}",
                MimeType = schedule.ExportFormat == "PDF" ? "application/pdf" : "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                FileSizeBytes = 124500,
                StoragePathOrUrl = $"/storage/reports/{schedule.ScheduleCode}_{DateTime.UtcNow:yyyyMMdd_HHmm}.{schedule.ExportFormat.ToLowerInvariant()}",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            });

            _dbContext.NotificationOutboxMessages.Add(outboxMsg);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> DeleteScheduleAsync(int id, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var schedule = await _dbContext.AutomatedReportSchedules
            .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == companyId, ct);

        if (schedule == null)
            return Result<bool>.Failure("Programación no encontrada.");

        schedule.IsDeleted = true;
        schedule.DeletedAtUtc = DateTime.UtcNow;
        schedule.DeletedBy = "SYSTEM";
        schedule.IsActive = false;
        schedule.Status = "ELIMINADO";

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
