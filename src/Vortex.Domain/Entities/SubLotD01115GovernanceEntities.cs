using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Extensión 1:1 de metadatos operativos para reglas de validación y advertencias por empresa
/// (<c>abcValidacionesActiva.aspx</c> -> <c>v_ReglasValidacion</c>, <c>v_ReglasAdvertenciasConfirmacion</c>).
/// </summary>
public class ValidationRuleMetadataExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int WorkflowActiveValidationRuleId { get; set; }
    public WorkflowActiveValidationRule? ValidationRule { get; set; }
    public string RuleKind { get; set; } = "VALIDATION";
    public string CallSite { get; set; } = string.Empty;
    public string ConditionFunctionName { get; set; } = string.Empty;
    public string MenuOption { get; set; } = string.Empty;
    public string ComponentName { get; set; } = string.Empty;
    public string AspxScreen { get; set; } = string.Empty;
    public string ModuleName { get; set; } = string.Empty;
    public string StpRuleName { get; set; } = string.Empty;
    public bool IsCompanyParameter { get; set; }
    public string CompanyParameterField { get; set; } = string.Empty;
    public string CompanyParameterName { get; set; } = string.Empty;
    public string CompanyParameterDataType { get; set; } = "STRING";
    public string CompanyParameterValue { get; set; } = string.Empty;
    public bool IsParameterized { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Matriz de visibilidad y modificación de controles personalizados por pantalla/módulo
/// (<c>abcValidacionesActiva.aspx</c> -> <c>stp_ActivaValidacionesPersonalizadas</c>).
/// </summary>
public class CustomScreenValidationSetting : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Component { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public string SubModule { get; set; } = string.Empty;
    public bool IsVisible { get; set; } = true;
    public bool CanModify { get; set; } = true;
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
/// Banderas dinámicas booleanas por empresa normalizadas desde <c>e_EmpresaConfiguracion</c>
/// (<c>abcValidacionesActiva.aspx</c> -> <c>stp_GetValidacionesConfiguracionEmpresa_List</c>, <c>stp_InsertaConfiguracionEmpresa</c>).
/// </summary>
public class CompanyDynamicValidationFlag : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string FlagFieldName { get; set; } = string.Empty;
    public string RuleCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public string MenuOption { get; set; } = string.Empty;
    public string CallSite { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Sobreescritura de reglas de validación por usuario
/// (<c>VortexBE/Controller/Reglas/Validaciones.cs</c> -> <c>stp_Valida_Regla_Usuario</c>, <c>SetValidaEstatusReglasUsuario</c>).
/// </summary>
public class UserValidationOverrideSetting : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string RuleCode { get; set; } = string.Empty;
    public string RuleDescription { get; set; } = string.Empty;
    public bool IsEnabled { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Catálogo de reglas de validación y parada de crédito aplicables a clientes
/// (<c>abcvalidacreditocliente.aspx</c> -> <c>e_CatalogoValidacionCliente</c>).
/// </summary>
public class CustomerCreditValidationRuleCatalog : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string RuleName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string SqlFunctionName { get; set; } = string.Empty;
    public string ApplicableComponent { get; set; } = string.Empty;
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
/// Asignación por cliente de reglas de validación de crédito/documentación
/// (<c>abcvalidacreditocliente.aspx</c> -> <c>r_ValidacionCliente</c>).
/// </summary>
public class CustomerValidationRuleAssignment : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public int ValidationCatalogId { get; set; }
    public CustomerCreditValidationRuleCatalog? ValidationCatalog { get; set; }
    public int? DocumentTypeId { get; set; }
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
/// Catálogo de motivos de solicitud de viáticos (<c>abcViaticos.aspx</c> -> <c>e_MotivosGastosViaticos</c>).
/// </summary>
public class TravelExpenseReasonCatalog : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool RequiresUnitSelection { get; set; }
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
/// Extensión 1:1 de solicitud legacy de viáticos (<c>abcViaticos.aspx</c> -> <c>e_solicitudViaticos</c> / <c>stp_SolicitudViaticos_Insert_6</c>).
/// </summary>
public class TravelExpenseRequestExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TravelExpenseAdvanceId { get; set; }
    public TravelExpenseAdvance? TravelExpenseAdvance { get; set; }
    public int ReasonId { get; set; }
    public string ReasonDescription { get; set; } = string.Empty;
    public int? DestinationStateId { get; set; }
    public string DestinationStateName { get; set; } = string.Empty;
    public int? UnitId { get; set; }
    public bool UsesCompanyVehicle { get; set; }
    public string VehicleTypeCode { get; set; } = string.Empty;
    public int VehicleSelectionMode { get; set; }
    public bool IsReimbursement { get; set; }
    public string PolicyConceptText { get; set; } = string.Empty;
    public DateTime? SentToReviewAtUtc { get; set; }
    public string? SentToReviewBy { get; set; }
    public string LegacyStatusLabel { get; set; } = "REGISTRADA";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Acompañantes vinculados a una solicitud de viáticos
/// (<c>abcViaticos.aspx</c> / <c>PickTrabajadorViaticos.aspx</c> -> <c>e_solicitudViaticosAcompanantes</c>).
/// </summary>
public class TravelExpenseRequestCompanion : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TravelExpenseAdvanceId { get; set; }
    public TravelExpenseAdvance? TravelExpenseAdvance { get; set; }
    public int CompanionEmployeeId { get; set; }
    public string CompanionFullName { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
