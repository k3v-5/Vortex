using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateReeferUnitAssetValidator : AbstractValidator<CreateReeferUnitAssetDto>
{
    public CreateReeferUnitAssetValidator()
    {
        RuleFor(x => x.EquipmentCode)
            .NotEmpty().WithMessage("El código del equipo reefer es obligatorio.")
            .MaximumLength(30).WithMessage("El código del equipo no puede exceder 30 caracteres.");

        RuleFor(x => x.SerialNumber)
            .NotEmpty().WithMessage("El número de serie del fabricante es obligatorio.")
            .MaximumLength(50).WithMessage("El número de serie no puede exceder 50 caracteres.");

        RuleFor(x => x.Brand)
            .NotEmpty().WithMessage("La marca del termógrafo es obligatoria (THERMO_KING, CARRIER_TRANSICOLD, etc.).");

        RuleFor(x => x.AuxiliaryTankCapacityLiters)
            .GreaterThan(0).WithMessage("La capacidad del tanque auxiliar de combustible debe ser mayor a 0 litros.");

        RuleFor(x => x.SupportedZonesCount)
            .InclusiveBetween(1, 3).WithMessage("El número de zonas soportadas debe ser entre 1 y 3.");
    }
}

public class CreateColdChainTripOrderValidator : AbstractValidator<CreateColdChainTripOrderDto>
{
    public CreateColdChainTripOrderValidator()
    {
        RuleFor(x => x.AssignmentOrderId)
            .GreaterThan(0).WithMessage("El ID de la orden de asignación es obligatorio.");

        RuleFor(x => x.AssignmentOrderFolio)
            .NotEmpty().WithMessage("El folio de la orden de asignación es obligatorio.");

        RuleFor(x => x.ReeferUnitAssetId)
            .GreaterThan(0).WithMessage("El equipo de refrigeración seleccionado es obligatorio.");

        RuleFor(x => x.TargetSetPointCelsius)
            .InclusiveBetween(-35.0m, 30.0m).WithMessage("La temperatura consigna SetPoint debe estar entre -35°C y 30°C.");

        RuleFor(x => x.MinAllowedTemperatureCelsius)
            .LessThanOrEqualTo(x => x.TargetSetPointCelsius)
            .WithMessage("La temperatura mínima permitida debe ser menor o igual al SetPoint.");

        RuleFor(x => x.MaxAllowedTemperatureCelsius)
            .GreaterThanOrEqualTo(x => x.TargetSetPointCelsius)
            .WithMessage("La temperatura máxima permitida debe ser mayor o igual al SetPoint.");

        RuleFor(x => x.CargoType)
            .NotEmpty().WithMessage("El tipo de carga perecedera es obligatorio.");
    }
}

public class IngestReeferTelemetryValidator : AbstractValidator<IngestReeferTelemetryDto>
{
    public IngestReeferTelemetryValidator()
    {
        RuleFor(x => x.ColdChainTripOrderId)
            .GreaterThan(0).WithMessage("El ID del viaje monitoreado es obligatorio.");

        RuleFor(x => x.ReturnAirTempCelsius)
            .InclusiveBetween(-40.0m, 60.0m).WithMessage("La lectura de temperatura de retorno está fuera del rango físico (-40°C a 60°C).");

        RuleFor(x => x.DischargeAirTempCelsius)
            .InclusiveBetween(-40.0m, 60.0m).WithMessage("La lectura de temperatura de suministro está fuera del rango físico (-40°C a 60°C).");

        RuleFor(x => x.FuelLevelPercent)
            .InclusiveBetween(0.0m, 100.0m).WithMessage("El nivel de combustible debe estar entre 0% y 100%.");

        RuleFor(x => x.BatteryVoltage)
            .GreaterThan(0.0m).WithMessage("El voltaje de la batería debe ser mayor a 0V.");
    }
}

public class RegisterReeferFuelVoucherValidator : AbstractValidator<RegisterReeferFuelVoucherDto>
{
    public RegisterReeferFuelVoucherValidator()
    {
        RuleFor(x => x.ColdChainTripOrderId)
            .GreaterThan(0).WithMessage("El ID del viaje monitoreado es obligatorio.");

        RuleFor(x => x.FinalEngineHours)
            .GreaterThanOrEqualTo(x => x.InitialEngineHours)
            .WithMessage("Las horas finales de motor deben ser mayores o iguales a las horas iniciales.");

        RuleFor(x => x.LoadedLiters)
            .GreaterThan(0.0m).WithMessage("Los litros de diésel cargados deben ser mayores a 0.");

        RuleFor(x => x.FuelUnitPrice)
            .GreaterThan(0.0m).WithMessage("El precio unitario de combustible debe ser mayor a $0.");

        RuleFor(x => x.ValidatedBy)
            .NotEmpty().WithMessage("El nombre o correo del liquidador/validador es obligatorio.");
    }
}

public class CreatePreCoolingInspectionCertificateValidator : AbstractValidator<CreatePreCoolingInspectionCertificateDto>
{
    public CreatePreCoolingInspectionCertificateValidator()
    {
        RuleFor(x => x.TrailerEconomicNumber)
            .NotEmpty().WithMessage("El número económico del remolque es obligatorio.");

        RuleFor(x => x.ReeferEquipmentCode)
            .NotEmpty().WithMessage("El código del equipo reefer es obligatorio.");

        RuleFor(x => x.PreCoolingDurationMinutes)
            .GreaterThanOrEqualTo(15).WithMessage("La duración mínima de pre-enfriado no puede ser menor a 15 minutos.");

        RuleFor(x => x.InspectorFullName)
            .NotEmpty().WithMessage("El nombre completo del inspector es obligatorio.");
    }
}
