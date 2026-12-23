using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ── L932 brwNominaReporteProvisionesEjercicio.aspx ──

public sealed record PayrollAnnualProvisionReportLineLegacyDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    string PayrollNumber,
    int PayrollCatalogId,
    string CategoryName,
    string CompanyName,
    string EmployeeName,
    string Rfc,
    int FiscalScheme,
    decimal ChristmasBonusAnnualTotal,
    decimal VacationAnnualTotal,
    decimal VacationBonusAnnualTotal,
    decimal SeniorityPremiumAnnualTotal,
    decimal EmployerImssAnnualTotal,
    decimal InfonavitIsnAnnualTotal,
    decimal GrandTotalProvision);

public sealed record PayrollAnnualProvisionSummaryLegacyDto(
    int TotalRows,
    decimal ChristmasBonusTotal,
    decimal VacationTotal,
    decimal VacationBonusTotal,
    decimal SeniorityPremiumTotal,
    decimal EmployerImssTotal,
    decimal InfonavitIsnTotal,
    decimal GrandTotalProvisions,
    List<PayrollAnnualProvisionReportLineLegacyDto> Items);

public sealed record SavePayrollAnnualProvisionReportLegacyRequest(
    int CompanyId,
    int FiscalYear,
    string PayrollNumber,
    int PayrollCatalogId,
    string CategoryName,
    string CompanyName,
    string EmployeeName,
    string Rfc,
    int FiscalScheme,
    decimal ChristmasBonusAnnualTotal,
    decimal VacationAnnualTotal,
    decimal VacationBonusAnnualTotal,
    decimal SeniorityPremiumAnnualTotal,
    decimal EmployerImssAnnualTotal,
    decimal InfonavitIsnAnnualTotal,
    string? User = null);

// ── L933 brwNominaReporteTimbrado.aspx & L934 brwNominaReporteTimbradoAguinaldo.aspx ──

public sealed record PayrollCompanyStampProfileLegacyDto(
    int CompanyId,
    string BusinessName,
    string TradeName,
    string Rfc,
    string PostalCode,
    string TaxRegime,
    string EmployerRegistration);

public sealed record PayrollOrdinaryStampRowLegacyDto(
    int Id,
    int CompanyId,
    int LiquidationId,
    int EmployeeId,
    int PeriodId,
    string PayrollNumber,
    int PayrollCatalogId,
    int CategoryId,
    int PeriodTypeId,
    string Folio,
    string Serie,
    string EmployeeName,
    string EmployeeEmail,
    string StampStatus,
    DateTime PeriodDateUtc,
    int ElapsedDays,
    string AlertLevel,
    string? AlertHex,
    bool CanStamp,
    bool CanCancel,
    bool ShowTaxDocs,
    bool ShowBankAndTotals,
    DateTime? StampedAtUtc,
    DateTime? CancelledAtUtc,
    int DepositBatchId,
    string BankReference,
    decimal NetTotalAmount,
    string? CfdiUuid,
    string? LastErrorMessage);

public sealed record PayrollOrdinaryStampListResponseLegacyDto(
    PayrollCompanyStampProfileLegacyDto StampProfile,
    int TotalRows,
    List<PayrollOrdinaryStampRowLegacyDto> Items);

public sealed record SavePayrollOrdinaryStampRecordLegacyRequest(
    int CompanyId,
    int LiquidationId,
    int EmployeeId,
    int PeriodId,
    string PayrollNumber,
    int PayrollCatalogId,
    int CategoryId,
    int PeriodTypeId,
    string Folio,
    string Serie,
    string EmployeeName,
    string EmployeeEmail,
    DateTime PeriodDateUtc,
    int DepositBatchId,
    string BankReference,
    decimal NetTotalAmount,
    string? User = null);

public sealed record PayrollAguinaldoStampRowLegacyDto(
    int Id,
    int CompanyId,
    int LiquidationId,
    int EmployeeId,
    int PeriodId,
    string PayrollNumber,
    string Folio,
    string Serie,
    string EmployeeName,
    string StampStatus,
    DateTime PeriodDateUtc,
    bool CanCancel,
    bool ShowTaxDocs,
    DateTime? StampedAtUtc,
    DateTime? CancelledAtUtc,
    int DepositBatchId,
    string BankReference,
    decimal AguinaldoAmount,
    string? CfdiUuid,
    string? LastErrorMessage,
    int? AccountingPolicyId);

