namespace Vortex.Domain.Entities;

public class IndustrialFormula
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int OutputProductId { get; set; }
    public string OutputProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public int MeasurementUnitId { get; set; }
    public string MeasurementUnitCode { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal TotalWeightKg { get; set; }
    public decimal AverageCost { get; set; }
    public string Status { get; set; } = "ACTIVA"; 
    public string StatusFormula { get; set; } = "VIGENTE";
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public List<IndustrialFormulaDetail> Details { get; set; } = new();
}

public class IndustrialFormulaDetail
{
    public int Id { get; set; }
    public int FormulaId { get; set; }
    public int IngredientProductId { get; set; }
    public string IngredientCode { get; set; } = string.Empty;
    public string IngredientName { get; set; } = string.Empty;
    public decimal RequiredQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public int MeasurementUnitId { get; set; }
    public string MeasurementUnitCode { get; set; } = string.Empty;
    public decimal ConversionFactor { get; set; } = 1.0m;
    public decimal ScrapTolerancePercentage { get; set; } = 0.0m;
    public string Status { get; set; } = "ACTIVO";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public IndustrialFormula? Formula { get; set; }
}

public class ProductionBatchMix
{
    public int Id { get; set; }
    public int Folio { get; set; }
    public int FormulaId { get; set; }
    public string FormulaFolio { get; set; } = string.Empty;
    public int TargetProductId { get; set; }
    public string TargetProductName { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public decimal ScheduledQuantity { get; set; }
    public decimal ConfirmedQuantity { get; set; }
    public int MeasurementUnitId { get; set; }
    public string MeasurementUnitName { get; set; } = string.Empty;
    public DateTime PreparationDate { get; set; }
    public string Status { get; set; } = "PROGRAMADA"; 
    public string PreparationStatus { get; set; } = "PENDIENTE";
    public int? ResponsibleUserId { get; set; }
    public string ResponsibleUserName { get; set; } = string.Empty;
    public DateTime? FinalizedAtUtc { get; set; }
    public string? FinalizedBy { get; set; }
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public List<ProductionBatchMixDetail> Details { get; set; } = new();
}

public class ProductionBatchMixDetail
{
    public int Id { get; set; }
    public int MixId { get; set; }
    public int FormulaId { get; set; }
    public int IngredientProductId { get; set; }
    public string IngredientCode { get; set; } = string.Empty;
    public string IngredientName { get; set; } = string.Empty;
    public decimal PlannedQuantity { get; set; }
    public decimal FinalActualQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public int MeasurementUnitId { get; set; }
    public string MeasurementUnitName { get; set; } = string.Empty;
    public string Status { get; set; } = "CONSUMIDO";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public ProductionBatchMix? Mix { get; set; }
}

public class ProductKitMaster
{
    public int Id { get; set; }
    public string KitCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal EstimatedTotalCost { get; set; }
    public string Status { get; set; } = "ACTIVO"; 
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public List<ProductKitItem> Items { get; set; } = new();
}

public class ProductKitItem
{
    public int Id { get; set; }
    public int KitId { get; set; }
    public int ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public int MeasurementUnitId { get; set; }
    public string MeasurementUnitCode { get; set; } = string.Empty;
    public decimal UnitCost { get; set; }
    public bool IsRequired { get; set; } = true;
    public string Status { get; set; } = "ACTIVO";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;

    public ProductKitMaster? Kit { get; set; }
}

public class WarrantyCardCgi
{
    public int Id { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public DateTime ActivationDate { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public int? AssociatedProductId { get; set; }
    public string AssociatedProductCode { get; set; } = string.Empty;
    public string AssociatedProductName { get; set; } = string.Empty;
    public string SupplierOrVendor { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVA"; 
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class LabelThermalTemplate
{
    public int Id { get; set; }
    public string TemplateName { get; set; } = string.Empty;
    public string LabelType { get; set; } = "ZPL"; 
    public decimal WidthMm { get; set; } = 101.6m; 
    public decimal HeightMm { get; set; } = 152.4m; 
    public bool IsDefault { get; set; }
    public string Status { get; set; } = "ACTIVO";
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public List<LabelThermalField> Fields { get; set; } = new();
}

public class LabelThermalField
{
    public int Id { get; set; }
    public int TemplateId { get; set; }
    public string FieldName { get; set; } = string.Empty;
    public string DatabaseFieldMapping { get; set; } = string.Empty;
    public decimal PositionLeft { get; set; }
    public decimal PositionTop { get; set; }
    public decimal Width { get; set; }
    public decimal Height { get; set; }
    public string TextAlignment { get; set; } = "LEFT"; 
    public decimal FontSize { get; set; } = 12.0m;
    public decimal LineSpacing { get; set; } = 1.0m;
    public string MeasurementUnit { get; set; } = "MM";
    public bool IsVisible { get; set; } = true;
    public string Status { get; set; } = "ACTIVO";
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;

    public LabelThermalTemplate? Template { get; set; }
}

public class WarehouseReorderReplenishment
{
    public int Id { get; set; }
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal CurrentStock { get; set; }
    public decimal InTransitStock { get; set; }
    public decimal MinimumStock { get; set; }
    public decimal MaximumStock { get; set; }
    public decimal ReorderPoint { get; set; }
    public decimal RecommendedReplenishmentQty { get; set; }
    public string AisleLocation { get; set; } = string.Empty;
    public string RackLocation { get; set; } = string.Empty;
    public string ShelfLocation { get; set; } = string.Empty;
    public string BinLocation { get; set; } = string.Empty;
    public string Status { get; set; } = "OPTIMO"; 
    public bool AutoRequisitionGenerated { get; set; }
    public string? RequisitionFolio { get; set; }
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
