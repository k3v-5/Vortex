using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class MobileTelephonyDevice : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Imei { get; set; } = string.Empty; 
    public string SerialNumber { get; set; } = string.Empty;
    public string InternalStorage { get; set; } = "64GB";
    public bool HasSdSlot { get; set; } = true;
    public string Processor { get; set; } = string.Empty;
    public string FrontCamera { get; set; } = string.Empty;
    public string RearCamera { get; set; } = string.Empty;
    public decimal CommercialValue { get; set; }
    public DateTime PurchaseDateUtc { get; set; } = DateTime.UtcNow;
    public string Supplier { get; set; } = string.Empty;
    public string Status { get; set; } = "DISPONIBLE"; 
    public string DeviceType { get; set; } = "SMARTPHONE"; 
    public string OperatingSystem { get; set; } = "Android 14";
    public int BatteryHealthPercentage { get; set; } = 100;
    public string MacAddressWifi { get; set; } = string.Empty;
    public bool MdmEnrolled { get; set; } = false;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class MobileTelephonySimChip : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int? DataPlanId { get; set; }
    public string SimCardIccid { get; set; } = string.Empty; 
    public string PhoneNumber { get; set; } = string.Empty; 
    public string NetworkShortNumber { get; set; } = string.Empty; 
    public string CarrierCompany { get; set; } = "Telcel"; 
    public int BillingCutoffDay { get; set; } = 15; 
    public string CorporateAccountNumber { get; set; } = string.Empty;
    public string ParentAccountNumber { get; set; } = string.Empty;
    public DateTime PurchaseDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ContractAddendumDateUtc { get; set; }
    public string Status { get; set; } = "DISPONIBLE"; 
    public int? CorporateAccountId { get; set; }
    public int? ParentAccountId { get; set; }
    public string ApnConfiguration { get; set; } = "internet.itelcel.com";
    public bool RoamingEnabled { get; set; } = false;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class MobileTelephonyDataPlan : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public string IncludedMinutesAllCarriers { get; set; } = "Ilimitados";
    public string IncludedMinutesVpn { get; set; } = "Ilimitados";
    public string IncludedSms { get; set; } = "Ilimitados";
    public string IncludedDataGigabytes { get; set; } = "10GB";
    public decimal MonthlyRentPrice { get; set; }
    public string Status { get; set; } = "ACTIVO"; 
    public bool IsUnlimitedSocialMedia { get; set; } = true;
    public int SpeedThrottleAfterCapKbps { get; set; } = 512;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class MobileTelephonyAssignment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string AssignmentFolio { get; set; } = string.Empty; 
    public int? EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;
    public int? SimChipId { get; set; }
    public string SimChipPhoneNumber { get; set; } = string.Empty;
    public int? DeviceId { get; set; }
    public string DeviceModelAndImei { get; set; } = string.Empty;

    public bool AssignedToThirdParty { get; set; } = false;
    public string? ThirdPartySpecification { get; set; }
    public int? UtilityVehicleId { get; set; }
    public string? UtilityVehicleEconomicNumber { get; set; }

    public DateTime AssignmentDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ReturnDateUtc { get; set; }
    public string? ReturnCondition { get; set; } 
    public string Status { get; set; } = "ACTIVO"; 

    public string DigitalBailmentToken { get; set; } = string.Empty;
    public string? DriverSignatureUrl { get; set; }
    public decimal? DeductionAmountPayroll { get; set; }
    public string? DeductionReason { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class MobileTelephonyCorporateAccount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountDescription { get; set; } = string.Empty;
    public bool IsParentAccount { get; set; } = false;
    public string CarrierName { get; set; } = "Telcel";
    public decimal CreditLimitAmount { get; set; }
    public string Status { get; set; } = "ACTIVO"; 
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class MobileTelephonyAccessory : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string AccessoryType { get; set; } = "CARGADOR_CABINA_12V"; 
    public string Brand { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string ConditionState { get; set; } = "NUEVO"; 
    public string Description { get; set; } = string.Empty;
    public decimal CommercialValue { get; set; }
    public string Supplier { get; set; } = string.Empty;
    public DateTime PurchaseDateUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "DISPONIBLE"; 
    public int? CurrentAssignmentId { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
