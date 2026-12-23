using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class FuelDispatchVoucher : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string VehicleCode { get; set; } = string.Empty;
    public int DriverId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public string TripFolio { get; set; } = string.Empty;
    public int GasStationId { get; set; }
    public string GasStationName { get; set; } = string.Empty;
    public string FuelType { get; set; } = "DIESEL"; 
    public decimal RequestedLiters { get; set; }
    public decimal ConfirmedLiters { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal VatPercentage { get; set; } = 16.0m;
    public decimal VatAmount { get; set; }
    public decimal IepsAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal OdometerReading { get; set; }
    public decimal? OdometerEcm { get; set; }
    public string Status { get; set; } = "EMITIDO"; 
    public bool IsExternalPermit { get; set; }
    public string? ExternalCarrierName { get; set; }
    public string? Notes { get; set; }
    public DateTime ValidityStartDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ValidityEndDateUtc { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? AuthorizedBy { get; set; }
    public DateTime? CancelledAtUtc { get; set; }
    public string? CancelledBy { get; set; }
    public string? CancellationReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FuelLoadingEvent : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int? VoucherId { get; set; }
    public string LoadingFolio { get; set; } = string.Empty;
    public string VehicleCode { get; set; } = string.Empty;
    public int DriverId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public string TripFolio { get; set; } = string.Empty;
    public string FuelCardNumber { get; set; } = string.Empty;
    public string TicketNumber { get; set; } = string.Empty;
    public string AuthorizationCode { get; set; } = string.Empty;
    public int GasStationId { get; set; }
    public string GasStationName { get; set; } = string.Empty;
    public DateTime FuelDateUtc { get; set; } = DateTime.UtcNow;
    public decimal LitersLoaded { get; set; }
    public decimal CostPerLiter { get; set; }
    public decimal TotalCost { get; set; }
    public decimal OdometerAtLoading { get; set; }
    public decimal? PreviousOdometer { get; set; }
    public decimal? KilometersTraveled { get; set; }
    public decimal? EfficiencyKmL { get; set; }
    public string Status { get; set; } = "PENDIENTE_CONCILIAR"; 
    public bool IsFullTank { get; set; } = true;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FuelGasStationDispensary : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string StationCode { get; set; } = string.Empty;
    public string StationName { get; set; } = string.Empty;
    public string SupplierRfc { get; set; } = string.Empty;
    public string SupplierCommercialName { get; set; } = string.Empty;
    public string CrePermitNumber { get; set; } = string.Empty; 
    public string HighwayLocation { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public bool HasDirectCreditAgreement { get; set; }
    public bool AcceptsElectronicCard { get; set; } = true;
    public bool AcceptsVoucherPaper { get; set; } = true;
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FuelPriceAgreement : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int GasStationId { get; set; }
    public string AgreementCode { get; set; } = string.Empty;
    public string FuelType { get; set; } = "DIESEL";
    public decimal ContractedPricePerLiter { get; set; }
    public decimal WholesaleDiscountPerLiter { get; set; }
    public decimal NetPricePerLiter { get; set; }
    public DateTime EffectiveStartDateUtc { get; set; }
    public DateTime EffectiveEndDateUtc { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FuelInvoiceConciliationMatch : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FuelLoadingEventId { get; set; }
    public string SupplierInvoiceFolio { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public string SupplierRfc { get; set; } = string.Empty;
    public DateTime InvoiceDateUtc { get; set; }
    public decimal InvoicedLiters { get; set; }
    public decimal InvoicedAmount { get; set; }
    public decimal DispatchedLiters { get; set; }
    public decimal DispatchedAmount { get; set; }
    public decimal VarianceLiters { get; set; }
    public decimal VarianceAmount { get; set; }
    public string MatchStatus { get; set; } = "CONCILIADO_EXACTO"; 
    public bool PassedToAccountsPayable { get; set; }
    public string? CxpFolio { get; set; }
    public DateTime? ConciliatedAtUtc { get; set; }
    public string? ConciliatedBy { get; set; }
    public string? Observations { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FuelTelemetryEcmComparison : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string VehicleCode { get; set; } = string.Empty;
    public string TripFolio { get; set; } = string.Empty;
    public int DriverId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public decimal EcmFuelConsumedLiters { get; set; }
    public decimal ActualPumpLoadedLiters { get; set; }
    public decimal VarianceLiters { get; set; }
    public decimal VariancePercentage { get; set; }
    public decimal EcmEfficiencyKmL { get; set; }
    public decimal CalculatedEfficiencyKmL { get; set; }
    public string DeviationSeverity { get; set; } = "NORMAL"; 
    public DateTime ComparisonDateUtc { get; set; } = DateTime.UtcNow;
    public string? DiagnosticNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
