using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("ForeignTradeCustomsDeclarations", Schema = "CrossBorderAndForeignTrade")]
public class ForeignTradeCustomsDeclaration : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(20)]
    public string DeclarationNumber { get; set; } = string.Empty; 

    [Required]
    [MaxLength(10)]
    public string CustomsOfficeCode { get; set; } = string.Empty; 

    [Required]
    [MaxLength(10)]
    public string CustomsBrokerPatent { get; set; } = string.Empty; 

    [Required]
    [MaxLength(20)]
    public string OperationType { get; set; } = "IMPORT"; 

    [Required]
    [MaxLength(10)]
    public string CustomsRegimeCode { get; set; } = "A1"; 

    public DateTime ValidationDateUtc { get; set; } = DateTime.UtcNow;

    public DateTime? PaymentDateUtc { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal ExchangeRate { get; set; } = 1.0m;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalCustomsValueMxn { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalUsdValue { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalDutiableValueMxn { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalVatMxn { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "VALIDATED"; 

    [MaxLength(50)]
    public string RectificationDeclarationNumber { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Remarks { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("CrossBorderTariffClassificationItems", Schema = "CrossBorderAndForeignTrade")]
public class CrossBorderTariffClassificationItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(15)]
    public string TariffFractionCode { get; set; } = string.Empty; 

    [MaxLength(5)]
    public string NicoCode { get; set; } = "00"; 

    [Required]
    [MaxLength(20)]
    public string SatProductServiceCode { get; set; } = string.Empty; 

    [Required]
    [MaxLength(10)]
    public string SatUnitCode { get; set; } = "E48"; 

    [Required]
    [MaxLength(300)]
    public string CommercialDescription { get; set; } = string.Empty;

    [Column(TypeName = "decimal(8, 4)")]
    public decimal ImportDutyPercent { get; set; }

    [Column(TypeName = "decimal(8, 4)")]
    public decimal ExportDutyPercent { get; set; }

    public bool IsRegulated { get; set; }

    public DateTime EffectiveFromDate { get; set; } = DateTime.UtcNow;

    public DateTime? EffectiveToDate { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVE"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("ForeignTradeCommercialInvoices", Schema = "CrossBorderAndForeignTrade")]
public class ForeignTradeCommercialInvoice : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string InvoiceFolio { get; set; } = string.Empty;

    [MaxLength(50)]
    public string FiscalUuid { get; set; } = string.Empty;

    public DateTime InvoiceDateUtc { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(50)]
    public string CustomerTaxId { get; set; } = string.Empty; 

    [Required]
    [MaxLength(200)]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string OperationType { get; set; } = "FLETE_INTERNACIONAL"; 

    [Required]
    [MaxLength(10)]
    public string IncotermCode { get; set; } = "FCA"; 

    public int Subdivision { get; set; }

    public bool CertificateOfOrigin { get; set; }

    [MaxLength(50)]
    public string CertificateOfOriginNumber { get; set; } = string.Empty;

    [MaxLength(50)]
    public string ReliableExporterNumber { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18, 4)")]
    public decimal ExchangeRate { get; set; } = 1.0m;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalAmountUsd { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalAmountMxn { get; set; }

    [MaxLength(30)]
    public string SatStampStatus { get; set; } = "TIMBRADO_OK"; 

    [MaxLength(500)]
    public string XmlSatPath { get; set; } = string.Empty;

    [MaxLength(500)]
    public string PdfInvoicePath { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("CrossBorderCarrierInterchanges", Schema = "CrossBorderAndForeignTrade")]
public class CrossBorderCarrierInterchange : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string InterchangeFolio { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string EquipmentNumber { get; set; } = string.Empty; 

    [Required]
    [MaxLength(30)]
    public string EquipmentType { get; set; } = "DRY_VAN_53"; 

    [Required]
    [MaxLength(100)]
    public string EquipmentOwnerCarrier { get; set; } = string.Empty;

    [MaxLength(30)]
    public string UsCarrierDot { get; set; } = string.Empty;

    [MaxLength(30)]
    public string UsCarrierMc { get; set; } = string.Empty;

    [MaxLength(10)]
    public string UsCarrierScac { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string InterchangeType { get; set; } = "OUTBOUND_MEXICO"; 

    [Required]
    [MaxLength(100)]
    public string BridgePortOfEntry { get; set; } = "WORLD_TRADE_BRIDGE"; 

    public DateTime InspectionDateTimeUtc { get; set; } = DateTime.UtcNow;

    public bool CtpatInspectionPassed { get; set; } = true;

    public int DamageCount { get; set; }

    [MaxLength(1000)]
    public string DamageDescription { get; set; } = string.Empty;

    [MaxLength(50)]
    public string SecuritySeal1 { get; set; } = string.Empty;

    [MaxLength(50)]
    public string SecuritySeal2 { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Status { get; set; } = "COMPLETED"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("CustomsBrokerAgencyRecords", Schema = "CrossBorderAndForeignTrade")]
public class CustomsBrokerAgencyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(30)]
    public string AgencyCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string AgencyTradeName { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string LegalName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string TaxId { get; set; } = string.Empty; 

    [Required]
    [MaxLength(20)]
    public string PatentNumber { get; set; } = string.Empty; 

    [Required]
    [MaxLength(150)]
    public string PrincipalBrokerName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string BorderCrossingPort { get; set; } = "NUEVO_LAREDO";

    [MaxLength(150)]
    public string ContactEmail { get; set; } = string.Empty;

    [MaxLength(50)]
    public string ContactPhone { get; set; } = string.Empty;

    public int CreditDays { get; set; } = 30;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal CreditLimitUsd { get; set; } = 50000m;

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVE"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("CrossBorderReceivableAccounts", Schema = "CrossBorderAndForeignTrade")]
public class CrossBorderReceivableAccount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    public int InvoiceId { get; set; }

    [Required]
    [MaxLength(50)]
    public string InvoiceFolio { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string CustomerTaxId { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string CustomerName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal OriginalAmountUsd { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal BalanceDueUsd { get; set; }

    public DateTime DueDateUtc { get; set; } = DateTime.UtcNow.AddDays(30);

    public int CreditDays { get; set; } = 30;

    [MaxLength(30)]
    public string Status { get; set; } = "PENDING"; 

    public DateTime? LastPaymentDateUtc { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalPaidUsd { get; set; }

    [MaxLength(10)]
    public string Currency { get; set; } = "USD";

    [MaxLength(50)]
    public string ContrareciboFolio { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
