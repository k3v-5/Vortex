using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SaveDispatchComplianceOrderLegacyRequestValidator : AbstractValidator<SaveDispatchComplianceOrderLegacyRequest>
{
    public SaveDispatchComplianceOrderLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OrderFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ClientId).GreaterThan(0);
    }
}

public sealed class SaveCarrierPermitDispatchLegacyRequestValidator : AbstractValidator<SaveCarrierPermitDispatchLegacyRequest>
{
    public SaveCarrierPermitDispatchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OrderFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.CarrierBeneficiaryId).GreaterThan(0);
        RuleFor(x => x.CarrierName).NotEmpty().MaximumLength(160);
    }
}
