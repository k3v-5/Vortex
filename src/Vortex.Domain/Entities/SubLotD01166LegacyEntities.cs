using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

// =================================================================================================
// Sub-lot D-01.166 Entities (PARITY_MATRIX L878-L883)
// =================================================================================================

/// <summary>L878: Consulta y generación dual (Titular/Ayudante) de liquidación (brwLiquidacionConsulta_B1.aspx).</summary>
public class TeamDriverSettlementReadOnlyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TokenLiquidacion { get; set; } = string.Empty;
    public int PrimaryOperatorId { get; set; }
    public string PrimaryOperatorName { get; set; } = string.Empty;
    public int SecondaryOperatorId { get; set; }
    public string SecondaryOperatorName { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1m;
    public decimal PrimarySalary { get; set; }
    public decimal SecondarySalary { get; set; }
    public decimal PrimaryAdvances { get; set; }
    public decimal SecondaryAdvances { get; set; }
    public decimal PrimaryExpensesAndCredit { get; set; }
    public decimal SecondaryExpensesAndCredit { get; set; }
    public decimal PrimaryPerceptions { get; set; }
    public decimal SecondaryPerceptions { get; set; }
    public decimal PrimaryDeductions { get; set; }
    public decimal SecondaryDeductions { get; set; }
    public string BitacoraIdsCsv { get; set; } = string.Empty;
    public string Status { get; set; } = "BORRADOR";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L879: Detalle de deducciones, anticipos y descuentos de liquidación (brwliquidaciondeduccionesdetalle.aspx).</summary>
public class SettlementDeductionDetailLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int SettlementId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public string DeductionType { get; set; } = "ANTICIPO";
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string SatDeductionCode { get; set; } = string.Empty;
    public bool IsFiscalDeduction { get; set; }
    public string SourceReferenceFolio { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L880: Rentabilidad de viajes y margen operativo por orden (brwliquidacionesmargen.aspx).</summary>
public class TripSettlementMarginBiRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string OrderFolio { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public decimal TotalDistanceKm { get; set; }
    public decimal TotalRevenueMxn { get; set; }
    public decimal TotalDirectCostsMxn { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L881: Resumen ejecutivo de liquidaciones de operadores a destajo (brwliquidacionoperadoresresumen.aspx).</summary>
public class OperatorSettlementSummaryLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string SettlementFolio { get; set; } = string.Empty;
    public DateTime SettlementDateUtc { get; set; } = DateTime.UtcNow;
    public string OperatorName { get; set; } = string.Empty;
    public string SettlementType { get; set; } = "PORCENTAJE";
    public decimal TotalDistanceKm { get; set; }
    public decimal TotalFreightInvoicedAmount { get; set; }
    public decimal TotalPerceptionsAmount { get; set; }
    public decimal TotalDeductionsAmount { get; set; }
    public string Currency { get; set; } = "MXN";
    public string Status { get; set; } = "APLICADA";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L882: Recibos de nómina y timbrado CFDI 1.2 vinculados a liquidación (brwliquidacionrecibosnominasat.aspx).</summary>
public class SettlementPayrollSatReceiptRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string SettlementFolio { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string SatUuid { get; set; } = string.Empty;
    public DateTime? StampedAtUtc { get; set; }
    public decimal NetPayableAmount { get; set; }
    public string StampingStatus { get; set; } = "PENDIENTE";
    public string? StampError { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L883: Detalle de tramos y cálculo de pago por km o porcentaje en liquidación (brwliquidaciontramospago.aspx).</summary>
public class OperatorSettlementRouteLegPaymentRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int DriverTripSettlementId { get; set; }
    public string AssignmentOrderFolio { get; set; } = string.Empty;
    public string RouteOrigin { get; set; } = string.Empty;
    public string RouteDestination { get; set; } = string.Empty;
    public decimal DistanceKm { get; set; }
    public bool IsLoadedLeg { get; set; } = true;
    public decimal FreightBilledAmount { get; set; }
    public decimal RatePerKmOrPercent { get; set; }
    public string CalculationMode { get; set; } = "KM";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
