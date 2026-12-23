using Vortex.Application.Features.CorporateSecurityAndUserCredentials.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.CorporateSecurityAndUserCredentials.Validators;

public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("El identificador de usuario es obligatorio.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.CurrentPassword).NotEmpty().WithMessage("La contraseña actual es requerida.");
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8).WithMessage("La nueva contraseña debe contener al menos 8 caracteres.");
        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.NewPassword).WithMessage("La confirmación de contraseña no coincide con la nueva contraseña.");
    }
}

public class AdminResetPasswordRequestValidator : AbstractValidator<AdminResetPasswordRequest>
{
    public AdminResetPasswordRequestValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("El identificador de usuario es obligatorio.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.TemporaryPassword).NotEmpty().MinimumLength(8).WithMessage("La contraseña temporal debe tener al menos 8 caracteres.");
    }
}

public class GenerateSingleUseTokenRequestValidator : AbstractValidator<GenerateSingleUseTokenRequest>
{
    public GenerateSingleUseTokenRequestValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("El identificador de usuario es obligatorio.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.TokenType).NotEmpty().MaximumLength(50).WithMessage("El tipo de token es obligatorio.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Se requiere un correo electrónico válido para generar el token.");
    }
}

public class ValidateSingleUseTokenRequestValidator : AbstractValidator<ValidateSingleUseTokenRequest>
{
    public ValidateSingleUseTokenRequestValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("El identificador de usuario es obligatorio.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.Token).NotEmpty().WithMessage("El token de un solo uso es obligatorio.");
        RuleFor(x => x.TokenType).NotEmpty().WithMessage("El tipo de token es obligatorio.");
    }
}

public class ConfirmEmailRequestValidator : AbstractValidator<ConfirmEmailRequest>
{
    public ConfirmEmailRequestValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("El identificador de usuario es obligatorio.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("El correo electrónico a confirmar es inválido.");
        RuleFor(x => x.ConfirmationToken).NotEmpty().WithMessage("El token de confirmación es obligatorio.");
    }
}

public class UpdateUserProfilePreferenceRequestValidator : AbstractValidator<UpdateUserProfilePreferenceRequest>
{
    public UpdateUserProfilePreferenceRequestValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("El identificador de usuario es obligatorio.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150).WithMessage("El nombre completo es obligatorio.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("El correo electrónico no tiene un formato válido.");
        RuleFor(x => x.MinPurchaseApprovalLimit).GreaterThanOrEqualTo(0).WithMessage("El límite mínimo de compra no puede ser negativo.");
        RuleFor(x => x.MaxPurchaseApprovalLimit)
            .GreaterThanOrEqualTo(x => x.MinPurchaseApprovalLimit)
            .WithMessage("El límite máximo de compras debe ser mayor o igual al límite mínimo.");
    }
}

public class SendEmailNotificationRequestValidator : AbstractValidator<SendEmailNotificationRequest>
{
    public SendEmailNotificationRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.SenderEmail).NotEmpty().EmailAddress().WithMessage("El correo del remitente es inválido.");
        RuleFor(x => x.RecipientEmails).NotEmpty().WithMessage("Se requiere al menos un correo destinatario.");
        RuleFor(x => x.Subject).NotEmpty().MaximumLength(250).WithMessage("El asunto del correo es obligatorio.");
        RuleFor(x => x.BodyHtml).NotEmpty().WithMessage("El contenido del correo electrónico no puede estar vacío.");
    }
}

public class RegisterFileRepositoryItemRequestValidator : AbstractValidator<RegisterFileRepositoryItemRequest>
{
    public RegisterFileRepositoryItemRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.FileCode).NotEmpty().MaximumLength(50).WithMessage("El código del archivo es obligatorio.");
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(250).WithMessage("El nombre del archivo es obligatorio.");
        RuleFor(x => x.StoragePathUri).NotEmpty().MaximumLength(500).WithMessage("La ruta o URI de almacenamiento es obligatoria.");
        RuleFor(x => x.ContentType).NotEmpty().MaximumLength(100).WithMessage("El tipo de contenido (MIME) es obligatorio.");
        RuleFor(x => x.FileSizeBytes).GreaterThan(0).WithMessage("El tamaño del archivo debe ser mayor a 0 bytes.");
        RuleFor(x => x.Category).NotEmpty().MaximumLength(100).WithMessage("La categoría del archivo es obligatoria.");
    }
}

public class CreateShareholderRecordRequestValidator : AbstractValidator<CreateShareholderRecordRequest>
{
    public CreateShareholderRecordRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.ShareholderName).NotEmpty().MaximumLength(150).WithMessage("El nombre del accionista es obligatorio.");
        RuleFor(x => x.TaxIdRfc).NotEmpty().MaximumLength(20).WithMessage("El RFC del accionista es obligatorio.");
        RuleFor(x => x.ParticipationPercentage).InclusiveBetween(0, 100).WithMessage("El porcentaje de participación debe estar entre 0% y 100%.");
        RuleFor(x => x.SharesCount).GreaterThanOrEqualTo(0).WithMessage("El número de acciones no puede ser negativo.");
        RuleFor(x => x.CapitalContribution).GreaterThanOrEqualTo(0).WithMessage("La aportación de capital no puede ser negativa.");
    }
}

public class UpdateShareholderRecordRequestValidator : AbstractValidator<UpdateShareholderRecordRequest>
{
    public UpdateShareholderRecordRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador del registro es obligatorio.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.ShareholderName).NotEmpty().MaximumLength(150).WithMessage("El nombre del accionista es obligatorio.");
        RuleFor(x => x.TaxIdRfc).NotEmpty().MaximumLength(20).WithMessage("El RFC es obligatorio.");
        RuleFor(x => x.ParticipationPercentage).InclusiveBetween(0, 100).WithMessage("El porcentaje de participación debe ser entre 0% y 100%.");
    }
}

public class CreateCorporateBranchBaseLocationRequestValidator : AbstractValidator<CreateCorporateBranchBaseLocationRequest>
{
    public CreateCorporateBranchBaseLocationRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.BaseCode).NotEmpty().MaximumLength(50).WithMessage("El código de base es obligatorio.");
        RuleFor(x => x.BaseName).NotEmpty().MaximumLength(100).WithMessage("El nombre de la base es obligatorio.");
        RuleFor(x => x.OperationalZone).NotEmpty().MaximumLength(100).WithMessage("La zona operativa es obligatoria.");
    }
}

public class UpdateCorporateBranchBaseLocationRequestValidator : AbstractValidator<UpdateCorporateBranchBaseLocationRequest>
{
    public UpdateCorporateBranchBaseLocationRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador de la base es obligatorio.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.BaseCode).NotEmpty().MaximumLength(50).WithMessage("El código de base es obligatorio.");
        RuleFor(x => x.BaseName).NotEmpty().MaximumLength(100).WithMessage("El nombre de la base es obligatorio.");
    }
}

public class UnlockAccountRequestValidator : AbstractValidator<UnlockAccountRequest>
{
    public UnlockAccountRequestValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("El identificador de usuario es obligatorio.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(300).WithMessage("El motivo de desbloqueo es obligatorio.");
    }
}
