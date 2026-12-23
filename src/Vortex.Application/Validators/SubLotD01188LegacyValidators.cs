using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class RecordPtuStampErrorLegacyRequestValidator : AbstractValidator<RecordPtuStampErrorLegacyRequest>
{
    public RecordPtuStampErrorLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ReceiptId).GreaterThan(0);
        RuleFor(x => x.ErrorMessage).NotEmpty().MaximumLength(500);
    }
}

public class BatchPtuReceiptActionLegacyRequestValidator : AbstractValidator<BatchPtuReceiptActionLegacyRequest>
{
    public BatchPtuReceiptActionLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Action).NotEmpty().MaximumLength(30);
        RuleFor(x => x.ReceiptIds).NotNull().Must(ids => ids.Count > 0)
            .WithMessage("Debe seleccionar al menos un recibo.");
    }
}
