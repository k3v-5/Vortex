using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class ElectronicFuelCard : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public string CardProvider { get; set; } = "EDENRED"; 
    public string CardAlias { get; set; } = string.Empty;

    public int? AssignedOperatorId { get; set; }
    public string? AssignedOperatorName { get; set; }
    public string? AssignedUnitCode { get; set; }
    public string DedicatedAccountName { get; set; } = string.Empty;

    public string CardStatus { get; set; } = "ACTIVA"; 
    public decimal CreditLimit { get; set; }
    public decimal DailyLimit { get; set; }
    public decimal BalanceAvailable { get; set; }
    public DateTime? ExpirationDateUtc { get; set; }
    public DateTime? AssignmentDateUtc { get; set; }

    public string? TokenId { get; set; }
    public string? CardNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ElectronicDieselVoucher : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string VoucherType { get; set; } = "AUTOCONSUMO_PATIO"; 
    public DateTime VoucherDateUtc { get; set; } = DateTime.UtcNow;

    public int? TripAssignmentId { get; set; }
    public string? WaybillNumber { get; set; }
    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public string TractorUnitCode { get; set; } = string.Empty;
    public string? ReeferUnitCode { get; set; }

    public string FuelType { get; set; } = "DIESEL"; 
    public decimal AuthorizedLiters { get; set; }
    public decimal DispatchedLiters { get; set; }
    public decimal PricePerLiter { get; set; }
    public decimal TotalAmount { get; set; }

    public decimal CurrentOdometerKm { get; set; }
    public decimal PreviousOdometerKm { get; set; }
    public decimal EstimatedYieldKmPerLiter { get; set; }

    public int? FuelAgreementId { get; set; }
    public string? StationOrVendorName { get; set; }
    public string? StationLocation { get; set; }

    public string Status { get; set; } = "SOLICITADO"; 
    public string? AuthorizationToken { get; set; }
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public DateTime? DispatchedAtUtc { get; set; }
    public string? DispatchedBy { get; set; }
    public string? VoidReason { get; set; }
    public string SecurityVerificationDigest { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FuelDispensationReconciliation : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int DieselFuelVoucherId { get; set; }
    public string VoucherFolio { get; set; } = string.Empty;

    public string FuelInvoiceUuid { get; set; } = string.Empty;
    public string InvoiceSeriesAndFolio { get; set; } = string.Empty;
    public DateTime InvoiceDateUtc { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string VendorRfc { get; set; } = string.Empty;

    public decimal InvoicedLiters { get; set; }
    public decimal InvoicedUnitPrice { get; set; }
    public decimal InvoicedTotalAmount { get; set; }
    public decimal VolumeVarianceLiters { get; set; }
    public decimal AmountVariance { get; set; }

    public string ReconciliationStatus { get; set; } = "CONCILIADO"; 
    public string? DiscrepancyReason { get; set; }
    public string? ReconciledBy { get; set; }
    public DateTime? ReconciledAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ManeuverYardVoucher : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public DateTime VoucherDateUtc { get; set; } = DateTime.UtcNow;

    public int? TripAssignmentId { get; set; }
    public string? WaybillNumber { get; set; }
    public string YardOrStationLocation { get; set; } = string.Empty;

    public int? OperatorId { get; set; }
    public string? OperatorName { get; set; }
    public string CrewLeaderName { get; set; } = string.Empty;

    public string ManeuverCategory { get; set; } = "CARGA_DESCARGA"; 
    public string Description { get; set; } = string.Empty;
    public decimal RateAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalPayable { get; set; }

    public string Status { get; set; } = "EMITIDO"; 
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FuelCardVoucherAuditLog : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string EntityType { get; set; } = string.Empty; 
    public int EntityId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string ActionType { get; set; } = string.Empty; 
    public DateTime EventTimestampUtc { get; set; } = DateTime.UtcNow;
    public string PerformedByUser { get; set; } = string.Empty;
    public string DetailsJson { get; set; } = "{}";
    public string SecurityVerificationDigest { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
