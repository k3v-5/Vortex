using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class UnitLegacyExtendedProfile : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public string UnitSubType { get; set; } = string.Empty;
    public string UnitCategory { get; set; } = string.Empty;
    public int? OwnerId { get; set; }
    public string OwnerName { get; set; } = string.Empty;
    public string FuelType { get; set; } = string.Empty;
    public int? LineOfBusinessId { get; set; }
    public int? CostCenterId { get; set; }
    public int? BusinessSubLineId { get; set; }
    public string MeasurementDevice { get; set; } = string.Empty;
    public string ValeCategory { get; set; } = string.Empty;
    public string FuelYieldCategory { get; set; } = string.Empty;
    public string InsuranceInciso { get; set; } = string.Empty;
    public bool IsLeased { get; set; }
    public int? LessorId { get; set; }
    public int LeaseMonthsTotal { get; set; }
    public int LeaseCurrentInstallment { get; set; }
    public decimal LeaseAmount { get; set; }
    public string LeaseCurrency { get; set; } = "MXN";
    public decimal MonthlyDepreciationPct { get; set; }
    public decimal RemainingDepreciableAmount { get; set; }
    public string PreviousOperationalStatus { get; set; } = "DISPONIBLE";
    public int? DebitAccountId { get; set; }
    public int? CreditAccountId { get; set; }
    public string OxxoGasCode { get; set; } = string.Empty;
    public string MontoroCode { get; set; } = string.Empty;
    public string ExternalCopilotGpsId { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UnitTollCardLink : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string CardNumber { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UnitAdditionalInsuranceRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public int InsuranceCompanyId { get; set; }
    public string InsuranceCompanyName { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public string CoverageType { get; set; } = string.Empty;
    public decimal PolicyValueAmount { get; set; }
    public string PolicyValueLabel { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UnitGpsDeviceDetailRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public string GpsType { get; set; } = string.Empty;
    public DateTime? InstallationDateUtc { get; set; }
    public string ProviderCompany { get; set; } = string.Empty;
    public string EquipmentType { get; set; } = string.Empty;
    public string Network { get; set; } = string.Empty;
    public string DeviceId { get; set; } = string.Empty;
    public string SimNumber { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public string Observations { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UnitSatCargoProductLink : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public int SatProductId { get; set; }
    public string ClaveSat { get; set; } = string.Empty;
    public string ProductDescription { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UnitPerformanceCategoryRateRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public int FuelPerformanceCategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal ExpectedYieldKmPerLiter { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UnitTravelExpensePolicyRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public int? OwnerId { get; set; }
    public string OwnerName { get; set; } = string.Empty;
    public string FuelCardNumber { get; set; } = string.Empty;
    public string ElectronicTagNumber { get; set; } = string.Empty;
    public decimal DailyAllowanceCapMxn { get; set; }
    public decimal TollCapMxn { get; set; }
    public decimal FuelCapMxn { get; set; }
    public decimal OtherExpenseCapMxn { get; set; }
    public string PolicySummary { get; set; } = string.Empty;
    public bool IsPolicyActive { get; set; } = true;
    public DateTime? EffectiveFromUtc { get; set; }
    public DateTime? EffectiveToUtc { get; set; }
    public string AuthorizedBy { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UnitTravelExpensePolicyHistoryRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int PolicyId { get; set; }
    public int UnitId { get; set; }
    public int VersionNumber { get; set; }
    public string ChangeReason { get; set; } = string.Empty;
    public string PreviousPolicySummary { get; set; } = string.Empty;
    public string NewPolicySummary { get; set; } = string.Empty;
    public decimal PreviousDailyCapMxn { get; set; }
    public decimal NewDailyCapMxn { get; set; }
    public DateTime RecordedAtUtc { get; set; } = DateTime.UtcNow;
    public string RecordedBy { get; set; } = "SYSTEM";
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
