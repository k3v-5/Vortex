using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class IncomeStatementTitleNode : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ConfigurationId { get; set; }
    public string TitleName { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public int? MajorCategoryId { get; set; }
    public bool IncludeRelatedTitles { get; set; }

    public IncomeStatementLayoutConfiguration? Configuration { get; set; }
    public ICollection<IncomeStatementSubtitleNode> Subtitles { get; set; } = new List<IncomeStatementSubtitleNode>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class IncomeStatementSubtitleNode : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TitleNodeId { get; set; }
    public string SubtitleName { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public int SignMultiplier { get; set; } = 1;

    public IncomeStatementTitleNode? TitleNode { get; set; }
    public ICollection<IncomeStatementAccountNode> Accounts { get; set; } = new List<IncomeStatementAccountNode>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class IncomeStatementAccountNode : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SubtitleNodeId { get; set; }
    public int AccountId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public int SignMultiplier { get; set; } = 1;

    public IncomeStatementSubtitleNode? SubtitleNode { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class IncomeStatementRelatedTitleLink : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TitleNodeId { get; set; }
    public int RelatedTitleNodeId { get; set; }
    public string OperatorSymbol { get; set; } = "+";

    public IncomeStatementTitleNode? TitleNode { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PreventiveMonitoringDateKmRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int? VehicleId { get; set; }
    public int? PlanId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public int LastMaintenanceKms { get; set; }
    public DateTime LastMaintenanceDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ProductMasterLegacyRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int FamilyId { get; set; }
    public int SubFamilyId { get; set; }
    public int BrandId { get; set; }
    public int? TireTypeId { get; set; }
    public string UnitOfMeasure { get; set; } = "PZA";
    public string CurrencyCode { get; set; } = "MXN";
    public decimal UnitPrice { get; set; }
    public bool IsAuthorized { get; set; }
    public string? AuthorizerName { get; set; }
    public bool ControlBySerialNumber { get; set; }
    public bool IsActive { get; set; } = true;
    public decimal UsefulLifeValue { get; set; }
    public string? ImageExtension { get; set; }
    public string? DocumentExtension { get; set; }
    public string? Specifications { get; set; }

    public ICollection<ProductWarehouseAssignmentRecord> WarehouseAssignments { get; set; } = new List<ProductWarehouseAssignmentRecord>();
    public ICollection<ProductBarcodeRecord> Barcodes { get; set; } = new List<ProductBarcodeRecord>();
    public ICollection<ProductTaxAssignmentRecord> TaxAssignments { get; set; } = new List<ProductTaxAssignmentRecord>();
    public ICollection<ProductSerialRecord> SerialRecords { get; set; } = new List<ProductSerialRecord>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ProductWarehouseAssignmentRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ProductId { get; set; }
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public decimal CurrentStock { get; set; }
    public decimal MinimumStock { get; set; }
    public decimal MaximumStock { get; set; }
    public string LocationBin { get; set; } = string.Empty;

    public ProductMasterLegacyRecord? Product { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ProductBarcodeRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ProductId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }

    public ProductMasterLegacyRecord? Product { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ProductTaxAssignmentRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ProductId { get; set; }
    public string TaxType { get; set; } = "IVA";
    public int TaxCatalogId { get; set; }
    public decimal TaxRate { get; set; }
    public string TaxName { get; set; } = string.Empty;

    public ProductMasterLegacyRecord? Product { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ProductSerialRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ProductId { get; set; }
    public int WarehouseId { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public bool IsTemporary { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public ProductMasterLegacyRecord? Product { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CargoProductProfile : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BaseProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string SatProductKey { get; set; } = string.Empty;
    public string SatProductDescription { get; set; } = string.Empty;
    public string SatUnitKey { get; set; } = string.Empty;
    public string SatUnitDescription { get; set; } = string.Empty;
    public decimal UnitWeightKg { get; set; }
    public decimal UnitValue { get; set; }
    public string CurrencyCode { get; set; } = "MXN";
    public bool IsHazardousMaterial { get; set; }
    public string? SatHazmatKey { get; set; }
    public string? PackagingKey { get; set; }
    public decimal Density { get; set; }
    public string? FraccionArancelaria { get; set; }
    public string? ForeignTradeUuid { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<CargoProductTariffFraction> TariffFractions { get; set; } = new List<CargoProductTariffFraction>();
    public ICollection<CargoProductPedimento> Pedimentos { get; set; } = new List<CargoProductPedimento>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CargoProductTariffFraction : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CargoProductProfileId { get; set; }
    public string TariffFractionCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public CargoProductProfile? CargoProductProfile { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CargoProductPedimento : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CargoProductProfileId { get; set; }
    public string PedimentoNumber { get; set; } = string.Empty;
    public DateTime? CustomsDateUtc { get; set; }

    public CargoProductProfile? CargoProductProfile { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
