using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("CorporateFileRepositoryItems", Schema = "CorporateSecurity")]
public class CorporateFileRepositoryItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string FileCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string FileName { get; set; } = string.Empty;

    [MaxLength(250)]
    public string OriginalFileName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string ContentType { get; set; } = "application/octet-stream";

    public long FileSizeBytes { get; set; }

    [Required]
    [MaxLength(500)]
    public string StoragePathUri { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Sha256Checksum { get; set; } = string.Empty;

    [MaxLength(100)]
    public string DestinationEntity { get; set; } = "Empresas"; 

    public int DestinationEntityId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Category { get; set; } = "DOCUMENTO"; 

    public bool IsCompanyLogo { get; set; }
    public int LogoSlotIndex { get; set; } = 1;
    public int? ThumbnailWidthPx { get; set; }
    public int? ThumbnailHeightPx { get; set; }
    public string? ThumbnailBase64 { get; set; }

    [Required]
    [MaxLength(30)]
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

[Table("CompanyShareholderRecords", Schema = "CorporateSecurity")]
public class CompanyShareholderRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(150)]
    public string ShareholderName { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string TaxIdRfc { get; set; } = string.Empty;

    [MaxLength(10)]
    public string PostalCode { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Nationality { get; set; } = "MEXICANA";

    [Column(TypeName = "decimal(5, 2)")]
    public decimal ParticipationPercentage { get; set; }

    public int SharesCount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal CapitalContribution { get; set; }

    public bool IsLegalRepresentative { get; set; }

    [Required]
    [MaxLength(30)]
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

[Table("CorporateBranchBaseLocations", Schema = "CorporateSecurity")]
public class CorporateBranchBaseLocation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string BaseCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string BaseName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string OperationalZone { get; set; } = "CENTRO"; 

    [MaxLength(200)]
    public string StreetAddress { get; set; } = string.Empty;

    [MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [MaxLength(100)]
    public string State { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Country { get; set; } = "MEXICO";

    [MaxLength(10)]
    public string PostalCode { get; set; } = string.Empty;

    [MaxLength(30)]
    public string ContactPhone { get; set; } = string.Empty;

    [MaxLength(150)]
    public string CoordinatorName { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVA";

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
