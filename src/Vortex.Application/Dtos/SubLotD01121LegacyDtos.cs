using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =========================================================================
// 1. brwAcumuladoNominaListaRaya & brwAcumuladoNominaTimbradoListaRaya
// =========================================================================

public record ListaRayaSelectOptionDto(
    int Id,
    string Code,
    string Name);

public record ListaRayaCatalogsResponseDto(
    IReadOnlyList<ListaRayaSelectOptionDto> Companies,
    IReadOnlyList<ListaRayaSelectOptionDto> PayrollCatalogs,
    IReadOnlyList<ListaRayaSelectOptionDto> PaymentAccounts,
    IReadOnlyList<ListaRayaSelectOptionDto> PeriodTypes);

public record ListaRayaAccumulatedFilterRequest(
    int CompanyId,
    DateTime? StartDate,
    DateTime? EndDate,
    string? PayrollNumber,
    string? OperatorName,
    string? Status,
    string? Rfc,
    int? PayrollCatalogId,
    int? FiscalScheme,
    string? FiscalAccountCode,
    string? NonFiscalAccountCode,
    int? PeriodFromId,
    int? PeriodToId,
    int? PeriodTypeId);

public record ListaRayaAccumulatedRowDto(
    int Id,
    int CompanyId,
    int? PayrollCatalogId,
    string PayrollCatalogName,
    string PayrollNumber,
    int PeriodNumber,
    int PeriodTypeId,
    string PeriodTypeName,
    DateTime PeriodDate,
    string OperatorName,
    string Rfc,
    string Status,
    bool IsFiscal,
    string? FiscalAccountCode,
    string? NonFiscalAccountCode,
    bool IsStamped,
    string? StampUuid,
    decimal BaseSalaryAmount,
    decimal OtherPerceptionsAmount,
    decimal TotalPerceptions,
    decimal TotalDeductions,
    decimal NetPayAmount);

public record ListaRayaAccumulatedReportResponseDto(
    bool StampedOnly,
    int TotalRecords,
    decimal TotalBaseSalary,
    decimal TotalOtherPerceptions,
    decimal TotalPerceptions,
    decimal TotalDeductions,
    decimal TotalNetPay,
    string TotalPerceptionsFormatted,
    string TotalDeductionsFormatted,
    string TotalNetPayFormatted,
    IReadOnlyList<ListaRayaAccumulatedRowDto> Rows);

// =========================================================================
// 2. brwAddendasMasivas
// =========================================================================

public record MassiveAddendaOptionDto(
    int Id,
    int CompanyId,
    string AddendaCode,
    string AddendaName,
    string TemplateFileName,
    bool IsInterfactura,
    bool ShowInterfacturaPendingReport,
    int DisplayOrder,
    bool IsDefault);

public record MassiveAddendaColumnRuleDto(
    int Id,
    string ColumnLetter,
    string ColumnHeader,
    string DataTypeRule,
    bool IsRequired,
    int ColumnOrder);

public record MassiveAddendaTemplateMetadataDto(
    int TemplateConfigId,
    string AddendaCode,
    string AddendaName,
    string TemplateFileName,
    string DownloadPath,
    bool ShowInterfacturaPendingReport,
    IReadOnlyList<MassiveAddendaColumnRuleDto> ColumnRules);

public record MassiveAddendaUploadRowRequest(
    string FiscalUuid,
    IReadOnlyDictionary<string, string?> Cells,
    string? LineItemCode = null,
    string? BusinessUnit = null,
    string? ContraRecibo = null,
    string? PurchaseOrder = null);

public record ProcessMassiveAddendaUploadRequest(
    int CompanyId,
    int TemplateConfigId,
    int ClientId,
    int ColumnsCount,
    string? User,
    IReadOnlyList<MassiveAddendaUploadRowRequest> Rows);

public record MassiveAddendaRowValidationDto(
    int RowIndex,
    string FiscalUuid,
    string ValidationStatus,
    string Message);

