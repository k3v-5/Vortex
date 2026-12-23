using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class SaveTravelExpenseConceptLegacyRequestValidator : AbstractValidator<SaveTravelExpenseConceptLegacyRequest>
{
    public SaveTravelExpenseConceptLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId requerido.");
        RuleFor(x => x.ConceptName)
            .NotEmpty().WithMessage("El nombre del concepto es obligatorio.")
            .MaximumLength(150).WithMessage("El concepto no puede exceder 150 caracteres.");
        RuleFor(x => x.TopeInter)
            .GreaterThanOrEqualTo(0m).WithMessage("TopeInter no puede ser negativo.");
        RuleFor(x => x.TopeTransCar)
            .GreaterThanOrEqualTo(0m).WithMessage("TopeTransCar no puede ser negativo.");
        RuleFor(x => x)
            .Must(x => x.RelateToOperatorAccountingAccount
                       || !string.IsNullOrWhiteSpace(x.AccountingAccountCode)
                       || (x.AccountingAccountId.HasValue && x.AccountingAccountId.Value > 0))
            .WithMessage("Debe especificar una cuenta contable o activar la relación a cuenta contable del operador.");
    }
}

public class StageViaticosDepositFromAdvanceRequestValidator : AbstractValidator<StageViaticosDepositFromAdvanceRequest>
{
    public StageViaticosDepositFromAdvanceRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId requerido.");
        RuleFor(x => x.TravelExpenseAdvanceId).GreaterThan(0).WithMessage("La solicitud de viático es requerida.");
        RuleFor(x => x.DestinationBankName)
            .NotEmpty().WithMessage("El banco destino es obligatorio.")
            .MaximumLength(100);
        RuleFor(x => x.OverrideAmount)
            .GreaterThan(0m)
            .When(x => x.OverrideAmount.HasValue)
            .WithMessage("El importe del depósito debe ser mayor a cero.");
    }
}

public class GenerateViaticosLayoutBatchLegacyRequestValidator : AbstractValidator<GenerateViaticosLayoutBatchLegacyRequest>
{
    public GenerateViaticosLayoutBatchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId requerido.");
        RuleFor(x => x.WithdrawalBankAccountId).GreaterThan(0).WithMessage("Debe seleccionar una cuenta bancaria propia.");
        RuleFor(x => x.DepositItemIds).NotEmpty().WithMessage("No se seleccionó ningún depósito para el layout de viáticos.");
    }
}

public class SaveVortexMobileAccessLegacyRequestValidator : AbstractValidator<SaveVortexMobileAccessLegacyRequest>
{
    public SaveVortexMobileAccessLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId requerido.");
        RuleFor(x => x.WorkerId).GreaterThan(0).WithMessage("El operador es obligatorio.");
        RuleFor(x => x.AppUsername)
            .NotEmpty().WithMessage("El usuario móvil es obligatorio cuando el acceso está activo.")
            .When(x => x.IsAccessGranted);
        RuleFor(x => x.AppUsername).MaximumLength(100);
        RuleFor(x => x.WhatsAppNotificationGroup).MaximumLength(120);
    }
}

public class SaveSystemReleaseNoteLegacyRequestValidator : AbstractValidator<SaveSystemReleaseNoteLegacyRequest>
{
    public SaveSystemReleaseNoteLegacyRequestValidator()
    {
        RuleFor(x => x.VersionNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ReleaseTitle).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Summary).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.ModuleTag).NotEmpty().MaximumLength(60);
        RuleFor(x => x.ChangeType).NotEmpty().MaximumLength(30);
    }
}

public class UpdatePasswordLegacyRequestValidator : AbstractValidator<UpdatePasswordLegacyRequest>
{
    public UpdatePasswordLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId requerido.");
        RuleFor(x => x.TargetUserId).GreaterThan(0).WithMessage("El identificador de usuario es requerido.");
        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("La nueva clave es requerida.")
            .MaximumLength(100).WithMessage("La clave excede la longitud máxima permitida.");
        RuleFor(x => x)
            .Must(x => string.Equals(x.NewPassword?.Trim(), x.ConfirmPassword?.Trim(), StringComparison.Ordinal))
            .WithMessage("La nueva Clave y la Confirmación de la clave son diferentes!");
    }
}

public class SendEmailDomainConfirmationRequestValidator : AbstractValidator<SendEmailDomainConfirmationRequest>
{
    public SendEmailDomainConfirmationRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId requerido.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("El identificador de usuario es requerido.");
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Favor de elegir un correo electrónico apropiado.")
            .EmailAddress().WithMessage("Favor de elegir un correo electrónico apropiado.");
    }
}

public class ConfirmEmailByTokenRequestValidator : AbstractValidator<ConfirmEmailByTokenRequest>
{
    public ConfirmEmailByTokenRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId requerido.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("El identificador de usuario es requerido.");
        RuleFor(x => x.Token).NotEmpty().WithMessage("El token de confirmación es requerido.");
    }
}
