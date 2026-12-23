using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class FixedAssetTypeClassification : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string AssetTypeCode { get; set; } = string.Empty; 
    public string Name { get; set; } = string.Empty;
    public string NameEnglish { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO"; 
    public bool ShowOnMap { get; set; } = true;
    public int? MaintenancePayableAccountId { get; set; } 
    public decimal AnnualDepreciationPercentage { get; set; } 
    public int UsefulLifeMonths { get; set; } = 48; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FixedAssetInvoiceConcept : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int? DebitAccountId { get; set; } 
    public int? CreditAccountId { get; set; } 
    public int? AccountingAccountId { get; set; } 
    public bool CountsForSales { get; set; } = true; 
    public bool IsAutomaticMaintenanceService { get; set; } 
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FixedAssetDisposalInvoiceRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty; 
    public string Series { get; set; } = "ACT";
    public int? AssetId { get; set; }
    public string AssetIdentifier { get; set; } = string.Empty; 
    public string AssetDescription { get; set; } = string.Empty;
    public int? ConceptId { get; set; }
    public string ConceptName { get; set; } = string.Empty;
    public string BuyerRfc { get; set; } = string.Empty;
    public string BuyerName { get; set; } = string.Empty;
    public string BuyerTaxRegime { get; set; } = "601";
    public string BuyerPostalCode { get; set; } = "64000";
    public string CfdiUsage { get; set; } = "G03"; 
    public string PaymentMethod { get; set; } = "PPD";
    public string PaymentForm { get; set; } = "03"; 
    public string Currency { get; set; } = "MXN"; 
    public decimal ExchangeRate { get; set; } = 1.0000m;
    public decimal SalePrice { get; set; }
    public decimal Subtotal { get; set; }
    public decimal TaxRatePercentage { get; set; } = 16.00m;
    public decimal TaxAmount { get; set; } 
    public decimal RetentionAmount { get; set; }
    public decimal Total { get; set; }
    public decimal OriginalCost { get; set; } 
    public decimal AccumulatedDepreciation { get; set; }
    public decimal NetBookValueAtSale { get; set; }
    public decimal AccountingGainLoss { get; set; } 
    public string Status { get; set; } = "BORRADOR"; 
    public string FiscalUuid { get; set; } = string.Empty; 
    public DateTime? StampedAtUtc { get; set; }
    public int? AccountingPolicyId { get; set; } 
    public string Notes { get; set; } = string.Empty;
    public string? CancellationReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FixedAssetAcquisitionInvoiceRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string ProviderInvoiceFolio { get; set; } = string.Empty;
    public string ProviderRfc { get; set; } = string.Empty;
    public string ProviderName { get; set; } = string.Empty;
    public DateTime InvoiceDateUtc { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "MXN";
    public int? AssignedAssetId { get; set; }
    public string AssignedAssetIdentifier { get; set; } = string.Empty;
    public int? AssignedOrderId { get; set; } 
    public string OrderFolio { get; set; } = string.Empty;
    public string Status { get; set; } = "REGISTRADA"; 
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FixedAssetDepreciationLedgerRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int FiscalYear { get; set; } 
    public int FiscalPeriodMonth { get; set; } 
    public int AssetId { get; set; }
    public string AssetIdentifier { get; set; } = string.Empty; 
    public string AssetDescription { get; set; } = string.Empty;
    public decimal AcquisitionCostMoi { get; set; }
    public decimal PriorAccumulatedDepreciation { get; set; }
    public decimal MonthlyDepreciationAmount { get; set; }
    public decimal NewAccumulatedDepreciation { get; set; }
    public decimal CurrentBookValue { get; set; }
    public decimal AppliedMonthlyPercentage { get; set; }
    public int AccountingPolicyId { get; set; } 
    public string AccountingPolicyFolio { get; set; } = string.Empty; 
    public string PolicyStatus { get; set; } = "APLICADA"; 
    public bool PeriodIsClosed { get; set; }
    public bool CanCancel { get; set; } = true;
    public bool IsCanceled { get; set; }
    public DateTime GeneratedAtUtc { get; set; } = DateTime.UtcNow;
    public string GeneratedBy { get; set; } = "SYSTEM";
    public DateTime? CanceledAtUtc { get; set; }
    public string? CanceledBy { get; set; }
    public string? CancellationReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class MobileAssetTelemetryPosition : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int AssetId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty; 
    public string Brand { get; set; } = string.Empty; 
    public string Model { get; set; } = string.Empty; 
    public int ModelYear { get; set; } 
    public string Plates { get; set; } = string.Empty; 
    public string SerialNumber { get; set; } = string.Empty; 
    public string AssetType { get; set; } = "TRACTO"; 
    public int? ModemId { get; set; } 
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string LocationDescription { get; set; } = string.Empty;
    public double SpeedKmH { get; set; }
    public int SpeedLimitKmH { get; set; } = 95;
    public bool IgnitionStatus { get; set; } 
    public double FuelLevelPercent { get; set; }
    public double BatteryVoltage { get; set; }
    public bool PanicButtonPressed { get; set; }
    public bool InGeofence { get; set; }
    public string GeofenceName { get; set; } = string.Empty;
    public string OperationalStatus { get; set; } = "EN_TRANSITO"; 
    public DateTime LastPingUtc { get; set; } = DateTime.UtcNow;
    public bool HasActiveTrip { get; set; }
    public int? ActiveTripId { get; set; }
    public string ActiveTripFolio { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AssetIdleUnitMonitoringRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int UnitOrAssetId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public string UnitStatus { get; set; } = "DISPONIBLE"; 
    public int? YardId { get; set; }
    public string YardName { get; set; } = string.Empty;
    public double IdleHours { get; set; }
    public string IdleReason { get; set; } = string.Empty;
    public string Remarks { get; set; } = string.Empty;
    public bool RequiresSupervisorAuthorization { get; set; }
    public bool IsAuthorizedToDispatch { get; set; } = true;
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

public class FixedAssetManagementAuditLog : Entity<int>, IAuditableEntity
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int? AssetId { get; set; }
    public string ActionType { get; set; } = string.Empty; 
    public string Details { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = "SYSTEM";
    public DateTime PerformedAtUtc { get; set; } = DateTime.UtcNow;
    public string IpAddress { get; set; } = "127.0.0.1";
    public string CryptographicSignature { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
}
