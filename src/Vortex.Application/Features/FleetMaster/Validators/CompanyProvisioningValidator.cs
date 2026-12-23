using FluentValidation;
using Vortex.Application.Features.FleetMaster.DTOs;

namespace Vortex.Application.Features.FleetMaster.Validators;

public class ProvisionCompanyRequestValidator : AbstractValidator<ProvisionCompanyRequest>
{
    private static readonly string[] ValidEnvironments = ["PRODUCTION", "SANDBOX", "DEMO"];
    private static readonly string[] ValidProfiles = ["STANDARD", "STRICT", "SPECIALIZED", "CUSTOM"];

    public ProvisionCompanyRequestValidator()
    {
        RuleFor(x => x.BusinessName)
            .NotEmpty().WithMessage("La razón social oficial es obligatoria.")
            .MaximumLength(250);

        RuleFor(x => x.TradeName)
            .NotEmpty().WithMessage("El nombre comercial es obligatorio.")
            .MaximumLength(150);

        RuleFor(x => x.Rfc)
            .NotEmpty().WithMessage("El RFC es obligatorio.")
            .Must(r => !string.IsNullOrWhiteSpace(r) &&
                       System.Text.RegularExpressions.Regex.IsMatch(r.Trim().ToUpperInvariant(), @"^[A-ZÑ&]{3,4}\d{6}[A-Z0-9]{3}$"))
            .WithMessage("El formato del RFC no es válido según el SAT (12 o 13 caracteres).");

        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("El código interno de empresa es obligatorio.")
            .MaximumLength(20);

        RuleFor(x => x.TaxRegime)
            .NotEmpty().WithMessage("El régimen fiscal SAT es obligatorio.")
            .MaximumLength(10);

        RuleFor(x => x.PostalCode)
            .Must(cp => string.IsNullOrWhiteSpace(cp) || System.Text.RegularExpressions.Regex.IsMatch(cp.Trim(), @"^\d{5}$"))
            .WithMessage("El código postal fiscal debe contener 5 dígitos.");

        RuleFor(x => x.PrimaryContactEmail)
            .EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.PrimaryContactEmail))
            .WithMessage("El correo de contacto no tiene un formato válido.");

        RuleFor(x => x.EnvironmentType)
            .Must(e => !string.IsNullOrWhiteSpace(e) && ValidEnvironments.Contains(e.Trim().ToUpperInvariant()))
            .WithMessage("El tipo de entorno debe ser Production, Sandbox o Demo.");

        RuleFor(x => x.OperationalProfile)
            .Must(p => !string.IsNullOrWhiteSpace(p) && ValidProfiles.Contains(p.Trim().ToUpperInvariant()))
            .WithMessage("El perfil operativo debe ser STANDARD, STRICT o CUSTOM.");

        RuleFor(x => x)
            .Must(HaveAllOrNoCsdFields)
            .WithMessage("Para instalar un CSD debe proporcionar simultáneamente el archivo .cer, la llave .key y su contraseña.");

        When(x => x.InitialAdmin != null, () =>
        {
            RuleFor(x => x.InitialAdmin!.RoleCode)
                .NotEmpty().WithMessage("El rol del administrador inicial es obligatorio.");

            When(x => x.InitialAdmin!.CreateNewUser, () =>
            {
                RuleFor(x => x.InitialAdmin!.Username)
                    .NotEmpty().WithMessage("El usuario administrador es obligatorio al crear cuenta nueva.")
                    .MaximumLength(100);

                RuleFor(x => x.InitialAdmin!.Email)
                    .NotEmpty().WithMessage("El correo del administrador es obligatorio.")
                    .EmailAddress().WithMessage("El correo del administrador no es válido.");

                RuleFor(x => x.InitialAdmin!.FullName)
                    .NotEmpty().WithMessage("El nombre completo del administrador es obligatorio.")
                    .MaximumLength(150);

                RuleFor(x => x.InitialAdmin!.Password)
                    .NotEmpty().WithMessage("La contraseña inicial es obligatoria.")
                    .MinimumLength(10).WithMessage("La contraseña del administrador debe tener al menos 10 caracteres.");
            });

            When(x => !x.InitialAdmin!.CreateNewUser, () =>
            {
                RuleFor(x => x.InitialAdmin!.ExistingUserId)
                    .NotNull().GreaterThan(0)
                    .WithMessage("Debe indicar el ID de un usuario existente válido.");
            });
        });
    }

    private static bool HaveAllOrNoCsdFields(ProvisionCompanyRequest req)
    {
        bool hasCer = !string.IsNullOrWhiteSpace(req.CerBase64);
        bool hasKey = !string.IsNullOrWhiteSpace(req.KeyBase64);
        bool hasPwd = !string.IsNullOrWhiteSpace(req.CsdPassword);
        return (hasCer && hasKey && hasPwd) || (!hasCer && !hasKey && !hasPwd);
    }
}
