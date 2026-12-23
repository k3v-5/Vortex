using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class SubmitLoanProductReturnQuantitiesLegacyRequestValidator
    : AbstractValidator<SubmitLoanProductReturnQuantitiesLegacyRequest>
{
    public SubmitLoanProductReturnQuantitiesLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId debe ser mayor a 0.");
        RuleFor(x => x.DetailId).GreaterThan(0).WithMessage("DetailId debe ser mayor a 0.");
        RuleFor(x => x.Items).NotNull().NotEmpty().WithMessage("Debe capturar al menos una partida.");
    }
}

public class BulkReturnAllLoanProductsLegacyRequestValidator
    : AbstractValidator<BulkReturnAllLoanProductsLegacyRequest>
{
    public BulkReturnAllLoanProductsLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId debe ser mayor a 0.");
        RuleFor(x => x.DetailIds).NotNull().NotEmpty().WithMessage("Selecciona al menos un registro.");
    }
}

public class CreateContraReceiptFromStatementLegacyRequestValidator
    : AbstractValidator<CreateContraReceiptFromStatementLegacyRequest>
{
    public CreateContraReceiptFromStatementLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId debe ser mayor a 0.");
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("Seleccione un cliente válido.");
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.InvoiceIds).NotNull().NotEmpty().WithMessage("Debe seleccionar al menos una factura.");
    }
}
