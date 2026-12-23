using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L758: brwConfiguracionPlantillasCorreos.aspx
public record SaveCompanyEmailTemplateLegacyRequest(
    int CompanyId,
    int? TemplateConfigId,
    string TemplateType,
    string Subject,
    string BodyTemplate,
    string? CcEmails,
    string User);

public record CompanyEmailTemplateConfigLegacyDto(
    int Id,
    int CompanyId,
    string TemplateType,
    string Subject,
    string BodyHtml,
    string EditorBody,
    string? CcEmails,
    bool IsActive,
    List<string> DynamicKeywords);

// L759: brwConfiguracionPlantillasCorreosManual.aspx
public record SaveManualBeneficiaryEmailTemplateLegacyRequest(
    int CompanyId,
    int? ConfigId,
    int BeneficiaryId,
    string BeneficiaryName,
    string TemplateType,
    string Subject,
    string BodyTemplate,
    string RecipientEmails,
    string User);

public record ManualBeneficiaryEmailTemplateLegacyDto(
    int Id,
    int CompanyId,
    int BeneficiaryId,
    string BeneficiaryName,
    string TemplateType,
    string Subject,
    string BodyHtml,
    string RecipientEmails);

// L760: brwConfiguracionPlantillasPDF.aspx
public record SaveCompanyPdfTemplateSelectionLegacyRequest(
    int CompanyId,
    string TemplateType,
    int TemplateId,
    string TemplateCode,
    string User);

public record CompanyPdfTemplateSelectionLegacyDto(
    int Id,
    int CompanyId,
    string TemplateType,
    int TemplateId,
    string TemplateCode,
    string? PreviewTokenKey);

// L761: brwConfiguracionReembarques.aspx
public record UpsertCompanyReshipmentRuleLegacyRequest(
    int CompanyId,
    string RuleCode,
    string RuleName,
    string? Description,
    bool IsActive,
    string User);

public record ToggleCompanyReshipmentRuleLegacyRequest(
    int CompanyId,
    int RuleId,
    bool IsActive,
    string User);

public record CompanyReshipmentRuleLegacyDto(
    int Id,
    int CompanyId,
    string RuleCode,
    string RuleName,
    string Description,
    bool IsActive);

// L762: brwConfiguracionReglasDNegocio.aspx
public record UpsertCompanyBusinessRuleLegacyRequest(
    int CompanyId,
    string RuleCode,
    string RuleName,
    string? DomainCategory,
    bool IsActive,
    string User);

public record ToggleCompanyBusinessRuleLegacyRequest(
    int CompanyId,
    int RuleId,
    bool IsActive,
    string? Reason,
    string User);

public record CompanyBusinessRuleLegacyDto(
    int Id,
    int CompanyId,
    string RuleCode,
    string RuleName,
    string DomainCategory,
    bool IsActive,
    string? LastModifiedReason);

// L763: brwConfiguracionWebControlDinamicos.aspx
public record SaveDynamicWebControlRuleLegacyRequest(
    int CompanyId,
    string Module,
    string? SubModule,
    string ComponentType,
    string ComponentId,
    string ComponentProperty,
    string PropertyDataType,
    string ComponentValue,
    bool IsActive,
    string User);

public record DynamicWebControlRuleLegacyDto(
    int Id,
    int CompanyId,
    string Module,
    string SubModule,
    string ComponentType,
    string ComponentId,
    string ComponentProperty,
    string PropertyDataType,
    string ComponentValue,
    bool IsActive);
