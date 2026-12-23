using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum TelecomDeviceStatus
{
    InStock = 1,
    Assigned = 2,
    InRepair = 3,
    Obsolete = 4,
    LostOrStolen = 5,
    Disposed = 6
}

public enum TelecomSimStatus
{
    Active = 1,
    Suspended = 2,
    Cancelled = 3,
    Available = 4
}

public class TelecomAccount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CarrierName { get; set; } = "TELCEL";
    public bool IsParentAccount { get; set; }
    public int? ParentAccountId { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<TelecomDataPlan> DataPlans { get; set; } = new List<TelecomDataPlan>();
    public ICollection<TelecomSimCard> SimCards { get; set; } = new List<TelecomSimCard>();
}

public class TelecomDataPlan : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TelecomAccountId { get; set; }
    public TelecomAccount? TelecomAccount { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public decimal MonthlyRentPrice { get; set; }
    public decimal IncludedDataGigabytes { get; set; }
    public string SmsIncluded { get; set; } = "ILIMITADOS";
    public string NationalMinutes { get; set; } = "ILIMITADOS";
    public string VpnOrCommunityMinutes { get; set; } = "ILIMITADOS";
    public bool RoamingNorthAmericaIncluded { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TelecomMobileDevice : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Imei { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string OperatingSystem { get; set; } = "Android";
    public string StorageCapacity { get; set; } = "64GB";
    public string RamMemory { get; set; } = "4GB";
    public bool HasRuggedCase { get; set; } = true;
    public decimal PurchaseCost { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public TelecomDeviceStatus Status { get; set; } = TelecomDeviceStatus.InStock;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TelecomSimCard : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TelecomAccountId { get; set; }
    public TelecomAccount? TelecomAccount { get; set; }
    public int? TelecomDataPlanId { get; set; }
    public TelecomDataPlan? TelecomDataPlan { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string IccidSimNumber { get; set; } = string.Empty;
    public string ShortVpnExtension { get; set; } = string.Empty;
    public int BillingCutDay { get; set; } = 15;
    public string CarrierProvider { get; set; } = "TELCEL";
    public DateTime? ContractStartDate { get; set; }
    public DateTime? ContractEndDate { get; set; }
    public TelecomSimStatus Status { get; set; } = TelecomSimStatus.Available;
    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TelecomAccessory : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string AccessoryCode { get; set; } = string.Empty;
    public string AccessoryType { get; set; } = string.Empty; 
    public string Brand { get; set; } = string.Empty;
    public string ModelOrPartNumber { get; set; } = string.Empty;
    public decimal CommercialValue { get; set; }
    public string PhysicalCondition { get; set; } = "NUEVO";
    public bool IsAvailable { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TelecomAssignment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string AssignmentFolio { get; set; } = string.Empty;
    public int WorkerId { get; set; }
    public string WorkerFullName { get; set; } = string.Empty;
    public string WorkerJobTitle { get; set; } = string.Empty;
    public int? UnitId { get; set; }
    public string? UnitEconomicNumber { get; set; }
    public int MobileDeviceId { get; set; }
    public TelecomMobileDevice? MobileDevice { get; set; }
    public int SimCardId { get; set; }
    public TelecomSimCard? SimCard { get; set; }
    public DateTime AssignmentDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ReturnDateUtc { get; set; }
    public bool IsAssignedToThirdParty { get; set; }
    public string? ThirdPartySpecification { get; set; }
    public string ResponsiveAgreementSignedSha256 { get; set; } = string.Empty;
    public bool IncludesVehicleCharger { get; set; } = true;
    public bool IncludesHeavyDutyCase { get; set; } = true;
    public bool IncludesScreenProtector { get; set; } = true;
    public string Status { get; set; } = "ACTIVA"; 
    public string? ReturnConditionNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TelecomBusinessLine : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string LineCode { get; set; } = string.Empty;
    public string LineName { get; set; } = string.Empty;
    public string SubLineCode { get; set; } = string.Empty;
    public string SubLineName { get; set; } = string.Empty;
    public string CostCenterCode { get; set; } = string.Empty;
    public string SystemComments { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TelecomMobileAppAccess : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int WorkerId { get; set; }
    public string WorkerNumber { get; set; } = string.Empty;
    public string AppUsername { get; set; } = string.Empty;
    public string AppPasswordHash { get; set; } = string.Empty;
    public string RegisteredImei { get; set; } = string.Empty;
    public string UniqueDeviceToken { get; set; } = string.Empty;
    public bool IsAccessGranted { get; set; } = true;
    public bool IsBiometricEnabled { get; set; }
    public DateTime? LastLoginUtc { get; set; }
    public string WhatsAppNotificationGroup { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TelecomLookupItem : Entity<int>
{
    public int CompanyId { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? AdditionalData { get; set; }
    public bool IsActive { get; set; } = true;
}
