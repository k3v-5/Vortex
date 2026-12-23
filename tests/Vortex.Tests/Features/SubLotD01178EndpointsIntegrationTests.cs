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
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Features.Security.Services;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01178EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01178EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
        if (!_client.DefaultRequestHeaders.Contains("X-Company-Id"))
            _client.DefaultRequestHeaders.Add("X-Company-Id", CompanyOne.ToString());
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public async Task Endpoints_UnauthenticatedRequests_ShouldReturnUnauthorized()
    {
        using var anon = _factory.CreateClient();

        (await anon.GetAsync("/api/v1/fleet/units/monitoring-panel-v3?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/accounting-parameters?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/executive-bi/volumetric-control-parameters?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/cxp-installments?companyId=1&cxpInvoiceId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/executive-bi/engine-cut-logs?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/purchase-order-line-items-report?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldPersistAndExecuteAllD01178Flows()
    {
        var today = DateTime.UtcNow.Date;

        var savePanel = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/monitoring-panel-v3",
            new SaveMonitoringPanelV3IndicatorLegacyRequest(1, "PANEL_CARD", "En Patio V3", "11", "Demora", "2", TimerRefreshIntervalMs: 60000, SortOrder: 1, User: "admin"));
        savePanel.StatusCode.Should().Be(HttpStatusCode.OK);
        var panelDash = await _client.GetFromJsonAsync<MonitoringPanelV3DashboardLegacyDto>(
            "/api/v1/fleet/units/monitoring-panel-v3?companyId=1", JsonOptions);
        panelDash!.RefreshTimerIntervalMs.Should().Be(60000);
        panelDash.PanelCards.Should().Contain(x => x.Slot1.Title == "En Patio V3" && x.Slot1.ThemeTone == "primary-blue");

        var saveParam = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/accounting-parameters",
            new SaveAccountingParameterConfigLegacyRequest(null, 1, "CXP", "PAR_HTTP", "SI", 500, "2105-01", "Proveedores", "Param HTTP", true, "SI, NO", true, "ACTIVA", "admin"));
        saveParam.StatusCode.Should().Be(HttpStatusCode.OK);
        var paramList = await _client.GetFromJsonAsync<List<AccountingParameterConfigLegacyDto>>(
            "/api/v1/corporate-governance/accounting-parameters?companyId=1&filter=PAR_HTTP", JsonOptions);
        paramList.Should().ContainSingle(x => x.ParameterKey == "PAR_HTTP");

        var saveVolHeader = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/volumetric-control-parameters",
            new SaveVolumetricControlHeaderLegacyRequest(1, 21.5m, "TERMINAL PEMEX TULA", "admin"));
        saveVolHeader.StatusCode.Should().Be(HttpStatusCode.OK);
        var volCfg = await saveVolHeader.Content.ReadFromJsonAsync<VolumetricControlConfigLegacyDto>(JsonOptions);

        var addVolProd = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/volumetric-control-parameters/products",
            new AddVolumetricControlSatProductLegacyRequest(1, volCfg!.Id, "15101505", "GASOLINA REGULAR", "admin"));
        addVolProd.StatusCode.Should().Be(HttpStatusCode.OK);
        var dupVolProd = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/volumetric-control-parameters/products",
            new AddVolumetricControlSatProductLegacyRequest(1, volCfg.Id, "15101505", "GASOLINA REGULAR", "admin"));
        dupVolProd.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var saveCxp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/cxp-installments",
            new SaveCxpInvoiceInstallmentLegacyRequest(null, 1, 7801, 2000m, today, 10, "2101-01", 20, "1102-01", true, 2, "admin"));
        saveCxp.StatusCode.Should().Be(HttpStatusCode.OK);
        var cxpRows = await saveCxp.Content.ReadFromJsonAsync<List<CxpInvoiceInstallmentLegacyDto>>(JsonOptions);
        cxpRows.Should().HaveCount(2);

        var genPol = await _client.PostAsync(
            $"/api/v1/treasury/accounts/cxp-installments/{cxpRows![0].Id}/generate-policy?companyId=1&user=admin", null);
        genPol.StatusCode.Should().Be(HttpStatusCode.OK);

        using (var scope = _factory.Services.CreateScope())
        {
            var sec = scope.ServiceProvider.GetRequiredService<ISecurityEscortService>();
            await sec.ExecuteEngineCutProtocolLegacyAsync(new ExecuteEngineCutProtocolLegacyRequest(
                1, 780, "TR-780", "864501040007788", "Activar", "DETENCION_SEGURA", "admin", "FMB640", "8110007788", 10, "12.8V", "96%", "25.68", "-100.31"));
        }

        var cutLogs = await _client.GetFromJsonAsync<RemoteEngineCutLogSummaryLegacyDto>(
            "/api/v1/executive-bi/engine-cut-logs?companyId=1&imei=864501040007788", JsonOptions);
        cutLogs!.Items.Should().ContainSingle(x => x.CommandText == "setdigout 1111");

        var savePoLine = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/purchase-order-line-items-report",
            new SavePurchaseOrderLineReportLegacyRequest(1, 7850, today, "Proveedor HTTP", "Bujia Diesel", "BJ-78", "PZA", 5m, 120m, 600m, "FAC-785", "ENT-785", "admin"));
        savePoLine.StatusCode.Should().Be(HttpStatusCode.OK);
        var poReport = await _client.GetFromJsonAsync<PurchaseOrderLineReportSummaryLegacyDto>(
            "/api/v1/corporate-governance/purchase-order-line-items-report?companyId=1&orderNumber=7850", JsonOptions);
        poReport!.TotalAmount.Should().Be(600m);
    }
}
