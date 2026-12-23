using FluentValidation;
using Vortex.Application.Features.SystemCutover.DTOs;

namespace Vortex.Application.Features.SystemCutover.Validators;

public class ExecuteCutoverValidator : AbstractValidator<ExecuteCutoverRequest>
{
    public ExecuteCutoverValidator()
    {
        RuleFor(x => x.ExecutedBy)
            .NotEmpty().WithMessage("El usuario que autoriza el corte definitivo es obligatorio.")
            .MaximumLength(100).WithMessage("El identificador del usuario no puede superar 100 caracteres.");

        RuleFor(x => x.Notes)
            .NotEmpty().WithMessage("Es obligatorio registrar las notas y justificación del corte de producción.")
            .MinimumLength(10).WithMessage("La justificación debe contener al menos 10 caracteres.");

        RuleFor(x => x.ConfirmDecommissioning)
            .Equal(true).WithMessage("Debe confirmar expresamente el decomiso del monolito IIS legacy.");
    }
}

public class RollbackCutoverValidator : AbstractValidator<RollbackCutoverRequest>
{
    public RollbackCutoverValidator()
    {
        RuleFor(x => x.ExecutedBy)
            .NotEmpty().WithMessage("El usuario que ejecuta el rollback es obligatorio.");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("El motivo del rollback es obligatorio.")
            .MinimumLength(10).WithMessage("El motivo del rollback debe detallar la anomalía observada.");
    }
}
