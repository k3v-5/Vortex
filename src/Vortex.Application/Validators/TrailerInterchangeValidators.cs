using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateTrailerLineOwnerValidator : AbstractValidator<CreateTrailerLineOwnerDto>
{
    public CreateTrailerLineOwnerValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.LineCode).NotEmpty().MaximumLength(50).WithMessage("El código de línea es obligatorio (máximo 50 caracteres).");
        RuleFor(x => x.LineName).NotEmpty().MaximumLength(200).WithMessage("El nombre de la línea o arrendadora es obligatorio.");
        RuleFor(x => x.ScacCode).NotEmpty().Length(2, 10).WithMessage("El código SCAC debe contener entre 2 y 10 caracteres.");
        RuleFor(x => x.FreeDaysAllowed).GreaterThanOrEqualTo(0).WithMessage("Los días libres de estadía no pueden ser negativos.");
        RuleFor(x => x.DefaultDailyPerDiemUsd).GreaterThanOrEqualTo(0).WithMessage("La tarifa diaria de estadía no puede ser negativa.");
    }
}

public class CreateTrailerInterchangeValidator : AbstractValidator<CreateTrailerInterchangeDto>
{
    public CreateTrailerInterchangeValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.TrailerNumber).NotEmpty().MaximumLength(50).WithMessage("El número económico del remolque es obligatorio.");
        RuleFor(x => x.TrailerLineOwnerId).GreaterThan(0).WithMessage("Debe seleccionar la línea propietaria o arrendadora.");
        RuleFor(x => x.PlateNumber).NotEmpty().MaximumLength(30).WithMessage("La placa del remolque es obligatoria.");
        RuleFor(x => x.YardLocationCode).NotEmpty().MaximumLength(50).WithMessage("La ubicación o patio de maniobras es obligatorio.");
        RuleFor(x => x.InspectionBay).NotEmpty().MaximumLength(50).WithMessage("La bahía de inspección EIR es obligatoria.");
        RuleFor(x => x.InspectorName).NotEmpty().MaximumLength(200).WithMessage("El nombre del inspector de patio es obligatorio.");
        RuleFor(x => x.SealStatus).NotEmpty().Must(s => s == "INTACTO" || s == "ROTO" || s == "ALTERADO" || s == "SIN_SELLO")
            .WithMessage("El estado del sello debe ser INTACTO, ROTO, ALTERADO o SIN_SELLO.");
    }
}

public class AddTrailerDamageValidator : AbstractValidator<AddTrailerDamageDto>
{
    public AddTrailerDamageValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.TrailerInterchangeRecordId).GreaterThan(0).WithMessage("El folio de intercambio EIR es obligatorio.");
        RuleFor(x => x.DamageSeverity).NotEmpty().Must(s => s == "LEVE" || s == "MODERADO" || s == "ESTRUCTURAL" || s == "CRITICO")
            .WithMessage("La severidad debe ser LEVE, MODERADO, ESTRUCTURAL o CRITICO.");
        RuleFor(x => x.DamageLocation).NotEmpty().WithMessage("La ubicación anatómica del daño es obligatoria.");
        RuleFor(x => x.SpecificComponent).NotEmpty().MaximumLength(150).WithMessage("El componente específico dañado es obligatorio.");
        RuleFor(x => x.ResponsibleParty).NotEmpty().WithMessage("Debe deslindar la parte responsable del daño.");
        RuleFor(x => x.EstimatedRepairCostUsd).GreaterThanOrEqualTo(0).WithMessage("El costo estimado de reparación no puede ser negativo.");
    }
}

public class RegisterYardMovementValidator : AbstractValidator<RegisterYardMovementDto>
{
    public RegisterYardMovementValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.TrailerNumber).NotEmpty().MaximumLength(50).WithMessage("El número de remolque es obligatorio.");
        RuleFor(x => x.TrailerLineOwnerId).GreaterThan(0).WithMessage("La línea de caja es obligatoria.");
        RuleFor(x => x.MovementType).NotEmpty().WithMessage("El tipo de movimiento en patio es obligatorio.");
        RuleFor(x => x.SourceYardLocation).NotEmpty().WithMessage("La ubicación de origen es obligatoria.");
        RuleFor(x => x.DestinationYardLocation).NotEmpty().WithMessage("La ubicación de destino es obligatoria.");
    }
}

public class RegisterAuthorizedTractorValidator : AbstractValidator<RegisterAuthorizedTractorDto>
{
    public RegisterAuthorizedTractorValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.UnitEconomicNumber).NotEmpty().MaximumLength(50).WithMessage("El número económico del tracto es obligatorio.");
        RuleFor(x => x.VinNumber).NotEmpty().Length(17).WithMessage("El número de serie (VIN) debe tener exactamente 17 caracteres.");
        RuleFor(x => x.PlateNumber).NotEmpty().MaximumLength(30).WithMessage("La placa del tracto es obligatoria.");
        RuleFor(x => x.AxleCount).GreaterThanOrEqualTo(2).WithMessage("El tracto debe tener al menos 2 ejes.");
    }
}
