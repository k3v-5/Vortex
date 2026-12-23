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
public class SubLotD01161EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01161EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _client.Timeout = TimeSpan.FromMinutes(3);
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
        anon.Timeout = TimeSpan.FromMinutes(3);

        (await anon.GetAsync("/api/v1/corporate-governance/kpi-chart-groups?companyId=1&userId=10"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/gps-positions-history?companyId=1&unitId=44"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/workshop/assigned-tool-loans?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/trip-log-history?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/yard-movements-history?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L848ToL853_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        // L848: brwGraficasPorGrupo
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/kpi-chart-groups",
            new SaveKpiChartGroupPermissionLegacyRequest(0, CompanyOne, 0, "Operaciones", 10, "KPI_01", "Ingresos", 1, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/kpi-chart-groups",
            new SaveKpiChartGroupPermissionLegacyRequest(0, CompanyOne, 12, $"Grupo {suffix}", 10, $"KPI_{suffix}", "Ingresos KPI", 1, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        var kpiGroups = await (await _client.GetAsync("/api/v1/corporate-governance/kpi-chart-groups?companyId=1&userId=10&groupId=12"))
            .Content.ReadFromJsonAsync<List<KpiChartGroupSummaryLegacyDto>>(JsonOptions);
        kpiGroups.Should().ContainSingle(g => g.GroupId == 12);

        // L849: brwHerramienta
        var toolResp = await _client.PostAsJsonAsync("/api/v1/workshop/assigned-tool-loans",
            new UpsertAssignedToolLoanLegacyRequest(0, CompanyOne, 5, $"Mecanico {suffix}", 2, 99, "Llave Torque", $"BT-{suffix}", "R-40", DateTime.UtcNow, 4m, "admin"));
        toolResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var toolDto = await toolResp.Content.ReadFromJsonAsync<AssignedToolLoanLegacyDto>(JsonOptions);

        (await _client.PostAsJsonAsync("/api/v1/workshop/assigned-tool-loans/return",
            new ReturnAssignedToolLegacyRequest(CompanyOne, toolDto!.Id, 0m, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var returnResp = await _client.PostAsJsonAsync("/api/v1/workshop/assigned-tool-loans/return",
            new ReturnAssignedToolLegacyRequest(CompanyOne, toolDto.Id, 2m, "admin"));
        returnResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var returnedDto = await returnResp.Content.ReadFromJsonAsync<AssignedToolLoanLegacyDto>(JsonOptions);
        returnedDto!.PendingReturnQty.Should().Be(2m);
        returnedDto.LastMovementType.Should().Be(3);

        // L850–L851: brwHistorialBitacoras / brwHistorialBitacorasLogistica
        var tripResp = await _client.PostAsJsonAsync("/api/v1/fleet/units/trip-log-history",
            new UpsertTripLogTrackingHistoryLegacyRequest(
                0, CompanyOne, "LOGISTICA", $"BIT-{suffix}", 701, $"U-{suffix}", "R-80", "CARLOS RUIZ",
                "MTY-LDO", $"CONT-{suffix}", $"CP-{suffix}", "CARGADO", true, false, "EN RUTA", 12345m, DateTime.UtcNow.AddHours(-3), DateTime.UtcNow, "admin"));
        tripResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var tripDto = await tripResp.Content.ReadFromJsonAsync<TripLogTrackingHistoryLegacyDto>(JsonOptions);

        var stageResp = await _client.PostAsJsonAsync("/api/v1/fleet/units/trip-log-history/stage/EVIDENCIA",
            new UpdateTripLogStageFlagLegacyRequest(CompanyOne, tripDto!.Id, true, "admin"));
        stageResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await stageResp.Content.ReadFromJsonAsync<TripLogTrackingHistoryLegacyDto>(JsonOptions))!.HasOrderEvidence.Should().BeTrue();

        var remArrivalResp = await _client.PostAsync($"/api/v1/fleet/units/trip-log-history/{tripDto.Id}/remove-arrival?companyId=1&user=admin", null);
        remArrivalResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await remArrivalResp.Content.ReadFromJsonAsync<TripLogTrackingHistoryLegacyDto>(JsonOptions))!.RealArrivalUtc.Should().BeNull();

        // L852: brwHistorialMovimientosPatio
        var yardResp = await _client.PostAsJsonAsync("/api/v1/fleet/units/yard-movements-history",
            new UpsertYardMovementHistoryLegacyRequest(
                0, CompanyOne, $"YM-{suffix}", DateTime.UtcNow, $"U-{suffix}", "CARLOS RUIZ",
                "Patio Norte", "Anden 4", $"CONT-{suffix}", "ACOMODO", 450m, "PATIO", "OK", "admin"));
        yardResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var yardSummary = await (await _client.GetAsync($"/api/v1/fleet/units/yard-movements-history?companyId=1&movementFolio=YM-{suffix}"))
            .Content.ReadFromJsonAsync<YardMovementHistorySummaryLegacyDto>(JsonOptions);
        yardSummary!.TotalMovements.Should().Be(1);
        yardSummary.TotalAmount.Should().Be(450m);

        // L853: BrwHistorialPosiciones
        var gpsResp = await _client.PostAsJsonAsync("/api/v1/corporate-governance/gps-positions-history",
            new RecordGpsUnitPositionLegacyRequest(CompanyOne, 44, $"U-{suffix}", tripDto.Id, tripDto.BitacoraFolio, DateTime.UtcNow, 25.6866m, -100.3161m, "ON", 0m, 180));
        gpsResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var gpsRoute = await (await _client.GetAsync("/api/v1/corporate-governance/gps-positions-history?companyId=1&unitId=44"))
            .Content.ReadFromJsonAsync<GpsUnitPositionRouteSummaryLegacyDto>(JsonOptions);
        gpsRoute!.PositionCount.Should().BeGreaterThanOrEqualTo(1);
        gpsRoute.StoppedPointsCount.Should().BeGreaterThanOrEqualTo(1);
    }
}
