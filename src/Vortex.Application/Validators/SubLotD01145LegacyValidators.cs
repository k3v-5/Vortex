using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

// L752 Validators
public class UpsertModuleDynamicGridColumnLegacyRequestValidator : AbstractValidator<UpsertModuleDynamicGridColumnLegacyRequest>
{
    public UpsertModuleDynamicGridColumnLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ModuleName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.ColumnKey).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ComponentNameText).NotEmpty().MaximumLength(160);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ToggleModuleDynamicGridColumnVisibilityLegacyRequestValidator : AbstractValidator<ToggleModuleDynamicGridColumnVisibilityLegacyRequest>
{
    public ToggleModuleDynamicGridColumnVisibilityLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ColumnConfigId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class UpdateModuleDynamicGridColumnLabelLegacyRequestValidator : AbstractValidator<UpdateModuleDynamicGridColumnLabelLegacyRequest>
{
    public UpdateModuleDynamicGridColumnLabelLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ColumnConfigId).GreaterThan(0);
        RuleFor(x => x.ComponentNameText).NotEmpty().MaximumLength(160);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L753 Validators
public class UpsertDispatchDocumentConfigLegacyRequestValidator : AbstractValidator<UpsertDispatchDocumentConfigLegacyRequest>
{
    public UpsertDispatchDocumentConfigLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DocumentCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.DocumentName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ToggleDispatchDocumentVisibilityLegacyRequestValidator : AbstractValidator<ToggleDispatchDocumentVisibilityLegacyRequest>
{
    public ToggleDispatchDocumentVisibilityLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ConfigId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L754 Validators
public class UpdateCompanyCoreIdentityLegacyRequestValidator : AbstractValidator<UpdateCompanyCoreIdentityLegacyRequest>
{
    public UpdateCompanyCoreIdentityLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ShortName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.BusinessName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Rfc)
            .NotEmpty()
            .Must(r => r != null && (r.Trim().Length == 12 || r.Trim().Length == 13))
            .WithMessage("El RFC capturado no es válido.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class AddCompanyPaymentCutoffDayLegacyRequestValidator : AbstractValidator<AddCompanyPaymentCutoffDayLegacyRequest>
{
    public AddCompanyPaymentCutoffDayLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CutoffDayName).NotEmpty().WithMessage("Favor de elegir un día para agregar.").MaximumLength(40);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class AddCompanyUnitMileageTypeLegacyRequestValidator : AbstractValidator<AddCompanyUnitMileageTypeLegacyRequest>
{
    public AddCompanyUnitMileageTypeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MileageType).NotEmpty().WithMessage("Seleccione ambos tipos para continuar").MaximumLength(60);
        RuleFor(x => x.UnitType).NotEmpty().WithMessage("Seleccione ambos tipos para continuar").MaximumLength(80);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class UpdateCompanyFrontendColorLegacyRequestValidator : AbstractValidator<UpdateCompanyFrontendColorLegacyRequest>
{
    public UpdateCompanyFrontendColorLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Code).NotEmpty().WithMessage("Código o color vacío").MaximumLength(60);
        RuleFor(x => x.ColorHex).NotEmpty().WithMessage("Código o color vacío").MaximumLength(30);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class UpdateCompanyStampingAndCcpLegacyRequestValidator : AbstractValidator<UpdateCompanyStampingAndCcpLegacyRequest>
{
    public UpdateCompanyStampingAndCcpLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PacProvider).NotEmpty().MaximumLength(80);
        RuleFor(x => x.StampingVersion).NotEmpty().MaximumLength(20);
        RuleFor(x => x.CcpVersion).NotEmpty().MaximumLength(20);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L755 Validators
public class UpsertCompanySettlementRuleLegacyRequestValidator : AbstractValidator<UpsertCompanySettlementRuleLegacyRequest>
{
    public UpsertCompanySettlementRuleLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RuleCode).NotEmpty().MaximumLength(80);
        RuleFor(x => x.RuleName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ToggleCompanySettlementRuleStatusLegacyRequestValidator : AbstractValidator<ToggleCompanySettlementRuleStatusLegacyRequest>
{
    public ToggleCompanySettlementRuleStatusLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RuleId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L756 Validators
public class UpsertCompanyPayrollConfigSettingLegacyRequestValidator : AbstractValidator<UpsertCompanyPayrollConfigSettingLegacyRequest>
{
    public UpsertCompanyPayrollConfigSettingLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ConfigType).Must(t => t == "REGLA_NOMINA" || t == "COLUMNA_REPORTE")
            .WithMessage("El tipo de configuración debe ser REGLA_NOMINA o COLUMNA_REPORTE.");
        RuleFor(x => x.ItemCode).NotEmpty().MaximumLength(80);
        RuleFor(x => x.ItemName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ToggleCompanyPayrollConfigSettingLegacyRequestValidator : AbstractValidator<ToggleCompanyPayrollConfigSettingLegacyRequest>
{
    public ToggleCompanyPayrollConfigSettingLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SettingId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L757 Validators
public class AssignMaintenanceOrderPdfTemplateLegacyRequestValidator : AbstractValidator<AssignMaintenanceOrderPdfTemplateLegacyRequest>
{
    public AssignMaintenanceOrderPdfTemplateLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OrderTypeId).GreaterThan(0);
        RuleFor(x => x.OrderTypeName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.TemplateId).GreaterThan(0);
        RuleFor(x => x.TemplateType).NotEmpty().MaximumLength(80);
        RuleFor(x => x.TemplateCode).NotEmpty().MaximumLength(80);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
