using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities
{
    [Table("OperatorTripSettlementPeriods", Schema = "Settlements")]
    public class OperatorTripSettlementPeriod : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }

        public int FiscalYear { get; set; }

        public int Month { get; set; }

        public int PeriodNumber { get; set; }

        [Required]
        [MaxLength(50)]
        public string PeriodType { get; set; } = "SEMANAL";

        [Required]
        [MaxLength(100)]
        public string PeriodName { get; set; } = string.Empty;

        public DateTime StartDateUtc { get; set; }

        public DateTime EndDateUtc { get; set; }

        public DateTime CutoffDateUtc { get; set; }

        public bool IsClosed { get; set; }

        public DateTime? ClosedDateUtc { get; set; }

        [MaxLength(100)]
        public string? ClosedBy { get; set; }

        [MaxLength(200)]
        public string? DigitalClosureStamp { get; set; }

        public int TotalSettlementsCount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalDispersedAmount { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    [Table("OperatorTripSettlementAuditComments", Schema = "Settlements")]
    public class OperatorTripSettlementAuditComment : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }

        public int OperatorTripSettlementId { get; set; }

        [ForeignKey("OperatorTripSettlementId")]
        public virtual OperatorTripSettlement? OperatorTripSettlement { get; set; }

        [Required]
        [MaxLength(50)]
        public string CommentType { get; set; } = "AUDITORIA";

        [Required]
        [MaxLength(2000)]
        public string CommentText { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? StatusBefore { get; set; }

        [MaxLength(30)]
        public string? StatusAfter { get; set; }

        [Required]
        [MaxLength(100)]
        public string AuthorUserName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? AuthorRole { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    [Table("OperatorTripSettlementDocumentHolds", Schema = "Settlements")]
    public class OperatorTripSettlementDocumentHold : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }

        public int OperatorTripSettlementId { get; set; }

        [ForeignKey("OperatorTripSettlementId")]
        public virtual OperatorTripSettlement? OperatorTripSettlement { get; set; }

        public int TripAssignmentOrderId { get; set; }

        [Required]
        [MaxLength(30)]
        public string TripFolio { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string DocumentType { get; set; } = "POD_FIRMADO";

        [Required]
        [MaxLength(150)]
        public string DocumentDescription { get; set; } = string.Empty;

        public bool IsDelivered { get; set; }

        public DateTime? DeliveredDateUtc { get; set; }

        [MaxLength(100)]
        public string? ReceivedBy { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal RetentionAmount { get; set; }

        public bool IsReleased { get; set; }

        public DateTime? ReleaseDateUtc { get; set; }

        [MaxLength(100)]
        public string? ReleasedBy { get; set; }

        [MaxLength(300)]
        public string? ReasonOrNotes { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    [Table("OperatorTripSettlementNonFiscalLayouts", Schema = "Settlements")]
    public class OperatorTripSettlementNonFiscalLayout : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }

        [Required]
        [MaxLength(30)]
        public string BatchFolio { get; set; } = string.Empty;

        public int SettlementPeriodId { get; set; }

        [Required]
        [MaxLength(50)]
        public string BankName { get; set; } = "BBVA";

        [Required]
        [MaxLength(30)]
        public string LayoutFormat { get; set; } = "TXT_STANDARD";

        public int TotalRecords { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalDispersedAmount { get; set; }

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "GENERADO";

        [Required]
        [MaxLength(100)]
        public string GeneratedBy { get; set; } = "SYSTEM";

        public DateTime GeneratedDateUtc { get; set; } = DateTime.UtcNow;

        [MaxLength(200)]
        public string? FileChecksumSha256 { get; set; }

        [MaxLength(500)]
        public string? BankAckReference { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }
}
