using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("MasterSettlementV2Records", Schema = "Settlements")]
public class MasterSettlementV2Record : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string SettlementFolio { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string SettlementToken { get; set; } = string.Empty;

    public int Operator1Id { get; set; }
    public int? Operator2Id { get; set; }
    public int TractorId { get; set; }

    public DateTime? ReceiptDate { get; set; }
    public DateTime? ReceiptStartDate { get; set; }
    public DateTime? ReceiptEndDate { get; set; }

    public decimal OdometerStart { get; set; }
    public decimal OdometerEnd { get; set; }
    public int CalculatedDays { get; set; }

    public decimal TripSalary1 { get; set; }
    public decimal GrossSalary1 { get; set; }
    public decimal Advances1 { get; set; }
    public decimal Expenses1 { get; set; }
    public decimal Deductions1 { get; set; }
    public decimal OtherIncome1 { get; set; }
    public decimal NetTotal1 { get; set; }
    public decimal NetFiscal1 { get; set; }
    public decimal NetNoFiscal1 { get; set; }

    public decimal TripSalary2 { get; set; }
    public decimal GrossSalary2 { get; set; }
    public decimal Advances2 { get; set; }
    public decimal Expenses2 { get; set; }
    public decimal Deductions2 { get; set; }
    public decimal OtherIncome2 { get; set; }
    public decimal NetTotal2 { get; set; }

    public int? PeriodId { get; set; }

    [MaxLength(2000)]
    public string? Bitacoras { get; set; }

    [MaxLength(1000)]
    public string? Observations { get; set; }

    [MaxLength(50)]
    public string Status { get; set; } = "GENERADA";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("MasterSettlementV2DeductionLines", Schema = "Settlements")]
public class MasterSettlementV2DeductionLine : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }

    public int MasterSettlementV2RecordId { get; set; }
    public int DeductionConceptId { get; set; }

    [Required]
    [MaxLength(150)]
    public string ConceptName { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    [MaxLength(10)]
    public string Currency { get; set; } = "MXN";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("PartnerSettlementExpenseConcepts", Schema = "Settlements")]
public class PartnerSettlementExpenseConcept : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(150)]
    public string ConceptName { get; set; } = string.Empty;

    public bool IsPerception { get; set; }
    public bool IsDeduction { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("MassSettlementTripAuditLogs", Schema = "Settlements")]
public class MassSettlementTripAuditLog : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }

    public int TripAssignmentId { get; set; }
    public int OperatorId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Action { get; set; } = "LIQUIDAR";

    [MaxLength(50)]
    public string? SettlementFolio { get; set; }

    public DateTime ActionDateUtc { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(100)]
    public string ActionUser { get; set; } = "SYSTEM";

    [MaxLength(500)]
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("SettlementCompanyPeriodRecords", Schema = "Settlements")]
public class SettlementCompanyPeriodRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }

    public int PeriodTypeId { get; set; }

    [Required]
    [MaxLength(100)]
    public string PeriodTypeName { get; set; } = string.Empty;

    public int FiscalYear { get; set; }
    public int Month { get; set; }
    public int PeriodNumber { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public int IsMonthStart { get; set; }
    public int IsMonthEnd { get; set; }

    public int? PaymentPeriodicitySatId { get; set; }

    [MaxLength(50)]
    public string? PaymentPeriodicity { get; set; }

    [MaxLength(50)]
    public string Status { get; set; } = "ACTIVO";

    public bool HasActiveReceipts { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
