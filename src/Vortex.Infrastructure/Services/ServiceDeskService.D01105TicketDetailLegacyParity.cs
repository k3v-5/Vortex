using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ServiceDeskService
{
    public async Task<Result<IReadOnlyList<LegacyTiAssigneeUserDto>>> ListLegacyTiAssigneeUsersAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<LegacyTiAssigneeUserDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var systemUsers = await _dbContext.SystemUsers
            .AsNoTracking()
            .Where(u => !u.IsDeleted && u.IsActive && (u.DefaultCompanyId == companyId || u.IsSuperAdmin))
            .OrderBy(u => u.FullName)
            .ToListAsync(cancellationToken);

        var credUsers = await _dbContext.UserSecurityCredentials
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.Status == "ACTIVO")
            .OrderBy(c => c.Username)
            .ToListAsync(cancellationToken);

        var byUserName = new Dictionary<string, LegacyTiAssigneeUserDto>(StringComparer.OrdinalIgnoreCase);
        foreach (var su in systemUsers)
        {
            if (string.IsNullOrWhiteSpace(su.Username)) continue;
            byUserName[su.Username.Trim()] = new LegacyTiAssigneeUserDto(
                su.Id,
                su.Username.Trim(),
                string.IsNullOrWhiteSpace(su.FullName) ? su.Username.Trim() : su.FullName.Trim(),
                su.Email?.Trim() ?? string.Empty);
        }

        foreach (var cu in credUsers)
        {
            if (string.IsNullOrWhiteSpace(cu.Username)) continue;
            var key = cu.Username.Trim();
            if (!byUserName.ContainsKey(key))
            {
                byUserName[key] = new LegacyTiAssigneeUserDto(cu.UserId > 0 ? cu.UserId : cu.Id, key, key, string.Empty);
            }
        }

        IReadOnlyList<LegacyTiAssigneeUserDto> list = byUserName.Values
            .OrderBy(x => x.FullName)
            .ThenBy(x => x.UserName)
            .ToList();
        return Result<IReadOnlyList<LegacyTiAssigneeUserDto>>.Success(list);
    }

    public async Task<Result<LegacyTiTicketDetailDto>> GetLegacyTiTicketDetailAsync(
        int companyId,
        int ticketId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<LegacyTiTicketDetailDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var ticket = await _dbContext.ServiceDeskTickets
            .AsNoTracking()
            .Include(t => t.Attachments.Where(a => !a.IsDeleted))
            .FirstOrDefaultAsync(t => t.CompanyId == companyId && t.Id == ticketId && !t.IsDeleted, cancellationToken);

        if (ticket is null)
            return Result<LegacyTiTicketDetailDto>.Failure("Ticket TI no encontrado.", "NOT_FOUND");

        var schedule = await _dbContext.ServiceDeskTiTicketScheduleDetails
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.ServiceDeskTicketId == ticket.Id && !s.IsDeleted, cancellationToken);

        var dto = await BuildTiTicketDetailDtoAsync(companyId, ticket, schedule, cancellationToken);
        return Result<LegacyTiTicketDetailDto>.Success(dto);
    }

    public async Task<Result<LegacyTiTicketDetailDto>> SaveLegacyTiTicketDetailAsync(
        SaveLegacyTiTicketDetailRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<LegacyTiTicketDetailDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var ticket = await _dbContext.ServiceDeskTickets
            .Include(t => t.Attachments.Where(a => !a.IsDeleted))
            .FirstOrDefaultAsync(t => t.CompanyId == request.CompanyId && t.Id == request.TicketId && !t.IsDeleted, cancellationToken);

        if (ticket is null)
            return Result<LegacyTiTicketDetailDto>.Failure("Ticket TI no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        var levelCode = string.IsNullOrWhiteSpace(request.ServiceLevelCode)
            ? "N4"
            : request.ServiceLevelCode.Trim().ToUpperInvariant();

        if (levelCode is not ("N1" or "N2" or "N3" or "N4"))
            return Result<LegacyTiTicketDetailDto>.Failure("Nivel de servicio inválido (N1..N4).", "VALIDATION");

        var commitmentDate = ResolveCommitmentDateBySlaLevel(levelCode, request.CommitmentDateUtc, now.Date);
        var title = request.Title.Trim();
        var description = request.Description.Trim();
        var assignedTo = request.AssignedToUserName?.Trim() ?? string.Empty;

        ticket.Title = title.Length > 150 ? title[..150] : title;
        ticket.Description = description.Length > 4000 ? description[..4000] : description;
        ticket.EstimatedLaborHours = request.EstimatedHours;
        if (!string.IsNullOrWhiteSpace(assignedTo))
        {
            ticket.AssignedEngineerUserName = assignedTo.Length > 100 ? assignedTo[..100] : assignedTo;
            ticket.AssignedAtUtc ??= now;
            ticket.AssignedByUserName = actor.Length > 100 ? actor[..100] : actor;
        }
        if (commitmentDate.HasValue)
        {
            ticket.SlaDueAtUtc = commitmentDate.Value;
        }
        ticket.UpdatedAtUtc = now;
        ticket.UpdatedBy = actor;

        var schedule = await _dbContext.ServiceDeskTiTicketScheduleDetails
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.CompanyId == request.CompanyId && s.ServiceDeskTicketId == ticket.Id && !s.IsDeleted, cancellationToken);

        if (schedule is null)
        {
            schedule = new ServiceDeskTiTicketScheduleDetail
            {
                CompanyId = request.CompanyId,
                ServiceDeskTicketId = ticket.Id,
                Title = title.Length > 1000 ? title[..1000] : title,
                Description = description.Length > 8000 ? description[..8000] : description,
                AssignedToUserName = assignedTo,
                EstimatedHours = request.EstimatedHours,
                ServiceLevelCode = levelCode,
                CommitmentDateUtc = commitmentDate,
                ScheduledDateUtc = request.ScheduledDateUtc,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.ServiceDeskTiTicketScheduleDetails.Add(schedule);
        }
        else
        {
            schedule.Title = title.Length > 1000 ? title[..1000] : title;
            schedule.Description = description.Length > 8000 ? description[..8000] : description;
            schedule.AssignedToUserName = assignedTo;
            schedule.EstimatedHours = request.EstimatedHours;
            schedule.ServiceLevelCode = levelCode;
            schedule.CommitmentDateUtc = commitmentDate;
            schedule.ScheduledDateUtc = request.ScheduledDateUtc;
            schedule.UpdatedAtUtc = now;
            schedule.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        var dto = await BuildTiTicketDetailDtoAsync(request.CompanyId, ticket, schedule, cancellationToken);
        return Result<LegacyTiTicketDetailDto>.Success(dto);
    }

    public async Task<Result<LegacyTiTicketAttachmentDto>> UploadLegacyTiTicketAttachmentAsync(
        UploadLegacyTiTicketAttachmentRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<LegacyTiTicketAttachmentDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var ticket = await _dbContext.ServiceDeskTickets
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.CompanyId == request.CompanyId && t.Id == request.TicketId && !t.IsDeleted, cancellationToken);

        if (ticket is null)
            return Result<LegacyTiTicketAttachmentDto>.Failure("Ticket TI no encontrado.", "NOT_FOUND");

        byte[] bytes;
        try { bytes = Convert.FromBase64String(request.ContentBase64.Trim()); }
        catch (FormatException) { return Result<LegacyTiTicketAttachmentDto>.Failure("El archivo Base64 es inválido.", "VALIDATION"); }
        if (bytes.Length == 0)
            return Result<LegacyTiTicketAttachmentDto>.Failure("El archivo adjunto está vacío.", "VALIDATION");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var cleanName = Path.GetFileName(request.FileName.Trim());
        var ext = Path.GetExtension(cleanName);
        var normalizedExt = string.IsNullOrWhiteSpace(ext) ? ".bin" : ext.ToLowerInvariant();
        var sha = Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(bytes);
        var docType = string.IsNullOrWhiteSpace(request.DocumentType) ? "Evidencia" : request.DocumentType.Trim();

        var attachment = new ServiceDeskAttachment
        {
            TicketId = ticket.Id,
            FileName = cleanName,
            AttachmentType = docType,
            StorageUri = $"legacy://service-desk/ti-detail/{ticket.Id}/{cleanName}",
            FileSizeBytes = bytes.Length,
            ContentType = normalizedExt == ".pdf" ? "application/pdf" : "application/octet-stream",
            FileHashSha256 = sha,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _dbContext.ServiceDeskAttachments.Add(attachment);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var detail = new ServiceDeskTaskAttachmentDetail
        {
            CompanyId = request.CompanyId,
            ServiceDeskAttachmentId = attachment.Id,
            DocumentType = docType,
            FileExtension = normalizedExt,
            ContentBase64 = request.ContentBase64.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _dbContext.ServiceDeskTaskAttachmentDetails.Add(detail);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<LegacyTiTicketAttachmentDto>.Success(new LegacyTiTicketAttachmentDto(
            attachment.Id,
            ticket.Id,
            attachment.FileName,
            detail.FileExtension,
            detail.DocumentType,
            attachment.FileSizeBytes,
            detail.ContentBase64,
            attachment.CreatedBy,
            attachment.CreatedAtUtc));
    }

    public async Task<Result<string>> DeleteLegacyTiTicketAttachmentAsync(
        int companyId,
        int ticketId,
        int attachmentId,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var ticketExists = await _dbContext.ServiceDeskTickets
            .AsNoTracking()
            .AnyAsync(t => t.CompanyId == companyId && t.Id == ticketId && !t.IsDeleted, cancellationToken);
        if (!ticketExists)
            return Result<string>.Failure("Ticket TI no encontrado.", "NOT_FOUND");

        var attachment = await _dbContext.ServiceDeskAttachments
            .FirstOrDefaultAsync(a => a.Id == attachmentId && a.TicketId == ticketId && !a.IsDeleted, cancellationToken);
        if (attachment is null)
            return Result<string>.Failure("Archivo adjunto no encontrado.", "NOT_FOUND");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        attachment.IsDeleted = true;
        attachment.DeletedAtUtc = now;
        attachment.DeletedBy = actor;

        var detail = await _dbContext.ServiceDeskTaskAttachmentDetails
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(d => d.CompanyId == companyId && d.ServiceDeskAttachmentId == attachment.Id && !d.IsDeleted, cancellationToken);
        if (detail is not null)
        {
            detail.IsDeleted = true;
            detail.DeletedAtUtc = now;
            detail.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Documento eliminado correctamente.");
    }

    private static DateTime? ResolveCommitmentDateBySlaLevel(string levelCode, DateTime? requestedCommitmentDateUtc, DateTime utcToday) =>
        levelCode switch
        {
            "N1" => utcToday,
            "N2" => utcToday.AddDays(2),
            "N3" => utcToday.AddDays(3),
            _ => requestedCommitmentDateUtc
        };

    private async Task<LegacyTiTicketDetailDto> BuildTiTicketDetailDtoAsync(
        int companyId,
        ServiceDeskTicket ticket,
        ServiceDeskTiTicketScheduleDetail? schedule,
        CancellationToken ct)
    {
        var attachments = ticket.Attachments.Where(a => !a.IsDeleted).OrderByDescending(a => a.Id).ToList();
        var ids = attachments.Select(a => a.Id).ToList();
        var detailMap = ids.Count == 0
            ? new Dictionary<int, ServiceDeskTaskAttachmentDetail>()
            : await _dbContext.ServiceDeskTaskAttachmentDetails
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(d => d.CompanyId == companyId && !d.IsDeleted && ids.Contains(d.ServiceDeskAttachmentId))
                .ToDictionaryAsync(d => d.ServiceDeskAttachmentId, ct);

        var attachmentDtos = attachments.Select(a =>
        {
            var extDetail = detailMap.GetValueOrDefault(a.Id);
            return new LegacyTiTicketAttachmentDto(
                a.Id,
                ticket.Id,
                a.FileName,
                extDetail?.FileExtension ?? Path.GetExtension(a.FileName),
                extDetail?.DocumentType ?? a.AttachmentType,
                a.FileSizeBytes,
                extDetail?.ContentBase64 ?? string.Empty,
                a.CreatedBy,
                a.CreatedAtUtc);
        }).ToList();

        return new LegacyTiTicketDetailDto(
            ticket.Id,
            ticket.CompanyId,
            ticket.TicketFolio,
            schedule?.Title ?? ticket.Title,
            schedule?.Description ?? ticket.Description,
            ticket.Priority,
            ticket.Status,
            ticket.RequesterUserName,
            !string.IsNullOrWhiteSpace(schedule?.AssignedToUserName) ? schedule.AssignedToUserName : ticket.AssignedEngineerUserName ?? string.Empty,
            schedule?.EstimatedHours ?? (int)Math.Round(ticket.EstimatedLaborHours, 0, MidpointRounding.AwayFromZero),
            schedule?.ServiceLevelCode ?? "N4",
            schedule?.CommitmentDateUtc ?? ticket.SlaDueAtUtc,
            schedule?.ScheduledDateUtc,
            attachmentDtos,
            ticket.CreatedAtUtc);
    }
}
