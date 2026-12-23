using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class SaveUnitAccessoryAssignmentRequestValidator : AbstractValidator<SaveUnitAccessoryAssignmentRequest>
{
    public SaveUnitAccessoryAssignmentRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es requerida.");
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("Favor de seleccionar la unidad.");
        RuleFor(x => x.LoanExitType)
            .NotEmpty().WithMessage("Por favor elija un Tipo Salida Prestamo");
        RuleFor(x => x)
            .Must(x =>
                !(x.Flatbed1Id.GetValueOrDefault() > 0 && x.Flatbed2Id.GetValueOrDefault() > 0 && x.Flatbed1Id == x.Flatbed2Id)
                && x.Flatbed1Id.GetValueOrDefault() != x.UnitId
                && x.Flatbed2Id.GetValueOrDefault() != x.UnitId)
            .WithMessage("Plana 1 y 2 no pueden ser iguales");
    }
}

public class ProcessUnitAccessoryStageRequestValidator : AbstractValidator<ProcessUnitAccessoryStageRequest>
{
    private static readonly string[] ValidStages =
        ["GuardaPrimerAsignacion", "GuardaRevision", "DevolucionMercancia"];

    public ProcessUnitAccessoryStageRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es requerida.");
        RuleFor(x => x.HeaderId).GreaterThan(0).WithMessage("El folio de accesorios es requerido.");
        RuleFor(x => x.ProcessType)
            .NotEmpty()
            .Must(p => ValidStages.Contains(p))
            .WithMessage("Tipo de proceso de accesorios no válido.");
        RuleFor(x => x.Items)
            .NotNull()
            .Must(i => i.Count > 0)
            .WithMessage("No se detecto ninguna cantidad colocada en los productos.");
    }
}

public class SaveLegacyMeasurementUnitRequestValidator : AbstractValidator<SaveLegacyMeasurementUnitRequest>
{
    public SaveLegacyMeasurementUnitRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es requerida.");
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código de unidad de medida es requerido.")
            .MaximumLength(50);
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripción de unidad de medida es requerida.")
            .MaximumLength(250);
    }
}

public class SaveForeignUnitLegacyRequestValidator : AbstractValidator<SaveForeignUnitLegacyRequest>
{
    public SaveForeignUnitLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es requerida.");
        RuleFor(x => x.EconomicNumber)
            .NotEmpty().WithMessage("Favor de llenar todos los campos requeridos");
        RuleFor(x => x.VehicleType)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "0")
            .WithMessage("Favor de llenar todos los campos requeridos");
        RuleFor(x => x.SctConfiguration)
            .Must(s => !string.IsNullOrWhiteSpace(s) && s.Trim() != "0")
            .WithMessage("Favor de llenar todos los campos requeridos");
        RuleFor(x => x.HourMeter)
            .GreaterThanOrEqualTo(0m).WithMessage("El horómetro no puede ser negativo.");
    }
}

public class SaveUnitExternalGpsLinkRequestValidator : AbstractValidator<SaveUnitExternalGpsLinkRequest>
{
    public SaveUnitExternalGpsLinkRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es requerida.");
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("Favor de seleccionar la unidad.");
        RuleFor(x => x.ExternalCopilotGpsId)
            .NotEmpty().WithMessage("El campo ID GPS Externo no puede estar vacío.")
            .MaximumLength(50);
    }
}
