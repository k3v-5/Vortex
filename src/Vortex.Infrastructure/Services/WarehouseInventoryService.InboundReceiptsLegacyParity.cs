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

public partial class WarehouseInventoryService
{
    public async Task<Result<WarehouseReceiptAdjustmentLegacyDto>> SaveWarehouseReceiptAdjustmentLegacyAsync(
        SaveWarehouseReceiptAdjustmentLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request == null)
            return Result<WarehouseReceiptAdjustmentLegacyDto>.Failure("La solicitud de entrada/ajuste de almacén no puede ser nula.");

        if (request.CompanyId <= 0)
            return Result<WarehouseReceiptAdjustmentLegacyDto>.Failure("El identificador de empresa debe ser mayor a 0.");

        if (request.WarehouseStoreId <= 0)
            return Result<WarehouseReceiptAdjustmentLegacyDto>.Failure("Debe seleccionar un almacén destino válido.");

        if (!request.WithoutInvoice && string.IsNullOrWhiteSpace(request.InvoiceFolio) && string.IsNullOrWhiteSpace(request.SupplierName))
            return Result<WarehouseReceiptAdjustmentLegacyDto>.Failure("Para entradas con factura, se requiere el folio de factura o el nombre del proveedor.");

        WarehouseReceiptAdjustmentRecord? entity;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.WarehouseReceiptAdjustments
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (entity == null)
                return Result<WarehouseReceiptAdjustmentLegacyDto>.Failure($"No se encontró la entrada de almacén con ID {request.Id.Value}.");

            entity.WarehouseStoreId = request.WarehouseStoreId;
            entity.PurchaseOrderFolio = request.PurchaseOrderFolio;
            entity.InvoiceSeries = request.InvoiceSeries;
            entity.InvoiceFolio = request.InvoiceFolio;
            entity.InvoiceDate = request.InvoiceDate;
            entity.InvoiceSubtotal = request.InvoiceSubtotal;
            entity.InvoiceTaxAmount = request.InvoiceTaxAmount;
            entity.InvoiceTotal = request.InvoiceTotal;
            entity.WithoutInvoice = request.WithoutInvoice;
            entity.WithoutPurchaseOrder = request.WithoutPurchaseOrder;
            entity.SupplierName = request.SupplierName ?? string.Empty;
            entity.SupplierId = request.SupplierId;
            entity.ReceivedByEmployee = request.ReceivedByEmployee ?? string.Empty;
            entity.Remarks = request.Remarks;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User;
        }
        else
        {
            var folio = $"REC-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}";
            entity = new WarehouseReceiptAdjustmentRecord
            {
                CompanyId = request.CompanyId,
                WarehouseStoreId = request.WarehouseStoreId,
                ReceiptFolio = folio,
                PurchaseOrderFolio = request.PurchaseOrderFolio,
                InvoiceSeries = request.InvoiceSeries,
                InvoiceFolio = request.InvoiceFolio,
                InvoiceDate = request.InvoiceDate,
                InvoiceSubtotal = request.InvoiceSubtotal,
                InvoiceTaxAmount = request.InvoiceTaxAmount,
                InvoiceTotal = request.InvoiceTotal,
                WithoutInvoice = request.WithoutInvoice,
                WithoutPurchaseOrder = request.WithoutPurchaseOrder,
                SupplierName = request.SupplierName ?? string.Empty,
                SupplierId = request.SupplierId,
                ReceivedByEmployee = request.ReceivedByEmployee ?? string.Empty,
                Status = "APLICADO",
                Remarks = request.Remarks,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User
            };

            await _dbContext.WarehouseReceiptAdjustments.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = new WarehouseReceiptAdjustmentLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.WarehouseStoreId,
            entity.ReceiptFolio,
            entity.PurchaseOrderFolio,
            entity.InvoiceSeries,
            entity.InvoiceFolio,
            entity.InvoiceDate,
            entity.InvoiceSubtotal,
            entity.InvoiceTaxAmount,
            entity.InvoiceTotal,
            entity.WithoutInvoice,
            entity.WithoutPurchaseOrder,
            entity.SupplierName,
            entity.SupplierId,
            entity.ReceivedByEmployee,
            entity.Status,
            entity.Remarks,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

        return Result<WarehouseReceiptAdjustmentLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteWarehouseReceiptAdjustmentLegacyAsync(
        int companyId,
        long id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificadores inválidos para eliminación.");

        var entity = await _dbContext.WarehouseReceiptAdjustments
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure($"No se encontró la entrada de almacén con ID {id}.");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"Entrada de almacén con ID {id} eliminada exitosamente.");
    }

    public async Task<Result<WarehouseReceiptAdjustmentLegacyDto>> GetWarehouseReceiptAdjustmentByIdLegacyAsync(
        int companyId,
        long id,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<WarehouseReceiptAdjustmentLegacyDto>.Failure("Identificadores inválidos.");

        var entity = await _dbContext.WarehouseReceiptAdjustments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<WarehouseReceiptAdjustmentLegacyDto>.Failure($"No se encontró la entrada de almacén con ID {id}.");

        var dto = new WarehouseReceiptAdjustmentLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.WarehouseStoreId,
            entity.ReceiptFolio,
            entity.PurchaseOrderFolio,
            entity.InvoiceSeries,
            entity.InvoiceFolio,
            entity.InvoiceDate,
            entity.InvoiceSubtotal,
            entity.InvoiceTaxAmount,
            entity.InvoiceTotal,
            entity.WithoutInvoice,
            entity.WithoutPurchaseOrder,
            entity.SupplierName,
            entity.SupplierId,
            entity.ReceivedByEmployee,
            entity.Status,
            entity.Remarks,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

        return Result<WarehouseReceiptAdjustmentLegacyDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<WarehouseReceiptAdjustmentLegacyDto>>> GetWarehouseReceiptAdjustmentsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<WarehouseReceiptAdjustmentLegacyDto>>.Failure("El identificador de empresa debe ser mayor a 0.");

        var list = await _dbContext.WarehouseReceiptAdjustments
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new WarehouseReceiptAdjustmentLegacyDto(
                x.Id,
                x.CompanyId,
                x.WarehouseStoreId,
                x.ReceiptFolio,
                x.PurchaseOrderFolio,
                x.InvoiceSeries,
                x.InvoiceFolio,
                x.InvoiceDate,
                x.InvoiceSubtotal,
                x.InvoiceTaxAmount,
                x.InvoiceTotal,
                x.WithoutInvoice,
                x.WithoutPurchaseOrder,
                x.SupplierName,
                x.SupplierId,
                x.ReceivedByEmployee,
                x.Status,
                x.Remarks,
                x.CreatedAtUtc,
                x.CreatedBy
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<WarehouseReceiptAdjustmentLegacyDto>>.Success(list);
    }
}
