using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class InvoiceFactoringNettingCxpCreditNoteWave24RequestValidator : AbstractValidator<InvoiceFactoringNettingCxpCreditNoteWave24Request>
{
    public InvoiceFactoringNettingCxpCreditNoteWave24RequestValidator()
    {
        RuleFor(x => x.DocumentKind).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.PaymentMethodCode)
            .NotEmpty()
            .WithMessage("Seleccione un Método de Pago del catálogo es Requerido");
        RuleFor(x => x.CfdiUuid)
            .NotEmpty()
            .When(x => x.IsPayableCxp)
            .WithMessage("La CxP requiere de un CFDI .");
    }
}

public sealed class PayrollSeveranceTablesTreasuryWave24RequestValidator : AbstractValidator<PayrollSeveranceTablesTreasuryWave24Request>
{
    public PayrollSeveranceTablesTreasuryWave24RequestValidator()
    {
        RuleFor(x => x.ModuleKind).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ConceptCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.AmountOrRate).GreaterThanOrEqualTo(0m);
    }
}

public sealed class WorkshopOrderFamilyExternalCxpWave24RequestValidator : AbstractValidator<WorkshopOrderFamilyExternalCxpWave24Request>
{
    public WorkshopOrderFamilyExternalCxpWave24RequestValidator()
    {
        RuleFor(x => x.OrderKind).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.EstimatedCost).GreaterThanOrEqualTo(0m);
    }
}

public sealed class GovernanceSatBlacklistLabelFormulaWave24RequestValidator : AbstractValidator<GovernanceSatBlacklistLabelFormulaWave24Request>
{
    public GovernanceSatBlacklistLabelFormulaWave24RequestValidator()
    {
        RuleFor(x => x.CatalogKind).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(60);
    }
}

public sealed class AssignmentOrderCreateUpdateWave24RequestValidator : AbstractValidator<AssignmentOrderCreateUpdateWave24Request>
{
    public AssignmentOrderCreateUpdateWave24RequestValidator()
    {
        RuleFor(x => x.OrderFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Origin).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Destination).NotEmpty().MaximumLength(100);
    }
}
