using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services.ScreenControl;
using Vortex.Infrastructure.Services.SupportCopilot;

namespace Vortex.Tests.SupportCopilot.IdealBehavior;

public sealed class IdealGoldenRagEvaluationTests
{
    private sealed record GoldenCase(
        string Query,
        string? ExpectedScreenKey,
        bool IsNegativeOutOfScope = false,
        string? ActiveScreenKey = null,
        IReadOnlyList<CopilotConversationTurnDto>? PriorHistory = null);

    [Fact]
    public async Task All201SeededManifests_Including175ExtendedScreens_HaveDifferentiatedFieldsAndBilingualRules()
    {
        await using var db = IdealBehaviorTestHarness.CreateInMemoryDb();
        var seeder = new DataSeederService(
            db,
            NullLogger<DataSeederService>.Instance,
            IdealBehaviorTestHarness.BuildConfig(),
            new IdealBehaviorTestHarness.Deterministic768EmbeddingProvider());
        await seeder.SeedCoreAsync();

        var (control, _, _, _, _) = IdealBehaviorTestHarness.BuildStack(db);
        var summariesRes = await control.GetAllManifestSummariesAsync(0);
        summariesRes.IsSuccess.Should().BeTrue();
        summariesRes.Value.Count.Should().BeGreaterThanOrEqualTo(201);

        var extendedManifests = await db.ScreenManifests
            .AsNoTracking()
            .Include(m => m.Fields)
            .Include(m => m.BusinessRuleBindings)
            .Where(m => !m.IsDeleted && m.IsActive && m.Version == "1.1.0")
            .ToListAsync();

        extendedManifests.Count.Should().BeGreaterThanOrEqualTo(175);

        var bannedFieldKeys = new[] { "primaryIdentifier", "operationalStatus", "searchFilter" };
        var distinctPrimaryLabels = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var m in extendedManifests)
        {
            var activeFields = m.Fields.Where(f => !f.IsDeleted).ToList();
            activeFields.Count.Should().BeGreaterThanOrEqualTo(3);
            activeFields.Select(f => f.FieldKey).Should().NotIntersectWith(bannedFieldKeys);
            activeFields.Select(f => f.LabelEs).Should().NotContain("Clave / Folio Operativo");

            distinctPrimaryLabels.Add(activeFields.OrderBy(f => f.DisplayOrder).First().LabelEs);

            m.BusinessRuleBindings.Where(r => !r.IsDeleted).Should().NotBeEmpty();
            foreach (var r in m.BusinessRuleBindings.Where(r => !r.IsDeleted))
            {
                r.ExpectedErrorMessageEs.Should().NotBeNullOrWhiteSpace();
                r.ExpectedErrorMessageEn.Should().NotBeNullOrWhiteSpace();
            }
        }

