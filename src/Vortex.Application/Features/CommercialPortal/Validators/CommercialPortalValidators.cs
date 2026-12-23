using FluentValidation;
using Vortex.Application.Features.CommercialPortal.DTOs;

namespace Vortex.Application.Features.CommercialPortal.Validators;

public class CreateCommercialAccountRequestValidator : AbstractValidator<CreateCommercialAccountRequest>
{
    public CreateCommercialAccountRequestValidator()
    {
        RuleFor(x => x.AccountCode)
            .NotEmpty().WithMessage("El código de cuenta comercial es obligatorio.")
            .MaximumLength(50).WithMessage("El código no debe superar 50 caracteres.");

        RuleFor(x => x.LegalBusinessName)
            .NotEmpty().WithMessage("La razón social es obligatoria.")
            .MaximumLength(250).WithMessage("La razón social no debe superar 250 caracteres.");

        RuleFor(x => x.TaxIdRfc)
            .NotEmpty().WithMessage("El RFC es obligatorio.")
            .Length(12, 13).WithMessage("El RFC debe tener entre 12 (persona moral) y 13 (persona física) caracteres.");

        RuleFor(x => x.CreditDaysAllowed)
            .InclusiveBetween(0, 180).WithMessage("Los días de crédito permitidos deben estar entre 0 y 180.");

        RuleFor(x => x.CreditLimitAmount)
            .GreaterThanOrEqualTo(0).WithMessage("El límite de crédito no puede ser negativo.");

        RuleFor(x => x.PrimaryEmail)
            .EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.PrimaryEmail))
            .WithMessage("El formato del correo principal no es válido.");
    }
}

public class RegisterPortalUserAccessRequestValidator : AbstractValidator<RegisterPortalUserAccessRequest>
{
    public RegisterPortalUserAccessRequestValidator()
    {
        RuleFor(x => x.CommercialAccountId)
            .GreaterThan(0).WithMessage("Debe asociar un identificador válido de cuenta comercial.");

        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("El nombre de usuario es obligatorio.")
            .MinimumLength(3).WithMessage("El nombre de usuario debe tener al menos 3 caracteres.")
            .MaximumLength(100).WithMessage("El nombre de usuario no debe exceder 100 caracteres.");

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("El nombre completo es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre completo no debe exceder 150 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo electrónico es obligatorio.")
            .EmailAddress().WithMessage("El formato del correo electrónico no es válido.");

        RuleFor(x => x.InitialPassword)
            .NotEmpty().WithMessage("La contraseña inicial es requerida.")
            .MinimumLength(6).WithMessage("La contraseña inicial debe tener al menos 6 caracteres.");
    }
}

public class UploadDeliveryEvidenceRequestValidator : AbstractValidator<UploadDeliveryEvidenceRequest>
{
    public UploadDeliveryEvidenceRequestValidator()
    {
        RuleFor(x => x.CommercialAccountId)
            .GreaterThan(0).WithMessage("Debe asociar la evidencia a una cuenta comercial válida.");

        RuleFor(x => x.ShippingOrderFolio)
            .NotEmpty().WithMessage("El folio de orden de embarque / despacho es obligatorio.")
            .MaximumLength(50).WithMessage("El folio no debe superar 50 caracteres.");

        RuleFor(x => x.ReceiverPersonName)
            .NotEmpty().WithMessage("El nombre del receptor de la mercancía es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no debe superar 150 caracteres.");

        RuleFor(x => x.StorageUrl)
            .NotEmpty().WithMessage("La URL o ruta de almacenamiento de la evidencia digital es obligatoria.");
    }
}

public class ReportCommercialIncidentRequestValidator : AbstractValidator<ReportCommercialIncidentRequest>
{
    public ReportCommercialIncidentRequestValidator()
    {
        RuleFor(x => x.CommercialAccountId)
            .GreaterThan(0).WithMessage("Debe asociar la incidencia a una cuenta comercial.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("El título o resumen de la incidencia es obligatorio.")
            .MaximumLength(200).WithMessage("El título no debe exceder 200 caracteres.");

        RuleFor(x => x.ReportedBy)
            .NotEmpty().WithMessage("El nombre de quien reporta la incidencia es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no debe exceder 150 caracteres.");

        RuleFor(x => x.IncidentDescription)
            .NotEmpty().WithMessage("La descripción detallada de la incidencia es obligatoria.")
            .MaximumLength(2000).WithMessage("La descripción no debe exceder 2000 caracteres.");
    }
}

public class SetClientBillingRequirementRequestValidator : AbstractValidator<SetClientBillingRequirementRequest>
{
    public SetClientBillingRequirementRequestValidator()
    {
        RuleFor(x => x.CommercialAccountId)
            .GreaterThan(0).WithMessage("Debe asociar las reglas a una cuenta de cliente válida.");

        RuleFor(x => x.DefaultCfdiUsageCode)
            .NotEmpty().WithMessage("La clave de Uso de CFDI SAT es requerida.")
            .MaximumLength(10).WithMessage("La clave no debe superar 10 caracteres.");

        RuleFor(x => x.DefaultPaymentMethodCode)
            .NotEmpty().WithMessage("El método de pago SAT (PUE/PPD) es requerido.")
            .MaximumLength(10).WithMessage("El método de pago no debe superar 10 caracteres.");
    }
}
