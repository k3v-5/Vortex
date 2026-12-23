using System;

namespace Vortex.Domain.Entities;

/// <summary>
/// Catálogo Maestro de Cuentas Agrupadoras SAT (brwcatalogocuentassat.aspx - L710).
/// Legacy: dbo.CatalogoCuentasSAT / stp_CatalogoCuentasSAT_List.
/// </summary>
public class SatAccountCatalogRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string AccountType { get; set; } = string.Empty;
    public string AccountSubType { get; set; } = string.Empty;
    public string GroupingCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public int AccountLevel { get; set; } = 1;
    public int? ParentAccountId { get; set; }
    public int? RubroId { get; set; }
    public string Status { get; set; } = "ACTIVA";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Encabezado de Póliza Existente para Conciliación Digital (brwCatalogoPolizasExistentes.aspx - L711).
/// Legacy: e_ContabilidadPoliza / stp_CatalogoPolizasExistentes_1.
/// </summary>
public class ExistingJournalVoucherCatalogRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string JournalNumber { get; set; } = string.Empty;
    public string VoucherType { get; set; } = "DR";
    public string PeriodLabel { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public int PeriodNumber { get; set; }
    public int EntryNumber { get; set; }
    public DateTime VoucherDateUtc { get; set; } = DateTime.UtcNow;
    public string SourceModule { get; set; } = "MAN";
    public string ClientName { get; set; } = string.Empty;
    public string ConciliationStatus { get; set; } = "Pendientes";
    public string? ConciliatedBy { get; set; }
    public DateTime? ConciliatedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Partida de Póliza Contable y Vínculo con Documento Digital CFDI (brwCatalogoPolizasExistentes.aspx - L711).
/// Legacy: e_ContabilidadPolizaDetalle + e_ContabilidadPolizaDetalle_PLZ_Comprobantes.
/// </summary>
public class ExistingJournalVoucherDetailCfdiRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int HeaderVoucherId { get; set; }
    public int ConsecutiveLine { get; set; } = 1;
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountDescription { get; set; } = string.Empty;
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public string DetailStatus { get; set; } = "Pendientes";
    public string Reference { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? LinkedVendorInvoiceId { get; set; }
    public string? FiscalUuid { get; set; }
    public string? IssuerRfc { get; set; }
    public string? IssuerBusinessName { get; set; }
    public string? VoucherDocumentType { get; set; }
    public decimal DocumentTotalAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Cuentas Contables Asociadas a Deducciones Globales de Nómina (brwCentroCostosDeduccionGlobal.aspx - L712).
/// Legacy: e_Nomina_Cuentas_Asociadas_Deducciones.
/// </summary>
public class PayrollCostCenterDeductionAccountRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int PayrollTypeId { get; set; }
    public string PayrollTypeName { get; set; } = string.Empty;
    public int CompanyDeductionId { get; set; }
    public string PayrollCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public int? AccountingAccountId { get; set; }
    public string AccountingAccountCode { get; set; } = string.Empty;
    public int? SeveranceAccountingAccountId { get; set; }
    public string SeveranceAccountingAccountCode { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Cuentas Contables Asociadas a Obligaciones Patronales de Nómina (brwCentroCostosObligacionesPatronales.aspx - L713).
/// Legacy: e_Nomina_Cuentas_Asociadas_OBligacionesPatron.
/// </summary>
public class PayrollCostCenterEmployerObligationAccountRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int PayrollTypeId { get; set; }
    public string PayrollTypeName { get; set; } = string.Empty;
    public int EmployerObligationCatalogId { get; set; }
    public string PayrollCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public int? AccountingAccountId { get; set; }
    public string AccountingAccountCode { get; set; } = string.Empty;
    public int? CreditAccountingAccountId { get; set; }
    public string CreditAccountingAccountCode { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Cuentas Contables Asociadas a Percepciones Globales de Nómina (brwCentroCostosPercepcionGlobal.aspx - L714).
/// Legacy: e_Nomina_Cuentas_Asociadas_Percepciones.
/// </summary>
public class PayrollCostCenterPerceptionAccountRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int PayrollTypeId { get; set; }
    public string PayrollTypeName { get; set; } = string.Empty;
    public int CompanyPerceptionId { get; set; }
    public string PayrollCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public int? AccountingAccountId { get; set; }
    public string AccountingAccountCode { get; set; } = string.Empty;
    public int? SeveranceAccountingAccountId { get; set; }
    public string SeveranceAccountingAccountCode { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Cuentas Contables Asociadas a Provisiones de Nómina (brwCentroCostosProvisionesNomina.aspx - L715).
/// Legacy: e_Nomina_Cuentas_Asociadas_Provisiones.
/// </summary>
public class PayrollCostCenterProvisionAccountRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int PayrollTypeId { get; set; }
    public string PayrollTypeName { get; set; } = string.Empty;
    public int CompanyProvisionId { get; set; }
    public string PayrollCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public int? AccountingAccountId { get; set; }
    public string AccountingAccountCode { get; set; } = string.Empty;
    public int? CreditAccountingAccountId { get; set; }
    public string CreditAccountingAccountCode { get; set; } = string.Empty;
    public bool IncludeInJournalVoucher { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
