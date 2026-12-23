using System;

namespace Vortex.Application.Dtos;

public record TripAdvanceRequestDto(
    int Id,
    int CompanyId,
    string AdvanceFolio,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    int OperatorEmployeeId,
    string OperatorName,
    string UnitEconomicNumber,
    string RouteName,
    DateTime RequestDateUtc,
    string Currency,
    decimal ExchangeRate,
    decimal TollCashAmount,
    decimal EmergencyFuelAmount,
    decimal MealsAndLodgingAmount,
    decimal MinorManeuversAmount,
    decimal MechanicalTireRepairAmount,
    decimal CityTransitPermitsAmount,
    decimal TotalRequestedAmount,
    decimal TotalAuthorizedAmount,
    decimal TotalDisbursedAmount,
    decimal TotalVouchedAmount,
    decimal BalanceDifferenceAmount,
    string Status,
    bool RequiresDualAuthorization,
    string? FirstAuthorizedBy,
    DateTime? FirstAuthorizedAtUtc,
    string? SecondAuthorizedBy,
    DateTime? SecondAuthorizedAtUtc,
    string? RejectionReason,
    string? Observations
);

public record CreateTripAdvanceRequestDto(
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    int OperatorEmployeeId,
    string OperatorName,
    string UnitEconomicNumber,
    string RouteName,
    string Currency,
    decimal ExchangeRate,
    decimal TollCashAmount,
    decimal EmergencyFuelAmount,
    decimal MealsAndLodgingAmount,
    decimal MinorManeuversAmount,
    decimal MechanicalTireRepairAmount,
    decimal CityTransitPermitsAmount,
    string? Observations
);

public record AuthorizeTripAdvanceRequestDto(
    decimal AuthorizedAmount,
    string AuthorizedBy,
    string? Comments
);

public record TripAdvancePresetRateDto(
    int Id,
    int CompanyId,
    string PresetCode,
    string RouteOrigin,
    string RouteDestination,
    string VehicleConfiguration,
    bool IsLoadedTrip,
    decimal SuggestedTollsCash,
    decimal SuggestedEmergencyFuel,
    decimal SuggestedMealsAndLodging,
    decimal SuggestedManeuversAndScale,
    decimal SuggestedMiscellaneous,
    decimal TotalSuggestedAmount,
    string Status,
    string? Notes
);

public record CreateTripAdvancePresetRateDto(
    string PresetCode,
    string RouteOrigin,
    string RouteDestination,
    string VehicleConfiguration,
    bool IsLoadedTrip,
    decimal SuggestedTollsCash,
    decimal SuggestedEmergencyFuel,
    decimal SuggestedMealsAndLodging,
    decimal SuggestedManeuversAndScale,
    decimal SuggestedMiscellaneous,
    string? Notes
);

public record ElectronicDisbursementDto(
    int Id,
    int CompanyId,
    int TripAdvanceRequestId,
    string DisbursementFolio,
    string DisbursementMethod,
    string ProviderOrBankName,
    string RecipientClabeOrCard,
    decimal DisbursedAmount,
    string Currency,
    string? TransactionTrackingFolio,
    DateTime DisbursedAtUtc,
    string DisbursedBy,
    string DisbursementStatus
);

public record RegisterElectronicDisbursementDto(
    int TripAdvanceRequestId,
    string DisbursementMethod,
    string ProviderOrBankName,
    string RecipientClabeOrCard,
    decimal DisbursedAmount,
    string Currency,
    string? TransactionTrackingFolio,
    string DisbursedBy
);

public record TripExpenseVoucherExpenseDto(
    int Id,
    int CompanyId,
    int TripAdvanceRequestId,
    string ExpenseCategory,
    bool IsFiscalCfdi,
    string? CfdiUuid,
    string? VendorRfc,
    string? VendorBusinessName,
    string? InvoiceFolio,
    DateTime ExpenseDateUtc,
    decimal SubtotalAmount,
    decimal VatAmount,
    decimal IepsAmount,
    decimal RetentionAmount,
    decimal TotalAmount,
    string Currency,
    decimal ExchangeRate,
    bool IsDeductible,
    string? NonDeductibleReason,
    bool IsFacilidadesAdministrativasRmf,
    string? AttachmentFileName,
    string? AttachmentUrl,
    string? Notes,
    string ReviewStatus,
    string? ReviewedBy,
    DateTime? ReviewedAtUtc,
    string? ObjectionReason
);

public record RegisterExpenseVoucherDto(
    int TripAdvanceRequestId,
    string ExpenseCategory,
    bool IsFiscalCfdi,
    string? CfdiUuid,
    string? VendorRfc,
    string? VendorBusinessName,
    string? InvoiceFolio,
    DateTime ExpenseDateUtc,
    decimal SubtotalAmount,
    decimal VatAmount,
    decimal IepsAmount,
    decimal RetentionAmount,
    decimal TotalAmount,
    string Currency,
    decimal ExchangeRate,
    bool IsFacilidadesAdministrativasRmf,
    string? AttachmentFileName,
    string? AttachmentUrl,
    string? Notes
);

public record ReviewExpenseVoucherDto(
    string ReviewStatus, 
    string ReviewedBy,
    string? ObjectionReason
);

public record AdvanceLiquidationBalanceDto(
    int Id,
    int CompanyId,
    int TripAdvanceRequestId,
    int AssignmentOrderId,
    int OperatorEmployeeId,
    string OperatorName,
    decimal DisbursedAdvanceTotal,
    decimal FiscalVouchedTotal,
    decimal NonFiscalVouchedTotal,
    decimal TotalVouchedAmount,
    decimal NetBalanceDifference,
    string BalanceResolutionType,
    string SettlementAction,
    DateTime? SettledAtUtc,
    string? SettledBy,
    string Status,
    string? SettlementNotes
);

public record TripAdvanceDashboardSummaryDto(
    int ActiveAdvancesCount,
    decimal TotalDisbursedMonthAmount,
    decimal TotalVouchedMonthAmount,
    decimal PendingVouchersAmount,
    int OverdueVouchersCount,
    int DualAuthorizationsPendingCount
);
