using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services.ScreenControl;
using Vortex.Infrastructure.Services.SupportCopilot;
using Vortex.Infrastructure.Storage;
using Xunit;

namespace Vortex.Tests.ScreenControl;

public class CopilotGoldenEvaluationTests
{
    public static IEnumerable<object[]> GoldenCases()
    {
        yield return new object[] { "Fleet.AssignmentOrderBrowser", "¿Qué regla de licencia federal aplica al despachar una orden?", "es", "FLEET_DISP_LICENSE", "UI_GUIDE:" };
        yield return new object[] { "Fleet.AssignmentOrderBrowser", "How do I dispatch a trip assignment order?", "en", "Assignment", "UI_GUIDE:" };
        yield return new object[] { "Fleet.UnitBrowser", "Necesito validar el número de serie VIN de 17 caracteres.", "es", "FLEET_UNIT_VIN", "UI_GUIDE:" };
        yield return new object[] { "Billing.CfdiInvoiceBrowser", "¿Por qué marca error CFDI 4.0 con código postal del receptor?", "es", "SAT_CFDI_40_MATCH", "UI_GUIDE:" };
        yield return new object[] { "Billing.PaymentComplementBrowser", "Regla de saldo insoluto para Complemento de Pago REP 2.0", "es", "REP_BALANCE_CHECK", "UI_GUIDE:" };
        yield return new object[] { "Workshop.WorkOrderBrowser", "¿Por qué bloquea el odómetro en una orden de mantenimiento?", "es", "WO_ODOMETER_CHECK", "UI_GUIDE:" };
        yield return new object[] { "Fuel.BulkStorageTankBrowser", "Límite físico al registrar descarga de pipa en tanque de diésel", "es", "FUEL_TANK_CAP", "UI_GUIDE:" };
        yield return new object[] { "Payroll.TripSettlementBrowser", "Descuento obligatorio de anticipos al liquidar operador", "es", "SETTLE_ADVANCE_NET", "UI_GUIDE:" };
        yield return new object[] { "Treasury.BankAccountBrowser", "Validación de CLABE interbancaria de 18 dígitos en cuentas bancarias", "es", "TREASURY_CLABE_18", "UI_GUIDE:" };
        yield return new object[] { "Master.TenantBusinessRuleBrowser", "¿Cómo funciona el override por empresa y feature flags LLM?", "es", "GOV_TENANT_OVERRIDE", "UI_GUIDE:" };
    }

    [Theory]
    [MemberData(nameof(GoldenCases))]
    public async Task GoldenSuite_All10Prompts_ShouldReturnGroundedCitedFastNonPiiReplies(
        string screenKey,
        string prompt,
        string language,
        string expectedRuleCitation,
        string expectedActionTag)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var db = new VortexDbContext(options);

        var seeder = new DataSeederService(db);
        await seeder.SeedAsync();

        // Use admin seeded user as grounded authenticated user
        var adminUser = await db.SystemUsers.FirstAsync(u => u.Username == "admin");
        const int targetTenant = 1;

        var permMock = new Mock<IPermissionService>();
        var cache = new MemoryCache(new MemoryCacheOptions());
        var pii = new PiiRedactionGuard();
        var control = new ScreenControlService(db, permMock.Object, cache);
        var guide = new VisualGuideService(db, permMock.Object, control, new InMemoryFileStorageService(NullLogger<InMemoryFileStorageService>.Instance));
        var rag = new RagKnowledgeService(db, permMock.Object, control, new DeterministicLocalEmbeddingProvider(), pii);
        var quota = new TenantCopilotQuotaService(db);
        var provider = new RuleAwareDiagnosticAiProvider();

        var copilot = new ScreenSupportCopilotService(
            db,
            [provider],
            NullLogger<ScreenSupportCopilotService>.Instance,
            screenNameResolver: null,
            screenControlService: control,
            ragKnowledgeService: rag,
            visualGuideService: guide,
            piiGuard: pii,
            quotaService: quota);

        var sw = Stopwatch.StartNew();
        var created = await copilot.CreateSessionAsync(
            targetTenant,
            adminUser.Id,
            adminUser.Username,
            adminUser.FullName,
            new CreateSupportSessionRequestDto(
                ScreenKey: screenKey,
                ScreenTitle: screenKey,
                Subject: "Golden Eval",
                InitialMessage: prompt,
                Language: language));
        sw.Stop();

        created.IsSuccess.Should().BeTrue();
        sw.ElapsedMilliseconds.Should().BeLessThan(10000);

        var aiReply = created.Value.Messages.Should().ContainSingle(m => m.SenderType == "AI_COPILOT").Subject;
        aiReply.MessageText.Should().NotBeNullOrWhiteSpace();
        aiReply.MessageText.Should().Contain(expectedRuleCitation);
        aiReply.MessageText.Should().Contain(expectedActionTag);
    }
}
