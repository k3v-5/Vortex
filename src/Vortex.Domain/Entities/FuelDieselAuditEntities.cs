using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class FuelVoucher : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string VoucherFolio { get; set; } = string.Empty; 

    public int UnitTractorId { get; set; }
    public string TractorEconomicNumber { get; set; } = string.Empty;
    public string TractorPlate { get; set; } = string.Empty;
    public int DriverEmployeeId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public string DriverLicenseNumber { get; set; } = string.Empty;

    public int? AssignmentOrderId { get; set; }
    public string? AssignmentOrderFolio { get; set; }
    public string RouteName { get; set; } = string.Empty;

    public int FuelStationId { get; set; }
    public string FuelStationName { get; set; } = string.Empty;
    public string FuelStationRfc { get; set; } = string.Empty;
    public string StationType { get; set; } = "INTERNA"; 
    public double? StationLatitude { get; set; }
    public double? StationLongitude { get; set; }

    public string FuelType { get; set; } = "DIESEL_ULTRA_BAJO_AZUFRE"; 
    public decimal AuthorizedLiters { get; set; }
    public decimal MaxAllowedAmountMxn { get; set; }
    public decimal EstimatedPricePerLiter { get; set; }
    public long PreviousOdometerKm { get; set; }
    public long EstimatedTargetOdometerKm { get; set; }
    public decimal ExpectedKmPerLiter { get; set; } = 2.5m;

    public string Status { get; set; } = "EMITIDO"; 
    public bool RequiresDualApproval { get; set; }
    public bool DualApprovalGranted { get; set; }
    public string? AuthorizedByUsername { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string QrCodeVerificationPayload { get; set; } = string.Empty;
    public DateTime ExpiryDateUtc { get; set; }

    public FuelDispensation? Dispensation { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FuelDispensation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int FuelVoucherId { get; set; }
    public string DispensationTicketFolio { get; set; } = string.Empty; 

    public decimal DispensedLiters { get; set; }
    public decimal PricePerLiter { get; set; }
    public decimal TotalAmountMxn { get; set; }
    public DateTime DispensedAtUtc { get; set; } = DateTime.UtcNow;
    public int PumpDispenserNumber { get; set; } = 1;

    public long CurrentOdometerKm { get; set; }
    public long OdometerDistanceTraveledKm { get; set; }
    public decimal CalculatedKmPerLiter { get; set; }
    public double DispensationLatitude { get; set; }
    public double DispensationLongitude { get; set; }
    public bool IsInsideAuthorizedGeofence { get; set; } = true;

    public string? OdometerPhotoUrl { get; set; }
    public string? PumpTicketPhotoUrl { get; set; }
    public string DigitalSealSha256 { get; set; } = string.Empty;
    public string Status { get; set; } = "SURTIDO"; 

    public int? ReconciledVendorInvoiceId { get; set; }
    public string? ReconciledInvoiceFolio { get; set; }
    public bool IsReconciledWithVendorInvoice { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FuelVoucherAuditLog : Entity<int>, IAuditableEntity
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int FuelVoucherId { get; set; }
    public string VoucherFolio { get; set; } = string.Empty;
    public string EventType { get; set; } = "EMISION"; 
    public string PreviousStateJson { get; set; } = string.Empty;
    public string NewStateJson { get; set; } = string.Empty;
    public string ReasonOrNotes { get; set; } = string.Empty;
    public string PerformedByUsername { get; set; } = string.Empty;
    public DateTime PerformedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
}

public class ExternalFuelCardTransaction : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string ProviderCardType { get; set; } = "EDENRED"; 
    public string CardNumberMasked { get; set; } = string.Empty; 
    public string AuthorizationNumber { get; set; } = string.Empty;
    public string TransactionExternalId { get; set; } = string.Empty;
    public DateTime TransactionDateUtc { get; set; }
    public string MerchantEstablishmentName { get; set; } = string.Empty;
    public string MerchantRfc { get; set; } = string.Empty;
    public string MerchantLocationCity { get; set; } = string.Empty;
    public decimal LitersPurchased { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmountChargedMxn { get; set; }
    public string Currency { get; set; } = "MXN";
    public int? AssociatedUnitTractorId { get; set; }
    public string? TractorEconomicNumber { get; set; }
    public int? AssociatedDriverEmployeeId { get; set; }
    public bool IsMatchedWithLocalVoucher { get; set; }
    public int? MatchedFuelVoucherId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FuelEcmPerformanceAudit : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int UnitTractorId { get; set; }
    public string TractorEconomicNumber { get; set; } = string.Empty;
    public int? DriverEmployeeId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public int? AssignmentOrderId { get; set; }
    public string? AssignmentOrderFolio { get; set; }

    public decimal RouteTargetKmPerLiter { get; set; } 
    public decimal EcmMeasuredKmPerLiter { get; set; } 
    public decimal PumpDispensedKmPerLiter { get; set; } 
    public decimal VariancePercentage { get; set; } 
    public decimal FuelTheftSuspectedLiters { get; set; } 
    public bool AnomalyDetected { get; set; }
    public string AnomalyClassification { get; set; } = "NORMAL"; 
    public string InvestigationNotes { get; set; } = string.Empty;
    public bool IsInvestigated { get; set; }
    public string? InvestigatedByUsername { get; set; }
    public DateTime? InvestigatedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FuelTerminalPricing : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string TerminalZoneCode { get; set; } = string.Empty; 
    public string TerminalZoneName { get; set; } = string.Empty;
    public string FuelBrand { get; set; } = "PEMEX"; 
    public decimal BasePricePerLiterExTax { get; set; }
    public decimal IepsFiscalRate { get; set; }
    public decimal IvaTaxRate { get; set; } = 0.16m;
    public decimal FinalPumpPriceWithTax { get; set; }
    public DateTime EffectiveDateUtc { get; set; }
    public bool IsCurrentActivePrice { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