        distinctPrimaryLabels.Count.Should().BeGreaterThan(80,
            "175 extended screens must have domain-differentiated field labels rather than a single generic template.");
    }

    [Fact]
    public async Task UnifiedRrfFormula_MatchesExactReciprocalRankFusion_WithoutLegacyBoosts()
    {
        await using var db = IdealBehaviorTestHarness.CreateInMemoryDb();
        const int tenantId = 101;
        await IdealBehaviorTestHarness.SeedMinimalTenantAndUserAsync(db, tenantId, 71, "rrf.admin", "SUPER_ADMIN", Array.Empty<int>(), isSuperAdmin: true);

        db.ScreenManifests.AddRange(
            new ScreenManifest
            {
                MenuNodeId = 111, ScreenKey = "Fleet.AssignmentOrderBrowser", ModuleCode = "FLEET",
                RoutePath = "/fleet/assignment-orders", TitleEs = "Órdenes de Asignación", TitleEn = "Assignment Orders",
                PurposeEs = "Despacho de viajes y licencia federal.", PurposeEn = "Trip dispatch and federal license.",
                RequiredPermission = "FLEET_DISPATCH_VIEW", MinSensitivityLevel = ScreenSensitivityLevels.Internal, IsActive = true
            },
            new ScreenManifest
            {
                MenuNodeId = 311, ScreenKey = "Billing.CfdiInvoiceBrowser", ModuleCode = "BILLING",
                RoutePath = "/billing/invoices", TitleEs = "Facturas CFDI", TitleEn = "CFDI Invoices",
                PurposeEs = "Timbrado CFDI 4.0 y código postal.", PurposeEn = "CFDI 4.0 stamping and postal code.",
                RequiredPermission = "BILLING_VIEW", MinSensitivityLevel = ScreenSensitivityLevels.Internal, IsActive = true
            });
        await db.SaveChangesAsync();

        var (_, rag, _, _, _) = IdealBehaviorTestHarness.BuildStack(db);
        await rag.ReindexAsync(0, "SYSTEM");

        var res = await rag.SearchAsync(
            71, tenantId,
            new RagSearchRequest("CFDI 4.0 timbrado código postal", ActiveScreenKey: "Fleet.AssignmentOrderBrowser", TopK: 5),
            true, new[] { "SUPER_ADMIN" });

        res.IsSuccess.Should().BeTrue();
        res.Value.Hits.Should().NotBeEmpty();

        // Top hit must be Billing despite ActiveScreenKey being Fleet (no +0.22 activeScreen bias)
        res.Value.Hits[0].ScreenKey.Should().Be("Billing.CfdiInvoiceBrowser");
        double expectedRank1Max = Math.Round(1.0 / (PostgresVectorRagStore.RrfK + 1.0) + 1.0 / (PostgresVectorRagStore.RrfK + 1.0), 6);
        res.Value.Hits[0].Score.Should().BeLessThanOrEqualTo(expectedRank1Max);
    }

    [Fact]
    public async Task GoldenEvaluationSuite_AchievesRecallAt5AndMrr_WithNegativeMultiTurnRbacAndToolCalling()
    {
        await using var db = IdealBehaviorTestHarness.CreateInMemoryDb();
        const int tenantId = 101;
        const int superUserId = 81;
        const int fleetUserId = 82;

        var seeder = new DataSeederService(
            db,
            NullLogger<DataSeederService>.Instance,
            IdealBehaviorTestHarness.BuildConfig(),
            new IdealBehaviorTestHarness.Deterministic768EmbeddingProvider());
        await seeder.SeedCoreAsync();

        await IdealBehaviorTestHarness.SeedMinimalTenantAndUserAsync(db, tenantId, superUserId, "eval.super", "SUPER_ADMIN", Array.Empty<int>(), isSuperAdmin: true);
        await IdealBehaviorTestHarness.SeedMinimalTenantAndUserAsync(db, tenantId, fleetUserId, "eval.fleet", "OPERADOR", new[] { 100, 110, 111, 112, 113, 120, 121, 122, 123 });

        db.Units.Add(new Unit(901, "ECO-777", "1FTFW1ET5DFC10312", "TRK-777A", "KENWORTH", 2024, "TRACTOCAMION", tenantId));
        await db.SaveChangesAsync();

        var (control, rag, lookup, _, pii) = IdealBehaviorTestHarness.BuildStack(db);
        var quota = new TenantCopilotQuotaService(db);
        var mcp = new VortexMcpServerService(control, new NoOpVisualGuideService(), rag, IdealBehaviorTestHarness.CreateDbPermissionService(db), quota, pii, db, lookup);

        var goldenCases = new List<GoldenCase>
        {
            new("vigencia de licencia federal del operador para despachar orden", "Fleet.AssignmentOrderBrowser"),
            new("evidencia de entrega POD previa al cierre del viaje", "Fleet.TripLogisticsBrowser"),
            new("alerta de señal GPS geocercas y bitácora AVL", "Fleet.VehicleTelemetryBrowser"),
            new("validación número de serie VIN 17 caracteres tractocamión", "Fleet.UnitBrowser"),
            new("temperatura setpoint equipo refrigerado remolque", "Fleet.TrailerBrowser"),
            new("kilómetros autorizados y casetas IAVE en ruta", "Fleet.RouteBrowser"),
            new("coherencia de odómetro menor al último kilometraje en taller", "Workshop.WorkOrderBrowser"),
            new("profundidad mínima de llantas en eje direccional DOT RFID", "Workshop.TireAssetBrowser"),
            new("timbrado CFDI 4.0 Carta Porte 3.1 código postal receptor", "Billing.CfdiInvoiceBrowser"),
            new("complementos de pago REP 2.0 saldo insoluto PPD", "Billing.PaymentComplementBrowser"),
            new("nota de crédito UUID relacionado egreso", "Billing.CreditNoteBrowser"),
            new("capacidad máxima litros tanques de almacenamiento diésel patio", "Fuel.BulkStorageTankBrowser"),
            new("descuento de anticipos en liquidaciones de choferes", "Payroll.TripSettlementBrowser"),
            new("CURP 18 posiciones y NSS IMSS 11 dígitos trabajadores", "Payroll.EmployeeBrowser"),
            new("CLABE interbancaria 18 dígitos cuentas bancarias SPEI", "Treasury.BankAccountBrowser"),
            new("federal driver license expiration dispatch", "Fleet.AssignmentOrderBrowser"),
            new("CFDI stamping postal code SAT tax regime", "Billing.CfdiInvoiceBrowser"),
            new("workshop maintenance order odometer validation", "Workshop.WorkOrderBrowser"),
            new("What about its validation rules?", "Billing.CfdiInvoiceBrowser",
                PriorHistory: new[] { new CopilotConversationTurnDto("user", "How do I stamp a CFDI 4.0 invoice with Carta Porte?") }),
            new("¿Y cuáles son sus requisitos obligatorios?", "Payroll.EmployeeBrowser",
                PriorHistory: new[] { new CopilotConversationTurnDto("user", "Cómo dar de alta un empleado con CURP y NSS IMSS") }),
            new("hornear pastel de chocolate con fresas", null, IsNegativeOutOfScope: true),
            new("gastronomy recipe croissant baking pastry", null, IsNegativeOutOfScope: true)
        };

        int positiveTotal = 0;
        int recallAt5Hits = 0;
        double mrrSum = 0d;

        foreach (var gc in goldenCases)
        {
            string effectiveQuery = gc.PriorHistory != null
                ? CopilotQueryRewriter.RewriteForRetrieval(gc.Query, gc.PriorHistory, gc.ExpectedScreenKey ?? string.Empty)
                : gc.Query;

            var searchRes = await rag.SearchAsync(
                superUserId, tenantId,
                new RagSearchRequest(effectiveQuery, gc.ActiveScreenKey, TopK: 5),
                isSuperAdmin: true,
                roles: new[] { "SUPER_ADMIN" });

            searchRes.IsSuccess.Should().BeTrue();
            var hits = searchRes.Value.Hits;

            if (gc.IsNegativeOutOfScope)
            {
                hits.Should().OnlyContain(h => h.LexicalScore == 0d,
                    $"Negative out-of-scope query '{gc.Query}' should have zero lexical match.");
                continue;
            }

            positiveTotal++;
            int rankIdx = -1;
            for (int i = 0; i < hits.Count; i++)
            {
                if (string.Equals(hits[i].ScreenKey, gc.ExpectedScreenKey, StringComparison.OrdinalIgnoreCase))
                {
                    rankIdx = i;
                    break;
                }
            }

            if (rankIdx >= 0)
            {
                recallAt5Hits++;
                mrrSum += 1.0 / (rankIdx + 1);
            }
        }

        double recallAt5 = (double)recallAt5Hits / positiveTotal;
        double mrr = mrrSum / positiveTotal;

        recallAt5.Should().BeGreaterThanOrEqualTo(0.85, $"Golden Recall@5 was {recallAt5:P1}");
        mrr.Should().BeGreaterThanOrEqualTo(0.70, $"Golden MRR was {mrr:F3}");

        // Non-admin RBAC boundary check: OPERADOR cannot retrieve Billing or Executive chunks
        var rbacRes = await rag.SearchAsync(
            fleetUserId, tenantId,
            new RagSearchRequest("CFDI 4.0 timbrado código postal", TopK: 5),
            isSuperAdmin: false,
            roles: new[] { "OPERADOR" });
        rbacRes.IsSuccess.Should().BeTrue();
        rbacRes.Value.FilteredOutBySecurityCount.Should().BeGreaterThan(0);
        rbacRes.Value.Hits.Should().NotContain(h => h.ScreenKey.StartsWith("Billing.", StringComparison.OrdinalIgnoreCase));
        rbacRes.Value.Hits.Should().NotContain(h => h.ScreenKey.StartsWith("Executive.", StringComparison.OrdinalIgnoreCase));

        // Live operational tool-calling via MCP server
        using var mcpParams = JsonDocument.Parse("{\"name\":\"vortex_query_operational_records\",\"arguments\":{\"domain\":\"units\",\"searchTerm\":\"ECO-777\"}}");
        var mcpRes = await mcp.HandleJsonRpcAsync(
            fleetUserId, tenantId, "eval.fleet", false, new[] { "OPERADOR" },
            new McpJsonRpcRequest("2.0", 1, "tools/call", mcpParams.RootElement));
        mcpRes.Error.Should().BeNull();
        JsonSerializer.Serialize(mcpRes.Result).Should().Contain("ECO-777");
    }

    private sealed class NoOpVisualGuideService : Vortex.Application.Features.ScreenControl.IVisualGuideService
    {
        public Task<Vortex.Common.Results.Result<IReadOnlyList<ScreenVisualGuideDto>>> GetApprovedGuidesForScreenAsync(int userId, int companyId, string screenKey, bool isSuperAdmin, IReadOnlyCollection<string> roles, System.Threading.CancellationToken ct = default) =>
            Task.FromResult(Vortex.Common.Results.Result<IReadOnlyList<ScreenVisualGuideDto>>.Success(Array.Empty<ScreenVisualGuideDto>()));
        public Task<Vortex.Common.Results.Result<ScreenVisualGuideDto>> GetGuideByCodeForUserAsync(int userId, int companyId, string guideCode, bool isSuperAdmin, IReadOnlyCollection<string> roles, System.Threading.CancellationToken ct = default) =>
            Task.FromResult(Vortex.Common.Results.Result<ScreenVisualGuideDto>.Failure("Not found", "NOT_FOUND"));
        public Task<Vortex.Common.Results.Result<(System.IO.Stream Stream, string ContentType, string FileName)>> OpenGuideAssetForUserAsync(int userId, int companyId, int guideId, bool isSuperAdmin, IReadOnlyCollection<string> roles, System.Threading.CancellationToken ct = default) =>
            Task.FromResult(Vortex.Common.Results.Result<(System.IO.Stream, string, string)>.Failure("Not found", "NOT_FOUND"));
        public Task<Vortex.Common.Results.Result<IReadOnlyList<ScreenVisualGuideDto>>> ListGuidesForAdminAsync(int companyId, string? screenKey, System.Threading.CancellationToken ct = default) =>
            Task.FromResult(Vortex.Common.Results.Result<IReadOnlyList<ScreenVisualGuideDto>>.Success(Array.Empty<ScreenVisualGuideDto>()));
        public Task<Vortex.Common.Results.Result<ScreenVisualGuideDto>> UpsertGuideAsync(int companyId, string screenKey, UpsertVisualGuideRequest request, string actorUsername, System.Threading.CancellationToken ct = default) =>
            Task.FromResult(Vortex.Common.Results.Result<ScreenVisualGuideDto>.Failure("Not implemented", "NOT_IMPLEMENTED"));
        public Task<Vortex.Common.Results.Result<ScreenVisualGuideDto>> SetGuideApprovalAsync(int companyId, int guideId, string approvalStatus, string actorUsername, System.Threading.CancellationToken ct = default) =>
            Task.FromResult(Vortex.Common.Results.Result<ScreenVisualGuideDto>.Failure("Not implemented", "NOT_IMPLEMENTED"));
        public Task<Vortex.Common.Results.Result<string>> UploadGuideAssetAsync(int companyId, string screenKey, System.IO.Stream fileStream, string fileName, string contentType, string actorUsername, System.Threading.CancellationToken ct = default) =>
            Task.FromResult(Vortex.Common.Results.Result<string>.Failure("Not implemented", "NOT_IMPLEMENTED"));
    }
}
