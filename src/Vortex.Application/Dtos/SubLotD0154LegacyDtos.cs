using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record SaveProductWarrantyLegacyRequest(
    int Id,
    int CompanyId,
    int ProductId,
    string ProductName,
    int? UnitId,
    string? UnitNumber,
    int? SupplierId,
    int MileageKm,
    DateTime? SendDateUtc,
    string Diagnosis,
    string Resolution,
    decimal CostMxn,
    string User = "SYSTEM"
);

public record ProductWarrantyLegacyDto(
    int Id,
    int CompanyId,
    int ProductId,
    string ProductName,
    int? UnitId,
    string UnitNumber,
    int? SupplierId,
    int MileageKm,
    DateTime SendDateUtc,
    string Diagnosis,
    string Resolution,
    decimal CostMxn,
    string Status
);

public record SaveMaintenanceWarrantyLegacyRequest(
    int Id,
    int CompanyId,
    int? UnitId,
    string UnitNumber,
    int? ServiceOrderId,
    DateTime? ClaimDateUtc,
    int? AgencyDealerId,
    string? AgencyDealerName,
    int? WarrantyVendorId,
    string? WarrantyVendorName,
    string FailureType,
    int? WarrantyFamilyId,
    string? WarrantyFamilyName,
    int? WarrantyTypeId,
    string? WarrantyTypeName,
    decimal RecoveredAmountMxn,
    string FailureDescription,
    int MileageKm,
    int? WarrantyMaxMileageKm,
    string User = "SYSTEM"
);

public record MaintenanceWarrantyPartItemLegacyDto(
    int Id,
    int WarrantyClaimId,
    int ArticleId,
    string ArticleDescription,
    int? UnitId,
    decimal Quantity,
    decimal UnitPrice,
    decimal LineTotal
);

public record SaveMaintenanceWarrantyPartLegacyRequest(
    int DetailId,
    int CompanyId,
    int WarrantyClaimId,
    int ArticleId,
    string ArticleDescription,
    int? UnitId,
    decimal Quantity,
    decimal UnitPrice,
    string User = "SYSTEM"
);

public record MaintenanceWarrantyLegacyDto(
    int Id,
    int CompanyId,
    int? UnitId,
    string UnitNumber,
    int? ServiceOrderId,
    DateTime ClaimDateUtc,
    int? AgencyDealerId,
    string AgencyDealerName,
    int? WarrantyVendorId,
    string WarrantyVendorName,
    string FailureType,
    int? WarrantyFamilyId,
    string WarrantyFamilyName,
    int? WarrantyTypeId,
    string WarrantyTypeName,
    decimal RecoveredAmountMxn,
    string FailureDescription,
    int MileageKm,
    int? WarrantyMaxMileageKm,
    string Status,
    IReadOnlyList<MaintenanceWarrantyPartItemLegacyDto> Parts
);

public record UnitActiveWarrantyAlertDto(
    int WarrantyId,
    string Description,
    int CurrentOdometerKm,
    int MaxWarrantyKm,
    bool IsOverMileageLimit,
    string HighlightColor
);

public record SaveYardExpenseConceptLegacyRequest(
    int Id,
    int CompanyId,
    string ConceptName,
    string ConceptType,
    string? AccountingAccountCode,
    bool IsOperatorAccountingAccount,
    int? OperatorAccountTypeId,
    string? OperatorAccountTypeName,
    string User = "SYSTEM"
);

public record YardExpenseConceptLegacyDto(
    int Id,
    int CompanyId,
    string ConceptName,
    string ConceptType,
    bool IsIncome,
    string? AccountingAccountCode,
    bool IsOperatorAccountingAccount,
    int? OperatorAccountTypeId,
    string? OperatorAccountTypeName,
    bool IsActive
);

public record SaveLegacyPettyCashCategoryRequest(
    int Id,
    int CompanyId,
    string Code,
    string Concept,
    string? AccountingAccount,
    string? AccountingConcept,
    bool IsActive = true,
    string User = "SYSTEM"
);

public record LegacyPettyCashCategoryDto(
    int Id,
    int CompanyId,
    string Code,
    string Concept,
    string AccountingAccount,
    string AccountingConcept,
    bool IsActive
);

public record SaveExpenseConceptCapCatalogRequest(
    int Id,
    int CompanyId,
    string ConceptCode,
    string ConceptName,
    decimal MaxSingleAmountMxn,
    decimal DailyOrPeriodConceptCapMxn,
    bool RequiresTripAssignment,
    bool RequiresOperatorCharge,
    bool AllowsChargeToOperatorToggle,
    bool AllowsArticulatedTeamSplit
);

public record ExpenseConceptCapCatalogDto(
    int Id,
    int CompanyId,
    string ConceptCode,
    string ConceptName,
    decimal MaxSingleAmountMxn,
    decimal DailyOrPeriodConceptCapMxn,
    bool RequiresTripAssignment,
    bool RequiresOperatorCharge,
    bool AllowsChargeToOperatorToggle,
    bool AllowsArticulatedTeamSplit,
    bool IsActive
);

public record SaveTravelExpenseComplementLegacyRequest(
    int Id,
    int CompanyId,
    int DriverTravelAdvanceId,
    int OperatorId,
    int ExpenseConceptId,
    int? AssignmentOrderId,
    string? TripBitacoraFolio,
    bool IsWithoutBitacoraAuthorized,
    bool ChargeToOperator,
    bool IsArticulatedTeamExpense,
    int? TeamPartnerOperatorId,
    decimal AmountMxn,
    string? DocumentFolio,
    string Observations,
    string? PaymentFrequency,
    string User = "SYSTEM"
);

public record TravelExpenseComplementLegacyDto(
    int Id,
    int CompanyId,
    int DriverTravelAdvanceId,
    int OperatorId,
    int ExpenseConceptId,
    string ConceptName,
    int? AssignmentOrderId,
    string? TripBitacoraFolio,
    bool IsWithoutBitacoraAuthorized,
    bool ChargeToOperator,
    bool IsArticulatedTeamExpense,
    int? TeamPartnerOperatorId,
    decimal AmountMxn,
    string DocumentFolio,
    string Observations,
    string LegacyStatus,
    decimal PaidAmountMxn,
    string? PaymentFrequency,
    string Message
);

public record TravelExpenseComplementsSummaryDto(
    decimal PagadoTotal,
    decimal PendienteTotal,
    decimal AutorizadoTotal,
    decimal EliminadoTotal,
    IReadOnlyList<TravelExpenseComplementLegacyDto> Items
);
