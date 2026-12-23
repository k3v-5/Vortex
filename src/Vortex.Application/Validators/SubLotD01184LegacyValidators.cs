using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SavePricingQuoteRouteAuthorizationLegacyRequestValidator : AbstractValidator<SavePricingQuoteRouteAuthorizationLegacyRequest>
{
    public SavePricingQuoteRouteAuthorizationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId es obligatorio.");
        RuleFor(x => x.QuoteFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.OriginName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.DestinationName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.TotalCostExpense).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CustomerSellRate).GreaterThanOrEqualTo(0);
    }
}

public sealed class SendPricingQuoteRouteEmailLegacyRequestValidator : AbstractValidator<SendPricingQuoteRouteEmailLegacyRequest>
{
    public SendPricingQuoteRouteEmailLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RouteRecordId).GreaterThan(0);
        RuleFor(x => x.ToEmail).NotEmpty().MaximumLength(200);
    }
}
