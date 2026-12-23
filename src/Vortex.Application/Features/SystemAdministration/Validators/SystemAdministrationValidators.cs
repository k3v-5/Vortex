using Vortex.Application.Features.SystemAdministration.Dtos;
using FluentValidation;

namespace Vortex.Application.Features.SystemAdministration.Validators;

public class CreateSystemModuleCommandValidator : AbstractValidator<CreateSystemModuleCommand>
{
    public CreateSystemModuleCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ModuleCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.PonderationPoints).InclusiveBetween(1, 100);
        RuleFor(x => x.Classification).NotEmpty().Must(c => c is "OPERACION" or "FINANZAS" or "CONFIGURACION" or "REPORTES");
    }
}

public class CreateSecurityProfileCommandValidator : AbstractValidator<CreateSecurityProfileCommand>
{
    public CreateSecurityProfileCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ProfileCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ProfileName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.SecurityLevel).NotEmpty().Must(l => l is "ADMINISTRADOR" or "GERENCIAL" or "SUPERVISOR" or "OPERATIVO" or "AUDITOR");
    }
}

public class CreateBroadcastNoticeCommandValidator : AbstractValidator<CreateBroadcastNoticeCommand>
{
    public CreateBroadcastNoticeCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.MessageBody).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.Severity).NotEmpty().Must(s => s is "INFO" or "WARNING" or "URGENT" or "MAINTENANCE");
        RuleFor(x => x.ValidityDays).InclusiveBetween(1, 365);
    }
}

public class CreateScreenPonderationCommandValidator : AbstractValidator<CreateScreenPonderationCommand>
{
    public CreateScreenPonderationCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ScreenReference).NotEmpty().MaximumLength(150);
        RuleFor(x => x.MenuOptionName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.PonderationPoints).InclusiveBetween(1, 100);
        RuleFor(x => x.OperationalRiskLevel).NotEmpty().Must(r => r is "CRITICO" or "ALTO" or "MEDIO" or "BAJO");
    }
}

public class PasswordRecoveryRequestCommandValidator : AbstractValidator<PasswordRecoveryRequestCommand>
{
    public PasswordRecoveryRequestCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Username).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(150);
    }
}

public class AttachTrainingModulesRequestValidator : AbstractValidator<AttachTrainingModulesRequest>
{
    public AttachTrainingModulesRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es requerido.");
        RuleFor(x => x.TrainingCourseId).GreaterThan(0).WithMessage("El curso o capacitación es requerido.");
        RuleFor(x => x.SelectedModuleIds).Must(ids => ids != null && ids.Count > 0)
            .WithMessage("Debe seleccionar al menos un módulo para relacionar.");
        RuleFor(x => x.RequestedBy).MaximumLength(60);
    }
}

public class CreateTechnicalDocumentationCommandValidator : AbstractValidator<CreateTechnicalDocumentationCommand>
{
    public CreateTechnicalDocumentationCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SystemModuleId).GreaterThan(0);
        RuleFor(x => x.ModuleCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.DocumentTitle).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DocumentSummary).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.VersionNumber).NotEmpty().MaximumLength(30);
    }
}

public class RecordPageVisitCommandValidator : AbstractValidator<RecordPageVisitCommand>
{
    public RecordPageVisitCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ScreenReference).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DurationSeconds).GreaterThanOrEqualTo(0);
    }
}

public class UpdateConfigurationParameterCommandValidator : AbstractValidator<UpdateConfigurationParameterCommand>
{
    public UpdateConfigurationParameterCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ParameterKey).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ParameterValue).NotNull().MaximumLength(4000);
    }
}

public class ToggleValidationRuleCommandValidator : AbstractValidator<ToggleValidationRuleCommand>
{
    public ToggleValidationRuleCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ValidationRuleCode).NotEmpty().MaximumLength(100);
    }
}

public class CreateStatusColorCommandValidator : AbstractValidator<CreateStatusColorCommand>
{
    public CreateStatusColorCommandValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ContextCategory).NotEmpty().MaximumLength(80);
        RuleFor(x => x.StatusCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.StatusLabel).NotEmpty().MaximumLength(120);
        RuleFor(x => x.HexColorCode).NotEmpty().Matches(@"^#[0-9A-Fa-f]{6}$").WithMessage("HexColorCode debe tener formato #RRGGBB.");
        RuleFor(x => x.HexBackgroundCode).NotEmpty().Matches(@"^#[0-9A-Fa-f]{6}$").WithMessage("HexBackgroundCode debe tener formato #RRGGBB.");
        RuleFor(x => x.PriorityOrder).GreaterThanOrEqualTo(0);
    }
}
