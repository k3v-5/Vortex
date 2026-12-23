using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SaveConsolidatedOrderInvoiceDraftLegacyRequestValidator : AbstractValidator<SaveConsolidatedOrderInvoiceDraftLegacyRequest>
{
    public SaveConsolidatedOrderInvoiceDraftLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId es obligatorio.");
        RuleFor(x => x.ClientId).GreaterThan(0).WithMessage("ClientId es obligatorio.");
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(180);
    }
}

public sealed class AddConsolidatedInvoiceConceptLegacyRequestValidator : AbstractValidator<AddConsolidatedInvoiceConceptLegacyRequest>
{
    public AddConsolidatedInvoiceConceptLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DraftId).GreaterThan(0);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(300).WithMessage("Descripción del concepto obligatoria.");
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("Cantidad debe ser mayor a cero.");
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.DiscountAmount).GreaterThanOrEqualTo(0);
    }
}

public sealed class AddConsolidatedInvoiceLocalTaxLegacyRequestValidator : AbstractValidator<AddConsolidatedInvoiceLocalTaxLegacyRequest>
{
    public AddConsolidatedInvoiceLocalTaxLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DraftId).GreaterThan(0);
        RuleFor(x => x.LocalTaxName).NotEmpty().MaximumLength(120).WithMessage("Impuesto es obligatorio");
        RuleFor(x => x.Amount).GreaterThanOrEqualTo(0);
    }
}

public sealed class SavePendingBillingB1OrderLegacyRequestValidator : AbstractValidator<SavePendingBillingB1OrderLegacyRequest>
{
    public SavePendingBillingB1OrderLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ShippingOrderId).GreaterThan(0);
        RuleFor(x => x.OrderFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.TotalAmount).GreaterThanOrEqualTo(0);
    }
}

public sealed class CreateSecurityGroupDirectoryLegacyRequestValidator : AbstractValidator<CreateSecurityGroupDirectoryLegacyRequest>
{
    public CreateSecurityGroupDirectoryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.GroupCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.GroupName).NotEmpty().MaximumLength(140);
    }
}

public sealed class SaveDeletedUnitVinLegacyRequestValidator : AbstractValidator<SaveDeletedUnitVinLegacyRequest>
{
    public SaveDeletedUnitVinLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Vin).NotEmpty().MaximumLength(40).WithMessage("VIN obligatorio.");
        RuleFor(x => x.ModelName).NotEmpty().MaximumLength(100);
    }
}
