using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services.ScreenControl;
using Vortex.Infrastructure.Services.SupportCopilot;

namespace Vortex.Tests.SupportCopilot.IdealBehavior;

public sealed class ChallengerEdgeCaseTests : IClassFixture<PostgresPgvectorFixture>
{
    private readonly PostgresPgvectorFixture _pg;

    public ChallengerEdgeCaseTests(PostgresPgvectorFixture pg) => _pg = pg;

    [Fact]
    public void PiiRedactionGuard_HandlesPhoneVariationsAndEcRsaPemKeys()
    {
        var guard = new PiiRedactionGuard();

        // Accidental mod-10 valid 18-digit CLABE without label IS redacted; invalid mod-10 without label is NOT
        var mod10Valid = guard.Redact("Ref 012180001234567899 y folio 012180001234567890");
        mod10Valid.RedactionCount.Should().Be(1);
        mod10Valid.RedactedText.Should().Contain("[CLABE_REDACTADA]").And.Contain("012180001234567890");

        // MX phone variations: +52 1 55..., (33) 3123 4567, +52 1 compact
        var phones = guard.Redact("Llamar a +52 1 55 1234 5678, (33) 3123 4567 o +5215512345678");
        phones.RedactionCount.Should().Be(3);
        phones.DetectedCategories.Should().Contain("TELEFONO");
        phones.RedactedText.Should().NotContain("3123").And.NotContain("5678");

        // EC & RSA PEM private keys
        string rsaPem = string.Concat("-----BEGIN RSA ", "PRIVATE KEY-----\nMIIEowIBAAKCAQEA\n-----END RSA ", "PRIVATE KEY-----");
        string ecPem = string.Concat("-----BEGIN EC ", "PRIVATE KEY-----\nMHcCAQEEIP6\n-----END EC ", "PRIVATE KEY-----");
        var pemRes = guard.Redact($"{rsaPem}\n{ecPem}");
        pemRes.RedactionCount.Should().Be(2);
        pemRes.DetectedCategories.Should().Contain("CLAVE_CSD");
    }

    [Theory]
    [InlineData("012 180 00123456789 9", "CLABE")]
    [InlineData("012-180-00123456789-9", "CLABE")]
    [InlineData("NSS: 12-34-56-7890-1", "NSS")]
    [InlineData("12-34-56-7890-3", "NSS")]
    [InlineData("csd" + "Password" + "=MiClaveCSD2026", "CLAVE_CSD")]
    [InlineData("Llave en /etc/vortex/csd_empresa.key", "CLAVE_CSD")]
    public void PiiRedactionGuard_MustRedactFormattedClabeNssCsdPasswordAndKeyPaths(string input, string expectedCategory)
    {
        var guard = new PiiRedactionGuard();
        var res = guard.Redact(input);
        res.RedactionCount.Should().BeGreaterThan(0, $"sensitive input '{input}' must be redacted");
        res.DetectedCategories.Should().Contain(expectedCategory);
    }

    [Theory]
    [InlineData("AUX_ADMIN_NOMINA", false, false, ScreenSensitivityLevels.Pii)]
    [InlineData("DIRECTOR", false, false, ScreenSensitivityLevels.Restricted)]
    [InlineData("SUB_DIRECTOR", false, false, ScreenSensitivityLevels.Restricted)]
    [InlineData("ADMIN_TI", false, false, ScreenSensitivityLevels.Restricted)]
    [InlineData("CONSULTA_READONLY_ADMIN", false, false, ScreenSensitivityLevels.Public)]
    [InlineData("CONSULTA_READONLY_ADMIN", true, false, ScreenSensitivityLevels.Internal)]
    [InlineData("SUPPORT_ADMIN", false, false, ScreenSensitivityLevels.Internal)]
    public void ScreenSensitivityResolver_CompoundRolesFollowExpectedHierarchy(
        string role, bool canExecute, bool canUpdate, string expected)
    {
        string actual = ScreenSensitivityResolver.ResolveMaxSensitivity(
            isSuperAdmin: false, roles: new[] { role }, canExecute: canExecute, canUpdate: canUpdate);
        actual.Should().Be(expected);
    }

