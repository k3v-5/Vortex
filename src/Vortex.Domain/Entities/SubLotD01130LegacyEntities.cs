namespace Vortex.Domain.Entities;

/// <summary>
/// L662: brwAutorizarCotizacionesProveedores.aspx
/// Commercial supplier quotation authorization and purchase order generation workflow record.
/// Legacy table: dbo.e_CotizacionesProveedores / dbo.e_CotizacionesProveedores_Autorizacion
/// </summary>
public class SupplierQuotePurchaseOrderAuthorizationRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int RequisitionId { get; set; }
    public string SupplierQuoteFolio { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string SupplierRfc { get; set; } = string.Empty;
    public decimal QuotedAmount { get; set; }
    public string Currency { get; set; } = "MXN";
    public string RequesterName { get; set; } = string.Empty;
    public string DestinationType { get; set; } = string.Empty;
    public string SpecificDestination { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDIENTE";
    public int? GeneratedPurchaseOrderId { get; set; }
    public bool HasAuthorizedItems { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// L663: brwAutorizaReposicion.aspx
/// Petty cash replenishment approval / rejection workflow record.
/// Legacy table: dbo.e_CajaChica_Reposicion
/// </summary>
public class PettyCashReplenishmentAuthorizationRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string PettyCashBoxName { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public decimal ReplenishmentAmount { get; set; }
    public string Status { get; set; } = "ACTIVO";
    public string RequestedBy { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; } = DateTime.UtcNow;
    public string? AuthorizerUser { get; set; }
    public DateTime? AuthorizationDate { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// L664: brwAutorizarFacturasProveedor.aspx
/// Vendor fiscal invoice search and batch approval record.
/// Legacy table: dbo.e_FacturasProveedor
/// </summary>
public class VendorInvoiceBatchApprovalRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public string InvoiceSeries { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public string IssuerRfc { get; set; } = string.Empty;
    public string IssuerName { get; set; } = string.Empty;
    public string ReceiverRfc { get; set; } = string.Empty;
    public string ReceiverName { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "MXN";
    public string Status { get; set; } = "PENDIENTE";
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// L665: brwAutorizarGastoExtraordinario.aspx
/// Extraordinary fleet en-route expense authorization and accounting policy record.
/// Legacy table: dbo.e_GastoExtraordinario
/// </summary>
public class ExtraordinaryExpenseApprovalRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string OperatorNumber { get; set; } = string.Empty;
    public string UnitCode { get; set; } = string.Empty;
    public string ExpenseConcept { get; set; } = string.Empty;
    public decimal ExpenseAmount { get; set; }
    public DateTime ExpenseDate { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public bool HasAccountingVoucher { get; set; }
    public string? AccountingVoucherNumber { get; set; }
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// L666: brwAutorizarLiquidacion.aspx
/// Driver trip settlement authorization, negative balance agreement, and digital stamping approval record.
/// Legacy table: dbo.e_Liquidacion
/// </summary>
public class DriverSettlementAuthorizationRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string SettlementFolio { get; set; } = string.Empty;
    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public string BaseName { get; set; } = string.Empty;
    public string? TripFolio { get; set; }
    public decimal GrossAmount { get; set; }
    public decimal DeductionsAmount { get; set; }
    public decimal NetAmount { get; set; }
    public bool IsNegativeBalance { get; set; }
    public bool AgreementAuthorized { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string? FiscalUuid { get; set; }
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public bool NotificationSent { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// L667: brwAutorizarPrenomina.aspx
/// Pre-payroll batch approval and cancellation record.
/// Legacy table: dbo.e_NominaRecibo / dbo.e_AutorizarPrenomina
/// </summary>
public class PrePayrollAuthorizationRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int PayrollCatalogId { get; set; }
    public int PeriodNumber { get; set; }
    public int PeriodType { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public decimal GrossSalary { get; set; }
    public decimal TotalPerceptions { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetSalary { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public bool PdfGenerated { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
