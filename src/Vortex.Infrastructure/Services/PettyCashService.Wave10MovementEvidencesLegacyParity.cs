using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PettyCashService
{
    public async Task<Result<int>> ManagePettyCashMovementEvidenceWave10Async(
        int companyId, PettyCashAttachmentWave08Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        if (request.IsDelete)
        {
            var att = await _context.PettyCashEvidenceAttachments
                .FirstOrDefaultAsync(a => a.Id == request.AttachmentId && a.CompanyId == companyId && !a.IsDeleted, ct);
            if (att == null)
                return Result<int>.Failure("Evidencia de caja chica no encontrada.", "ATTACHMENT_NOT_FOUND");

            att.IsDeleted = true;
            att.DeletedAtUtc = now;
            att.DeletedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
            await _context.SaveChangesAsync(ct);
            return Result<int>.Success(att.Id);
        }

        var entity = new PettyCashEvidenceAttachment
        {
            CompanyId = companyId,
            PettyCashTransactionId = request.PettyCashTransactionId,
            FileName = request.FileName,
            FileType = string.IsNullOrWhiteSpace(request.FileType) ? "EVIDENCIA_MOVIMIENTO" : request.FileType,
            FilePath = request.FilePath,
            DocumentFolio = request.DocumentFolio,
            Status = "ACTIVO",
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _context.PettyCashEvidenceAttachments.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(entity.Id);
    }
}
