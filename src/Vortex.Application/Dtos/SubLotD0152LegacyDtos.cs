using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =========================================================================
// 1. abcFacturaCompra_v2.aspx — CXP Almacén / Mtto con Regeneración Contable
// =========================================================================
public sealed record SavePurchaseInvoiceV2LegacyRequest(
    int Id,
    int CompanyId,
    string Series,
    string Folio,
    int BeneficiaryId,
    string VendorRfc,
    string VendorName,
    DateTime? DocumentDateUtc,
    DateTime PolicyDateUtc,
    int? PurchaseOrderId,
    long? WarehouseReceiptId,
    int? ExternalMaintenanceOrderId,
    int? ExpenseConceptId,
    string? ConceptNotes,
    string? VendorAccountType,
    int? BeneficiaryBankAccountId,
    int? AccountingConceptAccountId,
    int? XmlDocumentId,
    int? PdfDocumentId,
    decimal Subtotal,
    decimal TaxIva,
    decimal TaxRetIva,
    decimal TaxRetIsr,
    decimal TotalAmount,
    decimal SubtotalModified,
    decimal CfdiAdjustmentAmount,
    string Currency,
    decimal ExchangeRate,
    string PaymentMethodSat,
    string PaymentFormSat,
    string? UuidFiscal,
    bool HasXml,
    bool IsWithoutXml,
    bool IsVendorExemptFromXml,
    bool IsPaidWithPettyCash,
    string XmlReadMode,
    decimal? XmlSubtotal,
    decimal? XmlTotal,
    decimal? FuelSupplementSubtotal,
    decimal? FuelSupplementTotal,
    string? User);

public sealed record RemovePurchaseInvoiceTaxLegacyRequest(
    int CompanyId,
    string TaxType,
    string? User);

public sealed record RegeneratePayablePolicyLegacyRequest(
    int CompanyId,
    string? AccountTypeCode,
    int? ExpenseConceptId,
    string? Observations,
    string? User);

public sealed record VendorPurchaseInvoiceV2LegacyDto(
    int InvoiceId,
    int CompanyId,
    string Series,
    string Folio,
    int BeneficiaryId,
    string VendorRfc,
    string VendorName,
    long? WarehouseReceiptId,
    int? ExternalMaintenanceOrderId,
    decimal Subtotal,
    decimal TaxIva,
    decimal TaxRetIva,
    decimal TaxRetIsr,
    decimal TotalAmount,
    string Currency,
    decimal ExchangeRate,
    int? PolicyId,
    string? PolicyFolio,
    string PolicyStatus,
    string Status,
    string? XmlMismatchWarning,
    string Message);

// =========================================================================
// 2. abcFacturaConceptos.aspx — Catálogo Conceptos Facturación y 7 Cuentas
// =========================================================================
public sealed record SaveBillingConceptCatalogV3Request(
    int Id,
    int CompanyId,
    string ConceptName,
    string Currency,
    string Status,
    decimal VatRate,
    decimal VatRetentionRate,
    string SatProductServiceCode,
    int? MoralAccountId,
    int? PhysicalAccountId,
    int? BoxAccountId,
    int? CraneAccountId,
    int? AutoCarrierAccountId,
    int? MiniCarrierAccountId,
    int? FlatbedAccountId,
    string? User);

public sealed record BillingConceptCatalogV3Dto(
    int Id,
    int CompanyId,
    string ConceptName,
    string Currency,
    string Status,
    decimal VatRate,
    decimal VatRetentionRate,
    string SatProductServiceCode,
    int? MoralAccountId,
    string? MoralAccountCode,
    int? PhysicalAccountId,
    string? PhysicalAccountCode,
    int? BoxAccountId,
    string? BoxAccountCode,
    int? CraneAccountId,
    string? CraneAccountCode,
    int? AutoCarrierAccountId,
    string? AutoCarrierAccountCode,
    int? MiniCarrierAccountId,
    string? MiniCarrierAccountCode,
    int? FlatbedAccountId,
    string? FlatbedAccountCode,
    string Message);

public sealed record BillingConceptAccountLookupDto(
    int AccountId,
    string AccountNumber,
    string AccountName);