public record ProcessMassiveAddendaUploadResponseDto(
    int BatchExecutionId,
    int TotalRows,
    int AppliedRows,
    string Message,
    IReadOnlyList<MassiveAddendaRowValidationDto> RowResults);

public record InterfacturaPendingInvoiceRowDto(
    int LineId,
    string Factura,
    string Serie,
    string Folio,
    string? Partida,
    string? Un,
    string? ContraRecibo,
    string? OrdenDeCompra);

// =========================================================================
// 3. brwAdmGruposGraficas
// =========================================================================

public record GraphicGroupAdminDto(
    int Id,
    int CompanyId,
    string GroupCode,
    string Name,
    string OperationalArea,
    string Description,
    int DisplayOrder,
    bool IsActive);

public record SaveGraphicGroupAdminRequest(
    int CompanyId,
    int? Id,
    string Name,
    string? Description,
    string? OperationalArea,
    bool IsActive,
    string? User);

public record KpiChartCatalogItemDto(
    int Id,
    int CompanyId,
    string ChartCode,
    string ChartName,
    string ChartType,
    string Description,
    bool IsActive);

public record GraphicGroupDualListDto(
    int GroupId,
    IReadOnlyList<KpiChartCatalogItemDto> UniverseCharts,
    IReadOnlyList<KpiChartCatalogItemDto> AssignedCharts);

public record BatchGraphicGroupAssignmentRequest(
    int CompanyId,
    int GroupId,
    IReadOnlyList<int> ChartIds,
    string? User);

public record GraphicAssignmentItemResultDto(
    int ChartId,
    string ChartCode,
    string ChartName,
    int StatusCode,
    string Status,
    string Message);

public record BatchGraphicGroupAssignmentResponseDto(
    int GroupId,
    int ProcessedSuccessCount,
    int TotalAttempted,
    string SummaryMessage,
    IReadOnlyList<GraphicAssignmentItemResultDto> Results);

// =========================================================================
// 4. brwAdministracionPeriodosContables & brwAdministracionPeriodosContablesModulo
// =========================================================================

public record AccountingPeriodAdminSummaryRowDto(
    int PeriodId,
    int FiscalYear,
    int PeriodNumber,
    DateTime PeriodEndDate,
    string Status,
    int PolizasDr,
    int PolizasIn,
    int PolizasEg,
    int Aplicadas,
    int Canceladas,
    int PendientesDeAplicar,
    int EnProceso,
    int NumeroCuentasCentros,
    string? NextPeriodStatus,
    int? NextFiscalYear,
    string? ModifiedBy,
    DateTime? ModifiedAtUtc,
    string? RecalculatedBy,
    DateTime? RecalculatedAtUtc);

public record AccountingPeriodsAdminGridResponseDto(
    int FiscalYear,
    int TotalPolizasDr,
    int TotalPolizasIn,
    int TotalPolizasEg,
    int TotalAplicadas,
    int TotalCanceladas,
    int TotalPendientesDeAplicar,
    int TotalEnProceso,
    IReadOnlyList<AccountingPeriodAdminSummaryRowDto> Rows);

public record AccountingPeriodBalanceRecalcResultDto(
    int PeriodId,
    int FiscalYear,
    int PeriodNumber,
    int AccountsRecalculated,
    decimal TotalDebits,
    decimal TotalCredits,
    decimal TotalClosingBalance,
    DateTime RecalculatedAtUtc);

public record AccountingPeriodStatusActionRequest(
    int CompanyId,
    string? User);

public record AccountingPeriodModuleStatusRowDto(
    int Id,
    int CompanyId,
    int? AccountingPeriodControlId,
    int FiscalYear,
    int PeriodNumber,
    string ModuleName,
    string Status,
    string? LastJustification,
    string? ModifiedByUser,
    DateTime? ModifiedAtUtc);

public record ToggleAccountingPeriodModuleStatusRequest(
    int CompanyId,
    int ModulePeriodId,
    string Action,
    string Justification,
    string PasswordConfirmation,
    string? User);
