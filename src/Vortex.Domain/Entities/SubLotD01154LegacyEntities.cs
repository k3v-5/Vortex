using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// brwDetalleRuta.aspx (L806) - Tramos y pago de km operador en consulta de detalle de ruta.
/// </summary>
public class TripRouteDetailSegmentRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BitacoraId { get; set; }
    public string TripReference { get; set; } = string.Empty;
    public int SegmentOrder { get; set; }
    public string SegmentName { get; set; } = string.Empty;
    public string MovementType { get; set; } = "CARGADO";
    public decimal Kms { get; set; }
    public bool IsCriticalRoute { get; set; }
    public int? FoundRouteId { get; set; }
    public decimal LoadedDriverPayKms { get; set; }
    public decimal EmptyDriverPayKms { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwDetalleRuta.aspx (L806) - Casetas de detalle de ruta separando importe efectivo vs convenio.
/// </summary>
public class TripRouteDetailTollRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BitacoraId { get; set; }
    public string SegmentName { get; set; } = string.Empty;
    public string TollBoothName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public bool HasAgreement { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwDevolucionDeposito.aspx (L807) - Devolución y cancelación de depósitos/anticipos de clientes.
/// </summary>
public class ClientDepositReturnRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string DepositFolio { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public DateTime DepositDateUtc { get; set; } = DateTime.UtcNow;
    public decimal Amount { get; set; }
    public string Status { get; set; } = "ACTIVO";
    public int? AccountingAccountId { get; set; }
    public int? PolicyId { get; set; }
    public DateTime? CancellationDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwDevolucionesAlmacen.aspx (L808) - Entradas facturadas elegibles para devolución a proveedor.
/// </summary>
public class WarehouseEntryPendingReturnRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int EntryFolio { get; set; }
    public int InvoiceId { get; set; }
    public string SupplierRfc { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public DateTime EntryDateUtc { get; set; } = DateTime.UtcNow;
    public decimal OriginalQuantity { get; set; }
    public decimal AvailableQuantity { get; set; }
    public decimal UnitPrice { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwDevolucionesAlmacen.aspx (L808) - Devoluciones registradas contra nota de crédito y entrada de almacén.
/// </summary>
public class WarehouseSupplierReturnRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int EntryPendingReturnId { get; set; }
    public int EntryFolio { get; set; }
    public int InvoiceId { get; set; }
    public int CreditNoteId { get; set; }
    public decimal InitialCreditNoteBalance { get; set; }
    public decimal ReturnedQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalReturnAmount { get; set; }
    public string ReturnReason { get; set; } = string.Empty;
    public DateTime AppliedDateUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwdevolucionesuniformesbaja.aspx (L809) - Devoluciones de uniformes por baja de trabajador.
/// </summary>
public class EmployeeUniformTerminationReturnRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public DateTime TerminationDateUtc { get; set; } = DateTime.UtcNow;
    public string ItemCode { get; set; } = string.Empty;
    public string ItemDescription { get; set; } = string.Empty;
    public int ExpectedQuantity { get; set; }
    public int ReturnedQuantity { get; set; }
    public int MissingQuantity { get; set; }
    public decimal UnitReplacementCost { get; set; }
    public decimal PayrollDeductionAmount { get; set; }
    public bool ApplyPayrollDeduction { get; set; }
    public string ReturnStatus { get; set; } = "COMPLETA";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwdiagnosticofugasneumaticas.aspx (L810) - Diagnóstico de fugas neumáticas en unidades y remolques.
/// </summary>
public class PneumaticAirLeakDiagnosticRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string DiagnosticFolio { get; set; } = string.Empty;
    public string UnitNumber { get; set; } = string.Empty;
    public string AxleOrCircuit { get; set; } = string.Empty;
    public string ComponentLocation { get; set; } = string.Empty;
    public decimal MinimumSafePsi { get; set; }
    public decimal MeasuredPsi { get; set; }
    public decimal PressureDropPsiPerMin { get; set; }
    public bool RequiresOutOfService { get; set; }
    public string Severity { get; set; } = "MODERADA";
    public string DiagnosticStatus { get; set; } = "DETECTADA";
    public string? WorkOrderFolio { get; set; }
    public DateTime InspectedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwdictamenesajustadorsiniestros.aspx (L811) - Dictámenes de ajustador de seguros para siniestros.
/// </summary>
public class InsuranceAdjusterDictamenRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ClaimFolio { get; set; } = string.Empty;
    public string BitacoraFolio { get; set; } = string.Empty;
    public string UnitNumber { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string AdjusterName { get; set; } = string.Empty;
    public string InsurerCompany { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public DateTime IncidentDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? DictamenDateUtc { get; set; }
    public string LiabilityDetermination { get; set; } = "EN_ANALISIS";
    public decimal EstimatedDamageAmount { get; set; }
    public decimal DeductibleAmount { get; set; }
    public decimal RecoveredAmount { get; set; }
    public decimal NetExposureAmount { get; set; }
    public string DictamenStatus { get; set; } = "ABIERTO";
    public string? DictamenNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
