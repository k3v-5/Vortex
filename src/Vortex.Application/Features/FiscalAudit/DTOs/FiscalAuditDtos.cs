using System;

namespace Vortex.Application.Features.FiscalAudit.DTOs;

public record FiscalAuditKpisDto(
    int TotalConfrontaBatches,
    int OpenDiscrepanciesCount,
    int PendingCedulasCount,
    int AnnualTaxAdjustmentsCount,
    int ConfiguredLayoutsCount,
    int AuditedXmlsCount,
    decimal TotalCedulaAmountPayableMxn,
    decimal TotalIsrBalancesInFavorMxn);

public record ImssConfrontaBatchDto(
    int Id,
    int CompanyId,
    string BatchFolio,
    int FiscalYear,
    int FiscalMonth,
    string BatchType,
    string SourceFileName,
    int TotalRecordsProcessed,
    int DiscrepanciesCount,
    decimal TotalErpSbcSumMxn,
    decimal TotalImssSbcSumMxn,
    decimal TotalVarianceMxn,
    string Status,
    string ProcessedBy,
    DateTime ProcessedDateUtc,
    string SummaryNotes);

public record CreateImssConfrontaBatchRequest(
    int FiscalYear,
    int FiscalMonth,
    string BatchType,
    string SourceFileName,
    int TotalRecordsProcessed,
    int DiscrepanciesCount,
    decimal TotalErpSbcSumMxn,
    decimal TotalImssSbcSumMxn,
    string ProcessedBy,
    string SummaryNotes);

public record ImssConfrontaDiscrepancyDto(
    int Id,
    int CompanyId,
    int BatchId,
    string DiscrepancyFolio,
    string EmployeeNumber,
    string SocialSecurityNumber,
    string Curp,
    string EmployeeFullName,
    string DiscrepancyType,
    decimal ErpValue,
    decimal ImssValue,
    decimal VarianceAmount,
    string Severity,
    string Status,
    string ResolutionNotes,
    string? ResolvedBy,
    DateTime? ResolvedAtUtc);

public record ResolveDiscrepancyRequest(
    int Id,
    string ResolutionNotes,
    string ResolvedBy);

public record ImssDeterminationCedulaDto(
    int Id,
    int CompanyId,
    string CedulaFolio,
    int FiscalYear,
    int FiscalBimester,
    string EmployerRegistrationNumber,
    int ActiveWorkersCount,
    decimal FixedPatronalQuotaMxn,
    decimal ExcedentObreroQuotaMxn,
    decimal CashBenefitsQuotaMxn,
    decimal DisabilityAndLifeQuotaMxn,
    decimal SeveranceAndOldAgeQuotaMxn,
    decimal DaycareAndBenefitsQuotaMxn,
    decimal OccupationalRiskQuotaMxn,
    decimal InfonavitTotalAmortizationMxn,
    decimal TotalAmountPayableMxn,
    string PaymentStatus,
    DateTime? PaymentDueDateUtc,
    DateTime? ActualPaymentDateUtc,
    string BankPaymentReference);

public record CreateImssDeterminationCedulaRequest(
    int FiscalYear,
    int FiscalBimester,
    string EmployerRegistrationNumber,
    int ActiveWorkersCount,
    decimal FixedPatronalQuotaMxn,
    decimal ExcedentObreroQuotaMxn,
    decimal CashBenefitsQuotaMxn,
    decimal DisabilityAndLifeQuotaMxn,
    decimal SeveranceAndOldAgeQuotaMxn,
    decimal DaycareAndBenefitsQuotaMxn,
    decimal OccupationalRiskQuotaMxn,
    decimal InfonavitTotalAmortizationMxn,
    DateTime? PaymentDueDateUtc);

public record RegisterCedulaPaymentRequest(
    int Id,
    string BankPaymentReference,
    DateTime ActualPaymentDateUtc);

public record AnnualTaxAdjustmentRecordDto(
    int Id,
    int CompanyId,
    string AdjustmentFolio,
    int FiscalYear,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string Rfc,
    decimal TotalTaxableEarningsMxn,
    decimal TotalTaxExemptEarningsMxn,
    decimal TotalIsrWithheldDuringYearMxn,
    decimal CalculatedAnnualIsrMxn,
    decimal BalanceInFavorMxn,
    decimal BalancePayableMxn,
    bool EmployeePresentsOwnDeclaration,
    string Status,
    string AppliedInPayrollPeriod);

