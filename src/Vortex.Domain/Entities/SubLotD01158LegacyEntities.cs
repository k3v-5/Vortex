using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// brwempresascrm.aspx (L830) - Directorio de empresas prospecto/cliente CRM y ejecutivos vinculados.
/// </summary>
public class CrmCompanyDirectoryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string CommercialName { get; set; } = string.Empty;
    public string? LegalName { get; set; }
    public string? TaxRfc { get; set; }
    public int CompanyTypeId { get; set; }
    public string CompanyTypeName { get; set; } = string.Empty;
    public string? IndustryName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? ReferralChannelName { get; set; }
    public string? ReferralDetails { get; set; }
    public string Status { get; set; } = "ACTIVA";
    public string? AssignedExecutiveNames { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwEntradaAlmacen.aspx (L831) - Monitor de entradas de almacén vs órdenes de compra y pólizas CxP.
/// </summary>
public class WarehousePurchaseEntryMonitorRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string PurchaseOrderFolio { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string PartDescription { get; set; } = string.Empty;
    public string? DestinationUnit { get; set; }
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public string? InvoiceFolio { get; set; }
    public DateTime? EntryDateUtc { get; set; }
    public decimal OrderedQty { get; set; }
    public decimal ReceivedQty { get; set; }
    public decimal PendingDiffQty { get; set; }
    public string EntryStatus { get; set; } = "AUTORIZADA";
    public bool CxPPolicyApplied { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwEnvioReciboLiquidaciones.aspx (L832) - Envío de recibos PDF de liquidación por correo al operador.
/// </summary>
public class SettlementReceiptEmailDispatchRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int SettlementId { get; set; }
    public string SettlementFolio { get; set; } = string.Empty;
    public int WorkerId { get; set; }
    public int PeriodId { get; set; }
    public string WorkerName { get; set; } = string.Empty;
    public string? WorkerEmail { get; set; }
    public DateTime SettlementDateUtc { get; set; } = DateTime.UtcNow;
    public string? PdfAttachmentName { get; set; }
    public bool HasPdfGenerated { get; set; }
    public bool EmailSent { get; set; }
    public DateTime? EmailSentAtUtc { get; set; }
    public string? SentBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwequipopermisionarios.aspx (L833) - Padrón de tractocamiones, remolques, seguros y operadores permisionarios.
/// </summary>
public class PermitCarrierEquipmentRosterRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public string VehicleYear { get; set; } = string.Empty;
    public string VehicleConfiguration { get; set; } = string.Empty;
    public string DriverFullName { get; set; } = string.Empty;
    public string DriverLicenseNumber { get; set; } = string.Empty;
    public string? Trailer1Plate { get; set; }
    public string InsuranceCarrier { get; set; } = string.Empty;
    public string InsurancePolicyNumber { get; set; } = string.Empty;
    public DateTime InsuranceExpirationDateUtc { get; set; } = DateTime.UtcNow;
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
/// brwespecificacionesdecentrodecosto.aspx (L834) - Desglose de importes de centro de costo por Base, Madrina y Trabajador.
/// </summary>
public class CostCenterSpecificationDetailRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string SpecCategory { get; set; } = "BASE";
    public int ItemNumber { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public string CostCenterCode { get; set; } = string.Empty;
    public decimal Amount { get; set; }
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
/// brwEstadoResultados.aspx (L835) - Estado de resultados / balance general con presupuesto y costo por km.
/// </summary>
public class IncomeStatementReportLineRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int ReportConfigId { get; set; }
    public int CostCenterId { get; set; }
    public int PeriodYear { get; set; }
    public int PeriodMonth { get; set; }
    public int ConceptId { get; set; }
    public string ConceptCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public string SubtitleGroup { get; set; } = string.Empty;
    public string StatementType { get; set; } = "ESTADO DE RESULTADOS";
    public decimal ActualAmount { get; set; }
    public decimal BudgetAmount { get; set; }
    public decimal KilometersTotal { get; set; }
    public string? DrilldownToken { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
