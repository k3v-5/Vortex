using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vortex.Domain.Entities;

[Table("VehicleTechAccessories", Schema = "ItAssets")]
public class VehicleTechAccessory
{
    [Key]
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int UnitId { get; set; }

    [Required]
    [MaxLength(50)]
    public string UnitCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string AccessoryType { get; set; } = "GPS_TRACKER";

    [Required]
    [MaxLength(100)]
    public string SerialNumber { get; set; } = string.Empty;

    [MaxLength(100)]
    public string ImeiOrMacAddress { get; set; } = string.Empty;

    public DateTime InstallationDate { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "OPERATIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";

    public DateTime? UpdatedAtUtc { get; set; }

    [MaxLength(100)]
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("AssetInvoiceRecords", Schema = "ItAssets")]
public class AssetInvoiceRecord
{
    [Key]
    public int Id { get; set; }

    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string InvoiceFolio { get; set; } = string.Empty;

    [MaxLength(50)]
    public string SatCfdiUuid { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string VendorRfc { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string VendorName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmountMxn { get; set; }

    public int DepreciationYears { get; set; } = 3;

    public DateTime AcquisitionDate { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "VIGENTE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";

    public DateTime? UpdatedAtUtc { get; set; }

    [MaxLength(100)]
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("DigitalFileVaultItems", Schema = "ItAssets")]
public class DigitalFileVaultItem
{
    [Key]
    public int Id { get; set; }

    public int CompanyId { get; set; }

    [Required]
    [MaxLength(250)]
    public string OriginalFileName { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string FileExtension { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string MimeType { get; set; } = "application/pdf";

    public long FileSizeBytes { get; set; }

    [Required]
    [MaxLength(64)]
    public string Sha256Checksum { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string DocumentPurpose { get; set; } = "RESPONSIVA_FIRMADA";

    [Required]
    [MaxLength(500)]
    public string StoragePathOrKey { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string UploadedBy { get; set; } = "SYSTEM";

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";

    public DateTime? UpdatedAtUtc { get; set; }

    [MaxLength(100)]
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("SystemSecurityTokens", Schema = "ItAssets")]
public class SystemSecurityToken
{
    [Key]
    public int Id { get; set; }

    public int CompanyId { get; set; }

    [Required]
    [MaxLength(100)]
    public string TokenKey { get; set; } = string.Empty;

    public int WorkerId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Purpose { get; set; } = "AUTORIZACION_LIQUIDACION";

    public DateTime IssuedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime ExpiresAtUtc { get; set; } = DateTime.UtcNow.AddHours(2);

    public bool IsRevoked { get; set; }

    public DateTime? RevokedAtUtc { get; set; }

    [Required]
    [MaxLength(128)]
    public string HmacSignature { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";

    public DateTime? UpdatedAtUtc { get; set; }

    [MaxLength(100)]
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAtUtc { get; set; }

    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}
