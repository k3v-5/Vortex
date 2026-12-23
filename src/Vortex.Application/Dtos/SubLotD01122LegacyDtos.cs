using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =========================================================================
// 1. brwagenteia (Asistente IA Corporativo & Historial ChatPrint)
// =========================================================================

public record CreateOrResumeAiAgentSessionRequest(
    int CompanyId,
    string? OriginScreen,
    string? ThreadId,
    string? User);

public record AiAgentChatMessageDto(
    int Id,
    int SessionId,
    string Role,
    string RawContent,
    string CleanedContent,
    string DirectiveType,
    string? AttachmentFileName,
    string? AttachmentFileUrl,
    DateTime CreatedAtUtc,
    string ActorUser);

public record AiAgentChatSessionDto(
    int Id,
    int CompanyId,
    string OriginScreen,
    string ThreadId,
    string Status,
    IReadOnlyList<AiAgentChatMessageDto> Messages);

public record SendAiAgentMessageRequest(
    int CompanyId,
    int SessionId,
    string MessageText,
    string? SimulatedAssistantOutput,
    string? AttachmentFileName,
    string? AttachmentFileUrl,
    string? User);

public record SendAiAgentMessageResponseDto(
    int SessionId,
    AiAgentChatMessageDto UserMessage,
    AiAgentChatMessageDto AssistantMessage,
    IReadOnlyList<AiAgentChatMessageDto> History);

public record ClearAiAgentChatRequest(
    int CompanyId,
    string? User);

// =========================================================================
// 2. brwAgrupacionConceptosApoyoConveniosLiquidados & brwAgrupacionConceptosLiquidados
// =========================================================================

public record SettledConceptOptionDto(
    string ConceptCode,
    string ConceptName,
    string MovementType);

public record SettledConceptSupportRowDto(
    int Id,
    int CompanyId,
    string ConceptCode,
    string ConceptName,
    string MovementType,
    DateTime SettlementDateUtc,
    string OperatorName,
    string UnionSupportName,
    string SupportBeneficiary,
    string AgreementName,
    decimal DeductionAmount,
    decimal SupportAmount,
    decimal PerceptionAmount,
    decimal TotalAmount);

public record SettledConceptsReportResponseDto(
    int TotalRecords,
    decimal TotalDeductionAmount,
    decimal TotalSupportAmount,
    decimal TotalPerceptionAmount,
    decimal TotalAmount,
    string TotalDeductionFormatted,
    string TotalSupportFormatted,
    string TotalAmountFormatted,
    IReadOnlyList<SettledConceptSupportRowDto> Rows);

public record SettledConceptsExportDto(
    string FileName,
    int TotalRecords,
    string TotalAmountFormatted,
    IReadOnlyList<SettledConceptSupportRowDto> Rows);

// =========================================================================
// 3. brwAjusteAnual
// =========================================================================

public record AnnualAdjustmentCauseOptionDto(
    int Code,
    string Name);

public record AnnualAdjustmentCatalogsDto(
    IReadOnlyList<int> FiscalYears,
    IReadOnlyList<AnnualAdjustmentCauseOptionDto> Causes);

public record AnnualAdjustmentRowDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int EmployeeId,
    string EmployeeCode,
    string EmployeeName,
    string PayrollNumber,
    bool AppliesCalculation,
    int? NoAdjustmentCauseCode,
    string? NoAdjustmentCauseName,
    int PaidDays,
    int WorkedDays,
    string Status,
    decimal TotalIncome,
    decimal AccumulatedTaxableBase,
    decimal ProjectedTaxableBase,
    decimal Art152Tax,
    decimal ApplicableSubsidy,
    decimal AccumulatedSubsidy,
    decimal AnnualTax,
    decimal WithheldTax,
    decimal BalancePayable,
    decimal BalanceCreditable,
    decimal FinalTaxPayable,
    decimal FinalTaxCreditable,
    decimal NetSettlementBalance);

public record AnnualAdjustmentRecalcRequest(
    int CompanyId,
    int FiscalYear,
    string? User);

public record UpdateAnnualAdjustmentAppliesRequest(
    int CompanyId,
    bool AppliesCalculation,
    string? User);

public record UpdateAnnualAdjustmentCauseRequest(
    int CompanyId,
    int CauseCode,
    string? User);

public record UpdateAnnualAdjustmentTaxableBaseRequest(
    int CompanyId,
    decimal TaxableBaseAmount,
    string? User);

public record AnnualAdjustmentExportDto(
    string FileName,
    int FiscalYear,
    int TotalRecords,
    decimal TotalTaxPayable,
    decimal TotalTaxCreditable,
    IReadOnlyList<AnnualAdjustmentRowDto> Rows);

// =========================================================================
// 4. brwAjustesAlmacen
// =========================================================================

public record WarehouseAdjustmentProductRowDto(
    int Id,
    int CompanyId,
    string Code,
    string Description,
    string UnitOfMeasure,
    string CurrencyCode,
    decimal UnitPrice,
    bool IsAuthorized,
    string? AuthorizerName,
    bool IsActive);

public record WarehouseProductAuthorizationRequest(
    int CompanyId,
    string? User);

public record WarehouseProductAuthorizationResultDto(
    int ProductId,
    string Code,
    bool IsAuthorized,
    string? AuthorizerName,
    string Message);
