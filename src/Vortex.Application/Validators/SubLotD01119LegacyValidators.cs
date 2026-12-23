using System;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SavePricingMailConfigLegacyRequestValidator : AbstractValidator<SavePricingMailConfigLegacyRequest>
{
    public SavePricingMailConfigLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EmailAddress).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.Username).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ServerHost).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ServerPort).NotEmpty().MaximumLength(50);
        RuleFor(x => x.MailType)
            .NotEmpty()
            .Must(t => string.Equals(t?.Trim(), "ENTRADA", StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(t?.Trim(), "SALIDA", StringComparison.OrdinalIgnoreCase))
            .WithMessage("El tipo de correo debe ser ENTRADA o SALIDA.");
        RuleFor(x => x.CredentialSecret)
            .NotEmpty()
            .When(x => x.Id <= 0)
            .WithMessage("La contraseña del correo es requerida para nuevas configuraciones.");
        RuleFor(x => x.BodyText).MaximumLength(4000);
        RuleFor(x => x.HtmlSignature).MaximumLength(4000);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class SavePricingNoteLegacyRequestValidator : AbstractValidator<SavePricingNoteLegacyRequest>
{
    public SavePricingNoteLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.NoteText).NotEmpty().MaximumLength(800);
        RuleFor(x => x.User).NotEmpty().MaximumLength(150);
    }
}

public sealed class SavePricingSystemParameterExtendedRequestValidator : AbstractValidator<SavePricingSystemParameterExtendedRequest>
{
    public SavePricingSystemParameterExtendedRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(500);
        RuleFor(x => x.MeasurementUnitId).GreaterThanOrEqualTo(0);
        RuleFor(x => x.FinalMeasurementUnitId).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ParameterTypeId).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ParameterSubTypeId).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CalculationRule).MaximumLength(1000);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class SavePricingAuthPermissionLegacyRequestValidator : AbstractValidator<SavePricingAuthPermissionLegacyRequest>
{
    public SavePricingAuthPermissionLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.UserId).GreaterThan(0);
        RuleFor(x => x.AllowedValue).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.Observations).MaximumLength(500);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class SavePricingSeriesCatalogLegacyRequestValidator : AbstractValidator<SavePricingSeriesCatalogLegacyRequest>
{
    public SavePricingSeriesCatalogLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SeriesType)
            .NotEmpty()
            .WithMessage("Es necesario agregar el Tipo de la serie")
            .MaximumLength(100);
        RuleFor(x => x.SubType)
            .NotEmpty()
            .WithMessage("Es necesario agregar el SubTipo de la serie")
            .MaximumLength(100);
        RuleFor(x => x.SeriesName)
            .NotEmpty()
            .WithMessage("Es necesario capturar el nombre de la serie")
            .MaximumLength(50);
        RuleFor(x => x.InitialValue)
            .GreaterThanOrEqualTo(0)
            .WithMessage("El campo \"Inicial\" no puede tener un numero negativo");
        RuleFor(x => x.DocumentType).MaximumLength(100);
        RuleFor(x => x.RelatedSeriesCsv).MaximumLength(200);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public sealed class SavePricingCatalogTypeLegacyRequestValidator : AbstractValidator<SavePricingCatalogTypeLegacyRequest>
{
    public SavePricingCatalogTypeLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Answers).NotNull();
        RuleForEach(x => x.Answers).ChildRules(answer =>
        {
            answer.RuleFor(a => a.AnswerText).NotEmpty().MaximumLength(150);
        });
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
