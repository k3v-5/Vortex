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

public partial class ShippingOrderSpecializedService
{
    public async Task<Result<IReadOnlyList<ModifiedOrderCargoProductLegacyDto>>> ListModifiedOrderCargoProductsLegacyAsync(
        int companyId,
        int shippingOrderId,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<ModifiedOrderCargoProductLegacyDto>>.Failure("Empresa requerida.");

        var rows = await _dbContext.ShippingOrderCargoItems
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && c.ShippingOrderId == shippingOrderId && !c.IsDeleted)
            .OrderBy(c => c.Id)
            .Select(c => MapToCargoProductDto(c))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ModifiedOrderCargoProductLegacyDto>>.Success(rows);
    }

    public async Task<Result<ModifiedOrderCargoProductLegacyDto>> AddModifiedOrderCargoProductLegacyAsync(
        int companyId,
        AddModifiedOrderCargoProductLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<ModifiedOrderCargoProductLegacyDto>.Failure("Empresa requerida.");
        if (await IsOrderLockedInAssignmentsAsync(companyId, request.ShippingOrderId, ct))
        {
            return Result<ModifiedOrderCargoProductLegacyDto>.Failure(
                "El pedido ya cuenta con asignaciones generadas y no se puede modificar en esta sección.");
        }

        var orderExists = await _dbContext.CustomerShippingOrders
            .AnyAsync(o => o.Id == request.ShippingOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (!orderExists) return Result<ModifiedOrderCargoProductLegacyDto>.Failure("Orden de servicio no encontrada.");

        var item = new ShippingOrderCargoItem
        {
            CompanyId = companyId,
            ShippingOrderId = request.ShippingOrderId,
            ProductName = request.ProductName?.Trim() ?? string.Empty,
            Quantity = request.Quantity,
            UnitOfMeasure = string.IsNullOrWhiteSpace(request.UnitOfMeasure) ? "PZA" : request.UnitOfMeasure.Trim(),
            WeightKg = request.WeightKg,
            DeclaredValue = request.DeclaredValue,
            SatProductServiceCode = request.SatProductServiceCode?.Trim() ?? string.Empty,
            SatPackagingCode = request.SatPackagingCode?.Trim() ?? "4G",
            SatUnitCode = request.SatUnitCode?.Trim() ?? "H87",
            IsHazardousMaterial = request.IsHazardousMaterial,
            HazardousMaterialCode = request.HazardousMaterialCode?.Trim(),
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.ShippingOrderCargoItems.Add(item);
        await _dbContext.SaveChangesAsync(ct);
        return Result<ModifiedOrderCargoProductLegacyDto>.Success(MapToCargoProductDto(item));
    }

    public async Task<Result<string>> DeleteModifiedOrderCargoProductLegacyAsync(
        int companyId,
        int shippingOrderId,
        int cargoItemId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.");
        if (await IsOrderLockedInAssignmentsAsync(companyId, shippingOrderId, ct))
        {
            return Result<string>.Failure("El pedido ya cuenta con asignaciones generadas y no se puede eliminar carga.");
        }

        var item = await _dbContext.ShippingOrderCargoItems
            .FirstOrDefaultAsync(c => c.Id == cargoItemId && c.ShippingOrderId == shippingOrderId && c.CompanyId == companyId && !c.IsDeleted, ct);
        if (item == null) return Result<string>.Failure("Producto de carga no encontrado.");

        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Producto eliminado correctamente.");
    }

    public async Task<Result<IReadOnlyList<ModifiedOrderRequiredEquipmentLegacyDto>>> ListModifiedOrderRequiredEquipmentLegacyAsync(
        int companyId,
        int shippingOrderId,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<ModifiedOrderRequiredEquipmentLegacyDto>>.Failure("Empresa requerida.");

        var rows = await _dbContext.ShippingOrderRequiredEquipments
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && e.ShippingOrderId == shippingOrderId && !e.IsDeleted)
            .OrderBy(e => e.Id)
            .Select(e => MapToRequiredEquipmentDto(e))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ModifiedOrderRequiredEquipmentLegacyDto>>.Success(rows);
    }

    public async Task<Result<ModifiedOrderRequiredEquipmentLegacyDto>> SaveModifiedOrderRequiredEquipmentLegacyAsync(
        int companyId,
        SaveModifiedOrderRequiredEquipmentLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<ModifiedOrderRequiredEquipmentLegacyDto>.Failure("Empresa requerida.");
        if (await IsOrderLockedInAssignmentsAsync(companyId, request.ShippingOrderId, ct))
        {
            return Result<ModifiedOrderRequiredEquipmentLegacyDto>.Failure(
                "El pedido ya cuenta con asignaciones generadas y no se puede modificar el equipo requerido.");
        }

        var orderExists = await _dbContext.CustomerShippingOrders
            .AnyAsync(o => o.Id == request.ShippingOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (!orderExists) return Result<ModifiedOrderRequiredEquipmentLegacyDto>.Failure("Orden de servicio no encontrada.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var entity = new ShippingOrderRequiredEquipment
        {
            CompanyId = companyId,
            ShippingOrderId = request.ShippingOrderId,
            EquipmentTypeCode = request.EquipmentTypeCode?.Trim() ?? string.Empty,
            EquipmentDescription = request.EquipmentDescription?.Trim() ?? string.Empty,
            Quantity = request.Quantity > 0 ? request.Quantity : 1,
            RequiresTemperatureControl = request.RequiresTemperatureControl,
            TemperatureMinCelsius = request.TemperatureMinCelsius,
            TemperatureMaxCelsius = request.TemperatureMaxCelsius,
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.ShippingOrderRequiredEquipments.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<ModifiedOrderRequiredEquipmentLegacyDto>.Success(MapToRequiredEquipmentDto(entity));
    }

    public async Task<Result<string>> DeleteModifiedOrderRequiredEquipmentLegacyAsync(
        int companyId,
        int shippingOrderId,
        int equipmentId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.");
        if (await IsOrderLockedInAssignmentsAsync(companyId, shippingOrderId, ct))
        {
            return Result<string>.Failure("El pedido ya cuenta con asignaciones generadas.");
        }

        var entity = await _dbContext.ShippingOrderRequiredEquipments
            .FirstOrDefaultAsync(e => e.Id == equipmentId && e.ShippingOrderId == shippingOrderId && e.CompanyId == companyId && !e.IsDeleted, ct);
        if (entity == null) return Result<string>.Failure("Equipo requerido no encontrado.");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Equipo requerido eliminado correctamente.");
    }

    public async Task<Result<IReadOnlyList<ModifiedOrderAttachmentLegacyDto>>> ListModifiedOrderAttachmentsLegacyAsync(
        int companyId,
        int shippingOrderId,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<ModifiedOrderAttachmentLegacyDto>>.Failure("Empresa requerida.");

        var rows = await _dbContext.ShippingOrderDocumentAttachments
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && d.ShippingOrderId == shippingOrderId && !d.IsDeleted)
            .OrderBy(d => d.Id)
            .Select(d => MapToAttachmentLegacyDto(d))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ModifiedOrderAttachmentLegacyDto>>.Success(rows);
    }

    public async Task<Result<ModifiedOrderAttachmentLegacyDto>> AddModifiedOrderAttachmentLegacyAsync(
        int companyId,
        AddModifiedOrderAttachmentLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<ModifiedOrderAttachmentLegacyDto>.Failure("Empresa requerida.");
        if (await IsOrderLockedInAssignmentsAsync(companyId, request.ShippingOrderId, ct))
        {
            return Result<ModifiedOrderAttachmentLegacyDto>.Failure(
                "El pedido ya cuenta con asignaciones generadas y no se permiten cambios en adjuntos.");
        }

        var orderExists = await _dbContext.CustomerShippingOrders
            .AnyAsync(o => o.Id == request.ShippingOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (!orderExists) return Result<ModifiedOrderAttachmentLegacyDto>.Failure("Orden de servicio no encontrada.");

        var doc = new ShippingOrderDocumentAttachment
        {
            CompanyId = companyId,
            ShippingOrderId = request.ShippingOrderId,
            DocumentCategory = string.IsNullOrWhiteSpace(request.DocumentCategory) ? "General" : request.DocumentCategory.Trim(),
            OriginalFileName = request.OriginalFileName?.Trim() ?? string.Empty,
            FileName = request.OriginalFileName?.Trim() ?? string.Empty,
            StoragePath = request.StoragePath?.Trim() ?? string.Empty,
            FileSizeBytes = request.FileSizeBytes,
            ContentType = string.IsNullOrWhiteSpace(request.ContentType) ? "application/pdf" : request.ContentType.Trim(),
            Description = request.Description?.Trim(),
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.ShippingOrderDocumentAttachments.Add(doc);
        await _dbContext.SaveChangesAsync(ct);
        return Result<ModifiedOrderAttachmentLegacyDto>.Success(MapToAttachmentLegacyDto(doc));
    }

    public async Task<Result<string>> DeleteModifiedOrderAttachmentLegacyAsync(
        int companyId,
        int shippingOrderId,
        int attachmentId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.");
        if (await IsOrderLockedInAssignmentsAsync(companyId, shippingOrderId, ct))
        {
            return Result<string>.Failure("El pedido ya cuenta con asignaciones generadas.");
        }

        var doc = await _dbContext.ShippingOrderDocumentAttachments
            .FirstOrDefaultAsync(d => d.Id == attachmentId && d.ShippingOrderId == shippingOrderId && d.CompanyId == companyId && !d.IsDeleted, ct);
        if (doc == null) return Result<string>.Failure("Archivo adjunto no encontrado.");

        doc.IsDeleted = true;
        doc.DeletedAtUtc = DateTime.UtcNow;
        doc.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Archivo adjunto eliminado correctamente.");
    }

    private static ModifiedOrderCargoProductLegacyDto MapToCargoProductDto(ShippingOrderCargoItem c) => new(
        c.Id, c.ShippingOrderId, c.ProductName, c.Quantity, c.UnitOfMeasure,
        c.WeightKg, c.DeclaredValue, c.SatProductServiceCode, c.SatUnitCode,
        c.IsHazardousMaterial, c.HazardousMaterialCode);

    private static ModifiedOrderRequiredEquipmentLegacyDto MapToRequiredEquipmentDto(ShippingOrderRequiredEquipment e) => new(
        e.Id, e.ShippingOrderId, e.EquipmentTypeCode, e.EquipmentDescription,
        e.Quantity, e.RequiresTemperatureControl, e.TemperatureMinCelsius, e.TemperatureMaxCelsius, e.Notes);

    private static ModifiedOrderAttachmentLegacyDto MapToAttachmentLegacyDto(ShippingOrderDocumentAttachment d) => new(
        d.Id, d.ShippingOrderId, d.DocumentCategory, d.OriginalFileName, d.StoragePath, d.Description, d.CreatedAtUtc);
}
