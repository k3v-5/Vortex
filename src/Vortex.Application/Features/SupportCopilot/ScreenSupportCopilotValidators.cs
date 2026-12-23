using System.Collections.Generic;
using FluentValidation;

namespace Vortex.Application.Features.SupportCopilot;

public class CreateSupportSessionRequestValidator : AbstractValidator<CreateSupportSessionRequestDto>
{
    public CreateSupportSessionRequestValidator()
    {
        RuleFor(x => x.ScreenKey)
            .NotEmpty().WithMessage("ScreenKey is required.");

        RuleFor(x => x.Subject)
            .NotEmpty().WithMessage("Subject is required.")
            .MaximumLength(300).WithMessage("Subject cannot exceed 300 characters.");

        RuleFor(x => x.InitialMessage)
            .NotEmpty().WithMessage("Initial message is required.");
    }
}

public class SendSupportMessageRequestValidator : AbstractValidator<SendSupportMessageRequestDto>
{
    public SendSupportMessageRequestValidator()
    {
        RuleFor(x => x.SessionId)
            .GreaterThan(0).WithMessage("SessionId must be greater than 0.");

        RuleFor(x => x.MessageText)
            .NotEmpty().WithMessage("Message text cannot be empty.");

        RuleFor(x => x.ScreenKey)
            .NotEmpty().WithMessage("ScreenKey is required.");
    }
}

public class EscalateSupportSessionRequestValidator : AbstractValidator<EscalateSupportSessionRequestDto>
{
    public EscalateSupportSessionRequestValidator()
    {
        RuleFor(x => x.SessionId)
            .GreaterThan(0).WithMessage("SessionId must be greater than 0.");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Escalation reason is required.")
            .MaximumLength(500).WithMessage("Reason cannot exceed 500 characters.");
    }
}

public class SubmitUserSupportFeedbackRequestValidator : AbstractValidator<SubmitUserSupportFeedbackRequestDto>
{
    public SubmitUserSupportFeedbackRequestValidator()
    {
        RuleFor(x => x.SessionId)
            .GreaterThan(0).WithMessage("SessionId must be greater than 0.");

        When(x => x.SessionCsatRating.HasValue, () =>
        {
            RuleFor(x => x.SessionCsatRating!.Value)
                .InclusiveBetween(1, 5)
                .WithMessage("CSAT rating must be an integer between 1 and 5.");
        });
    }
}

public class SubmitCompanyLlmAuditRequestValidator : AbstractValidator<SubmitCompanyLlmAuditRequestDto>
{
    private static readonly HashSet<string> ValidTags = new()
    {
        "ACCURATE",
        "MISSING_CONTEXT",
        "RULE_MISINTERPRETED",
        "HALLUCINATION",
        "PROPERLY_ESCALATED"
    };

    public SubmitCompanyLlmAuditRequestValidator()
    {
        RuleFor(x => x.SessionId)
            .GreaterThan(0).WithMessage("SessionId must be greater than 0.");

        RuleFor(x => x.LlmQualityRating)
            .InclusiveBetween(1, 5)
            .WithMessage("LLM quality rating must be an integer between 1 and 5.");

        RuleFor(x => x.EvaluationTag)
            .NotEmpty().WithMessage("Evaluation tag is required.")
            .Must(tag => ValidTags.Contains(tag))
            .WithMessage("Evaluation tag must be one of: ACCURATE, MISSING_CONTEXT, RULE_MISINTERPRETED, HALLUCINATION, PROPERLY_ESCALATED.");

        When(x => !string.IsNullOrWhiteSpace(x.CorrectedOfficialAnswer), () =>
        {
            RuleFor(x => x.CorrectedOfficialAnswer!)
                .MaximumLength(2400)
                .WithMessage("CorrectedOfficialAnswer cannot exceed 2400 characters.");
        });

        When(x => !string.IsNullOrWhiteSpace(x.CorrectedOfficialAnswerEs), () =>
        {
            RuleFor(x => x.CorrectedOfficialAnswerEs!)
                .MaximumLength(2400)
                .WithMessage("CorrectedOfficialAnswerEs cannot exceed 2400 characters.");
        });

        When(x => !string.IsNullOrWhiteSpace(x.CorrectedOfficialAnswerEn), () =>
        {
            RuleFor(x => x.CorrectedOfficialAnswerEn!)
                .MaximumLength(2400)
                .WithMessage("CorrectedOfficialAnswerEn cannot exceed 2400 characters.");
        });
    }
}

public class ExecutiveReplyRequestValidator : AbstractValidator<ExecutiveReplyRequestDto>
{
    public ExecutiveReplyRequestValidator()
    {
        RuleFor(x => x.SessionId)
            .GreaterThan(0).WithMessage("SessionId must be greater than 0.");

        RuleFor(x => x.MessageText)
            .NotEmpty().WithMessage("Reply message cannot be empty.");
    }
}

public class TenantCopilotSettingsValidator : AbstractValidator<TenantCopilotSettingsDto>
{
    public TenantCopilotSettingsValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("CompanyId must be greater than 0.");

        RuleFor(x => x.ActiveProvider)
            .NotEmpty().WithMessage("Active provider is required.")
            .Must(CopilotProviders.IsAllowed)
            .WithMessage($"ActiveProvider must be one of: {string.Join(", ", CopilotProviders.AllowedProviderKeys)}.");

        When(x => !string.IsNullOrWhiteSpace(x.EndpointUrl), () =>
        {
            RuleFor(x => x.EndpointUrl!)
                .Must(url => Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)
                    && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                .WithMessage("EndpointUrl must be a valid HTTP or HTTPS URL.");
        });

        RuleFor(x => x.ConfidenceThreshold)
            .InclusiveBetween(0.10m, 1.00m)
            .WithMessage("ConfidenceThreshold must be between 0.10 and 1.00.");

        RuleFor(x => x.MaxAiTurnsBeforeEscalation)
            .InclusiveBetween(1, 20)
            .WithMessage("MaxAiTurnsBeforeEscalation must be between 1 and 20.");
    }
}
