using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class AuthorizeSupplierQuoteRequestValidator : AbstractValidator<AuthorizeSupplierQuoteRequest>
{
    public AuthorizeSupplierQuoteRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId must be greater than zero.");
        RuleFor(x => x.QuoteId).GreaterThan(0).WithMessage("QuoteId must be greater than zero.");
        RuleFor(x => x.UserName).NotEmpty().WithMessage("UserName is required.");
    }
}

public class DeauthorizeSupplierQuoteRequestValidator : AbstractValidator<DeauthorizeSupplierQuoteRequest>
{
    public DeauthorizeSupplierQuoteRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId must be greater than zero.");
        RuleFor(x => x.QuoteId).GreaterThan(0).WithMessage("QuoteId must be greater than zero.");
        RuleFor(x => x.UserName).NotEmpty().WithMessage("UserName is required.");
    }
}

public class AuthorizePettyCashReplenishmentRequestValidator : AbstractValidator<AuthorizePettyCashReplenishmentRequest>
{
    public AuthorizePettyCashReplenishmentRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId must be greater than zero.");
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id must be greater than zero.");
        RuleFor(x => x.Authorize).Must(a => a == 0 || a == 1).WithMessage("Authorize must be 1 (approve) or 0 (reject).");
        RuleFor(x => x.UserName).NotEmpty().WithMessage("UserName is required.");
    }
}

public class AuthorizeVendorInvoiceBatchRequestValidator : AbstractValidator<AuthorizeVendorInvoiceBatchRequest>
{
    public AuthorizeVendorInvoiceBatchRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId must be greater than zero.");
        RuleFor(x => x.UserName).NotEmpty().WithMessage("UserName is required.");
        RuleFor(x => x).Must(req => (req.InvoiceIds != null && req.InvoiceIds.Count > 0) || (req.FiscalUuids != null && req.FiscalUuids.Count > 0))
            .WithMessage("At least one InvoiceId or FiscalUuid must be provided for authorization.");
    }
}

public class AuthorizeExtraordinaryExpenseBatchRequestValidator : AbstractValidator<AuthorizeExtraordinaryExpenseBatchRequest>
{
    public AuthorizeExtraordinaryExpenseBatchRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId must be greater than zero.");
        RuleFor(x => x.ExpenseIds).NotEmpty().WithMessage("ExpenseIds must contain at least one expense ID.");
        RuleFor(x => x.UserName).NotEmpty().WithMessage("UserName is required.");
    }
}

public class RevertExtraordinaryExpenseRequestValidator : AbstractValidator<RevertExtraordinaryExpenseRequest>
{
    public RevertExtraordinaryExpenseRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId must be greater than zero.");
        RuleFor(x => x.ExpenseId).GreaterThan(0).WithMessage("ExpenseId must be greater than zero.");
        RuleFor(x => x.UserName).NotEmpty().WithMessage("UserName is required.");
    }
}

public class AuthorizeDriverSettlementBatchRequestValidator : AbstractValidator<AuthorizeDriverSettlementBatchRequest>
{
    public AuthorizeDriverSettlementBatchRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId must be greater than zero.");
        RuleFor(x => x.SettlementIds).NotEmpty().WithMessage("SettlementIds must contain at least one settlement ID.");
        RuleFor(x => x.UserName).NotEmpty().WithMessage("UserName is required.");
    }
}

public class AuthorizePrePayrollBatchRequestValidator : AbstractValidator<AuthorizePrePayrollBatchRequest>
{
    public AuthorizePrePayrollBatchRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId must be greater than zero.");
        RuleFor(x => x.PeriodNumber).GreaterThan(0).WithMessage("PeriodNumber must be greater than zero.");
        RuleFor(x => x.ViewMode).Must(m => m == "DETALLE" || m == "RESUMEN")
            .WithMessage("ViewMode must be either 'DETALLE' or 'RESUMEN'.");
        RuleFor(x => x.UserName).NotEmpty().WithMessage("UserName is required.");
    }
}

public class CancelPrePayrollBatchRequestValidator : AbstractValidator<CancelPrePayrollBatchRequest>
{
    public CancelPrePayrollBatchRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId must be greater than zero.");
        RuleFor(x => x.PeriodNumber).GreaterThan(0).WithMessage("PeriodNumber must be greater than zero.");
        RuleFor(x => x.UserName).NotEmpty().WithMessage("UserName is required.");
    }
}

public class RecalculatePrePayrollAmountsRequestValidator : AbstractValidator<RecalculatePrePayrollAmountsRequest>
{
    public RecalculatePrePayrollAmountsRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId must be greater than zero.");
        RuleFor(x => x.PeriodNumber).GreaterThan(0).WithMessage("PeriodNumber must be greater than zero.");
        RuleFor(x => x.UserName).NotEmpty().WithMessage("UserName is required.");
    }
}
