using System;
using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators;

public class CreateKpiTargetValidator : AbstractValidator<CreateKpiTargetRequest>
{
    public CreateKpiTargetValidator()
    {
        RuleFor(x => x.KpiCode)
            .NotEmpty().WithMessage("El código del KPI es obligatorio.")
            .MaximumLength(50).WithMessage("El código no puede exceder 50 caracteres.");

        RuleFor(x => x.KpiName)
            .NotEmpty().WithMessage("El nombre del KPI es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres.");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("La categoría del KPI es requerida.")
            .Must(c => c == "OPERACIONAL" || c == "FINANCIERO" || c == "FLOTA" || c == "SEGURIDAD" || c == "FISCAL")
            .WithMessage("Categoría no válida. Debe ser OPERACIONAL, FINANCIERO, FLOTA, SEGURIDAD o FISCAL.");

        RuleFor(x => x.FiscalYear)
            .InclusiveBetween(2020, 2040).WithMessage("El ejercicio fiscal debe estar entre 2020 y 2040.");

        RuleFor(x => x.FiscalMonth)
            .InclusiveBetween(0, 12).WithMessage("El mes fiscal debe estar entre 0 (anual) y 12.");

        RuleFor(x => x.TargetValue)
            .GreaterThanOrEqualTo(0).WithMessage("El valor meta debe ser mayor o igual a cero.");

        RuleFor(x => x.UnitOfMeasure)
            .NotEmpty().WithMessage("La unidad de medida es requerida.");
    }
}

public class ResolveControlTowerAlertValidator : AbstractValidator<ResolveControlTowerAlertRequest>
{
    public ResolveControlTowerAlertValidator()
    {
        RuleFor(x => x.AlertId)
            .GreaterThan(0).WithMessage("El identificador de alerta debe ser válido.");

        RuleFor(x => x.ActionTaken)
            .NotEmpty().WithMessage("La acción tomada es obligatoria.")
            .MaximumLength(500).WithMessage("La acción no puede exceder 500 caracteres.");

        RuleFor(x => x.ResolutionNotes)
            .NotEmpty().WithMessage("Las notas de resolución y dictamen son obligatorias.")
            .MaximumLength(1000).WithMessage("Las notas no pueden exceder 1000 caracteres.");
    }
}
