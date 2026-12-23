using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ── L926 brwNominaFiniquitoListaRaya.aspx ──

public sealed record PayrollSeveranceRayaLineLegacyDto(
    int Id,
    int CompanyId,
    string PayrollNumber,
    int PayrollCatalogId,
    string CategoryName,
    string CompanyName,
    string EmployeeName,
    string Rfc,
    DateTime PeriodStartUtc,
    DateTime PeriodEndUtc,
    int FiscalScheme,
    decimal OrdinaryPerceptions,
    decimal IndemnityPerceptions,
    decimal TotalPerceptions,
    decimal OrdinaryIsrRetained,
    decimal IndemnityIsrRetained,
    decimal OtherDeductions,
    decimal TotalDeductions,
    decimal NetSettlementAmount,
    string ReceiptReportCode);

public sealed record PayrollSeveranceRayaSummaryLegacyDto(
    int TotalRows,
    decimal OrdinaryPerceptionsTotal,
    decimal IndemnityPerceptionsTotal,
    decimal TotalPerceptionsSum,
    decimal OrdinaryIsrTotal,
    decimal IndemnityIsrTotal,
    decimal OtherDeductionsTotal,
    decimal TotalDeductionsSum,
    decimal NetSettlementAmountTotal,
    List<PayrollSeveranceRayaLineLegacyDto> Items);

public sealed record SavePayrollSeveranceRayaLineLegacyRequest(
    int CompanyId,
    string PayrollNumber,
    int PayrollCatalogId,
    string CategoryName,
    string CompanyName,
    string EmployeeName,
    string Rfc,
    DateTime PeriodStartUtc,
    DateTime PeriodEndUtc,
    int FiscalScheme,
    decimal OrdinaryPerceptions,
    decimal IndemnityPerceptions,
    decimal OrdinaryIsrRetained,
    decimal IndemnityIsrRetained,
    decimal OtherDeductions,
    string? ReceiptReportCode = null,
    string? User = null);

// ── L927 brwNominaFiniquitoListaRayaObligacionPatronal.aspx ──

public sealed record PayrollSeveranceEmployerObligationLegacyDto(
    int Id,
    int CompanyId,
    string PayrollNumber,
    int PayrollCatalogId,
    string CategoryName,
    string CompanyName,
    string EmployeeName,
    string Rfc,
    DateTime PeriodStartUtc,
    DateTime PeriodEndUtc,
    int FiscalScheme,
    decimal ImssEmployerAmount,
    decimal InfonavitEmployerAmount,
    decimal StatePayrollTaxAmount,
    decimal SarRetirementAmount,
    decimal OtherEmployerObligations,
    decimal TotalEmployerObligation);

public sealed record PayrollSeveranceEmployerObligationSummaryLegacyDto(
    int TotalRows,
    decimal ImssEmployerTotal,
    decimal InfonavitEmployerTotal,
    decimal StatePayrollTaxTotal,
    decimal SarRetirementTotal,
    decimal OtherEmployerObligationsTotal,
    decimal TotalEmployerObligationSum,
    List<PayrollSeveranceEmployerObligationLegacyDto> Items);

public sealed record SavePayrollSeveranceEmployerObligationLegacyRequest(
    int CompanyId,
    string PayrollNumber,
    int PayrollCatalogId,
    string CategoryName,
    string CompanyName,
    string EmployeeName,
    string Rfc,
    DateTime PeriodStartUtc,
    DateTime PeriodEndUtc,
    int FiscalScheme,
    decimal ImssEmployerAmount,
    decimal InfonavitEmployerAmount,
    decimal StatePayrollTaxAmount,
    decimal SarRetirementAmount,
    decimal OtherEmployerObligations,
    string? User = null);

// ── L928 / L929 brwNominaFiniquitosTotalesxTrabajadorxDepartamento[xFechas].aspx ──

public sealed record PayrollCompanyHeaderLegacyDto(
    int CompanyId,
    string BusinessName,
    string Rfc,
    string EmployerRegistration);

public sealed record PayrollSeveranceConceptRowLegacyDto(
    int Id,
    string DepartmentName,
    string EmployeeName,
    string ConceptCode,
    string ConceptName,
    decimal? PerceptionsAmount,
    decimal TaxablePerceptionsAmount,
    decimal ExemptPerceptionsAmount,
    decimal DeductionsAmount,
    decimal ObligationsAmount,
    string RowHighlightType,
    string? HighlightHex,
    int PeriodId,
    string PeriodLabel,
    int FiscalYear,
    int MonthNumber,
    DateTime TerminationDateUtc);

