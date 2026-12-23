using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record CreateTripSettlementMasterRequest(
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string VehiclePlate,
    string VehicleEconomicNumber,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    DateTime TripStartDateUtc,
    DateTime TripEndDateUtc,
    decimal LoadedDistanceKm,
    decimal EmptyDistanceKm,
    decimal GrossFreightBilledAmount,
    decimal CommissionPercentage,
    decimal FuelEfficiencyKmPerLiter,
    string Observations,
    List<CreateTripSettlementExpenseRequest> Expenses,
    List<CreateTripSettlementBonusRequest> Bonuses
);

public record CreateTripSettlementExpenseRequest(
    SettlementExpenseCategory Category,
    string Description,
    decimal Amount,
    string ReferenceDocument,
    bool IsDeductibleFromPayroll,
    string Justification
);

public record CreateTripSettlementBonusRequest(
    PerformanceBonusType BonusType,
    string Description,
    decimal CalculatedKpiValue,
    decimal TargetKpiValue,
    decimal BonusAmount
);

public record AuthorizeTripSettlementRequest(
    string FirstAuthorizerName,
    string SecondAuthorizerName,
    string Observations
);

public record RequestSettlementReopeningRequest(
    string ReasonForChange,
    decimal ProposedNewNetPayable,
    string RequestedByUsername,
    string DirectorApprovalSignature
);

public record TripSettlementMasterDto(
    int Id,
    int CompanyId,
    string Folio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string VehiclePlate,
    string VehicleEconomicNumber,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    DateTime SettlementDateUtc,
    DateTime TripStartDateUtc,
    DateTime TripEndDateUtc,
    decimal LoadedDistanceKm,
    decimal EmptyDistanceKm,
    decimal TotalDistanceKm,
    decimal GrossFreightBilledAmount,
    decimal CommissionPercentage,
    decimal CommissionAmount,
    decimal EmptyKmEarningsAmount,
    decimal TotalBonusesAmount,
    decimal TotalPerceptionsAmount,
    decimal TotalAdvancesDeductedAmount,
    decimal TotalExpensesDeductedAmount,
    decimal FuelExcessDeductionAmount,
    decimal TotalDeductionsAmount,
    decimal NetPayableAmount,
    TripSettlementStatus Status,
    bool RequiresDualAuthorization,
    string FirstAuthorizerName,
    string SecondAuthorizerName,
    DateTime? AuthorizedAtUtc,
    string DigitalSealSha256,
    string Observations,
    List<TripSettlementExpenseDetailDto> Expenses,
    List<TripSettlementBonusItemDto> Bonuses
);

public record TripSettlementExpenseDetailDto(
    int Id,
    SettlementExpenseCategory Category,
    string Description,
    decimal Amount,
    string ReferenceDocument,
    bool IsDeductibleFromPayroll,
    string Justification
);

public record TripSettlementBonusItemDto(
    int Id,
    PerformanceBonusType BonusType,
    string Description,
    decimal CalculatedKpiValue,
    decimal TargetKpiValue,
    decimal BonusAmount,
    bool IsApproved
);

public record CreatePartnerSettlementRequest(
    int PartnerVendorId,
    string PartnerRfc,
    string PartnerTradeName,
    string AssignedTractorPlate,
    DateTime PeriodStartDateUtc,
    DateTime PeriodEndDateUtc,
    decimal ManagementFeePercentage,
    string Observations,
    List<CreatePartnerSettlementTripRequest> Trips,
    List<CreatePartnerSettlementExpenseRequest> Expenses
);

public record CreatePartnerSettlementTripRequest(
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    string RouteOrigin,
    string RouteDestination,
    decimal DistanceKm,
    decimal FreightBilledAmount
);

public record CreatePartnerSettlementExpenseRequest(
    string ConceptCode,
    string Description,
    decimal Amount,
    string ReferenceInvoiceFolio
);

public record AuthorizePartnerSettlementRequest(
    string FirstAuthorizerName,
    string SecondAuthorizerName,
    string Observations
);

public record PartnerSettlementMasterDto(
    int Id,
    int CompanyId,
    string Folio,
    int PartnerVendorId,
    string PartnerRfc,
    string PartnerTradeName,
    string AssignedTractorPlate,
    DateTime SettlementDateUtc,
    DateTime PeriodStartDateUtc,
    DateTime PeriodEndDateUtc,
    decimal GrossFreightAmount,
    decimal ManagementFeePercentage,
    decimal ManagementFeeAmount,
    decimal TaxRetainedIvaAmount,
    decimal TaxRetainedIsrAmount,
    decimal SubtotalPartnerEarnings,
    decimal TotalFuelDeductionsAmount,
    decimal TotalTollsDeductionsAmount,
    decimal TotalInsuranceAndMaintenanceDeductions,
    decimal TotalPartnerDeductionsAmount,
    decimal NetPayableToPartner,
    PartnerSettlementStatus Status,
    string FirstAuthorizerName,
    string SecondAuthorizerName,
    DateTime? AuthorizedAtUtc,
    string DigitalSealSha256,
    string Observations,
    List<PartnerSettlementTripDetailDto> TripItems,
    List<PartnerSettlementExpenseDetailDto> PartnerExpenses
);

public record PartnerSettlementTripDetailDto(
    int Id,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    string RouteOrigin,
    string RouteDestination,
    decimal DistanceKm,
    decimal FreightBilledAmount,
    decimal ManagementFeeAmount,
    decimal NetTripCredit
);

public record PartnerSettlementExpenseDetailDto(
    int Id,
    string ConceptCode,
    string Description,
    decimal Amount,
    string ReferenceInvoiceFolio
);

public record TripSettlementDashboardSummaryDto(
    int TotalSettlementsCount,
    decimal TotalGrossFreightBilled,
    decimal TotalCommissionsPaid,
    decimal TotalBonusesPaid,
    decimal TotalDeductionsRetained,
    decimal TotalNetDisbursed,
    int PendingAuthorizationsCount,
    int PartnerSettlementsCount,
    decimal TotalPartnerNetPaid
);
