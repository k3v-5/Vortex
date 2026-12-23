using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("OperatorLoanAgreements", Schema = "Payroll")]
public class OperatorLoanAgreement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int AgreementFolio { get; set; }
    public int ConceptTypeId { get; set; }

    [Required]
    [MaxLength(120)]
    public string ConceptTypeName { get; set; } = string.Empty;

    public DateTime AgreementDateUtc { get; set; } = DateTime.UtcNow;
    public decimal TotalAmount { get; set; }
    public decimal PaidOrBackedAmount { get; set; }
    public bool IsRelatedToTripLog { get; set; }
    public int? TripLogId { get; set; }
    public int? UnitId { get; set; }

    [MaxLength(50)]
    public string UnitEconomicNumber { get; set; } = string.Empty;

    public int OperatorId { get; set; }

    [Required]
    [MaxLength(200)]
    public string OperatorName { get; set; } = string.Empty;

    public int InstallmentsCount { get; set; } = 1;

    [Required]
    [MaxLength(30)]
    public string Frequency { get; set; } = "SEMANAL";

    public DateTime StartDateUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(500)]
    public string Comments { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? EvidenceFileName { get; set; }

    public int? UnionSupportId { get; set; }

    [MaxLength(150)]
    public string? UnionSupportConcept { get; set; }

    public int? DepositReceiptId { get; set; }
    public int? SettlementId { get; set; }
    public int? ExpenseToAccountId { get; set; }
    public int? GroupedAgreementId { get; set; }

    public bool SuspendCollection { get; set; }

    [MaxLength(500)]
    public string? SuspensionComment { get; set; }

    [MaxLength(100)]
    public string? SuspendedBy { get; set; }

    public DateTime? SuspendedAtUtc { get; set; }

    [MaxLength(500)]
    public string? ReactivationComment { get; set; }

    [MaxLength(100)]
    public string? ReactivatedBy { get; set; }

    public DateTime? ReactivatedAtUtc { get; set; }

    public bool IsFixedInstallmentAmount { get; set; }
    public decimal InstallmentAmount { get; set; }
    public decimal DiscountAmount { get; set; }

    [MaxLength(10)]
    public string B1Currency { get; set; } = "MXN";

    public bool IsAgreedFlag { get; set; }
    public bool IsAuthorized { get; set; }

    [MaxLength(100)]
    public string? AuthorizedBy { get; set; }

    public DateTime? AuthorizedAtUtc { get; set; }

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    [MaxLength(500)]
    public string? DeletionComment { get; set; }

    public ICollection<OperatorAgreementPromissoryNote> PromissoryNotes { get; set; } = new List<OperatorAgreementPromissoryNote>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("OperatorAgreementPromissoryNotes", Schema = "Payroll")]
public class OperatorAgreementPromissoryNote : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int OperatorLoanAgreementId { get; set; }
    public OperatorLoanAgreement? Agreement { get; set; }

    public int PromissoryNumber { get; set; }

    [Required]
    [MaxLength(30)]
    public string NoteType { get; set; } = "SEMANAL";

    public DateTime DueDateUtc { get; set; }
    public decimal Amount { get; set; }
    public decimal Balance { get; set; }
    public DateTime? CollectionDateUtc { get; set; }
    public int? CollectionFolio { get; set; }
    public int? SettlementId { get; set; }

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "PENDIENTE";

    [MaxLength(500)]
    public string? DeletionComment { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
