using FluentValidation;
using Vortex.Application.Features.CommercialPricing.DTOs;

namespace Vortex.Application.Features.CommercialPricing.Validators;

public class CreateOrUpdateCommercialPricingParameterValidator : AbstractValidator<CreateOrUpdateCommercialPricingParameterPayload>
{
    public CreateOrUpdateCommercialPricingParameterValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código del parámetro es obligatorio.")
            .MaximumLength(100).WithMessage("El código no puede superar los 100 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del parámetro es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no puede superar los 200 caracteres.");

        RuleFor(x => x.UnitOfMeasure)
            .NotEmpty().WithMessage("La unidad de medida es requerida.")
            .MaximumLength(20);

        RuleFor(x => x.DivideRouteKm)
            .GreaterThan(0).WithMessage("El factor divisor de ruta en kilómetros debe ser mayor a cero.");

        RuleFor(x => x.DivideRouteHours)
            .GreaterThan(0).WithMessage("El factor divisor de ruta en horas debe ser mayor a cero.");
    }
}

public class CreateOrUpdateCommercialPricingRateMatrixValidator : AbstractValidator<CreateOrUpdateCommercialPricingRateMatrixPayload>
{
    public CreateOrUpdateCommercialPricingRateMatrixValidator()
    {
        RuleFor(x => x.TravelType)
            .NotEmpty().WithMessage("El tipo de viaje es obligatorio.");

        RuleFor(x => x.CargoType)
            .NotEmpty().WithMessage("El tipo de carga es obligatorio.");

        RuleFor(x => x.TripModality)
            .NotEmpty().WithMessage("La modalidad de viaje es obligatoria.");

        RuleFor(x => x.PricePerKm)
            .GreaterThan(0).WithMessage("El precio por kilómetro debe ser mayor a cero.");

        RuleFor(x => x.DriverSalaryPerKm)
            .GreaterThanOrEqualTo(0).WithMessage("El costo de operador por km no puede ser negativo.");

        RuleFor(x => x.TargetProfitMarginPercentage)
            .InclusiveBetween(1m, 90m).WithMessage("El margen objetivo de utilidad debe estar entre 1% y 90%.");

        RuleFor(x => x.MinimumKmCharge)
            .GreaterThanOrEqualTo(0).WithMessage("El cobro mínimo de kilómetros no puede ser negativo.");
    }
}

public class CreateOrUpdateCommercialCustomerAgreementValidator : AbstractValidator<CreateOrUpdateCommercialCustomerAgreementPayload>
{
    public CreateOrUpdateCommercialCustomerAgreementValidator()
    {
        RuleFor(x => x.Folio)
            .NotEmpty().WithMessage("El folio de convenio es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("El identificador del cliente es requerido.");

        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("El nombre o razón social del cliente es obligatorio.")
            .MaximumLength(200);

        RuleFor(x => x.EffectiveTo)
            .GreaterThan(x => x.EffectiveFrom).WithMessage("La fecha de vencimiento debe ser posterior a la fecha de inicio.");

        RuleFor(x => x.PaymentCreditDays)
            .InclusiveBetween(0, 180).WithMessage("Los días de crédito deben situarse entre 0 y 180 días.");

        RuleFor(x => x.BaseTariffAmount)
            .GreaterThanOrEqualTo(0).WithMessage("La tarifa base no puede ser negativa.");

        RuleFor(x => x.FuelSurchargePercentage)
            .InclusiveBetween(0m, 100m).WithMessage("El porcentaje de recargo por combustible debe situarse entre 0% y 100%.");

        RuleFor(x => x.VolumeDiscountPercentage)
            .InclusiveBetween(0m, 50m).WithMessage("El descuento por volumen no puede superar el 50%.");
    }
}

public class AddVehicleCategoryRateValidator : AbstractValidator<AddVehicleCategoryRatePayload>
{
    public AddVehicleCategoryRateValidator()
    {
        RuleFor(x => x.CustomerAgreementId)
            .GreaterThan(0).WithMessage("El identificador del convenio es obligatorio.");

        RuleFor(x => x.VehicleCategory)
            .NotEmpty().WithMessage("La categoría de vehículo es requerida.");

        RuleFor(x => x.ModelYearMax)
            .GreaterThanOrEqualTo(x => x.ModelYearMin).WithMessage("El año modelo máximo debe ser mayor o igual al año modelo mínimo.");

        RuleFor(x => x.GuaranteedPerformanceKmL)
            .GreaterThan(0).WithMessage("El rendimiento garantizado (km/L) debe ser mayor a cero.");
    }
}

public class RegisterCommercialCustomerIncidentValidator : AbstractValidator<RegisterCommercialCustomerIncidentPayload>
{
    public RegisterCommercialCustomerIncidentValidator()
    {
        RuleFor(x => x.IncidentFolio)
            .NotEmpty().WithMessage("El folio de incidencia es requerido.");

        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("El identificador del cliente es obligatorio.");

        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("El nombre del cliente es obligatorio.");

        RuleFor(x => x.IncidentType)
            .NotEmpty().WithMessage("El tipo de incidencia es obligatorio.");

        RuleFor(x => x.ClaimAmount)
            .GreaterThanOrEqualTo(0).WithMessage("El importe reclamado no puede ser negativo.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripción de la incidencia es obligatoria.")
            .MaximumLength(1000);
    }
}

public class ConfigureCommercialPricingAuthorizationValidator : AbstractValidator<ConfigureCommercialPricingAuthorizationPayload>
{
    public ConfigureCommercialPricingAuthorizationValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0).WithMessage("El ID de usuario es obligatorio.");

        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("El nombre de usuario es obligatorio.");

        RuleFor(x => x.MaxDiscountPercentageAllowed)
            .InclusiveBetween(0m, 50m).WithMessage("El descuento máximo permitido debe estar entre 0% y 50%.");

        RuleFor(x => x.MinProfitMarginPercentageRequired)
            .InclusiveBetween(1m, 90m).WithMessage("El margen de utilidad mínimo requerido debe estar entre 1% y 90%.");

        RuleFor(x => x.MaxCreditDaysAllowed)
            .InclusiveBetween(0m, 180m).WithMessage("Los días de crédito máximos permitidos deben estar entre 0 y 180.");
    }
}

public class QuoteCalculationRequestValidator : AbstractValidator<QuoteCalculationRequestPayload>
{
    public QuoteCalculationRequestValidator()
    {
        RuleFor(x => x.DistanceKm)
            .GreaterThan(0).WithMessage("La distancia en kilómetros debe ser mayor a cero.");

        RuleFor(x => x.TravelType)
            .NotEmpty().WithMessage("El tipo de viaje es obligatorio.");

        RuleFor(x => x.CargoType)
            .NotEmpty().WithMessage("El tipo de carga es obligatorio.");

        RuleFor(x => x.TripModality)
            .NotEmpty().WithMessage("La modalidad de viaje es obligatoria.");

        RuleFor(x => x.RequestedDiscountPercentage)
            .InclusiveBetween(0m, 50m).WithMessage("El descuento solicitado debe estar entre 0% y 50%.");
    }
}
