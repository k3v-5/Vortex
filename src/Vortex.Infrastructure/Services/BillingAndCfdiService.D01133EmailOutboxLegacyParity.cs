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

public partial class BillingAndCfdiService
{
    public async Task<Result<List<EmailOutboxItemDto>>> GetEmailOutboxDetailsAsync(
        EmailOutboxFilterRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<List<EmailOutboxItemDto>>.Failure("Empresa inválida.");

        var query = _dbContext.EmailOutboxDetailAttachmentRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == request.CompanyId);

        if (request.MailBoxId.HasValue)
            query = query.Where(x => x.MailBoxId == request.MailBoxId.Value);

        if (request.HasAttachments.HasValue)
            query = query.Where(x => x.HasAttachments == request.HasAttachments.Value);

        if (request.IsRead.HasValue)
            query = query.Where(x => x.IsRead == request.IsRead.Value);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(x => x.Subject.ToLower().Contains(search) || x.SenderEmail.ToLower().Contains(search));
        }

        var list = await query.OrderByDescending(x => x.ReceivedDate).Select(x => new EmailOutboxItemDto(
            x.Id,
            x.CompanyId,
            x.MailBoxId,
            x.SenderEmail,
            x.RecipientEmail,
            x.Subject,
            x.Body,
            x.ReceivedDate,
            x.HasAttachments,
            x.IsRead,
            x.ReadAtUtc,
            x.ReadBy,
            x.AttachmentFileName,
            x.AttachmentFileType,
            x.AttachmentFileSize,
            x.InvoiceId,
            x.CustomerVendorId
        )).ToListAsync(ct);

        return Result<List<EmailOutboxItemDto>>.Success(list);
    }

    public async Task<Result<bool>> AttachFileToEmailAsync(
        AttachFileToEmailRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.EmailId <= 0)
            return Result<bool>.Failure("Datos de adjunto inválidos.");

        var email = await _dbContext.EmailOutboxDetailAttachmentRecords
            .FirstOrDefaultAsync(x => x.Id == request.EmailId && x.CompanyId == request.CompanyId, ct);

        if (email == null)
            return Result<bool>.Failure("El correo electrónico especificado no existe.");

        email.AttachmentFileName = request.AttachmentFileName.Trim();
        email.AttachmentFileType = request.AttachmentFileType.Trim();
        email.AttachmentFileSize = request.AttachmentFileSize;
        email.HasAttachments = true;
        if (request.InvoiceId.HasValue)
        {
            email.InvoiceId = request.InvoiceId.Value;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> MarkEmailAsReadAsync(
        MarkEmailAsReadRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.EmailId <= 0)
            return Result<bool>.Failure("Datos de lectura inválidos.");

        var email = await _dbContext.EmailOutboxDetailAttachmentRecords
            .FirstOrDefaultAsync(x => x.Id == request.EmailId && x.CompanyId == request.CompanyId, ct);

        if (email == null)
            return Result<bool>.Failure("El correo electrónico especificado no existe.");

        email.IsRead = true;
        email.ReadAtUtc = DateTime.UtcNow;
        email.ReadBy = request.ReadBy.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
