using System;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

// =================================================================================================
// Sub-lot D-01.168 Validators (PARITY_MATRIX L890-L895)
// =================================================================================================

public class UpsertDealerNetworkGeoMapLegacyRequestValidator : AbstractValidator<UpsertDealerNetworkGeoMapLegacyRequest>
{
    public UpsertDealerNetworkGeoMapLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DealerCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.DealerName).NotEmpty().MaximumLength(160);
        When(x => x.Latitude.HasValue, () => RuleFor(x => x.Latitude!.Value).InclusiveBetween(-90m, 90m));
        When(x => x.Longitude.HasValue, () => RuleFor(x => x.Longitude!.Value).InclusiveBetween(-180m, 180m));
    }
}

public class UpsertLocalityGeoMapLegacyRequestValidator : AbstractValidator<UpsertLocalityGeoMapLegacyRequest>
{
    public UpsertLocalityGeoMapLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.LocalityCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(160);
        RuleFor(x => x.State).NotEmpty().MaximumLength(80);
        When(x => x.Latitude.HasValue, () => RuleFor(x => x.Latitude!.Value).InclusiveBetween(-90m, 90m));
        When(x => x.Longitude.HasValue, () => RuleFor(x => x.Longitude!.Value).InclusiveBetween(-180m, 180m));
    }
}

public class AddPreBitacoraRouteSegmentLegacyRequestValidator : AbstractValidator<AddPreBitacoraRouteSegmentLegacyRequest>
{
    public AddPreBitacoraRouteSegmentLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PreBitacoraId).GreaterThan(0);
        RuleFor(x => x.SegmentCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.OriginLocalityName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.DestinationLocalityName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.DistanceKm).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.TotalTollAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.AgreementTollAmount).GreaterThanOrEqualTo(0m)
            .LessThanOrEqualTo(x => x.TotalTollAmount);
    }
}

public class SavePreBitacoraFerryTicketLegacyRequestValidator : AbstractValidator<SavePreBitacoraFerryTicketLegacyRequest>
{
    public SavePreBitacoraFerryTicketLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PreBitacoraId).GreaterThan(0);
        RuleFor(x => x.TripReference).NotEmpty().MaximumLength(50);
        RuleFor(x => x.FerryTicketCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Observations).MaximumLength(120);
    }
}

public class UpsertSatDownloadedVoucherMetadataLegacyRequestValidator : AbstractValidator<UpsertSatDownloadedVoucherMetadataLegacyRequest>
{
    public UpsertSatDownloadedVoucherMetadataLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Uuid).NotEmpty().MaximumLength(64);
        RuleFor(x => x.IssuerRfc).NotEmpty().Length(12, 13);
        RuleFor(x => x.IssuerName).NotEmpty().MaximumLength(220);
        RuleFor(x => x.ReceiverRfc).NotEmpty().Length(12, 13);
        RuleFor(x => x.TotalAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.VoucherType).NotEmpty().MaximumLength(20);
        RuleFor(x => x.SatStatus).NotEmpty().MaximumLength(30);
    }
}

public class SaveExecutiveKpiMetricTargetLegacyRequestValidator : AbstractValidator<SaveExecutiveKpiMetricTargetLegacyRequest>
{
    public SaveExecutiveKpiMetricTargetLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Concept).NotEmpty().MaximumLength(140);
        RuleFor(x => x.TargetYear).InclusiveBetween(2000, 2100);
        RuleFor(x => x.TargetMonth).InclusiveBetween(1, 12);
        RuleFor(x => x.TargetGoal).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.NaturalDays).GreaterThan(0)
            .Must((req, days) => req.TargetYear >= 2000 && req.TargetMonth is >= 1 and <= 12 && days <= DateTime.DaysInMonth(req.TargetYear, req.TargetMonth))
            .WithMessage("NaturalDays no puede exceder los días del mes.");
        RuleFor(x => x.BusinessDays).GreaterThan(0)
            .LessThanOrEqualTo(x => x.NaturalDays)
            .WithMessage("BusinessDays no puede exceder NaturalDays.");
    }
}
