using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Identity;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01121EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01121EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var seeder = scope.ServiceProvider.GetRequiredService<DataSeederService>();
            await seeder.SeedAsync();
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            if (!await db.Companies.IgnoreQueryFilters().AnyAsync(c => c.Id == CompanyTwo))
            {
                db.Companies.Add(new Company(CompanyTwo, "Vortex Logistics Dos SA", "Vortex Dos", "VLD020202BBB", "VL2"));
                await db.SaveChangesAsync();
            }
        }

        var loginResp = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequestDto
        {
            Username = "admin",
            Password = "VortexDev2026!",
            CompanyId = CompanyOne
        });
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await loginResp.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOptions);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task AllD01121Routes_ShouldRequireAuthorization()
    {
        using var anon = _factory.CreateClient();
        (await anon.GetAsync("/api/v1/payroll/legacy/lista-raya/catalogs?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/legacy/lista-raya-accumulated?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/legacy/lista-raya-stamped-accumulated?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/carta-porte-addendas/legacy/massive-addendas/catalog?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/carta-porte-addendas/legacy/massive-addendas/template/1?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/carta-porte-addendas/legacy/massive-addendas/interfactura-pending?companyId=1&clientId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/automated-reports-bi/legacy/graphic-groups?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/automated-reports-bi/legacy/graphic-groups/1/charts?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/general-ledger/legacy/accounting-periods-admin?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/general-ledger/legacy/accounting-period-modules?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PayrollAndMassiveAddendasD01121Endpoints_ShouldWorkWithTenantIsolation()
    {
        int templateId;
        var uuid = $"D01121-{Guid.NewGuid():N}".ToUpperInvariant();

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var pType = new PayrollPeriodTypeCatalogLegacyRecord { CompanyId = CompanyOne, Nombre = "CATORCENAL-D121", IsActive = true };
            db.PayrollPeriodTypeCatalogLegacyRecords.Add(pType);
            await db.SaveChangesAsync();

            db.PayrollListaRayaAccumulatedRecords.Add(new PayrollListaRayaAccumulatedRecord
            {
                CompanyId = CompanyOne,
                PayrollNumber = "API-LR-1",
                PeriodNumber = 5,
                PeriodTypeId = pType.Id,
                OperatorName = "Operador API ListaRaya",
                IsStamped = true,
                StampUuid = uuid,
                NetPayAmount = 4200.50m
            });

            var tpl = new MassiveAddendaTemplateConfig
            {
                CompanyId = CompanyOne,
                AddendaCode = "API-ADD",
                AddendaName = "Addenda API Test",
                TemplateFileName = "LayoutApi",
                IsInterfactura = false,
                IsActive = true
            };
            db.MassiveAddendaTemplateConfigs.Add(tpl);
            await db.SaveChangesAsync();
            templateId = tpl.Id;

            db.MassiveAddendaColumnRules.Add(new MassiveAddendaColumnRule
            {
                CompanyId = CompanyOne,
                TemplateConfigId = templateId,
                ColumnLetter = "A",
                ColumnHeader = "FOLIO",
                DataTypeRule = "TEXTO",
                IsRequired = true,
                ColumnOrder = 1
            });

            var inv = new Invoice("API-100", "A", CompanyOne, 77, "CLI770101XX1", "Cliente API 77", "601", "64000", "G03");
            inv.MarkAsStamped(uuid, DateTime.UtcNow, "000010000005", "s", "sat", "cad", "qr", "<xml/>");
            db.Invoices.Add(inv);
            await db.SaveChangesAsync();
        }

        var catalogs = await _client.GetFromJsonAsync<ListaRayaCatalogsResponseDto>(
            "/api/v1/payroll/legacy/lista-raya/catalogs?companyId=1", JsonOptions);
        catalogs!.PeriodTypes.Should().Contain(pt => pt.Name == "CATORCENAL-D121");

        var stamped = await _client.GetFromJsonAsync<ListaRayaAccumulatedReportResponseDto>(
            "/api/v1/payroll/legacy/lista-raya-stamped-accumulated?companyId=1&payrollNumber=API-LR-1", JsonOptions);
        stamped!.StampedOnly.Should().BeTrue();
        stamped.TotalNetPay.Should().Be(4200.50m);

        var otherCompany = await _client.GetFromJsonAsync<ListaRayaAccumulatedReportResponseDto>(
            "/api/v1/payroll/legacy/lista-raya-accumulated?companyId=2&payrollNumber=API-LR-1", JsonOptions);
        otherCompany!.TotalRecords.Should().Be(0);

        var tplResp = await _client.GetFromJsonAsync<MassiveAddendaTemplateMetadataDto>(
            $"/api/v1/carta-porte-addendas/legacy/massive-addendas/template/{templateId}?companyId=1", JsonOptions);
        tplResp!.DownloadPath.Should().Be("~/Layouts/LayoutApi.xlsx");

        var processResp = await _client.PostAsJsonAsync(
            "/api/v1/carta-porte-addendas/legacy/massive-addendas/process?companyId=1",
            new ProcessMassiveAddendaUploadRequest(CompanyOne, templateId, 77, 1, "api.qa",
                [new MassiveAddendaUploadRowRequest(uuid, new Dictionary<string, string?> { ["A"] = "ORD-1" })]));
        processResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var processDto = await processResp.Content.ReadFromJsonAsync<ProcessMassiveAddendaUploadResponseDto>(JsonOptions);
        processDto!.Message.Should().Be("Actualizado Correctamente");
    }

    [Fact]
    public async Task GraphicGroupsAndAccountingPeriodsAdminD01121Endpoints_ShouldWorkEndToEnd()
    {
        int chartId;
        int periodId;
        int moduleId;
        string dynamicToken = $"t-{Guid.NewGuid():N}";
        string qaUser = $"qa_{Guid.NewGuid():N}"[..16];

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var hasher = new Pbkdf2PasswordHasher();

            db.SystemUsers.Add(new SystemUser(
                0,
                qaUser,
                $"{qaUser}@vortex.local",
                "QA Accounting",
                hasher.HashPassword(dynamicToken),
                CompanyOne));

            var chart = new KpiChartCatalogRecord { CompanyId = CompanyOne, ChartCode = "KPI-API-1", ChartName = "KPI API Test", IsActive = true };
            db.KpiChartCatalogRecords.Add(chart);

            var period = new AccountingPeriod
            {
                CompanyId = CompanyOne,
                FiscalYear = 2029,
                PeriodNumber = 4,
                StartDateUtc = new DateTime(2029, 4, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDateUtc = new DateTime(2029, 4, 30, 0, 0, 0, DateTimeKind.Utc),
                Status = "ABIERTO"
            };
            db.AccountingPeriods.Add(period);

            var mod = new AccountingPeriodModuleStatusRecord
            {
                CompanyId = CompanyOne,
                FiscalYear = 2029,
                PeriodNumber = 4,
                ModuleName = "TESORERIA",
                Status = "Abierto"
            };
            db.AccountingPeriodModuleStatusRecords.Add(mod);
            await db.SaveChangesAsync();

            chartId = chart.Id;
            periodId = period.Id;
            moduleId = mod.Id;
        }

        var saveGrp = await _client.PostAsJsonAsync(
            "/api/v1/automated-reports-bi/legacy/graphic-groups?companyId=1",
            new SaveGraphicGroupAdminRequest(CompanyOne, null, $"Grupo API {Guid.NewGuid():N}", "Desc", "LOGISTICA", true, qaUser));
        saveGrp.StatusCode.Should().Be(HttpStatusCode.OK);
        var grp = await saveGrp.Content.ReadFromJsonAsync<GraphicGroupAdminDto>(JsonOptions);

        var assignResp = await _client.PostAsJsonAsync(
            "/api/v1/automated-reports-bi/legacy/graphic-groups/charts/assign?companyId=1",
            new BatchGraphicGroupAssignmentRequest(CompanyOne, grp!.Id, [chartId], qaUser));
        assignResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var assignDto = await assignResp.Content.ReadFromJsonAsync<BatchGraphicGroupAssignmentResponseDto>(JsonOptions);
        assignDto!.ProcessedSuccessCount.Should().Be(1);

        var modToggleBad = await _client.PostAsJsonAsync(
            "/api/v1/general-ledger/legacy/accounting-period-modules/toggle?companyId=1",
            new ToggleAccountingPeriodModuleStatusRequest(CompanyOne, moduleId, "CERRAR", "Cierre API", "invalid", qaUser));
        modToggleBad.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var modToggleOk = await _client.PostAsJsonAsync(
            "/api/v1/general-ledger/legacy/accounting-period-modules/toggle?companyId=1",
            new ToggleAccountingPeriodModuleStatusRequest(CompanyOne, moduleId, "CERRAR", "Cierre API", dynamicToken, qaUser));
        modToggleOk.StatusCode.Should().Be(HttpStatusCode.OK);
        var modDto = await modToggleOk.Content.ReadFromJsonAsync<AccountingPeriodModuleStatusRowDto>(JsonOptions);
        modDto!.Status.Should().Be("Cerrado");

        var togglePeriodOk = await _client.PostAsJsonAsync(
            $"/api/v1/general-ledger/legacy/accounting-periods-admin/{periodId}/toggle-status?companyId=1",
            new AccountingPeriodStatusActionRequest(CompanyOne, qaUser));
        togglePeriodOk.StatusCode.Should().Be(HttpStatusCode.OK);
        var closedPeriod = await togglePeriodOk.Content.ReadFromJsonAsync<AccountingPeriodAdminSummaryRowDto>(JsonOptions);
        closedPeriod!.Status.Should().Be("Cerrado");
    }
}