public sealed record SavePayrollAguinaldoStampRecordLegacyRequest(
    int CompanyId,
    int LiquidationId,
    int EmployeeId,
    int PeriodId,
    string PayrollNumber,
    string Folio,
    string Serie,
    string EmployeeName,
    DateTime PeriodDateUtc,
    int DepositBatchId,
    string BankReference,
    decimal AguinaldoAmount,
    string? User = null);

public sealed record BatchStampPayrollReceiptsLegacyRequest(
    int CompanyId,
    List<int> RecordIds,
    string CfdiVersion = "4.0",
    string? SimulatedErrorMessage = null,
    string? User = null);

public sealed record BatchCancelPayrollReceiptsLegacyRequest(
    int CompanyId,
    List<int> RecordIds,
    string CancellationReason = "03",
    string? User = null);

public sealed record BatchStampOperationResultLegacyDto(
    int ProcessedCount,
    int ErrorCount,
    List<string> Errors,
    List<int> ProcessedIds);

public sealed record PayrollStampDocumentPacketItemDto(
    int RecordId,
    int LiquidationId,
    bool HasPdf,
    bool HasXml,
    string PdfFileName,
    string XmlFileName);

// ── L935 brwNominaTotalesxDepartamento.aspx & L936 brwNominaTotalesxTrabajadorxDepartamento.aspx ──

public sealed record PayrollDepartmentConceptRowLegacyDto(
    int Id,
    string DepartmentName,
    string PayrollConceptCode,
    string PayrollConceptName,
    decimal? Amount,
    string RowHighlightType,
    string? HighlightHex,
    int PeriodId,
    string PeriodLabel,
    int CategoryId);

public sealed record PayrollDepartmentConceptResponseLegacyDto(
    PayrollCompanyHeaderLegacyDto CompanyHeader,
    string ReportTitle,
    decimal TotalAmount,
    List<PayrollDepartmentConceptRowLegacyDto> Rows);

public sealed record SavePayrollDepartmentConceptLegacyRequest(
    int CompanyId,
    int PeriodTypeId,
    string PeriodTypeName,
    int PeriodId,
    string PeriodLabel,
    int PayrollCatalogId,
    int CategoryId,
    string DepartmentName,
    string PayrollConceptCode,
    string PayrollConceptName,
    decimal? Amount,
    int FiscalYear,
    int SortOrder = 0,
    string? User = null);

public sealed record SavePayrollWorkerDeptConceptLegacyRequest(
    int CompanyId,
    int PeriodTypeId,
    string PeriodTypeName,
    int PeriodId,
    string PeriodLabel,
    int PayrollCatalogId,
    string DepartmentName,
    string EmployeeName,
    string ConceptCode,
    string ConceptName,
    decimal? PerceptionsAmount,
    decimal TaxablePerceptionsAmount,
    decimal ExemptPerceptionsAmount,
    decimal DeductionsAmount,
    decimal ObligationsAmount,
    int FiscalYear,
    int SortOrder = 0,
    string? User = null);

// ── L937 brwNominaVariabilidad.aspx ──

public sealed record PayrollVariabilityImssRowLegacyDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int BimesterNumber,
    int OperatorId,
    string PayrollNumber,
    int AssociatedPayrollId,
    string EmployeeName,
    string SocialSecurityNumberNss,
    decimal CurrentSbc,
    decimal VariableAmount,
    decimal AdjustedSbc,
    bool ShowSelectCheckbox,
    bool UpdateApplied,
    string? LayoutToken,
    int? LayoutHistoryId,
    DateTime? UpdatedSbcAtUtc);

public sealed record PayrollVariabilityQueryResponseLegacyDto(
    bool CanUpdateSbc,
    int TotalRows,
    List<PayrollVariabilityImssRowLegacyDto> Items);

public sealed record SavePayrollVariabilityImssLegacyRequest(
    int CompanyId,
    int FiscalYear,
    int BimesterNumber,
    int OperatorId,
    string PayrollNumber,
    int AssociatedPayrollId,
    string EmployeeName,
    string SocialSecurityNumberNss,
    decimal CurrentSbc,
    decimal VariableAmount,
    decimal AdjustedSbc,
    bool ShowSelectCheckbox = true,
    string? User = null);

public sealed record ApplyPayrollVariabilityBatchLegacyRequest(
    int CompanyId,
    int BimesterNumber,
    List<int> RecordIds,
    string? User = null);

public sealed record PayrollVariabilityBatchResultLegacyDto(
    int TotalUpdated,
    string LayoutToken,
    int LayoutHistoryId,
    string LayoutType,
    string TreasuryType,
    string ImssLayoutText);
