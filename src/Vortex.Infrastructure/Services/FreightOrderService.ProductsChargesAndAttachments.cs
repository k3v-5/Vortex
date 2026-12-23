using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class FreightOrderService
{
    public async Task<Result<List<FreightOrderItemProductDto>>> GetProductsByOrderIdAsync(int freightOrderId, CancellationToken ct = default)
    {
        var products = await _dbContext.FreightOrderItemProducts
            .Where(p => p.FreightOrderId == freightOrderId)
            .ToListAsync(ct);

        var dtos = products.Select(p => new FreightOrderItemProductDto(
            p.Id,
            p.FreightOrderId,
            p.SatProductServiceCode,
            p.Description,
            p.Quantity,
            p.UnitOfMeasure,
            p.SatUnitCode,
            p.WeightKg,
            p.VolumeM3,
            p.PackagingType,
            p.SatPackagingCode,
            p.IsHazardousMaterial,
            p.HazMatCode,
            p.CustomsPedimentoNumber,
            p.EstimatedValueMxn,
            p.Notes
        )).ToList();

        return Result<List<FreightOrderItemProductDto>>.Success(dtos);
    }

    public async Task<Result<FreightOrderItemProductDto>> CreateProductAsync(AddFreightOrderProductDto dto, CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .Include(o => o.Products)
            .FirstOrDefaultAsync(o => o.Id == dto.FreightOrderId, ct);

        if (order == null)
            return Result<FreightOrderItemProductDto>.Failure($"No se encontró el pedido con ID {dto.FreightOrderId}.");

        var product = new FreightOrderItemProduct
        {
            FreightOrderId = dto.FreightOrderId,
            SatProductServiceCode = dto.SatProductServiceCode,
            Description = dto.Description,
            Quantity = dto.Quantity,
            UnitOfMeasure = dto.UnitOfMeasure,
            SatUnitCode = dto.SatUnitCode,
            WeightKg = dto.WeightKg,
            VolumeM3 = dto.VolumeM3,
            PackagingType = dto.PackagingType,
            SatPackagingCode = dto.SatPackagingCode,
            IsHazardousMaterial = dto.IsHazardousMaterial,
            HazMatCode = dto.HazMatCode ?? string.Empty,
            CustomsPedimentoNumber = dto.CustomsPedimentoNumber ?? string.Empty,
            EstimatedValueMxn = dto.EstimatedValueMxn,
            Notes = dto.Notes ?? string.Empty
        };

        _dbContext.FreightOrderItemProducts.Add(product);

        order.TotalWeightKg += dto.WeightKg;
        order.TotalPieces += (int)Math.Round(dto.Quantity);

        await _dbContext.SaveChangesAsync(ct);

        var resDto = new FreightOrderItemProductDto(
            product.Id,
            product.FreightOrderId,
            product.SatProductServiceCode,
            product.Description,
            product.Quantity,
            product.UnitOfMeasure,
            product.SatUnitCode,
            product.WeightKg,
            product.VolumeM3,
            product.PackagingType,
            product.SatPackagingCode,
            product.IsHazardousMaterial,
            product.HazMatCode,
            product.CustomsPedimentoNumber,
            product.EstimatedValueMxn,
            product.Notes
        );

        return Result<FreightOrderItemProductDto>.Success(resDto);
    }

    public async Task<Result<bool>> DeleteProductAsync(int productId, CancellationToken ct = default)
    {
        var product = await _dbContext.FreightOrderItemProducts.FirstOrDefaultAsync(p => p.Id == productId, ct);
        if (product == null)
            return Result<bool>.Failure($"No se encontró el producto con ID {productId}.");

        var order = await _dbContext.CustomerFreightOrders.FirstOrDefaultAsync(o => o.Id == product.FreightOrderId, ct);
        if (order != null)
        {
            order.TotalWeightKg = Math.Max(0, order.TotalWeightKg - product.WeightKg);
            order.TotalPieces = Math.Max(0, order.TotalPieces - (int)Math.Round(product.Quantity));
        }

        _dbContext.FreightOrderItemProducts.Remove(product);
        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<List<FreightOrderCommercialChargeDto>>> GetChargesByOrderIdAsync(int freightOrderId, CancellationToken ct = default)
    {
        var charges = await _dbContext.FreightOrderCommercialCharges
            .Where(c => c.FreightOrderId == freightOrderId)
            .ToListAsync(ct);

        var dtos = charges.Select(c => new FreightOrderCommercialChargeDto(
            c.Id,
            c.FreightOrderId,
            c.ConceptCode,
            c.ConceptDescription,
            c.Subtotal,
            c.VatPercentage,
            c.VatAmount,
            c.VatRetentionPercentage,
            c.VatRetentionAmount,
            c.TotalAmount,
            c.Currency,
            c.BillableToCustomer,
            c.IsInvoiced,
            c.InvoiceUuid
        )).ToList();

        return Result<List<FreightOrderCommercialChargeDto>>.Success(dtos);
    }

    public async Task<Result<FreightOrderCommercialChargeDto>> CreateChargeAsync(AddFreightOrderChargeDto dto, CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .Include(o => o.Charges)
            .FirstOrDefaultAsync(o => o.Id == dto.FreightOrderId, ct);

        if (order == null)
            return Result<FreightOrderCommercialChargeDto>.Failure($"No se encontró el pedido con ID {dto.FreightOrderId}.");

        decimal vat = Math.Round(dto.Subtotal * (dto.VatPercentage / 100m), 2);
        decimal ret = Math.Round(dto.Subtotal * (dto.VatRetentionPercentage / 100m), 2);
        decimal total = Math.Round(dto.Subtotal + vat - ret, 2);

        var charge = new FreightOrderCommercialCharge
        {
            FreightOrderId = dto.FreightOrderId,
            ConceptCode = dto.ConceptCode,
            ConceptDescription = dto.ConceptDescription,
            Subtotal = dto.Subtotal,
            VatPercentage = dto.VatPercentage,
            VatAmount = vat,
            VatRetentionPercentage = dto.VatRetentionPercentage,
            VatRetentionAmount = ret,
            TotalAmount = total,
            Currency = string.IsNullOrWhiteSpace(dto.Currency) ? order.Currency : dto.Currency,
            BillableToCustomer = dto.BillableToCustomer
        };

        _dbContext.FreightOrderCommercialCharges.Add(charge);

        order.TotalAmount += total;

        await _dbContext.SaveChangesAsync(ct);

        var resDto = new FreightOrderCommercialChargeDto(
            charge.Id,
            charge.FreightOrderId,
            charge.ConceptCode,
            charge.ConceptDescription,
            charge.Subtotal,
            charge.VatPercentage,
            charge.VatAmount,
            charge.VatRetentionPercentage,
            charge.VatRetentionAmount,
            charge.TotalAmount,
            charge.Currency,
            charge.BillableToCustomer,
            charge.IsInvoiced,
            charge.InvoiceUuid
        );

        return Result<FreightOrderCommercialChargeDto>.Success(resDto);
    }

    public async Task<Result<List<FreightOrderAttachmentDto>>> GetAttachmentsByOrderIdAsync(int freightOrderId, CancellationToken ct = default)
    {
        var attachments = await _dbContext.FreightOrderAttachments
            .Where(a => a.FreightOrderId == freightOrderId)
            .OrderByDescending(a => a.Id)
            .ToListAsync(ct);

        var dtos = attachments.Select(a => new FreightOrderAttachmentDto(
            a.Id,
            a.FreightOrderId,
            a.DocumentTypeName,
            a.FileName,
            a.FileExtension,
            a.FileSizeBytes,
            a.StorageUrl,
            a.MimeType,
            a.UploadedByUser,
            a.HashSha256,
            a.CreatedAtUtc
        )).ToList();

        return Result<List<FreightOrderAttachmentDto>>.Success(dtos);
    }

    public async Task<Result<FreightOrderAttachmentDto>> CreateAttachmentAsync(AddFreightOrderAttachmentDto dto, CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders.FirstOrDefaultAsync(o => o.Id == dto.FreightOrderId, ct);
        if (order == null)
            return Result<FreightOrderAttachmentDto>.Failure($"No se encontró el pedido con ID {dto.FreightOrderId}.");

        string raw = $"{dto.FreightOrderId}|{dto.FileName}|{dto.FileSizeBytes}|{DateTime.UtcNow:O}";
                string hash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(raw);

        var attachment = new FreightOrderAttachment
        {
            FreightOrderId = dto.FreightOrderId,
            DocumentTypeName = dto.DocumentTypeName,
            FileName = dto.FileName,
            FileExtension = dto.FileExtension,
            FileSizeBytes = dto.FileSizeBytes,
            StorageUrl = dto.StorageUrl,
            MimeType = dto.MimeType,
            UploadedByUser = dto.UploadedByUser,
            HashSha256 = hash
        };

        _dbContext.FreightOrderAttachments.Add(attachment);
        await _dbContext.SaveChangesAsync(ct);

        var resDto = new FreightOrderAttachmentDto(
            attachment.Id,
            attachment.FreightOrderId,
            attachment.DocumentTypeName,
            attachment.FileName,
            attachment.FileExtension,
            attachment.FileSizeBytes,
            attachment.StorageUrl,
            attachment.MimeType,
            attachment.UploadedByUser,
            attachment.HashSha256,
            attachment.CreatedAtUtc
        );

        return Result<FreightOrderAttachmentDto>.Success(resDto);
    }
}
