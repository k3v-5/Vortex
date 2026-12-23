using FluentValidation;
using Vortex.Application.Features.Intermodal.Dtos;

namespace Vortex.Application.Features.Intermodal.Validators;

public class CreateOrUpdateContainerValidator : AbstractValidator<CreateOrUpdateContainerPayload>
{
    public CreateOrUpdateContainerValidator()
    {
        RuleFor(x => x.ContainerNumber)
            .NotEmpty().WithMessage("El número de contenedor es obligatorio.")
            .Length(4, 20).WithMessage("El número de contenedor debe tener entre 4 y 20 caracteres.");

        RuleFor(x => x.ShippingLine)
            .NotEmpty().WithMessage("La línea naviera o transportista es obligatoria.");

        RuleFor(x => x.TareWeightKg)
            .GreaterThan(0).WithMessage("La tara del contenedor debe ser mayor a 0 kg.");
    }
}

public class CreateOrUpdateForeignUnitValidator : AbstractValidator<CreateOrUpdateForeignUnitPayload>
{
    public CreateOrUpdateForeignUnitValidator()
    {
        RuleFor(x => x.UnitEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la caja extranjera es obligatorio.");

        RuleFor(x => x.ForeignCarrierLine)
            .NotEmpty().WithMessage("La línea de transporte extranjera propietaria es obligatoria.");

        RuleFor(x => x.PlateState)
            .NotEmpty().WithMessage("El estado de placas es obligatorio (ej. TX, CA).");
    }
}

public class RegisterForeignBoxMovementValidator : AbstractValidator<RegisterForeignBoxMovementPayload>
{
    public RegisterForeignBoxMovementValidator()
    {
        RuleFor(x => x.ForeignUnitId)
            .GreaterThan(0).WithMessage("El ID de la unidad extranjera es obligatorio.");

        RuleFor(x => x.BoxEconomicNumber)
            .NotEmpty().WithMessage("El número de caja es obligatorio.");

        RuleFor(x => x.DestinationWarehouse)
            .NotEmpty().WithMessage("La bodega o terminal de destino es obligatoria.");
    }
}

public class CreateOrUpdateTeamCrewValidator : AbstractValidator<CreateOrUpdateTeamCrewPayload>
{
    public CreateOrUpdateTeamCrewValidator()
    {
        RuleFor(x => x.TeamCode)
            .NotEmpty().WithMessage("El código del equipo Team es obligatorio.");

        RuleFor(x => x.TeamName)
            .NotEmpty().WithMessage("El nombre de la cuadrilla Team es obligatorio.");

        RuleFor(x => x.PrimaryDriverEmployeeId)
            .GreaterThan(0).WithMessage("El ID del operador principal es obligatorio.");

        RuleFor(x => x.SecondaryDriverEmployeeId)
            .GreaterThan(0).WithMessage("El ID del operador secundario es obligatorio.");
    }
}

public class CreateOrUpdateDollyLinkValidator : AbstractValidator<CreateOrUpdateDollyLinkPayload>
{
    public CreateOrUpdateDollyLinkValidator()
    {
        RuleFor(x => x.ConfigurationCode)
            .NotEmpty().WithMessage("El código de configuración Full es obligatorio.");

        RuleFor(x => x.DollyEconomicNumber)
            .NotEmpty().WithMessage("El número económico del dolly es obligatorio.");

        RuleFor(x => x.LeadTrailerEconomicNumber)
            .NotEmpty().WithMessage("El remolque 1 (delantero) es obligatorio.");

        RuleFor(x => x.RearTrailerEconomicNumber)
            .NotEmpty().WithMessage("El remolque 2 (trasero) es obligatorio.");

        RuleFor(x => x.TotalCombinationWeightTons)
            .GreaterThan(0).WithMessage("El peso bruto combinado debe ser mayor a 0.");
    }
}
