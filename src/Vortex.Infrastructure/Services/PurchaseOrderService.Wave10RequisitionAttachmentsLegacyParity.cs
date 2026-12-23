using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PurchaseOrderService
{
    public async Task<Result<int>> ManageRequisitionAttachmentWave10Async(
        int companyId, ManageDigitalAttachmentWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        if (request.IsDelete)
        {
            var att = await _dbContext.DigitalAttachmentRecords
                .FirstOrDefaultAsync(a => a.Id == request.AttachmentId && a.CompanyId == companyId && !a.IsDeleted, ct);
            if (att == null)
                return Result<int>.Failure("Adjunto de requisicion no encontrado.", "ATTACHMENT_NOT_FOUND");

            att.IsDeleted = true;
            att.DeletedAtUtc = now;
            att.DeletedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
            await _dbContext.SaveChangesAsync(ct);
            return Result<int>.Success(att.Id);
        }

        var doc = new DigitalAttachmentRecord
        {
            CompanyId = companyId,
            EntityType = "REQUISICION",
            EntityId = request.EntityId,
            Folio = $"REQ-{request.EntityId}",
            DocumentCategory = "RequisicionAdjunto",
            DocumentTypeName = request.DocumentTypeName,
            FileName = request.FileName,
            FilePath = request.FilePath,
            ValidationStatus = "Vigente",
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _dbContext.DigitalAttachmentRecords.Add(doc);
        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(doc.Id);
    }
}
