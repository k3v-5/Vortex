using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.IndustrialFormulasWarehouse.Dtos;
using Vortex.Application.Features.IndustrialFormulasWarehouse.Services;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Application.Tenancy;

namespace Vortex.Infrastructure.Services;

public partial class IndustrialFormulasWarehouseService : IIndustrialFormulasWarehouseService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;

    public IndustrialFormulasWarehouseService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider)
    {
        _dbContext = dbContext;
        _tenantPolicyProvider = tenantPolicyProvider;
    }

    public async Task<IndustrialFormulasWarehouseKpisDto> GetKpisAsync(int companyId, CancellationToken ct = default)
    {
        var activeFormulas = await _dbContext.IndustrialFormulas
            .CountAsync(f => f.CompanyId == companyId && f.Status == "ACTIVA" && !f.IsDeleted, ct);

        var pendingMixes = await _dbContext.ProductionBatchMixes
            .CountAsync(m => m.CompanyId == companyId && (m.Status == "PROGRAMADA" || m.Status == "EN_PROCESO") && !m.IsDeleted, ct);

        var activeKits = await _dbContext.ProductKitMasters
            .CountAsync(k => k.CompanyId == companyId && k.Status == "ACTIVO" && !k.IsDeleted, ct);

        var criticalReorders = await _dbContext.WarehouseReorderReplenishments
            .CountAsync(r => r.CompanyId == companyId && (r.Status == "PUNTO_REORDEN" || r.Status == "CRITICO_DESABASTO") && !r.IsDeleted, ct);

        var activeCgis = await _dbContext.WarrantyCardsCgi
            .CountAsync(c => c.CompanyId == companyId && c.Status == "ACTIVA" && !c.IsDeleted, ct);

        return new IndustrialFormulasWarehouseKpisDto(
            ActiveFormulasCount: activeFormulas,
            PendingProductionMixBatches: pendingMixes,
            ActiveAssemblyKitsCount: activeKits,
            CriticalReorderItemsCount: criticalReorders,
            ActiveCgiWarrantyCardsCount: activeCgis
        );
    }

    #region Mapping Helpers

    private static IndustrialFormulaDto MapToFormulaDto(IndustrialFormula f) => new(
        f.Id, f.Folio, f.Code, f.Name, f.OutputProductId, f.OutputProductName, f.Quantity,
        f.MeasurementUnitId, f.MeasurementUnitCode, f.TotalAmount, f.TotalWeightKg, f.AverageCost,
        f.Status, f.StatusFormula, f.CompanyId, f.CreatedAtUtc, f.CreatedBy,
        f.Details?.Select(MapToFormulaDetailDto).ToList() ?? new()
    );

    private static IndustrialFormulaDetailDto MapToFormulaDetailDto(IndustrialFormulaDetail d) => new(
        d.Id, d.FormulaId, d.IngredientProductId, d.IngredientCode, d.IngredientName,
        d.RequiredQuantity, d.UnitPrice, d.TotalPrice, d.MeasurementUnitId, d.MeasurementUnitCode,
        d.ConversionFactor, d.ScrapTolerancePercentage, d.Status
    );

    private static ProductionBatchMixDto MapToBatchMixDto(ProductionBatchMix m) => new(
        m.Id, m.Folio, m.FormulaId, m.FormulaFolio, m.TargetProductId, m.TargetProductName,
        m.WarehouseId, m.WarehouseName, m.ScheduledQuantity, m.ConfirmedQuantity,
        m.MeasurementUnitId, m.MeasurementUnitName, m.PreparationDate, m.Status,
        m.PreparationStatus, m.ResponsibleUserId, m.ResponsibleUserName,
        m.FinalizedAtUtc, m.FinalizedBy, m.CompanyId, m.CreatedAtUtc,
        m.Details?.Select(MapToBatchMixDetailDto).ToList() ?? new()
    );

    private static ProductionBatchMixDetailDto MapToBatchMixDetailDto(ProductionBatchMixDetail d) => new(
        d.Id, d.MixId, d.FormulaId, d.IngredientProductId, d.IngredientCode, d.IngredientName,
        d.PlannedQuantity, d.FinalActualQuantity, d.UnitPrice, d.TotalPrice,
        d.MeasurementUnitId, d.MeasurementUnitName, d.Status
    );

    private static ProductKitMasterDto MapToKitDto(ProductKitMaster k) => new(
        k.Id, k.KitCode, k.Name, k.Description, k.EstimatedTotalCost, k.Status,
        k.CompanyId, k.CreatedAtUtc,
        k.Items?.Select(MapToKitItemDto).ToList() ?? new()
    );

    private static ProductKitItemDto MapToKitItemDto(ProductKitItem i) => new(
        i.Id, i.KitId, i.ProductId, i.ProductCode, i.ProductName, i.Quantity,
        i.MeasurementUnitId, i.MeasurementUnitCode, i.UnitCost, i.IsRequired, i.Status
    );

    private static WarrantyCardCgiDto MapToCgiDto(WarrantyCardCgi c) => new(
        c.Id, c.CardNumber, c.ActivationDate, c.ExpirationDate, c.AssociatedProductId,
        c.AssociatedProductCode, c.AssociatedProductName, c.SupplierOrVendor, c.Comments,
        c.Status, c.CompanyId, c.CreatedAtUtc
    );

    private static LabelThermalTemplateDto MapToTemplateDto(LabelThermalTemplate t) => new(
        t.Id, t.TemplateName, t.LabelType, t.WidthMm, t.HeightMm, t.IsDefault, t.Status,
        t.CompanyId, t.CreatedAtUtc,
        t.Fields?.Select(MapToFieldDto).ToList() ?? new()
    );

    private static LabelThermalFieldDto MapToFieldDto(LabelThermalField f) => new(
        f.Id, f.TemplateId, f.FieldName, f.DatabaseFieldMapping, f.PositionLeft, f.PositionTop,
        f.Width, f.Height, f.TextAlignment, f.FontSize, f.LineSpacing, f.MeasurementUnit,
        f.IsVisible, f.Status
    );

    private static WarehouseReorderReplenishmentDto MapToReorderDto(WarehouseReorderReplenishment r) => new(
        r.Id, r.WarehouseId, r.WarehouseName, r.ProductId, r.ProductCode, r.ProductName,
        r.CurrentStock, r.InTransitStock, r.MinimumStock, r.MaximumStock, r.ReorderPoint,
        r.RecommendedReplenishmentQty, r.AisleLocation, r.RackLocation, r.ShelfLocation,
        r.BinLocation, r.Status, r.AutoRequisitionGenerated, r.RequisitionFolio,
        r.CompanyId, r.CreatedAtUtc
    );

    #endregion
}
