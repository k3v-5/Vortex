using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record ValidationRuleExtendedLegacyDto(
    int RuleId,
    int CompanyId,
    string WorkflowArea,
    string RuleCode,
    string RuleName,
    string Behavior,
    bool IsActiveForCompany,
    string ConditionExpression,
    string ErrorMessage,
    string RuleKind,
    string CallSite,
    string MenuOption,
    string ModuleName,
    bool IsCompanyParameter,
    string CompanyParameterField,
    string CompanyParameterName,
    string CompanyParameterDataType,
    string CompanyParameterValue,
    bool IsParameterized);

public record CustomScreenValidationLegacyDto(
    int Id,
    int CompanyId,
    string Component,
    string Module,
    string SubModule,
    bool IsVisible,
    bool CanModify,
    string Status);

public record CompanyDynamicValidationFlagLegacyDto(
    int Id,
    int CompanyId,
    string FlagFieldName,
    string RuleCode,
    string Description,
    bool IsEnabled,
    string MenuOption,
    string CallSite);

public record ActiveValidationsPanelLegacyDto(
    int CompanyId,
    bool IsAdminMode,
    IReadOnlyList<ValidationRuleExtendedLegacyDto> ValidationRules,
    IReadOnlyList<ValidationRuleExtendedLegacyDto> WarningRules,
    IReadOnlyList<ValidationRuleExtendedLegacyDto> CompanyParameterizedRules,
    IReadOnlyList<CompanyDynamicValidationFlagLegacyDto> CompanyConfigFlags,
    IReadOnlyList<CustomScreenValidationLegacyDto> CustomScreenRules);

public record ValidationRuleToggleItemDto(
    string RuleCode,
    bool IsActive);

public record SaveValidationRuleBatchStatusLegacyRequest(
    int CompanyId,
    string? RuleKind,
    IReadOnlyList<ValidationRuleToggleItemDto> Items,
    string? ActorUser);

public record UpdateCompanyParameterRuleValueLegacyRequest(
    int CompanyId,
    int ValidationRuleId,
    string ParameterValue,
    string? ActorUser);

public record ToggleCompanyConfigFlagLegacyRequest(
    int CompanyId,
    string FlagFieldName,
    bool IsEnabled,
    string? Description,
    string? RuleCode,
    string? ActorUser);

public record UpdateCustomScreenValidationLegacyRequest(
    int CompanyId,
    int? Id,
    string Component,
    string Module,
    string SubModule,
    bool IsVisible,
    bool CanModify,
    string? ActorUser);

public record SetUserValidationOverrideLegacyRequest(
    int CompanyId,
    string Username,
    string RuleCode,
    string? RuleDescription,
    bool IsEnabled,
    string? ActorUser);

public record EvaluateValidationRuleLegacyRequest(
    int CompanyId,
    string RuleCode,
    string? Username = null,
    string? RuleKind = null);

public record ValidationRuleEvaluationResultDto(
    string RuleCode,
    bool IsActive,
    string ParameterValue,
    string Behavior,
    int ResponseCode,
    string Message);

public record CustomerCreditValidationRuleDto(
    int Id,
    int CompanyId,
    string RuleName,
    string Description,
    string SqlFunctionName,
    string ApplicableComponent,
    string Status);

public record SaveCustomerCreditValidationRuleRequest(
    int Id,
    int CompanyId,
    string RuleName,
    string Description,
    string SqlFunctionName,
    string ApplicableComponent,
    string? ActorUser);

public record AssignCustomerValidationRuleRequest(
    int CompanyId,
    int CustomerId,
    int ValidationCatalogId,
    int? DocumentTypeId,
    string? Status,
    string? ActorUser);

public record CustomerValidationRuleAssignmentDto(
    int Id,
    int CompanyId,
    int CustomerId,
    int ValidationCatalogId,
    string RuleName,
    int? DocumentTypeId,
    string Status);

public record ValidateCustomerCreditControlLegacyRequest(
    int CompanyId,
    int CustomerId,
    int? AgreementId,
    int OrderReplicationCount = 1,
    decimal? OrderAmountOverride = null,
    string? Username = null);

public record CustomerCreditControlCheckLegacyDto(
    bool IsAllowed,
    int ResultCode,
    bool RuleBypassed,
    int OverdueInvoicesCount,
    decimal OverdueAmount,
    decimal CreditLimit,
    decimal CurrentBalance,
    decimal ProjectedOrderAmount,
    decimal AvailableCredit,
    string Message);

public record TravelExpenseReasonLegacyDto(
    int Id,
    int CompanyId,
    string Description,
    bool RequiresUnitSelection,
    bool IsActive);

public record SaveTravelExpenseReasonLegacyRequest(
    int Id,
    int CompanyId,
    string Description,
    bool RequiresUnitSelection,
    string? ActorUser);

public record TravelExpenseCompanionLegacyDto(
    int Id,
    int TravelExpenseAdvanceId,
    int CompanionEmployeeId,
    string CompanionFullName,
    string Status);

public record TravelExpenseButtonPermissionsDto(
    bool CanSave,
    bool CanDelete,
    bool CanSendToReview,
    bool CanManageCompanions);

public record TravelExpenseLegacyRequestDto(
    int AdvanceId,
    int CompanyId,
    string Folio,
    int EmployeeId,
    string EmployeeFullName,
    DateTime RequestDateUtc,
    DateTime EstimatedReturnDateUtc,
    int ReasonId,
    string ReasonDescription,
    string DestinationCity,
    int? DestinationStateId,
    string DestinationStateName,
    int? UnitId,
    string VehicleUnitCode,
    bool UsesCompanyVehicle,
    string VehicleTypeCode,
    int VehicleSelectionMode,
    bool IsReimbursement,
    decimal RequestedAmount,
    string PolicyConceptText,
    string Notes,
    string LegacyStatusLabel,
    DateTime? SentToReviewAtUtc,
    TravelExpenseButtonPermissionsDto Permissions,
    IReadOnlyList<TravelExpenseCompanionLegacyDto> Companions);

public record SaveTravelExpenseLegacyRequest(
    int Id,
    int CompanyId,
    int EmployeeId,
    DateTime RequestDateUtc,
    DateTime EstimatedReturnDateUtc,
    int ReasonId,
    string DestinationCity,
    int? DestinationStateId,
    string? DestinationStateName,
    int? UnitId,
    string? VehicleUnitCode,
    bool UsesCompanyVehicle,
    string? VehicleTypeCode,
    int VehicleSelectionMode,
    bool IsReimbursement,
    decimal RequestedAmount,
    string? PolicyConceptText,
    string? Notes,
    string? ActorUser);

public record AddTravelExpenseCompanionLegacyRequest(
    int CompanyId,
    int TravelExpenseAdvanceId,
    int CompanionEmployeeId,
    string? ActorUser);

public record SendTravelExpenseToReviewResultDto(
    int AdvanceId,
    string Folio,
    string PreviousStatus,
    string NewStatus,
    DateTime SentAtUtc,
    string NotificationSummary);
