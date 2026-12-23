using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

// =================================================================================================
// Sub-lot D-01.165 Entities (PARITY_MATRIX L872-L877)
// =================================================================================================

/// <summary>L872: Liberación y bloqueo de facturas por fecha inicio de ruta (brwLiberarFacturaConFechaInicio.aspx).</summary>
public class InvoiceStartDateReleaseRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int InvoiceId { get; set; }
    public string Serie { get; set; } = string.Empty;
    public int Folio { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime RouteStartDateUtc { get; set; } = DateTime.UtcNow;
    public int CartaPorteId { get; set; }
    public int OrderId { get; set; }
    public string Currency { get; set; } = "PESOS";
    public decimal TotalAmount { get; set; }
    public bool IsReleased { get; set; }
    public string? LastActionBy { get; set; }
    public DateTime? LastActionAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L873: Auxiliar y libro mayor de cuentas contables (brwLibroMayor.aspx).</summary>
public class GeneralLedgerMayorEntryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int MajorAccountId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string AccountDescription { get; set; } = string.Empty;
    public string VoucherNumber { get; set; } = string.Empty;
    public string VoucherType { get; set; } = "DIARIO";
    public DateTime VoucherDateUtc { get; set; } = DateTime.UtcNow;
    public string CostCenterCode { get; set; } = string.Empty;
    public decimal OpeningBalance { get; set; }
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L874: Enlace y cancelación de VINs de madrina a bitácora (brwLigarVinesMadrina.aspx).</summary>
public class CarrierRigVinBitacoraLinkRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string VinCode { get; set; } = string.Empty;
    public string ReferenceCode { get; set; } = string.Empty;
    public int? BitacoraId { get; set; }
    public bool IsLinked { get; set; }
    public string LinkReason { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDIENTE";
    public string? CanceledBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L875: Control operativo de viajes, KMs reales y gastos en liquidación (brwLiquidacion.aspx).</summary>
public class DriverTripSettlementControlRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int SettlementId { get; set; }
    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public int BitacoraId { get; set; }
    public string BitacoraFolio { get; set; } = string.Empty;
    public int BaseLocationId { get; set; }
    public decimal CalculatedSalaryAmount { get; set; }
    public decimal EstimatedKm { get; set; }
    public decimal RealKm { get; set; }
    public bool IsExcludedFromSettlement { get; set; }
    public bool AdvanceExpenseSettled { get; set; }
    public bool TramosLinked { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L876: Saldos de liquidaciones anteriores agrupables a convenio de pago (brwLiquidacionAnterioraConvenio.aspx).</summary>
public class PriorSettlementAgreementBalanceRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int WorkerId { get; set; }
    public string WorkerName { get; set; } = string.Empty;
    public string SettlementFolio { get; set; } = string.Empty;
    public decimal PendingBalanceAmount { get; set; }
    public string AgreementConcept { get; set; } = string.Empty;
    public string PaymentFrequency { get; set; } = "SEMANAL";
    public int PromissoryNotesCount { get; set; }
    public DateTime? StartDateUtc { get; set; }
    public string GroupedAgreementFolio { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDIENTE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L877: Auditoría de rendimiento y bono/penalización de diésel por operador (brwliquidacionbonocombustible.aspx).</summary>
public class SettlementFuelBonusAuditRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string SettlementFolio { get; set; } = string.Empty;
    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public decimal TotalDistanceKm { get; set; }
    public decimal TotalDieselLitersReal { get; set; }
    public decimal TotalDieselLitersExpected { get; set; }
    public decimal TargetKmPerLiter { get; set; }
    public decimal UnitBonusRatePerLiter { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
