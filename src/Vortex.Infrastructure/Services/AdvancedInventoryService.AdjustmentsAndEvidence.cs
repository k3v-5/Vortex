using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.AdvancedInventory.Dtos;
using Vortex.Common;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class AdvancedInventoryService
{
    public async Task<PagedResult<WarehouseAdjustmentReceiptDto>> GetAdjustmentReceiptsAsync(
        int companyId, int page, int pageSize, string? adjustmentType = null, CancellationToken ct = default)
    {

        var query = _dbContext.WarehouseAdjustmentReceipts
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(adjustmentType))
            query = query.Where(a => a.AdjustmentType == adjustmentType);

        int total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(a => a.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new WarehouseAdjustmentReceiptDto(
                a.Id,
                a.CompanyId,
                a.AdjustmentFolio,
                a.WarehouseId,
                a.WarehouseName,
                a.AdjustmentType,
                a.Reason,
                a.VendorId,
                a.VendorName,
                a.InvoiceReferenceUuid,
                a.TotalAmount,
                a.AccountingVoucherNumber,
                a.Status,
                a.AuthorizedBy,
                a.AuthorizedAtUtc,
                a.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return PagedResult<WarehouseAdjustmentReceiptDto>.Create(items, page, pageSize, total);
    }

    public async Task<Result<WarehouseAdjustmentReceiptDto>> CreateAdjustmentReceiptAsync(int companyId, CreateAdjustmentReceiptRequest request, CancellationToken ct = default)
    {

        var folio = $"AJU-{DateTime.UtcNow:yyyyMMdd}-{RandomNumberGenerator.GetInt32(1000, 9999)}";

        var receipt = new WarehouseAdjustmentReceipt
        {
            CompanyId = companyId,
            AdjustmentFolio = folio,
            WarehouseId = request.WarehouseId,
            WarehouseName = request.WarehouseName,
            AdjustmentType = request.AdjustmentType,
            Reason = request.Reason,
            VendorId = request.VendorId,
            VendorName = request.VendorName,
            InvoiceReferenceUuid = request.InvoiceReferenceUuid,
            TotalAmount = request.TotalAmount,
            AccountingVoucherNumber = request.AccountingVoucherNumber ?? $"POL-{folio}",
            Status = "APPROVED",
            AuthorizedBy = "Jefe de Almacén",
            AuthorizedAtUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "STORE_KEEPER"
        };

        _dbContext.WarehouseAdjustmentReceipts.Add(receipt);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Creado recibo de ajuste {Folio} tipo {Type} por ${Amount} MXN", folio, request.AdjustmentType, request.TotalAmount);

        return Result<WarehouseAdjustmentReceiptDto>.Success(new WarehouseAdjustmentReceiptDto(
            receipt.Id,
            receipt.CompanyId,
            receipt.AdjustmentFolio,
            receipt.WarehouseId,
            receipt.WarehouseName,
            receipt.AdjustmentType,
            receipt.Reason,
            receipt.VendorId,
            receipt.VendorName,
            receipt.InvoiceReferenceUuid,
            receipt.TotalAmount,
            receipt.AccountingVoucherNumber,
            receipt.Status,
            receipt.AuthorizedBy,
            receipt.AuthorizedAtUtc,
            receipt.CreatedAtUtc
        ));
    }

    public async Task<Result<List<WarehouseEvidenceDocumentDto>>> GetEvidenceDocumentsAsync(
        int companyId, string entityType, int entityId, CancellationToken ct = default)
    {

        var docs = await _dbContext.WarehouseEvidenceDocuments
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && d.EntityType == entityType && d.EntityId == entityId)
            .OrderByDescending(d => d.CreatedAtUtc)
            .Select(d => new WarehouseEvidenceDocumentDto(
                d.Id,
                d.CompanyId,
                d.EntityType,
                d.EntityId,
                d.FileName,
                d.MimeType,
                d.FileSizeBytes,
                d.DocumentHashSha256,
                d.StorageRelativePath,
                d.Description,
                d.UploadedByUserName,
                d.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return Result<List<WarehouseEvidenceDocumentDto>>.Success(docs);
    }

    public async Task<Result<WarehouseEvidenceDocumentDto>> AttachEvidenceDocumentAsync(int companyId, AttachEvidenceDocumentRequest request, CancellationToken ct = default)
    {

        byte[] rawBytes;
        try
        {
            rawBytes = Convert.FromBase64String(request.FileContentBase64);
        }
        catch (FormatException)
        {
            return Result<WarehouseEvidenceDocumentDto>.Failure("El contenido Base64 de la evidencia digital es inválido.");
        }

        string hash;
        hash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawBytes);

        var doc = new WarehouseEvidenceDocument
        {
            CompanyId = companyId,
            EntityType = request.EntityType,
            EntityId = request.EntityId,
            FileName = request.FileName,
            MimeType = request.MimeType,
            FileSizeBytes = request.FileSizeBytes,
            DocumentHashSha256 = hash,
            StorageRelativePath = $"/evidencias/almacen/{companyId}/{request.EntityType.ToLowerInvariant()}/{hash[..16]}_{request.FileName}",
            Description = request.Description ?? "Evidencia digital capturada en recepción de almacén.",
            UploadedByUserName = request.UploadedByUserName,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.UploadedByUserName
        };

        _dbContext.WarehouseEvidenceDocuments.Add(doc);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Adjuntada evidencia digital {FileName} (Hash: {Hash}) para {Entity} #{Id}", request.FileName, hash[..8], request.EntityType, request.EntityId);

        return Result<WarehouseEvidenceDocumentDto>.Success(new WarehouseEvidenceDocumentDto(
            doc.Id,
            doc.CompanyId,
            doc.EntityType,
            doc.EntityId,
            doc.FileName,
            doc.MimeType,
            doc.FileSizeBytes,
            doc.DocumentHashSha256,
            doc.StorageRelativePath,
            doc.Description,
            doc.UploadedByUserName,
            doc.CreatedAtUtc
        ));
    }

    public Task<Result<StockReorderSimulationResult>> CalculateStockReorderAsync(
        int companyId, StockReorderSimulationRequest request, CancellationToken ct = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<IAdvancedInventoryPolicy>(companyId);

        decimal effectiveMinimum = request.MinimumStock * policy.CriticalStockSafetyMultiplier;
        decimal suggestedReorder = request.MaximumStock > request.CurrentStock ? request.MaximumStock - request.CurrentStock : 0m;

        int daysUntilStockout = request.AverageDailyConsumption > 0m
            ? (int)Math.Floor(request.CurrentStock / request.AverageDailyConsumption)
            : 999;

        bool reorderRecommended = request.CurrentStock <= effectiveMinimum || daysUntilStockout <= request.SupplierLeadTimeDays;

        string urgency;
        if (request.CurrentStock == 0m || daysUntilStockout <= 2)
            urgency = "CRITICAL";
        else if (daysUntilStockout <= request.SupplierLeadTimeDays)
            urgency = "MEDIUM";
        else if (request.CurrentStock <= effectiveMinimum)
            urgency = "NORMAL";
        else
            urgency = "SURPLUS";

        string details = $"Tenant Policy Multiplier: {policy.CriticalStockSafetyMultiplier}x. " +
                         $"Min efectivo: {effectiveMinimum:F1} pzas. " +
                         $"Tiempo reposición proveedor: {request.SupplierLeadTimeDays} días. " +
                         $"Días de cobertura estimados: {daysUntilStockout} días.";

        var result = new StockReorderSimulationResult(
            suggestedReorder,
            daysUntilStockout,
            reorderRecommended,
            urgency,
            details
        );

        return Task.FromResult(Result<StockReorderSimulationResult>.Success(result));
    }
}
