using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class GenerateEconomicSupportDirectDepositsLegacyRequestValidator
    : AbstractValidator<GenerateEconomicSupportDirectDepositsLegacyRequest>
{
    public GenerateEconomicSupportDirectDepositsLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId debe ser mayor a 0.");
        RuleFor(x => x.SupportIds)
            .NotNull()
            .NotEmpty()
            .WithMessage("No se ha elegido ningún registro.");
    }
}

public sealed class BatchAuthorizeVendorAdvancesLegacyRequestValidator
    : AbstractValidator<BatchAuthorizeVendorAdvancesLegacyRequest>
{
    public BatchAuthorizeVendorAdvancesLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId debe ser mayor a 0.");
        RuleFor(x => x.AdvanceIds)
            .NotNull()
            .NotEmpty()
            .WithMessage("No se seleccionó ningún registro.");
    }
}
