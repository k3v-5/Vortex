using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateCommercialPricingQuotationValidator : AbstractValidator<CreateCommercialPricingQuotationDto>
{
    public CreateCommercialPricingQuotationValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser válido.");
        RuleFor(x => x.CustomerCode).NotEmpty().MaximumLength(50).WithMessage("El código del cliente es obligatorio.");
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(200).WithMessage("La razón social del cliente es obligatoria.");
        RuleFor(x => x.OriginLocationName).NotEmpty().MaximumLength(150).WithMessage("La localidad de origen es requerida.");
        RuleFor(x => x.DestinationLocationName).NotEmpty().MaximumLength(150).WithMessage("La localidad de destino es requerida.");
        RuleFor(x => x.DistanceKm).GreaterThan(0).WithMessage("La distancia en kilómetros debe ser positiva.");
        RuleFor(x => x.BaseFreightPrice).GreaterThan(0).WithMessage("El precio base de flete debe ser mayor a cero.");
        RuleFor(x => x.ValidityDays).InclusiveBetween(1, 90).WithMessage("Los días de vigencia deben estar entre 1 y 90.");
        RuleFor(x => x.ExchangeRate).GreaterThan(0).WithMessage("El tipo de cambio debe ser positivo.");
    }
}

public class CalculateRoutePricingQuoteValidator : AbstractValidator<CalculateRoutePricingQuoteDto>
{
    public CalculateRoutePricingQuoteValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser válido.");
        RuleFor(x => x.OriginLocationName).NotEmpty().WithMessage("El origen es requerido.");
        RuleFor(x => x.DestinationLocationName).NotEmpty().WithMessage("El destino es requerido.");
        RuleFor(x => x.DistanceKm).GreaterThan(0).WithMessage("La distancia calculada debe ser positiva.");
        RuleFor(x => x.DesiredMarginPercent).InclusiveBetween(5m, 80m).WithMessage("El margen deseado debe encontrarse entre 5% y 80%.");
        RuleFor(x => x.CurrentDieselPricePerLiter).GreaterThan(0).WithMessage("El precio de diésel por litro debe ser positivo.");
    }
}

public class AuthorizeCommercialQuotationValidator : AbstractValidator<AuthorizeCommercialQuotationDto>
{
    public AuthorizeCommercialQuotationValidator()
    {
        RuleFor(x => x.QuotationId).GreaterThan(0).WithMessage("El ID de cotización es requerido.");
        RuleFor(x => x.AuthorizedByUser).NotEmpty().MaximumLength(100).WithMessage("El usuario autorizador es obligatorio.");
    }
}

public class ConvertToCommercialAgreementValidator : AbstractValidator<ConvertToCommercialAgreementDto>
{
    public ConvertToCommercialAgreementValidator()
    {
        RuleFor(x => x.QuotationId).GreaterThan(0).WithMessage("El ID de cotización es requerido.");
        RuleFor(x => x.ConvertedByUser).NotEmpty().MaximumLength(100).WithMessage("El usuario que convierte a convenio es obligatorio.");
    }
}

public class RejectCommercialQuotationValidator : AbstractValidator<RejectCommercialQuotationDto>
{
    public RejectCommercialQuotationValidator()
    {
        RuleFor(x => x.QuotationId).GreaterThan(0).WithMessage("El ID de cotización es requerido.");
        RuleFor(x => x.RejectedByUser).NotEmpty().MaximumLength(100).WithMessage("El usuario es obligatorio.");
        RuleFor(x => x.RejectionReason).NotEmpty().MinimumLength(5).WithMessage("El motivo de rechazo debe tener al menos 5 caracteres.");
    }
}

public class CreatePricingRateConfigValidator : AbstractValidator<CreatePricingRateConfigDto>
{
    public CreatePricingRateConfigValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser válido.");
        RuleFor(x => x.RateMatrixCode).NotEmpty().MaximumLength(50).WithMessage("El código de matriz de tarifas es obligatorio.");
        RuleFor(x => x.BaseRatePerKm).GreaterThan(0).WithMessage("La tarifa base por km debe ser mayor a cero.");
        RuleFor(x => x.LoadedRatePerKm).GreaterThan(0).WithMessage("La tarifa por km cargado debe ser positiva.");
        RuleFor(x => x.MinDistanceKm).GreaterThanOrEqualTo(0).WithMessage("La distancia mínima no puede ser negativa.");
        RuleFor(x => x.MaxDistanceKm).GreaterThan(x => x.MinDistanceKm).WithMessage("La distancia máxima debe ser superior a la mínima.");
    }
}

public class CreateCommercialManeuverRateValidator : AbstractValidator<CreateCommercialManeuverRateDto>
{
    public CreateCommercialManeuverRateValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser válido.");
        RuleFor(x => x.ConceptCode).NotEmpty().MaximumLength(50).WithMessage("El código del concepto es obligatorio.");
        RuleFor(x => x.ConceptName).NotEmpty().MaximumLength(150).WithMessage("El nombre del concepto es obligatorio.");
        RuleFor(x => x.DefaultChargeAmount).GreaterThanOrEqualTo(0).WithMessage("El importe de tarifa no puede ser negativo.");
    }
}

public class CreateQuotationClauseValidator : AbstractValidator<CreateQuotationClauseDto>
{
    public CreateQuotationClauseValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser válido.");
        RuleFor(x => x.ClauseCode).NotEmpty().MaximumLength(50).WithMessage("El código de cláusula es obligatorio.");
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200).WithMessage("El título es obligatorio.");
        RuleFor(x => x.ClauseBody).NotEmpty().WithMessage("El texto de la cláusula no puede estar vacío.");
    }
}
