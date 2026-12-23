using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

// L758 Validator
public class SaveCompanyEmailTemplateLegacyRequestValidator : AbstractValidator<SaveCompanyEmailTemplateLegacyRequest>
{
    public SaveCompanyEmailTemplateLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TemplateType).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Subject).NotEmpty().WithMessage("El campo Asunto es requerido").MaximumLength(250);
        RuleFor(x => x.BodyTemplate).NotEmpty().WithMessage("El campo Mensaje es requerido").MaximumLength(4000);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L759 Validator
public class SaveManualBeneficiaryEmailTemplateLegacyRequestValidator : AbstractValidator<SaveManualBeneficiaryEmailTemplateLegacyRequest>
{
    public SaveManualBeneficiaryEmailTemplateLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.BeneficiaryId).GreaterThan(0).WithMessage("El campo ID requerido");
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.TemplateType).NotEmpty().WithMessage("El campo Tipo es requerido").MaximumLength(100);
        RuleFor(x => x.Subject).NotEmpty().WithMessage("El campo Asunto es requerido").MaximumLength(250);
        RuleFor(x => x.BodyTemplate).NotEmpty().WithMessage("El campo Mensaje es requerido").MaximumLength(4000);
        RuleFor(x => x.RecipientEmails).NotEmpty().WithMessage("El campo Correos es requerido").MaximumLength(500);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L760 Validator
public class SaveCompanyPdfTemplateSelectionLegacyRequestValidator : AbstractValidator<SaveCompanyPdfTemplateSelectionLegacyRequest>
{
    public SaveCompanyPdfTemplateSelectionLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TemplateType).NotEmpty().MaximumLength(100);
        RuleFor(x => x.TemplateId).GreaterThan(0);
        RuleFor(x => x.TemplateCode).NotEmpty().MaximumLength(80);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L761 Validators
public class UpsertCompanyReshipmentRuleLegacyRequestValidator : AbstractValidator<UpsertCompanyReshipmentRuleLegacyRequest>
{
    public UpsertCompanyReshipmentRuleLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RuleCode).NotEmpty().MaximumLength(80);
        RuleFor(x => x.RuleName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ToggleCompanyReshipmentRuleLegacyRequestValidator : AbstractValidator<ToggleCompanyReshipmentRuleLegacyRequest>
{
    public ToggleCompanyReshipmentRuleLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RuleId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L762 Validators
public class UpsertCompanyBusinessRuleLegacyRequestValidator : AbstractValidator<UpsertCompanyBusinessRuleLegacyRequest>
{
    public UpsertCompanyBusinessRuleLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RuleCode).NotEmpty().MaximumLength(80);
        RuleFor(x => x.RuleName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ToggleCompanyBusinessRuleLegacyRequestValidator : AbstractValidator<ToggleCompanyBusinessRuleLegacyRequest>
{
    public ToggleCompanyBusinessRuleLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RuleId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L763 Validator
public class SaveDynamicWebControlRuleLegacyRequestValidator : AbstractValidator<SaveDynamicWebControlRuleLegacyRequest>
{
    public SaveDynamicWebControlRuleLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Module).NotEmpty().MaximumLength(120);
        RuleFor(x => x.ComponentType).NotEmpty().MaximumLength(80);
        RuleFor(x => x.ComponentId).NotEmpty().MaximumLength(120);
        RuleFor(x => x.ComponentProperty).NotEmpty().MaximumLength(80);
        RuleFor(x => x.PropertyDataType)
            .Must(t => t == "string" || t == "boolean")
            .WithMessage("El tipo de propiedad debe ser 'string' o 'boolean'.");
        RuleFor(x => x.ComponentValue)
            .Must(v => bool.TryParse(v, out _))
            .When(x => x.PropertyDataType == "boolean")
            .WithMessage("Para propiedades booleanas, el valor debe ser true o false.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
