using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities
{
    [Table("OperatorTripSettlements", Schema = "Settlements")]
    public class OperatorTripSettlement : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }

        [Required]
        [MaxLength(30)]
        public string SettlementFolio { get; set; } = string.Empty; 

        public int SettlementPeriodId { get; set; }

        public int OperatorId { get; set; }

        [Required]
        [MaxLength(150)]
        public string OperatorName { get; set; } = string.Empty;

        public int TractorId { get; set; }

        [Required]
        [MaxLength(30)]
        public string TractorEconomicNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string SettlementType { get; set; } = "ORDINARIA"; 

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "BORRADOR"; 

        public DateTime SettlementDateUtc { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalFreightAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalLoadedKm { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalEmptyKm { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrossPayAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalBonusesAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAdvancesDeduction { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalExpensesDeduction { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalFuelExcessDeduction { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalOtherDeductions { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NetPayableAmount { get; set; }

        [Required]
        [MaxLength(10)]
        public string Currency { get; set; } = "MXN"; 

        [Column(TypeName = "decimal(18,4)")]
        public decimal ExchangeRate { get; set; } = 1.0000m;

        [MaxLength(50)]
        public string? BankAccount { get; set; }

        [MaxLength(50)]
        public string? BankClabe { get; set; }

        [MaxLength(50)]
        public string? BankCode { get; set; }

        public bool HasDocumentHold { get; set; }

        public int PendingDocumentHoldCount { get; set; }

        [MaxLength(100)]
        public string? AuthorizedBy { get; set; }

        public DateTime? AuthorizedDateUtc { get; set; }

        [MaxLength(200)]
        public string? DigitalStamp { get; set; }

        [MaxLength(500)]
        public string? Observations { get; set; }

        public virtual ICollection<OperatorTripSettlementLine> Lines { get; set; } = new List<OperatorTripSettlementLine>();
        public virtual ICollection<OperatorTripSettlementExpense> Expenses { get; set; } = new List<OperatorTripSettlementExpense>();
        public virtual ICollection<OperatorTripSettlementAuditComment> AuditComments { get; set; } = new List<OperatorTripSettlementAuditComment>();
        public virtual ICollection<OperatorTripSettlementDocumentHold> DocumentHolds { get; set; } = new List<OperatorTripSettlementDocumentHold>();

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    [Table("OperatorTripSettlementLines", Schema = "Settlements")]
    public class OperatorTripSettlementLine : Entity<int>, IAuditableEntity, ISoftDeletable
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
        [MaxLength(30)]
        public string WaybillNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string OriginLocation { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string DestinationLocation { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string ClientName { get; set; } = string.Empty;

        public DateTime TripStartDateUtc { get; set; }

        public DateTime TripEndDateUtc { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal LoadedKm { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal EmptyKm { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BaseFreightAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DriverCommissionRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DriverTripPayAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SafetyBonusAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ManeuverBonusAmount { get; set; }

        public bool IsB1CrossBorder { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal B1CrossBorderBonusUsd { get; set; }

        [MaxLength(100)]
        public string? TrailerPlate { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    [Table("OperatorTripSettlementExpenses", Schema = "Settlements")]
    public class OperatorTripSettlementExpense : Entity<int>, IAuditableEntity, ISoftDeletable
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
        [MaxLength(30)]
        public string ConceptCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string ConceptName { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string ExpenseCategory { get; set; } = "ANTICIPO"; 

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(10)]
        public string Currency { get; set; } = "MXN";

        public bool HasProofVoucher { get; set; }

        [MaxLength(50)]
        public string? VoucherNumberOrUuid { get; set; }

        [MaxLength(100)]
        public string? VendorName { get; set; }

        public bool IsTaxDeductible { get; set; }

        public DateTime ExpenseDateUtc { get; set; } = DateTime.UtcNow;

        [MaxLength(300)]
        public string? Comments { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }
}
