using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("WorkshopActionPlanKanbanRecords", Schema = "Workshop")]
public class WorkshopActionPlanKanbanRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(250)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Status { get; set; } = "Por Desarrollar";

    [MaxLength(50)]
    public string SubStatus { get; set; } = string.Empty;

    public bool StatusReg { get; set; } = true;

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

[Table("AccountingFixedAssetTemplateRecords", Schema = "Master")]
public class AccountingFixedAssetTemplateRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [MaxLength(10)]
    public string Code { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(40)]
    public string AssetType { get; set; } = "MAQUINARIA";

    [Column(TypeName = "decimal(18,4)")]
    public decimal AnnualDepreciationRate { get; set; }

    [MaxLength(100)]
    public string AccountingTemplate { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,4)")]
    public decimal OriginalAcquisitionCost { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal ResidualValue { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal AccumulatedDepreciation { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal CurrentBookValue { get; set; }

    public bool StatusReg { get; set; } = true;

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

[Table("IdleUnitWithoutActiveTripRecords", Schema = "Fleet")]
public class IdleUnitWithoutActiveTripRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public int? TripId { get; set; }

    [MaxLength(60)]
    public string UnitEconomicNumber { get; set; } = string.Empty;

    public int? OperatorId { get; set; }

    [MaxLength(180)]
    public string OperatorFullName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string UnitStatus { get; set; } = "DISPONIBLE";

    [MaxLength(1000)]
    public string Observations { get; set; } = string.Empty;

    public int? YardId { get; set; }

    [MaxLength(100)]
    public string YardName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string SystemComments { get; set; } = string.Empty;

    public bool HideOperator { get; set; }
    public DateTime LastMovementAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(50)]
    public string RecordStatus { get; set; } = "ACTIVO";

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

[Table("ExternalImportInvoiceConceptDetailRecords", Schema = "Billing")]
public class ExternalImportInvoiceConceptDetailRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int DetailId { get; set; }
    public int? InvoiceId { get; set; }

    [MaxLength(80)]
    public string InvoiceFolio { get; set; } = string.Empty;

    [MaxLength(80)]
    public string InvoiceUuid { get; set; } = string.Empty;

    [MaxLength(200)]
    public string SupplierOrClientName { get; set; } = string.Empty;

    public DateTime EmissionDateUtc { get; set; } = DateTime.UtcNow;
    public int ConceptId { get; set; }

    [MaxLength(200)]
    public string ConceptDescription { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,4)")]
    public decimal Subtotal { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal TaxAmount { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal TotalAmount { get; set; }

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

[Table("MassiveWorkerSalaryStagingRecords", Schema = "Payroll")]
public class MassiveWorkerSalaryStagingRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }

    [MaxLength(60)]
    public string PayrollNumber { get; set; } = string.Empty;

    [MaxLength(180)]
    public string OperatorName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,4)")]
    public decimal DailySalarySd { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal IntegratedDailySalarySdi { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal ContributionBaseSalarySbc { get; set; }

    [MaxLength(600)]
    public string UploadToken { get; set; } = string.Empty;

    [MaxLength(260)]
    public string FileName { get; set; } = string.Empty;

    public bool IsApplied { get; set; }

    [MaxLength(50)]
    public string Status { get; set; } = "PENDIENTE";

    [MaxLength(500)]
    public string SystemComments { get; set; } = string.Empty;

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

[Table("PayrollAccumulatedReportRecords", Schema = "Payroll")]
public class PayrollAccumulatedReportRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }

    [MaxLength(60)]
    public string EmployeeNumber { get; set; } = string.Empty;

    [MaxLength(180)]
    public string EmployeeName { get; set; } = string.Empty;

    public int PeriodId { get; set; }
    public int PeriodTypeId { get; set; }

    [MaxLength(80)]
    public string PeriodTypeName { get; set; } = string.Empty;

    public int IsFiscal { get; set; } = 1;
    public DateTime PeriodStartUtc { get; set; } = DateTime.UtcNow;
    public DateTime PeriodEndUtc { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "decimal(18,4)")]
    public decimal TotalPayrollAmount { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal ExemptPayrollAmount { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal IsrWithheldAmount { get; set; }

    [MaxLength(50)]
    public string Status { get; set; } = "TIMBRADO";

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
