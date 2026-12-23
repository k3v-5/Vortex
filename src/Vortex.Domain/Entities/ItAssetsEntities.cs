using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vortex.Domain.Entities;

[Table("ComputerAssets", Schema = "ItAssets")]
public class ComputerAsset
{
    [Key]
    public int Id { get; set; }

    public int CompanyId { get; set; }

    [Required]
    [MaxLength(150)]
    public string SerialNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Brand { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Model { get; set; } = string.Empty;

    [MaxLength(150)]
    public string Processor { get; set; } = string.Empty;

    public int RamGb { get; set; } = 8;

    [Column(TypeName = "decimal(18,2)")]
    public decimal CommercialValue { get; set; }

    [MaxLength(250)]
    public string Vendor { get; set; } = string.Empty;

    public DateTime? PurchaseDate { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "ACTIVO";

    [MaxLength(200)]
    public string Hostname { get; set; } = string.Empty;

    [MaxLength(150)]
    public string OperatingSystem { get; set; } = "Windows 11 Pro";

    public DateTime? WarrantyExpirationDate { get; set; }

    public int ComputerTypeId { get; set; }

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

[Table("ComputerAccessories", Schema = "ItAssets")]
public class ComputerAccessory
{
    [Key]
    public int Id { get; set; }

    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string AccessoryType { get; set; } = "MONITOR";

    [Required]
    [MaxLength(100)]
    public string Brand { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Model { get; set; } = string.Empty;

    [MaxLength(100)]
    public string SerialNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "DISPONIBLE";

    [Column(TypeName = "decimal(18,2)")]
    public decimal CommercialValue { get; set; }

    public DateTime? PurchaseDate { get; set; }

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

[Table("ComputerAssignments", Schema = "ItAssets")]
public class ComputerAssignment
{
    [Key]
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int WorkerId { get; set; }

    [Required]
    [MaxLength(200)]
    public string WorkerName { get; set; } = string.Empty;

    public int ComputerAssetId { get; set; }

    public DateTime AssignmentDate { get; set; } = DateTime.UtcNow;

    public DateTime? ReturnDate { get; set; }

    [MaxLength(500)]
    public string Observations { get; set; } = string.Empty;

    public bool IsAssignedToThirdParty { get; set; }

    [MaxLength(200)]
    public string? ThirdPartyName { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "ACTIVA";

    [MaxLength(128)]
    public string? SignedResponsibilityToken { get; set; }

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

[Table("ComputerTypes", Schema = "ItAssets")]
public class ComputerType
{
    [Key]
    public int Id { get; set; }

    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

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
