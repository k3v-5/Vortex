using System;
using System.Collections.Generic;
using FluentValidation;
using Vortex.Application.Features.ScreenControl.DTOs;

namespace Vortex.Application.Features.ScreenControl.Validators;

public static class ScreenControlAllowedValues
{
    public static readonly HashSet<string> SensitivityLevels = new(StringComparer.OrdinalIgnoreCase)
    {
        "PUBLIC", "INTERNAL", "PII", "RESTRICTED"
    };

    public static readonly HashSet<string> RbacActions = new(StringComparer.OrdinalIgnoreCase)
    {
        "VIEW", "CREATE", "UPDATE", "DELETE", "EXPORT", "EXECUTE"
    };

    public static readonly HashSet<string> LlmModes = new(StringComparer.OrdinalIgnoreCase)
    {
        "LOCAL_RULE_ONLY", "LOCAL_LLM", "CLOUD_HYBRID"
    };
}

public class UpsertScreenManifestRequestValidator : AbstractValidator<UpsertScreenManifestRequest>
{
    public UpsertScreenManifestRequestValidator()
    {
        RuleFor(x => x.ModuleCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.RoutePath).NotEmpty().MaximumLength(160);
        RuleFor(x => x.TitleEs).NotEmpty().MaximumLength(180);
        RuleFor(x => x.TitleEn).NotEmpty().MaximumLength(180);
        RuleFor(x => x.PurposeEs).NotEmpty().MaximumLength(600);
        RuleFor(x => x.PurposeEn).NotEmpty().MaximumLength(600);
        RuleFor(x => x.RequiredPermission).NotEmpty().MaximumLength(120);
        RuleFor(x => x.MinSensitivityLevel)
            .NotEmpty()
            .Must(v => ScreenControlAllowedValues.SensitivityLevels.Contains(v))
            .WithMessage("MinSensitivityLevel debe ser PUBLIC, INTERNAL, PII o RESTRICTED.");
        RuleFor(x => x.Version).NotEmpty().MaximumLength(24);

        RuleForEach(x => x.Fields).ChildRules(field =>
        {
            field.RuleFor(f => f.FieldKey).NotEmpty().MaximumLength(100);
            field.RuleFor(f => f.DomTargetId).NotEmpty().MaximumLength(140);
            field.RuleFor(f => f.LabelEs).NotEmpty().MaximumLength(160);
            field.RuleFor(f => f.SensitivityLevel)
                .Must(v => ScreenControlAllowedValues.SensitivityLevels.Contains(v))
                .WithMessage("SensitivityLevel inválido en especificación de campo.");
        });

        RuleForEach(x => x.Actions).ChildRules(act =>
        {
            act.RuleFor(a => a.ActionKey).NotEmpty().MaximumLength(100);
            act.RuleFor(a => a.DomTargetId).NotEmpty().MaximumLength(140);
            act.RuleFor(a => a.RequiredRbacAction)
                .Must(v => ScreenControlAllowedValues.RbacActions.Contains(v))
                .WithMessage("RequiredRbacAction debe ser VIEW, CREATE, UPDATE, DELETE, EXPORT o EXECUTE.");
        });
    }
}

public class UpsertTenantFeatureFlagRequestValidator : AbstractValidator<UpsertTenantFeatureFlagRequest>
{
    public UpsertTenantFeatureFlagRequestValidator()
    {
        RuleFor(x => x.FlagValue).NotNull().MaximumLength(200);
        RuleFor(x => x.Scope)
            .Must(s => string.IsNullOrWhiteSpace(s) ||
                       s.Equals("GLOBAL", StringComparison.OrdinalIgnoreCase) ||
                       s.Equals("TENANT", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Scope debe ser GLOBAL o TENANT.");
    }
}
