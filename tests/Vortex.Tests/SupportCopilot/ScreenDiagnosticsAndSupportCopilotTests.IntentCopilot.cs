using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Services.SupportCopilot;
using Xunit;

namespace Vortex.Tests.SupportCopilot;

public partial class ScreenDiagnosticsAndSupportCopilotTests
{
    [Fact]
    public async Task Test13_IntentCopilot_ExplainsAssignmentScreenAndLiveMetricsInSpanish()
    {
        using var context = CreateInMemoryDbContext();
        context.Units.Add(new Unit(1, "TR-901", "3HSDJAPR2HN000001", "12ABC3", "KENWORTH", 2024, "TRACTOCAMION", 7));
        context.AssignmentOrders.Add(new AssignmentOrder(1, 7, "OA", "1001", "SENCILLO", "MTY", "GDL"));
        context.TenantBusinessRules.Add(new TenantBusinessRule
        {
            CompanyId = 7,
            RuleKey = "Tenant.OperationalProfile",
            RuleValue = "STANDARD",
            IsActive = true
        });
        context.MenuNavigationNodes.AddRange(
            new MenuNavigationNode(111, "ITM_FLEET_ASSIGNMENT_ORDERS", 110, "Assignment Orders", "Órdenes de Asignación", "FileText", "Fleet.AssignmentOrderBrowser", "/fleet/assignment-orders", 12, "Fleet", "FLEET_DISPATCH_VIEW"),
            new MenuNavigationNode(311, "ITM_BILLING_INVOICES", 310, "Freight Invoices", "Facturas de Flete & Carta Porte 3.1", "FileText", "Billing.CfdiInvoiceBrowser", "/billing/invoices", 32, "Billing", "BILLING_VIEW")
        );
        context.SystemUsers.Add(new SystemUser(
            id: 50,
            username: "qa.tester",
            email: "qa@vortex.local",
            fullName: "QA Tester",
            passwordHash: "hash",
            defaultCompanyId: 7,
            isSuperAdmin: true,
            isActive: true));
        await context.SaveChangesAsync();

        var service = new ScreenSupportCopilotService(
            context,
            new ICopilotAiProvider[] { _ruleEngine },
            _loggerMock.Object);

        var session = await service.CreateSessionAsync(
            companyId: 7,
            userId: 50,
            username: "qa.tester",
            userFullName: "QA Tester",
            new CreateSupportSessionRequestDto(
                ScreenKey: "Fleet.AssignmentOrderBrowser",
                ScreenTitle: "Fleet.AssignmentOrderBrowser",
                Subject: "¿Cómo funciona esta pantalla?",
                InitialMessage: "¿Cómo funciona esta pantalla?",
                ActiveScreenIssues: new List<ScreenFieldIssueDto>(),
                Language: "es"
            ));

        session.IsSuccess.Should().BeTrue();
        session.Value.ScreenTitle.Should().Be("Órdenes de Asignación");

        var aiReply = session.Value.Messages.Last(m => m.SenderType == "AI_COPILOT");
        aiReply.SenderDisplayName.Should().Be("Asistente Vortex");
        aiReply.MatchedRuleOrKnowledgeCode.Should().Be("SCREEN_OPERATIONAL_GUIDE");
        aiReply.MessageText.Should().Contain("Órdenes de Asignación");
        aiReply.MessageText.Should().Contain("Flujo recomendado");
        aiReply.MessageText.Should().Contain("Unidades registradas: **1**");
        aiReply.MessageText.Should().NotContain("No se detectaron errores de validación activos");

        var navTurn = await service.SendUserMessageAsync(
            companyId: 7,
            userId: 50,
            username: "qa.tester",
            userFullName: "QA Tester",
            new SendSupportMessageRequestDto(
                SessionId: session.Value.Id,
                MessageText: "Llévame a facturación",
                ScreenKey: "Fleet.AssignmentOrderBrowser",
                Language: "es"
            ));

        navTurn.IsSuccess.Should().BeTrue();
        navTurn.Value.MessageText.Should().Contain("[[NAV:Billing.CfdiInvoiceBrowser|Facturas de Flete & Carta Porte 3.1]]");

        var policyTurn = await service.SendUserMessageAsync(
            companyId: 7,
            userId: 50,
            username: "qa.tester",
            userFullName: "QA Tester",
            new SendSupportMessageRequestDto(
                SessionId: session.Value.Id,
                MessageText: "¿Qué políticas aplican en mi empresa?",
                ScreenKey: "Fleet.AssignmentOrderBrowser",
                Language: "es"
            ));

        policyTurn.IsSuccess.Should().BeTrue();
        policyTurn.Value.MessageText.Should().Contain("Perfil operativo de la empresa");
    }

    [Fact]
    public async Task Test14_SupportEscalation_CrossCompanyPlatformQueueShowsClaimAndExecutiveReplyForUser()
    {
        using var context = CreateInMemoryDbContext();
        var service = new ScreenSupportCopilotService(
            context,
            new ICopilotAiProvider[] { _ruleEngine },
            _loggerMock.Object);

        const int qaCompanyId = 1;
        // 1. qa.tester (Empresa origen) inicia y escala sesión a soporte humano
        var created = await service.CreateSessionAsync(
            companyId: qaCompanyId,
            userId: 11,
            username: "qa.tester",
            userFullName: "Evaluador de Calidad Universal",
            new CreateSupportSessionRequestDto(
                ScreenKey: "Fleet.AssignmentOrderBrowser",
                ScreenTitle: "Órdenes de Asignación",
                Subject: "Duda en despacho",
                InitialMessage: "Necesito hablar con un ejecutivo de soporte",
                Language: "es"));

        created.IsSuccess.Should().BeTrue();
        created.Value.Status.Should().Be("ESCALATED_PENDING");

        // 2. admin consulta cola global (companyId = 0 para SuperAdmin) aunque su empresa default sea distinta
        var globalQueue = await service.GetCompanySupportQueueAsync(companyId: 0, status: "ALL");
        globalQueue.IsSuccess.Should().BeTrue();
        globalQueue.Value.Should().ContainSingle(s => s.Id == created.Value.Id && s.CompanyId == qaCompanyId && s.Status == "ESCALATED_PENDING");

        // 3. admin toma la sesión e interactúa en la empresa original de qa.tester
        var claimed = await service.ClaimSessionAsExecutiveAsync(companyId: 0, executiveUserId: 1, executiveName: "admin", sessionId: created.Value.Id);
        claimed.IsSuccess.Should().BeTrue();
        claimed.Value.Status.Should().Be("EXECUTIVE_ACTIVE");

        var replied = await service.SendExecutiveReplyAsync(
            companyId: 0,
            executiveUserId: 1,
            executiveName: "admin",
            new ExecutiveReplyRequestDto(created.Value.Id, "Listo, ya validamos tu orden.", MarkAsResolved: false));
        replied.IsSuccess.Should().BeTrue();
        replied.Value.CompanyId.Should().Be(qaCompanyId);

        // 4. qa.tester vuelve a consultar sus sesiones en su empresa y recibe la respuesta en vivo de admin
        var qaSessions = await service.GetUserSessionsAsync(companyId: qaCompanyId, userId: 11);
        qaSessions.IsSuccess.Should().BeTrue();
        qaSessions.Value.Should().ContainSingle(s =>
            s.Id == created.Value.Id &&
            s.Status == "EXECUTIVE_ACTIVE" &&
            s.Messages.Any(m => m.SenderType == "HUMAN_EXECUTIVE" && m.MessageText.Contains("ya validamos tu orden")));
    }
}
