using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class BatchTripIdsLegacyRequestValidator : AbstractValidator<BatchTripIdsLegacyRequest>
{
    public BatchTripIdsLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AssignmentIds).NotNull().Must(ids => ids.Count > 0)
            .WithMessage("Debe seleccionar al menos un viaje.");
    }
}

public class SaveTripLiberationCheckLegacyRequestValidator : AbstractValidator<SaveTripLiberationCheckLegacyRequest>
{
    public SaveTripLiberationCheckLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TripMasterLogId).GreaterThan(0);
        RuleFor(x => x.LiberationType).NotEmpty().MaximumLength(30);
    }
}

public class BatchMarkHyundaiEdiReportedLegacyRequestValidator : AbstractValidator<BatchMarkHyundaiEdiReportedLegacyRequest>
{
    public BatchMarkHyundaiEdiReportedLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VinMasterIds).NotNull().Must(ids => ids.Count > 0)
            .WithMessage("No se selecciono ningun viaje !");
    }
}
