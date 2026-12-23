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
public class SubLotD01160EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01160EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/fleet/units/extraordinary-expenses-auth?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/warehouse-recovery-entries?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/executive-bi/extraordinary-expense-receipts?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/dynamic-report-charts?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/executive-bi/kpi-chart-bundles?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/kpi-user-assignments?companyId=1&targetUserId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L842ToL847_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        (await _client.PostAsJsonAsync("/api/v1/fleet/units/extraordinary-expenses-auth/authorize",
            new AuthorizeExtraordinaryExpensesBatchLegacyRequest(CompanyOne, [], "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var expResp = await _client.PostAsJsonAsync("/api/v1/fleet/units/extraordinary-expenses-auth",
            new UpsertExtraordinaryExpenseApprovalLegacyRequest(
                0, CompanyOne, 5, $"Caseta {suffix}", "GC", "MARIO DIAZ", $"VJ-{suffix}", "T-11", DateTime.UtcNow, 900m, "admin"));
        expResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var expDto = await expResp.Content.ReadFromJsonAsync<ExtraordinaryExpenseApprovalLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync("/api/v1/fleet/units/extraordinary-expenses-auth/authorize",
            new AuthorizeExtraordinaryExpensesBatchLegacyRequest(CompanyOne, new List<int> { expDto!.Id }, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var recResp = await _client.PostAsJsonAsync("/api/v1/corporate-governance/warehouse-recovery-entries",
            new UpsertWarehouseRecoveryEntryLegacyRequest(
                0, CompanyOne, 1, "Almacen Norte", $"R-{suffix}", "Alternador", DateTime.UtcNow, 2m, 1800m, "admin"));
        recResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var recDto = await recResp.Content.ReadFromJsonAsync<WarehouseRecoveryEntryHistoryLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/warehouse-recovery-entries/authorize",
            new AuthorizeWarehouseRecoveryEntryLegacyRequest(CompanyOne, recDto!.Id, true, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var rcptItemResp = await _client.PostAsJsonAsync("/api/v1/executive-bi/extraordinary-expense-receipts",
            new UpsertExtraordinaryExpenseForReceiptLegacyRequest(
                0, CompanyOne, 4, "Alimentos", $"Trab {suffix}", "L1", DateTime.UtcNow, 650m));
        rcptItemResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var rcptItem = await rcptItemResp.Content.ReadFromJsonAsync<ExtraordinaryExpenseReceiptMasterLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync("/api/v1/executive-bi/extraordinary-expense-receipts/generate",
            new GenerateExtraordinaryExpenseReceiptLegacyRequest(CompanyOne, new List<int> { rcptItem!.Id }, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/dynamic-report-charts",
            new SaveDynamicReportChartConfigLegacyRequest(
                0, CompanyOne, 15, $"Chart {suffix}", "LINE", "2D", "Dia", "Total", "[]", 1, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync("/api/v1/executive-bi/kpi-chart-bundles",
            new UpsertExecutiveKpiChartSeriesLegacyRequest(
                0, CompanyOne, "stp_GraficasKPI_pesos_v1", "Movimientos en Pesos", "Ene", "MXN", 310000m, "MXN", "2026-01", 1)))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync("/api/v1/payroll/kpi-user-assignments/assign",
            new AssignKpiChartsToUserLegacyRequest(CompanyOne, 77, $"U.{suffix}", "GERENCIA",
                [new UserKpiChartCatalogItemLegacyDto(6, "stp_GraficasKPI_pesos_v1", "Movimientos en Pesos")], "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/payroll/kpi-user-assignments?companyId=1&targetUserId=77"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
