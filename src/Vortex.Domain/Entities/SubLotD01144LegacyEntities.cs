using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// brwConciliarManiobrasFactura.aspx (L746) - Conciliación de vales de maniobra contra factura proveedor y envío a CxP.
/// </summary>
public class ManeuverInvoiceReconciliationRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int VendorInvoiceId { get; set; }
    public int VendorId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public int ManeuverVoucherId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public string VendorName { get; set; } = string.Empty;
    public DateTime ManeuverDateUtc { get; set; }
    public decimal ManeuverAmount { get; set; }
    public int? LinkedCxPId { get; set; }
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
/// brwConciliarSalidasAlmacenConsignaFactura.aspx (L747) - Conciliación de salidas de almacén en consigna contra subtotal de factura y envío a CxP.
/// </summary>
public class ConsignmentWarehouseExitInvoiceLinkRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int VendorInvoiceId { get; set; }
    public int VendorId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public int WarehouseExitId { get; set; }
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public string VendorName { get; set; } = string.Empty;
    public DateTime ExitDateUtc { get; set; }
    public decimal Quantity { get; set; }
    public decimal ExitAmount { get; set; }
    public int? LinkedCxPId { get; set; }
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
/// brwConciliarValeManiobrasFactura.aspx (L748) - Conciliación de vales de maniobras de patio por pedido y contenedor contra factura proveedor.
/// </summary>
public class YardManeuverVoucherInvoiceLinkRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int VendorInvoiceId { get; set; }
    public int VendorId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public int YardVoucherId { get; set; }
    public int OrderId { get; set; }
    public string ContainerNumber { get; set; } = string.Empty;
    public string VendorName { get; set; } = string.Empty;
    public DateTime VoucherDateUtc { get; set; }
    public decimal VoucherTotalAmount { get; set; }
    public int? LinkedCxPId { get; set; }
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
/// brwConciliarViajePermisionarioFactura.aspx (L749) - Conciliación de bitácoras de viajes permisionarios contra factura de proveedor.
/// </summary>
public class PermitCarrierTripInvoiceLinkRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int VendorInvoiceId { get; set; }
    public int VendorId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public int TripBitacoraId { get; set; }
    public int OrderId { get; set; }
    public string ContainerNumber { get; set; } = string.Empty;
    public string CarrierVendorName { get; set; } = string.Empty;
    public DateTime TripDateUtc { get; set; }
    public decimal TripTotalAmount { get; set; }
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
/// brwconfigidgrupowhatsappporreglasusuario.aspx (L750) - Configuración de ID de grupo WhatsApp por reglas de validación y usuario.
/// </summary>
public class UserValidationRuleWhatsAppGroupRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int TargetUserId { get; set; }
    public string TargetUsername { get; set; } = string.Empty;
    public string RuleCode { get; set; } = string.Empty;
    public string RuleDescription { get; set; } = string.Empty;
    public string WhatsAppGroupId { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConfiguracionBeneficiarioCFDI.aspx (L751) - Configuración de nodos XML (HabilitarConfiguracion, Localidad, Colonia) por beneficiario CFDI.
/// </summary>
public class BeneficiaryCfdiXmlNodeConfigRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BeneficiaryId { get; set; }
    public string BeneficiaryName { get; set; } = string.Empty;
    public string BeneficiaryRfc { get; set; } = string.Empty;
    public bool EnableConfiguration { get; set; }
    public bool IncludeLocalityNode { get; set; }
    public bool IncludeColonyNode { get; set; }
    public string? LastChangeAuditLog { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