    [Fact]
    public async Task OperationalRecordLookup_EnforcesTenantIsolationInjectionGuardColumnMaskingAndConcurrency()
    {
        string dbName = $"ChallengerLookup_{Guid.NewGuid():N}";
        await using (var seedDb = IdealBehaviorTestHarness.CreateInMemoryDb(dbName))
        {
            await IdealBehaviorTestHarness.SeedMinimalTenantAndUserAsync(seedDb, 101, 11, "bill.mgr", "BILLING_MANAGER", new[] { 311, 521, 531 });
            await IdealBehaviorTestHarness.SeedMinimalTenantAndUserAsync(seedDb, 101, 12, "exec.admin", "ADMIN", new[] { 311, 521, 531 });
            seedDb.MenuNavigationNodes.AddRange(
                new MenuNavigationNode(311, "N_INV", 310, "Invoices", "Facturas", "FileText", "Billing.CfdiInvoiceBrowser", "/billing/invoices", 1, "Billing"),
                new MenuNavigationNode(521, "N_EMP", 520, "Employees", "Empleados", "Users", "Payroll.EmployeeBrowser", "/payroll/employees", 2, "Payroll"),
                new MenuNavigationNode(531, "N_SET", 530, "Settlements", "Liquidaciones", "DollarSign", "Payroll.TripSettlementBrowser", "/payroll/settlements", 3, "Payroll"));
            seedDb.ScreenManifests.AddRange(
                new ScreenManifest { MenuNodeId = 311, ScreenKey = "Billing.CfdiInvoiceBrowser", ModuleCode = "BILLING", RoutePath = "/billing/invoices", TitleEs = "Facturas", TitleEn = "Invoices", RequiredPermission = "BILLING_VIEW", MinSensitivityLevel = ScreenSensitivityLevels.Pii, IsActive = true },
                new ScreenManifest { MenuNodeId = 521, ScreenKey = "Payroll.EmployeeBrowser", ModuleCode = "PAYROLL", RoutePath = "/payroll/employees", TitleEs = "Empleados", TitleEn = "Employees", RequiredPermission = "PAYROLL_VIEW", MinSensitivityLevel = ScreenSensitivityLevels.Pii, IsActive = true },
                new ScreenManifest { MenuNodeId = 531, ScreenKey = "Payroll.TripSettlementBrowser", ModuleCode = "PAYROLL", RoutePath = "/payroll/settlements", TitleEs = "Liquidaciones", TitleEn = "Settlements", RequiredPermission = "PAYROLL_VIEW", MinSensitivityLevel = ScreenSensitivityLevels.Pii, IsActive = true });
            seedDb.TenantFeatureFlags.Add(new TenantFeatureFlag { CompanyId = 0, FlagKey = "Copilot.AllowRecordLevelLookup", IsEnabled = true, FlagValue = "true", Category = "SECURITY" });

            var invA = new Invoice("1001", "A", 101, 1, "XAXX010101000", "Cliente Alfa SA", "601", "64000", "G03");
            invA.AddItem("78101800", "Flete terrestre", "E48", "Servicio", 1m, 10000m);
            var invB = new Invoice("2002", "B", 202, 2, "XEXX010101000", "Cliente Beta SA", "601", "01000", "G03");
            seedDb.Invoices.AddRange(invA, invB);

            seedDb.TripSettlements.Add(new TripSettlement
            {
                CompanyId = 101, Folio = "LIQ-101", AssignmentOrderFolio = "OA-1",
                OperatorName = "Juan Operador", UnitEconomicNumber = "ECO-1", NetAmountToPay = 7000m
            });
            var emp = new Employee(601, 101, "EMP-601", "Ana", null, "Lopez", "Diaz", "LODA900101ABC", "LODA900101MDFNRR01", "OPERADOR", "ana@vortex.local", "5512345678");
            emp.SetEmployment(new EmployeeEmployment(601, DateTime.UtcNow, "OP", "OP", "IND", "DIU", "SEM", 900m, 27000m, 6300m, 2m, "BBVA", "001", "012180001234567899"));
            seedDb.Employees.Add(emp);
            await seedDb.SaveChangesAsync();
        }

        await using (var db = IdealBehaviorTestHarness.CreateInMemoryDb(dbName))
        {
            var (_, _, lookup, _, _) = IdealBehaviorTestHarness.BuildStack(db);

            // Unknown / prompt-injection domain rejected
            var badDomain = await lookup.QueryRecordsAsync(11, 101, false, new[] { "BILLING_MANAGER" },
                new OperationalRecordLookupRequest("employees; DROP TABLE \"Employees\"--"));
            badDomain.IsSuccess.Should().BeFalse();
            badDomain.ErrorCode.Should().Be("INVALID_DOMAIN");

            // PII role gets invoices without Restricted Total, and cross-tenant invB never leaks
            var invPii = await lookup.QueryRecordsAsync(11, 101, false, new[] { "BILLING_MANAGER" }, new OperationalRecordLookupRequest("invoices"));
            invPii.IsSuccess.Should().BeTrue();
            invPii.Value.Records.Should().ContainSingle(r => r.Identifier == "A-1001");
            invPii.Value.Records[0].Fields.Should().ContainKey("ClientRfc").And.NotContainKey("Total");

            // PII role gets trip_settlements without Restricted NetAmountToPay
            var setPii = await lookup.QueryRecordsAsync(11, 101, false, new[] { "BILLING_MANAGER" }, new OperationalRecordLookupRequest("trip_settlements"));
            setPii.IsSuccess.Should().BeTrue();
            setPii.Value.Records[0].Fields.Should().NotContainKey("NetAmountToPay");

            // RESTRICTED role gets Total + NetAmountToPay + DailySalary, and unformatted Phone must not leak raw
            var invRest = await lookup.QueryRecordsAsync(12, 101, false, new[] { "ADMIN" }, new OperationalRecordLookupRequest("invoices"));
            invRest.Value.Records[0].Fields.Should().ContainKey("Total");
            var empRest = await lookup.QueryRecordsAsync(12, 101, false, new[] { "ADMIN" }, new OperationalRecordLookupRequest("employees"));
            empRest.Value.Records[0].Fields["Phone"].Should().Be("[TELEFONO_REDACTADO]");
        }

        // Concurrent calls with isolated DbContexts
        var concurrentTasks = Enumerable.Range(0, 6).Select(async _ =>
        {
            await using var cdb = IdealBehaviorTestHarness.CreateInMemoryDb(dbName);
            var (_, _, clookup, _, _) = IdealBehaviorTestHarness.BuildStack(cdb);
            return await clookup.QueryRecordsAsync(12, 101, false, new[] { "ADMIN" }, new OperationalRecordLookupRequest("invoices"));
        });
        var concurrentResults = await Task.WhenAll(concurrentTasks);
        concurrentResults.Should().OnlyContain(r => r.IsSuccess && r.Value.TotalReturned == 1);
    }

