using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SaveSatCfdiUseLegacyRequestValidator : AbstractValidator<SaveSatCfdiUseLegacyRequest>
{
    public SaveSatCfdiUseLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.SatCode).NotEmpty().MaximumLength(20).WithMessage("El código SAT es obligatorio.");
        RuleFor(x => x.SatDescription).NotEmpty().MaximumLength(150).WithMessage("La descripción es obligatoria.");
        RuleFor(x => x)
            .Must(x => !x.EffectiveStartDateUtc.HasValue || !x.EffectiveEndDateUtc.HasValue || x.EffectiveEndDateUtc.Value >= x.EffectiveStartDateUtc.Value)
            .WithMessage("La fecha fin de vigencia no puede ser menor a la fecha de inicio.");
    }
}

public sealed class SaveUserExpenseComplementRequestValidator : AbstractValidator<SaveUserExpenseComplementRequest>
{
    public SaveUserExpenseComplementRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("Usuario requerido.");
        RuleFor(x => x.ExpenseConceptId).GreaterThan(0).WithMessage("Concepto de gasto requerido.");
        RuleFor(x => x.ExpenseConceptName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.MinAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.MaxAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x)
            .Must(x => x.MaxAmount == 0 || x.MaxAmount >= x.MinAmount)
            .WithMessage("El monto máximo no puede ser menor al monto mínimo.");
        RuleFor(x => x.AuthorizerUsername)
            .NotEmpty()
            .When(x => x.RequiresAuthorization)
            .WithMessage("Debe especificar el usuario autorizador cuando requiere autorización.");
    }
}

public sealed class SaveUserLegacyV1RequestValidator : AbstractValidator<SaveUserLegacyV1Request>
{
    public SaveUserLegacyV1RequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Username).NotEmpty().MaximumLength(100).WithMessage("El usuario es obligatorio.");
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200).WithMessage("El nombre es obligatorio.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200).WithMessage("El correo electrónico válido es obligatorio.");
        RuleFor(x => x.ProfileName).NotEmpty().MaximumLength(100).WithMessage("El perfil es obligatorio.");
        RuleFor(x => x.MinPurchaseAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.MaxPurchaseAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x)
            .Must(x => x.MaxPurchaseAmount == 0 || x.MaxPurchaseAmount >= x.MinPurchaseAmount)
            .WithMessage("El máximo de compras no puede ser menor al mínimo.");
        RuleFor(x => x.Password)
            .NotEmpty()
            .When(x => x.UserId <= 0)
            .WithMessage("La contraseña es obligatoria al crear usuario.");
    }
}

public sealed class SaveUserLegacyV2RequestValidator : AbstractValidator<SaveUserLegacyV2Request>
{
    public SaveUserLegacyV2RequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Username).NotEmpty().MaximumLength(100).WithMessage("El usuario es obligatorio.");
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200).WithMessage("El nombre es obligatorio.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200).WithMessage("El correo electrónico válido es obligatorio.");
        RuleFor(x => x.ProfileName).NotEmpty().MaximumLength(100).WithMessage("El perfil es obligatorio.");
        RuleFor(x => x.MinPurchaseAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.MaxPurchaseAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.MinPurchaseOrderAuth).GreaterThanOrEqualTo(0);
        RuleFor(x => x.MaxPurchaseOrderAuth).GreaterThanOrEqualTo(0);
        RuleFor(x => x)
            .Must(x => !x.IsExternalUser || x.ExternalProviderId.GetValueOrDefault() > 0 || x.ExternalOwnerId.GetValueOrDefault() > 0 || x.ExternalClientId.GetValueOrDefault() > 0)
            .WithMessage("Un usuario externo requiere proveedor, propietario o cliente relacionado.");
    }
}

public sealed class SaveDistributorPortalCredentialRequestValidator : AbstractValidator<SaveDistributorPortalCredentialRequest>
{
    public SaveDistributorPortalCredentialRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.DistributorId).GreaterThan(0).WithMessage("Distribuidor requerido.");
        RuleFor(x => x.PortalUsername).NotEmpty().MaximumLength(60).WithMessage("El usuario portal del distribuidor es obligatorio.");
    }
}

public sealed class SaveVacationPeriodCatalogRequestValidator : AbstractValidator<SaveVacationPeriodCatalogRequest>
{
    public SaveVacationPeriodCatalogRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.StartYear).InclusiveBetween(2000, 2100);
        RuleFor(x => x.EndYear).GreaterThanOrEqualTo(x => x.StartYear);
    }
}

public sealed class SaveEmployeeVacationIncidentRequestValidator : AbstractValidator<SaveEmployeeVacationIncidentRequest>
{
    public SaveEmployeeVacationIncidentRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("Trabajador requerido.");
        RuleFor(x => x.VacationPeriodId).GreaterThan(0).WithMessage("Periodo vacacional requerido.");
        RuleFor(x => x)
            .Must(x => x.EndDateUtc.Date >= x.StartDateUtc.Date)
            .WithMessage("La fecha fin no puede ser menor a la fecha inicio.");
        RuleFor(x => x)
            .Must(x => x.ReturnToWorkDateUtc.Date >= x.EndDateUtc.Date)
            .WithMessage("La fecha de regreso debe ser igual o posterior a la fecha fin.");
    }
}
