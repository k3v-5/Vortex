using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Concepto autorizado de viáticos y caja chica con topes y enlace contable (AbcViaticosGastos.aspx / stp_ConceptoViaticosGastos_*).
/// </summary>
public class TravelExpenseConceptCatalog : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ConceptName { get; set; } = string.Empty;
    public decimal TopeInter { get; set; }
    public decimal TopeTransCar { get; set; }
    public bool RequiresReceipt { get; set; } = true;
    public bool BreakDownTaxes { get; set; }
    public bool IsReimbursement { get; set; }
    public bool IsExpenseRequest { get; set; }
    public bool IsPettyCash { get; set; }
    public bool RelateToOperatorAccountingAccount { get; set; }
    public int? AccountingAccountId { get; set; }
    public string AccountingAccountCode { get; set; } = string.Empty;
    public string AccountingAccountName { get; set; } = string.Empty;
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
/// Dispositivos vinculados a aplicaciones móviles de operadores (abcVortexMovilAcceso.aspx / stp_VortexMovilOperador_List).
/// </summary>
public class TelecomMobileLinkedDevice : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TelecomMobileAppAccessId { get; set; }
    public TelecomMobileAppAccess? MobileAppAccess { get; set; }
    public int WorkerId { get; set; }
    public string WorkerFullName { get; set; } = string.Empty;
    public string ApplicationName { get; set; } = string.Empty;
    public string DeviceIdentifier { get; set; } = string.Empty;
    public string DeviceModel { get; set; } = string.Empty;
    public bool IsLinked { get; set; } = true;
    public DateTime LinkedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UnlinkedAtUtc { get; set; }
    public string? UnlinkedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Notas de versión y actualizaciones del sistema Vortex ERP (actualizacion.aspx / stp_actualizacion_List).
/// </summary>
public class SystemReleaseNote : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string VersionNumber { get; set; } = string.Empty;
    public string ReleaseTitle { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string ModuleTag { get; set; } = "CORE";
    public string ChangeType { get; set; } = "NEW";
    public string? VideoUrl { get; set; }
    public DateTime ReleasedAtUtc { get; set; } = DateTime.UtcNow;
    public bool IsPublished { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Tokens criptográficos de confirmación de correo electrónico por dominio (ActualizarContrasena.aspx / stp_TokenConfirmacion_Insert).
/// </summary>
public class UserEmailConfirmationToken : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? ConfirmedAtUtc { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string NotificationTrackingId { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
