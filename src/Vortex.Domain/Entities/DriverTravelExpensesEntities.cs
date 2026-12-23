using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum DriverAdvanceStatus
{
    SOLICITADO,
    AUTORIZADO,
    DISPERSADO,
    EN_COMPROBACION,
    LIQUIDADO,
    CANCELADO
}

public enum DriverExpenseCategory
{
    COMBUSTIBLE_DIESEL,
    CASETAS_PEAJE,
    ALIMENTOS,
    HOSPEDAJE,
    MANIOBRAS,
    TAXIS_TRANSPORTE,
    REPARACION_EMERGENCIA,
    OTRO
}

public enum ExpenseProofStatus
{
    REGISTRADO,
    AUDITADO_OPERACIONES,
    AUTORIZADO_CONTABILIDAD,
    RECHAZADO
}

public class DriverTravelAdvance
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int OperatorEmployeeId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public int? AssignmentOrderId { get; set; }
    public string RouteName { get; set; } = string.Empty;
    public string OriginCity { get; set; } = string.Empty;
    public string DestinationCity { get; set; } = string.Empty;
    public DateTime RequestDateUtc { get; set; }
    public DateTime DepartureDateUtc { get; set; }
    public DateTime EstimatedReturnDateUtc { get; set; }
    public DateTime? ActualReturnDateUtc { get; set; }
    public decimal RequestedAmount { get; set; }
    public decimal AuthorizedAmount { get; set; }
    public decimal DisbursedAmount { get; set; }
    public decimal VerifiedAmount { get; set; }
    public decimal BalanceAmount { get; set; } 
    public DriverAdvanceStatus Status { get; set; } = DriverAdvanceStatus.SOLICITADO;
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? DisbursedBy { get; set; }
    public DateTime? DisbursedAtUtc { get; set; }
    public string? BankDepositReference { get; set; }
    public string? DisbursementBankLayoutId { get; set; }
    public bool IsConsolidated { get; set; }
    public int? ParentAdvanceId { get; set; }
    public decimal? OriginalAmountBeforeSplit { get; set; }
    public string? CancellationReason { get; set; }
    public string? Comments { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<TravelExpenseProof> ExpenseProofs { get; set; } = new List<TravelExpenseProof>();
}

public class TravelExpenseProof
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int DriverTravelAdvanceId { get; set; }
    public int? ExpenseConceptId { get; set; }
    public int? OperatorId { get; set; }
    public int? AssignmentOrderId { get; set; }
    public int? UnitId { get; set; }
    public bool IsWithoutTrip { get; set; }
    public bool TaxExempt { get; set; }
    public DriverExpenseCategory Category { get; set; } = DriverExpenseCategory.ALIMENTOS;
    public string DocumentType { get; set; } = "CFDI_FACTURA"; 
    public string DocumentFolio { get; set; } = string.Empty;
    public DateTime DocumentDateUtc { get; set; }
    public string? SupplierRfc { get; set; }
    public string? SupplierName { get; set; }
    public decimal Subtotal { get; set; }
    public decimal IvaAmount { get; set; }
    public decimal IvaRetentionAmount { get; set; }
    public decimal OtherTaxesAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal AuthorizedAmount { get; set; }
    public ExpenseProofStatus Status { get; set; } = ExpenseProofStatus.REGISTRADO;
    public string? FiscalUuid { get; set; }
    public bool IsFiscalDeductible { get; set; } = true;
    public bool IsCxPExported { get; set; }
    public int? CxPAccountPayableId { get; set; }
    public string? OperationalAuditedBy { get; set; }
    public DateTime? OperationalAuditedAtUtc { get; set; }
    public string? AccountingAuditedBy { get; set; }
    public DateTime? AccountingAuditedAtUtc { get; set; }
    public string? RejectionReason { get; set; }
    public string? Observations { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public DriverTravelAdvance? DriverTravelAdvance { get; set; }
}

public class TravelExpenseConcept
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ConceptCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public DriverExpenseCategory Category { get; set; } = DriverExpenseCategory.ALIMENTOS;
    public decimal DefaultDailyLimit { get; set; }
    public bool RequiresFiscalInvoice { get; set; }
    public string? AccountingAccountCode { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DriverTravelAllowanceRate
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string RateType { get; set; } = "POR_DIA"; 
    public string UnitType { get; set; } = "SENCILLO"; 
    public int? RouteId { get; set; }
    public string? RouteName { get; set; }
    public decimal DailyFoodAllowance { get; set; }
    public decimal DailyLodgingAllowance { get; set; }
    public decimal DailyManeuverAllowance { get; set; }
    public bool RequiresStrictProof { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PartnerExpenseDeduction
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int PartnerOwnerId { get; set; }
    public string PartnerName { get; set; } = string.Empty;
    public int DriverTravelAdvanceId { get; set; }
    public int? TravelExpenseProofId { get; set; }
    public decimal DeductionAmount { get; set; }
    public string DeductionReason { get; set; } = string.Empty;
    public DateTime DeductionDateUtc { get; set; }
    public bool IsAppliedToSettlement { get; set; }
    public int? SettlementBatchId { get; set; }
    public string? AppliedBy { get; set; }
    public DateTime? AppliedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DriverTravelExpenseLookupItem
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string CatalogType { get; set; } = string.Empty; 
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TravelExpenseProofTaxItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TravelExpenseProofId { get; set; }
    public string TaxType { get; set; } = "IVA";
    public int ChargeSign { get; set; } = 1;
    public decimal RatePercentage { get; set; }
    public decimal TaxAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
