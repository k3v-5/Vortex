using System;

namespace Vortex.Application.Dtos;

public record MobileTelephonyDeviceDto(
    int Id,
    int CompanyId,
    string Brand,
    string Model,
    string Imei,
    string SerialNumber,
    string InternalStorage,
    bool HasSdSlot,
    string Processor,
    string FrontCamera,
    string RearCamera,
    decimal CommercialValue,
    DateTime PurchaseDateUtc,
    string Supplier,
    string Status,
    string DeviceType,
    string OperatingSystem,
    int BatteryHealthPercentage,
    string MacAddressWifi,
    bool MdmEnrolled,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateMobileTelephonyDeviceDto(
    string Brand,
    string Model,
    string Imei,
    string SerialNumber,
    string InternalStorage,
    bool HasSdSlot,
    string Processor,
    string FrontCamera,
    string RearCamera,
    decimal CommercialValue,
    DateTime PurchaseDateUtc,
    string Supplier,
    string DeviceType,
    string OperatingSystem,
    int BatteryHealthPercentage,
    string MacAddressWifi,
    bool MdmEnrolled,
    string? Notes
);

public record UpdateMobileTelephonyDeviceDto(
    string Brand,
    string Model,
    string InternalStorage,
    bool HasSdSlot,
    decimal CommercialValue,
    string Status,
    int BatteryHealthPercentage,
    bool MdmEnrolled,
    string? Notes
);

public record MobileTelephonySimChipDto(
    int Id,
    int CompanyId,
    int? DataPlanId,
    string? PlanName,
    string SimCardIccid,
    string PhoneNumber,
    string NetworkShortNumber,
    string CarrierCompany,
    int BillingCutoffDay,
    string CorporateAccountNumber,
    string ParentAccountNumber,
    DateTime PurchaseDateUtc,
    DateTime? ContractAddendumDateUtc,
    string Status,
    int? CorporateAccountId,
    int? ParentAccountId,
    string ApnConfiguration,
    bool RoamingEnabled,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateMobileTelephonySimChipDto(
    int? DataPlanId,
    string SimCardIccid,
    string PhoneNumber,
    string NetworkShortNumber,
    string CarrierCompany,
    int BillingCutoffDay,
    string CorporateAccountNumber,
    string ParentAccountNumber,
    DateTime PurchaseDateUtc,
    DateTime? ContractAddendumDateUtc,
    int? CorporateAccountId,
    int? ParentAccountId,
    string ApnConfiguration,
    bool RoamingEnabled,
    string? Notes
);

public record UpdateMobileTelephonySimChipDto(
    int? DataPlanId,
    string NetworkShortNumber,
    string CarrierCompany,
    int BillingCutoffDay,
    string CorporateAccountNumber,
    string Status,
    string ApnConfiguration,
    bool RoamingEnabled,
    string? Notes
);

public record MobileTelephonyDataPlanDto(
    int Id,
    int CompanyId,
    string PlanName,
    string IncludedMinutesAllCarriers,
    string IncludedMinutesVpn,
    string IncludedSms,
    string IncludedDataGigabytes,
    decimal MonthlyRentPrice,
    string Status,
    bool IsUnlimitedSocialMedia,
    int SpeedThrottleAfterCapKbps,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateMobileTelephonyDataPlanDto(
    string PlanName,
    string IncludedMinutesAllCarriers,
    string IncludedMinutesVpn,
    string IncludedSms,
    string IncludedDataGigabytes,
    decimal MonthlyRentPrice,
    bool IsUnlimitedSocialMedia,
    int SpeedThrottleAfterCapKbps,
    string? Notes
);

public record UpdateMobileTelephonyDataPlanDto(
    string PlanName,
    string IncludedMinutesAllCarriers,
    string IncludedMinutesVpn,
    string IncludedSms,
    string IncludedDataGigabytes,
    decimal MonthlyRentPrice,
    string Status,
    bool IsUnlimitedSocialMedia,
    int SpeedThrottleAfterCapKbps,
    string? Notes
);

public record MobileTelephonyAssignmentDto(
    int Id,
    int CompanyId,
    string AssignmentFolio,
    int? EmployeeId,
    string EmployeeFullName,
    int? SimChipId,
    string SimChipPhoneNumber,
    int? DeviceId,
    string DeviceModelAndImei,
    bool AssignedToThirdParty,
    string? ThirdPartySpecification,
    int? UtilityVehicleId,
    string? UtilityVehicleEconomicNumber,
    DateTime AssignmentDateUtc,
    DateTime? ReturnDateUtc,
    string? ReturnCondition,
    string Status,
    string DigitalBailmentToken,
    string? DriverSignatureUrl,
    decimal? DeductionAmountPayroll,
    string? DeductionReason,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateMobileTelephonyAssignmentDto(
    int? EmployeeId,
    string EmployeeFullName,
    int? SimChipId,
    int? DeviceId,
    bool AssignedToThirdParty,
    string? ThirdPartySpecification,
    int? UtilityVehicleId,
    string? UtilityVehicleEconomicNumber,
    string DigitalBailmentToken,
    string? DriverSignatureUrl,
    string? Notes
);

public record ProcessAssignmentReturnDto(
    string ReturnCondition,
    string? Notes
);

public record ReportLossOrDamageDto(
    string Status, 
    bool HasPoliceReport,
    bool IsNegligentDamage,
    decimal EmployeeMonthlySalary,
    string? DeductionReason,
    string? Notes
);

public record MobileTelephonyCorporateAccountDto(
    int Id,
    int CompanyId,
    string AccountNumber,
    string AccountDescription,
    bool IsParentAccount,
    string CarrierName,
    decimal CreditLimitAmount,
    string Status,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateMobileTelephonyCorporateAccountDto(
    string AccountNumber,
    string AccountDescription,
    bool IsParentAccount,
    string CarrierName,
    decimal CreditLimitAmount,
    string? Notes
);

public record MobileTelephonyAccessoryDto(
    int Id,
    int CompanyId,
    string AccessoryType,
    string Brand,
    string SerialNumber,
    string ConditionState,
    string Description,
    decimal CommercialValue,
    string Supplier,
    DateTime PurchaseDateUtc,
    string Status,
    int? CurrentAssignmentId,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateMobileTelephonyAccessoryDto(
    string AccessoryType,
    string Brand,
    string SerialNumber,
    string ConditionState,
    string Description,
    decimal CommercialValue,
    string Supplier,
    DateTime PurchaseDateUtc,
    int? CurrentAssignmentId,
    string? Notes
);

public record MobileTelephonyDashboardSummaryDto(
    int TotalDevices,
    int AvailableDevices,
    int AssignedDevices,
    int DevicesInRepair,
    int TotalChips,
    int ActiveChips,
    int TotalAssignments,
    int ActiveAssignments,
    int LostOrDamagedCount,
    decimal TotalCommercialAssetValue
);
