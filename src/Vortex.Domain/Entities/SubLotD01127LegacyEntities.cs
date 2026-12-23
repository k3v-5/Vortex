using System;

namespace Vortex.Domain.Entities;

/// <summary>
/// Entidad de paridad legacy para brwAutorizaCasetas.aspx (Fleet.TollBoothReplenishmentAuthorizationRecords - dbo.e_CasetasAutorizacion).
/// </summary>
public class TollBoothReplenishmentAuthorizationRecord
{
    public long Id { get; set; }
    public int CompanyId { get; set; }
    public long LogbookId { get; set; } // Idbitacoras
    public long UnitId { get; set; }
    public long OperatorEmployeeId { get; set; }
    public string RouteName { get; set; } = string.Empty;
    public string BoothName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string TagNumber { get; set; } = string.Empty;
    public string AuthorizationStatus { get; set; } = "PENDIENTE"; // PENDIENTE, AUTORIZADA, CANCELADA, ELIMINADO
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string RequestedBy { get; set; } = string.Empty;
    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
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
/// Entidad de paridad legacy para brwAutorizacionCXP.aspx (Billing.VendorAccountsPayableAuthorizationRecords - dbo.e_CXP_Autorizacion).
/// </summary>
public class VendorAccountsPayableAuthorizationRecord
{
    public long Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public long VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string InvoiceSeries { get; set; } = string.Empty;
    public string InvoiceNumber { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string CurrencyCode { get; set; } = "MXN";
    public string Origin { get; set; } = "COMPRAS"; // COMPRAS, SERVICIOS, PROVEEDORES_SIN_REF
    public long? PurchaseInvoiceId { get; set; }
    public string AuthorizationStatus { get; set; } = "PENDIENTE"; // PENDIENTE, AUTORIZADA, RECHAZADA
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? RejectionReason { get; set; }
    public string RegisteredBy { get; set; } = string.Empty;
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Entidad de paridad legacy para brwAutorizacionFacturaProveedor.aspx (Billing.VendorTaxInvoiceApprovalRecords - dbo.e_SolicitudesFacturaProveedor).
/// </summary>
public class VendorTaxInvoiceApprovalRecord
{
    public long Id { get; set; }
    public int CompanyId { get; set; }
    public long RequestId { get; set; } // idSolicitud
    public long VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string VendorEmail { get; set; } = string.Empty;
    public string InvoiceSeries { get; set; } = string.Empty;
    public string InvoiceNumber { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public DateTime DocumentDate { get; set; } = DateTime.UtcNow;
    public decimal Subtotal { get; set; }
    public decimal VatAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string InstructionLettersSummary { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDIENTE"; // PENDIENTE, AUTORIZADA, RECHAZADA, CONFIRMADO
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public long? GeneratedAccountsPayableId { get; set; }
    public string? ApprovalComments { get; set; }
    public bool IsInstructionLetterReleased { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Entidad de paridad legacy para brwautorizaciongenerica.aspx (Governance.GenericTokenAuthorizationRecords - dbo.e_AutorizacionesGenericas).
/// </summary>
public class GenericTokenAuthorizationRecord
{
    public long Id { get; set; }
    public int CompanyId { get; set; }
    public string AuthorizationToken { get; set; } = string.Empty;
    public string TargetModule { get; set; } = string.Empty;
    public string TargetEntityId { get; set; } = string.Empty;
    public string RequestedBy { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public bool IsUsed { get; set; }
    public DateTime? UsedAtUtc { get; set; }
    public string? UsedBy { get; set; }
    public int ResponseStatusCode { get; set; }
    public string ResultMessage { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Entidad de paridad legacy para brwAutorizacionPedidosDespacho.aspx (Commercial.DispatchOrderAuthorizationRecords - dbo.e_SolicitudDespachoPedido).
/// </summary>
public class DispatchOrderAuthorizationRecord
{
    public long Id { get; set; }
    public int CompanyId { get; set; }
    public long OrderId { get; set; } // idPedido
    public string LoadNumber { get; set; } = string.Empty;
    public long CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string SalesAgreement { get; set; } = string.Empty;
    public DateTime? LoadingAppointmentStart { get; set; }
    public DateTime? LoadingAppointmentEnd { get; set; }
    public string OriginCity { get; set; } = string.Empty;
    public string DestinationCity { get; set; } = string.Empty;
    public string GoodsDescription { get; set; } = string.Empty;
    public decimal WeightKg { get; set; }
    public decimal VolumeM3 { get; set; }
    public string Status { get; set; } = "PENDIENTE"; // PENDIENTE, AUTORIZADO, RECHAZADO
    public string? ValidatedBy { get; set; }
    public DateTime? ValidatedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Entidad de paridad legacy para brwAutorizacionRequisicionPersonal.aspx (Payroll.PersonnelRequisitionAuthorizationRecords - dbo.e_RequisicionPersonal_Autorizacion).
/// </summary>
public class PersonnelRequisitionAuthorizationRecord
{
    public long Id { get; set; }
    public int CompanyId { get; set; }
    public string RequisitionNumber { get; set; } = string.Empty;
    public long DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public long JobPositionId { get; set; }
    public string JobPositionTitle { get; set; } = string.Empty;
    public int RequestedHeadcount { get; set; }
    public decimal MonthlySalaryBudget { get; set; }
    public DateTime? RequiredStartDate { get; set; }
    public string Status { get; set; } = "PENDIENTE"; // PENDIENTE, AUTORIZADA, RECHAZADA
    public DateTime? HumanResourcesApprovalDate { get; set; }
    public string? HumanResourcesApprovedBy { get; set; }
    public DateTime? ExecutiveApprovalDate { get; set; }
    public string? ExecutiveApprovedBy { get; set; }
    public string RequestedBy { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; } = DateTime.UtcNow;
    public string? Comments { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
