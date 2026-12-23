using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateYardBayTerminalValidator : AbstractValidator<CreateYardBayTerminalDto>
{
    public CreateYardBayTerminalValidator()
    {
        RuleFor(x => x.YardCode)
            .NotEmpty().WithMessage("El código del patio logístico es obligatorio.")
            .MaximumLength(30).WithMessage("El código del patio no debe exceder 30 caracteres.");

        RuleFor(x => x.YardName)
            .NotEmpty().WithMessage("El nombre del patio es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre del patio no debe exceder 150 caracteres.");

        RuleFor(x => x.TotalSlotsCapacity)
            .GreaterThan(0).WithMessage("La capacidad total de cajones debe ser mayor a cero.");

        RuleFor(x => x.TotalRampBaysCapacity)
            .GreaterThanOrEqualTo(0).WithMessage("La capacidad de bahías de rampa no puede ser negativa.");

        RuleFor(x => x.YardType)
            .NotEmpty().WithMessage("El tipo de patio es obligatorio.");
    }
}

public class UpdateYardBayTerminalValidator : AbstractValidator<UpdateYardBayTerminalDto>
{
    public UpdateYardBayTerminalValidator()
    {
        RuleFor(x => x.YardName)
            .NotEmpty().WithMessage("El nombre del patio es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre del patio no debe exceder 150 caracteres.");

        RuleFor(x => x.TotalSlotsCapacity)
            .GreaterThan(0).WithMessage("La capacidad total de cajones debe ser mayor a cero.");

        RuleFor(x => x.TotalRampBaysCapacity)
            .GreaterThanOrEqualTo(0).WithMessage("La capacidad de bahías de rampa no puede ser negativa.");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("El estatus del patio es obligatorio.");
    }
}

public class CreateYardBaySlotValidator : AbstractValidator<CreateYardBaySlotDto>
{
    public CreateYardBaySlotValidator()
    {
        RuleFor(x => x.YardLocationId)
            .GreaterThan(0).WithMessage("Debe asociar un patio logístico válido.");

        RuleFor(x => x.SlotNumber)
            .NotEmpty().WithMessage("El número o identificador del cajón/bahía es obligatorio.")
            .MaximumLength(50).WithMessage("El número de cajón no debe exceder 50 caracteres.");

        RuleFor(x => x.BlockZone)
            .NotEmpty().WithMessage("La zona o bloque del patio es obligatoria.")
            .MaximumLength(50).WithMessage("La zona no debe exceder 50 caracteres.");

        RuleFor(x => x.SlotType)
            .NotEmpty().WithMessage("El tipo de bahía/cajón es obligatorio.");
    }
}

public class UpdateYardBaySlotValidator : AbstractValidator<UpdateYardBaySlotDto>
{
    public UpdateYardBaySlotValidator()
    {
        RuleFor(x => x.SlotNumber)
            .NotEmpty().WithMessage("El número de cajón es obligatorio.");

        RuleFor(x => x.BlockZone)
            .NotEmpty().WithMessage("La zona del patio es obligatoria.");

        RuleFor(x => x.OccupancyStatus)
            .NotEmpty().WithMessage("El estatus de ocupación es obligatorio.");
    }
}

public class AssignSlotOccupantValidator : AbstractValidator<AssignSlotOccupantDto>
{
    public AssignSlotOccupantValidator()
    {
        RuleFor(x => x)
            .Must(x => !string.IsNullOrWhiteSpace(x.CurrentUnitEconomicNumber) ||
                       !string.IsNullOrWhiteSpace(x.CurrentTrailerEconomicNumber) ||
                       !string.IsNullOrWhiteSpace(x.CurrentVinOrContainer))
            .WithMessage("Debe especificar al menos un recurso ocupante (Unidad, Remolque o Contenedor/VIN).");
    }
}

public class CreateYardGateAccessValidator : AbstractValidator<CreateYardGateAccessDto>
{
    public CreateYardGateAccessValidator()
    {
        RuleFor(x => x.YardLocationId)
            .GreaterThan(0).WithMessage("Debe asociar un patio logístico válido.");

        RuleFor(x => x.AccessType)
            .NotEmpty().WithMessage("El tipo de acceso (ENTRADA o SALIDA) es obligatorio.")
            .Must(x => x == "ENTRADA" || x == "SALIDA")
            .WithMessage("El tipo de acceso debe ser ENTRADA o SALIDA.");

        RuleFor(x => x.UnitEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");

        RuleFor(x => x.DriverFullName)
            .NotEmpty().WithMessage("El nombre del operador/conductor es obligatorio.");

        RuleFor(x => x.OdometerKm)
            .GreaterThanOrEqualTo(0).WithMessage("El odómetro no puede ser negativo.");

        RuleFor(x => x.FuelLevelPercentage)
            .InclusiveBetween(0.0, 100.0).WithMessage("El nivel de combustible debe estar entre 0% y 100%.");

        RuleFor(x => x.VisitReason)
            .NotEmpty().WithMessage("El motivo de visita o acceso es obligatorio.");
    }
}

public class CreateYardMovementOrderValidator : AbstractValidator<CreateYardMovementOrderDto>
{
    public CreateYardMovementOrderValidator()
    {
        RuleFor(x => x.YardLocationId)
            .GreaterThan(0).WithMessage("Debe asociar un patio logístico válido.");

        RuleFor(x => x.UnitOrTrailerIdentifier)
            .NotEmpty().WithMessage("El identificador del recurso a mover (unidad o remolque) es obligatorio.");

        RuleFor(x => x.OriginSlotCode)
            .NotEmpty().WithMessage("La bahía o cajón de origen es obligatorio.");

        RuleFor(x => x.DestinationSlotCode)
            .NotEmpty().WithMessage("La bahía o cajón de destino es obligatorio.");

        RuleFor(x => x.MovementReason)
            .NotEmpty().WithMessage("El motivo del movimiento es obligatorio.");

        RuleFor(x => x.YardOperatorFullName)
            .NotEmpty().WithMessage("El nombre del operador maniobrista es obligatorio.");
    }
}

public class StartMovementOrderValidator : AbstractValidator<StartMovementOrderDto>
{
    public StartMovementOrderValidator()
    {
        RuleFor(x => x)
            .NotNull().WithMessage("Los parámetros de inicio de movimiento no pueden ser nulos.");
    }
}

public class CompleteMovementOrderValidator : AbstractValidator<CompleteMovementOrderDto>
{
    public CompleteMovementOrderValidator()
    {
        RuleFor(x => x.CycleDurationMinutes)
            .GreaterThanOrEqualTo(0).WithMessage("La duración del ciclo en minutos no puede ser negativa.");
    }
}

public class CreateYardManeuverRateValidator : AbstractValidator<CreateYardManeuverRateDto>
{
    public CreateYardManeuverRateValidator()
    {
        RuleFor(x => x.RateCode)
            .NotEmpty().WithMessage("El código de tarifa es obligatorio.")
            .MaximumLength(30).WithMessage("El código no debe exceder 30 caracteres.");

        RuleFor(x => x.ServiceDescription)
            .NotEmpty().WithMessage("La descripción del servicio es obligatoria.")
            .MaximumLength(200).WithMessage("La descripción no debe exceder 200 caracteres.");

        RuleFor(x => x.BaseAmount)
            .GreaterThanOrEqualTo(0).WithMessage("El importe base no puede ser negativo.");

        RuleFor(x => x.TaxVatPercentage)
            .GreaterThanOrEqualTo(0).WithMessage("El porcentaje de IVA no puede ser negativo.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("La moneda es obligatoria.");
    }
}