// =========================================================================
// 3. abcFacturaMttoExterno2.aspx — Factura CXP de Mantenimiento Externo
// =========================================================================
public sealed record SaveExternalMaintenanceInvoiceLegacyRequest(
    int Id,
    int CompanyId,
    int ExternalRepairWorkOrderId,
    string Series,
    string Folio,
    int BeneficiaryId,
    string VendorRfc,
    string VendorName,
    DateTime DocumentDateUtc,
    DateTime PolicyDateUtc,
    int? AccountingConceptAccountId,
    string? ConceptAccountType,
    int? CashBoxId,
    int? XmlDocumentId,
    int? PdfDocumentId,
    string PaymentFormSat,
    string? FolioFiscal,
    string? Observations,
    string? InternalNotes,
    decimal Subtotal,
    decimal TaxIva,
    decimal TaxRetIva,
    decimal TaxRetIsr,
    decimal TotalAmount,
    decimal? XmlSubtotal,
    decimal? XmlTotal,
    string? User);

public sealed record SaveExternalMaintenancePolicyLineRequest(
    int Id,
    int CompanyId,
    int ExternalInvoiceId,
    string AccountCode,
    decimal Debit,
    decimal Credit,
    string? Reference,
    string? LineConcept,
    string? User);

public sealed record ExternalMaintenancePolicyLineDto(
    int Id,
    int LineNumber,
    string AccountCode,
    string AccountName,
    decimal Debit,
    decimal Credit,
    string Reference,
    string LineConcept);

public sealed record ExternalMaintenanceInvoiceLegacyDto(
    int InvoiceId,
    int CompanyId,
    int ExternalRepairWorkOrderId,
    string UnitEconomicNumber,
    string WorkOrderType,
    string Series,
    string Folio,
    int BeneficiaryId,
    string VendorName,
    decimal Subtotal,
    decimal TaxIva,
    decimal TaxRetIva,
    decimal TaxRetIsr,
    decimal TotalAmount,
    int? PolicyId,
    string? PolicyFolio,
    string PolicyStatus,
    string Status,
    string? XmlMismatchWarning,
    IReadOnlyList<ExternalMaintenancePolicyLineDto> PolicyLines,
    string Message);

// =========================================================================
// 4. abcFamilias.aspx — Familias y Subfamilias Contables de Productos
// =========================================================================
public sealed record SaveProductFamilyLegacyRequest(
    int Id,
    int CompanyId,
    string Name,
    string FamilyType,
    string Code,
    int ParentFamilyId,
    int PreventiveAccountingAccountId,
    string? PreventiveAccountingAccountName,
    int CorrectiveAccountingAccountId,
    string? CorrectiveAccountingAccountName,
    string? CategoryCode,
    string? User);

public sealed record ProductFamilyLegacyDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string FamilyType,
    int ParentFamilyId,
    string CategoryCode,
    int PreventiveAccountingAccountId,
    string? PreventiveAccountingAccountName,
    int CorrectiveAccountingAccountId,
    string? CorrectiveAccountingAccountName,
    string Message);

// =========================================================================
// 5. abcFiniquito.aspx — Cálculo, Conceptos, Horas Extra y Autorización
// =========================================================================
public sealed record SaveFiniquitoReceiptLegacyRequest(
    int Id,
    int CompanyId,
    int EmployeeId,
    DateTime SettlementDateUtc,
    DateTime? TerminationDateUtc,
    int YearsOfService,
    int VacationYearsOfService,
    int FiscalYearDays,
    int DaysSinceLastAnniversary,
    bool IsLiquidacion,
    decimal PendingPaymentDays,
    string IsrCalculationType,
    string? Comments,
    string? User);

public sealed record AddFiniquitoConceptLegacyRequest(
    int CompanyId,
    string ConceptType,
    string ConceptCode,
    string ConceptDescription,
    decimal AmountOrHours,
    string? User);

public sealed record RecalculateFiniquitoLegacyRequest(
    int CompanyId,
    decimal PendingPaymentDays,
    string? User);

public sealed record AuthorizeFiniquitoLegacyRequest(
    int CompanyId,
    string? User);

public sealed record FiniquitoConceptLineDto(
    int Id,
    string ConceptType,
    string ConceptCode,
    string Description,
    decimal Amount);

public sealed record FiniquitoReceiptLegacyDto(
    int ReceiptId,
    int CompanyId,
    int EmployeeId,
    string EmployeeFullName,
    string SubStatus,
    DateTime HireDateUtc,
    DateTime TerminationDateUtc,
    decimal DailyBaseSalary,
    decimal PendingPaymentDays,
    bool IsLiquidacion,
    string IsrCalculationType,
    decimal GrossAmount,
    decimal IsrAmount,
    decimal TotalDeductionsAmount,
    decimal NetPayAmount,
    string? AuthorizationPolicyFolio,
    IReadOnlyList<FiniquitoConceptLineDto> Perceptions,
    IReadOnlyList<FiniquitoConceptLineDto> Deductions,
    string Message);
