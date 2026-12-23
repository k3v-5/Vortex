using FluentValidation;
using Vortex.Common.Results;
using Vortex.Common.Validation;

namespace Vortex.Application.Common.Integrations;

public static class IntegrationValidationRunner
{
    public static Result<T> Validate<T>(IValidator<T> validator, T? instance)
    {
        if (instance is null)
            return Result<T>.Failure("El payload de la solicitud no puede ser nulo.", "VALIDATION_ERROR");

        var result = validator.Validate(instance);
        if (result.IsValid)
            return Result<T>.Success(instance);

        string errors = string.Join("; ", result.Errors.Select(e => e.ErrorMessage).Distinct());
        return Result<T>.Failure(errors, "VALIDATION_ERROR");
    }
}

public sealed class TelemetrySyncRequestValidator : AbstractValidator<TelemetrySyncRequest>
{
    public TelemetrySyncRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId debe ser mayor a cero.");
        RuleFor(x => x.ToUtc).GreaterThanOrEqualTo(x => x.FromUtc).WithMessage("ToUtc debe ser mayor o igual a FromUtc.");
    }
}

public sealed class TelemetryWebhookPingRequestValidator : AbstractValidator<TelemetryWebhookPingRequest>
{
    public TelemetryWebhookPingRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.UnitCode).NotEmpty().MaximumLength(64);
        RuleFor(x => x.Provider).NotEmpty().MaximumLength(64);
        RuleFor(x => x).Must(x => IntegrationSchemaHelper.IsValidLatLon(x.Latitude, x.Longitude))
            .WithMessage("Coordenadas GPS fuera de rango válido.");
        RuleFor(x => x.SpeedKmh).InclusiveBetween(0, 260);
        RuleFor(x => x.FuelLevelPercent).InclusiveBetween(0, 100);
    }
}

public sealed class TollCrossingsSyncRequestValidator : AbstractValidator<TollCrossingsSyncRequest>
{
    public TollCrossingsSyncRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ToUtc).GreaterThanOrEqualTo(x => x.FromUtc);
    }
}

public sealed class TollDisputeRequestValidator : AbstractValidator<TollDisputeRequest>
{
    public TollDisputeRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ExternalCrossingId).NotEmpty().MaximumLength(100);
        RuleFor(x => x.TagNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ReasonCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
        RuleFor(x => x.ClaimedAmountMxn).GreaterThan(0m);
    }
}

public sealed class SpeiCepVerifyRequestValidator : AbstractValidator<SpeiCepVerifyRequest>
{
    public SpeiCepVerifyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TrackingKey).Must(IntegrationSchemaHelper.IsValidTrackingKey)
            .WithMessage("Clave de rastreo SPEI inválida.");
        RuleFor(x => x.IssuingBankCode).NotEmpty().MaximumLength(10);
        RuleFor(x => x.ReceivingBankCode).NotEmpty().MaximumLength(10);
        RuleFor(x => x.BeneficiaryAccountOrClabe).NotEmpty().MaximumLength(20);
        RuleFor(x => x.AmountMxn).GreaterThan(0m);
    }
}

public sealed class SpeiDisbursementRequestValidator : AbstractValidator<SpeiDisbursementRequest>
{
    public SpeiDisbursementRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ReferenceCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.BeneficiaryRfc).Must(TaxValidationHelper.IsValidRfc)
            .WithMessage("RFC del beneficiario inválido.");
        RuleFor(x => x.BeneficiaryClabe).Must(IntegrationSchemaHelper.IsValidMexicanClabe)
            .WithMessage("CLABE interbancaria inválida (debe tener 18 dígitos y dígito verificador Banxico válido).");
        RuleFor(x => x.AmountMxn).GreaterThan(0m);
        RuleFor(x => x.Concept).NotEmpty().MaximumLength(200);
    }
}

