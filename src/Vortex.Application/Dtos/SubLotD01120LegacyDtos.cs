using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record ActionPlanKanbanCardDto(
    int Id,
    int CompanyId,
    string Name,
    string Description,
    string Status,
    string SubStatus,
    bool StatusReg,
    DateTime CreatedAtUtc);

public record ActionPlanKanbanBoardDto(
    IReadOnlyList<ActionPlanKanbanCardDto> ToDevelop,
    IReadOnlyList<ActionPlanKanbanCardDto> Developing,
    IReadOnlyList<ActionPlanKanbanCardDto> Finished);

public record CreateActionPlanKanbanCardRequest(
    int CompanyId,
    string Name,
    string Description,
    string Status = "Por Desarrollar",
    string SubStatus = "",
    string? User = null);

public record TransitionActionPlanKanbanCardRequest(
    int CompanyId,
    int Id,
    string Direction,
    string? User = null);

public record FixedAssetTemplateBrowserRowDto(
    int Id,
    int CompanyId,
    string Code,
    string Description,
    string AssetType,
    decimal AnnualDepreciationRate,
    string AccountingTemplate,
    decimal OriginalAcquisitionCost,
    decimal ResidualValue,
    decimal AccumulatedDepreciation,
    decimal CurrentBookValue,
    bool StatusReg);

public record SaveFixedAssetTemplateRequest(
    int CompanyId,
    int Id,
    string Code,
    string Description,
    string AssetType,
    decimal AnnualDepreciationRate,
    string AccountingTemplate,
    decimal OriginalAcquisitionCost,
    decimal ResidualValue,
    decimal AccumulatedDepreciation,
    string? User = null);

public record IdleUnitWithoutTripRowDto(
    int Id,
    int CompanyId,
    int UnitId,
    int? TripId,
    string UnitEconomicNumber,
    int? OperatorId,
    string OperatorFullName,
    string UnitStatus,
    string Observations,
    int? YardId,
    string YardName,
    bool HideOperator,
    DateTime LastMovementAtUtc,
    bool CanEditUnitStatus);

public record IdleUnitLookupOptionDto(
    int Id,
    string Description);

public record SaveIdleUnitWithoutTripStatusRequest(
    int CompanyId,
    int UnitId,
    string UnitStatus,
    string Observations,
    int YardId,
    bool HasEditPermission = true,
    string? User = null);

public record ToggleHideOperatorIdleUnitRequest(
    int CompanyId,
    int UnitId,
    int? TripId,
    string? User = null);

public record IdleUnitWithoutTripExportDto(
    string FileName,
    IReadOnlyList<IdleUnitWithoutTripRowDto> Rows);

public record ExternalImportConceptOptionDto(
    int Id,
    string Description);

public record ExternalImportInvoiceConceptDetailDto(
    int Id,
    int CompanyId,
    int DetailId,
    int? InvoiceId,
    string InvoiceFolio,
    string InvoiceUuid,
    string SupplierOrClientName,
    DateTime EmissionDateUtc,
    int ConceptId,
    string ConceptDescription,
    decimal Subtotal,
    decimal TaxAmount,
    decimal TotalAmount,
    string Status);

public record BulkUpdateExternalImportConceptRequest(
    int CompanyId,
    int ConceptId,
    IReadOnlyList<int> DetailIds,
    string? User = null);

public record MassiveSalaryUploadTokenDto(
    string Token,
    string Description);

public record MassiveWorkerSalaryStagedItemDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string PayrollNumber,
    string OperatorName,
    decimal DailySalarySd,
    decimal IntegratedDailySalarySdi,
    decimal ContributionBaseSalarySbc,
    string UploadToken,
    string FileName,
    bool IsApplied,
    string Status);

public record StageWorkerSalaryRowInput(
    int EmployeeId,
    string PayrollNumber,
    decimal DailySalarySd,
    decimal IntegratedDailySalarySdi,
    decimal ContributionBaseSalarySbc,
    string? OperatorName = null);

public record StageMassiveWorkerSalariesRequest(
    int CompanyId,
    string FileName,
    IReadOnlyList<StageWorkerSalaryRowInput> Rows,
    string? Token = null,
    string? User = null);

public record StageMassiveWorkerSalariesResponse(
    int StatusCode,
    string Message,
    string Token,
    int StagedCount);

public record ApplyMassiveWorkerSalariesRequest(
    int CompanyId,
    string Token,
    IReadOnlyList<int>? SelectedIds = null,
    string? User = null);

public record ApplyMassiveWorkerSalariesResponse(
    int UpdatedCount,
    int TotalProcessed,
    string Message);

public record PayrollPeriodTypeOptionDto(
    int Id,
    string Name);

public record PayrollAccumulatedReportRowDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    int PeriodId,
    int PeriodTypeId,
    string PeriodTypeName,
    int IsFiscal,
    DateTime PeriodStartUtc,
    DateTime PeriodEndUtc,
    decimal TotalPayrollAmount,
    decimal ExemptPayrollAmount,
    decimal IsrWithheldAmount,
    string Status);

public record PayrollAccumulatedReportResponseDto(
    IReadOnlyList<PayrollAccumulatedReportRowDto> Rows,
    decimal TotalPayrollSum,
    decimal ExemptPayrollSum,
    decimal IsrWithheldSum,
    string FormattedTotalPayroll,
    string FormattedExemptPayroll,
    string FormattedIsrWithheld);
