using FluentValidation;
using Vortex.Application.Features.DistributionNetwork.Dtos;

namespace Vortex.Application.Features.DistributionNetwork.Validators;

public class CreateOrUpdateDistributionCenterValidator : AbstractValidator<CreateOrUpdateDistributionCenterPayload>
{
    public CreateOrUpdateDistributionCenterValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código del distribuidor/CEDIS es obligatorio.")
            .MaximumLength(50).WithMessage("El código no puede exceder 50 caracteres.");

        RuleFor(x => x.CommercialName)
            .NotEmpty().WithMessage("El nombre comercial o concesionario es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre comercial no puede exceder 150 caracteres.");

        RuleFor(x => x.FacilityType)
            .InclusiveBetween(0, 5).WithMessage("El tipo de instalación especificado no es válido.");
    }
}

public class ConfigureFacilityAddressValidator : AbstractValidator<ConfigureFacilityAddressPayload>
{
    public ConfigureFacilityAddressValidator()
    {
        RuleFor(x => x.StreetAndNumber)
            .NotEmpty().WithMessage("La calle y número exterior son obligatorios.");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("La ciudad o municipio es obligatorio.");

        RuleFor(x => x.State)
            .NotEmpty().WithMessage("El estado es obligatorio.");

        RuleFor(x => x.GeofenceRadiusMeters)
            .GreaterThanOrEqualTo(10.0m).WithMessage("El radio de geocerca debe ser de al menos 10 metros.");
    }
}

public class AssignClientValidator : AbstractValidator<AssignClientPayload>
{
    public AssignClientValidator()
    {
        RuleFor(x => x.ClientId)
            .GreaterThan(0).WithMessage("El identificador de cliente debe ser mayor a 0.");

        RuleFor(x => x.ClientName)
            .NotEmpty().WithMessage("El nombre del cliente asignado es obligatorio.");
    }
}

public class ConfigureSlaAgreementValidator : AbstractValidator<ConfigureSlaAgreementPayload>
{
    public ConfigureSlaAgreementValidator()
    {
        RuleFor(x => x.AgreementFolio)
            .NotEmpty().WithMessage("El folio o referencia del acuerdo SLA es obligatorio.");

        RuleFor(x => x.MaxUnloadingWindowMinutes)
            .GreaterThan(0).WithMessage("La ventana máxima de descarga debe ser mayor a 0 minutos.");
    }
}

public class RegisterPortalUserValidator : AbstractValidator<RegisterPortalUserPayload>
{
    public RegisterPortalUserValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("El nombre de usuario es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo electrónico es obligatorio.")
            .EmailAddress().WithMessage("El formato del correo electrónico no es válido.");
    }
}
