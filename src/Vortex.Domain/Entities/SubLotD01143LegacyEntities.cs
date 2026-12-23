using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// brwConciliarArrendamientoFactura.aspx (L740) - Conciliación de unidades arrendadas contra factura de proveedor.
/// </summary>
public class LeaseInvoiceUnitReconciliationRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int VendorInvoiceId { get; set; }
    public int VendorId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public string UnitSubtype { get; set; } = "TRACTOCAMION";
    public decimal LeaseAmount { get; set; }
    public decimal InvoiceTotalAmount { get; set; }
    public int? LinkedCxPId { get; set; }
    public string Status { get; set; } = "CONCILIADO";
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
/// brwConciliarCargasBitacoras.aspx (L741) - Relación de cargas diésel con bitácoras de viaje.
/// </summary>
public class FuelLoadTripBitacoraLinkRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int FuelLoadingEventId { get; set; }
    public string FuelLoadingFolio { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public int TripAssignmentId { get; set; }
    public string TripBitacoraFolio { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public DateTime FuelDateUtc { get; set; }
    public decimal LitersLoaded { get; set; }
    public decimal KilometersDelta { get; set; }
    public decimal CalculatedYieldKmL { get; set; }
    public bool IsSettled { get; set; }
    public string Status { get; set; } = "RELACIONADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConciliarCargasDieselConCxP.aspx (L742) - Conciliación de cargas diésel directamente contra registro CxP.
/// </summary>
public class FuelLoadCxPLinkLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int CxPInvoiceId { get; set; }
    public string CxPFolio { get; set; } = string.Empty;
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public int FuelLoadingEventId { get; set; }
    public int? VoucherId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public decimal Liters { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineAmount { get; set; }
    public string Status { get; set; } = "CONCILIADO_CXP";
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
/// brwConciliarCargasDieselFactura.aspx (L743) - Conciliación de cargas diésel contra factura proveedor con comisión y margen CxP.
/// </summary>
public class FuelInvoiceChargeReconciliationRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int VendorInvoiceId { get; set; }
    public int VendorId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public int FuelLoadingEventId { get; set; }
    public int? VoucherId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public decimal Liters { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineAmount { get; set; }
    public decimal InvoiceDiscount { get; set; }
    public decimal InvoiceCommission { get; set; }
    public decimal InvoiceCommissionVat { get; set; }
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
/// brwConciliarCasetasFactura.aspx (L744) - Conciliación de casetas de telepeaje contra factura concesionaria y envío a CxP.
/// </summary>
public class TollTicketInvoiceReconciliationRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int VendorInvoiceId { get; set; }
    public int VendorId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public int IaveTagTransactionId { get; set; }
    public string TagNumber { get; set; } = string.Empty;
    public string EconomicNumber { get; set; } = string.Empty;
    public string TollBoothName { get; set; } = string.Empty;
    public DateTime CrossingDateUtc { get; set; }
    public decimal TollAmount { get; set; }
    public int? LinkedCxPId { get; set; }
    public string Status { get; set; } = "EN_FACTURA";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConciliarCasetasIAVE.aspx (L745) - Conciliación de casetas IAVE (manual / batch Excel) contra factura proveedor y margen CxP.
/// </summary>
public class IaveInvoiceExcelReconciliationRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int VendorInvoiceId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public int IaveTagTransactionId { get; set; }
    public string TagNumber { get; set; } = string.Empty;
    public string VehicleUnitNumber { get; set; } = string.Empty;
    public string TollBoothName { get; set; } = string.Empty;
    public DateTime CrossingDateTimeUtc { get; set; }
    public decimal CrossingAmount { get; set; }
    public string SourceMode { get; set; } = "MANUAL";
    public int? LinkedCxPId { get; set; }
    public string Status { get; set; } = "RELACIONADA";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
