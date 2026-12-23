using System;
using System.Collections.Generic;
using FluentValidation;
using Vortex.Application.Features.ScreenControl.DTOs;

namespace Vortex.Application.Features.ScreenControl.Validators;

public static class VisualGuideAllowedValues
{
    public static readonly HashSet<string> ApprovalStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "DRAFT", "APPROVED", "ARCHIVED"
    };
}

public class UpsertVisualGuideRequestValidator : AbstractValidator<UpsertVisualGuideRequest>
{
    public UpsertVisualGuideRequestValidator()
    {
        RuleFor(x => x.GuideCode).NotEmpty().MaximumLength(100);
        RuleFor(x => x.TitleEs).NotEmpty().MaximumLength(180);
        RuleFor(x => x.TitleEn).NotEmpty().MaximumLength(180);
        RuleFor(x => x.SummaryEs).NotEmpty().MaximumLength(600);
        RuleFor(x => x.ViewportWidth).InclusiveBetween(320, 4096);
        RuleFor(x => x.ViewportHeight).InclusiveBetween(240, 4096);
        RuleFor(x => x.ApprovalStatus)
            .Must(s => string.IsNullOrWhiteSpace(s) || VisualGuideAllowedValues.ApprovalStatuses.Contains(s))
            .WithMessage("ApprovalStatus debe ser DRAFT, APPROVED o ARCHIVED.");

        RuleForEach(x => x.Steps).ChildRules(step =>
        {
            step.RuleFor(s => s.StepOrder).GreaterThan(0);
            step.RuleFor(s => s.DomTargetId).NotEmpty().MaximumLength(140);
            step.RuleFor(s => s.TitleEs).NotEmpty().MaximumLength(160);
            step.RuleFor(s => s.HotspotXPercent).InclusiveBetween(0m, 100m);
            step.RuleFor(s => s.HotspotYPercent).InclusiveBetween(0m, 100m);
            step.RuleFor(s => s.HotspotWidthPercent).InclusiveBetween(0m, 100m);
            step.RuleFor(s => s.HotspotHeightPercent).InclusiveBetween(0m, 100m);
            step.RuleFor(s => s.SensitivityLevel)
                .Must(v => ScreenControlAllowedValues.SensitivityLevels.Contains(v))
                .WithMessage("SensitivityLevel inválido en paso de guía visual.");
        });
    }
}

public class ApproveVisualGuideRequestValidator : AbstractValidator<ApproveVisualGuideRequest>
{
    public ApproveVisualGuideRequestValidator()
    {
        RuleFor(x => x.ApprovalStatus)
            .NotEmpty()
            .Must(v => VisualGuideAllowedValues.ApprovalStatuses.Contains(v))
            .WithMessage("ApprovalStatus debe ser DRAFT, APPROVED o ARCHIVED.");
    }
}
