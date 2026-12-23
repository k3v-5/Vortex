using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Política de complejidad y vigencia de contraseñas asociada a un perfil de seguridad (abcPerfiles.aspx).
/// </summary>
public class SecurityProfilePasswordPolicy : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SecurityProfileRoleId { get; set; }
    public SecurityProfileRole? SecurityProfileRole { get; set; }

    public int MinPasswordLength { get; set; } = 6;
    public int RequireUppercaseCount { get; set; }
    public int RequireLowercaseCount { get; set; }
    public int RequireNumericCount { get; set; }
    public int RequireSpecialCount { get; set; }
    public int PasswordExpiryDays { get; set; } = 30;
    public bool PropagateToAssignedUsers { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Matriz de permisos por módulo/nodo asignada a un perfil de seguridad (r_Perfil_ModuloPermisos).
/// </summary>
public class SecurityProfileModulePermission : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SecurityProfileRoleId { get; set; }
    public SecurityProfileRole? SecurityProfileRole { get; set; }

    public int ModuleNodeId { get; set; }
    public int? ParentModuleNodeId { get; set; }
    public string ModuleName { get; set; } = string.Empty;
    public bool CanAccess { get; set; } = true;
    public bool CanModify { get; set; }
    public bool CanDelete { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Satélite de control operativo y candados por tipo de póliza del periodo contable (abcPeriodosDeContabilidad.aspx).
/// </summary>
public class AccountingPeriodLegacyControl : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int AccountingPeriodId { get; set; }
    public AccountingPeriod? AccountingPeriod { get; set; }

    public bool ReleaseForAccounting { get; set; }
    public bool RecalculateRequested { get; set; }
    public DateTime? RecalculatedAtUtc { get; set; }
    public string? RecalculatedBy { get; set; }

    public bool AllowJournalVouchers { get; set; } = true;
    public bool AllowExpenseVouchers { get; set; } = true;
    public bool AllowIncomeVouchers { get; set; } = true;
    public bool AllowClosingVouchers { get; set; } = true;
    public bool IsExtraordinaryPeriod { get; set; }

    public DateTime? OpenedAtUtc { get; set; }
    public string? OpenedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
