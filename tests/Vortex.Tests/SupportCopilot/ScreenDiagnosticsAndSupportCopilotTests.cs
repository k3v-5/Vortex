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
    private readonly Mock<ILogger<ScreenSupportCopilotService>> _loggerMock = new();
    private readonly Mock<ILogger<OpenAiCompatibleCopilotProvider>> _openAiLoggerMock = new();
    private readonly RuleAwareDiagnosticAiProvider _ruleEngine = new();

    private VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new VortexDbContext(options);
    }

    [Fact]
    public async Task Test01_EvaluateScreenDiagnostics_RecordsIssuesSuccessfully()
    {
        using var context = CreateInMemoryDbContext();
        var service = new ScreenSupportCopilotService(
            context,
            new ICopilotAiProvider[] { _ruleEngine },
            _loggerMock.Object);

        var request = new EvaluateScreenDiagnosticsRequestDto(
            ScreenKey: "SCR_PROCUREMENT_ORDER",
            ScreenTitle: "Procurement Orders",
            Issues: new List<ScreenFieldIssueDto>
            {
                new("vendorRfc", "Vendor RFC", "TAX_RFC", "ERR_RFC_FORMAT", "ERROR", "RFC must match SAT regex.", "XAXX010101000")
            },
            RecordTelemetry: true
        );

        var result = await service.EvaluateScreenDiagnosticsAsync(companyId: 1, userId: 10, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.ScreenKey.Should().Be("SCR_PROCUREMENT_ORDER");
        result.Value.ErrorCount.Should().Be(1);
        result.Value.IsReadyForSubmission.Should().BeFalse();

        var recorded = await context.ScreenValidationTelemetries.FirstOrDefaultAsync();
        recorded.Should().NotBeNull();
        recorded!.ScreenKey.Should().Be("SCR_PROCUREMENT_ORDER");
        recorded.FieldName.Should().Be("vendorRfc");
        recorded.ErrorCode.Should().Be("ERR_RFC_FORMAT");
    }

    [Fact]
    public async Task Test02_EvaluateScreenDiagnostics_PassesWhenNoIssues()
    {
        using var context = CreateInMemoryDbContext();
        var service = new ScreenSupportCopilotService(
            context,
            new ICopilotAiProvider[] { _ruleEngine },
            _loggerMock.Object);

        var request = new EvaluateScreenDiagnosticsRequestDto(
            ScreenKey: "SCR_BILLING_INVOICE",
            ScreenTitle: "Billing Invoices",
            Issues: new List<ScreenFieldIssueDto>(),
            RecordTelemetry: true
        );

        var result = await service.EvaluateScreenDiagnosticsAsync(companyId: 1, userId: 10, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.IsReadyForSubmission.Should().BeTrue();
        result.Value.ErrorCount.Should().Be(0);
        result.Value.WarningCount.Should().Be(0);
    }

    [Fact]
    public async Task Test03_GetScreenKnowledge_ReturnsCuratedArticles()
    {
        using var context = CreateInMemoryDbContext();
        var service = new ScreenSupportCopilotService(
            context,
            new ICopilotAiProvider[] { _ruleEngine },
            _loggerMock.Object);

        context.ScreenKnowledgeEntries.AddRange(
            new ScreenKnowledgeEntry
            {
                CompanyId = 1,
                ScreenKey = "SCR_FLEET_DISPATCH",
                Domain = "Fleet",
                TopicCode = "VEHICLE_ASSIGNMENT",
                QuestionPattern = "How to assign trucks",
                OfficialGuidanceEn = "Select available vehicle from grid.",
                IsActive = true
            },
            new ScreenKnowledgeEntry
            {
                CompanyId = 1,
                ScreenKey = "SCR_FLEET_DISPATCH",
                Domain = "Fleet",
                TopicCode = "GPS_LOCK",
                QuestionPattern = "GPS Lock Error",
                OfficialGuidanceEn = "Check vehicle transponder connection.",
                IsActive = true
            },
            new ScreenKnowledgeEntry
            {
                CompanyId = 1,
                ScreenKey = "SCR_PAYROLL_MASTER",
                Domain = "Payroll",
                TopicCode = "IMSS_CALC",
                QuestionPattern = "IMSS Quote",
                OfficialGuidanceEn = "Review SBC calculation parameters.",
                IsActive = true
            }
        );
        await context.SaveChangesAsync();

        var result = await service.GetScreenKnowledgeAsync(companyId: 1, screenKey: "SCR_FLEET_DISPATCH");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
        result.Value.All(k => k.ScreenKey == "SCR_FLEET_DISPATCH").Should().BeTrue();
    }

    [Fact]
    public async Task Test04_CreateSessionAsync_CreatesSessionAndGeneratesFirstAiTurn()
    {
        using var context = CreateInMemoryDbContext();
        var service = new ScreenSupportCopilotService(
            context,
            new ICopilotAiProvider[] { _ruleEngine },
            _loggerMock.Object);

        var request = new CreateSupportSessionRequestDto(
            ScreenKey: "SCR_BENEFICIARY_MASTER",
            ScreenTitle: "Beneficiaries Master",
            Subject: "How to validate CLABE account",
            InitialMessage: "The system is saying my bank CLABE is missing 2 digits.",
            ActiveScreenIssues: new List<ScreenFieldIssueDto>
            {
                new("clabeNumber", "Bank CLABE Account", "FORMAT", "ERR_CLABE_LENGTH", "ERROR", "CLABE must have exactly 18 numeric digits.", "1234567890")
            }
        );

        var result = await service.CreateSessionAsync(
            companyId: 1,
            userId: 5,
            username: "carlos.admin",
            userFullName: "Carlos Admin",
            request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.ScreenKey.Should().Be("SCR_BENEFICIARY_MASTER");
        result.Value.Status.Should().Be("AI_ACTIVE");
        result.Value.Messages.Should().HaveCount(2); // Initial user turn + AI assistant reply

        var userMsg = result.Value.Messages.First();
        userMsg.SenderType.Should().Be("USER");
        userMsg.MessageText.Should().Contain("bank CLABE");

        var aiMsg = result.Value.Messages.Last();
        aiMsg.SenderType.Should().Be("AI_COPILOT");
        aiMsg.MessageText.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Test05_SendUserMessageAsync_AppendsUserAndAiTurns()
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
                ScreenKey: "SCR_ORDER_ENTRY",
                ScreenTitle: "Order Entry",
                Subject: "Missing customer address",
                InitialMessage: "Customer address is red.",
                ActiveScreenIssues: new List<ScreenFieldIssueDto>()
            ));

        int sessionId = sessionResult.Value.Id;

        var replyResult = await service.SendUserMessageAsync(
            companyId: 1,
            userId: 5,
            username: "carlos.admin",
            userFullName: "Carlos Admin",
            new SendSupportMessageRequestDto(
                SessionId: sessionId,
                MessageText: "What postal code format does SAT accept?",
                ScreenKey: "SCR_ORDER_ENTRY",
                ActiveScreenIssues: new List<ScreenFieldIssueDto>()
            ));

        replyResult.IsSuccess.Should().BeTrue();

        var refreshedSession = await service.GetSessionByIdAsync(companyId: 1, sessionId: sessionId);
        refreshedSession.IsSuccess.Should().BeTrue();
        refreshedSession.Value.Messages.Should().HaveCount(4); // 2 user turns + 2 AI turns
    }

    [Fact]
    public async Task Test06_EscalateSessionToExecutiveAsync_ChangesStatusToEscalated()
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
                ScreenKey: "SCR_TRIP_DISPATCH",
                ScreenTitle: "Trip Dispatch",
                Subject: "Complex customs seal mismatch",
                InitialMessage: "I need direct human intervention from an operations executive.",
                ActiveScreenIssues: new List<ScreenFieldIssueDto>()
            ));

        int sessionId = sessionResult.Value.Id;

        var escalateResult = await service.EscalateSessionToExecutiveAsync(
            companyId: 1,
            userId: 5,
            new EscalateSupportSessionRequestDto(
                SessionId: sessionId,
                Reason: "User requested immediate transfer to support executive.",
                ActiveScreenIssues: new List<ScreenFieldIssueDto>(),
                Language: "en"
            ));

        escalateResult.IsSuccess.Should().BeTrue();
        escalateResult.Value.Status.Should().Be("ESCALATED_PENDING");
        escalateResult.Value.CurrentTier.Should().Be("TIER3_HUMAN_EXECUTIVE");
        escalateResult.Value.EscalatedAtUtc.Should().NotBeNull();
        escalateResult.Value.EscalationReason.Should().Contain("immediate transfer");

        escalateResult.Value.Messages.Any(m => m.SenderType == "SYSTEM_HANDOFF" && m.MessageText.Contains("escalated")).Should().BeTrue();
    }
}
