using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Contracts;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.Authorization.DTOs;
using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Authorization;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Vortex.PacEmulator.Models;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class Phase0SecurityHardeningAdversarialTests : RbacAdversarialTestBase
{
    public Phase0SecurityHardeningAdversarialTests(Vortex.Tests.ApiWebApplicationFactory factory) : base(factory)
    {
    }

    private async Task<string> LoginAndGetAccessTokenAsync(HttpClient client, string username, string password, int companyId)
    {
        var resp = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequestDto
        {
            Username = username,
            Password = password,
            CompanyId = companyId
        });
        resp.StatusCode.Should().Be(HttpStatusCode.OK, $"login for '{username}' on company {companyId} should succeed");
        var tokens = await resp.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOpts);
        tokens.Should().NotBeNull();
        return tokens!.AccessToken;
    }

    private static PacTimbradoRequest BuildStampRequest(string rfcEmisor) => new(
        Folio: "1001", Serie: "FA", FechaEmisionUtc: DateTime.UtcNow,
        RfcEmisor: rfcEmisor, NombreEmisor: "Vortex SA", RegimenFiscalEmisor: "601",
        LugarExpedicion: "64000", RfcReceptor: "XAXX010101000", NombreReceptor: "Cliente",
        DomicilioFiscalReceptor: "64000", RegimenFiscalReceptor: "616", UsoCFDI: "G03",
        FormaPago: "03", MetodoPago: "PUE", Moneda: "MXN", TipoDeComprobante: "I",
        SubTotal: 1000m, Total: 1160m, TotalImpuestosTrasladados: 160m, TotalImpuestosRetenidos: 0m,
        Conceptos: new[] { new PacConcepto("78101800", "SRV1", 1m, "E48", "Servicio", "Flete", 1000m, 1000m, "02", 160m, 0m) });

    private static HttpRequestMessage CreateTenantRequest(HttpMethod method, string uri, string token, int companyId, object? body = null)
    {
        var req = new HttpRequestMessage(method, uri);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        req.Headers.Add("X-Company-Id", companyId.ToString());
        if (body != null)
            req.Content = JsonContent.Create(body);
        return req;
    }

    [Fact]
    public async Task DynamicBrowserService_QueryAsync_StripsInjectedTenantFiltersAndEnforcesRequestCompanyId()
    {
        var sqlExecutorMock = new Mock<ISqlProcedureExecutor>();
        IDictionary<string, object?>? capturedParams = null;

        sqlExecutorMock
            .Setup(e => e.QueryDynamicListAsync(
                It.IsAny<string>(),
                It.IsAny<object?>(),
                It.IsAny<CommandType>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, object?, CommandType, CancellationToken>((_, parameters, _, _) =>
            {
                capturedParams = parameters as IDictionary<string, object?>;
            })
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(Array.Empty<IDictionary<string, object?>>()));

        var service = new DynamicBrowserService(sqlExecutorMock.Object);
        var request = new BrowserQueryRequest
        {
            BrowserKey = "ordenes-asignacion",
            CompanyId = 1,
            Filters = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
            {
                ["CompanyId"] = "2",
                ["idEmpresa"] = "2",
                ["company_id"] = "2",
                ["p_company_id"] = "2",
                ["@CompanyId"] = "2",
                ["Estatus"] = "ACTIVO"
            }
        };

        var result = await service.QueryAsync(request);

        result.IsSuccess.Should().BeTrue();
        capturedParams.Should().NotBeNull();
        capturedParams!["CompanyId"].Should().Be(1);
        capturedParams["idEmpresa"].Should().Be(1);
        capturedParams.Should().NotContainKey("company_id");
        capturedParams.Should().NotContainKey("p_company_id");
        capturedParams.Should().NotContainKey("@CompanyId");
        capturedParams["Estatus"].Should().Be("ACTIVO");
    }

    [Theory]
    [InlineData("CompanyId", true)]
    [InlineData("idEmpresa", true)]
    [InlineData("company_id", true)]
    [InlineData("p_company_id", true)]
    [InlineData("@CompanyId", true)]
    [InlineData("@idEmpresa", true)]
    [InlineData("Estatus", false)]
    [InlineData("filtro", false)]
    public void DynamicBrowserService_IsTenantFilterKey_IdentifiesAllTenantParameterVariants(string key, bool expected)
    {
        var method = typeof(DynamicBrowserService).GetMethod("IsTenantFilterKey", BindingFlags.Static | BindingFlags.NonPublic);
        method.Should().NotBeNull();

        bool actual = (bool)method!.Invoke(null, new object?[] { key })!;
        actual.Should().Be(expected);
    }

    [Fact]
    public void EndpointTenantResolver_ResolveStrictCompanyId_RejectsBodyMismatchWithZero()
    {
        var resolverType = typeof(Program).Assembly.GetType("Vortex.Api.Extensions.EndpointTenantResolver", throwOnError: true)!;
        var method = resolverType.GetMethod("ResolveStrictCompanyId", BindingFlags.Static | BindingFlags.NonPublic)!;

        int InvokeResolve(int? queryCompanyId, int? headerCompanyId, int? bodyCompanyId, ITenantContext tenantContext) =>
            (int)method.Invoke(null, new object?[] { queryCompanyId, headerCompanyId, bodyCompanyId, tenantContext })!;

        var ctxWithCompany1 = new TenantContext();
        ctxWithCompany1.SetTenant(1, "phase0.tester");

        InvokeResolve(null, null, 2, ctxWithCompany1).Should().Be(0, "bodyCompanyId=2 conflicts with tenantContext.CurrentCompanyId=1");
        InvokeResolve(2, null, null, ctxWithCompany1).Should().Be(0, "queryCompanyId=2 conflicts with tenantContext.CurrentCompanyId=1");
        InvokeResolve(null, 2, null, ctxWithCompany1).Should().Be(0, "headerCompanyId=2 conflicts with tenantContext.CurrentCompanyId=1");
        InvokeResolve(1, 1, 1, ctxWithCompany1).Should().Be(1, "matching scope must resolve to 1");

        var emptyCtx = new TenantContext();
        InvokeResolve(null, 1, 2, emptyCtx).Should().Be(0, "bodyCompanyId=2 conflicts with headerCompanyId=1");
        InvokeResolve(null, 1, 1, emptyCtx).Should().Be(1, "matching header and body company IDs must resolve to 1");
    }

    [Fact]
    public async Task RbacAdministrationService_SecurityAdminCompany3_BlockedFromEscalationAndCrossTenantLeak()
    {
        using var context = CreateInMemoryDbContext();
        var seeder = new DataSeederService(context);
        await seeder.SeedAsync();

        var company1OnlyUser = new SystemUser(
            0, "company1.only", "c1only@vortex.local", "Company 1 User",
            _passwordHasher.HashPassword("VortexDev2026!"), defaultCompanyId: 1, isSuperAdmin: false);
        context.SystemUsers.Add(company1OnlyUser);
        await context.SaveChangesAsync();
        context.UserCompanyAccesses.Add(new UserCompanyAccess(0, company1OnlyUser.Id, 1, isActive: true));
        await context.SaveChangesAsync();

        var securityAdmin = await context.SystemUsers.FirstAsync(u => u.Username == "seguridad");
        var adminUser = await context.SystemUsers.FirstAsync(u => u.Username == "admin");
        var traficoUser = await context.SystemUsers.FirstAsync(u => u.Username == "trafico");
        var superAdminRole = await context.SecurityRoles.FirstAsync(r => r.Code == "SUPER_ADMIN");

        var callerContext = new CurrentUserContext(context, new TenantContext());
        callerContext.SetUser(securityAdmin.Id, securityAdmin.Username, 3, isSuperAdmin: false, new[] { "SECURITY_ADMIN" });

        var service = new RbacAdministrationService(
            context, _passwordHasher, new Mock<IPermissionService>().Object,
            NullLogger<RbacAdministrationService>.Instance, callerContext);

        var createSuperAdmin = await service.CreateUserAsync(new CreateSystemUserCommand(
            "escalated.sa", "esc.sa@vortex.local", "Escalated SA", "VortexSecure2026!", 3,
            IsSuperAdmin: true, CompanyIds: new List<int> { 3 }));
        createSuperAdmin.IsFailure.Should().BeTrue();
        createSuperAdmin.ErrorCode.Should().Be("AUTH-403");

        var assignSuperAdminRole = await service.CreateUserAsync(new CreateSystemUserCommand(
            "escalated.role", "esc.role@vortex.local", "Escalated Role", "VortexSecure2026!", 3,
            IsSuperAdmin: false, CompanyIds: new List<int> { 3 },
            Roles: new List<UserRoleAssignmentInputDto> { new(superAdminRole.Id, 3) }));
        assignSuperAdminRole.IsFailure.Should().BeTrue();
        assignSuperAdminRole.ErrorCode.Should().Be("AUTH-403");

        var assignCompany1OnCreate = await service.CreateUserAsync(new CreateSystemUserCommand(
            "cross.tenant", "cross@vortex.local", "Cross Tenant", "VortexSecure2026!", 1,
            IsSuperAdmin: false, CompanyIds: new List<int> { 1 }));
        assignCompany1OnCreate.IsFailure.Should().BeTrue();
        assignCompany1OnCreate.ErrorCode.Should().Be("AUTH-403");

        var assignCompany1Existing = await service.AssignUserCompaniesAsync(
            traficoUser.Id, new AssignUserCompaniesCommand(new List<int> { 1, 3 }));
        assignCompany1Existing.IsFailure.Should().BeTrue();
        assignCompany1Existing.ErrorCode.Should().Be("AUTH-403");

        var resetAdminPwd = await service.ResetUserPasswordAsync(
            adminUser.Id, new AdminResetUserPasswordCommand("TamperedPass2026!"));
        resetAdminPwd.IsFailure.Should().BeTrue();
        resetAdminPwd.ErrorCode.Should().Be("AUTH-403");

        var listUsers = await service.GetUsersAsync(null);
        listUsers.IsSuccess.Should().BeTrue();
        listUsers.Value.Should().NotContain(u => u.IsSuperAdmin);
        listUsers.Value.Should().NotContain(u => u.Username == "admin");
        listUsers.Value.Should().NotContain(u => u.Username == "company1.only");
        listUsers.Value.Should().Contain(u => u.Username == "trafico");
    }

    [Fact]
    public async Task SystemAdministrationRbacEndpoints_Node912_BlocksSecurityAdminEscalationWith403Auth403()
    {
        using var client = _factory.CreateClient();
        string token = await LoginAndGetAccessTokenAsync(client, "seguridad", "VortexDev2026!", 3);

        using var createSaReq = CreateTenantRequest(HttpMethod.Post, "/api/v1/system-administration/users", token, 3,
            new CreateSystemUserCommand("http.esc.sa", "http.esc@vortex.local", "HTTP Escalation", "VortexSecure2026!", 3, IsSuperAdmin: true, CompanyIds: new List<int> { 3 }));
        var createSaResp = await client.SendAsync(createSaReq);
        createSaResp.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await createSaResp.Content.ReadAsStringAsync()).Should().Contain("AUTH-403");

        using var resetAdminReq = CreateTenantRequest(HttpMethod.Post, "/api/v1/system-administration/users/1/reset-password", token, 3,
            new AdminResetUserPasswordCommand("TamperedPass2026!"));
        var resetAdminResp = await client.SendAsync(resetAdminReq);
        resetAdminResp.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await resetAdminResp.Content.ReadAsStringAsync()).Should().Contain("AUTH-403");

        using var listReq = CreateTenantRequest(HttpMethod.Get, "/api/v1/system-administration/users", token, 3);
        var listResp = await client.SendAsync(listReq);
        listResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var users = await listResp.Content.ReadFromJsonAsync<List<SystemUserSummaryDto>>(JsonOpts);
        users.Should().NotBeNull();
        users!.Should().NotContain(u => u.IsSuperAdmin || u.Username == "admin");
    }

    [Fact]
    public async Task PacEmulatorEndpoints_StampCfdi_Returns401Unauthenticated_And403ForFleetManager()
    {
        var stampRequest = BuildStampRequest("VNO180612AB4");

        using var anonClient = _factory.CreateClient();
        var anonResp = await anonClient.PostAsJsonAsync("/api/v1/pac-emulator/stamp-cfdi", stampRequest);
        anonResp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        using var fleetClient = _factory.CreateClient();
        string fleetToken = await LoginAndGetAccessTokenAsync(fleetClient, "trafico", "VortexDev2026!", 3);
        using var fleetReq = CreateTenantRequest(HttpMethod.Post, "/api/v1/pac-emulator/stamp-cfdi", fleetToken, 3, stampRequest);
        var fleetResp = await fleetClient.SendAsync(fleetReq);
        fleetResp.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task PacEmulatorEndpoints_EnforcesCompanyRfcOnStamp_AndUuidOwnershipOnStatusAndCancel()
    {
        using var client = _factory.CreateClient();
        string billingToken = await LoginAndGetAccessTokenAsync(client, "facturacion", "VortexDev2026!", 3);

        using var crossRfcReq = CreateTenantRequest(
            HttpMethod.Post, "/api/v1/pac-emulator/stamp-cfdi", billingToken, 3, BuildStampRequest("VTX010101XYZ"));
        var crossRfcResp = await client.SendAsync(crossRfcReq);
        crossRfcResp.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await crossRfcResp.Content.ReadAsStringAsync()).Should().Contain("TENANT_MISMATCH");

        string adminToken = await LoginAndGetAccessTokenAsync(client, "admin", "VortexDev2026!", 1);
        using var c1StampReq = CreateTenantRequest(
            HttpMethod.Post, "/api/v1/pac-emulator/stamp-cfdi", adminToken, 1, BuildStampRequest("VTX010101XYZ"));
        var c1StampResp = await client.SendAsync(c1StampReq);
        c1StampResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var stamped = await c1StampResp.Content.ReadFromJsonAsync<PacTimbradoResult>(JsonOpts);
        stamped.Should().NotBeNull();

        using var statusReq = CreateTenantRequest(HttpMethod.Get, $"/api/v1/pac-emulator/status/{stamped!.Uuid}", billingToken, 3);
        var statusResp = await client.SendAsync(statusReq);
        statusResp.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await statusResp.Content.ReadAsStringAsync()).Should().Contain("TENANT_MISMATCH");

        using var cancelReq = CreateTenantRequest(HttpMethod.Post, "/api/v1/pac-emulator/cancel", billingToken, 3,
            new PacCancelacionRequest(stamped.Uuid, "VNO180612AB4", "XAXX010101000", 1160m, "02"));
        var cancelResp = await client.SendAsync(cancelReq);
        cancelResp.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await cancelResp.Content.ReadAsStringAsync()).Should().Contain("TENANT_MISMATCH");
    }

    [Fact]
    public async Task SystemAdministrationD0190_SaveLegacyUserPermissions_RejectsBodyCompanyMismatchWith403TenantMismatch()
    {
        using var client = _factory.CreateClient();
        string secToken = await LoginAndGetAccessTokenAsync(client, "seguridad", "VortexDev2026!", 3);

        using var req = CreateTenantRequest(
            HttpMethod.Post,
            "/api/v1/system-administration/legacy/user-permissions/save",
            secToken,
            3,
            new SaveLegacyUserPermissionsRequest(CompanyId: 1, TargetUserId: 2, AccessGrantIds: new[] { 111 }));
        var resp = await client.SendAsync(req);
        resp.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await resp.Content.ReadAsStringAsync()).Should().Contain("TENANT_MISMATCH");
    }

    [Fact]
    public async Task PermissionEnforcementMiddleware_EnforcesStorageAndScreenControl_AndAllowsBrowserQueryForViewer()
    {
        using var client = _factory.CreateClient();

        string fleetToken = await LoginAndGetAccessTokenAsync(client, "trafico", "VortexDev2026!", 3);
        using var storageReq = CreateTenantRequest(HttpMethod.Get, "/api/v1/storage/documents/3/sample.pdf", fleetToken, 3);
        var storageResp = await client.SendAsync(storageReq);
        storageResp.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        using var manifestsReq = CreateTenantRequest(HttpMethod.Get, "/api/v1/screen-control/manifests", fleetToken, 3);
        var manifestsResp = await client.SendAsync(manifestsReq);
        manifestsResp.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        using var selfFlagsReq = CreateTenantRequest(HttpMethod.Get, "/api/v1/navigation/screen-control/flags", fleetToken, 3);
        var selfFlagsResp = await client.SendAsync(selfFlagsReq);
        selfFlagsResp.StatusCode.Should().Be(HttpStatusCode.OK);

        string viewerToken = await LoginAndGetAccessTokenAsync(client, "bi", "VortexDev2026!", 3);
        using var browserQueryReq = CreateTenantRequest(HttpMethod.Post, "/api/v1/browsers/ordenes-asignacion/query", viewerToken, 3,
            new BrowserQueryRequest { BrowserKey = "ordenes-asignacion", CompanyId = 3 });
        var browserQueryResp = await client.SendAsync(browserQueryReq);
        browserQueryResp.StatusCode.Should().Be(HttpStatusCode.OK);

        using var createAreaReq = CreateTenantRequest(HttpMethod.Post, "/api/v1/areas-trabajo/", viewerToken, 3,
            new { IdEmpresa = 3, Nombre = "Blocked Create" });
        var createAreaResp = await client.SendAsync(createAreaReq);
        createAreaResp.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        string treasuryToken = await LoginAndGetAccessTokenAsync(client, "tesoreria", "VortexDev2026!", 3);
        using var reopenReq = CreateTenantRequest(HttpMethod.Post, "/api/v1/accounting/fiscal-periods/reopen", treasuryToken, 3,
            new ReopenPeriodRequest(2026, 1, "Unauthorized reopen check"));
        var reopenResp = await client.SendAsync(reopenReq);
        reopenResp.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await reopenResp.Content.ReadAsStringAsync()).Should().Contain("AUTH-403");
    }

    [Fact]
    public async Task PermissionService_FleetManagerAccessesTripTracking_AndQaTesterReliesStrictlyOnDbRoleAndOverride()
    {
        using var context = CreateInMemoryDbContext();
        var seeder = new DataSeederService(context);
        await seeder.SeedAsync();

        using var memoryCache = new MemoryCache(new MemoryCacheOptions());
        var permissionService = new PermissionService(context, memoryCache, NullLogger<PermissionService>.Instance);

        var trafico = await context.SystemUsers.FirstAsync(u => u.Username == "trafico");
        (await permissionService.HasPermissionAsync(trafico.Id, 3, "Fleet.TripTrackingManagement", Permissions.View)).Value.Should().BeTrue();
        (await permissionService.HasPermissionAsync(trafico.Id, 3, "Fleet.TripTrackingManagement", Permissions.Execute)).Value.Should().BeTrue();
        (await permissionService.HasPermissionAsync(trafico.Id, 3, "Fleet.TripTrackingManagement", Permissions.Delete)).Value.Should().BeFalse();
        (await permissionService.HasPermissionAsync(trafico.Id, 3, "Billing.CfdiInvoiceBrowser", Permissions.View)).Value.Should().BeFalse();

        var qaTester = await context.SystemUsers.FirstAsync(u => u.Username == "qa.tester");
        qaTester.IsSuperAdmin.Should().BeFalse();

        (await permissionService.HasPermissionAsync(qaTester.Id, 1, "Fleet.UnitBrowser", Permissions.View)).Value.Should().BeTrue();
        (await permissionService.HasPermissionAsync(qaTester.Id, 1, "Fleet.UnitBrowser", Permissions.Create)).Value.Should().BeTrue();
        (await permissionService.HasPermissionAsync(qaTester.Id, 1, "Fleet.UnitBrowser", Permissions.Delete)).Value.Should().BeFalse();

        var qaUnitPerm = await context.RoleMenuPermissions.FirstAsync(p => p.RoleId == 11 && p.MenuNodeId == 121);
        qaUnitPerm.CanDelete = true;
        var qaOverrides = await context.UserPermissionOverrides.Where(o => o.UserId == qaTester.Id).ToListAsync();
        context.UserPermissionOverrides.RemoveRange(qaOverrides);
        await context.SaveChangesAsync();
        await permissionService.InvalidateUserCacheAsync(qaTester.Id);

        (await permissionService.HasPermissionAsync(qaTester.Id, 1, "Fleet.UnitBrowser", Permissions.Delete)).Value
            .Should().BeTrue("removing DB deny-delete override must immediately change Delete permission");

        var qaRoles = await context.UserRoleAssignments.Where(ura => ura.UserId == qaTester.Id).ToListAsync();
        context.UserRoleAssignments.RemoveRange(qaRoles);
        await context.SaveChangesAsync();
        await permissionService.InvalidateUserCacheAsync(qaTester.Id);

        (await permissionService.HasPermissionAsync(qaTester.Id, 1, "Fleet.UnitBrowser", Permissions.View)).Value
            .Should().BeFalse("removing DB QA_EVALUATOR role assignment must revoke View permission (no hardcoded username bypass)");
    }
}
