using System;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class SaveLegacyPaymentTypeRequestValidator : AbstractValidator<SaveLegacyPaymentTypeRequest>
{
    public SaveLegacyPaymentTypeRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Clave)
            .NotEmpty().WithMessage("La clave del tipo de pago es requerida.")
            .MaximumLength(30).WithMessage("La clave no puede superar 30 caracteres.");
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del tipo de pago es requerido.")
            .MaximumLength(50).WithMessage("El nombre no puede superar 50 caracteres.");
        RuleFor(x => x.NombreCorto)
            .MaximumLength(10).WithMessage("El nombre corto no puede superar 10 caracteres.")
            .When(x => !string.IsNullOrWhiteSpace(x.NombreCorto));
        RuleFor(x => x.CodigoSat)
            .MaximumLength(20).WithMessage("El código SAT no puede superar 20 caracteres.")
            .When(x => !string.IsNullOrWhiteSpace(x.CodigoSat));
    }
}

public class SaveVendorEvidenceTypeLegacyRequestValidator : AbstractValidator<SaveVendorEvidenceTypeLegacyRequest>
{
    public SaveVendorEvidenceTypeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("Ingresar el Nombre.")
            .MaximumLength(50).WithMessage("El Nombre no puede superar 50 caracteres.");
        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("Ingresar la Descripción.")
            .MaximumLength(250).WithMessage("La Descripción no puede superar 250 caracteres.");
        RuleFor(x => x.AllowedExtensions)
            .MaximumLength(100).WithMessage("Las extensiones permitidas no pueden superar 100 caracteres.")
            .When(x => !string.IsNullOrWhiteSpace(x.AllowedExtensions));
    }
}

public class SavePayrollWeekTypeLegacyRequestValidator : AbstractValidator<SavePayrollWeekTypeLegacyRequest>
{
    public SavePayrollWeekTypeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El campo Nombre es requerido.")
            .MaximumLength(100).WithMessage("El Nombre no puede superar 100 caracteres.");
        RuleFor(x => x.Descripcion)
            .MaximumLength(500).WithMessage("La Descripción no puede superar 500 caracteres.")
            .When(x => !string.IsNullOrWhiteSpace(x.Descripcion));
    }
}

public class SaveServiceTypeCatalogLegacyRequestValidator : AbstractValidator<SaveServiceTypeCatalogLegacyRequest>
{
    public SaveServiceTypeCatalogLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Codigo)
            .NotEmpty().WithMessage("Ingresar el Código.")
            .MaximumLength(20).WithMessage("El Código no puede superar 20 caracteres.");
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("Ingresar el Nombre.")
            .MaximumLength(50).WithMessage("El Nombre no puede superar 50 caracteres.");
        RuleFor(x => x.Corredor)
            .MaximumLength(20).WithMessage("El Corredor no puede superar 20 caracteres.")
            .When(x => !string.IsNullOrWhiteSpace(x.Corredor));
    }
}

public class SaveSoilTypeLegacyRequestValidator : AbstractValidator<SaveSoilTypeLegacyRequest>
{
    public SaveSoilTypeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("Ingresar un Nombre!.")
            .MaximumLength(50).WithMessage("El Nombre no puede superar 50 caracteres.");
        RuleFor(x => x.Codigo)
            .MaximumLength(30).WithMessage("El Código no puede superar 30 caracteres.")
            .When(x => !string.IsNullOrWhiteSpace(x.Codigo));
        RuleFor(x => x.FactorResistencia)
            .GreaterThan(0m).WithMessage("El factor de resistencia debe ser mayor a 0.");
        RuleFor(x => x.FactorDesgasteLlanta)
            .GreaterThan(0m).WithMessage("El factor de desgaste de llanta debe ser mayor a 0.");
    }
}

public class SaveVehicleTypeCatalogLegacyRequestValidator : AbstractValidator<SaveVehicleTypeCatalogLegacyRequest>
{
    private static readonly string[] AllowedSubTypes = [string.Empty, "CON MOTOR", "SIN MOTOR"];

    public SaveVehicleTypeCatalogLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Codigo)
            .NotEmpty().WithMessage("Ingresar el Código.")
            .MaximumLength(20).WithMessage("El Código no puede superar 20 caracteres.");
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("Ingresar el Nombre.")
            .MaximumLength(50).WithMessage("El Nombre no puede superar 50 caracteres.");
        RuleFor(x => x.SubTipo)
            .Must(v => Array.IndexOf(AllowedSubTypes, (v ?? string.Empty).Trim().ToUpperInvariant()) >= 0)
            .WithMessage("El SubTipo debe ser CON MOTOR, SIN MOTOR o vacío.");
    }
}
