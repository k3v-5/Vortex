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
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01177EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01177EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/corporate-governance/vendor-purchase-orders?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/workshop/billable-maintenance-orders?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/workshop/billable-maintenance-orders/export-excel?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/mass-payments/candidates?companyId=1&clientId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/pending-policy-deposits?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/monitoring-panel?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldPersistAndExecuteAllD01177Flows()
    {
        var today = DateTime.UtcNow.Date;

        var savePo = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/vendor-purchase-orders",
            new SaveVendorPurchaseOrderBrowseLegacyRequest(1, 7701, "OC-7701", "Proveedora MTY", "Comprador", "admin", today, 2, 1200m, 1392m, "AUTORIZADA", true, "admin"));
        savePo.StatusCode.Should().Be(HttpStatusCode.OK);
        var poList = await _client.GetFromJsonAsync<List<VendorPurchaseOrderBrowseLegacyDto>>(
            "/api/v1/corporate-governance/vendor-purchase-orders?companyId=1&orderFolio=OC-7701", JsonOptions);
        poList.Should().ContainSingle(x => x.PurchaseOrderId == 7701);

        var saveMtto = await _client.PostAsJsonAsync(
            "/api/v1/workshop/billable-maintenance-orders",
            new SaveBillableMaintenanceOrderLegacyRequest(1, 7702, "TR-7702", "MTY", 90, "Cliente Mtto", true, today, 2m, 2500m, "admin"));
        saveMtto.StatusCode.Should().Be(HttpStatusCode.OK);
        var savedMtto = await saveMtto.Content.ReadFromJsonAsync<BillableMaintenanceOrderLegacyDto>(JsonOptions);

        var updHours = await _client.PutAsJsonAsync(
            "/api/v1/workshop/billable-maintenance-orders/quoted-hours",
            new UpdateMaintenanceOrderQuotedHoursLegacyRequest(1, savedMtto!.Id, 5.5m, "admin"));
        updHours.StatusCode.Should().Be(HttpStatusCode.OK);

        var excelResp = await _client.GetFromJsonAsync<List<BillableMaintenanceExcelExportRowDto>>(
            "/api/v1/workshop/billable-maintenance-orders/export-excel?companyId=1", JsonOptions);
        excelResp.Should().Contain(x => x.MaintenanceOrderId == 7702);

        var billBad = await _client.PostAsJsonAsync(
            "/api/v1/workshop/billable-maintenance-orders/send-to-billing",
            new SendMaintenanceOrdersToBillingLegacyRequest(1, new() { savedMtto.Id }, "todos", null, "admin"));
        billBad.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var billOk = await _client.PostAsJsonAsync(
            "/api/v1/workshop/billable-maintenance-orders/send-to-billing",
            new SendMaintenanceOrdersToBillingLegacyRequest(1, new() { savedMtto.Id }, "v2", null, "admin"));
        billOk.StatusCode.Should().Be(HttpStatusCode.OK);

        var saveInv = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/mass-payments/candidates",
            new SaveMassPaymentCandidateInvoiceLegacyRequest(1, 7703, "FA-7703", 77, "Cliente Masivo", 1500m, 1500m, "MXN", "admin"));
        saveInv.StatusCode.Should().Be(HttpStatusCode.OK);
        var invDto = await saveInv.Content.ReadFromJsonAsync<MassPaymentCandidateInvoiceLegacyDto>(JsonOptions);

        var genPay = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/mass-payments/generate",
            new GenerateMassPaymentsLegacyRequest(1, 77, 10, "03", DateTime.UtcNow, new() { invDto!.Id }, "admin"));
        genPay.StatusCode.Should().Be(HttpStatusCode.OK);
        var genPayResult = await genPay.Content.ReadFromJsonAsync<GenerateMassPaymentsResultLegacyDto>(JsonOptions);
        genPayResult!.PaidInvoicesCount.Should().Be(1);

        var saveDep = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/pending-policy-deposits",
            new SaveDirectDepositPendingPolicyLegacyRequest(1, 7704, today, "Beneficiario HTTP", "111222333", "BBVA-01", 3200m, "tesorero", "REF-HTTP", "PENDIENTE", "admin"));
        saveDep.StatusCode.Should().Be(HttpStatusCode.OK);
        var depDto = await saveDep.Content.ReadFromJsonAsync<DirectDepositPendingPolicyLegacyDto>(JsonOptions);

        var genPol = await _client.PostAsync(
            $"/api/v1/treasury/accounts/pending-policy-deposits/{depDto!.Id}/generate-policy?companyId=1&user=admin", null);
        genPol.StatusCode.Should().Be(HttpStatusCode.OK);
        var depPol = await genPol.Content.ReadFromJsonAsync<DirectDepositPendingPolicyLegacyDto>(JsonOptions);
        depPol!.ShowPolicyColumn.Should().BeTrue();

        var savePanel = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/monitoring-panel",
            new SaveMonitoringPanelIndicatorLegacyRequest(1, "PANEL_CARD", "En Patio", "9", SortOrder: 1, User: "admin"));
        savePanel.StatusCode.Should().Be(HttpStatusCode.OK);
        var panelDash = await _client.GetFromJsonAsync<MonitoringPanelDashboardLegacyDto>(
            "/api/v1/fleet/units/monitoring-panel?companyId=1", JsonOptions);
        panelDash!.PanelCards.Should().Contain(x => x.SlotTitle1 == "En Patio" && x.Slot1Visible);
    }
}
