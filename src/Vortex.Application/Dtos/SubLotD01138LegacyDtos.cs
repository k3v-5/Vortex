using System;

namespace Vortex.Application.Dtos;

// ============================================================================
// L710 - brwcatalogocuentassat.aspx: Catálogo de Cuentas SAT
// ============================================================================
public record SatAccountCatalogItemLegacyDto(
    int Id,
    int CompanyId,
    string AccountType,
    string AccountSubType,
    string GroupingCode,
    string AccountName,
    int AccountLevel,
    int? ParentAccountId,
    int? RubroId,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SaveSatAccountCatalogLegacyRequest(
    int Id,
    int CompanyId,
    string AccountType,
    string AccountSubType,
    string GroupingCode,
    string AccountName,
    int AccountLevel,
    int? ParentAccountId,
    int? RubroId,
    string Status,
    string User);

// ============================================================================
// L711 - brwCatalogoPolizasExistentes.aspx: Pólizas Existentes y Documentos CFDI
// ============================================================================
public record ExistingJournalVoucherCatalogItemLegacyDto(
    int Id,
    int CompanyId,
    string JournalNumber,
    string VoucherType,
    string PeriodLabel,
    int FiscalYear,
    int PeriodNumber,
    int EntryNumber,
    DateTime VoucherDateUtc,
    string SourceModule,
    string ClientName,
    string ConciliationStatus,
    string? ConciliatedBy,
    DateTime? ConciliatedAtUtc,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record ExistingJournalVoucherDetailCfdiItemLegacyDto(
    int Id,
    int CompanyId,
    int HeaderVoucherId,
    int ConsecutiveLine,
    string AccountNumber,
    string AccountDescription,
    decimal DebitAmount,
    decimal CreditAmount,
    string DetailStatus,
    string Reference,
    string Description,
    int? LinkedVendorInvoiceId,
    string? FiscalUuid,
    string? IssuerRfc,
    string? IssuerBusinessName,
    string? VoucherDocumentType,
    decimal DocumentTotalAmount,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record ConciliateExistingJournalVoucherLegacyRequest(
    int CompanyId,
    int HeaderVoucherId,
    bool ConciliateAction,
    string User);

public record ConciliateExistingVoucherDetailLegacyRequest(
    int CompanyId,
    int DetailId,
    int HeaderVoucherId,
    string User);

public record AttachCfdiToExistingVoucherDetailLegacyRequest(
    int CompanyId,
    int DetailId,
    int VendorInvoiceId,
    string FiscalUuid,
    string IssuerRfc,
    string IssuerBusinessName,
    string VoucherDocumentType,
    decimal DocumentTotalAmount,
    string User);

public record RemoveCfdiFromExistingVoucherDetailLegacyRequest(
    int CompanyId,
    int DetailId,
    string User);

// ============================================================================
// L712 - brwCentroCostosDeduccionGlobal.aspx: Cuentas Asociadas Deducciones
// ============================================================================
public record PayrollCostCenterDeductionAccountItemLegacyDto(
    int Id,
    int CompanyId,
    int PayrollTypeId,
    string PayrollTypeName,
    int CompanyDeductionId,
    string PayrollCode,
    string ConceptName,
    int? AccountingAccountId,
    string AccountingAccountCode,
    int? SeveranceAccountingAccountId,
    string SeveranceAccountingAccountCode,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SavePayrollCostCenterDeductionAccountLegacyRequest(
    int Id,
    int CompanyId,
    int PayrollTypeId,
    string PayrollTypeName,
    int CompanyDeductionId,
    string PayrollCode,
    string ConceptName,
    int? AccountingAccountId,
    string AccountingAccountCode,
    int? SeveranceAccountingAccountId,
    string SeveranceAccountingAccountCode,
    string User);

// ============================================================================
// L713 - brwCentroCostosObligacionesPatronales.aspx: Cuentas Asociadas Obligaciones Patronales
// ============================================================================
public record PayrollCostCenterEmployerObligationAccountItemLegacyDto(
    int Id,
    int CompanyId,
    int PayrollTypeId,
    string PayrollTypeName,
    int EmployerObligationCatalogId,
    string PayrollCode,
    string ConceptName,
    int? AccountingAccountId,
    string AccountingAccountCode,
    int? CreditAccountingAccountId,
    string CreditAccountingAccountCode,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SavePayrollCostCenterEmployerObligationAccountLegacyRequest(
    int Id,
    int CompanyId,
    int PayrollTypeId,
    string PayrollTypeName,
    int EmployerObligationCatalogId,
    string PayrollCode,
    string ConceptName,
    int? AccountingAccountId,
    string AccountingAccountCode,
    int? CreditAccountingAccountId,
    string CreditAccountingAccountCode,
    string User);

// ============================================================================
// L714 - brwCentroCostosPercepcionGlobal.aspx: Cuentas Asociadas Percepciones
// ============================================================================
public record PayrollCostCenterPerceptionAccountItemLegacyDto(
    int Id,
    int CompanyId,
    int PayrollTypeId,
    string PayrollTypeName,
    int CompanyPerceptionId,
    string PayrollCode,
    string ConceptName,
    int? AccountingAccountId,
    string AccountingAccountCode,
    int? SeveranceAccountingAccountId,
    string SeveranceAccountingAccountCode,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SavePayrollCostCenterPerceptionAccountLegacyRequest(
    int Id,
    int CompanyId,
    int PayrollTypeId,
    string PayrollTypeName,
    int CompanyPerceptionId,
    string PayrollCode,
    string ConceptName,
    int? AccountingAccountId,
    string AccountingAccountCode,
    int? SeveranceAccountingAccountId,
    string SeveranceAccountingAccountCode,
    string User);

// ============================================================================
// L715 - brwCentroCostosProvisionesNomina.aspx: Cuentas Asociadas Provisiones
// ============================================================================
public record PayrollCostCenterProvisionAccountItemLegacyDto(
    int Id,
    int CompanyId,
    int PayrollTypeId,
    string PayrollTypeName,
    int CompanyProvisionId,
    string PayrollCode,
    string ConceptName,
    int? AccountingAccountId,
    string AccountingAccountCode,
    int? CreditAccountingAccountId,
    string CreditAccountingAccountCode,
    bool IncludeInJournalVoucher,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SavePayrollCostCenterProvisionAccountLegacyRequest(
    int Id,
    int CompanyId,
    int PayrollTypeId,
    string PayrollTypeName,
    int CompanyProvisionId,
    string PayrollCode,
    string ConceptName,
    int? AccountingAccountId,
    string AccountingAccountCode,
    int? CreditAccountingAccountId,
    string CreditAccountingAccountCode,
    bool IncludeInJournalVoucher,
    string User);
