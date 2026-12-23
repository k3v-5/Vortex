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
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ServiceDeskService
{
    public async Task<Result<IReadOnlyList<LegacySupportTicketDto>>> ListLegacySupportTicketsAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<LegacySupportTicketDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var tickets = await _dbContext.ServiceDeskTickets
            .AsNoTracking()
            .Include(t => t.Attachments)
            .Where(t => t.CompanyId == companyId && !t.IsDeleted)
            .OrderByDescending(t => t.Id)
            .ToListAsync(cancellationToken);

        var ticketIds = tickets.Select(t => t.Id).ToList();
        var metaMap = ticketIds.Count == 0
            ? new Dictionary<int, ServiceDeskLegacyTicketMetadata>()
            : await _dbContext.ServiceDeskLegacyTicketMetadata
                .AsNoTracking()
                .Where(m => m.CompanyId == companyId && !m.IsDeleted && ticketIds.Contains(m.ServiceDeskTicketId))
                .ToDictionaryAsync(m => m.ServiceDeskTicketId, cancellationToken);

        var items = tickets.Select(t => MapLegacyTicketDto(t, metaMap.GetValueOrDefault(t.Id))).ToList();
        return Result<IReadOnlyList<LegacySupportTicketDto>>.Success(items);
    }

    public async Task<Result<LegacySupportTicketDto>> CreateLegacySupportTicketAsync(
        CreateLegacySupportTicketRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<LegacySupportTicketDto>.Failure("Empresa requerida.", "INVALID_COMPANY");
        if (request.ClientPriorityId < 1 || request.ClientPriorityId > 4)
            return Result<LegacySupportTicketDto>.Failure("Es Necesario Seleccionar la Prioridad del Impacto.", "VALIDATION");

        var actor = string.IsNullOrWhiteSpace(request.RequesterUserName)
            ? (string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim())
            : request.RequesterUserName.Trim();

        var priority = MapClientPriority(request.ClientPriorityId);
        var ticket = await CreateBaseLegacyTicketAsync(
            request.CompanyId,
            request.Title.Trim(),
            request.Description.Trim(),
            "Incidente",
            priority,
            actor,
            string.Empty,
            "Mesa de Soporte",
            string.Empty,
            request.ClientPriorityId == 1,
            request.Attachments,
            cancellationToken);

        var meta = new ServiceDeskLegacyTicketMetadata
        {
            CompanyId = request.CompanyId,
            ServiceDeskTicketId = ticket.Id,
            OriginScreen = "abcTicket",
            LegacyClientPriorityId = request.ClientPriorityId,
            IsVisibleToClient = request.IsVisibleToClient,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _dbContext.ServiceDeskLegacyTicketMetadata.Add(meta);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<LegacySupportTicketDto>.Success(MapLegacyTicketDto(ticket, meta));
    }

    public async Task<Result<LegacySupportTicketDto>> CreateLegacyTiTicketAsync(
        CreateLegacyTiTicketRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<LegacySupportTicketDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var actor = string.IsNullOrWhiteSpace(request.RequesterUserName)
            ? (string.IsNullOrWhiteSpace(user) ? request.RequesterName.Trim() : user.Trim())
            : request.RequesterUserName.Trim();

        var ticket = await CreateBaseLegacyTicketAsync(
            request.CompanyId,
            request.Title.Trim(),
            request.Description.Trim(),
            "PeticionServicio",
            "Media",
            request.RequesterName.Trim(),
            request.RequesterEmail?.Trim() ?? string.Empty,
            request.Area.Trim(),
            request.EquipmentName.Trim(),
            false,
            request.Attachments,
            cancellationToken);

        const string notifyRule = "BTN_CREAR_TICKET_TI_NOTIFICA_CORREO";
        var notifyParam = await _dbContext.CompanyParameterSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(p =>
                p.CompanyId == request.CompanyId &&
                !p.IsDeleted &&
                p.ParameterKey == notifyRule, cancellationToken);

        var notifyEnabled = notifyParam != null &&
            notifyParam.ParameterValue.Trim().ToUpperInvariant() is "1" or "TRUE" or "SI" or "S";

        var meta = new ServiceDeskLegacyTicketMetadata
        {
            CompanyId = request.CompanyId,
            ServiceDeskTicketId = ticket.Id,
            OriginScreen = "abcTicketTI",
            LegacyClientPriorityId = 3,
            IsVisibleToClient = true,
            RequesterArea = request.Area.Trim(),
            EquipmentName = request.EquipmentName.Trim(),
            EmailNotificationRuleCode = notifyEnabled ? notifyRule : null,
            EmailNotificationQueued = notifyEnabled,
            EmailNotificationRecipient = notifyEnabled ? request.RequesterEmail?.Trim() : null,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _dbContext.ServiceDeskLegacyTicketMetadata.Add(meta);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<LegacySupportTicketDto>.Success(MapLegacyTicketDto(ticket, meta));
    }

    private async Task<ServiceDeskTicket> CreateBaseLegacyTicketAsync(
        int companyId,
        string title,
        string description,
        string ticketType,
        string priority,
        string requesterName,
        string requesterEmail,
        string department,
        string workstationOrDevice,
        bool isCriticalHalt,
        IReadOnlyList<LegacyTicketAttachmentUploadDto>? attachments,
        CancellationToken ct)
    {
        var policy = _tenantPolicyProvider.GetPolicy<IServiceDeskPolicy>(companyId);
        var slaHours = policy.CalculateSlaHours(priority, "TI", isCriticalHalt);
        var now = DateTime.UtcNow;
        var count = await _dbContext.ServiceDeskTickets.CountAsync(t => t.CompanyId == companyId, ct);
        var folio = $"TCK-{now:yyyy}-{(count + 1):D5}";

        var ticket = new ServiceDeskTicket
        {
            CompanyId = companyId,
            TicketFolio = folio,
            Title = title.Length > 150 ? title[..150] : title,
            Description = description.Length > 4000 ? description[..4000] : description,
            TicketType = ticketType,
            Priority = priority,
            Status = "Nuevo",
            RequesterUserName = requesterName.Length > 100 ? requesterName[..100] : requesterName,
            RequesterEmail = requesterEmail,
            RequesterDepartment = department.Length > 100 ? department[..100] : department,
            RequesterWorkstationOrDevice = workstationOrDevice.Length > 150 ? workstationOrDevice[..150] : workstationOrDevice,
            SystemModuleCategory = "TI",
            ReportedAtUtc = now,
            SlaCommittedHours = slaHours,
            SlaDueAtUtc = now.AddHours(slaHours),
            IsCriticalSystemHalt = isCriticalHalt,
            EstimatedLaborHours = 1.0m,
            CreatedBy = requesterName
        };

        _dbContext.ServiceDeskTickets.Add(ticket);
        await _dbContext.SaveChangesAsync(ct);

        if (attachments != null && attachments.Count > 0)
        {
            foreach (var file in attachments)
            {
                if (string.IsNullOrWhiteSpace(file.FileName) || string.IsNullOrWhiteSpace(file.ContentBase64))
                    continue;

                byte[] bytes;
                try { bytes = Convert.FromBase64String(file.ContentBase64.Trim()); }
                catch (FormatException) { continue; }
                if (bytes.Length == 0) continue;

                var ext = Path.GetExtension(file.FileName.Trim());
                var normalizedExt = string.IsNullOrWhiteSpace(ext) ? ".bin" : ext.ToLowerInvariant();
                var sha = Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(bytes);

                var attachment = new ServiceDeskAttachment
                {
                    TicketId = ticket.Id,
                    FileName = file.FileName.Trim(),
                    AttachmentType = string.IsNullOrWhiteSpace(file.DocumentType) ? "Evidencia" : file.DocumentType.Trim(),
                    StorageUri = $"legacy://service-desk/{ticket.Id}/{file.FileName.Trim()}",
                    FileSizeBytes = bytes.Length,
                    ContentType = normalizedExt == ".pdf" ? "application/pdf" : "application/octet-stream",
                    FileHashSha256 = sha,
                    CreatedBy = requesterName
                };
                _dbContext.ServiceDeskAttachments.Add(attachment);
                await _dbContext.SaveChangesAsync(ct);

                _dbContext.ServiceDeskTaskAttachmentDetails.Add(new ServiceDeskTaskAttachmentDetail
                {
                    CompanyId = companyId,
                    ServiceDeskAttachmentId = attachment.Id,
                    DocumentType = attachment.AttachmentType,
                    FileExtension = normalizedExt,
                    ContentBase64 = file.ContentBase64.Trim(),
                    CreatedBy = requesterName
                });
            }
            await _dbContext.SaveChangesAsync(ct);
        }

        return ticket;
    }

    private static string MapClientPriority(int priorityId) => priorityId switch
    {
        1 => "CriticaSLA",
        2 => "Alta",
        4 => "Baja",
        _ => "Media"
    };

    private static LegacySupportTicketDto MapLegacyTicketDto(ServiceDeskTicket t, ServiceDeskLegacyTicketMetadata? meta) =>
        new(
            t.Id,
            t.CompanyId,
            t.TicketFolio,
            meta?.OriginScreen ?? "abcTicket",
            t.Title,
            t.Description,
            t.Priority,
            meta?.LegacyClientPriorityId ?? 3,
            meta?.IsVisibleToClient ?? true,
            t.RequesterUserName,
            meta?.RequesterArea ?? t.RequesterDepartment,
            meta?.EquipmentName ?? t.RequesterWorkstationOrDevice,
            t.Status,
            t.Attachments?.Count ?? 0,
            meta?.EmailNotificationQueued ?? false,
            meta?.EmailNotificationRuleCode,
            t.CreatedAtUtc);
}
