namespace Vortex.Application.Features.IndustrialFormulasWarehouse.Dtos;

public record IndustrialFormulaDto(
    int Id,
    string Folio,
    string Code,
    string Name,
    int OutputProductId,
    string OutputProductName,
    decimal Quantity,
    int MeasurementUnitId,
    string MeasurementUnitCode,
    decimal TotalAmount,
    decimal TotalWeightKg,
    decimal AverageCost,
    string Status,
    string StatusFormula,
    int CompanyId,
    DateTime CreatedAtUtc,
    string CreatedBy,
    List<IndustrialFormulaDetailDto> Details
);

public record IndustrialFormulaDetailDto(
    int Id,
    int FormulaId,
    int IngredientProductId,
    string IngredientCode,
    string IngredientName,
    decimal RequiredQuantity,
    decimal UnitPrice,
    decimal TotalPrice,
    int MeasurementUnitId,
    string MeasurementUnitCode,
    decimal ConversionFactor,
    decimal ScrapTolerancePercentage,
    string Status
);

public record CreateIndustrialFormulaRequest(
    string Code,
    string Name,
    int OutputProductId,
    string OutputProductName,
    decimal Quantity,
    int MeasurementUnitId,
    string MeasurementUnitCode,
    decimal TotalWeightKg,
    List<CreateIndustrialFormulaDetailItem> Details
);

public record CreateIndustrialFormulaDetailItem(
    int IngredientProductId,
    string IngredientCode,
    string IngredientName,
    decimal RequiredQuantity,
    decimal UnitPrice,
    int MeasurementUnitId,
    string MeasurementUnitCode,
    decimal ConversionFactor,
    decimal ScrapTolerancePercentage
);

public record UpdateIndustrialFormulaRequest(
    string Name,
    string Status,
    string StatusFormula,
    decimal TotalWeightKg
);

public record AddFormulaDetailRequest(
    int IngredientProductId,
    string IngredientCode,
    string IngredientName,
    decimal RequiredQuantity,
    decimal UnitPrice,
    int MeasurementUnitId,
    string MeasurementUnitCode,
    decimal ConversionFactor,
    decimal ScrapTolerancePercentage
);

public record ProductionBatchMixDto(
    int Id,
    int Folio,
    int FormulaId,
    string FormulaFolio,
    int TargetProductId,
    string TargetProductName,
    int WarehouseId,
    string WarehouseName,
    decimal ScheduledQuantity,
    decimal ConfirmedQuantity,
    int MeasurementUnitId,
    string MeasurementUnitName,
    DateTime PreparationDate,
    string Status,
    string PreparationStatus,
    int? ResponsibleUserId,
    string ResponsibleUserName,
    DateTime? FinalizedAtUtc,
    string? FinalizedBy,
    int CompanyId,
    DateTime CreatedAtUtc,
    List<ProductionBatchMixDetailDto> Details
);

public record ProductionBatchMixDetailDto(
    int Id,
    int MixId,
    int FormulaId,
    int IngredientProductId,
    string IngredientCode,
    string IngredientName,
    decimal PlannedQuantity,
    decimal FinalActualQuantity,
    decimal UnitPrice,
    decimal TotalPrice,
    int MeasurementUnitId,
    string MeasurementUnitName,
    string Status
);

public record CreateProductionBatchMixRequest(
    int FormulaId,
    int TargetProductId,
    string TargetProductName,
    int WarehouseId,
    string WarehouseName,
    decimal ScheduledQuantity,
    int MeasurementUnitId,
    string MeasurementUnitName,
    DateTime PreparationDate,
    int? ResponsibleUserId,
    string ResponsibleUserName
);

public record ConfirmMixPreparationRequest(
    decimal ConfirmedQuantity,
    string? Comments,
    string? SupervisorAuthorizationCode
);

public record ProductKitMasterDto(
    int Id,
    string KitCode,
    string Name,
    string Description,
    decimal EstimatedTotalCost,
    string Status,
    int CompanyId,
    DateTime CreatedAtUtc,
    List<ProductKitItemDto> Items
);

public record ProductKitItemDto(
    int Id,
    int KitId,
    int ProductId,
    string ProductCode,
    string ProductName,
    decimal Quantity,
    int MeasurementUnitId,
    string MeasurementUnitCode,
    decimal UnitCost,
    bool IsRequired,
    string Status
);

public record CreateProductKitMasterRequest(
    string KitCode,
    string Name,
    string Description,
    List<CreateProductKitItemRequest> Items
);

public record CreateProductKitItemRequest(
    int ProductId,
    string ProductCode,
    string ProductName,
    decimal Quantity,
    int MeasurementUnitId,
    string MeasurementUnitCode,
    decimal UnitCost,
    bool IsRequired
);

