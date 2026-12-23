using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class SaveCargoTypeLegacyRequestValidator : AbstractValidator<SaveCargoTypeLegacyRequest>
{
    public SaveCargoTypeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El campo nombre es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede superar 150 caracteres.");
        RuleFor(x => x.Code)
            .MaximumLength(40)
            .When(x => !string.IsNullOrWhiteSpace(x.Code));
    }
}

public class SaveTripClosureTypeLegacyRequestValidator : AbstractValidator<SaveTripClosureTypeLegacyRequest>
{
    public SaveTripClosureTypeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("Favor de capturar el Nombre.")
            .MaximumLength(150).WithMessage("El nombre no puede superar 150 caracteres.");
        RuleFor(x => x.Code)
            .MaximumLength(50)
            .When(x => !string.IsNullOrWhiteSpace(x.Code));
        RuleFor(x => x.Description)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.Description));
    }
}

public class SaveComputerEquipmentTypeLegacyRequestValidator : AbstractValidator<SaveComputerEquipmentTypeLegacyRequest>
{
    public SaveComputerEquipmentTypeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("Debes escribir una descripción para poder guardar.")
            .MaximumLength(200).WithMessage("La descripción no puede superar 200 caracteres.");
        RuleFor(x => x.Code)
            .MaximumLength(50)
            .When(x => !string.IsNullOrWhiteSpace(x.Code));
    }
}

public class SaveTrafficIncidentTypeLegacyRequestValidator : AbstractValidator<SaveTrafficIncidentTypeLegacyRequest>
{
    public SaveTrafficIncidentTypeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede superar 150 caracteres.");
        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("Ingresar una Descripción.")
            .MaximumLength(500).WithMessage("La descripción no puede superar 500 caracteres.");
        RuleFor(x => x.TypeCode)
            .MaximumLength(50)
            .When(x => !string.IsNullOrWhiteSpace(x.TypeCode));
    }
}

public class SaveOperationsIncidentTypeLegacyRequestValidator : AbstractValidator<SaveOperationsIncidentTypeLegacyRequest>
{
    public SaveOperationsIncidentTypeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Codigo)
            .NotEmpty().WithMessage("Código De La Incidencia es requerido.")
            .MaximumLength(50).WithMessage("El código no puede superar 50 caracteres.");
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("Nombre es requerido.")
            .MaximumLength(150).WithMessage("El nombre no puede superar 150 caracteres.");
        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("Descripción es requerida.")
            .MaximumLength(400).WithMessage("La descripción no puede superar 400 caracteres.");
    }
}

public class SaveTireUsageTypeLegacyRequestValidator : AbstractValidator<SaveTireUsageTypeLegacyRequest>
{
    public SaveTireUsageTypeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del tipo de uso es requerido.")
            .MaximumLength(100).WithMessage("El nombre no puede superar 100 caracteres.");
        RuleFor(x => x.Description)
            .MaximumLength(200)
            .When(x => !string.IsNullOrWhiteSpace(x.Description));
    }
}
