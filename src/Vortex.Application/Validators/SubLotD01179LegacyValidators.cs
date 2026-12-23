using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SaveRequisitionLineReportLegacyRequestValidator : AbstractValidator<SaveRequisitionLineReportLegacyRequest>
{
    public SaveRequisitionLineReportLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RequisitionNumber).GreaterThan(0);
        RuleFor(x => x.ProductCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.RequestedQuantity).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.SuppliedQuantity).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0m);
    }
}

public sealed class SavePendingBillingOrderLegacyRequestValidator : AbstractValidator<SavePendingBillingOrderLegacyRequest>
{
    public SavePendingBillingOrderLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ShippingOrderId).GreaterThan(0);
        RuleFor(x => x.ClientId).GreaterThan(0);
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.SubtotalAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class SavePendingBillingOrderOtherChargeLegacyRequestValidator : AbstractValidator<SavePendingBillingOrderOtherChargeLegacyRequest>
{
    public SavePendingBillingOrderOtherChargeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OrderRecordId).GreaterThan(0);
        RuleFor(x => x.ConceptCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(160);
        RuleFor(x => x.Amount).GreaterThan(0m);
    }
}

public sealed class SavePendingDispatchOrderLegacyRequestValidator : AbstractValidator<SavePendingDispatchOrderLegacyRequest>
{
    public SavePendingDispatchOrderLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OrderFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.OriginName).NotEmpty().MaximumLength(140);
        RuleFor(x => x.DestinationName).NotEmpty().MaximumLength(140);
    }
}
