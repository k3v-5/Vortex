using System;

namespace Vortex.Domain.Entities;

public enum AssetOperationalStatus
{
    ACTIVO = 0,
    EN_TRANSITO = 1,
    EN_MANTENIMIENTO = 2,
    EN_PATIO = 3,
    BAJA_POR_VENTA = 4,
    BAJA_POR_SINIESTRO = 5,
    EN_REVISION = 6
}

public class FixedAssetCategory
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal AnnualDepreciationRatePercent { get; set; }
    public string AccountingTemplateCode { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CapitalizableAsset
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int CategoryId { get; set; }
    public string AssetCode { get; set; } = string.Empty;
    public string EconomicNumber { get; set; } = string.Empty;
    public string SerialVinNumber { get; set; } = string.Empty;
    public string LicensePlates { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int ModelYear { get; set; }
    public string Capacity { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime AcquisitionDate { get; set; }
    public decimal AcquisitionCost { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public decimal SalvageValue { get; set; }
    public AssetOperationalStatus Status { get; set; } = AssetOperationalStatus.ACTIVO;
    public string CurrentLocationOrHub { get; set; } = string.Empty;
    public bool IsMotorized { get; set; } = true;
    public bool HasTelematicsGps { get; set; } = false;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AssetTelemetryPosition
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int AssetId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public decimal AltitudeMeters { get; set; }
    public decimal SpeedKmh { get; set; }
    public decimal HeadingDegrees { get; set; }
    public decimal BatteryLevelPercent { get; set; }
    public decimal CumulativeOdometerKm { get; set; }
    public string TelematicsProvider { get; set; } = "TTK"; 
    public string LastStreetOrHighway { get; set; } = string.Empty;
    public string MunicipalityOrZone { get; set; } = string.Empty;
    public string StateOrProvince { get; set; } = string.Empty;
    public bool PanicButtonPressed { get; set; } = false;
    public bool IgnitionOn { get; set; } = true;
    public DateTime PositionTimestampUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AssetBillingInvoice
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int? AssetId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public int BeneficiaryId { get; set; }
    public string BeneficiaryName { get; set; } = string.Empty;
    public string BeneficiaryTaxId { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;
    public decimal SubtotalAmount { get; set; }
    public decimal TaxesAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string ConceptDescription { get; set; } = string.Empty;
    public bool IsExportUsa { get; set; } = false;
    public string AccountingEntryFolio { get; set; } = string.Empty;
    public bool IsCancelled { get; set; } = false;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AssetDepreciationPeriod
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int AssetId { get; set; }
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }
    public decimal OpeningBookValue { get; set; }
    public decimal PeriodDepreciationAmount { get; set; }
    public decimal AccumulatedDepreciationAmount { get; set; }
    public decimal EndingBookValue { get; set; }
    public string JournalEntryFolio { get; set; } = string.Empty;
    public bool IsProcessed { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AssetTrackingLookupItem
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string LookupType { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string SecondaryText { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
