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

public partial class FreightOrderService
{
    public async Task<Result<IReadOnlyList<OrderAttachmentRowWave07Dto>>> GetOrderAttachmentsWave07Async(
        int companyId, int freightOrderId, CancellationToken ct = default)
    {
        var query = from att in _dbContext.FreightOrderAttachments.AsNoTracking()
                    join ord in _dbContext.CustomerFreightOrders.AsNoTracking() on att.FreightOrderId equals ord.Id
                    where !att.IsDeleted && !ord.IsDeleted && ord.CompanyId == companyId && att.FreightOrderId == freightOrderId
                    select att;

        var rows = await query.OrderByDescending(a => a.Id)
            .Select(a => new OrderAttachmentRowWave07Dto(a.Id, a.FreightOrderId, a.DocumentTypeName, a.FileName, a.StorageUrl))
            .ToListAsync(ct);
        return Result<IReadOnlyList<OrderAttachmentRowWave07Dto>>.Success(rows);
    }

    public async Task<Result<LegacyPickActionResultWave07Dto>> AttachOrDeleteOrderDocumentWave07Async(
        int companyId, ManageOrderAttachmentWave07Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders.AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == request.FreightOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (order is null)
            return Result<LegacyPickActionResultWave07Dto>.Failure("Pedido no encontrado.");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;

        if (request.Delete && request.AttachmentId.HasValue)
        {
            if (order.AssignmentOrderId.HasValue && order.AssignmentOrderId.Value > 0)
                return Result<LegacyPickActionResultWave07Dto>.Failure("No se puede eliminar documento: el pedido ya tiene asignación activa.");

            var existing = await _dbContext.FreightOrderAttachments
                .FirstOrDefaultAsync(a => a.Id == request.AttachmentId.Value && a.FreightOrderId == order.Id && !a.IsDeleted, ct);
            if (existing is null)
                return Result<LegacyPickActionResultWave07Dto>.Failure("Documento adjunto no encontrado.");
            existing.IsDeleted = true;
            existing.DeletedAtUtc = now;
            existing.DeletedBy = actor;
            await _dbContext.SaveChangesAsync(ct);
            return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, existing.Id, "Documento de pedido eliminado."));
        }

        var att = new FreightOrderAttachment
        {
            FreightOrderId = order.Id,
            DocumentTypeName = string.IsNullOrWhiteSpace(request.DocumentTypeName) ? "PEDIDO" : request.DocumentTypeName.Trim(),
            FileName = request.FileName.Trim(),
            FileExtension = System.IO.Path.GetExtension(request.FileName),
            StorageUrl = request.StorageUrl.Trim(),
            MimeType = "application/pdf",
            UploadedByUser = actor,
            CreatedAtUtc = now,
            CreatedBy = actor
        };
        _dbContext.FreightOrderAttachments.Add(att);
        await _dbContext.SaveChangesAsync(ct);
        return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, att.Id, "Archivo Cargado Correctamente"));
    }

    public async Task<Result<LegacyPickActionResultWave07Dto>> LinkOrdersToPreInvoiceOrUsaInvoiceWave07Async(
        int companyId, LinkOrdersToInvoiceWave07Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.FreightOrderIds is null || request.FreightOrderIds.Count == 0)
            return Result<LegacyPickActionResultWave07Dto>.Failure("Debe seleccionar al menos un pedido para anexar.");

        var orders = await _dbContext.CustomerFreightOrders
            .Where(o => o.CompanyId == companyId && !o.IsDeleted && request.FreightOrderIds.Contains(o.Id))
            .ToListAsync(ct);
        if (orders.Count == 0)
            return Result<LegacyPickActionResultWave07Dto>.Failure("Pedidos no encontrados.");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;
        foreach (var o in orders)
        {
            o.InvoiceFolio = request.InvoiceFolio.Trim();
            o.InvoiceDateUtc = now;
            o.Status = FreightOrderStatus.Facturado;
            o.UpdatedAtUtc = now;
            o.UpdatedBy = actor;
        }
        await _dbContext.SaveChangesAsync(ct);
        return Result<LegacyPickActionResultWave07Dto>.Success(
            new LegacyPickActionResultWave07Dto(true, orders.Count, $"Pedidos anexados a factura {(request.IsUsaInvoice ? "USA" : "MX")}."));
    }

    public async Task<Result<LegacyPickActionResultWave07Dto>> AssignTrailerToFreightOrderWave07Async(
        int companyId, AssignTrailerToOrderWave07Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .FirstOrDefaultAsync(o => o.Id == request.FreightOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (order is null)
            return Result<LegacyPickActionResultWave07Dto>.Failure("Pedido no encontrado.");

        order.AssignedTrailerCode = request.TrailerCode.Trim();
        order.UpdatedAtUtc = DateTime.UtcNow;
        order.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);
        return Result<LegacyPickActionResultWave07Dto>.Success(
            new LegacyPickActionResultWave07Dto(true, order.Id, "Remolque asignado al pedido correctamente."));
    }
}
