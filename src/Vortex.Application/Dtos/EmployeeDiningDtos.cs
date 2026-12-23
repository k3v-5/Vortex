using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record IndustrialDiningFacilityResponseDto(
    int Id,
    int CompanyId,
    string FacilityCode,
    string FacilityName,
    string OperatingYardLocation,
    int SeatingCapacity,
    bool IsActive,
    int CateringVendorId,
    string CateringVendorName,
    string CateringVendorRfc,
    string ContactPhone,
    string Notes,
    DateTime CreatedAtUtc,
    List<MealServiceShiftResponseDto> Shifts
);

public record CreateIndustrialDiningFacilityDto(
    int CompanyId,
    string FacilityCode,
    string FacilityName,
    string OperatingYardLocation,
    int SeatingCapacity,
    int CateringVendorId,
    string CateringVendorName,
    string CateringVendorRfc,
    string? ContactPhone,
    string? Notes
);

public record MealServiceShiftResponseDto(
    int Id,
    int DiningFacilityId,
    string ShiftName,
    string ServiceType,
    TimeSpan StartTime,
    TimeSpan EndTime,
    decimal FullMealPriceToCompany,
    decimal StandardEmployeeCostShare,
    decimal StandardCompanySubsidyAmount,
    bool IsActive,
    string Notes
);

public record CreateMealServiceShiftDto(
    int DiningFacilityId,
    string ShiftName,
    int ServiceType,
    TimeSpan StartTime,
    TimeSpan EndTime,
    decimal FullMealPriceToCompany,
    string? Notes
);

public record EmployeeMealVoucherResponseDto(
    int Id,
    int CompanyId,
    string VoucherFolio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string JobPosition,
    bool IsLongHaulDriver,
    int DiningFacilityId,
    string ServiceType,
    DateTime ValidDateUtc,
    string Status,
    string QrSecurityToken,
    string? RfidBadgeTag,
    decimal AgreedMealPrice,
    decimal CompanySubsidyAmount,
    decimal EmployeePayrollDeductionAmount,
    DateTime? RedeemedAtUtc,
    string? RedeemedAtFacilityName,
    string Notes,
    DateTime CreatedAtUtc
);

public record IssueMealVoucherDto(
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string JobPosition,
    bool IsLongHaulDriver,
    int DiningFacilityId,
    int ServiceType,
    DateTime ValidDateUtc,
    decimal MealPrice,
    string? RfidBadgeTag,
    string? Notes
);

public record RedeemMealVoucherDto(
    string QrSecurityToken,
    int DiningFacilityId,
    string? RedeemedFacilityName,
    string? Notes
);

public record MealConsumptionRecordResponseDto(
    int Id,
    int CompanyId,
    string ConsumptionFolio,
    int DiningFacilityId,
    string DiningFacilityName,
    int? MealVoucherId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string Department,
    DateTime ConsumptionDateUtc,
    string ServiceType,
    string MenuDescription,
    decimal TotalMealCost,
    decimal SubsidizedAmountByCompany,
    decimal ChargedAmountToEmployee,
    bool IsExemptFromSbcIntegration,
    bool IsDeductedFromPayroll,
    string? PayrollPeriodReference,
    bool IsFraudSuspect,
    string? FraudAlertReason,
    string Notes,
    DateTime CreatedAtUtc
);

public record RegisterMealConsumptionDto(
    int CompanyId,
    int DiningFacilityId,
    int? MealVoucherId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string Department,
    bool IsLongHaulDriver,
    int ServiceType,
    string MenuDescription,
    decimal TotalMealCost,
    string? Notes
);

public record CateringVendorSettlementResponseDto(
    int Id,
    int CompanyId,
    string SettlementFolio,
    int DiningFacilityId,
    int CateringVendorId,
    string CateringVendorName,
    int FiscalYear,
    int FiscalMonth,
    int TotalMealsRecordedByFacility,
    int TotalMealsInvoicedByVendor,
    int DiscrepancyMealsCount,
    decimal FacilityTotalAmount,
    decimal VendorInvoicedAmount,
    decimal DiscrepancyAmount,
    decimal FinalApprovedPaymentAmount,
    string Status,
    string? VendorInvoiceUuid,
    string? BankDisbursementReference,
    string Notes,
    DateTime CreatedAtUtc
);

public record GenerateCateringSettlementDto(
    int CompanyId,
    int DiningFacilityId,
    int CateringVendorId,
    string CateringVendorName,
    int FiscalYear,
    int FiscalMonth,
    int TotalMealsInvoicedByVendor,
    decimal VendorInvoicedAmount,
    string? VendorInvoiceUuid,
    string? Notes
);

public record ApproveCateringSettlementDto(
    int SettlementId,
    string ApproverUser,
    string? BankDisbursementReference,
    string? Notes
);

public record DiningDashboardSummaryDto(
    int TotalDiningFacilities,
    int ActiveVouchersCount,
    int TotalConsumptionsThisMonth,
    decimal TotalMealsCostThisMonth,
    decimal TotalCompanySubsidyThisMonth,
    decimal TotalEmployeePayrollDeductionThisMonth,
    int SuspectedFraudEventsCount,
    int PendingCateringSettlementsCount
);

public record MealConsumptionFilterDto(
    int? CompanyId,
    int? DiningFacilityId,
    int? EmployeeId,
    int? ServiceType,
    bool? OnlyFraudSuspects,
    DateTime? StartDateUtc,
    DateTime? EndDateUtc,
    int Page = 1,
    int PageSize = 25
);