public record AddKitItemRequest(
    int ProductId,
    string ProductCode,
    string ProductName,
    decimal Quantity,
    int MeasurementUnitId,
    string MeasurementUnitCode,
    decimal UnitCost,
    bool IsRequired
);

public record WarrantyCardCgiDto(
    int Id,
    string CardNumber,
    DateTime ActivationDate,
    DateTime? ExpirationDate,
    int? AssociatedProductId,
    string AssociatedProductCode,
    string AssociatedProductName,
    string SupplierOrVendor,
    string Comments,
    string Status,
    int CompanyId,
    DateTime CreatedAtUtc
);

public record CreateWarrantyCardCgiRequest(
    string CardNumber,
    DateTime ActivationDate,
    int? AssociatedProductId,
    string AssociatedProductCode,
    string AssociatedProductName,
    string SupplierOrVendor,
    string Comments
);

public record UpdateWarrantyCardCgiStatusRequest(
    string Status,
    string? Comments
);

public record LabelThermalTemplateDto(
    int Id,
    string TemplateName,
    string LabelType,
    decimal WidthMm,
    decimal HeightMm,
    bool IsDefault,
    string Status,
    int CompanyId,
    DateTime CreatedAtUtc,
    List<LabelThermalFieldDto> Fields
);

public record LabelThermalFieldDto(
    int Id,
    int TemplateId,
    string FieldName,
    string DatabaseFieldMapping,
    decimal PositionLeft,
    decimal PositionTop,
    decimal Width,
    decimal Height,
    string TextAlignment,
    decimal FontSize,
    decimal LineSpacing,
    string MeasurementUnit,
    bool IsVisible,
    string Status
);

public record CreateLabelThermalTemplateRequest(
    string TemplateName,
    string LabelType,
    decimal WidthMm,
    decimal HeightMm,
    bool IsDefault,
    List<CreateLabelThermalFieldRequest> Fields
);

public record CreateLabelThermalFieldRequest(
    string FieldName,
    string DatabaseFieldMapping,
    decimal PositionLeft,
    decimal PositionTop,
    decimal Width,
    decimal Height,
    string TextAlignment,
    decimal FontSize,
    decimal LineSpacing,
    string MeasurementUnit,
    bool IsVisible
);

public record AddLabelThermalFieldRequest(
    string FieldName,
    string DatabaseFieldMapping,
    decimal PositionLeft,
    decimal PositionTop,
    decimal Width,
    decimal Height,
    string TextAlignment,
    decimal FontSize,
    decimal LineSpacing,
    string MeasurementUnit,
    bool IsVisible
);

public record WarehouseReorderReplenishmentDto(
    int Id,
    int WarehouseId,
    string WarehouseName,
    int ProductId,
    string ProductCode,
    string ProductName,
    decimal CurrentStock,
    decimal InTransitStock,
    decimal MinimumStock,
    decimal MaximumStock,
    decimal ReorderPoint,
    decimal RecommendedReplenishmentQty,
    string AisleLocation,
    string RackLocation,
    string ShelfLocation,
    string BinLocation,
    string Status,
    bool AutoRequisitionGenerated,
    string? RequisitionFolio,
    int CompanyId,
    DateTime CreatedAtUtc
);

public record UpdateReorderParametersRequest(
    decimal MinimumStock,
    decimal MaximumStock,
    decimal ReorderPoint,
    string AisleLocation,
    string RackLocation,
    string ShelfLocation,
    string BinLocation
);

public record GenerateReorderRequisitionsRequest(
    int WarehouseId,
    List<int>? ProductIds
);

public record GenerateReorderRequisitionsResultDto(
    int RequisitionsCreated,
    string GeneratedRequisitionFolio,
    int TotalProductsReplenished,
    decimal TotalQuantityRequested
);

public record IndustrialFormulasWarehouseKpisDto(
    int ActiveFormulasCount,
    int PendingProductionMixBatches,
    int ActiveAssemblyKitsCount,
    int CriticalReorderItemsCount,
    int ActiveCgiWarrantyCardsCount
);


public record SaveLegacyWarrantyCardCgiRequest(
    int Id,
    string CardNumber,
    DateTime? ActivationDate,
    string? ActivationDateText,
    string? Comments,
    string? SupplierOrVendor,
    int? AssociatedProductId,
    string? AssociatedProductCode,
    string? AssociatedProductName
);

public record LegacyWarrantyCardCgiResultDto(
    int Id,
    int CompanyId,
    string CardNumber,
    DateTime ActivationDate,
    DateTime? ExpirationDate,
    string Comments,
    string Status,
    string Message
);
