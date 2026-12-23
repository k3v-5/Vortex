using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SaveLoadPlanCalendarEntryLegacyRequestValidator : AbstractValidator<SaveLoadPlanCalendarEntryLegacyRequest>
{
    public SaveLoadPlanCalendarEntryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId es obligatorio.");
        RuleFor(x => x.TripType).NotEmpty().MaximumLength(60);
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.OriginName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.DestinationName).NotEmpty().MaximumLength(120);
    }
}

public sealed class SaveAvlAssetLastPositionLegacyRequestValidator : AbstractValidator<SaveAvlAssetLastPositionLegacyRequest>
{
    public SaveAvlAssetLastPositionLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId es obligatorio.");
        RuleFor(x => x.AssetName).NotEmpty().MaximumLength(80);
        RuleFor(x => x.GsmSignalLevel).InclusiveBetween(0, 5);
        RuleFor(x => x.DistanceKm).GreaterThanOrEqualTo(0);
    }
}
