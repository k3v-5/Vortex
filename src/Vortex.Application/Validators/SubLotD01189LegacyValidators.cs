using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class AddInvoiceAssociatedPartLegacyRequestValidator : AbstractValidator<AddInvoiceAssociatedPartLegacyRequest>
{
    public AddInvoiceAssociatedPartLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.InvoiceMasterId).GreaterThan(0);
        RuleFor(x => x.StockItemId).GreaterThan(0);
        RuleFor(x => x.Quantity).GreaterThan(0m).WithMessage("La cantidad debe ser mayor a cero.");
    }
}

public class ExecutePolicyRegenerationLegacyRequestValidator : AbstractValidator<ExecutePolicyRegenerationLegacyRequest>
{
    public ExecutePolicyRegenerationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VoucherId).GreaterThan(0);
    }
}

public class ConfirmVinNoDamageLegacyRequestValidator : AbstractValidator<ConfirmVinNoDamageLegacyRequest>
{
    public ConfirmVinNoDamageLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.BitacoraId).GreaterThan(0);
        RuleFor(x => x.Vin).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ConfirmationType).NotEmpty().MaximumLength(20);
    }
}

public class RelateOrderOwnerLegacyRequestValidator : AbstractValidator<RelateOrderOwnerLegacyRequest>
{
    public RelateOrderOwnerLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.OwnerId).GreaterThan(0).WithMessage("Para relacionar, debe de seleccionar primero un Propietario.");
    }
}
