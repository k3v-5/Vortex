using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementSupplierService
{
    public async Task<Result<SupplyRequisitionItemLegacyDto>> SaveMaterialRequisitionItemLegacyAsync(
        int companyId,
        SaveMaterialRequisitionItemRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SupplyRequisitionItemLegacyDto>.Failure("Empresa requerida.");
        if (request.Quantity <= 0)
            return Result<SupplyRequisitionItemLegacyDto>.Failure("La cantidad debe ser mayor a cero.");

        var req = await _dbContext.SupplyRequisitions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == request.RequisitionId, ct);
        if (req is null)
            return Result<SupplyRequisitionItemLegacyDto>.Failure("Requisición no encontrada.");

        var reqExt = await _dbContext.SupplyRequisitionLegacyExtensions.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.SupplyRequisitionId == req.Id, ct);
        if (reqExt?.LinkedToQuote == true)
            return Result<SupplyRequisitionItemLegacyDto>.Failure("No se puede eliminar. El detalle se está usando en una requisición de cotización.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var item = request.ItemId.HasValue && request.ItemId.Value > 0
            ? await _dbContext.SupplyRequisitionItems.IgnoreQueryFilters()
                .FirstOrDefaultAsync(i => !i.IsDeleted && i.CompanyId == companyId && i.Id == request.ItemId.Value && i.RequisitionId == req.Id, ct)
            : null;

        if (request.ItemId.HasValue && request.ItemId.Value > 0 && item is null)
            return Result<SupplyRequisitionItemLegacyDto>.Failure("Partida de requisición no encontrada.");

        if (item is null)
        {
            item = new SupplyRequisitionItem
            {
                CompanyId = companyId,
                RequisitionId = req.Id,
                Status = "PENDIENTE",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.SupplyRequisitionItems.Add(item);
        }

        item.SupplyItemId = request.SupplyItemId ?? 0;
        item.SupplyItemCode = item.SupplyItemId > 0 ? $"ART-{item.SupplyItemId}" : "MANUAL";
        item.SupplyItemName = (request.Description ?? string.Empty).Trim().ToUpperInvariant();
        item.QuantityRequested = request.Quantity;
        item.EstimatedUnitPrice = request.EstimatedUnitPrice;
        item.Notes = (request.Observations ?? string.Empty).Trim().ToUpperInvariant();
        item.UpdatedBy = actor;
        item.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        var itemExt = await _dbContext.SupplyRequisitionItemLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.SupplyRequisitionItemId == item.Id, ct);
        if (itemExt is null)
        {
            itemExt = new SupplyRequisitionItemLegacyExtension
            {
                CompanyId = companyId,
                SupplyRequisitionItemId = item.Id,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.SupplyRequisitionItemLegacyExtensions.Add(itemExt);
        }

        itemExt.WarehouseId = request.WarehouseId;
        itemExt.WarehouseName = request.WarehouseName?.Trim() ?? string.Empty;
        itemExt.UnitOfMeasureName = (request.UnitOfMeasure ?? "PZA").Trim().ToUpperInvariant();
        itemExt.RequiresSupplierQuote = request.RequiresSupplierQuote;
        itemExt.Observations = item.Notes;
        itemExt.UpdatedBy = actor;
        itemExt.UpdatedAtUtc = DateTime.UtcNow;

        await RecalculateRequisitionTotalAsync(req, ct);

        return Result<SupplyRequisitionItemLegacyDto>.Success(new SupplyRequisitionItemLegacyDto(
            item.Id, item.SupplyItemId, item.SupplyItemCode, item.SupplyItemName, item.QuantityRequested,
            item.QuantityDispensed, item.EstimatedUnitPrice, itemExt.WarehouseId, itemExt.WarehouseName,
            itemExt.UnitOfMeasureName, itemExt.RequiresSupplierQuote, itemExt.Observations, item.Status));
    }

    public async Task<Result<string>> CancelMaterialRequisitionItemLegacyAsync(
        int companyId,
        int itemId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var item = await _dbContext.SupplyRequisitionItems.IgnoreQueryFilters()
            .FirstOrDefaultAsync(i => !i.IsDeleted && i.CompanyId == companyId && i.Id == itemId, ct);
        if (item is null)
            return Result<string>.Failure("Partida no encontrada.");

        var reqExt = await _dbContext.SupplyRequisitionLegacyExtensions.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.SupplyRequisitionId == item.RequisitionId, ct);
        if (reqExt?.LinkedToQuote == true)
            return Result<string>.Failure("No se puede eliminar. El detalle se está usando en una requisición de cotización.");

        item.IsDeleted = true;
        item.Status = "CANCELADO";
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"El registro <b>{item.Id}</b> fue Cancelado!.");
    }

    public async Task<Result<SupplyRequisitionAttachmentLegacyDto>> AddMaterialRequisitionAttachmentLegacyAsync(
        int companyId,
        UploadMaterialRequisitionAttachmentRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SupplyRequisitionAttachmentLegacyDto>.Failure("Empresa requerida.");
        if (request.RequisitionId <= 0)
            return Result<SupplyRequisitionAttachmentLegacyDto>.Failure("Favor de Seleccionar ó Guardar la Reuisición antes de adjuntar el documento.");

        var exists = await _dbContext.SupplyRequisitions.IgnoreQueryFilters()
            .AnyAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == request.RequisitionId, ct);
        if (!exists)
            return Result<SupplyRequisitionAttachmentLegacyDto>.Failure("Requisición no encontrada.");

        if (string.IsNullOrWhiteSpace(request.FileName) || string.IsNullOrWhiteSpace(request.ContentBase64))
            return Result<SupplyRequisitionAttachmentLegacyDto>.Failure("Archivo y contenido requeridos.");

        var fileBytes = Convert.FromBase64String(request.ContentBase64.Trim());
        var ext = System.IO.Path.GetExtension(request.FileName).ToLowerInvariant();
        if (ext == ".xml")
        {
            var text = Encoding.UTF8.GetString(fileBytes);
            var xmlIdx = text.IndexOf("<?xml ", StringComparison.OrdinalIgnoreCase);
            if (xmlIdx > 0)
                fileBytes = Encoding.UTF8.GetBytes(text[xmlIdx..]);
        }

        var contentType = ext switch
        {
            ".pdf" => "application/pdf",
            ".xml" => "application/xml",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            _ => "application/octet-stream"
        };

        var attachment = new SupplyRequisitionAttachment
        {
            CompanyId = companyId,
            SupplyRequisitionId = request.RequisitionId,
            FileName = request.FileName.Trim(),
            FileExtension = ext,
            ContentType = contentType,
            FileSizeBytes = fileBytes.LongLength,
            ContentSha256 = SecurityHelper.ComputeSha256Hash(Convert.ToBase64String(fileBytes)),
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };
        _dbContext.SupplyRequisitionAttachments.Add(attachment);
        await _dbContext.SaveChangesAsync(ct);

        return Result<SupplyRequisitionAttachmentLegacyDto>.Success(new SupplyRequisitionAttachmentLegacyDto(
            attachment.Id, attachment.FileName, attachment.FileExtension, attachment.ContentType,
            attachment.FileSizeBytes, attachment.ContentSha256));
    }

    public async Task<Result<string>> DeleteMaterialRequisitionAttachmentLegacyAsync(
        int companyId,
        int attachmentId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var attachment = await _dbContext.SupplyRequisitionAttachments.IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => !a.IsDeleted && a.CompanyId == companyId && a.Id == attachmentId, ct);
        if (attachment is null)
            return Result<string>.Failure("Documento no encontrado.");

        attachment.IsDeleted = true;
        attachment.DeletedAtUtc = DateTime.UtcNow;
        attachment.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Documento Eliminado.");
    }

    private async Task RecalculateRequisitionTotalAsync(SupplyRequisition req, CancellationToken ct)
    {
        var items = await _dbContext.SupplyRequisitionItems.IgnoreQueryFilters()
            .Where(i => !i.IsDeleted && i.CompanyId == req.CompanyId && i.RequisitionId == req.Id)
            .ToListAsync(ct);
        req.EstimatedTotalCost = items.Sum(i => i.QuantityRequested * i.EstimatedUnitPrice);
        await _dbContext.SaveChangesAsync(ct);
    }
}
