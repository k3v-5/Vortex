using Vortex.Application.Features.AdvancedBilling.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.AdvancedBilling.Validators;

public class CreateBillingInvoiceRequestValidator : AbstractValidator<CreateBillingInvoiceRequest>
{
    public CreateBillingInvoiceRequestValidator()
    {
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ClientId).GreaterThan(0);
        RuleFor(x => x.ClientRfc).NotEmpty().Length(12, 13);
        RuleFor(x => x.ClientBusinessName).NotEmpty().MaximumLength(250);
        RuleFor(x => x.PaymentMethod).NotEmpty().Must(m => m == "PUE" || m == "PPD").WithMessage("El método de pago debe ser PUE o PPD.");
        RuleFor(x => x.SubtotalAmount).GreaterThan(0);
        RuleFor(x => x.TotalAmount).GreaterThanOrEqualTo(0);
    }
}

public class CancelInvoiceSatRequestValidator : AbstractValidator<CancelInvoiceSatRequest>
{
    public CancelInvoiceSatRequestValidator()
    {
        RuleFor(x => x.InvoiceId).GreaterThan(0);
        RuleFor(x => x.CancellationMotive).NotEmpty().Must(m => m == "01" || m == "02" || m == "03" || m == "04").WithMessage("El motivo de cancelación SAT debe ser 01, 02, 03 o 04.");
        RuleFor(x => x.RequestedBy).NotEmpty().MaximumLength(100);
    }
}

public class CreateConceptGroupRequestValidator : AbstractValidator<CreateConceptGroupRequest>
{
    public CreateConceptGroupRequestValidator()
    {
        RuleFor(x => x.GroupCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.DefaultSatProductCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.DefaultSatUnitCode).NotEmpty().MaximumLength(10);
    }
}

public class SetClientFrequencyRequestValidator : AbstractValidator<SetClientFrequencyRequest>
{
    public SetClientFrequencyRequestValidator()
    {
        RuleFor(x => x.ClientId).GreaterThan(0);
        RuleFor(x => x.ClientBusinessName).NotEmpty().MaximumLength(250);
        RuleFor(x => x.FrequencyType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CutoffDay).InclusiveBetween(1, 31);
    }
}

public class UploadVaultDocumentRequestValidator : AbstractValidator<UploadVaultDocumentRequest>
{
    public UploadVaultDocumentRequestValidator()
    {
        RuleFor(x => x.DocumentType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.FiscalUuid).NotEmpty().MaximumLength(100);
        RuleFor(x => x.IssuerRfc).NotEmpty().Length(12, 13);
        RuleFor(x => x.ReceiverRfc).NotEmpty().Length(12, 13);
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(250);
    }
}

public class ReleaseRetainedInvoiceRequestValidator : AbstractValidator<ReleaseRetainedInvoiceRequest>
{
    public ReleaseRetainedInvoiceRequestValidator()
    {
        RuleFor(x => x.InvoiceId).GreaterThan(0);
        RuleFor(x => x.ReleasedBy).NotEmpty().MaximumLength(100);
    }
}
