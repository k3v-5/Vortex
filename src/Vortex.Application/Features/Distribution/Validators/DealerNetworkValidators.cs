using FluentValidation;
using Vortex.Application.Features.Distribution.Dtos;

namespace Vortex.Application.Features.Distribution.Validators;

public class CreateAutomotiveDealerValidator : AbstractValidator<CreateAutomotiveDealerRequest>
{
    public CreateAutomotiveDealerValidator()
    {
        RuleFor(x => x.DealerCode).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CommercialBrand).NotEmpty().MaximumLength(100);
        RuleFor(x => x.PostalCode).NotEmpty().Length(5);
        RuleFor(x => x.FullAddress).NotEmpty().MaximumLength(500);
    }
}

public class CreateDealerClientRelationshipValidator : AbstractValidator<CreateDealerClientRelationshipRequest>
{
    public CreateDealerClientRelationshipValidator()
    {
        RuleFor(x => x.DealerId).GreaterThan(0);
        RuleFor(x => x.ClientBeneficiaryId).GreaterThan(0);
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(200);
    }
}

public class RegisterDealerTransitUnitValidator : AbstractValidator<RegisterDealerTransitUnitRequest>
{
    public RegisterDealerTransitUnitValidator()
    {
        RuleFor(x => x.DealerId).GreaterThan(0);
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0);
        RuleFor(x => x.OrderFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.VehiclePlate).NotEmpty().MaximumLength(20);
    }
}

public class CreateFreightOrderPricingValidator : AbstractValidator<CreateFreightOrderPricingRequest>
{
    public CreateFreightOrderPricingValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.OrderFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.SubtotalMxn).GreaterThanOrEqualTo(0);
        RuleFor(x => x.VatPercentage).GreaterThanOrEqualTo(0).LessThanOrEqualTo(100);
        RuleFor(x => x.RetentionVatPercentage).GreaterThanOrEqualTo(0).LessThanOrEqualTo(100);
    }
}

public class ModifyFreightOrderPricingValidator : AbstractValidator<ModifyFreightOrderPricingRequest>
{
    public ModifyFreightOrderPricingValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.NewSubtotalMxn).GreaterThanOrEqualTo(0);
        RuleFor(x => x.AuthorizedBy).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ModificationJustification).NotEmpty().MaximumLength(500);
    }
}

public class CreateCommercialAgreementPricingValidator : AbstractValidator<CreateCommercialAgreementPricingRequest>
{
    public CreateCommercialAgreementPricingValidator()
    {
        RuleFor(x => x.AgreementFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ClientBeneficiaryId).GreaterThan(0);
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.AgreedBaseRateMxn).GreaterThanOrEqualTo(0);
    }
}

public class CreateDirectPaymentAgreementValidator : AbstractValidator<CreateDirectPaymentAgreementRequest>
{
    public CreateDirectPaymentAgreementValidator()
    {
        RuleFor(x => x.AgreementFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.PayorEntityName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.AuthorizedCreditLimitMxn).GreaterThan(0);
    }
}

public class CreateLogisticsProjectValidator : AbstractValidator<CreateLogisticsProjectRequest>
{
    public CreateLogisticsProjectValidator()
    {
        RuleFor(x => x.ProjectCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(200);
    }
}

public class CreateDistributionPlacementOrderValidator : AbstractValidator<CreateDistributionPlacementOrderRequest>
{
    public CreateDistributionPlacementOrderValidator()
    {
        RuleFor(x => x.DealerId).GreaterThan(0);
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.OrderFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.VehiclePlate).NotEmpty().MaximumLength(20);
    }
}
