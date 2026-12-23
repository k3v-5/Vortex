using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class AuthorizeOrderAdditionalChargeRequestValidator : AbstractValidator<AuthorizeOrderAdditionalChargeRequest>
{
    public AuthorizeOrderAdditionalChargeRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Decision).NotEmpty()
            .Must(d => d == "AUTORIZAR" || d == "RECHAZAR")
            .WithMessage("Decision debe ser 'AUTORIZAR' o 'RECHAZAR'.");
        RuleFor(x => x.AuthorizedAmount).GreaterThanOrEqualTo(0);
    }
}

public class AuthorizeCommercialQuoteRequestValidator : AbstractValidator<AuthorizeCommercialQuoteRequest>
{
    public AuthorizeCommercialQuoteRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Decision).NotEmpty()
            .Must(d => d == "AUTORIZAR" || d == "RECHAZAR")
            .WithMessage("Decision debe ser 'AUTORIZAR' o 'RECHAZAR'.");
    }
}

public class BatchAuthorizeCommercialQuotesRequestValidator : AbstractValidator<BatchAuthorizeCommercialQuotesRequest>
{
    public BatchAuthorizeCommercialQuotesRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.QuoteIds).NotEmpty().WithMessage("Debe incluir al menos una cotización para autorizar en lote.");
        RuleFor(x => x.Decision).NotEmpty()
            .Must(d => d == "AUTORIZAR" || d == "RECHAZAR")
            .WithMessage("Decision debe ser 'AUTORIZAR' o 'RECHAZAR'.");
    }
}

public class AuthorizeTripComplementaryExpenseRequestValidator : AbstractValidator<AuthorizeTripComplementaryExpenseRequest>
{
    public AuthorizeTripComplementaryExpenseRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Action).NotEmpty()
            .Must(a => a == "AUTORIZAR" || a == "RECHAZAR" || a == "CANCELAR")
            .WithMessage("Action debe ser 'AUTORIZAR', 'RECHAZAR' o 'CANCELAR'.");
    }
}

public class AuthorizeEcmDownloadExpenseRequestValidator : AbstractValidator<AuthorizeEcmDownloadExpenseRequest>
{
    public AuthorizeEcmDownloadExpenseRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Decision).NotEmpty()
            .Must(d => d == "AUTORIZAR" || d == "RECHAZAR")
            .WithMessage("Decision debe ser 'AUTORIZAR' o 'RECHAZAR'.");
        RuleFor(x => x.DeductibleAmount).GreaterThanOrEqualTo(0);
    }
}

public class AuthorizePerDiemViaticosRequestValidator : AbstractValidator<AuthorizePerDiemViaticosRequest>
{
    public AuthorizePerDiemViaticosRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Decision).NotEmpty()
            .Must(d => d == "AUTORIZAR" || d == "RECHAZAR" || d == "CANCELAR")
            .WithMessage("Decision debe ser 'AUTORIZAR', 'RECHAZAR' o 'CANCELAR'.");
        RuleFor(x => x.AuthorizedAmount).GreaterThanOrEqualTo(0);
    }
}

public class AuthorizeProcurementPurchaseOrderRequestValidator : AbstractValidator<AuthorizeProcurementPurchaseOrderRequest>
{
    public AuthorizeProcurementPurchaseOrderRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Decision).NotEmpty()
            .Must(d => d == "AUTORIZAR" || d == "CANCELAR")
            .WithMessage("Decision debe ser 'AUTORIZAR' o 'CANCELAR'.");
    }
}
