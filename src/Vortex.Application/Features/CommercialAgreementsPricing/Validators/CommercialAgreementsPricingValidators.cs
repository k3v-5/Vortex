using FluentValidation;
using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;

namespace Vortex.Application.Features.CommercialAgreementsPricing.Validators;

public class CreateCommercialFreightAgreementRequestValidator : AbstractValidator<CreateCommercialFreightAgreementRequest>
{
    public CreateCommercialFreightAgreementRequestValidator()
    {
        RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("El cliente es obligatorio.");
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(200).WithMessage("La razón social del cliente es obligatoria.");
        RuleFor(x => x.AgreementName).NotEmpty().MaximumLength(200).WithMessage("El nombre o descripción del convenio es obligatorio.");
        RuleFor(x => x.AgreementType).NotEmpty().Must(t => t == "VENTA_DIRECTA" || t == "ALIADO_LOGISTICO" || t == "PERMISIONARIO" || t == "DEDICADO")
            .WithMessage("Tipo de convenio inválido.");
        RuleFor(x => x.StartDateUtc).LessThan(x => x.EndDateUtc).WithMessage("La fecha de inicio debe ser anterior a la fecha de término.");
        RuleFor(x => x.FuelSurchargeBasePercentage).GreaterThanOrEqualTo(0m).LessThanOrEqualTo(100m)
            .WithMessage("El porcentaje de escalatoria de combustible debe estar entre 0% y 100%.");
        RuleFor(x => x.Currency).NotEmpty().Must(c => c == "MXN" || c == "USD").WithMessage("Moneda debe ser MXN o USD.");
    }
}

public class CreateAgreementRouteTariffItemRequestValidator : AbstractValidator<CreateAgreementRouteTariffItemRequest>
{
    public CreateAgreementRouteTariffItemRequestValidator()
    {
        RuleFor(x => x.CommercialFreightAgreementId).GreaterThan(0).WithMessage("El convenio comercial es obligatorio.");
        RuleFor(x => x.OriginCity).NotEmpty().MaximumLength(100).WithMessage("La ciudad de origen es obligatoria.");
        RuleFor(x => x.DestinationCity).NotEmpty().MaximumLength(100).WithMessage("La ciudad de destino es obligatoria.");
        RuleFor(x => x.DistanceKm).GreaterThan(0m).WithMessage("La distancia en kilómetros debe ser mayor a cero.");
        RuleFor(x => x.AgreedBaseRate).GreaterThan(0m).WithMessage("La tarifa base pactada debe ser mayor a cero.");
        RuleFor(x => x.LoadingHoursFree).GreaterThanOrEqualTo(0).WithMessage("Horas libres de carga no pueden ser negativas.");
        RuleFor(x => x.UnloadingHoursFree).GreaterThanOrEqualTo(0).WithMessage("Horas libres de descarga no pueden ser negativas.");
        RuleFor(x => x.DemurrageRatePerHour).GreaterThanOrEqualTo(0m).WithMessage("Tarifa de estadía por hora no puede ser negativa.");
    }
}

public class CreateFreightPricingQuoteRequestValidator : AbstractValidator<CreateFreightPricingQuoteRequest>
{
    public CreateFreightPricingQuoteRequestValidator()
    {
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(200).WithMessage("El nombre del cliente o prospecto es obligatorio.");
        RuleFor(x => x.ContactEmail).NotEmpty().EmailAddress().WithMessage("Correo electrónico de contacto inválido.");
        RuleFor(x => x.OriginAddress).NotEmpty().MaximumLength(300).WithMessage("La dirección o ciudad de origen es requerida.");
        RuleFor(x => x.DestinationAddress).NotEmpty().MaximumLength(300).WithMessage("La dirección o ciudad de destino es requerida.");
        RuleFor(x => x.EstimatedDistanceKm).GreaterThan(0m).WithMessage("La distancia estimada en km debe ser mayor a cero.");
        RuleFor(x => x.BaseRateAmount).GreaterThan(0m).WithMessage("El flete base debe ser mayor a cero.");
        RuleFor(x => x.ValidityDays).InclusiveBetween(1, 90).WithMessage("Días de vigencia deben estar entre 1 y 90.");
        RuleFor(x => x.Currency).NotEmpty().Must(c => c == "MXN" || c == "USD").WithMessage("Moneda debe ser MXN o USD.");
    }
}

public class RunFreightPricingSimulationRequestValidator : AbstractValidator<RunFreightPricingSimulationRequest>
{
    public RunFreightPricingSimulationRequestValidator()
    {
        RuleFor(x => x.TotalKmRoundTrip).GreaterThan(0m).WithMessage("Los kilómetros totales de ruta deben ser mayores a cero.");
        RuleFor(x => x.DieselCostPerLiter).GreaterThan(0m).WithMessage("El costo de diésel por litro debe ser mayor a cero.");
        RuleFor(x => x.FuelEfficiencyKmPerLiter).GreaterThan(0m).WithMessage("El rendimiento de combustible (km/l) debe ser mayor a cero.");
        RuleFor(x => x.TargetProfitMarginPercentage).GreaterThan(0m).LessThan(100m)
            .WithMessage("El margen objetivo de utilidad debe estar entre 1% y 99%.");
    }
}

public class UpsertDynamicKmTariffRequestValidator : AbstractValidator<UpsertDynamicKmTariffRequest>
{
    public UpsertDynamicKmTariffRequestValidator()
    {
        RuleFor(x => x.VehicleType).NotEmpty().WithMessage("La configuración vehicular es obligatoria.");
        RuleFor(x => x.MinKmRange).GreaterThanOrEqualTo(0m).WithMessage("Rango mínimo de km no puede ser negativo.");
        RuleFor(x => x.MaxKmRange).GreaterThan(x => x.MinKmRange).WithMessage("Rango máximo de km debe ser mayor al rango mínimo.");
        RuleFor(x => x.StandardRatePerKm).GreaterThan(0m).WithMessage("Tarifa estándar por km debe ser mayor a cero.");
    }
}

public class UpsertManueverChargeTariffRequestValidator : AbstractValidator<UpsertManueverChargeTariffRequest>
{
    public UpsertManueverChargeTariffRequestValidator()
    {
        RuleFor(x => x.ManueverCode).NotEmpty().MaximumLength(50).WithMessage("El código de maniobra es obligatorio.");
        RuleFor(x => x.ManueverName).NotEmpty().MaximumLength(150).WithMessage("El nombre de la maniobra es obligatorio.");
        RuleFor(x => x.BaseFee).GreaterThanOrEqualTo(0m).WithMessage("La cuota base de maniobra no puede ser negativa.");
    }
}

public class ProcessAgreementApprovalRequestValidator : AbstractValidator<ProcessAgreementApprovalRequest>
{
    public ProcessAgreementApprovalRequestValidator()
    {
        RuleFor(x => x.CommercialFreightAgreementId).GreaterThan(0).WithMessage("El ID del convenio es obligatorio.");
        RuleFor(x => x.ApproverUser).NotEmpty().WithMessage("El usuario aprobador es obligatorio.");
        RuleFor(x => x.Decision).NotEmpty().Must(d => d == "APROBADO" || d == "RECHAZADO" || d == "OBSERVADO")
            .WithMessage("Decisión de aprobación no válida.");
    }
}
