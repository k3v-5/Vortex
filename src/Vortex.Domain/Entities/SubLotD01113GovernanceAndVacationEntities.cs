using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Historial de hashes de contraseña por usuario para prevenir reutilización (abcUsuarios.aspx / stp_PerfilesConsultarLog).
/// </summary>
public class UserPasswordHistoryLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public SystemUser? User { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Suscripción y parámetro umbral de alertas operativas por usuario (abcUsuarios_v2.aspx / e_AlertaUsuarioConfiguracion).
/// </summary>
public class UserAlertConfigurationRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public SystemUser? User { get; set; }
    public int AlertId { get; set; }
    public string AlertCode { get; set; } = string.Empty;
    public string AlertName { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public int ParameterValue { get; set; }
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
/// Excepciones o permisos de reglas de negocio por usuario (abcUsuarios_v2.aspx / stp_ReglasUsuarios_Select).
/// </summary>
public class UserBusinessRuleOverrideRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public SystemUser? User { get; set; }
    public int RuleId { get; set; }
    public string RuleCode { get; set; } = string.Empty;
    public string RuleDescription { get; set; } = string.Empty;
    public string MenuOption { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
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
/// Configuración de canales de notificación habilitados por usuario (abcUsuarios_v2.aspx / stp_NotificacionesUsuarios_Select).
/// </summary>
public class UserNotificationChannelRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public SystemUser? User { get; set; }
    public int NotificationId { get; set; }
    public string ChannelMedium { get; set; } = "EMAIL";
    public string Description { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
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
/// Suscripción de usuarios a reportes automáticos programados (abcUsuarios_v2.aspx / r_Usuarios_ReportesAutomaticos).
/// </summary>
public class UserAutoReportSubscriptionRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public SystemUser? User { get; set; }
    public int AutoReportId { get; set; }
    public string ReportName { get; set; } = string.Empty;
    public string RecipientTo { get; set; } = string.Empty;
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
/// Credenciales de acceso portal para distribuidores y concesionarios (abcUsuariosDistribuidores.aspx).
/// </summary>
public class DistributorPortalCredential : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int DistributorId { get; set; }
    public DistributionCenter? Distributor { get; set; }
    public string DistributorCode { get; set; } = string.Empty;
    public string DistributorName { get; set; } = string.Empty;
    public string PortalUsername { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool PortalAccessEnabled { get; set; } = true;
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
/// Catálogo anual de periodos vacacionales por empresa (abcVacaciones.aspx / e_PeriodoVacacional).
/// </summary>
public class VacationFiscalPeriodCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int StartYear { get; set; }
    public int EndYear { get; set; }
    public string PeriodLabel { get; set; } = string.Empty;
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
/// Saldo y devengo vacacional por trabajador y periodo (abcVacaciones.aspx / r_Trabajado_PeriodoVacacional).
/// </summary>
public class EmployeeVacationPeriodBalance : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public int VacationPeriodId { get; set; }
    public VacationFiscalPeriodCatalog? VacationPeriod { get; set; }
    public int SeniorityYears { get; set; }
    public int EntitledDays { get; set; }
    public int ProportionalDays { get; set; }
    public int VacationBonusDays { get; set; }
    public decimal VacationBonusAmount { get; set; }
    public decimal RemainingBalanceDays { get; set; }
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
/// Desglose diario de días solicitados/disfrutados en incidencia de vacaciones y bitácora de desautorización (abcVacaciones.aspx / e_Incidencias_Vacaciones).
/// </summary>
public class EmployeeVacationDayDetail : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int VacationRequestId { get; set; }
    public VacationLeaveRequest? VacationRequest { get; set; }
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public int? VacationPeriodId { get; set; }
    public VacationFiscalPeriodCatalog? VacationPeriod { get; set; }
    public DateTime VacationDateUtc { get; set; }
    public bool IsPaid { get; set; }
    public string? PaidBy { get; set; }
    public DateTime? PaidAtUtc { get; set; }
    public string? ChiefDeauthorizedBy { get; set; }
    public DateTime? ChiefDeauthorizedAtUtc { get; set; }
    public string Status { get; set; } = "PENDIENTE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
