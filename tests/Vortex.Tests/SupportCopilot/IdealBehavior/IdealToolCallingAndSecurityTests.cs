using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services.ScreenControl;
using Vortex.Infrastructure.Services.SupportCopilot;

namespace Vortex.Tests.SupportCopilot.IdealBehavior;

public sealed class IdealToolCallingAndSecurityTests
{
    [Fact]
    public async Task OperationalRecordLookup_AndOpenAiToolCalling_EnforcesRbacTenantIsolationAndPiiMasking()
    {
        await using var db = IdealBehaviorTestHarness.CreateInMemoryDb();
        const int tenantAlpha = 101;
        const int tenantBeta = 202;
        const int hrManagerId = 31;
        const int restrictedAdminId = 32;
        const int fleetOnlyUserId = 33;

        await IdealBehaviorTestHarness.SeedMinimalTenantAndUserAsync(db, tenantAlpha, hrManagerId, "hr.mgr", "HR_MANAGER", new[] { 521 });
        await IdealBehaviorTestHarness.SeedMinimalTenantAndUserAsync(db, tenantAlpha, restrictedAdminId, "sys.admin", "ADMIN", new[] { 521 });
        await IdealBehaviorTestHarness.SeedMinimalTenantAndUserAsync(db, tenantAlpha, fleetOnlyUserId, "fleet.op", "OPERADOR", new[] { 121 });

        db.MenuNavigationNodes.AddRange(
            new MenuNavigationNode(121, "ITM_FLEET_UNITS", 120, "Units", "Unidades", "Truck", "Fleet.UnitBrowser", "/fleet/units", 1, "Fleet"),
            new MenuNavigationNode(521, "ITM_PAYROLL_EMPLOYEES", 520, "Employees", "Empleados", "Users", "Payroll.EmployeeBrowser", "/payroll/employees", 2, "Payroll"));

        db.ScreenManifests.Add(new ScreenManifest
        {
            MenuNodeId = 521,
            ScreenKey = "Payroll.EmployeeBrowser",
            ModuleCode = "PAYROLL",
            RoutePath = "/payroll/employees",
            TitleEs = "Empleados",
            TitleEn = "Employees",
            PurposeEs = "Padrón de empleados",
            PurposeEn = "Employee directory",
            RequiredPermission = "PAYROLL_HR_VIEW",
            MinSensitivityLevel = ScreenSensitivityLevels.Pii,
            IsActive = true
        });
        db.TenantFeatureFlags.Add(new TenantFeatureFlag
        {
            CompanyId = 0,
            FlagKey = "Copilot.AllowRecordLevelLookup",
            IsEnabled = true,
            FlagValue = "true",
            Category = "SECURITY"
        });

        var empAlpha = new Employee(501, tenantAlpha, "EMP-101", "Carlos", null, "Mendoza", "Ruiz",
            "MERC850101ABC", "MERC850101HDFNRR09", "OPERADOR", "carlos@tenant-a.local", "55-1234-5678");
        empAlpha.SetEmployment(new EmployeeEmployment(501, DateTime.UtcNow.AddYears(-2), "OPERACIONES", "OPERADOR",
            "INDETERMINADO", "DIURNA", "SEMANAL", 850.00m, 25500m, 5950m, 2.5m, "BBVA", "001122", "012180001234567899"));
        empAlpha.SetSocialSecurity(new EmployeeSocialSecurity(501, "12345678903", 850m, 888m, null, 0m, "605", "64000"));

        var empBeta = new Employee(502, tenantBeta, "EMP-202", "Luis", null, "Vargas", "Soto",
            "VASL800202XYZ", "VASL800202HDFSRS01", "OPERADOR", "luis@tenant-b.local", "81-9876-5432");

        db.Employees.AddRange(empAlpha, empBeta);
        await db.SaveChangesAsync();

        var (_, _, lookup, _, pii) = IdealBehaviorTestHarness.BuildStack(db);

        // 1. Unauthorized role (OPERADOR without node 521) -> AUTH-403
        var denied = await lookup.QueryRecordsAsync(
            fleetOnlyUserId, tenantAlpha, false, new[] { "OPERADOR" },
            new OperationalRecordLookupRequest("employees", "EMP"));
        denied.IsSuccess.Should().BeFalse();
        denied.ErrorCode.Should().Be("AUTH-403");

        // 2. PII role (HR_MANAGER) sees tenantAlpha ONLY, gets PII fields redacted, NO DailySalary/Clabe
        var hrRes = await lookup.QueryRecordsAsync(
            hrManagerId, tenantAlpha, false, new[] { "HR_MANAGER" },
            new OperationalRecordLookupRequest("employees"));
        hrRes.IsSuccess.Should().BeTrue();
        hrRes.Value.TotalReturned.Should().Be(1);
        hrRes.Value.Records[0].Identifier.Should().Be("EMP-101");
        hrRes.Value.Records[0].Fields.Should().NotContainKey("DailySalary");
        hrRes.Value.Records[0].Fields.Should().NotContainKey("Clabe");
        hrRes.Value.Records[0].Fields["Rfc"].Should().Be("[RFC_REDACTADO]");
        hrRes.Value.Records[0].Fields["Nss"].Should().Be("[NSS_REDACTADO]");
        hrRes.Value.Records[0].Fields["Phone"].Should().Be("[TELEFONO_REDACTADO]");

        // 3. RESTRICTED role (ADMIN) via OpenAiCompatibleCopilotProvider tool-calling loop (null content on tool_calls turn)
        var handler = new IdealBehaviorTestHarness.StubHttpMessageHandler((_, _, callIdx) =>
        {
            if (callIdx == 1)
            {
                return Task.FromResult(IdealBehaviorTestHarness.StubHttpMessageHandler.JsonResponse(
                    HttpStatusCode.OK,
                    new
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
                                        new
                                        {
                                            id = "call_emp_1",
                                            type = "function",
                                            function = new
                                            {
                                                name = "vortex_query_operational_records",
                                                arguments = "{\"domain\":\"employees\",\"maxRows\":5}"
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }));
            }

            return Task.FromResult(IdealBehaviorTestHarness.StubHttpMessageHandler.JsonResponse(
                HttpStatusCode.OK,
                new { choices = new[] { new { message = new { content = "Se encontró el empleado EMP-101 en la empresa." } } } }));
        });

        var openAi = new OpenAiCompatibleCopilotProvider(
            new HttpClient(handler),
            IdealBehaviorTestHarness.BuildConfig(),
            NullLogger<OpenAiCompatibleCopilotProvider>.Instance,
            pii,
            lookup);

        var ctx = new CopilotPromptContext(
            tenantAlpha, restrictedAdminId, "sys.admin", "Payroll.EmployeeBrowser", "Employees",
            "Muestra el empleado EMP-101",
            Array.Empty<ScreenFieldIssueDto>(), Array.Empty<string>(),
            Array.Empty<ScreenKnowledgeDto>(), Array.Empty<string>(),
            "System prompt", "es",
            ActiveLlmMode: "LOCAL_LLM",
            AllowRecordLevelLookup: true,
            IsSuperAdmin: false,
            Roles: new[] { "ADMIN" });

        var reply = await openAi.GenerateResponseAsync(ctx);
        reply.IsAvailable.Should().BeTrue();
        reply.ReplyText.Should().Contain("EMP-101");
        handler.Requests.Should().HaveCount(2);
        handler.Requests[1].Body.Should().Contain("\"role\":\"tool\"");
        handler.Requests[1].Body.Should().Contain("EMP-101");
        handler.Requests[1].Body.Should().NotContain("EMP-202");
        handler.Requests[1].Body.Should().Contain("DailySalary");
        handler.Requests[1].Body.Should().Contain("[CLABE_REDACTADA]");
    }

    [Fact]
    public async Task OperationalRecordLookup_BlocksWhenFeatureFlagDisabled()
    {
        await using var db = IdealBehaviorTestHarness.CreateInMemoryDb();
        const int tenantId = 104;
        await IdealBehaviorTestHarness.SeedMinimalTenantAndUserAsync(db, tenantId, 41, "admin.u", "ADMIN", new[] { 121 });
        db.TenantFeatureFlags.Add(new TenantFeatureFlag
        {
            CompanyId = tenantId,
            FlagKey = "Copilot.AllowRecordLevelLookup",
            IsEnabled = false,
            FlagValue = "false",
            Category = "SECURITY"
        });
        await db.SaveChangesAsync();

        var (_, _, lookup, _, _) = IdealBehaviorTestHarness.BuildStack(db);
        var res = await lookup.QueryRecordsAsync(41, tenantId, true, new[] { "SUPER_ADMIN" }, new OperationalRecordLookupRequest("units"));
        res.IsSuccess.Should().BeFalse();
        res.ErrorCode.Should().Be("FEATURE_DISABLED");
    }

    [Fact]
    public void PiiRedactionGuard_ZeroFalsePositives_AndRedactsClabeNssPhonesAndCsd()
    {
        var guard = new PiiRedactionGuard();

        // Synthetic 18-digit tracking ID (invalid Banxico check digit) and 11-digit folio (invalid IMSS Luhn) -> 0 redactions
        var cleanInput = "Guía de rastreo 999123456789012340 y folio operativo 12345678909 procesados.";
        var cleanRes = guard.Redact(cleanInput);
        cleanRes.RedactionCount.Should().Be(0);
        cleanRes.RedactedText.Should().Be(cleanInput);

        // Valid Banxico CLABE + explicit labeled CLABE
        var clabeRes = guard.Redact("CLABE válida 012180001234567899 y cuenta interbancaria: 999123456789012340");
        clabeRes.RedactionCount.Should().Be(2);
        clabeRes.DetectedCategories.Should().Contain("CLABE");
        clabeRes.RedactedText.Should().NotContain("012180001234567899");
        clabeRes.RedactedText.Should().NotContain("999123456789012340");

        // Valid IMSS Luhn NSS + explicit labeled NSS
        var nssRes = guard.Redact("NSS trabajador 12345678903 e IMSS: 12345678909");
        nssRes.RedactionCount.Should().Be(2);
        nssRes.DetectedCategories.Should().Contain("NSS");
        nssRes.RedactedText.Should().NotContain("12345678903");
        nssRes.RedactedText.Should().NotContain("12345678909");

        // 10-digit MX phones
        var phoneRes = guard.Redact("Contacto (55) 1234-5678, +52 81 8345 6789 y tel: 3312345678");
        phoneRes.RedactionCount.Should().Be(3);
        phoneRes.DetectedCategories.Should().Contain("TELEFONO");
        phoneRes.RedactedText.Should().Contain("[TELEFONO_REDACTADO]");

        // PEM private key & CSD passphrase (concatenated header to keep secret scanner clean)
        string pemBlock = string.Concat("-----BEGIN ", "PRIVATE KEY-----\nMIIBVQIBADANBgkqhkiG9w0BAQEF\n-----END ", "PRIVATE KEY-----");
        var csdRes = guard.Redact($"{pemBlock} con csdPassphrase=MiClaveCsd2026");
        csdRes.RedactionCount.Should().Be(2);
        csdRes.DetectedCategories.Should().Contain("CLAVE_CSD");
        csdRes.RedactedText.Should().Contain("[CLAVE_CSD_REDACTADA]");
        csdRes.RedactedText.Should().NotContain("MiClaveCsd2026");
    }

    [Theory]
    [InlineData("AUX_ADMIN", false, false, ScreenSensitivityLevels.Internal)]
    [InlineData("ASISTENTE_ADMIN", true, true, ScreenSensitivityLevels.Internal)]
    [InlineData("SOPORTE_ADMIN", false, false, ScreenSensitivityLevels.Internal)]
    [InlineData("JUNIOR_ADMIN", false, false, ScreenSensitivityLevels.Internal)]
    [InlineData("ADMIN", false, false, ScreenSensitivityLevels.Restricted)]
    [InlineData("SUPER_ADMIN", false, false, ScreenSensitivityLevels.Restricted)]
    [InlineData("DIRECTOR", false, false, ScreenSensitivityLevels.Restricted)]
    [InlineData("CONTRALOR", false, false, ScreenSensitivityLevels.Restricted)]
    [InlineData("PAYROLL_MANAGER", false, false, ScreenSensitivityLevels.Pii)]
    [InlineData("READONLY_VIEWER", false, false, ScreenSensitivityLevels.Public)]
    public void ScreenSensitivityResolver_EvaluatesRoleTokensWithoutOverElevation(
        string role,
        bool canExecute,
        bool canUpdate,
        string expected)
    {
        string actual = ScreenSensitivityResolver.ResolveMaxSensitivity(
            isSuperAdmin: false,
            roles: new[] { role },
            canExecute: canExecute,
            canUpdate: canUpdate);

        actual.Should().Be(expected);
    }

    [Fact]
    public async Task QaTester_ReceivesOnlyDatabaseGrantedPermissions_ZeroHardcodedBypass()
    {
        await using var db = IdealBehaviorTestHarness.CreateInMemoryDb();
        const int tenantId = 107;
        const int qaUserId = 11;

        db.MenuNavigationNodes.AddRange(
            new MenuNavigationNode(121, "ITM_FLEET_UNITS", 120, "Units", "Unidades", "Truck", "Fleet.UnitBrowser", "/fleet/units", 1, "Fleet"),
            new MenuNavigationNode(311, "ITM_BILLING_INVOICES", 310, "Invoices", "Facturas", "FileText", "Billing.CfdiInvoiceBrowser", "/billing/invoices", 2, "Billing"),
            new MenuNavigationNode(811, "ITM_EXEC_BI", 810, "Executive BI", "Tablero BI", "BarChart3", "Executive.ExecutiveBiDashboard", "/executive/bi", 3, "Executive"));

        db.ScreenManifests.AddRange(
            new ScreenManifest { MenuNodeId = 121, ScreenKey = "Fleet.UnitBrowser", ModuleCode = "FLEET", RoutePath = "/fleet/units", TitleEs = "Unidades", TitleEn = "Units", RequiredPermission = "FLEET_MASTER_VIEW", MinSensitivityLevel = ScreenSensitivityLevels.Internal, IsActive = true },
            new ScreenManifest { MenuNodeId = 311, ScreenKey = "Billing.CfdiInvoiceBrowser", ModuleCode = "BILLING", RoutePath = "/billing/invoices", TitleEs = "Facturas", TitleEn = "Invoices", RequiredPermission = "BILLING_VIEW", MinSensitivityLevel = ScreenSensitivityLevels.Internal, IsActive = true },
            new ScreenManifest { MenuNodeId = 811, ScreenKey = "Executive.ExecutiveBiDashboard", ModuleCode = "EXECUTIVE", RoutePath = "/executive/bi", TitleEs = "BI", TitleEn = "BI", RequiredPermission = "EXECUTIVE_VIEW", MinSensitivityLevel = ScreenSensitivityLevels.Restricted, IsActive = true });

        await IdealBehaviorTestHarness.SeedMinimalTenantAndUserAsync(
            db, tenantId, qaUserId, "qa.tester", "QA_EVALUATOR", new[] { 121, 311 }, isSuperAdmin: false);

        // Explicit deny-wins override on node 311; node 811 is never granted
        db.UserPermissionOverrides.Add(new UserPermissionOverride(1, qaUserId, tenantId, 311, Permissions.View, isGranted: false));
        await db.SaveChangesAsync();

        CopilotPromptContext? capturedContext = null;
        var capturingProvider = new CapturingCopilotProvider(ctx => capturedContext = ctx);
        var (_, _, _, copilot, _) = IdealBehaviorTestHarness.BuildStack(
            db,
            aiProviders: new ICopilotAiProvider[] { capturingProvider });

        var sessionRes = await copilot.CreateSessionAsync(
            tenantId, qaUserId, "qa.tester", "QA Tester",
            new CreateSupportSessionRequestDto("Fleet.UnitBrowser", "Unidades", "Permisos", "¿Qué pantallas puedo ver?", null, "es"));
        sessionRes.IsSuccess.Should().BeTrue();
        capturedContext.Should().NotBeNull();
        capturedContext!.AvailableModules.Should().NotBeNull();
        capturedContext.AvailableModules!.Select(m => m.RouteKey).Should().Contain("Fleet.UnitBrowser");
        capturedContext.AvailableModules!.Select(m => m.RouteKey).Should().NotContain("Billing.CfdiInvoiceBrowser");
        capturedContext.AvailableModules!.Select(m => m.RouteKey).Should().NotContain("Executive.ExecutiveBiDashboard");
        capturedContext.ActiveUserPermissions.Should().Contain(p => p.Contains("Unidades", StringComparison.OrdinalIgnoreCase));
        capturedContext.ActiveUserPermissions.Should().NotContain(p => p.Contains("Facturas", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task OperationalRecordLookup_AuthorizedNonSuperAdmin_QueriesWorkOrdersAndInvoices()
    {
        await using var db = IdealBehaviorTestHarness.CreateInMemoryDb();
        const int tenantId = 109;
        const int userId = 41;

        db.MenuNavigationNodes.AddRange(
            new MenuNavigationNode(211, "ITM_WORKSHOP_WO", 210, "Work Orders", "Órdenes de Taller", "Wrench", "Workshop.WorkOrderBrowser", "/workshop/orders", 1, "Workshop"),
            new MenuNavigationNode(311, "ITM_BILLING_INV", 310, "Invoices", "Facturas", "FileText", "Billing.CfdiInvoiceBrowser", "/billing/invoices", 2, "Billing"));

        db.ScreenManifests.AddRange(
            new ScreenManifest { MenuNodeId = 211, ScreenKey = "Workshop.WorkOrderBrowser", ModuleCode = "WORKSHOP", RoutePath = "/workshop/orders", TitleEs = "Órdenes de Taller", TitleEn = "Work Orders", RequiredPermission = "WORKSHOP_VIEW", MinSensitivityLevel = ScreenSensitivityLevels.Internal, IsActive = true },
            new ScreenManifest { MenuNodeId = 311, ScreenKey = "Billing.CfdiInvoiceBrowser", ModuleCode = "BILLING", RoutePath = "/billing/invoices", TitleEs = "Facturas", TitleEn = "Invoices", RequiredPermission = "BILLING_VIEW", MinSensitivityLevel = ScreenSensitivityLevels.Internal, IsActive = true });

        db.TenantFeatureFlags.Add(new TenantFeatureFlag { CompanyId = 0, FlagKey = "Copilot.AllowRecordLevelLookup", IsEnabled = true, FlagValue = "true", Category = "SECURITY" });
        await IdealBehaviorTestHarness.SeedMinimalTenantAndUserAsync(db, tenantId, userId, "ops.coord", "OPERADOR", new[] { 211, 311 });

        var wo = new WorkOrder(tenantId, "OT-9001", "CORRECTIVO", 10, "TR-01", 1, "Taller Norte", 185000, "Falla freno", null, "ops.coord");
        var inv = new Invoice("5501", "F", tenantId, 20, "CLIE850101ABC", "Cliente Norte SA", "601", "64000", "G03");
        inv.AddItem("78101800", "Flete nacional", "E48", "Servicio", 1m, 15000m);
        db.WorkOrders.Add(wo);
        db.Invoices.Add(inv);
        await db.SaveChangesAsync();

        var (_, _, lookup, _, _) = IdealBehaviorTestHarness.BuildStack(db);
        var woRes = await lookup.QueryRecordsAsync(userId, tenantId, false, new[] { "OPERADOR" }, new OperationalRecordLookupRequest("work_orders"));
        woRes.IsSuccess.Should().BeTrue();
        woRes.Value.TotalReturned.Should().Be(1);
        woRes.Value.Records[0].Identifier.Should().Be("OT-9001");
        woRes.Value.Records[0].Fields.Should().NotContainKey("TotalCost");

        var invRes = await lookup.QueryRecordsAsync(userId, tenantId, false, new[] { "OPERADOR" }, new OperationalRecordLookupRequest("invoices"));
        invRes.IsSuccess.Should().BeTrue();
        invRes.Value.TotalReturned.Should().Be(1);
        invRes.Value.Records[0].Identifier.Should().Be("F-5501");
        invRes.Value.Records[0].Fields.Should().NotContainKey("ClientRfc");
        invRes.Value.Records[0].Fields.Should().NotContainKey("Total");
    }

    private sealed class CapturingCopilotProvider : ICopilotAiProvider
    {
        private readonly Action<CopilotPromptContext> _onCapture;
        public string ProviderKey => "LOCAL_RULE_ENGINE";

        public CapturingCopilotProvider(Action<CopilotPromptContext> onCapture)
        {
            _onCapture = onCapture;
        }

        public Task<CopilotProviderReply> GenerateResponseAsync(CopilotPromptContext context, System.Threading.CancellationToken cancellationToken = default)
        {
            _onCapture(context);
            return Task.FromResult(new CopilotProviderReply(true, ProviderKey, "Captured.", 0.90m, "OK", 1));
        }
    }
}
