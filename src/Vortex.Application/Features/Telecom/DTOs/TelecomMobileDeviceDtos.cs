using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.Telecom.DTOs;

public record TelecomAccountDto(
    int Id,
    int CompanyId,
    string AccountNumber,
    string Description,
    string CarrierName,
    bool IsParentAccount,
    int? ParentAccountId,
    bool IsActive
);

public record CreateOrUpdateTelecomAccountPayload(
    int? Id,
    string AccountNumber,
    string Description,
    string CarrierName,
    bool IsParentAccount,
    int? ParentAccountId
);

public record TelecomDataPlanDto(
    int Id,
    int CompanyId,
    int TelecomAccountId,
    string PlanName,
    decimal MonthlyRentPrice,
    decimal IncludedDataGigabytes,
    string SmsIncluded,
    string NationalMinutes,
    string VpnOrCommunityMinutes,
    bool RoamingNorthAmericaIncluded,
    bool IsActive
);

public record CreateOrUpdateTelecomDataPlanPayload(
    int? Id,
    int TelecomAccountId,
    string PlanName,
    decimal MonthlyRentPrice,
    decimal IncludedDataGigabytes,
    string SmsIncluded,
    string NationalMinutes,
    string VpnOrCommunityMinutes,
    bool RoamingNorthAmericaIncluded
);

public record TelecomMobileDeviceDto(
    int Id,
    int CompanyId,
    string Imei,
    string SerialNumber,
    string Brand,
    string Model,
    string OperatingSystem,
    string StorageCapacity,
    string RamMemory,
    bool HasRuggedCase,
    decimal PurchaseCost,
    DateTime? PurchaseDate,
    string VendorName,
    string Status,
    string? Notes
);

public record CreateOrUpdateTelecomMobileDevicePayload(
    int? Id,
    string Imei,
    string SerialNumber,
    string Brand,
    string Model,
    string OperatingSystem,
    string StorageCapacity,
    string RamMemory,
    bool HasRuggedCase,
    decimal PurchaseCost,
    DateTime? PurchaseDate,
    string VendorName,
    string? Notes
);

public record TelecomSimCardDto(
    int Id,
    int CompanyId,
    int TelecomAccountId,
    int? TelecomDataPlanId,
    string PhoneNumber,
    string IccidSimNumber,
    string ShortVpnExtension,
    int BillingCutDay,
    string CarrierProvider,
    DateTime? ContractStartDate,
    DateTime? ContractEndDate,
    string Status,
    string? Remarks
);

public record CreateOrUpdateTelecomSimCardPayload(
    int? Id,
    int TelecomAccountId,
    int? TelecomDataPlanId,
    string PhoneNumber,
    string IccidSimNumber,
    string ShortVpnExtension,
    int BillingCutDay,
    string CarrierProvider,
    DateTime? ContractStartDate,
    DateTime? ContractEndDate,
    string? Remarks
);

public record TelecomAccessoryDto(
    int Id,
    int CompanyId,
    string AccessoryCode,
    string AccessoryType,
    string Brand,
    string ModelOrPartNumber,
    decimal CommercialValue,
    string PhysicalCondition,
    bool IsAvailable
);

public record CreateOrUpdateTelecomAccessoryPayload(
    int? Id,
    string AccessoryCode,
    string AccessoryType,
    string Brand,
    string ModelOrPartNumber,
    decimal CommercialValue,
    string PhysicalCondition
);

public record TelecomAssignmentDto(
    int Id,
    int CompanyId,
    string AssignmentFolio,
    int WorkerId,
    string WorkerFullName,
    string WorkerJobTitle,
    int? UnitId,
    string? UnitEconomicNumber,
    int MobileDeviceId,
    string DeviceImei,
    string DeviceModel,
    int SimCardId,
    string SimPhoneNumber,
    DateTime AssignmentDateUtc,
    DateTime? ReturnDateUtc,
    bool IsAssignedToThirdParty,
    string? ThirdPartySpecification,
    string ResponsiveAgreementSignedSha256,
    bool IncludesVehicleCharger,
    bool IncludesHeavyDutyCase,
    bool IncludesScreenProtector,
    string Status,
    string? ReturnConditionNotes
);

public record AssignTelecomTerminalPayload(
    int WorkerId,
    string WorkerFullName,
    string WorkerJobTitle,
    int? UnitId,
    string? UnitEconomicNumber,
    int MobileDeviceId,
    int SimCardId,
    bool IsAssignedToThirdParty,
    string? ThirdPartySpecification,
    string ResponsiveAgreementSignedSha256,
    bool IncludesVehicleCharger,
    bool IncludesHeavyDutyCase,
    bool IncludesScreenProtector
);

public record ReturnTelecomTerminalPayload(
    int AssignmentId,
    string ReturnConditionNotes,
    bool DeviceInGoodCondition
);

public record TelecomBusinessLineDto(
    int Id,
    int CompanyId,
    string LineCode,
    string LineName,
    string SubLineCode,
    string SubLineName,
    string CostCenterCode,
    string SystemComments,
    bool IsActive
);

public record CreateOrUpdateTelecomBusinessLinePayload(
    int? Id,
    string LineCode,
    string LineName,
    string SubLineCode,
    string SubLineName,
    string CostCenterCode,
    string SystemComments
);

public record TelecomMobileAppAccessDto(
    int Id,
    int CompanyId,
    int WorkerId,
    string WorkerNumber,
    string AppUsername,
    string RegisteredImei,
    string UniqueDeviceToken,
    bool IsAccessGranted,
    bool IsBiometricEnabled,
    DateTime? LastLoginUtc,
    string WhatsAppNotificationGroup
);

public record ConfigureTelecomMobileAppAccessPayload(
    int WorkerId,
    string WorkerNumber,
    string AppUsername,
    string AppPassword,
    string RegisteredImei,
    string WhatsAppNotificationGroup,
    bool IsAccessGranted
);

public record TelecomSummaryDto(
    int TotalAccounts,
    int TotalActivePlans,
    int TotalDevicesInStock,
    int TotalDevicesAssigned,
    int TotalActiveSimCards,
    int TotalActiveAssignments,
    int TotalRegisteredAppUsers
);
