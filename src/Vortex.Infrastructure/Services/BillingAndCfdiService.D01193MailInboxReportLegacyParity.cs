using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class BillingAndCfdiService
{
    public async Task<Result<MailInboxReportResultLegacyDto>> QueryMailInboxReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? senderEmail = null,
        string? recipientEmail = null,
        string? subject = null,
        string? body = null,
        string? statusCode = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<MailInboxReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default window (brwReporteBandejaCorreo.aspx.cs L33-34): Yesterday .. Today
        var endBase = (endDateUtc ?? DateTime.UtcNow).Date;
        var start = DateTime.SpecifyKind((startDateUtc ?? endBase.AddDays(-1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? endBase;
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = _dbContext.EmailOutboxDetailAttachmentRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.ReceivedDate >= start && x.ReceivedDate <= end);

        if (!string.IsNullOrWhiteSpace(senderEmail))
        {
            var term = senderEmail.Trim();
            query = query.Where(x => x.SenderEmail.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(recipientEmail))
        {
            var term = recipientEmail.Trim();
            query = query.Where(x => x.RecipientEmail.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(subject))
        {
            var term = subject.Trim();
            query = query.Where(x => x.Subject.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(body))
        {
            var term = body.Trim();
            query = query.Where(x => x.Body.Contains(term));
        }

        var rawItems = await query
            .OrderByDescending(x => x.ReceivedDate)
            .ThenByDescending(x => x.Id)
            .ToListAsync(ct);

        var mapped = rawItems
            .Select(MapMailInboxReportItem)
            .Where(item => string.IsNullOrWhiteSpace(statusCode)
                || string.Equals(item.StatusCode, statusCode.Trim(), StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Result<MailInboxReportResultLegacyDto>.Success(
            new MailInboxReportResultLegacyDto(
                companyId,
                start,
                end,
                mapped.Count(i => !i.IsRead),
                mapped.Count(i => i.HasAttachments),
                mapped));
    }

    public async Task<Result<bool>> MarkMailInboxReportReadLegacyAsync(
        int companyId,
        int emailId,
        string? performedBy = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || emailId <= 0)
            return Result<bool>.Failure("CompanyId y EmailId son obligatorios.", "VALIDATION_ERROR");

        var email = await _dbContext.EmailOutboxDetailAttachmentRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == emailId && x.CompanyId == companyId, ct);

        if (email == null)
            return Result<bool>.Failure($"Correo #{emailId} no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(performedBy) ? "SYSTEM" : performedBy.Trim();
        email.IsRead = true;
        email.ReadAtUtc = DateTime.UtcNow;
        email.ReadBy = actor;
        email.UpdatedAtUtc = DateTime.UtcNow;
        email.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<MailInboxAttachmentDispatchResultLegacyDto>> SendMailInboxAttachmentsLegacyAsync(
        int companyId,
        int emailId,
        string? performedBy = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || emailId <= 0)
            return Result<MailInboxAttachmentDispatchResultLegacyDto>.Failure("CompanyId y EmailId son obligatorios.", "VALIDATION_ERROR");

        var email = await _dbContext.EmailOutboxDetailAttachmentRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == emailId && x.CompanyId == companyId, ct);

        if (email == null)
            return Result<MailInboxAttachmentDispatchResultLegacyDto>.Failure($"Correo #{emailId} no encontrado.", "NOT_FOUND");

        if (!email.HasAttachments || string.IsNullOrWhiteSpace(email.AttachmentFileName))
            return Result<MailInboxAttachmentDispatchResultLegacyDto>.Failure(
                "El correo seleccionado no contiene adjuntos para reenviar.",
                "NO_ATTACHMENTS");

        var actor = string.IsNullOrWhiteSpace(performedBy) ? "SYSTEM" : performedBy.Trim();
        var nowUtc = DateTime.UtcNow;
        email.IsRead = true;
        email.ReadAtUtc = nowUtc;
        email.ReadBy = actor;
        email.UpdatedAtUtc = nowUtc;
        email.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);

        return Result<MailInboxAttachmentDispatchResultLegacyDto>.Success(
            new MailInboxAttachmentDispatchResultLegacyDto(
                email.Id,
                email.AttachmentFileName,
                email.AttachmentFileType,
                email.AttachmentFileSize,
                email.InvoiceId,
                email.IsRead,
                "Adjuntos preparados para envío y correo marcado como leído."));
    }

    private static MailInboxReportItemLegacyDto MapMailInboxReportItem(EmailOutboxDetailAttachmentRecord x)
    {
        // Legacy color convention (brwReporteBandejaCorreo.aspx.cs L215-226):
        // "1" => #A0D6A7 (green), "2" => #FFA4A4 (red), "3" => #FFFFCC (yellow)
        var (statusCode, colorHex) = x.IsRead
            ? ("1", "#A0D6A7")
            : (!x.HasAttachments ? ("2", "#FFA4A4") : ("3", "#FFFFCC"));

        var preview = x.Body.Length > 30 ? x.Body[..30] : x.Body;

        return new MailInboxReportItemLegacyDto(
            x.Id,
            x.MailBoxId,
            x.SenderEmail,
            x.RecipientEmail,
            x.Subject,
            preview,
            x.ReceivedDate,
            x.HasAttachments,
            x.IsRead,
            x.ReadAtUtc,
            x.ReadBy,
            x.AttachmentFileName,
            statusCode,
            colorHex);
    }
}
