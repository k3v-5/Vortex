using FluentValidation;
using Vortex.Application.Features.YardDockGateControl.Dtos;

namespace Vortex.Application.Features.YardDockGateControl.Validators;

public class CreateYardLocationPayloadValidator : AbstractValidator<CreateYardLocationPayload>
{
    public CreateYardLocationPayloadValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código del patio es obligatorio.")
            .MaximumLength(50).WithMessage("El código no puede exceder 50 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la terminal o patio es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");

        RuleFor(x => x.TotalCapacity)
            .GreaterThan(0).WithMessage("La capacidad total de cajones/bahías debe ser mayor a cero.");
    }
}

public class ConfigureDockBayPayloadValidator : AbstractValidator<ConfigureDockBayPayload>
{
    public ConfigureDockBayPayloadValidator()
    {
        RuleFor(x => x.YardLocationId)
            .GreaterThan(0).WithMessage("El identificador del patio es obligatorio.");

        RuleFor(x => x.BayNumber)
            .NotEmpty().WithMessage("El número o identificador del andén/rampa es obligatorio.")
            .MaximumLength(50).WithMessage("El número de andén no puede exceder 50 caracteres.");
    }
}

public class RegisterGateAccessPayloadValidator : AbstractValidator<RegisterGateAccessPayload>
{
    public RegisterGateAccessPayloadValidator()
    {
        RuleFor(x => x.YardLocationId)
            .GreaterThan(0).WithMessage("El patio de acceso es obligatorio.");

        RuleFor(x => x.UnitEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.")
            .MaximumLength(50).WithMessage("El número económico no puede exceder 50 caracteres.");

        RuleFor(x => x.OperatorName)
            .NotEmpty().WithMessage("El nombre del operador es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre del operador no puede exceder 150 caracteres.");

        RuleFor(x => x.GuardName)
            .NotEmpty().WithMessage("El nombre del vigilante en caseta es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre del vigilante no puede exceder 150 caracteres.");

        RuleFor(x => x.FuelLevelPercentage)
            .InclusiveBetween(0, 100).WithMessage("El nivel de combustible debe situarse entre 0% y 100%.");

        RuleFor(x => x.OdometerKm)
            .GreaterThanOrEqualTo(0).WithMessage("El odómetro no puede ser negativo.");
    }
}

public class RegisterSecuritySealInspectionPayloadValidator : AbstractValidator<RegisterSecuritySealInspectionPayload>
{
    public RegisterSecuritySealInspectionPayloadValidator()
    {
        RuleFor(x => x.GateAccessLogId)
            .GreaterThan(0).WithMessage("El registro de caseta asociado es obligatorio.");

        RuleFor(x => x.TrailerNumber)
            .NotEmpty().WithMessage("El número de remolque es obligatorio.");

        RuleFor(x => x.SealNumber1)
            .NotEmpty().WithMessage("El folio del Sello Fiscal 1 es obligatorio.");

        RuleFor(x => x.InspectorName)
            .NotEmpty().WithMessage("El nombre del inspector en caseta/rampa es obligatorio.");
    }
}

public class CreateYardManeuverPayloadValidator : AbstractValidator<CreateYardManeuverPayload>
{
    public CreateYardManeuverPayloadValidator()
    {
        RuleFor(x => x.YardLocationId)
            .GreaterThan(0).WithMessage("El patio de maniobra es obligatorio.");

        RuleFor(x => x.UnitEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");

        RuleFor(x => x.ManeuverType)
            .NotEmpty().WithMessage("El tipo de maniobra es obligatorio.");

        RuleFor(x => x.CostAmount)
            .GreaterThanOrEqualTo(0).WithMessage("El costo de maniobra no puede ser negativo.");
    }
}

public class RecordDockDemurragePayloadValidator : AbstractValidator<RecordDockDemurragePayload>
{
    public RecordDockDemurragePayloadValidator()
    {
        RuleFor(x => x.YardDockBayId)
            .GreaterThan(0).WithMessage("El andén/muelle es obligatorio.");

        RuleFor(x => x.UnitEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");

        RuleFor(x => x.AllowedFreeMinutes)
            .GreaterThanOrEqualTo(0).WithMessage("Los minutos libres de estadía no pueden ser negativos.");
    }
}

public class RegisterEquipmentToolInspectionPayloadValidator : AbstractValidator<RegisterEquipmentToolInspectionPayload>
{
    public RegisterEquipmentToolInspectionPayloadValidator()
    {
        RuleFor(x => x.UnitEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");

        RuleFor(x => x.OperatorName)
            .NotEmpty().WithMessage("El nombre del operador es obligatorio.");
    }
}
