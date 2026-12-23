using FluentValidation;

namespace Vortex.Application.Features.PhysicalInspection;

public class CreatePhysicalInspectionFormatCommandValidator : AbstractValidator<CreatePhysicalInspectionFormatCommand>
{
    public CreatePhysicalInspectionFormatCommandValidator()
    {
        RuleFor(x => x.FormatCode)
            .NotEmpty().WithMessage("El código de formato de inspección es obligatorio.")
            .MaximumLength(50).WithMessage("El código no debe superar 50 caracteres.");

        RuleFor(x => x.FormatName)
            .NotEmpty().WithMessage("El nombre del formato es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no debe superar 150 caracteres.");

        RuleFor(x => x.TotalChecklistPoints)
            .GreaterThan(0).WithMessage("El total de puntos de checklist debe ser mayor a 0.");
    }
}

public class CreatePhysicalMechanicalInspectionCommandValidator : AbstractValidator<CreatePhysicalMechanicalInspectionCommand>
{
    public CreatePhysicalMechanicalInspectionCommandValidator()
    {
        RuleFor(x => x.InspectionFormatId)
            .GreaterThan(0).WithMessage("El formato de inspección seleccionado es inválido.");

        RuleFor(x => x.UnitId)
            .GreaterThan(0).WithMessage("Debe especificar una unidad vehicular válida.");

        RuleFor(x => x.UnitEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");

        RuleFor(x => x.InspectorUserId)
            .GreaterThan(0).WithMessage("Debe asignarse un inspector pericial autorizado.");

        RuleFor(x => x.InspectorName)
            .NotEmpty().WithMessage("El nombre del inspector es obligatorio.");

        RuleFor(x => x.OdometerKm)
            .GreaterThanOrEqualTo(0).WithMessage("El odómetro no puede ser negativo.");
    }
}

public class CreatePhysicalInspectionChecklistItemCommandValidator : AbstractValidator<CreatePhysicalInspectionChecklistItemCommand>
{
    public CreatePhysicalInspectionChecklistItemCommandValidator()
    {
        RuleFor(x => x.ItemNumber)
            .GreaterThan(0).WithMessage("El número de punto a inspeccionar debe ser mayor a 0.");

        RuleFor(x => x.ItemName)
            .NotEmpty().WithMessage("El nombre del componente o punto es obligatorio.")
            .MaximumLength(150);
    }
}

public class CreatePreTripInspectionRecordCommandValidator : AbstractValidator<CreatePreTripInspectionRecordCommand>
{
    public CreatePreTripInspectionRecordCommandValidator()
    {
        RuleFor(x => x.UnitId)
            .GreaterThan(0).WithMessage("Debe especificar la unidad motriz.");

        RuleFor(x => x.UnitEconomicNumber)
            .NotEmpty().WithMessage("El número económico es requerido.");

        RuleFor(x => x.OperatorId)
            .GreaterThan(0).WithMessage("Debe seleccionar un operador responsable.");

        RuleFor(x => x.OperatorName)
            .NotEmpty().WithMessage("El nombre del operador es requerido.");

        RuleFor(x => x.OdometerKm)
            .GreaterThanOrEqualTo(0).WithMessage("El kilometraje no puede ser negativo.");
    }
}

public class CreatePreTripInspectionItemCommandValidator : AbstractValidator<CreatePreTripInspectionItemCommand>
{
    public CreatePreTripInspectionItemCommandValidator()
    {
        RuleFor(x => x.ActivitySequence)
            .GreaterThan(0).WithMessage("La secuencia de actividad debe ser mayor a 0.");

        RuleFor(x => x.ActivityName)
            .NotEmpty().WithMessage("El nombre de la actividad o punto de verificación es obligatorio.");
    }
}

public class CreateInspectionDamageEvidenceCommandValidator : AbstractValidator<CreateInspectionDamageEvidenceCommand>
{
    public CreateInspectionDamageEvidenceCommandValidator()
    {
        RuleFor(x => x.ComponentReference)
            .NotEmpty().WithMessage("La referencia del componente inspeccionado es obligatoria.");

        RuleFor(x => x.PhotoEvidenceUrl)
            .NotEmpty().WithMessage("La URL o ruta de la evidencia fotográfica es obligatoria.");
    }
}

public class VerifyTirePressureCommandValidator : AbstractValidator<VerifyTirePressureCommand>
{
    public VerifyTirePressureCommandValidator()
    {
        RuleFor(x => x.UnitId)
            .GreaterThan(0).WithMessage("Debe especificar la unidad.");

        RuleFor(x => x.TirePosition)
            .GreaterThan(0).WithMessage("La posición del neumático debe ser mayor a cero.");

        RuleFor(x => x.MeasuredPsi)
            .GreaterThan(0).WithMessage("La presión medida debe ser superior a 0 PSI.");

        RuleFor(x => x.StandardPsi)
            .GreaterThan(0).WithMessage("La presión nominal estándar debe ser superior a 0 PSI.");
    }
}
