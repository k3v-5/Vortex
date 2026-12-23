using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SaveExternalCardLegacyRequestValidator : AbstractValidator<SaveExternalCardLegacyRequest>
{
    public SaveExternalCardLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.CardNumber)
            .NotEmpty().WithMessage("El número de tarjeta es obligatorio.")
            .MaximumLength(50).WithMessage("El número de tarjeta no puede exceder 50 caracteres.")
            .Matches("^[0-9]+$").WithMessage("El número de tarjeta debe contener solo dígitos numéricos.");
        RuleFor(x => x.ExternalSystemId).GreaterThan(0).WithMessage("El sistema externo es obligatorio.");
        RuleFor(x => x.RegistrationDateUtc)
            .NotEqual(default(DateTime)).WithMessage("La fecha de alta es obligatoria.");
    }
}

public sealed class SaveLowesCardLegacyRequestValidator : AbstractValidator<SaveLowesCardLegacyRequest>
{
    public SaveLowesCardLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.CardNumber)
            .NotEmpty().WithMessage("El número de tarjeta Lowe's es obligatorio.")
            .MaximumLength(50).WithMessage("El número de tarjeta no puede exceder 50 caracteres.");
        RuleFor(x => x.RegistrationDateUtc)
            .NotEqual(default(DateTime)).WithMessage("La fecha de alta es obligatoria.");
    }
}

public sealed class SaveAbcTeamLegacyRequestValidator : AbstractValidator<SaveAbcTeamLegacyRequest>
{
    public SaveAbcTeamLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.TractorUnitId).GreaterThan(0).WithMessage("Debe seleccionar una unidad tractor.");
        RuleFor(x => x.PrimaryOperatorId).GreaterThan(0).WithMessage("Debe seleccionar al operador principal.");
        RuleFor(x => x)
            .Must(x => !x.SecondaryOperatorId.HasValue || x.SecondaryOperatorId.Value != x.PrimaryOperatorId)
            .WithMessage("El segundo operador no puede ser igual al operador principal.");
        RuleFor(x => x)
            .Must(x => !x.Trailer1Id.HasValue || !x.Trailer2Id.HasValue || x.Trailer1Id.Value != x.Trailer2Id.Value)
            .WithMessage("El remolque 2 no puede ser igual al remolque 1.");
    }
}

public sealed class SaveMobileTelephonyAccessoryLegacyRequestValidator : AbstractValidator<SaveMobileTelephonyAccessoryLegacyRequest>
{
    public SaveMobileTelephonyAccessoryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.AccessoryType).NotEmpty().WithMessage("El tipo de accesorio es obligatorio.").MaximumLength(50);
        RuleFor(x => x.Brand).NotEmpty().WithMessage("La marca es obligatoria.").MaximumLength(50);
        RuleFor(x => x.ConditionState).NotEmpty().WithMessage("El estado del accesorio es obligatorio.").MaximumLength(50);
        RuleFor(x => x.Description).MaximumLength(250);
        RuleFor(x => x.SerialNumber).MaximumLength(50);
        RuleFor(x => x.Supplier).MaximumLength(50);
        RuleFor(x => x.CommercialValue).GreaterThanOrEqualTo(0m).WithMessage("El valor comercial no puede ser negativo.");
        RuleFor(x => x.PurchaseDateUtc)
            .Must(d => d == default || d.Date <= DateTime.UtcNow.Date.AddDays(1))
            .WithMessage("La fecha de compra no puede ser posterior a la fecha actual.");
    }
}

public sealed class SaveMobileTelephonyAssignmentLegacyRequestValidator : AbstractValidator<SaveMobileTelephonyAssignmentLegacyRequest>
{
    public SaveMobileTelephonyAssignmentLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x)
            .Must(x => x.DeviceId.HasValue || x.SimChipId.HasValue || x.Id > 0)
            .WithMessage("Debe seleccionar un equipo o un chip celular.");
        RuleFor(x => x)
            .Must(x => x.EmployeeId.HasValue || x.UtilityVehicleId.HasValue || (x.AssignedToThirdParty && !string.IsNullOrWhiteSpace(x.ThirdPartySpecification)))
            .WithMessage("Debe seleccionar un trabajador, vehículo utilitario o especificar un tercero autorizado.");
    }
}

public sealed class UploadAssignmentDocumentLegacyRequestValidator : AbstractValidator<UploadAssignmentDocumentLegacyRequest>
{
    public UploadAssignmentDocumentLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.AssignmentId).GreaterThan(0).WithMessage("El identificador de asignación es obligatorio.");
        RuleFor(x => x.FileType).NotEmpty().WithMessage("El tipo de archivo es obligatorio.").MaximumLength(50);
        RuleFor(x => x.FileName).NotEmpty().WithMessage("El nombre de archivo es obligatorio.").MaximumLength(200);
        RuleFor(x => x.Base64Content).NotEmpty().WithMessage("El archivo adjunto es obligatorio.");
    }
}

public sealed class SaveMobileTelephonySimChipLegacyRequestValidator : AbstractValidator<SaveMobileTelephonySimChipLegacyRequest>
{
    public SaveMobileTelephonySimChipLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.SimCardIccid)
            .NotEmpty().WithMessage("El ICCID del chip SIM es obligatorio.")
            .Length(18, 22).WithMessage("El ICCID del chip SIM debe tener entre 18 y 22 dígitos.")
            .Matches("^[0-9]+$").WithMessage("El ICCID solo debe contener dígitos.");
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("El número telefónico es obligatorio.")
            .Length(10).WithMessage("El número telefónico debe tener 10 dígitos.")
            .Matches("^[0-9]{10}$").WithMessage("El número telefónico solo debe contener dígitos.");
        RuleFor(x => x.CarrierCompany)
            .NotEmpty().WithMessage("La compañía de telefonía es obligatoria.")
            .MaximumLength(50);
        RuleFor(x => x.BillingCutoffDay)
            .InclusiveBetween(1, 31).WithMessage("El día de corte debe estar entre 1 y 31.");
    }
}

public sealed class SaveMobileTelephonyCarrierLegacyRequestValidator : AbstractValidator<SaveMobileTelephonyCarrierLegacyRequest>
{
    public SaveMobileTelephonyCarrierLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.CarrierCode).NotEmpty().MaximumLength(30);
        RuleFor(x => x.CarrierName).NotEmpty().MaximumLength(100);
    }
}
