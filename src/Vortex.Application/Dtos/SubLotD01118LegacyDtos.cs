using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record TravelExpenseConceptOptionLegacyDto(
    int Id,
    string Name,
    bool IsActive);

public record UserTrafficExpenseAuthorizationFilterLegacyDto(
    int CompanyId,
    string? ExpenseConcept,
    string? StatusFilter,
    string? TripBitacoraFolio,
    string? OperatorSearch,
    string? UnitCode,
    DateTime? FromDateUtc,
    DateTime? ToDateUtc,
    string? CurrentUser);

public record UserTrafficExpenseAuthorizationRowLegacyDto(
    int Id,
    string OriginCode,
    int ItemNumber,
    string ExpenseConcept,
    int OperatorId,
    string OperatorName,
    string TripBitacoraFolio,
    string UnitCode,
    decimal Amount,
    DateTime ExpenseDateUtc,
    string Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    DateTime? DepositDateUtc,
    string DepositFolio,
    int? LayoutNumber,
    bool IsCritical,
    bool IsCriticalBold,
    string Observations,
    string DetailedObservations,
    int? SettlementReceiptId,
    int? DepositId,
    string AuthorizationToken);

public record UserTrafficExpenseSelectionItemDto(
    int Id,
    string OriginCode,
    bool IsCritical);

public record GenerateUserTrafficExpenseAuthorizationLegacyRequest(
    int CompanyId,
    string CurrentFilterStatus,
    IReadOnlyList<UserTrafficExpenseSelectionItemDto> Items,
    string User);

public record UserTrafficExpenseGenerationResultLegacyDto(
    int ProcessedCount,
    string AuthorizationToken,
    string Message);

public record SettlementModificationAuthorizationRowLegacyDto(
    int Id,
    int CompanyId,
    int SettlementId,
    int OperatorId,
    string OperatorFullName,
    int ConceptId,
    string ConceptDescription,
    bool IsSelected,
    decimal OriginalAmount,
    decimal ModifiedAmount,
    string Comments,
    string Status,
    int? AuthorizedByUserId,
    string? AuthorizedByUserName,
    DateTime? AuthorizedAtUtc,
    string CreatedBy,
    DateTime CreatedAtUtc);

public record CreateSettlementModificationAuthorizationLegacyRequest(
    int CompanyId,
    int SettlementId,
    int OperatorId,
    string OperatorFullName,
    int ConceptId,
    string ConceptDescription,
    bool IsSelected,
    decimal OriginalAmount,
    decimal ModifiedAmount,
    string Comments,
    string User);

public record ResolveSettlementModificationAuthorizationLegacyRequest(
    int CompanyId,
    int Id,
    string Status,
    int? AuthorizedByUserId,
    string User);

public record PartnerSettlementOperatingBaseOptionDto(
    int Id,
    string Code,
    string Description);

public record PartnerSettlementAuthorizationSearchFilterDto(
    int CompanyId,
    int? SettlementId,
    int? PartnerId,
    string? PartnerName,
    string? BaseName,
    string? CreatedByUser,
    string? StatusFilter,
    DateTime? FromDateUtc,
    DateTime? ToDateUtc,
    string? TripBitacoras);

public record PartnerSettlementAuthorizationRowLegacyDto(
    int Id,
    string BaseName,
    int PartnerId,
    string PartnerName,
    DateTime SettlementDateUtc,
    string Status,
    decimal PartnerBalance,
    string Concept,
    string TripBitacoras,
    string CreatedBy,
    DateTime CreatedAtUtc,
    bool CanSelect,
    bool CanDeauthorize,
    string ReceiptViewerUrl);

public record SavePartnerSettlementAuthorizationRecordLegacyRequest(
    int CompanyId,
    int BaseId,
    string BaseName,
    int PartnerId,
    string PartnerName,
    DateTime SettlementDateUtc,
    decimal PartnerBalance,
    string Concept,
    string TripBitacoras,
    string User);

public record AuthorizePartnerSettlementsBatchLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> SettlementIds,
    string User);

public record DeauthorizePartnerSettlementByIdLegacyRequest(
    int CompanyId,
    int SettlementId,
    string User);

public record PartnerSettlementBatchAuthorizationResultDto(
    int AuthorizedCount,
    string Message);

public record WorkerTerminationRequestRowLegacyDto(
    int Id,
    int CompanyId,
    int? EmployeeTerminationRequestId,
    int RequesterEmployeeId,
    string RequesterEmployeeName,
    int TargetEmployeeId,
    string TargetEmployeeName,
    string Observations,
    string Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    bool CanDelete,
    DateTime CreatedAtUtc);

public record BatchWorkerTerminationRequestLegacyDto(
    int CompanyId,
    IReadOnlyList<int> RequestIds,
    string User);

public record DeleteSingleWorkerTerminationRequestLegacyDto(
    int CompanyId,
    int Id,
    string User);

public record WorkerTerminationBatchActionResultLegacyDto(
    int ProcessedCount,
    string Message);

public record PrintableBitacoraLegItemLegacyDto(
    int Id,
    int SequenceOrder,
    string RouteName,
    string MovementType,
    string MovementTypeCode,
    decimal Kilometers);

public record PrintableBitacoraConceptItemLegacyDto(
    int Id,
    string ConceptName,
    decimal Amount,
    string ItemStatus);

public record PrintableBitacoraServiceOrderLegacyDto(
    int Id,
    string CustomerName);

public record PrintableTripBitacoraLegacyDto(
    int AssignmentOrderId,
    string BitacoraFolio,
    string UnitCode,
    string OperatorName,
    string HelperName,
    bool ShowHelperSection,
    DateTime? TripStartDateUtc,
    DateTime? TripEndDateUtc,
    decimal DieselLiters,
    decimal TotalLoadedKilometers,
    decimal TotalEmptyKilometers,
    decimal TotalOperatorPerceptions,
    decimal TotalOperatorExpenses,
    decimal TotalHelperPerceptions,
    decimal TotalHelperExpenses,
    IReadOnlyList<PrintableBitacoraLegItemLegacyDto> Legs,
    IReadOnlyList<PrintableBitacoraConceptItemLegacyDto> OperatorPerceptions,
    IReadOnlyList<PrintableBitacoraConceptItemLegacyDto> OperatorExpenses,
    IReadOnlyList<PrintableBitacoraConceptItemLegacyDto> HelperPerceptions,
    IReadOnlyList<PrintableBitacoraConceptItemLegacyDto> HelperExpenses,
    IReadOnlyList<PrintableBitacoraServiceOrderLegacyDto> ServiceOrders);

public record PrintableBitacoraItemInputDto(
    string ItemCategory,
    int SequenceOrder,
    string RouteOrConcept,
    string MovementType,
    string MovementTypeCode,
    decimal Kilometers,
    decimal Amount,
    string ItemStatus,
    string ServiceOrderCustomer);

public record SavePrintableTripBitacoraLegacyRequest(
    int CompanyId,
    int AssignmentOrderId,
    string BitacoraFolio,
    string UnitCode,
    string OperatorName,
    string HelperName,
    DateTime? TripStartDateUtc,
    DateTime? TripEndDateUtc,
    decimal DieselLiters,
    IReadOnlyList<PrintableBitacoraItemInputDto> Items,
    string User);

public record DistributorMapMarkerLegacyDto(
    int Id,
    string Code,
    string Name,
    decimal Latitude,
    decimal Longitude,
    string SourceType,
    string PopupTitle);