    [Fact]
    public void PostgresVectorRagStore_BuildOrTsQuery_HandlesEmptyPunctuationAndAccents()
    {
        PostgresVectorRagStore.BuildOrTsQuery(null).Should().BeEmpty();
        PostgresVectorRagStore.BuildOrTsQuery("   ").Should().BeEmpty();
        PostgresVectorRagStore.BuildOrTsQuery("??? !!! --- ;;; ()").Should().BeEmpty();
        PostgresVectorRagStore.BuildOrTsQuery("camión operación código").Should().Be("camion | operacion | codigo");
    }

    [Fact]
    public async Task RagKnowledgeIndexer_TruncatesLongContentAndTokens_AndHandlesSameMsFeedbackCorrections()
    {
        await using var db = IdealBehaviorTestHarness.CreateInMemoryDb();
        const int tenantId = 109;
        await IdealBehaviorTestHarness.SeedMinimalTenantAndUserAsync(db, tenantId, 20, "exec.u", "BILLING_SPECIALIST", new[] { 311 });

        string longHelpEs = string.Join(" ", Enumerable.Range(1, 320).Select(i => $"tokenlargo{i:D4}"));
        string longHelpEn = string.Join(" ", Enumerable.Range(1, 320).Select(i => $"longenglish{i:D4}"));
        var manifest = new ScreenManifest
        {
            MenuNodeId = 311,
            ScreenKey = "Billing.LongContent",
            ModuleCode = "BILLING",
            RoutePath = "/billing/long",
            TitleEs = "Facturas",
            TitleEn = "Invoices",
            PurposeEs = longHelpEs,
            PurposeEn = longHelpEn,
            RequiredPermission = "BILLING_VIEW",
            MinSensitivityLevel = ScreenSensitivityLevels.Internal,
            IsActive = true
        };
        manifest.Fields.Add(new ScreenFieldSpec
        {
            FieldKey = "longField",
            DomTargetId = "billing.long",
            LabelEs = "Campo Largo",
            LabelEn = "Long Field",
            DataType = "text",
            HelpTextEs = longHelpEs,
            HelpTextEn = longHelpEn,
            SensitivityLevel = ScreenSensitivityLevels.Internal
        });
        db.ScreenManifests.Add(manifest);
        await db.SaveChangesAsync();

        var (_, rag, _, copilot, _) = IdealBehaviorTestHarness.BuildStack(db);
        var run = await rag.ReindexAsync(tenantId, "SYSTEM");
        run.IsSuccess.Should().BeTrue();

        var chunks = await db.KnowledgeChunks.AsNoTracking().ToListAsync();
        chunks.Should().HaveCount(2);
        chunks.Should().OnlyContain(c => c.ContentEs.Length <= 2400 && c.ContentEn.Length <= 2400 && c.SearchableTokens.Length <= 2000);

        var session = await copilot.CreateSessionAsync(tenantId, 20, "exec.u", "Exec User",
            new CreateSupportSessionRequestDto("Billing.LongContent", "Facturas", "Correcciones", "¿Cómo valido esto?", null, "es"));
        session.IsSuccess.Should().BeTrue();

        // Two rapid MessageId=null corrections (identical then different) must both persist without TopicCode collision
        var a1 = await copilot.SubmitCompanyLlmAuditAsync(tenantId, 99, new SubmitCompanyLlmAuditRequestDto(
            session.Value.Id, null, 4, "MISSING_CONTEXT", "Nota 1", "Tema A", "Validar régimen fiscal 624 siempre."));
        var a2 = await copilot.SubmitCompanyLlmAuditAsync(tenantId, 99, new SubmitCompanyLlmAuditRequestDto(
            session.Value.Id, null, 4, "MISSING_CONTEXT", "Nota 2", "Tema A", "Validar régimen fiscal 624 siempre."));
        var a3 = await copilot.SubmitCompanyLlmAuditAsync(tenantId, 99, new SubmitCompanyLlmAuditRequestDto(
            session.Value.Id, null, 5, "MISSING_CONTEXT", "Nota 3", "Tema B", "Usar código postal 64000 en sucursal."));

        a1.IsSuccess.Should().BeTrue();
        a2.IsSuccess.Should().BeTrue();
        a3.IsSuccess.Should().BeTrue();
        var entries = await db.ScreenKnowledgeEntries.Where(k => k.CompanyId == tenantId).ToListAsync();
        entries.Should().HaveCount(3);
        entries.Select(e => e.TopicCode).Distinct().Should().HaveCount(3);
    }

