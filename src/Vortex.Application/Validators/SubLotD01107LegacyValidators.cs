using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class SaveReturnTypeCatalogLegacyRequestValidator : AbstractValidator<SaveReturnTypeCatalogLegacyRequest>
{
    public SaveReturnTypeCatalogLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("Favor de capturar el Nombre.")
            .MaximumLength(200).WithMessage("El Nombre no puede superar 200 caracteres.");
        RuleFor(x => x.Code)
            .MaximumLength(30)
            .When(x => !string.IsNullOrWhiteSpace(x.Code));
    }
}

public class SaveCompanyGroupTypeLegacyRequestValidator : AbstractValidator<SaveCompanyGroupTypeLegacyRequest>
{
    public SaveCompanyGroupTypeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El campo Nombre es requerido.")
            .MaximumLength(120).WithMessage("El Nombre no puede superar 120 caracteres.");
        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("El campo Descripcion es requerido.")
            .MaximumLength(300).WithMessage("La Descripcion no puede superar 300 caracteres.");
    }
}

public class SavePayrollIncidentTypeLegacyRequestValidator : AbstractValidator<SavePayrollIncidentTypeLegacyRequest>
{
    public SavePayrollIncidentTypeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("Favor de capturar el Nombre.")
            .MaximumLength(100).WithMessage("El Nombre no puede superar 100 caracteres.");
        RuleFor(x => x.Code)
            .MaximumLength(20)
            .When(x => !string.IsNullOrWhiteSpace(x.Code));
    }
}

public class SaveClientIncidentTypeLegacyRequestValidator : AbstractValidator<SaveClientIncidentTypeLegacyRequest>
{
    public SaveClientIncidentTypeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("La descripción es obligatoria.")
            .MaximumLength(150).WithMessage("La descripción no puede superar 150 caracteres.");
        RuleFor(x => x.Code)
            .MaximumLength(20)
            .When(x => !string.IsNullOrWhiteSpace(x.Code));
    }
}

public class SaveTireTypeCatalogLegacyRequestValidator : AbstractValidator<SaveTireTypeCatalogLegacyRequest>
{
    public SaveTireTypeCatalogLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Marca)
            .NotEmpty().WithMessage("La marca es obligatoria.")
            .MaximumLength(60).WithMessage("La marca no puede superar 60 caracteres.");
        RuleFor(x => x.Modelo)
            .NotEmpty().WithMessage("El modelo es obligatorio.")
            .MaximumLength(60).WithMessage("El modelo no puede superar 60 caracteres.");
        RuleFor(x => x.Medida)
            .NotEmpty().WithMessage("La medida es obligatoria.")
            .MaximumLength(60).WithMessage("La medida no puede superar 60 caracteres.");
        RuleFor(x => x.ProfundidadInicial)
            .InclusiveBetween(0, 32)
            .WithMessage("La profundidad inicial debe estar entre 0 y 32 (32avos).");
        RuleFor(x => x.VidaUtilEstimadaKm)
            .GreaterThanOrEqualTo(0m)
            .WithMessage("La vida útil estimada en KM debe ser mayor o igual a 0.");
        RuleFor(x => x.CargaMax)
            .GreaterThanOrEqualTo(0)
            .When(x => x.CargaMax.HasValue)
            .WithMessage("La carga máxima debe ser mayor o igual a 0.");
    }
}

public class SaveTripMovementTypeLegacyRequestValidator : AbstractValidator<SaveTripMovementTypeLegacyRequest>
{
    public SaveTripMovementTypeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del tipo de movimiento es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede superar 150 caracteres.");
        RuleFor(x => x.PagoOperador)
            .GreaterThanOrEqualTo(0m)
            .WithMessage("El pago al operador debe ser mayor o igual a 0.");
        RuleFor(x => x.MovementCode)
            .MaximumLength(50)
            .When(x => !string.IsNullOrWhiteSpace(x.MovementCode));
    }
}
