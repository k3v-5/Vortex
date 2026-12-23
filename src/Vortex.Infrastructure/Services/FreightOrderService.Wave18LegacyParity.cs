using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FreightOrderService
{
    public async Task<Result<int>> ManageFreightOrderAttachmentWave18Async(
        FreightOrderAttachmentManageWave18Request request,
        CancellationToken cancellationToken = default)
    {
        if (string.Equals(request.ActionType, "DELETE", StringComparison.OrdinalIgnoreCase))
        {
            if (!request.AttachmentId.HasValue || request.AttachmentId.Value <= 0)
            {
                return Result<int>.Failure("Debe seleccionar un archivo adjunto para eliminar.");
            }

            var existing = await _dbContext.FreightOrderAttachments
                .FirstOrDefaultAsync(a => a.Id == request.AttachmentId.Value
                    && a.FreightOrderId == request.FreightOrderId
                    && !a.IsDeleted, cancellationToken);
            if (existing is null)
            {
                return Result<int>.Failure($"Archivo adjunto {request.AttachmentId.Value} no encontrado.");
            }

            existing.IsDeleted = true;
            existing.DeletedAtUtc = DateTime.UtcNow;
            existing.DeletedBy = "system";
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<int>.Success(existing.Id);
        }

        if (string.IsNullOrWhiteSpace(request.FileName))
        {
            return Result<int>.Failure("El nombre del archivo es requerido.");
        }

        var safeName = Path.GetFileName(request.FileName.Trim());
        var attachment = new FreightOrderAttachment
        {
            FreightOrderId = request.FreightOrderId,
            DocumentTypeName = "EvidenciaPedido",
            FileName = safeName,
            FileExtension = Path.GetExtension(safeName),
            FileSizeBytes = 1024,
            StorageUrl = $"/freight-orders/{request.FreightOrderId}/attachments/{safeName}",
            MimeType = "application/pdf",
            UploadedByUser = "system",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _dbContext.FreightOrderAttachments.Add(attachment);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(attachment.Id);
    }
}
