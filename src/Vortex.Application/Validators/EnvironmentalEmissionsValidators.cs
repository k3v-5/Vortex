using System;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateEnvironmentalVerificationValidator : AbstractValidator<CreateEnvironmentalVerificationDto>
{
    public CreateEnvironmentalVerificationValidator()
    {
        RuleFor(x => x.VehicleId)
            .GreaterThan(0).WithMessage("El identificador del vehículo es obligatorio.");

        RuleFor(x => x.EconomicNumber)
            .NotEmpty().WithMessage("El número económico del vehículo es obligatorio.")
            .MaximumLength(50).WithMessage("El número económico no puede exceder 50 caracteres.");

        RuleFor(x => x.VerificationCertificateFolio)
            .NotEmpty().WithMessage("El folio del certificado de verificación ambiental es obligatorio.")
            .MaximumLength(100).WithMessage("El folio no puede exceder 100 caracteres.");

        RuleFor(x => x.VerificationPeriod)
            .NotEmpty().WithMessage("El periodo de verificación (ej. 2026-1) es obligatorio.");

        RuleFor(x => x.VerificationCenterName)
            .NotEmpty().WithMessage("El nombre o razón social del verificentro es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre del verificentro no puede exceder 200 caracteres.");

        RuleFor(x => x.SmokeAbsorptionCoefficientK)
            .GreaterThanOrEqualTo(0m).WithMessage("El coeficiente de absorción k debe ser mayor o igual a cero.");

        RuleFor(x => x.SmokeOpacityPercentage)
            .InclusiveBetween(0m, 100m).WithMessage("El porcentaje de opacidad de humo debe ubicarse entre 0% y 100%.");

        RuleFor(x => x.OdometerKm)
            .GreaterThanOrEqualTo(0).WithMessage("El kilometraje del odómetro no puede ser negativo.");

        RuleFor(x => x.CostAmount)
            .GreaterThanOrEqualTo(0m).WithMessage("El costo del trámite no puede ser negativo.");

        RuleFor(x => x.VehicleModelYear)
            .InclusiveBetween(1980, DateTime.UtcNow.Year + 2).WithMessage("El año-modelo del vehículo no es válido.");
    }
}

public class CreateSmartWayAssessmentValidator : AbstractValidator<CreateSmartWayAssessmentDto>
{
    public CreateSmartWayAssessmentValidator()
    {
        RuleFor(x => x.AssessmentYear)
            .InclusiveBetween(2020, DateTime.UtcNow.Year + 1).WithMessage("El año de evaluación no es válido.");

        RuleFor(x => x.VehicleId)
            .GreaterThan(0).WithMessage("El identificador del vehículo es obligatorio.");

        RuleFor(x => x.EconomicNumber)
            .NotEmpty().WithMessage("El número económico es obligatorio.");

        RuleFor(x => x.AnnualDistanceKm)
            .GreaterThan(0m).WithMessage("La distancia anual recorrida debe ser mayor a cero.");

        RuleFor(x => x.AnnualDieselConsumedLiters)
            .GreaterThan(0m).WithMessage("Los litros anuales de diésel consumidos deben ser mayores a cero.");

        RuleFor(x => x.AnnualFreightTonKilometers)
            .GreaterThanOrEqualTo(0m).WithMessage("Las toneladas-kilómetro transportadas no pueden ser negativas.");
    }
}

public class CalculateTripCarbonFootprintValidator : AbstractValidator<CalculateTripCarbonFootprintDto>
{
    public CalculateTripCarbonFootprintValidator()
    {
        RuleFor(x => x.TripFolio)
            .NotEmpty().WithMessage("El folio del viaje es obligatorio.")
            .MaximumLength(100).WithMessage("El folio del viaje no puede exceder 100 caracteres.");

        RuleFor(x => x.VehicleId)
            .GreaterThan(0).WithMessage("El identificador del vehículo es obligatorio.");

        RuleFor(x => x.EconomicNumber)
            .NotEmpty().WithMessage("El número económico es obligatorio.");

        RuleFor(x => x.DistanceKm)
            .GreaterThan(0m).WithMessage("La distancia recorrida del viaje debe ser mayor a cero.");

        RuleFor(x => x.DieselConsumedLiters)
            .GreaterThan(0m).WithMessage("El volumen de diésel consumido debe ser mayor a cero.");

        RuleFor(x => x.CargoWeightTons)
            .GreaterThanOrEqualTo(0m).WithMessage("El peso de la carga no puede ser negativo.");
    }
}

public class CreateEnvironmentalInsuranceOffsetValidator : AbstractValidator<CreateEnvironmentalInsuranceOffsetDto>
{
    public CreateEnvironmentalInsuranceOffsetValidator()
    {
        RuleFor(x => x.InsuranceCarrierName)
            .NotEmpty().WithMessage("La aseguradora ambiental o entidad certificadora es obligatoria.")
            .MaximumLength(200).WithMessage("El nombre de la aseguradora no puede exceder 200 caracteres.");

        RuleFor(x => x.PolicyNumber)
            .NotEmpty().WithMessage("El número de póliza o certificado es obligatorio.")
            .MaximumLength(100).WithMessage("El número de póliza no puede exceder 100 caracteres.");

        RuleFor(x => x.InsuredAmount)
            .GreaterThan(0m).WithMessage("La suma asegurada ambiental debe ser mayor a cero.");

        RuleFor(x => x.ValidFromUtc)
            .NotEmpty().WithMessage("La fecha de inicio de vigencia es obligatoria.");

        RuleFor(x => x.ValidToUtc)
            .GreaterThan(x => x.ValidFromUtc).WithMessage("La fecha de vencimiento debe ser posterior al inicio de vigencia.");

        RuleFor(x => x.CarbonCreditsPurchasedTons)
            .GreaterThanOrEqualTo(0m).WithMessage("Los créditos de carbono adquiridos no pueden ser negativos.");

        RuleFor(x => x.AnnualPremiumAmount)
            .GreaterThanOrEqualTo(0m).WithMessage("La prima anual no puede ser negativa.");
    }
}
