using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// brwConciliacionCFDIgastos.aspx (L734) - Conciliación de comprobaciones de gastos contra CFDI de proveedor.
/// </summary>
public class CfdiExpenseReconciliationLinkRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string CfdiInvoiceFolio { get; set; } = string.Empty;
    public string CfdiUuid { get; set; } = string.Empty;
    public int VendorId { get; set; }
    public string VendorRfc { get; set; } = string.Empty;
    public string VendorName { get; set; } = string.Empty;
    public DateTime InvoiceDateUtc { get; set; }
    public decimal CfdiNetAmount { get; set; }
    public string LiquidationFolio { get; set; } = string.Empty;
    public string TripFolio { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string ExpenseConcept { get; set; } = string.Empty;
    public decimal ExpenseAmount { get; set; }
    public bool ValidateTollAmount { get; set; } = true;
    public decimal TolerancePercent { get; set; }
    public decimal VarianceAmount { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string? DocumentFileName { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConciliaciondeCasetasIave.aspx (L736) - Vínculo de conciliación entre cruces TAG IAVE, viaje y cargos al operador.
/// </summary>
public class IaveTollReconciliationMatchRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int IaveTagTransactionId { get; set; }
    public string TagNumber { get; set; } = string.Empty;
    public string VehicleUnitNumber { get; set; } = string.Empty;
    public int? TripAssignmentId { get; set; }
    public string TripFolio { get; set; } = string.Empty;
    public string? OperatorName { get; set; }
    public string TollBoothName { get; set; } = string.Empty;
    public DateTime CrossingDateTimeUtc { get; set; }
    public decimal DebitedAmount { get; set; }
    public decimal ExpectedAmount { get; set; }
    public decimal VarianceAmount { get; set; }
    public string ConciliationMode { get; set; } = "MANUAL";
    public bool ChargedToOperator { get; set; }
    public decimal OperatorChargeAmount { get; set; }
    public string Status { get; set; } = "CONCILIADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConciliacionDevolucion.aspx (L737) - Aplicación de notas de crédito a facturas CxP con control de periodo contable.
/// </summary>
public class CreditNotePayableApplicationRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int CreditNoteId { get; set; }
    public string CreditNoteFolio { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public int PayableInvoiceId { get; set; }
    public string PayableInvoiceFolio { get; set; } = string.Empty;
    public DateTime InvoiceDueDateUtc { get; set; }
    public DateTime ApplicationDateUtc { get; set; }
    public decimal AppliedAmount { get; set; }
    public decimal CreditNoteBalanceBefore { get; set; }
    public decimal CreditNoteBalanceAfter { get; set; }
    public decimal InvoiceBalanceBefore { get; set; }
    public decimal InvoiceBalanceAfter { get; set; }
    public string AgingBucket { get; set; } = "VIGENTE";
    public string? SpeiTrackingReference { get; set; }
    public string Status { get; set; } = "APLICADO";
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
/// brwConciliacionSupervisorTractores.aspx (L738) - Relación célula supervisor vs universo de tractocamiones.
/// </summary>
public class SupervisorUnitCellAssignmentRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int SupervisorId { get; set; }
    public string SupervisorName { get; set; } = string.Empty;
    public string CellCode { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public string TractorPlate { get; set; } = string.Empty;
    public string FleetSegment { get; set; } = "TRACTOCAMION";
    public DateTime AssignmentDateUtc { get; set; }
    public string Status { get; set; } = "ASIGNADA";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwconciliaciontarjetacredito.aspx (L739) - Conciliación de estados de cuenta de tarjetas corporativas vs gastos.
/// </summary>
public class CorporateCreditCardStatementLineRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int CorporateExpenseCardId { get; set; }
    public string CardNumberMasked { get; set; } = string.Empty;
    public string StatementPeriod { get; set; } = string.Empty;
    public DateTime TransactionDateUtc { get; set; }
    public string MerchantName { get; set; } = string.Empty;
    public string AuthorizationCode { get; set; } = string.Empty;
    public decimal ChargedAmount { get; set; }
    public string? MatchedExpenseFolio { get; set; }
    public decimal MatchedExpenseAmount { get; set; }
    public decimal VarianceAmount { get; set; }
    public string CurrencyCode { get; set; } = "MXN";
    public string ReconciliationStatus { get; set; } = "PENDIENTE";
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
