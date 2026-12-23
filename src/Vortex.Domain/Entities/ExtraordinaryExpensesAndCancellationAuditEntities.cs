using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class ExtraordinaryExpenseReceiptMaster : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ReceiptFolio { get; set; } = string.Empty;
    public DateTime ReceiptDateUtc { get; set; } = DateTime.UtcNow;
    public int DriverEmployeeId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public string TractorUnitCode { get; set; } = string.Empty;
    public string? TrailerCode { get; set; }
    public int? TripAssignmentId { get; set; }
    public string? TripFolio { get; set; }
    public decimal SubtotalAmountMxn { get; set; }
    public decimal TaxesAmountMxn { get; set; }
    public decimal TotalAmountMxn { get; set; }
    public string Status { get; set; } = "PENDIENTE"; 
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? RejectionReason { get; set; }
    public string? Notes { get; set; }
    public string? DigitalSignatureSha256 { get; set; }

    public ICollection<ExtraordinaryExpenseReceiptDetail> Details { get; set; } = new List<ExtraordinaryExpenseReceiptDetail>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ExtraordinaryExpenseReceiptDetail : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int ReceiptMasterId { get; set; }
    public int CompanyId { get; set; }
    public int ExpenseConceptId { get; set; }
    public string ConceptCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public decimal AmountMxn { get; set; }
    public decimal TaxAmountMxn { get; set; }
    public string? TicketOrInvoiceRef { get; set; }
    public string? FiscalUuid { get; set; }
    public string? ProviderName { get; set; }
    public string? Justification { get; set; }

    public ExtraordinaryExpenseReceiptMaster? ReceiptMaster { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripSettlementAuditLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string AuditFolio { get; set; } = string.Empty;
    public int TripAssignmentId { get; set; }
    public string TripFolio { get; set; } = string.Empty;
    public int DriverEmployeeId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public string EventType { get; set; } = "CIERRE"; 
    public string PreviousStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public decimal NetSettlementAmountMxn { get; set; }
    public string PerformedByUser { get; set; } = string.Empty;
    public DateTime PerformedAtUtc { get; set; } = DateTime.UtcNow;
    public string JustificationReason { get; set; } = string.Empty;
    public string? HashValidationSha256 { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripSettlementComment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TripAssignmentId { get; set; }
    public string TripFolio { get; set; } = string.Empty;
    public string AuthorUserName { get; set; } = string.Empty;
    public string Category { get; set; } = "OPERATIVA"; 
    public string CommentText { get; set; } = string.Empty;
    public bool RequiresSupervisorResolution { get; set; }
    public bool IsResolved { get; set; }
    public string? ResolvedBy { get; set; }
    public DateTime? ResolvedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OperationCancellationReason : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ModuleCategory { get; set; } = "VIAJE"; 
    public bool RequiresSupervisorAuthorization { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public string? Description { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ReasonToExpenseConceptMapping : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CancellationReasonId { get; set; }
    public string ReasonCode { get; set; } = string.Empty;
    public string ReasonName { get; set; } = string.Empty;
    public int ExpenseConceptId { get; set; }
    public string ConceptCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public bool IsDeductible { get; set; } = true;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OperationalStatusAuditLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string EntityType { get; set; } = "ORDEN_SERVICIO"; 
    public int EntityId { get; set; }
    public string EntityFolio { get; set; } = string.Empty;
    public string PreviousStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public string ChangedByUser { get; set; } = string.Empty;
    public DateTime ChangedAtUtc { get; set; } = DateTime.UtcNow;
    public int? CancellationReasonId { get; set; }
    public string? ReasonDescription { get; set; }
    public bool IsAccidentOrCasualty { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OperationalMovementCatalogType : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string SignNature { get; set; } = "CARGO"; 
    public bool AffectsCashBalance { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OperationalAccountMovement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string MovementFolio { get; set; } = string.Empty;
    public int MovementTypeId { get; set; }
    public string MovementTypeCode { get; set; } = string.Empty;
    public string MovementTypeName { get; set; } = string.Empty;
    public DateTime MovementDateUtc { get; set; } = DateTime.UtcNow;
    public string ReferenceFolio { get; set; } = string.Empty;
    public decimal AmountMxn { get; set; }
    public string SignNature { get; set; } = "CARGO";
    public string Status { get; set; } = "CONFIRMADO"; 
    public string BeneficiaryOrSubject { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AutomaticReplenishmentMovement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ReplenishmentFolio { get; set; } = string.Empty;
    public int CashFundId { get; set; }
    public string CashFundName { get; set; } = string.Empty;
    public int CustodianEmployeeId { get; set; }
    public string CustodianFullName { get; set; } = string.Empty;
    public decimal RequestedAmountMxn { get; set; }
    public decimal ApprovedAmountMxn { get; set; }
    public string Status { get; set; } = "SOLICITADA"; 
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? DisapprovedBy { get; set; }
    public DateTime? DisapprovedAtUtc { get; set; }
    public string? DisapprovalReason { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
