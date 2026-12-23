using System.Text.RegularExpressions;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class UpsertUvaVerificationDictamenLegacyRequestValidator : AbstractValidator<UpsertUvaVerificationDictamenLegacyRequest>
{
    private static readonly string[] AllowedResults = ["APROBADO", "RECHAZADO", "CONDICIONADO"];

    public UpsertUvaVerificationDictamenLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.InspectionFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.EconomicNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.UvaDictamenFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.UvaVerificationCenter).NotEmpty().MaximumLength(160);
        RuleFor(x => x.UvaHologramNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.OverallResult)
            .Must(r => System.Array.Exists(AllowedResults, a => a == r?.Trim().ToUpperInvariant()))
            .WithMessage("OverallResult debe ser APROBADO, RECHAZADO o CONDICIONADO.");
        RuleFor(x => x.UvaValidityExpirationDateUtc).GreaterThanOrEqualTo(x => x.InspectionDateUtc);
        RuleFor(x => x.InspectorName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class RegisterYardFuelDispenserAuditLegacyRequestValidator : AbstractValidator<RegisterYardFuelDispenserAuditLegacyRequest>
{
    public RegisterYardFuelDispenserAuditLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TransactionFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.TankCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.DispenserHoseCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.EconomicNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.LitersDispensed).GreaterThan(0m);
        RuleFor(x => x.OdometerKm).GreaterThanOrEqualTo(x => x.PreviousOdometerKm);
        RuleFor(x => x.EcmOdometerKm).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.ExpectedEfficiencyKmpl).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class AssignCarrierToDispersionOrdersLegacyRequestValidator : AbstractValidator<AssignCarrierToDispersionOrdersLegacyRequest>
{
    public AssignCarrierToDispersionOrdersLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ProviderId).GreaterThan(0).WithMessage("Favor de seleccionar un Proveedor.");
        RuleFor(x => x.ProviderName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.Orders).NotEmpty().WithMessage("No se selecciono ningún Pedido.");
        RuleForEach(x => x.Orders).ChildRules(item => item.RuleFor(o => o.OrderId).GreaterThan(0));
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpsertTripDispersionOrderLegacyRequestValidator : AbstractValidator<UpsertTripDispersionOrderLegacyRequest>
{
    public UpsertTripDispersionOrderLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.LoadNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.AgreementName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.TripType).NotEmpty().MaximumLength(60);
        RuleFor(x => x.NetRateAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.OriginCity).NotEmpty().MaximumLength(120);
        RuleFor(x => x.DestinationCity).NotEmpty().MaximumLength(120);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpsertFleetUnitMonitoringLegacyRequestValidator : AbstractValidator<UpsertFleetUnitMonitoringLegacyRequest>
{
    public UpsertFleetUnitMonitoringLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.UnitGroupId).GreaterThan(0);
        RuleFor(x => x.UnitGroupName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.UnitCategory)
            .Must(c => c?.Trim().ToUpperInvariant() is "REMOLQUE" or "TRACTO")
            .WithMessage("UnitCategory debe ser REMOLQUE o TRACTO.");
        RuleFor(x => x.EconomicNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.MonitoringStatus).NotEmpty().MaximumLength(40);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpdateUnitAvailabilityZonesBatchLegacyRequestValidator : AbstractValidator<UpdateUnitAvailabilityZonesBatchLegacyRequest>
{
    public UpdateUnitAvailabilityZonesBatchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EconomicNumbers).NotEmpty();
        RuleFor(x => x.ZoneName).NotEmpty().MaximumLength(100).When(x => !x.ClearZone);
        RuleFor(x => x.CoordinatorName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpdateUnitAvailabilityCommentsBatchLegacyRequestValidator : AbstractValidator<UpdateUnitAvailabilityCommentsBatchLegacyRequest>
{
    public UpdateUnitAvailabilityCommentsBatchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EconomicNumbers).NotEmpty();
        RuleFor(x => x.CommentText).NotEmpty().MaximumLength(500).When(x => !x.ClearComment);
        RuleFor(x => x.CoordinatorName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class RegisterUnitAvailabilityFollowUpLegacyRequestValidator : AbstractValidator<RegisterUnitAvailabilityFollowUpLegacyRequest>
{
    public RegisterUnitAvailabilityFollowUpLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EconomicNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Moment)
            .Must(m => m?.Trim().ToUpperInvariant() is "INICIO" or "FINAL")
            .WithMessage("Moment debe ser INICIO o FINAL.");
        RuleFor(x => x.FollowUpStatus).NotEmpty().MaximumLength(80).When(x => !x.ClearFollowUp);
        RuleFor(x => x.CoordinatorName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed partial class SaveUnitAvailabilityFollowUpWindowConfigLegacyRequestValidator : AbstractValidator<SaveUnitAvailabilityFollowUpWindowConfigLegacyRequest>
{
    [GeneratedRegex(@"^([01]\d|2[0-3]):[0-5]\d$")]
    private static partial Regex HmRegex();

    public SaveUnitAvailabilityFollowUpWindowConfigLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.StartWindowFromHm).Matches(HmRegex());
        RuleFor(x => x.StartWindowToHm).Matches(HmRegex());
        RuleFor(x => x.FinalWindowFromHm).Matches(HmRegex());
        RuleFor(x => x.FinalWindowToHm).Matches(HmRegex());
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
