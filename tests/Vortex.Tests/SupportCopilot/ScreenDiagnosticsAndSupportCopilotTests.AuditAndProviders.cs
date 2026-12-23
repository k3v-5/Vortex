using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services.SupportCopilot;
using Xunit;

namespace Vortex.Tests.SupportCopilot;

public partial class ScreenDiagnosticsAndSupportCopilotTests
{
    [Fact]
    public async Task Test07_SubmitUserFeedbackAsync_UpdatesSessionCsatAndMessageHelpfulness()
    {
        using var context = CreateInMemoryDbContext();
        var service = new ScreenSupportCopilotService(
            context,
            new ICopilotAiProvider[] { _ruleEngine },
            _loggerMock.Object);

        var sessionResult = await service.CreateSessionAsync(
            companyId: 1,
            userId: 5,
            username: "carlos.admin",
            userFullName: "Carlos Admin",
            new CreateSupportSessionRequestDto(
                ScreenKey: "SCR_TIRE_TRACKING",
                ScreenTitle: "Tire Tracking",
                Subject: "Tire pressure reading issue",
                InitialMessage: "Tire pressure field validation error.",
                ActiveScreenIssues: new List<ScreenFieldIssueDto>()
            ));

        int sessionId = sessionResult.Value.Id;
        int aiMessageId = sessionResult.Value.Messages.First(m => m.SenderType == "AI_COPILOT").Id;

        var feedbackResult = await service.SubmitUserFeedbackAsync(
            companyId: 1,
            userId: 5,
            new SubmitUserSupportFeedbackRequestDto(
                SessionId: sessionId,
                MessageId: aiMessageId,
                IsHelpfulByUser: true,
                UserReactionNote: "Quick answer",
                SessionCsatRating: 5,
                SessionFeedbackComment: "Very helpful guidance on tire pressure limits."
            ));

        feedbackResult.IsSuccess.Should().BeTrue();

        var updatedSession = await context.SupportChatSessions.FindAsync(sessionId);
        updatedSession.Should().NotBeNull();
        updatedSession!.UserCsatRating.Should().Be(5);
        updatedSession.UserFeedbackComment.Should().Be("Very helpful guidance on tire pressure limits.");

        var updatedMessage = await context.SupportChatMessages.FindAsync(aiMessageId);
        updatedMessage.Should().NotBeNull();
        updatedMessage!.IsHelpfulByUser.Should().BeTrue();
    }

