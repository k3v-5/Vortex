using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

// =================================================================================================
// Sub-lot D-01.172 Entities (PARITY_MATRIX L914-L919)
// =================================================================================================

/// <summary>L914: Solicitudes de reposición de caja chica sobre movimientos comprobados (brwMovimientoCajaChicaSol.aspx).</summary>
public class PettyCashReplenishmentRequestRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string MovementFolio { get; set; } = string.Empty;
    public int PettyCashBoxId { get; set; }
    public string PettyCashBoxName { get; set; } = string.Empty;
    public string ApplicantName { get; set; } = string.Empty;
    public decimal VerifiedAmount { get; set; }
    public DateTime MovementDateUtc { get; set; } = DateTime.UtcNow.Date;
    public string Status { get; set; } = "COMPROBADO";
    public string PaymentMethod { get; set; } = "TRANSFERENCIA";
    public string RequestToken { get; set; } = string.Empty;
    public string RequestedBy { get; set; } = string.Empty;
    public DateTime? RequestedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L915: Autorización y desautorización de solicitudes de reposición de caja chica (brwMovimientoReposicionAut.aspx).</summary>
public class PettyCashReplenishmentReleaseRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ReplenishmentFolio { get; set; } = string.Empty;
    public string PettyCashBoxName { get; set; } = string.Empty;
    public string BeneficiaryName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime RequestDateUtc { get; set; } = DateTime.UtcNow.Date;
    public string Status { get; set; } = "ACTIVO";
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

/// <summary>L916-L917: Auxiliar de movimientos bancarios, saldo corrido y estados de cuenta PDF mensuales (brwMovimientosBanco[Editar].aspx).</summary>
public class BankLedgerMovementLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string CounterpartyAccount { get; set; } = string.Empty;
    public string MovementType { get; set; } = "TRANSFERENCIA";
    public int MovementDirection { get; set; } = 1;
    public string Concept { get; set; } = string.Empty;
    public string BeneficiaryName { get; set; } = string.Empty;
    public string ReferenceCode { get; set; } = string.Empty;
    public int DepositId { get; set; }
    public DateTime MovementDateUtc { get; set; } = DateTime.UtcNow.Date;
    public decimal InitialBalance { get; set; }
    public decimal WithdrawalAmount { get; set; }
    public decimal DepositAmount { get; set; }
    public string PolicyNumber { get; set; } = string.Empty;
    public string PolicyStatus { get; set; } = "Activa";
    public int AttachedDocCount { get; set; }
    public string StatementPdfFileName { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L918: Movimientos internos de patio / hostler / shunters (brwmovimientospatio.aspx).</summary>
public class InternalYardHostlerMovementRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string YardName { get; set; } = string.Empty;
    public string TrailerOrContainerCode { get; set; } = string.Empty;
    public string OriginSpot { get; set; } = string.Empty;
    public string DestinationSpot { get; set; } = string.Empty;
    public string HostlerUnitCode { get; set; } = string.Empty;
    public string HostlerDriverName { get; set; } = string.Empty;
    public string MovementType { get; set; } = "ANDEN";
    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "SOLICITADO";
    public string Priority { get; set; } = "NORMAL";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>L919: Despacho y registro de tramos/cierre en movimientos transfer (brwMovimientosTransfer.aspx).</summary>
public class InternationalTransferMovementLegRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public string Trailer1Code { get; set; } = string.Empty;
    public string Trailer2Code { get; set; } = string.Empty;
    public int OriginLocalityId { get; set; }
    public string OriginLocalityName { get; set; } = string.Empty;
    public int DestinationLocalityId { get; set; }
    public string DestinationLocalityName { get; set; } = string.Empty;
    public int TransferSegmentId { get; set; }
    public string SegmentDescription { get; set; } = string.Empty;
    public string SegmentStatus { get; set; } = "ASIGNADO";
    public DateTime AssignedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAtUtc { get; set; }
    public string CompletedBy { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
