using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateTollBoothReplenishmentRequestValidator : AbstractValidator<CreateTollBoothReplenishmentRequest>
{
    public CreateTollBoothReplenishmentRequestValidator()
    {
        RuleFor(x => x.LogbookId).GreaterThan(0);
        RuleFor(x => x.UnitId).GreaterThan(0);
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.RouteName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.BoothName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.TagNumber).NotEmpty().MaximumLength(50);
    }
}

public class ProcessTollBoothAuthorizationRequestValidator : AbstractValidator<ProcessTollBoothAuthorizationRequest>
{
    public ProcessTollBoothAuthorizationRequestValidator()
    {
        RuleFor(x => x.AuthorizeFlag).Must(f => f == 0 || f == 1)
            .WithMessage("AuthorizeFlag debe ser 1 (autorizar) o 0 (rechazar).");
    }
}

public class CreateVendorAccountsPayableAuthRequestValidator : AbstractValidator<CreateVendorAccountsPayableAuthRequest>
{
    public CreateVendorAccountsPayableAuthRequestValidator()
    {
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.VendorId).GreaterThan(0);
        RuleFor(x => x.VendorName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.InvoiceSeries).NotEmpty().MaximumLength(20);
        RuleFor(x => x.InvoiceNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.FiscalUuid).NotEmpty().MaximumLength(50);
        RuleFor(x => x.TotalAmount).GreaterThan(0);
    }
}

public class CreateVendorTaxInvoiceApprovalRequestValidator : AbstractValidator<CreateVendorTaxInvoiceApprovalRequest>
{
    public CreateVendorTaxInvoiceApprovalRequestValidator()
    {
        RuleFor(x => x.RequestId).GreaterThan(0);
        RuleFor(x => x.VendorId).GreaterThan(0);
        RuleFor(x => x.VendorName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.InvoiceSeries).NotEmpty().MaximumLength(20);
        RuleFor(x => x.InvoiceNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.FiscalUuid).NotEmpty().MaximumLength(50);
        RuleFor(x => x.TotalAmount).GreaterThan(0);
    }
}

public class ProcessVendorTaxInvoiceApprovalRequestValidator : AbstractValidator<ProcessVendorTaxInvoiceApprovalRequest>
{
    public ProcessVendorTaxInvoiceApprovalRequestValidator()
    {
        RuleFor(x => x.Action).Must(a => a == "AUTORIZAR" || a == "RECHAZAR")
            .WithMessage("Acción inválida. Debe ser AUTORIZAR o RECHAZAR.");
        RuleFor(x => x.Comments).NotEmpty().MaximumLength(500);
    }
}

public class CreateGenericTokenAuthorizationRequestValidator : AbstractValidator<CreateGenericTokenAuthorizationRequest>
{
    public CreateGenericTokenAuthorizationRequestValidator()
    {
        RuleFor(x => x.TargetModule).NotEmpty().MaximumLength(60);
        RuleFor(x => x.TargetEntityId).NotEmpty().MaximumLength(60);
        RuleFor(x => x.ExpirationMinutes).GreaterThan(0).LessThanOrEqualTo(10080); // max 7 days
    }
}

public class RedeemGenericTokenAuthorizationRequestValidator : AbstractValidator<RedeemGenericTokenAuthorizationRequest>
{
    public RedeemGenericTokenAuthorizationRequestValidator()
    {
        RuleFor(x => x.Token).NotEmpty().MaximumLength(128);
    }
}

public class CreateDispatchOrderAuthorizationRequestValidator : AbstractValidator<CreateDispatchOrderAuthorizationRequest>
{
    public CreateDispatchOrderAuthorizationRequestValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.LoadNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CustomerId).GreaterThan(0);
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(150);
    }
}

public class ValidateDispatchOrderRequestValidator : AbstractValidator<ValidateDispatchOrderRequest>
{
    public ValidateDispatchOrderRequestValidator()
    {
        RuleFor(x => x.ValidationType).Must(v => v == "AUTORIZADO" || v == "RECHAZADO")
            .WithMessage("Tipo de validación inválido. Debe ser AUTORIZADO o RECHAZADO.");
    }
}

public class CreatePersonnelRequisitionAuthorizationRequestValidator : AbstractValidator<CreatePersonnelRequisitionAuthorizationRequest>
{
    public CreatePersonnelRequisitionAuthorizationRequestValidator()
    {
        RuleFor(x => x.RequisitionNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.DepartmentId).GreaterThan(0);
        RuleFor(x => x.DepartmentName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.JobPositionId).GreaterThan(0);
        RuleFor(x => x.JobPositionTitle).NotEmpty().MaximumLength(100);
        RuleFor(x => x.RequestedHeadcount).GreaterThan(0);
        RuleFor(x => x.MonthlySalaryBudget).GreaterThanOrEqualTo(0);
    }
}

public class AuthorizePersonnelRequisitionsBatchRequestValidator : AbstractValidator<AuthorizePersonnelRequisitionsBatchRequest>
{
    public AuthorizePersonnelRequisitionsBatchRequestValidator()
    {
        RuleFor(x => x.RequisitionIds).NotEmpty();
        RuleFor(x => x.ProfileRole).NotEmpty();
    }
}
