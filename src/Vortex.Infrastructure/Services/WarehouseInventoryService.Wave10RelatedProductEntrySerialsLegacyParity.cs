using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WarehouseInventoryService
{
    public async Task<Result<string>> UpdateRelatedWarehouseProductWave10Async(
        long companyId, UpdateRelatedWarehouseProductWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var item = await _dbContext.WarehouseStockItems
            .FirstOrDefaultAsync(i => i.Id == request.StockItemId && i.CompanyId == companyId && !i.IsDeleted, ct);
        if (item == null)
            return Result<string>.Failure("Producto de almacen no encontrado.", "STOCK_NOT_FOUND");

        item.BinLocation = request.BinLocation.Trim();
        item.MinimumStock = request.MinimumStock;
        item.UpdatedAtUtc = DateTime.UtcNow;
        item.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Registro Actualizado");
    }

    public async Task<Result<int>> AttachWarehouseEntryEvidenceWave10Async(
        int companyId, ManageDigitalAttachmentWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        if (request.IsDelete)
        {
            var att = await _dbContext.DigitalAttachmentRecords
                .FirstOrDefaultAsync(a => a.Id == request.AttachmentId && a.CompanyId == companyId && !a.IsDeleted, ct);
            if (att == null)
                return Result<int>.Failure("Evidencia de entrada no encontrada.", "ATTACHMENT_NOT_FOUND");

            att.IsDeleted = true;
            att.DeletedAtUtc = now;
            att.DeletedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
            await _dbContext.SaveChangesAsync(ct);
            return Result<int>.Success(att.Id);
        }

        var doc = new DigitalAttachmentRecord
        {
            CompanyId = companyId,
            EntityType = "ENTRADA_ALMACEN",
            EntityId = request.EntityId,
            Folio = $"ENT-{request.EntityId}",
            DocumentCategory = "EvidenciaAlmacen",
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

    public async Task<Result<string>> AssignWarehouseEntrySerialsWave10Async(
        long companyId, AssignWarehouseEntrySerialsWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var item = await _dbContext.WarehouseStockItems
            .FirstOrDefaultAsync(i => i.Id == request.StockItemId && i.CompanyId == companyId && !i.IsDeleted, ct);
        if (item == null)
            return Result<string>.Failure("Articulo de entrada no encontrado.", "STOCK_NOT_FOUND");

        item.BinLocation = request.ClearSerials ? string.Empty : $"SERIES:{string.Join(",", request.SerialNumbers)}";
        item.UpdatedAtUtc = DateTime.UtcNow;
        item.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success(request.ClearSerials
            ? "Numeros de serie limpiados."
            : $"{request.SerialNumbers.Count} numero(s) de serie asignados a {item.ProductCode}.");
    }
}
