using Vortex.Application.Features.FleetTeams.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.FleetTeams.Validators;

public class CreateOrUpdateFleetTeamCrewRequestValidator : AbstractValidator<CreateOrUpdateFleetTeamCrewRequest>
{
    public CreateOrUpdateFleetTeamCrewRequestValidator()
    {
        RuleFor(x => x.TeamCode)
            .NotEmpty().WithMessage("El código de la tripulación Team es obligatorio.")
            .MaximumLength(50).WithMessage("El código de la tripulación no debe exceder 50 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre o descripción de la tripulación es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre de la tripulación no debe exceder 150 caracteres.");

        RuleFor(x => x.TractorUnitEconomicNumber)
            .NotEmpty().WithMessage("El número económico del tractocamión es obligatorio.");

        RuleFor(x => x.PrimaryOperatorName)
            .NotEmpty().WithMessage("El nombre del operador titular (Driver 1) es obligatorio.");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("El estatus operativo es obligatorio.");
    }
}

public class CreateOrUpdateUnitStatusRequestValidator : AbstractValidator<CreateOrUpdateUnitStatusRequest>
{
    public CreateOrUpdateUnitStatusRequestValidator()
    {
        RuleFor(x => x.StatusCode)
            .NotEmpty().WithMessage("El código de estatus es obligatorio.")
            .MaximumLength(50).WithMessage("El código de estatus no debe exceder 50 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Debes escribir una descripción para poder guardar")
            .MaximumLength(100).WithMessage("El nombre no debe exceder 100 caracteres.");
    }
}

public class RecordUnitStatusTransitionRequestValidator : AbstractValidator<RecordUnitStatusTransitionRequest>
{
    public RecordUnitStatusTransitionRequestValidator()
    {
        RuleFor(x => x.UnitEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");

        RuleFor(x => x.NewStatus)
            .NotEmpty().WithMessage("El nuevo estatus operativo es obligatorio.");
    }
}

public class CreateOrUpdateUnitGroupRequestValidator : AbstractValidator<CreateOrUpdateUnitGroupRequest>
{
    public CreateOrUpdateUnitGroupRequestValidator()
    {
        RuleFor(x => x.GroupCode)
            .NotEmpty().WithMessage("El código de grupo es obligatorio.")
            .MaximumLength(50).WithMessage("El código no debe exceder 50 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del grupo de unidades es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no debe exceder 150 caracteres.");
    }
}

public class CreateOrUpdateUnitCategoryRequestValidator : AbstractValidator<CreateOrUpdateUnitCategoryRequest>
{
    public CreateOrUpdateUnitCategoryRequestValidator()
    {
        RuleFor(x => x.CategoryCode)
            .NotEmpty().WithMessage("El código de categoría es obligatorio.")
            .MaximumLength(50).WithMessage("El código no debe exceder 50 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la categoría es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no debe exceder 150 caracteres.");

        RuleFor(x => x.MaxGrossWeightTon)
            .GreaterThanOrEqualTo(0).WithMessage("El peso bruto máximo no puede ser negativo.");
    }
}

public class CreateOrUpdateForeignUnitRequestValidator : AbstractValidator<CreateOrUpdateForeignUnitRequest>
{
    public CreateOrUpdateForeignUnitRequestValidator()
    {
        RuleFor(x => x.UnitEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad extranjera es obligatorio.")
            .MaximumLength(50).WithMessage("El número económico no debe exceder 50 caracteres.");

        RuleFor(x => x.Vin)
            .NotEmpty().WithMessage("El VIN / número de serie de la unidad transfer es obligatorio.")
            .MaximumLength(50).WithMessage("El VIN no debe exceder 50 caracteres.");
    }
}

public class RegisterShiftLogRequestValidator : AbstractValidator<RegisterShiftLogRequest>
{
    public RegisterShiftLogRequestValidator()
    {
        RuleFor(x => x.TeamId)
            .GreaterThan(0).WithMessage("El ID de la tripulación Team es obligatorio.");

        RuleFor(x => x.ActiveOperatorName)
            .NotEmpty().WithMessage("El nombre del operador en turno de conducción es obligatorio.");

        RuleFor(x => x.DrivingHours)
            .GreaterThanOrEqualTo(0).WithMessage("Las horas de conducción no pueden ser negativas.");

        RuleFor(x => x.OdometerStart)
            .GreaterThanOrEqualTo(0).WithMessage("El odómetro inicial no puede ser negativo.");
    }
}

public class ModifyAssignedUnitOrOperatorRequestValidator : AbstractValidator<ModifyAssignedUnitOrOperatorRequest>
{
    public ModifyAssignedUnitOrOperatorRequestValidator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("El motivo o justificación de reasignación es obligatorio.")
            .MinimumLength(3).WithMessage("El motivo debe tener al menos 3 caracteres.");
    }
}
