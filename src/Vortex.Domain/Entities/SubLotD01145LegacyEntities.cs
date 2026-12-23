using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// brwConfiguracionColumnasDinamicas.aspx (L752) - Configuración dinámica de visibilidad y etiqueta de columnas por módulo.
/// </summary>
public class ModuleDynamicGridColumnConfigRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ModuleName { get; set; } = string.Empty;
    public string ColumnKey { get; set; } = string.Empty;
    public string ComponentNameText { get; set; } = string.Empty;
    public bool IsVisible { get; set; } = true;
    public int DisplayOrder { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwconfiguraciondocumentosdespacho.aspx (L753) - Configuración de visibilidad de documentos de despacho por empresa.
/// </summary>
public class DispatchDocumentVisibilityConfigRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string DocumentCode { get; set; } = string.Empty;
    public string DocumentName { get; set; } = string.Empty;
    public bool ShowDocument { get; set; } = true;
    public int DisplayOrder { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConfiguracionEmpresa.aspx (L754) - Días de corte de pago por empresa con regla de día base sin regla.
/// </summary>
public class CompanyPaymentCutoffDayRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string CutoffDayName { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConfiguracionEmpresa.aspx (L754) - Relación de tipo de kilometraje por tipo y subtipo de unidad.
/// </summary>
public class CompanyUnitMileageTypeConfigRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string MileageType { get; set; } = string.Empty;
    public string UnitType { get; set; } = string.Empty;
    public string UnitSubtype { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConfiguracionLiquidacionEmpresa.aspx (L755) - Activación de reglas de validación de liquidaciones por empresa.
/// </summary>
public class CompanySettlementRuleActivationRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string RuleCode { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;
    public string RuleCategory { get; set; } = "LIQUIDACION";
    public bool IsActive { get; set; }
    public string? LastModifiedReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConfiguracionNominaEmpresa.aspx (L756) - Reglas activas de nómina y columnas dinámicas del reporte de nómina por empresa.
/// </summary>
public class CompanyPayrollConfigSettingRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ConfigType { get; set; } = "REGLA_NOMINA";
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public int DisplayOrder { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConfiguracionPlantillaOrdenMtto.aspx (L757) - Plantillas PDF configuradas por tipo de orden de mantenimiento.
/// </summary>
public class MaintenanceOrderPdfTemplateLinkRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int OrderTypeId { get; set; }
    public string OrderTypeName { get; set; } = string.Empty;
    public int TemplateId { get; set; }
    public string TemplateType { get; set; } = string.Empty;
    public string TemplateCode { get; set; } = string.Empty;
    public string OriginModule { get; set; } = "ORDEN_MTTO";
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
