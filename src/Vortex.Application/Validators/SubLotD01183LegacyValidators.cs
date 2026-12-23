using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SaveAvlAssetPositionExtendedLegacyRequestValidator : AbstractValidator<SaveAvlAssetPositionExtendedLegacyRequest>
{
    public SaveAvlAssetPositionExtendedLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId es obligatorio.");
        RuleFor(x => x.AssetName).NotEmpty().MaximumLength(80);
        RuleFor(x => x.SpeedKmH).GreaterThanOrEqualTo(0);
    }
}

public sealed class SaveFleetGpsTelemetryPingLegacyRequestValidator : AbstractValidator<SaveFleetGpsTelemetryPingLegacyRequest>
{
    public SaveFleetGpsTelemetryPingLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId es obligatorio.");
        RuleFor(x => x.UnitEconomicNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.DeviceId).NotEmpty().MaximumLength(80);
        RuleFor(x => x.SpeedKmH).GreaterThanOrEqualTo(0);
        RuleFor(x => x.FuelLevelPercent).InclusiveBetween(0, 100);
    }
}
