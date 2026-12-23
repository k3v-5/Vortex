using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("PricingMailConfigurationRecords", Schema = "Commercial")]
public class PricingMailConfigurationRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [MaxLength(200)]
    public string EmailAddress { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Username { get; set; } = string.Empty;

    [MaxLength(200)]
    public string MailCredentialValue { get; set; } = string.Empty;

    [MaxLength(200)]
    public string ServerHost { get; set; } = string.Empty;

    [MaxLength(50)]
    public string ServerPort { get; set; } = string.Empty;

    [MaxLength(50)]
    public string MailType { get; set; } = "ENTRADA";

    public bool UseTls { get; set; }

    [MaxLength(4000)]
    public string BodyText { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string HtmlSignature { get; set; } = string.Empty;

    public bool DeleteMails { get; set; }
    public int StatusReg { get; set; } = 1;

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

[Table("PricingNoteCatalogRecords", Schema = "Commercial")]
public class PricingNoteCatalogRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [MaxLength(800)]
    public string NoteText { get; set; } = string.Empty;

    public int StatusReg { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(150)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(150)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(150)]
    public string? DeletedBy { get; set; }
}

[Table("PricingSystemParameterExtendedRecords", Schema = "Commercial")]
public class PricingSystemParameterExtendedRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [MaxLength(100)]
    public string Code { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    public int MeasurementUnitId { get; set; }
    public int FinalMeasurementUnitId { get; set; }
    public int ParameterTypeId { get; set; }
    public int ParameterSubTypeId { get; set; }
    public bool IsRequired { get; set; }
    public decimal SumLoadFactor { get; set; }
    public decimal SumUnloadFactor { get; set; }
    public decimal DivideRouteKmsFactor { get; set; }
    public decimal DivideRouteHrsFactor { get; set; }
    public bool IsDefaultConfig { get; set; }
    public bool IsEditable { get; set; } = true;
    public bool HideInQuotation { get; set; }
    public int? TrailerMode { get; set; }

    [MaxLength(1000)]
    public string CalculationRule { get; set; } = string.Empty;

    public int StatusReg { get; set; } = 1;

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

[Table("PricingAuthorizationHierarchyPermissionRecords", Schema = "Commercial")]
public class PricingAuthorizationHierarchyPermissionRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public decimal AllowedValue { get; set; }

    [MaxLength(500)]
    public string Observations { get; set; } = string.Empty;

    public int StatusReg { get; set; } = 1;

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

[Table("PricingSeriesCatalogRecords", Schema = "Commercial")]
public class PricingSeriesCatalogRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [MaxLength(100)]
    public string SeriesType { get; set; } = string.Empty;

    [MaxLength(100)]
    public string SubType { get; set; } = string.Empty;

    [MaxLength(50)]
    public string SeriesName { get; set; } = string.Empty;

    public int InitialValue { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    [MaxLength(100)]
    public string DocumentType { get; set; } = string.Empty;

    public bool OmitInCollectionReports { get; set; }
    public bool WithoutFiscalStamp { get; set; }
    public bool HideInPdf { get; set; }
    public bool ExcludeFromCfdi { get; set; }
    public int NoFiscalVoucherPolicy { get; set; }
    public int RelateSeries { get; set; }

    [MaxLength(200)]
    public string RelatedSeriesCsv { get; set; } = string.Empty;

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

[Table("PricingCatalogTypeRecords", Schema = "Commercial")]
public class PricingCatalogTypeRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public bool IsDropDown { get; set; }
    public bool IsCheckList { get; set; }
    public bool IsEditable { get; set; } = true;
    public int StatusReg { get; set; } = 1;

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

[Table("PricingCatalogTypeAnswerRecords", Schema = "Commercial")]
public class PricingCatalogTypeAnswerRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PricingCatalogTypeId { get; set; }

    [MaxLength(150)]
    public string AnswerText { get; set; } = string.Empty;

    public int StatusReg { get; set; } = 1;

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
