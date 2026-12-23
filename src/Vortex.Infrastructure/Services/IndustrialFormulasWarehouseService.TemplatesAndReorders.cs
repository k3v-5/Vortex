using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.IndustrialFormulasWarehouse.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class IndustrialFormulasWarehouseService
{
    #region Thermal Label Templates

    public async Task<IReadOnlyList<LabelThermalTemplateDto>> GetLabelTemplatesAsync(int companyId, string? search = null, CancellationToken ct = default)
    {
        var query = _dbContext.LabelThermalTemplates
            .Include(t => t.Fields)
            .Where(t => t.CompanyId == companyId && !t.IsDeleted)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(t => t.TemplateName.ToLower().Contains(s) || t.LabelType.ToLower().Contains(s));
        }

        var list = await query.OrderBy(t => t.TemplateName).ToListAsync(ct);
        return list.Select(MapToTemplateDto).ToList();
    }

    public async Task<LabelThermalTemplateDto?> GetLabelTemplateByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _dbContext.LabelThermalTemplates
            .Include(t => t.Fields)
            .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted, ct);

        return entity is null ? null : MapToTemplateDto(entity);
    }

    public async Task<LabelThermalTemplateDto> CreateLabelTemplateAsync(int companyId, CreateLabelThermalTemplateRequest request, string createdBy, CancellationToken ct = default)
    {
        var template = new LabelThermalTemplate
        {
            TemplateName = request.TemplateName.Trim(),
            LabelType = request.LabelType.Trim().ToUpperInvariant(),
            WidthMm = request.WidthMm,
            HeightMm = request.HeightMm,
            IsDefault = request.IsDefault,
            Status = "ACTIVO",
            CompanyId = companyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        foreach (var f in request.Fields)
        {
            template.Fields.Add(new LabelThermalField
            {
                FieldName = f.FieldName.Trim(),
                DatabaseFieldMapping = f.DatabaseFieldMapping.Trim(),
                PositionLeft = f.PositionLeft,
                PositionTop = f.PositionTop,
                Width = f.Width,
                Height = f.Height,
                TextAlignment = f.TextAlignment.Trim().ToUpperInvariant(),
                FontSize = f.FontSize,
                LineSpacing = f.LineSpacing,
                MeasurementUnit = f.MeasurementUnit.Trim().ToUpperInvariant(),
                IsVisible = f.IsVisible,
                Status = "ACTIVO",
                CompanyId = companyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = createdBy
            });
        }

        _dbContext.LabelThermalTemplates.Add(template);
        await _dbContext.SaveChangesAsync(ct);

        return MapToTemplateDto(template);
    }

    public async Task<LabelThermalFieldDto> AddLabelFieldAsync(int templateId, AddLabelThermalFieldRequest request, string createdBy, CancellationToken ct = default)
    {
        var template = await _dbContext.LabelThermalTemplates.FirstOrDefaultAsync(t => t.Id == templateId && !t.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Plantilla con ID {templateId} no existe.");

        var field = new LabelThermalField
        {
            TemplateId = templateId,
            FieldName = request.FieldName.Trim(),
            DatabaseFieldMapping = request.DatabaseFieldMapping.Trim(),
            PositionLeft = request.PositionLeft,
            PositionTop = request.PositionTop,
            Width = request.Width,
            Height = request.Height,
            TextAlignment = request.TextAlignment.Trim().ToUpperInvariant(),
            FontSize = request.FontSize,
            LineSpacing = request.LineSpacing,
            MeasurementUnit = request.MeasurementUnit.Trim().ToUpperInvariant(),
            IsVisible = request.IsVisible,
            Status = "ACTIVO",
            CompanyId = template.CompanyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        _dbContext.LabelThermalFields.Add(field);
        await _dbContext.SaveChangesAsync(ct);

        return MapToFieldDto(field);
    }

    public async Task<bool> RemoveLabelFieldAsync(int templateId, int fieldId, CancellationToken ct = default)
    {
        var field = await _dbContext.LabelThermalFields.FirstOrDefaultAsync(f => f.Id == fieldId && f.TemplateId == templateId, ct);
        if (field is null) return false;

        _dbContext.LabelThermalFields.Remove(field);
        await _dbContext.SaveChangesAsync(ct);
        return true;
    }

    #endregion

    #region Reorder and Replenishment

    public async Task<IReadOnlyList<WarehouseReorderReplenishmentDto>> GetReorderReplenishmentsAsync(int companyId, int? warehouseId = null, string? status = null, CancellationToken ct = default)
    {
        var query = _dbContext.WarehouseReorderReplenishments
            .Where(r => r.CompanyId == companyId && !r.IsDeleted)
            .AsNoTracking();

        if (warehouseId.HasValue && warehouseId.Value > 0)
        {
            query = query.Where(r => r.WarehouseId == warehouseId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(r => r.Status == status);
        }

        var list = await query.OrderBy(r => r.Status).ThenBy(r => r.ProductName).ToListAsync(ct);
        return list.Select(MapToReorderDto).ToList();
    }

    public async Task<WarehouseReorderReplenishmentDto> UpdateReorderParametersAsync(int id, UpdateReorderParametersRequest request, string updatedBy, CancellationToken ct = default)
    {
        var item = await _dbContext.WarehouseReorderReplenishments.FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Registro de reorden con ID {id} no encontrado.");

        var policy = _tenantPolicyProvider.GetPolicy<IIndustrialFormulasWarehousePolicy>(item.CompanyId);

        item.MinimumStock = request.MinimumStock;
        item.MaximumStock = request.MaximumStock;
        item.ReorderPoint = request.ReorderPoint;
        item.AisleLocation = request.AisleLocation.Trim();
        item.RackLocation = request.RackLocation.Trim();
        item.ShelfLocation = request.ShelfLocation.Trim();
        item.BinLocation = request.BinLocation.Trim();
        item.UpdatedAtUtc = DateTime.UtcNow;
        item.UpdatedBy = updatedBy;

        var available = item.CurrentStock + item.InTransitStock;
        item.RecommendedReplenishmentQty = policy.CalculateReplenishmentOrderQuantity(
            item.CurrentStock, item.InTransitStock, item.MinimumStock, item.MaximumStock, item.ReorderPoint);

        if (item.CurrentStock <= item.MinimumStock)
        {
            item.Status = "CRITICO_DESABASTO";
        }
        else if (available <= item.ReorderPoint)
        {
            item.Status = "PUNTO_REORDEN";
        }
        else
        {
            item.Status = "OPTIMO";
        }

        await _dbContext.SaveChangesAsync(ct);
        return MapToReorderDto(item);
    }

    public async Task<GenerateReorderRequisitionsResultDto> GenerateReorderRequisitionsAsync(int companyId, GenerateReorderRequisitionsRequest request, string createdBy, CancellationToken ct = default)
    {
        var query = _dbContext.WarehouseReorderReplenishments
            .Where(r => r.CompanyId == companyId && r.WarehouseId == request.WarehouseId && !r.IsDeleted);

        if (request.ProductIds is not null && request.ProductIds.Count > 0)
        {
            query = query.Where(r => request.ProductIds.Contains(r.ProductId));
        }
        else
        {
            query = query.Where(r => r.Status == "PUNTO_REORDEN" || r.Status == "CRITICO_DESABASTO");
        }

        var items = await query.ToListAsync(ct);
        if (items.Count == 0)
        {
            return new GenerateReorderRequisitionsResultDto(
                RequisitionsCreated: 0,
                GeneratedRequisitionFolio: "NINGUNA",
                TotalProductsReplenished: 0,
                TotalQuantityRequested: 0m
            );
        }

        var now = DateTime.UtcNow;
        var reqFolio = $"REQ-REORD-{now:yyyyMMddHHmmss}";
        var totalQty = 0m;

        foreach (var item in items)
        {
            var qtyToOrder = item.RecommendedReplenishmentQty > 0 ? item.RecommendedReplenishmentQty : (item.MaximumStock - item.CurrentStock);
            if (qtyToOrder < 0) qtyToOrder = 0;

            item.AutoRequisitionGenerated = true;
            item.RequisitionFolio = reqFolio;
            item.InTransitStock += qtyToOrder;
            item.Status = "EN_REQUISICION";
            item.UpdatedAtUtc = now;
            item.UpdatedBy = createdBy;

            totalQty += qtyToOrder;
        }

        await _dbContext.SaveChangesAsync(ct);

        return new GenerateReorderRequisitionsResultDto(
            RequisitionsCreated: 1,
            GeneratedRequisitionFolio: reqFolio,
            TotalProductsReplenished: items.Count,
            TotalQuantityRequested: totalQty
        );
    }

    #endregion
}
