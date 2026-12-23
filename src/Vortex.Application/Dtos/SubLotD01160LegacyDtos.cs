using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =================================================================================================
// L842: brwGastosExtraordinariosAutorizar.aspx
// =================================================================================================

public record ExtraordinaryExpenseApprovalLegacyDto(
    int Id,
    int CompanyId,
    int ExpenseConceptId,
    string ExpenseConceptName,
    string OriginCode,
    string OperatorName,
    string TripFolio,
    string UnitNumber,
    DateTime ExpenseDateUtc,
    decimal RequestedAmount,
    string Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc);

public record UpsertExtraordinaryExpenseApprovalLegacyRequest(
    int Id,
    int CompanyId,
    int ExpenseConceptId,
    string ExpenseConceptName,
    string OriginCode,
    string OperatorName,
    string TripFolio,
    string UnitNumber,
    DateTime ExpenseDateUtc,
    decimal RequestedAmount,
    string User = "SYSTEM");

public record AuthorizeExtraordinaryExpensesBatchLegacyRequest(
    int CompanyId,
    List<int> ExpenseIds,
    string User = "SYSTEM");

public record AuthorizeExtraordinaryExpensesBatchLegacyResultDto(
    int AuthorizedCount,
    int SkippedNonGcCount,
    decimal TotalAuthorizedAmount);

// =================================================================================================
// L843: brwGeneralHistoricoEntradasAlmacen.aspx
// =================================================================================================

public record WarehouseRecoveryEntryHistoryLegacyDto(
    int Id,
    int CompanyId,
    int WarehouseId,
    string WarehouseName,
    string ProductCode,
    string ArticleDescription,
    DateTime EntryDateUtc,
    decimal Quantity,
    decimal UnitPrice,
    decimal TotalCost,
    string AuthorizationStatus,
    string? AuthorizedBy);

public record UpsertWarehouseRecoveryEntryLegacyRequest(
    int Id,
    int CompanyId,
    int WarehouseId,
    string WarehouseName,
    string ProductCode,
    string ArticleDescription,
    DateTime EntryDateUtc,
    decimal Quantity,
    decimal UnitPrice,
    string User = "SYSTEM");

public record AuthorizeWarehouseRecoveryEntryLegacyRequest(
    int CompanyId,
    int EntryId,
    bool Approve,
    string User = "SYSTEM");

// =================================================================================================
// L844: brwGenerarReciboGatosExtraordinarios.aspx
// =================================================================================================

public record ExtraordinaryExpenseReceiptMasterLegacyDto(
    int Id,
    int CompanyId,
    int ExpenseTypeId,
    string ExpenseTypeName,
    string WorkerName,
    string LoadTag,
    DateTime ExpenseDateUtc,
    decimal Amount,
    string? ReceiptFolio,
    string? GeneratedBy,
    DateTime? GeneratedAtUtc);

public record UpsertExtraordinaryExpenseForReceiptLegacyRequest(
    int Id,
    int CompanyId,
    int ExpenseTypeId,
    string ExpenseTypeName,
    string WorkerName,
    string LoadTag,
    DateTime ExpenseDateUtc,
    decimal Amount);

public record GenerateExtraordinaryExpenseReceiptLegacyRequest(
    int CompanyId,
    List<int> ExpenseIds,
    string User = "SYSTEM");

public record GenerateExtraordinaryExpenseReceiptLegacyResultDto(
    string ReceiptFolio,
    int IncludedCount,
    decimal TotalReceiptAmount);

// =================================================================================================
// L845: brwGraficasDinamicas.aspx
// =================================================================================================

public record DynamicReportChartConfigLegacyDto(
    int Id,
    int CompanyId,
    int ReportGeneratorId,
    string ChartTitle,
    string ChartType,
    string Dimension,
    string XAxisColumns,
    string YAxisColumns,
    string JsonData,
    int OwnerUserId);

public record SaveDynamicReportChartConfigLegacyRequest(
    int Id,
    int CompanyId,
    int ReportGeneratorId,
    string ChartTitle,
    string ChartType,
    string Dimension,
    string XAxisColumns,
    string YAxisColumns,
    string JsonData,
    int OwnerUserId,
    string User = "SYSTEM");

// =================================================================================================
// L846: brwGraficasKPI.aspx
// =================================================================================================

public record ExecutiveKpiChartSeriesPointLegacyDto(
    int Id,
    string CategoryLabel,
    string SeriesName,
    decimal MetricValue,
    string CurrencyCode,
    string PeriodLabel,
    int DisplayOrder);

public record ExecutiveKpiChartBundleLegacyDto(
    string StoredProcedureKey,
    string ChartTitle,
    decimal TotalMetricValue,
    List<ExecutiveKpiChartSeriesPointLegacyDto> Points);

public record UpsertExecutiveKpiChartSeriesLegacyRequest(
    int Id,
    int CompanyId,
    string StoredProcedureKey,
    string ChartTitle,
    string CategoryLabel,
    string SeriesName,
    decimal MetricValue,
    string CurrencyCode,
    string PeriodLabel,
    int DisplayOrder);

// =================================================================================================
// L847: brwGraficasKPIUsuarios.aspx
// =================================================================================================

public record UserKpiChartCatalogItemLegacyDto(
    int KpiChartId,
    string KpiChartCode,
    string KpiChartName);

public record UserKpiChartAssignmentsResponseLegacyDto(
    int TargetUserId,
    string TargetUserName,
    string ProfileName,
    List<UserKpiChartCatalogItemLegacyDto> Universe,
    List<UserKpiChartCatalogItemLegacyDto> Assigned);

public record AssignKpiChartsToUserLegacyRequest(
    int CompanyId,
    int TargetUserId,
    string TargetUserName,
    string ProfileName,
    List<UserKpiChartCatalogItemLegacyDto> Charts,
    string User = "SYSTEM");

public record UnassignKpiChartsFromUserLegacyRequest(
    int CompanyId,
    int TargetUserId,
    List<int> KpiChartIds,
    string User = "SYSTEM");
