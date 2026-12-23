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
    public async Task<Result<int>> ManageFreightOrderDocumentWave10Async(
        int companyId, ManageOrderDocumentWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        if (request.IsDelete)
        {
            var att = await _dbContext.FreightOrderAttachments
                .FirstOrDefaultAsync(a => a.Id == request.AttachmentId && !a.IsDeleted, ct);
            if (att == null)
                return Result<int>.Failure("Documento de pedido no encontrado.", "DOC_NOT_FOUND");

            att.IsDeleted = true;
            att.DeletedAtUtc = now;
            att.DeletedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
            await _dbContext.SaveChangesAsync(ct);
            return Result<int>.Success(att.Id);
        }

        var order = await _dbContext.CustomerFreightOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == request.FreightOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (order == null)
            return Result<int>.Failure("Pedido de flete no encontrado.", "ORDER_NOT_FOUND");

        var doc = new FreightOrderAttachment
        {
            FreightOrderId = order.Id,
            DocumentTypeName = request.DocumentTypeName.Trim(),
            FileName = request.FileName.Trim(),
            StorageUrl = request.StorageUrl.Trim(),
            UploadedByUser = string.IsNullOrWhiteSpace(user) ? "system" : user,
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _dbContext.FreightOrderAttachments.Add(doc);
        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(doc.Id);
    }

    public async Task<Result<string>> UpdateOrderRequiredEquipmentWave10Async(
        int companyId, UpdateOrderRequiredEquipmentWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .FirstOrDefaultAsync(o => o.Id == request.FreightOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (order == null)
            return Result<string>.Failure("Pedido no encontrado.", "ORDER_NOT_FOUND");

        var spec = $"EQUIPO:{request.RequiredEquipmentSpec.Trim()}";
        order.Notes = request.RemoveSpec
            ? order.Notes.Replace(spec, string.Empty).Trim()
            : $"{order.Notes} | {spec}".Trim();
        order.UpdatedAtUtc = DateTime.UtcNow;
        order.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Equipo requerido actualizado en pedido {order.Folio}.");
    }
}
