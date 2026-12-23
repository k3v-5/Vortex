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
public class SubLotD01162EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01162EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/corporate-governance/unit-traceability-movements?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/accessories-history?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/travel-expense-receipts-history?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/warehouse-stock-entries-history?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/workshop/trailer-suspensions-history?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/home-office-authorizations?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L854ToL859_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        // L854: brwHistorialTrazabilidadUnidades
        var traceResp = await _client.PostAsJsonAsync("/api/v1/corporate-governance/unit-traceability-movements",
            new UpsertUnitTraceabilityMovementLegacyRequest(
                0, CompanyOne, 901, "TRANSFER", $"U-{suffix}", "TRASLADO", "TRACTO", DateTime.UtcNow, "MTY", "QRO", "PEDRO", "OK", "admin"));
        traceResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var traceDto = await traceResp.Content.ReadFromJsonAsync<UnitTraceabilityMovementLegacyDto>(JsonOptions);
        var routeDto = await (await _client.GetAsync($"/api/v1/corporate-governance/unit-traceability-movements/{traceDto!.Id}/follow-up-route?companyId=1"))
            .Content.ReadFromJsonAsync<UnitTraceabilityFollowUpRouteLegacyDto>(JsonOptions);
        routeDto!.PickerKey.Should().Be("PickComentariosTransferSeguimiento");

        // L855: brwHistoricoAccesorios
        var accResp = await _client.PostAsJsonAsync("/api/v1/fleet/units/accessories-history",
            new UpsertUnitAccessoryHistoryLegacyRequest(0, CompanyOne, $"TR-{suffix}", $"U-{suffix}", "PEDRO", "Cadenas", DateTime.UtcNow, "admin"));
        accResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L856: brwHistoricoComprobantesViaticos
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/travel-expense-receipts-history",
            new UpsertTravelExpenseReceiptHistoryLegacyRequest(0, CompanyOne, 777, $"Trab {suffix}", "CDMX", DateTime.UtcNow, "Caseta", 500m, 500m, "AUTORIZADO", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        var viatSummary = await (await _client.GetAsync("/api/v1/corporate-governance/travel-expense-receipts-history?companyId=1&voucherFolio=777"))
            .Content.ReadFromJsonAsync<TravelExpenseReceiptHistorySummaryLegacyDto>(JsonOptions);
        viatSummary!.TotalReceiptAmount.Should().Be(500m);

        // L857: brwHistoricoEntradasAlmacen (blocks without price -> approves with price)
        var whZero = await _client.PostAsJsonAsync("/api/v1/corporate-governance/warehouse-stock-entries-history",
            new UpsertWarehouseStockEntryHistoryLegacyRequest(0, CompanyOne, 3, "Almacen Sur", $"ART-{suffix}", "Balata", 2m, 6m, 0m, DateTime.UtcNow, "admin"));
        whZero.StatusCode.Should().Be(HttpStatusCode.OK);
        var whDto = await whZero.Content.ReadFromJsonAsync<WarehouseStockEntryHistoryLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/warehouse-stock-entries-history/authorize",
            new AuthorizeWarehouseStockEntryLegacyRequest(CompanyOne, whDto!.Id, true, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // L858: brwhistoricosuspensionesremolque
        (await _client.PostAsJsonAsync("/api/v1/workshop/trailer-suspensions-history",
            new UpsertTrailerSuspensionHistoryLegacyRequest(0, CompanyOne, $"FS-{suffix}", $"R-{suffix}", "NEUMATICA", 381m, 381m, "BUENA", "OPERATIVO", 0.1m, "TECNICO", DateTime.UtcNow, "CALIBRADA", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L859: brwHomeOfficeAutoriza
        var hoResp = await _client.PostAsJsonAsync("/api/v1/payroll/home-office-authorizations",
            new UpsertHomeOfficeRequestLegacyRequest(0, CompanyOne, $"NOM-{suffix}", 88, $"Emp {suffix}", DateTime.UtcNow, "09:00", "18:00", 9m, "admin"));
        hoResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var hoDto = await hoResp.Content.ReadFromJsonAsync<HomeOfficeAuthorizationLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync("/api/v1/payroll/home-office-authorizations/process",
            new ProcessHomeOfficeAuthorizationLegacyRequest(CompanyOne, hoDto!.Id, "RH", true, "rhadmin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
