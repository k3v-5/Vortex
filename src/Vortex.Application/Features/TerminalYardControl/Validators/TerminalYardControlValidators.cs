using System;
using Vortex.Application.Features.TerminalYardControl.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.TerminalYardControl.Validators;

public class CreateTerminalYardFacilityRequestValidator : AbstractValidator<CreateTerminalYardFacilityRequest>
{
    public CreateTerminalYardFacilityRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código del patio es obligatorio.")
            .MaximumLength(50).WithMessage("El código no puede exceder 50 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del patio es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres.");

        RuleFor(x => x.LocationAddress)
            .NotEmpty().WithMessage("La dirección o ubicación física es obligatoria.")
            .MaximumLength(500).WithMessage("La dirección no puede exceder 500 caracteres.");

        RuleFor(x => x.TotalSpotsCapacity)
            .GreaterThan(0).WithMessage("La capacidad total de cajones debe ser mayor a cero.");
    }
}

public class CreateTerminalYardParkingSpotRequestValidator : AbstractValidator<CreateTerminalYardParkingSpotRequest>
{
    public CreateTerminalYardParkingSpotRequestValidator()
    {
        RuleFor(x => x.YardFacilityId)
            .GreaterThan(0).WithMessage("El ID de la instalación de patio es requerido.");

        RuleFor(x => x.SpotNumber)
            .GreaterThan(0).WithMessage("El número de cajón debe ser mayor a cero.");

        RuleFor(x => x.SpotName)
            .NotEmpty().WithMessage("El nombre o etiqueta del cajón es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre del cajón no puede exceder 100 caracteres.");
    }
}

public class RegisterTerminalGateAccessRequestValidator : AbstractValidator<RegisterTerminalGateAccessRequest>
{
    public RegisterTerminalGateAccessRequestValidator()
    {
        RuleFor(x => x.YardFacilityId)
            .GreaterThan(0).WithMessage("El ID de patio es obligatorio.");

        RuleFor(x => x.TractorUnitNumber)
            .NotEmpty().WithMessage("El número económico del tractocamión es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.TractorPlates)
            .NotEmpty().WithMessage("Las placas del tractocamión son obligatorias.")
            .MaximumLength(50);

        RuleFor(x => x.DriverName)
            .NotEmpty().WithMessage("El nombre del conductor es obligatorio.")
            .MaximumLength(200);

        RuleFor(x => x.DriverLicense)
            .NotEmpty().WithMessage("La licencia de conducir es obligatoria.")
            .MaximumLength(100);

        RuleFor(x => x.CarrierName)
            .NotEmpty().WithMessage("La línea transportista o razón social es obligatoria.")
            .MaximumLength(200);
    }
}

public class CreateTerminalSpottingMovementRequestValidator : AbstractValidator<CreateTerminalSpottingMovementRequest>
{
    public CreateTerminalSpottingMovementRequestValidator()
    {
        RuleFor(x => x.YardFacilityId)
            .GreaterThan(0).WithMessage("El ID de patio es obligatorio.");

        RuleFor(x => x.UnitOrTrailerIdentifier)
            .NotEmpty().WithMessage("La unidad o remolque sujeto a maniobra es obligatorio.")
            .MaximumLength(100);

        RuleFor(x => x.HostlerOperatorName)
            .NotEmpty().WithMessage("El nombre del operador de patio / hostler es obligatorio.")
            .MaximumLength(200);
    }
}

public class RegisterTerminalOperationExpenseRequestValidator : AbstractValidator<RegisterTerminalOperationExpenseRequest>
{
    public RegisterTerminalOperationExpenseRequestValidator()
    {
        RuleFor(x => x.YardSpottingMovementId)
            .GreaterThan(0).WithMessage("El ID del movimiento de maniobra es obligatorio.");

        RuleFor(x => x.ExpenseType)
            .NotEmpty().WithMessage("El tipo de gasto es obligatorio.")
            .MaximumLength(100);

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("El importe del gasto debe ser mayor a cero.");
    }
}