    [Fact]
    public async Task OpenAiCompatibleCopilotProvider_HandlesMalformedJsonBadToolArgsTimeoutAndHistoryCap()
    {
        var baseCtx = new CopilotPromptContext(
            101, 10, "op", "Fleet.UnitBrowser", "Units", "¿Cómo registro unidad?",
            Array.Empty<ScreenFieldIssueDto>(), Array.Empty<string>(),
            Array.Empty<ScreenKnowledgeDto>(), Array.Empty<string>(),
            "System", "es", ActiveLlmMode: "LOCAL_LLM");

        // 1. Malformed JSON -> unavailable
        var malformedHandler = new IdealBehaviorTestHarness.StubHttpMessageHandler((_, _, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{not valid json") }));
        var malformedProvider = new OpenAiCompatibleCopilotProvider(
            new HttpClient(malformedHandler), IdealBehaviorTestHarness.BuildConfig(), NullLogger<OpenAiCompatibleCopilotProvider>.Instance);
        (await malformedProvider.GenerateResponseAsync(baseCtx)).IsAvailable.Should().BeFalse();

        // 2. tool_calls with empty & invalid JSON arguments -> feeds INVALID_DOMAIN / INVALID_ARGUMENTS then completes
        await using var db = IdealBehaviorTestHarness.CreateInMemoryDb();
        var (_, _, lookup, _, pii) = IdealBehaviorTestHarness.BuildStack(db);
        var toolArgsHandler = new IdealBehaviorTestHarness.StubHttpMessageHandler((_, _, idx) =>
        {
            if (idx == 1)
            {
                return Task.FromResult(IdealBehaviorTestHarness.StubHttpMessageHandler.JsonResponse(HttpStatusCode.OK, new
                {
                    choices = new[]
                    {
                        new
                        {
                            message = new
                            {
                                role = "assistant",
                                content = (string?)null,
                                tool_calls = new[]
                                {
                                    new { id = "c1", type = "function", function = new { name = "vortex_query_operational_records", arguments = "" } },
                                    new { id = "c2", type = "function", function = new { name = "vortex_query_operational_records", arguments = "{bad-json" } }
                                }
                            }
                        }
                    }
                }));
            }
            return Task.FromResult(IdealBehaviorTestHarness.StubHttpMessageHandler.JsonResponse(HttpStatusCode.OK, new
            {
                choices = new[] { new { message = new { content = "Recuperado tras error de argumentos." } } }
            }));
        });

        var toolProvider = new OpenAiCompatibleCopilotProvider(
            new HttpClient(toolArgsHandler), IdealBehaviorTestHarness.BuildConfig(), NullLogger<OpenAiCompatibleCopilotProvider>.Instance, pii, lookup);
        var toolReply = await toolProvider.GenerateResponseAsync(baseCtx with
        {
            AllowRecordLevelLookup = true,
            UserPrompt = "Muéstrame la lista de unidades registradas"
        });
        toolReply.IsAvailable.Should().BeTrue();
        toolArgsHandler.Requests[1].Body.Should().Contain("INVALID_DOMAIN").And.Contain("INVALID_ARGUMENTS");

        // 3. Timeout / cancellation -> unavailable
        var slowHandler = new IdealBehaviorTestHarness.StubHttpMessageHandler(async (_, _, _) =>
        {
            await Task.Delay(500);
            throw new TaskCanceledException("Simulated timeout");
        });
        var slowProvider = new OpenAiCompatibleCopilotProvider(
            new HttpClient(slowHandler), IdealBehaviorTestHarness.BuildConfig(), NullLogger<OpenAiCompatibleCopilotProvider>.Instance);
        using var cts = new CancellationTokenSource(50);
        (await slowProvider.GenerateResponseAsync(baseCtx, cts.Token)).IsAvailable.Should().BeFalse();

        // 4. ConversationHistory > 8 turns + empty turns + system role injection
        var histHandler = new IdealBehaviorTestHarness.StubHttpMessageHandler((_, _, _) =>
            Task.FromResult(IdealBehaviorTestHarness.StubHttpMessageHandler.JsonResponse(HttpStatusCode.OK, new
            {
                choices = new[] { new { message = new { content = "OK" } } }
            })));
        var histProvider = new OpenAiCompatibleCopilotProvider(
            new HttpClient(histHandler), IdealBehaviorTestHarness.BuildConfig(), NullLogger<OpenAiCompatibleCopilotProvider>.Instance);
        var turns = Enumerable.Range(1, 10)
            .Select(i => new CopilotConversationTurnDto(i % 2 == 0 ? "assistant" : "system", i == 9 ? "   " : $"Turno {i}"))
            .ToList();
        var histReply = await histProvider.GenerateResponseAsync(baseCtx with { ConversationHistory = turns });
        histReply.IsAvailable.Should().BeTrue();
        using var doc = JsonDocument.Parse(histHandler.Requests[0].Body);
        var msgs = doc.RootElement.GetProperty("messages").EnumerateArray().ToList();
        // 1 system + 7 non-empty from last 8 + 1 current user = 9
        msgs.Should().HaveCount(9);
        msgs.Count(m => m.GetProperty("role").GetString() == "system").Should().Be(1);
    }

    [Fact]
    public async Task OpenAiCompatibleCopilotProvider_EmptyCompletionWithoutTools_MustReturnUnavailable()
    {
        var emptyHandler = new IdealBehaviorTestHarness.StubHttpMessageHandler((_, _, _) =>
            Task.FromResult(IdealBehaviorTestHarness.StubHttpMessageHandler.JsonResponse(HttpStatusCode.OK, new
            {
                choices = new[] { new { message = new { role = "assistant", content = (string?)null } } }
            })));
        var provider = new OpenAiCompatibleCopilotProvider(
            new HttpClient(emptyHandler), IdealBehaviorTestHarness.BuildConfig(), NullLogger<OpenAiCompatibleCopilotProvider>.Instance);
        var ctx = new CopilotPromptContext(
            101, 10, "op", "Fleet.UnitBrowser", "Units", "Ayuda",
            Array.Empty<ScreenFieldIssueDto>(), Array.Empty<string>(),
            Array.Empty<ScreenKnowledgeDto>(), Array.Empty<string>(),
            "System", "es", ActiveLlmMode: "LOCAL_LLM");

        var reply = await provider.GenerateResponseAsync(ctx);
        reply.IsAvailable.Should().BeFalse("empty/null LLM completion must trigger deterministic fallback instead of saving blank AI reply");
    }

    [Fact]
    public async Task PostgresVectorRagStore_EmptyAndPunctuationQueries_DoNotCrashPg17()
    {
        _pg.PgAvailable.Should().BeTrue($"Init error: {_pg.InitError}");
        await using var db = _pg.CreateContext();
        var pii = new PiiRedactionGuard();

        var (_, _, _, hits768) = await PostgresVectorRagStore.SearchHybridPgVectorAsync(
            db, pii, 0, true, Array.Empty<string>(), 3,
            IdealBehaviorTestHarness.Deterministic768EmbeddingProvider.BuildVector("unidades"),
            "??? !!! ---", null, 5, true, CancellationToken.None);
        hits768.Should().NotBeNull();

        var (_, _, _, hits256) = await PostgresVectorRagStore.SearchHybridPgVectorAsync(
            db, pii, 0, true, Array.Empty<string>(), 3,
            new float[256], "   ???   ", null, 5, true, CancellationToken.None);
        hits256.Should().BeEmpty();
    }
}