    [Fact]
    public async Task Test08_SubmitCompanyLlmAuditAsync_RecordsTechnicalGrade()
    {
        using var context = CreateInMemoryDbContext();
        var service = new ScreenSupportCopilotService(
            context,
            new ICopilotAiProvider[] { _ruleEngine },
            _loggerMock.Object);

        var sessionResult = await service.CreateSessionAsync(
            companyId: 1,
            userId: 5,
            username: "carlos.admin",
            userFullName: "Carlos Admin",
            new CreateSupportSessionRequestDto(
                ScreenKey: "SCR_PAYROLL_IMSS",
                ScreenTitle: "IMSS Affiliation",
                Subject: "NSS validation failure",
                InitialMessage: "Why is the NSS field showing invalid length?",
                ActiveScreenIssues: new List<ScreenFieldIssueDto>()
            ));

        int sessionId = sessionResult.Value.Id;

        var auditResult = await service.SubmitCompanyLlmAuditAsync(
            companyId: 1,
            executiveUserId: 99,
            new SubmitCompanyLlmAuditRequestDto(
                SessionId: sessionId,
                MessageId: null,
                LlmQualityRating: 4,
                EvaluationTag: "ACCURATE",
                AuditNotes: "The copilot correctly indicated that NSS requires exactly 11 digits.",
                QuestionPattern: null,
                CorrectedOfficialAnswer: null
            ));

        auditResult.IsSuccess.Should().BeTrue();

        var sessionInDb = await context.SupportChatSessions.FindAsync(sessionId);
        sessionInDb.Should().NotBeNull();
        sessionInDb!.CompanyLlmQualityRating.Should().Be(4);
        sessionInDb.CompanyLlmEvaluationTag.Should().Be("ACCURATE");
        sessionInDb.AuditedByExecutiveUserId.Should().Be(99);
        sessionInDb.CompanyAuditedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task Test09_ContinuousLearning_CreatesKnowledgeEntryFromOfficialAnswer()
    {
        using var context = CreateInMemoryDbContext();
        var service = new ScreenSupportCopilotService(
            context,
            new ICopilotAiProvider[] { _ruleEngine },
            _loggerMock.Object);

        var sessionResult = await service.CreateSessionAsync(
            companyId: 1,
            userId: 5,
            username: "carlos.admin",
            userFullName: "Carlos Admin",
            new CreateSupportSessionRequestDto(
                ScreenKey: "SCR_CUSTOMS_PEDIMENTO",
                ScreenTitle: "Customs Pedimento Entry",
                Subject: "Error code 404 in customs broker validation",
                InitialMessage: "Pedimento validation failed with code 404.",
                ActiveScreenIssues: new List<ScreenFieldIssueDto>()
            ));

        int sessionId = sessionResult.Value.Id;

        var auditResult = await service.SubmitCompanyLlmAuditAsync(
            companyId: 1,
            executiveUserId: 99,
            new SubmitCompanyLlmAuditRequestDto(
                SessionId: sessionId,
                MessageId: null,
                LlmQualityRating: 2,
                EvaluationTag: "MISSING_CONTEXT",
                AuditNotes: "The copilot did not know the SAT customs broker identifier rules.",
                QuestionPattern: "pedimento error 404",
                CorrectedOfficialAnswer: "For pedimento broker code 404, verify the 4-digit patent number registered with SAT VUCEM."
            ));

        auditResult.IsSuccess.Should().BeTrue();

        // Verify continuous learning: a new knowledge entry must be persisted in Master.ScreenKnowledgeEntries
        var learnedEntry = await context.ScreenKnowledgeEntries
            .FirstOrDefaultAsync(k => k.ScreenKey == "SCR_CUSTOMS_PEDIMENTO");

        learnedEntry.Should().NotBeNull();
        learnedEntry!.OfficialGuidanceEn.Should().Contain("SAT VUCEM");
        learnedEntry.IsActive.Should().BeTrue();
        learnedEntry.IsCompanyVerifiedOverride.Should().BeTrue();
    }

    [Fact]
    public void Test10_FluentValidation_EnforcesDataIntegrityRules()
    {
        // 1. CreateSupportSessionRequestValidator
        var createValidator = new CreateSupportSessionRequestValidator();
        var invalidCreate = new CreateSupportSessionRequestDto(
            ScreenKey: "",
            ScreenTitle: "",
            Subject: "",
            InitialMessage: ""
        );
        var createValidation = createValidator.Validate(invalidCreate);
        createValidation.IsValid.Should().BeFalse();
        createValidation.Errors.Should().Contain(e => e.PropertyName == "ScreenKey");
        createValidation.Errors.Should().Contain(e => e.PropertyName == "Subject");
        createValidation.Errors.Should().Contain(e => e.PropertyName == "InitialMessage");

        // 2. SubmitUserSupportFeedbackRequestValidator
        var feedbackValidator = new SubmitUserSupportFeedbackRequestValidator();
        var invalidFeedback = new SubmitUserSupportFeedbackRequestDto(
            SessionId: 0,
            MessageId: null,
            IsHelpfulByUser: null,
            UserReactionNote: null,
            SessionCsatRating: 7, // Out of 1..5 range
            SessionFeedbackComment: null
        );
        var feedbackValidation = feedbackValidator.Validate(invalidFeedback);
        feedbackValidation.IsValid.Should().BeFalse();
        feedbackValidation.Errors.Should().Contain(e => e.PropertyName == "SessionId");
        feedbackValidation.Errors.Should().Contain(e => e.PropertyName.StartsWith("SessionCsatRating"));

        // 3. SubmitCompanyLlmAuditRequestValidator
        var auditValidator = new SubmitCompanyLlmAuditRequestValidator();
        var invalidAudit = new SubmitCompanyLlmAuditRequestDto(
            SessionId: -1,
            MessageId: null,
            LlmQualityRating: 0,
            EvaluationTag: "INVALID_TAG_NAME",
            AuditNotes: null,
            QuestionPattern: null,
            CorrectedOfficialAnswer: null
        );
        var auditValidation = auditValidator.Validate(invalidAudit);
        auditValidation.IsValid.Should().BeFalse();
        auditValidation.Errors.Should().Contain(e => e.PropertyName == "LlmQualityRating");
        auditValidation.Errors.Should().Contain(e => e.PropertyName == "EvaluationTag");
    }

    [Fact]
    public async Task Test11_RuleAwareDiagnosticAiProvider_ProducesStructuredDeterministicAdvice()
    {
        var context = new CopilotPromptContext(
            CompanyId: 1,
            UserId: 10,
            Username: "carlos.admin",
            ScreenKey: "SCR_BILLING_INVOICE",
            ScreenTitle: "Billing Invoices",
            UserPrompt: "Why is the tax ID rejecting my customer?",
            ActiveScreenErrors: new List<ScreenFieldIssueDto>
            {
                new("customerRfc", "Customer RFC", "FORMAT", "ERR_RFC_FORMAT", "ERROR", "RFC must be valid SAT tax format.", "XAXX010101000")
            },
            ActiveUserPermissions: new List<string> { "View", "Create", "Update" },
            MatchingKnowledgeEntries: new List<ScreenKnowledgeDto>
            {
                new(1, 1, "SCR_BILLING_INVOICE", "Billing", "RFC_VALIDATION", "RFC Format Rules", "Moral persons have 12 characters, physical persons have 13.", new[] { "customerRfc" }, new[] { "Check RFC length" }, true)
            },
            TenantBusinessRules: new List<string> { "CFDI 4.0 validation is strictly enforced" },
            SystemPromptTemplate: "You are Vortex ERP Copilot."
        );

        var reply = await _ruleEngine.GenerateResponseAsync(context);

        reply.IsAvailable.Should().BeTrue();
        reply.ProviderKey.Should().Be("LOCAL_RULE_ENGINE");
        reply.ReplyText.Should().NotBeNullOrWhiteSpace();
        reply.ReplyText.Should().Contain("customerRfc");
        reply.ReplyText.Should().Contain("Moral persons have 12 characters");
        reply.ConfidenceScore.Should().BeGreaterThan(0.70m);
    }

    [Fact]
    public async Task Test12_OpenAiCompatibleCopilotProvider_GracefullyFallsBackWhenOffline()
    {
        var emptyConfig = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            { "Copilot:EndpointUrl", "" }, // No endpoint configured
            { "Copilot:ApiKey", "" }
        }).Build();

        var openAiProvider = new OpenAiCompatibleCopilotProvider(
            new HttpClient(),
            emptyConfig,
            _openAiLoggerMock.Object);

        var context = new CopilotPromptContext(
            CompanyId: 1,
            UserId: 10,
            Username: "carlos.admin",
            ScreenKey: "SCR_EXPENSE_VOUCHER",
            ScreenTitle: "Expense Vouchers",
            UserPrompt: "What is the maximum allowed cash voucher amount?",
            ActiveScreenErrors: new List<ScreenFieldIssueDto>(),
            ActiveUserPermissions: new List<string> { "View" },
            MatchingKnowledgeEntries: new List<ScreenKnowledgeDto>(),
            TenantBusinessRules: new List<string>(),
            SystemPromptTemplate: "You are Vortex ERP Copilot."
        );

        var reply = await openAiProvider.GenerateResponseAsync(context);

        // When external API is not configured or offline, it must return IsAvailable = false
        // allowing the orchestrator to fall back immediately to the deterministic local rule engine
        reply.IsAvailable.Should().BeFalse();
        reply.ProviderKey.Should().Be("OPENAI_COMPATIBLE");
        reply.RecommendExecutiveEscalation.Should().BeTrue();
    }
}
