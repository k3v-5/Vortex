using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

// =================================================================================================
// Sub-lot D-01.171 Entities (PARITY_MATRIX L908-L913)
// =================================================================================================

/// <summary>L908: Autorización individual y masiva de movimientos de caja chica (brwMovimientoCajaChicaAut.aspx).</summary>
public class PettyCashMovementAuthRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string MovementFolio { get; set; } = string.Empty;
    public string PettyCashBoxName { get; set; } = string.Empty;
    public string ApplicantName { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime MovementDateUtc { get; set; } = DateTime.UtcNow.Date;
    public string Status { get; set; } = "PENDIENTE";
    public string Observations { get; set; } = string.Empty;
    public string DecisionBy { get; set; } = string.Empty;
    public DateTime? DecisionAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L909: Comprobación, liquidación de saldos y ajuste vía nómina en caja chica (brwMovimientoCajaChicaComprobante.aspx).</summary>
public class PettyCashVoucherClearanceRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string MovementFolio { get; set; } = string.Empty;
    public int PettyCashBoxId { get; set; }
    public string PettyCashBoxName { get; set; } = string.Empty;
    public string ApplicantName { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public decimal VerifiedAmount { get; set; }
    public DateTime MovementDateUtc { get; set; } = DateTime.UtcNow.Date;
    public DateTime? DeliveryDateUtc { get; set; }
    public DateTime? ReplenishmentDateUtc { get; set; }
    public string Status { get; set; } = "AUTORIZADO";
    public string PayrollAdjustmentType { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public string ClearanceActionNote { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L910: Confirmación de entrega de movimientos autorizados de caja chica (brwMovimientoCajaChicaConfirma.aspx).</summary>
public class PettyCashDeliveryConfirmationRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string MovementFolio { get; set; } = string.Empty;
    public string PettyCashBoxName { get; set; } = string.Empty;
    public string BeneficiaryName { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime MovementDateUtc { get; set; } = DateTime.UtcNow.Date;
    public string DeliveryStatus { get; set; } = "AUTORIZADO";
    public string ConfirmedBy { get; set; } = string.Empty;
    public DateTime? ConfirmedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L911: Histórico de reposiciones y validación operativa de caja chica (brwMovimientoCajaChicaHist.aspx).</summary>
public class PettyCashReplenishmentHistoryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string MovementFolio { get; set; } = string.Empty;
    public string PettyCashBoxName { get; set; } = string.Empty;
    public string ReplenishmentBatchFolio { get; set; } = string.Empty;
    public string BeneficiaryName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime MovementDateUtc { get; set; } = DateTime.UtcNow.Date;
    public string ReplenishmentStatus { get; set; } = "PENDIENTE";
    public string DecisionBy { get; set; } = string.Empty;
    public DateTime? DecisionAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L912-L913: Cola de movimientos autorizados para reposición o cierre sin reposición (brwMovimientoCajaChicaRep / SinRep).</summary>
public class PettyCashReplenishmentQueueRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string MovementFolio { get; set; } = string.Empty;
    public string PettyCashBoxName { get; set; } = string.Empty;
    public string BeneficiaryName { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime MovementDateUtc { get; set; } = DateTime.UtcNow.Date;
    public string AuthorizationStatus { get; set; } = "AUTORIZADO";
    public bool IsReplenished { get; set; }
    public string ReplenishmentMode { get; set; } = "PENDIENTE";
    public string ReplenishmentBatchFolio { get; set; } = string.Empty;
    public string ReplenishedBy { get; set; } = string.Empty;
    public DateTime? ReplenishedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