public record CreateAnnualTaxAdjustmentRequest(
    int FiscalYear,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string Rfc,
    decimal TotalTaxableEarningsMxn,
    decimal TotalTaxExemptEarningsMxn,
    decimal TotalIsrWithheldDuringYearMxn,
    decimal CalculatedAnnualIsrMxn,
    bool EmployeePresentsOwnDeclaration,
    string AppliedInPayrollPeriod);

public record GenericLayoutMasterDto(
    int Id,
    int CompanyId,
    string LayoutCode,
    string Name,
    string Category,
    string TargetEntity,
    string FileFormat,
    string Delimiter,
    bool HasHeaderRow,
    int TotalFieldsConfigured,
    bool IsActive,
    string Description);

public record CreateGenericLayoutMasterRequest(
    string LayoutCode,
    string Name,
    string Category,
    string TargetEntity,
    string FileFormat,
    string Delimiter,
    bool HasHeaderRow,
    string Description,
    bool OverwriteIfExists = false);

public record GenericLayoutFieldMappingDto(
    int Id,
    int CompanyId,
    int LayoutMasterId,
    string FieldName,
    string TargetColumnName,
    int ColumnIndex,
    string DataType,
    bool IsRequired,
    string DefaultValue,
    string ValidationRegex,
    string TransformationRule);

public record CreateGenericLayoutFieldMappingRequest(
    int LayoutMasterId,
    string FieldName,
    string TargetColumnName,
    int ColumnIndex,
    string DataType,
    bool IsRequired,
    string DefaultValue,
    string ValidationRegex,
    string TransformationRule);

public record FiscalVoucherConceptDto(
    int Id,
    int CompanyId,
    string ConceptCode,
    string SatClaveProdServ,
    string SatClaveUnidad,
    string Name,
    string Description,
    decimal DefaultUnitPriceMxn,
    decimal DefaultVatRate,
    decimal DefaultRetentionVatRate,
    decimal DefaultRetentionIsrRate,
    bool AppliesToFreight,
    bool IsActive);

public record CreateFiscalVoucherConceptRequest(
    string ConceptCode,
    string SatClaveProdServ,
    string SatClaveUnidad,
    string Name,
    string Description,
    decimal DefaultUnitPriceMxn,
    decimal DefaultVatRate,
    decimal DefaultRetentionVatRate,
    decimal DefaultRetentionIsrRate,
    bool AppliesToFreight);

public record XmlCfdiAuditRecordDto(
    int Id,
    int CompanyId,
    string Uuid,
    string Folio,
    string Series,
    string CfdiType,
    string IssuerRfc,
    string IssuerName,
    string ReceiverRfc,
    string ReceiverName,
    DateTime EmissionDateUtc,
    DateTime StampedDateUtc,
    decimal SubtotalMxn,
    decimal TotalTaxesMxn,
    decimal TotalAmountMxn,
    string PacRfc,
    string SatStatus,
    DateTime? SatCancellationDateUtc,
    bool HasValidDigitalStamp,
    bool HasValidXmlSchema,
    string ValidationNotes,
    string XmlContentSnippet);

public record IngestXmlCfdiAuditRequest(
    string Uuid,
    string Folio,
    string Series,
    string CfdiType,
    string IssuerRfc,
    string IssuerName,
    string ReceiverRfc,
    string ReceiverName,
    DateTime EmissionDateUtc,
    DateTime StampedDateUtc,
    decimal SubtotalMxn,
    decimal TotalTaxesMxn,
    decimal TotalAmountMxn,
    string PacRfc,
    bool HasValidDigitalStamp,
    bool HasValidXmlSchema,
    string ValidationNotes,
    string XmlContentSnippet);

public record ReconcileSatCancellationRequest(
    int Id,
    DateTime SatCancellationDateUtc,
    string ReasonNotes);

public record FiscalTaxMasterDto(
    int Id,
    int CompanyId,
    string TaxCode,
    string Name,
    string TaxType,
    string SatTaxCode,
    decimal RatePercentage,
    bool IsFactorCuota,
    bool AppliesToFreight,
    bool IsActive,
    string Description);

public record CreateFiscalTaxMasterRequest(
    string TaxCode,
    string Name,
    string TaxType,
    string SatTaxCode,
    decimal RatePercentage,
    bool IsFactorCuota,
    bool AppliesToFreight,
    string Description);
