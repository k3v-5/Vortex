using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class RefreshCanceledInvoiceSatStatusLegacyRequestValidator
    : AbstractValidator<RefreshCanceledInvoiceSatStatusLegacyRequest>
{
    public RefreshCanceledInvoiceSatStatusLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.InvoiceId).GreaterThan(0);
        RuleFor(x => x.SatStatus).NotEmpty().MaximumLength(40);
    }
}

public class SendInvoiceCancellationLegacyRequestValidator
    : AbstractValidator<SendInvoiceCancellationLegacyRequest>
{
    public SendInvoiceCancellationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.InvoiceId).GreaterThan(0);
    }
}

public class UpdateBillingInvoiceControlMetadataLegacyRequestValidator
    : AbstractValidator<UpdateBillingInvoiceControlMetadataLegacyRequest>
{
    public UpdateBillingInvoiceControlMetadataLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.InvoiceIds).NotNull().NotEmpty().WithMessage("Debe seleccionar al menos un registro.");
        RuleFor(x => x.ActionType).NotEmpty().MaximumLength(40);
    }
}

public class GenerateBatchContraReceiptFromBillingLegacyRequestValidator
    : AbstractValidator<GenerateBatchContraReceiptFromBillingLegacyRequest>
{
    public GenerateBatchContraReceiptFromBillingLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("Para generar ContraRecibo debe de seleccionar un cliente primero");
        RuleFor(x => x.InvoiceIds).NotNull().NotEmpty().WithMessage("No fue seleccionado ningun archivo.");
    }
}