public sealed record PayrollSeveranceConceptSummaryResponseLegacyDto(
    PayrollCompanyHeaderLegacyDto CompanyHeader,
    string ReportTitle,
    decimal PerceptionsTotal,
    decimal TaxablePerceptionsTotal,
    decimal ExemptPerceptionsTotal,
    decimal DeductionsTotal,
    decimal ObligationsTotal,
    List<PayrollSeveranceConceptRowLegacyDto> Rows);

public sealed record SavePayrollSeveranceConceptByDeptPeriodLegacyRequest(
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

public sealed record SavePayrollSeveranceConceptByDateLegacyRequest(
    int CompanyId,
    int FiscalYear,
    int MonthNumber,
    string DepartmentName,
    string EmployeeName,
    string ConceptCode,
    string ConceptName,
    decimal? PerceptionsAmount,
    decimal TaxablePerceptionsAmount,
    decimal ExemptPerceptionsAmount,
    decimal DeductionsAmount,
    decimal ObligationsAmount,
    DateTime TerminationDateUtc,
    int SortOrder = 0,
    string? User = null);

// ── L930 brwNominaListaRaya.aspx ──

public sealed record PayrollRegularListaRayaLineLegacyDto(
    int Id,
    int CompanyId,
    int PeriodId,
    string PayrollNumber,
    int PayrollCatalogId,
    string CategoryName,
    int WorkAreaId,
    int DepartmentId,
    string DepartmentName,
    string CompanyName,
    string EmployeeName,
    string Rfc,
    int FiscalScheme,
    decimal RegularSalaryPerceptions,
    decimal OtherPerceptions,
    decimal TotalPerceptions,
    decimal WithheldIsrAmount,
    decimal ImssEmployeeAmount,
    decimal TotalDeductions,
    decimal NetPayAmount);

public sealed record PayrollRegularListaRayaSummaryLegacyDto(
    int TotalRows,
    decimal RegularSalaryPerceptionsTotal,
    decimal OtherPerceptionsTotal,
    decimal TotalPerceptionsSum,
    decimal WithheldIsrTotal,
    decimal ImssEmployeeTotal,
    decimal TotalDeductionsSum,
    decimal NetPayAmountTotal,
    string ReceiptQueryDescriptor,
    List<PayrollRegularListaRayaLineLegacyDto> Items);

public sealed record SavePayrollRegularListaRayaLineLegacyRequest(
    int CompanyId,
    int PeriodId,
    string PayrollNumber,
    int PayrollCatalogId,
    string CategoryName,
    int WorkAreaId,
    int DepartmentId,
    string DepartmentName,
    string CompanyName,
    string EmployeeName,
    string Rfc,
    int FiscalScheme,
    decimal RegularSalaryPerceptions,
    decimal OtherPerceptions,
    decimal WithheldIsrAmount,
    decimal ImssEmployeeAmount,
    string? User = null);

// ── L931 brwNominaReporteProvisiones.aspx ──

public sealed record PayrollProvisionReportLineLegacyDto(
    int Id,
    int CompanyId,
    int PeriodId,
    string PayrollNumber,
    int PayrollCatalogId,
    string CategoryName,
    string CompanyName,
    string EmployeeName,
    string Rfc,
    int FiscalScheme,
    decimal ChristmasBonusProvision,
    decimal VacationProvision,
    decimal VacationBonusProvision,
    decimal SeniorityPremiumProvision,
    decimal EmployerImssProvision,
    decimal InfonavitAndIsnProvision,
    decimal TotalProvisionAmount,
    string ProvisionStatus);

public sealed record PayrollProvisionReportSummaryLegacyDto(
    int TotalRows,
    decimal ChristmasBonusTotal,
    decimal VacationTotal,
    decimal VacationBonusTotal,
    decimal SeniorityPremiumTotal,
    decimal EmployerImssTotal,
    decimal InfonavitAndIsnTotal,
    decimal GrandTotalProvisions,
    List<PayrollProvisionReportLineLegacyDto> Items);

public sealed record SavePayrollProvisionReportLineLegacyRequest(
    int CompanyId,
    int PeriodId,
    string PayrollNumber,
    int PayrollCatalogId,
    string CategoryName,
    string CompanyName,
    string EmployeeName,
    string Rfc,
    int FiscalScheme,
    decimal ChristmasBonusProvision,
    decimal VacationProvision,
    decimal VacationBonusProvision,
    decimal SeniorityPremiumProvision,
    decimal EmployerImssProvision,
    decimal InfonavitAndIsnProvision,
    string? ProvisionStatus = null,
    string? User = null);
