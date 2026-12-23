using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FreightOrderService
{
    public async Task<Result<string>> ManagePendingOrderCcpDocumentWave14Async(
        int companyId, ManagePendingOrderCcpDocWave14Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .FirstOrDefaultAsync(x => x.Id == request.FreightOrderId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (order == null)
            return Result<string>.Failure("Pedido de flete no encontrado.", "FREIGHT_ORDER_NOT_FOUND");

        var action = request.ActionType.Trim().ToUpperInvariant();
        if (action == "DELETE" && request.AttachmentId.HasValue)
        {
            var att = await _dbContext.FreightOrderAttachments
                .FirstOrDefaultAsync(x => x.Id == request.AttachmentId.Value && x.FreightOrderId == order.Id && !x.IsDeleted, ct);
            if (att == null)
                return Result<string>.Failure("Documento adjunto de pedido no encontrado.", "ORDER_ATTACHMENT_NOT_FOUND");

            att.IsDeleted = true;
            att.DeletedAtUtc = DateTime.UtcNow;
            att.DeletedBy = user;
            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success($"Adjunto CCP {att.Id} eliminado de pedido {order.Folio}.");
        }

        if (request.UpdatedKm.HasValue && request.UpdatedKm.Value > 0m)
            order.EstimatedKm = request.UpdatedKm.Value;
        if (!string.IsNullOrWhiteSpace(request.CarrierRfc))
            order.BookingReference = request.CarrierRfc.Trim().ToUpperInvariant();
        order.UpdatedAtUtc = DateTime.UtcNow;
        order.UpdatedBy = user;

        var doc = new FreightOrderAttachment
        {
            FreightOrderId = order.Id,
            DocumentTypeName = request.DocumentTypeName.Trim(),
            FileName = request.FileName.Trim(),
            FileExtension = System.IO.Path.GetExtension(request.FileName.Trim()),
            StorageUrl = $"/attachments/freight-orders/{order.Id}/{request.FileName.Trim()}",
            UploadedByUser = user,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        _dbContext.FreightOrderAttachments.Add(doc);
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Documento CCP {doc.Id} adjuntado a pedido {order.Folio}.");
    }

    public async Task<Result<string>> ValidateControlDeskAttachmentWave14Async(
        int companyId, ControlDeskAttachmentWave14Request request, string user = "system", CancellationToken ct = default)
    {
        var doc = await _dbContext.DigitalAttachmentRecords
            .FirstOrDefaultAsync(x => x.Id == request.AttachmentId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (doc == null)
            return Result<string>.Failure("Evidencia de mesa de control no encontrada.", "CONTROL_DESK_DOC_NOT_FOUND");

        doc.ValidationStatus = request.Verify ? "Validado" : "Rechazado";
        doc.ValidatedBy = user;
        doc.ValidationDate = DateTime.UtcNow;
        doc.Notes = $"[PAGS:{request.PageCount}] {request.Notes?.Trim()}".Trim();
        doc.UpdatedAtUtc = DateTime.UtcNow;
        doc.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Evidencia {doc.Id} marcada como {doc.ValidationStatus}.");
    }
}
