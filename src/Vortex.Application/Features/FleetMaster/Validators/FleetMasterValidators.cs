using Vortex.Application.Features.FleetMaster.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.FleetMaster.Validators;

public class CreateUnitValidator : AbstractValidator<CreateUnitRequest>
{
    private static readonly string[] ValidUnitTypes = ["TRACTOCAMION", "REMOLQUE", "DOLLY", "TORTON", "RABON", "UTILITARIO"];
    private static readonly string[] ValidStatuses = ["DISPONIBLE", "EN_RUTA", "TALLER", "BAJA", "REVISION"];

    public CreateUnitValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("La empresa asociada es obligatoria.");

        RuleFor(x => x.EconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es obligatorio.")
            .MaximumLength(50).WithMessage("El número económico no puede exceder 50 caracteres.");

        RuleFor(x => x.Vin)
            .NotEmpty().WithMessage("El número de serie vehicular (VIN) es obligatorio.")
            .Length(11, 17).WithMessage("El VIN debe contener entre 11 y 17 caracteres alfanuméricos.");

        RuleFor(x => x.Plate)
            .NotEmpty().WithMessage("La placa de circulación es obligatoria.")
            .MaximumLength(20).WithMessage("La placa no puede exceder 20 caracteres.");

        RuleFor(x => x.Brand)
            .NotEmpty().WithMessage("La marca de la unidad es obligatoria.")
            .MaximumLength(50).WithMessage("La marca no puede exceder 50 caracteres.");

        RuleFor(x => x.ModelYear)
            .InclusiveBetween(1980, DateTime.UtcNow.Year + 2)
            .WithMessage($"El año modelo debe estar entre 1980 y {DateTime.UtcNow.Year + 2}.");

        RuleFor(x => x.UnitType)
            .Must(t => ValidUnitTypes.Contains(t?.ToUpperInvariant()))
            .WithMessage($"El tipo de unidad debe ser uno de: {string.Join(", ", ValidUnitTypes)}.");

        RuleFor(x => x.Status)
            .Must(s => ValidStatuses.Contains(s?.ToUpperInvariant()))
            .WithMessage($"El estatus debe ser uno de: {string.Join(", ", ValidStatuses)}.");

        RuleFor(x => x.CurrentOdometerKm)
            .GreaterThanOrEqualTo(0m).WithMessage("El odómetro no puede ser negativo.");
    }
}

public class UpdateUnitValidator : AbstractValidator<UpdateUnitRequest>
{
    private static readonly string[] ValidStatuses = ["DISPONIBLE", "EN_RUTA", "TALLER", "BAJA", "REVISION"];

    public UpdateUnitValidator()
    {
        RuleFor(x => x.Plate)
            .NotEmpty().WithMessage("La placa de circulación es obligatoria.")
            .MaximumLength(20).WithMessage("La placa no puede exceder 20 caracteres.");

        RuleFor(x => x.Brand)
            .NotEmpty().WithMessage("La marca de la unidad es obligatoria.")
            .MaximumLength(50).WithMessage("La marca no puede exceder 50 caracteres.");

        RuleFor(x => x.ModelYear)
            .InclusiveBetween(1980, DateTime.UtcNow.Year + 2)
            .WithMessage($"El año modelo debe estar entre 1980 y {DateTime.UtcNow.Year + 2}.");

        RuleFor(x => x.Status)
            .Must(s => ValidStatuses.Contains(s?.ToUpperInvariant()))
            .WithMessage($"El estatus debe ser uno de: {string.Join(", ", ValidStatuses)}.");

        RuleFor(x => x.CurrentOdometerKm)
            .GreaterThanOrEqualTo(0m).WithMessage("El odómetro no puede ser negativo.");
    }
}

public class CreateCompanyValidator : AbstractValidator<CreateCompanyRequest>
{
    public CreateCompanyValidator()
    {
        RuleFor(x => x.BusinessName)
            .NotEmpty().WithMessage("La razón social oficial es obligatoria.")
            .MaximumLength(250).WithMessage("La razón social no puede exceder 250 caracteres.");

        RuleFor(x => x.TradeName)
            .NotEmpty().WithMessage("El nombre comercial es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre comercial no puede exceder 150 caracteres.");

        RuleFor(x => x.Rfc)
            .NotEmpty().WithMessage("El RFC es obligatorio.")
            .Matches(@"^[A-ZÑ&]{3,4}\d{6}[A-Z0-9]{3}$")
            .WithMessage("El formato del RFC no es válido según los lineamientos del SAT (12 o 13 caracteres alfanuméricos).");

        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("El código de empresa es obligatorio.")
            .MaximumLength(20).WithMessage("El código de empresa no puede exceder 20 caracteres.");

        RuleFor(x => x.TaxRegime)
            .NotEmpty().WithMessage("El régimen fiscal SAT es obligatorio.");

        RuleFor(x => x.PrimaryContactEmail)
            .EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.PrimaryContactEmail))
            .WithMessage("El correo electrónico de contacto debe ser una dirección válida.");
    }
}

public class UpdateCompanyValidator : AbstractValidator<UpdateCompanyRequest>
{
    public UpdateCompanyValidator()
    {
        RuleFor(x => x.BusinessName)
            .NotEmpty().WithMessage("La razón social es obligatoria.")
            .MaximumLength(250).WithMessage("La razón social no puede exceder 250 caracteres.");

        RuleFor(x => x.TradeName)
            .NotEmpty().WithMessage("El nombre comercial es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre comercial no puede exceder 150 caracteres.");

        RuleFor(x => x.PrimaryContactEmail)
            .EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.PrimaryContactEmail))
            .WithMessage("El correo electrónico de contacto debe ser una dirección válida.");
    }
}