public sealed class BankStatementParseRequestValidator : AbstractValidator<BankStatementParseRequest>
{
    public BankStatementParseRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.BankCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.AccountNumber).NotEmpty().MaximumLength(34);
        RuleFor(x => x.Format).NotEmpty().MaximumLength(20);
        RuleFor(x => x.RawContent).NotEmpty();
    }
}

public sealed class FuelTransactionsSyncRequestValidator : AbstractValidator<FuelTransactionsSyncRequest>
{
    public FuelTransactionsSyncRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ToUtc).GreaterThanOrEqualTo(x => x.FromUtc);
    }
}

public sealed class FuelCardAuthorizeRequestValidator : AbstractValidator<FuelCardAuthorizeRequest>
{
    public FuelCardAuthorizeRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CardNumber).NotEmpty().MaximumLength(32);
        RuleFor(x => x.UnitCode).NotEmpty().MaximumLength(64);
        RuleFor(x => x.MaxAmountMxn).GreaterThan(0m);
        RuleFor(x => x.MaxLiters).GreaterThan(0m);
    }
}

public sealed class EdiOutboundDispatchRequestValidator : AbstractValidator<EdiOutboundDispatchRequest>
{
    public EdiOutboundDispatchRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TradingPartnerCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.TransactionSet).NotEmpty().MaximumLength(20);
        RuleFor(x => x.ControlNumber).NotEmpty().MaximumLength(32);
        RuleFor(x => x.VinsOrItems).NotEmpty().WithMessage("Debe incluir al menos un VIN o ítem EDI.");
    }
}

public sealed class EdiInboundParseRequestValidator : AbstractValidator<EdiInboundParseRequest>
{
    public EdiInboundParseRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TradingPartnerCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.TransactionSet).NotEmpty().MaximumLength(20);
        RuleFor(x => x.RawPayload).NotEmpty();
    }
}

public sealed class MapsRouteRequestValidator : AbstractValidator<MapsRouteRequest>
{
    public MapsRouteRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Origin).NotNull()
            .Must(o => o is not null && IntegrationSchemaHelper.IsValidLatLon(o.Latitude, o.Longitude))
            .WithMessage("Coordenadas de origen inválidas.");
        RuleFor(x => x.Destination).NotNull()
            .Must(d => d is not null && IntegrationSchemaHelper.IsValidLatLon(d.Latitude, d.Longitude))
            .WithMessage("Coordenadas de destino inválidas.");
        RuleFor(x => x.Axles).InclusiveBetween(2, 12);
    }
}

public sealed class MapsReverseGeocodeRequestValidator : AbstractValidator<MapsReverseGeocodeRequest>
{
    public MapsReverseGeocodeRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x).Must(x => IntegrationSchemaHelper.IsValidLatLon(x.Latitude, x.Longitude))
            .WithMessage("Coordenadas inválidas para geocodificación inversa.");
    }
}

public sealed class MapsTollEstimateRequestValidator : AbstractValidator<MapsTollEstimateRequest>
{
    public MapsTollEstimateRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Origin).NotNull()
            .Must(o => o is not null && IntegrationSchemaHelper.IsValidLatLon(o.Latitude, o.Longitude));
        RuleFor(x => x.Destination).NotNull()
            .Must(d => d is not null && IntegrationSchemaHelper.IsValidLatLon(d.Latitude, d.Longitude));
        RuleFor(x => x.Axles).InclusiveBetween(2, 12);
    }
}

public sealed class WhatsAppSendRequestValidator : AbstractValidator<WhatsAppSendRequest>
{
    public WhatsAppSendRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RecipientOrGroupId).NotEmpty().MaximumLength(100);
        RuleFor(x => x.MessageText).NotEmpty().MaximumLength(4096);
    }
}

public sealed class SmsSendRequestValidator : AbstractValidator<SmsSendRequest>
{
    public SmsSendRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PhoneNumberE164).Must(IntegrationSchemaHelper.IsValidE164Phone)
            .WithMessage("El número telefónico debe estar en formato E.164 (ej. +525512345678).");
        RuleFor(x => x.MessageText).NotEmpty().MaximumLength(1600);
    }
}
