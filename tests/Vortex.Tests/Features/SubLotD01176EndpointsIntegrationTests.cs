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
using Vortex.Application.Features.AssignmentOrders.DTOs;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01176EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01176EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/corporate-governance/pending-notifications?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/myscania-fetch-queue?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/assignment-orders/legacy-dispatch-browse?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/po-staggered-approvals?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/po-partidas-auth2?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/po-user-approvals?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L938ToL943_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var idNum = Math.Abs(suffix.GetHashCode()) % 9000 + 3000;
        var today = DateTime.UtcNow.Date;

        (await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/pending-notifications",
            new SavePendingTaskNotificationLegacyRequest(
                CompanyOne, $"USR-{suffix}", 3, "Autorizar ordenes", "brwOrdenCompraAutorizar.aspx", $"SCR-{suffix}", "ALTA", 1, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        var notif = await _client.GetFromJsonAsync<PendingTaskNotificationsSummaryLegacyDto>(
            $"/api/v1/corporate-governance/pending-notifications?companyId=1&userLogin=USR-{suffix}", JsonOptions);
        notif!.TotalPendingCount.Should().Be(3);

        var scaniaSave = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/myscania-fetch-queue",
            new SaveMyScaniaUnitQueueLegacyRequest(CompanyOne, $"{idNum}", $"TR-{suffix}", $"YS2{suffix}0001", "admin"));
        scaniaSave.StatusCode.Should().Be(HttpStatusCode.OK);
        var scaniaRow = await scaniaSave.Content.ReadFromJsonAsync<MyScaniaInfoFetchQueueRowLegacyDto>(JsonOptions);
        var scaniaSubmit = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/myscania-fetch-queue/submit",
            new SubmitMyScaniaFetchLegacyRequest(CompanyOne, new List<int> { scaniaRow!.Id }, today.AddDays(-2), today, "admin"));
        scaniaSubmit.StatusCode.Should().Be(HttpStatusCode.OK);

        var dispatchResp = await _client.GetFromJsonAsync<List<AssignmentOrderSummaryDto>>(
            "/api/v1/assignment-orders/legacy-dispatch-browse?companyId=1", JsonOptions);
        dispatchResp.Should().NotBeNull();

        (await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/po-staggered-approvals",
            new SavePurchaseOrderStaggeredApprovalLegacyRequest(
                CompanyOne, idNum, $"OC-{suffix}", "MTY", $"PRD-{suffix}", "Alternador", "Autopartes MX",
                "Luis", "admin", "admin", today, 2500m, 5000m, "REGISTRADA", true, true, false, true, true, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/po-staggered-approvals/batch-authorize",
            new BatchAuthorizePurchaseOrderFoliosLegacyRequest(CompanyOne, new List<string> { $"OC-{suffix}" }, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/corporate-governance/po-staggered-approvals?companyId=1&orderFolio=OC-{suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var p2Save = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/po-partidas-auth2",
            new SavePurchaseOrderPartidaMonitorLegacyRequest(
                CompanyOne, idNum, $"OC2-{suffix}", 1, $"P2-{suffix}", "Banda Motor", 10, "Proveedor Uno",
                "p1@prov.mx", null, "Ana", "ADMIN", today, 4m, 0m, 4000m, "REGISTRADA", "admin"));
        p2Save.StatusCode.Should().Be(HttpStatusCode.OK);
        var p2Row = await p2Save.Content.ReadFromJsonAsync<PurchaseOrderPartidaMonitorLegacyDto>(JsonOptions);
        (await _client.GetAsync($"/api/v1/corporate-governance/po-partidas-auth2?companyId=1&orderFolio=OC2-{suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsync(
            $"/api/v1/corporate-governance/po-user-approvals/{p2Row!.Id}/authorize?companyId=1&user=admin", null))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/corporate-governance/po-user-approvals?companyId=1&orderFolio=OC2-{suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
