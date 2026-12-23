using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// brwConfiguracionPlantillasCorreos.aspx (L758) - Plantillas corporativas de correo electrónico con tokens dinámicos.
/// </summary>
public class CompanyEmailTemplateConfigRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TemplateType { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string BodyHtml { get; set; } = string.Empty;
    public string? CcEmails { get; set; }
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
/// brwConfiguracionPlantillasCorreosManual.aspx (L759) - Plantillas manuales de correo por beneficiario y tipo.
/// </summary>
public class ManualBeneficiaryEmailTemplateRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BeneficiaryId { get; set; }
    public string BeneficiaryName { get; set; } = string.Empty;
    public string TemplateType { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string BodyHtml { get; set; } = string.Empty;
    public string RecipientEmails { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConfiguracionPlantillasPDF.aspx (L760) - Selección de plantillas PDF por tipo de documento y empresa.
/// </summary>
public class CompanyPdfTemplateSelectionRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TemplateType { get; set; } = string.Empty;
    public int TemplateId { get; set; }
    public string TemplateCode { get; set; } = string.Empty;
    public string? PreviewTokenKey { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConfiguracionReembarques.aspx (L761) - Activación de reglas de reembarque por empresa.
/// </summary>
public class CompanyReshipmentRuleConfigRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string RuleCode { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwConfiguracionReglasDNegocio.aspx (L762) - Activación de reglas de negocio corporativas por empresa.
/// </summary>
public class CompanyBusinessRuleConfigRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string RuleCode { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;
    public string DomainCategory { get; set; } = "GENERAL";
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
/// brwConfiguracionWebControlDinamicos.aspx (L763) - Administrador de propiedades dinámicas de controles web por módulo y empresa.
/// </summary>
public class DynamicWebControlRuleConfigRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Module { get; set; } = string.Empty;
    public string SubModule { get; set; } = string.Empty;
    public string ComponentType { get; set; } = string.Empty;
    public string ComponentId { get; set; } = string.Empty;
    public string ComponentProperty { get; set; } = string.Empty;
    public string PropertyDataType { get; set; } = "string";
    public string ComponentValue { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
