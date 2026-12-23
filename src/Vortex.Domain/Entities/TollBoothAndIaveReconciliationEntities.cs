using System;

namespace Vortex.Domain.Entities;

public class TollBoothMaster
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string BoothCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Concessionaire { get; set; } = string.Empty; 
    public string HighwaySection { get; set; } = string.Empty; 
    public string State { get; set; } = string.Empty;
    public string Municipality { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    public decimal Rate2Axles { get; set; } 
    public decimal Rate3Axles { get; set; } 
    public decimal Rate4Axles { get; set; } 
    public decimal Rate5Axles { get; set; } 
    public decimal Rate6Axles { get; set; } 
    public decimal Rate7Axles { get; set; } 
    public decimal Rate8Axles { get; set; } 
    public decimal Rate9Axles { get; set; } 

    public string IaveCode { get; set; } = string.Empty;
    public bool RequiresCfdi { get; set; } = true;
    public string Status { get; set; } = "Active"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class IaveTagTransaction
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TagNumber { get; set; } = string.Empty;
    public string VehicleUnitNumber { get; set; } = string.Empty;
    public int? TripAssignmentId { get; set; } 
    public int? TollBoothMasterId { get; set; }
    public string TollBoothName { get; set; } = string.Empty;
    public string LaneNumber { get; set; } = string.Empty; 
    public DateTime CrossingDateTimeUtc { get; set; }
    public decimal DebitedAmount { get; set; }
    public int AxlesDetected { get; set; } = 5;
    public string TagProvider { get; set; } = "IAVE"; 
    public string ReconciliationStatus { get; set; } = "Pending"; 
    public decimal? InvoicedAmount { get; set; }
    public string? InvoiceNumber { get; set; }
    public string? CfdiUuid { get; set; }
    public string? SecurityDigest { get; set; }
    public string? OperatorName { get; set; }
    public bool IsAuthorized { get; set; } = false;
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? AuthorizationNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TollConcessionCfdiReconciliation
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int IaveTagTransactionId { get; set; }
    public int? TollBoothMasterId { get; set; }
    public string ConcessionaireRfc { get; set; } = string.Empty;
    public string ConcessionaireName { get; set; } = string.Empty;
    public string CfdiUuid { get; set; } = string.Empty;
    public string InvoiceSeriesFolio { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public decimal ExpectedAmount { get; set; }
    public decimal InvoicedAmount { get; set; }
    public decimal DifferenceAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public string ReconciliationStatus { get; set; } = "Matched"; 
    public int? CxpInvoiceId { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TollClearanceDispute
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int IaveTagTransactionId { get; set; }
    public string DisputeFolio { get; set; } = string.Empty;
    public string DisputeType { get; set; } = "DuplicateCharge"; 
    public decimal ClaimedAmount { get; set; }
    public decimal? RefundedAmount { get; set; }
    public string Status { get; set; } = "Registered"; 
    public DateTime FilingDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ResolutionDateUtc { get; set; }
    public string? ConcessionaireTicketNumber { get; set; }
    public string? ResolutionNotes { get; set; }
    public string? RegisteredBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TollTripLiquidationAssignment
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int TripAssignmentId { get; set; }
    public int IaveTagTransactionId { get; set; }
    public string AssignmentType { get; set; } = "ElectronicTag"; 
    public decimal AmountApplied { get; set; }
    public bool IsDeductibleInLiquidation { get; set; } = true;
    public string LiquidationStatus { get; set; } = "Assigned"; 
    public string? SettlementNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TollReconciliationAuditLog
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = "System";
    public DateTime PerformedAtUtc { get; set; } = DateTime.UtcNow;
    public string SecurityHash { get; set; } = string.Empty;
}
