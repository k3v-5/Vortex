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
public class SubLotD01179EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01179EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/corporate-governance/requisition-line-items-report?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/requisition-line-items-report/export?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/billing-cfdi/pending-billing-orders?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/billing-cfdi/pending-billing-orders/export?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/assignment-orders/pending-dispatch-orders?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldPersistAndExecuteAllD01179Flows()
    {
        var today = DateTime.UtcNow.Date;

        var saveReq = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/requisition-line-items-report",
            new SaveRequisitionLineReportLegacyRequest(1, 7901, today, "Almacenista", "Taller MTY", "PROD-79", "Banda Motor", 2, 1, "MTY", "PZA", 450m, 4m, 4m, "admin"));
        saveReq.StatusCode.Should().Be(HttpStatusCode.OK);
        var reqList = await _client.GetFromJsonAsync<List<RequisitionLineReportRowLegacyDto>>(
            "/api/v1/corporate-governance/requisition-line-items-report?companyId=1&requisitionNumber=7901", JsonOptions);
        reqList.Should().ContainSingle(x => x.ProductCode == "PROD-79");

        var saveOrder = await _client.PostAsJsonAsync(
            "/api/v1/billing-cfdi/pending-billing-orders",
            new SavePendingBillingOrderLegacyRequest(1, 7902, 88, "Cliente HTTP", "INT-79", true, "CP-79", today, "TR-79", "Operador HTTP", "CONT-79", "MXN", false, true, 5000m, 800m, 200m, "PENDIENTES", "admin"));
        saveOrder.StatusCode.Should().Be(HttpStatusCode.OK);
        var savedOrder = await saveOrder.Content.ReadFromJsonAsync<PendingBillingOrderLegacyDto>(JsonOptions);

        var billRes = await _client.PostAsJsonAsync(
            "/api/v1/billing-cfdi/pending-billing-orders/bill",
            new BillPendingShippingOrdersLegacyRequest(1, 88, new() { savedOrder!.Id }, "unoauno", false, "FA", true, "admin"));
        billRes.StatusCode.Should().Be(HttpStatusCode.OK);

        var saveDisp = await _client.PostAsJsonAsync(
            "/api/v1/assignment-orders/pending-dispatch-orders",
            new SavePendingDispatchOrderLegacyRequest(1, "DISP-7901", "Cliente HTTP", "MTY", "Laredo", "EXPO", 12, 200, "T-79", User: "admin"));
        saveDisp.StatusCode.Should().Be(HttpStatusCode.OK);
        var dispDto = await saveDisp.Content.ReadFromJsonAsync<PendingDispatchOrderLegacyDto>(JsonOptions);

        var prog = await _client.PostAsync(
            $"/api/v1/assignment-orders/pending-dispatch-orders/{dispDto!.Id}/program?companyId=1&user=admin", null);
        prog.StatusCode.Should().Be(HttpStatusCode.OK);

        var execDisp = await _client.PostAsync(
            $"/api/v1/assignment-orders/pending-dispatch-orders/{dispDto.Id}/execute-dispatch?companyId=1&user=admin", null);
        execDisp.StatusCode.Should().Be(HttpStatusCode.OK);
        var execDto = await execDisp.Content.ReadFromJsonAsync<DispatchOrderExecutionResultLegacyDto>(JsonOptions);
        execDto!.DispatchStatus.Should().Be("ACTIVO");
    }
}
