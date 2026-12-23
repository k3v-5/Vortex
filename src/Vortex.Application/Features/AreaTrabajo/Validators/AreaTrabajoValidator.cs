using Vortex.Application.Features.AreaTrabajo.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.AreaTrabajo.Validators;

public class CreateAreaTrabajoValidator : AbstractValidator<CreateAreaTrabajoRequest>
{
    public CreateAreaTrabajoValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del área de trabajo es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede superar los 150 caracteres.");

        RuleFor(x => x.Orden)
            .GreaterThanOrEqualTo(0).WithMessage("El orden no puede ser negativo.");

        RuleFor(x => x.IdEmpresa)
            .GreaterThan(0).WithMessage("Debe especificarse una empresa válida.");

        RuleFor(x => x.Estatus)
            .NotEmpty().WithMessage("El estatus es requerido.")
            .Must(e => e is "ACTIVO" or "INACTIVO")
            .WithMessage("El estatus solo puede ser ACTIVO o INACTIVO.");
    }
}

public class UpdateAreaTrabajoValidator : AbstractValidator<UpdateAreaTrabajoRequest>
{
    public UpdateAreaTrabajoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El ID del registro a actualizar debe ser mayor a cero.");

        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del área de trabajo es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede superar los 150 caracteres.");

        RuleFor(x => x.Orden)
            .GreaterThanOrEqualTo(0).WithMessage("El orden no puede ser negativo.");

        RuleFor(x => x.IdEmpresa)
            .GreaterThan(0).WithMessage("Debe especificarse una empresa válida.");

        RuleFor(x => x.Estatus)
            .NotEmpty().WithMessage("El estatus es requerido.")
            .Must(e => e is "ACTIVO" or "INACTIVO")
            .WithMessage("El estatus solo puede ser ACTIVO o INACTIVO.");
    }
}
