using FluentValidation;
using Vortex.Application.Features.EquipmentChecklist.DTOs;

namespace Vortex.Application.Features.EquipmentChecklist.Validators;

public class CreateEquipmentChecklistTemplateRequestValidator : AbstractValidator<CreateEquipmentChecklistTemplateRequest>
{
    public CreateEquipmentChecklistTemplateRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código de plantilla es obligatorio.")
            .MaximumLength(50).WithMessage("El código no debe exceder 50 caracteres.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("El título del checklist es obligatorio.")
            .MaximumLength(150).WithMessage("El título no debe exceder 150 caracteres.");

        RuleFor(x => x.EquipmentType)
            .NotEmpty().WithMessage("El tipo de equipo es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.EstimatedDurationMinutes)
            .GreaterThan(0).WithMessage("La duración estimada debe ser mayor a 0 minutos.");
    }
}

public class CreateEquipmentChecklistExecutionRequestValidator : AbstractValidator<CreateEquipmentChecklistExecutionRequest>
{
    public CreateEquipmentChecklistExecutionRequestValidator()
    {
        RuleFor(x => x.TemplateId)
            .GreaterThan(0).WithMessage("El ID de plantilla debe ser válido.");

        RuleFor(x => x.EquipmentEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad o equipo es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.InspectorName)
            .NotEmpty().WithMessage("El nombre del inspector es obligatorio.")
            .MaximumLength(100);

        RuleFor(x => x.ScorePercentage)
            .InclusiveBetween(0m, 100m).WithMessage("El puntaje debe estar comprendido entre 0 y 100%.");
    }
}

public class CreateEquipmentActionPlanRequestValidator : AbstractValidator<CreateEquipmentActionPlanRequest>
{
    public CreateEquipmentActionPlanRequestValidator()
    {
        RuleFor(x => x.ExecutionId)
            .GreaterThan(0).WithMessage("El ID de ejecución de checklist es obligatorio.");

        RuleFor(x => x.EquipmentEconomicNumber)
            .NotEmpty().WithMessage("El número económico del equipo es obligatorio.");

        RuleFor(x => x.Severity)
            .NotEmpty().WithMessage("La severidad es obligatoria.");

        RuleFor(x => x.RootCause)
            .NotEmpty().WithMessage("La causa raíz es obligatoria.")
            .MaximumLength(250);

        RuleFor(x => x.CorrectiveAction)
            .NotEmpty().WithMessage("La acción correctiva es obligatoria.")
            .MaximumLength(1000);

        RuleFor(x => x.AssignedToTechnician)
            .NotEmpty().WithMessage("El técnico responsable es obligatorio.");
    }
}

public class CreateWorkshopTaskMasterRequestValidator : AbstractValidator<CreateWorkshopTaskMasterRequest>
{
    public CreateWorkshopTaskMasterRequestValidator()
    {
        RuleFor(x => x.TaskCode)
            .NotEmpty().WithMessage("El código de tarea es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la tarea es obligatorio.")
            .MaximumLength(200);

        RuleFor(x => x.StandardHours)
            .GreaterThan(0m).WithMessage("Las horas estándar deben ser mayores a 0.");
    }
}

public class CreateWorkshopToolItemRequestValidator : AbstractValidator<CreateWorkshopToolItemRequest>
{
    public CreateWorkshopToolItemRequestValidator()
    {
        RuleFor(x => x.ToolCode)
            .NotEmpty().WithMessage("El código de herramienta es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la herramienta es obligatorio.")
            .MaximumLength(150);

        RuleFor(x => x.ToolType)
            .NotEmpty().WithMessage("El tipo de herramienta es obligatorio.");
    }
}

public class CreateYardContainerInventoryRequestValidator : AbstractValidator<CreateYardContainerInventoryRequest>
{
    public CreateYardContainerInventoryRequestValidator()
    {
        RuleFor(x => x.ContainerNumber)
            .NotEmpty().WithMessage("La matrícula del contenedor es obligatoria.")
            .MaximumLength(20);

        RuleFor(x => x.ContainerType)
            .NotEmpty().WithMessage("El tipo de contenedor es obligatorio.");
    }
}

public class CreateServiceRequestTicketRequestValidator : AbstractValidator<CreateServiceRequestTicketRequest>
{
    public CreateServiceRequestTicketRequestValidator()
    {
        RuleFor(x => x.EquipmentEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");

        RuleFor(x => x.ServiceCategory)
            .NotEmpty().WithMessage("La categoría de falla es obligatoria.");

        RuleFor(x => x.FailureDescription)
            .NotEmpty().WithMessage("La descripción de la falla es obligatoria.");

        RuleFor(x => x.ReportedBy)
            .NotEmpty().WithMessage("El nombre de quien reporta es obligatorio.");
    }
}

public class CreateAssemblyPreparationBundleRequestValidator : AbstractValidator<CreateAssemblyPreparationBundleRequest>
{
    public CreateAssemblyPreparationBundleRequestValidator()
    {
        RuleFor(x => x.BundleCode)
            .NotEmpty().WithMessage("El código del armado es obligatorio.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del componente es obligatorio.");

        RuleFor(x => x.PiecesCount)
            .GreaterThan(0).WithMessage("El número de piezas debe ser mayor a 0.");
    }
}

public class SaveLegacyTaskClassificationRequestValidator : AbstractValidator<SaveLegacyTaskClassificationRequest>
{
    public SaveLegacyTaskClassificationRequestValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("Nombre es requerido.")
            .MaximumLength(150);
    }
}

public class SaveLegacyPreventativeClassificationRequestValidator : AbstractValidator<SaveLegacyPreventativeClassificationRequest>
{
    public SaveLegacyPreventativeClassificationRequestValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("Nombre es requerido.")
            .MaximumLength(150);
    }
}
