using System;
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
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01183EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01183EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/fleet/units/avl-positions-extended?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/gps-telemetry/live?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/gps-telemetry/history?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/billing/invoices/pending-preinvoices?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01183Screens()
    {
        var today = DateTime.UtcNow.Date;
        int preInvId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var rec = new PendingStampPreInvoiceRecord
            {
                CompanyId = CompanyOne,
                CustomerId = 44,
                ClientChannel = "GENERAL",
                Serie = "H83",
                Folio = "1830",
                CustomerName = "Cliente HTTP 183",
                CustomerRfc = "CHU010101AAA",
                OriginCity = "MTY",
                DestinationCity = "NLD",
                OriginDistributor = "O1",
                DestinationDistributor = "D1",
                IssueDateUtc = today,
                BaseAmount = 8500m,
                TotalAmount = 8500m,
                Status = "PREFACTURADO",
                CreatedBy = "admin"
            };
            db.PendingStampPreInvoiceRecords.Add(rec);
            await db.SaveChangesAsync();
            preInvId = rec.Id;
        }

        // L980-L982
        await _client.PostAsJsonAsync("/api/v1/fleet/units/avl-positions-extended",
            new SaveAvlAssetPositionExtendedLegacyRequest(null, 1, 90, "TR-183H", "TRACTOCAMION", 1, "BASE HTTP", "SAMSARA", "CONECTADO", "EN_RUTA", true, 75m, "Saltillo", 25.4m, -101m, "#", "BIT-H", "Pedro Op", "CAJ-H", "MTY - NLD", "Cliente", "admin"));
        var extRes = await _client.GetFromJsonAsync<AvlAssetPositionExtendedQueryResultLegacyDto>(
            "/api/v1/fleet/units/avl-positions-extended?companyId=1&assetName=TR-183H", JsonOptions);
        extRes!.Rows.Should().ContainSingle(r => r.AssetName == "TR-183H" && r.BitacoraFolio == "BIT-H");

        // L983-L984
        await _client.PostAsJsonAsync("/api/v1/fleet/units/gps-telemetry",
            new SaveFleetGpsTelemetryPingLegacyRequest(1, 90, "TR-183H", "DEV-H", "SAMSARA", 25.4, -101.0, 75.0, 90.0, "Saltillo", true, false, 88200.0, 72.5, 1480, 14.1, today, "admin"));
        var live = await _client.GetFromJsonAsync<FleetGpsLivePositionLegacyDto[]>(
            "/api/v1/fleet/units/gps-telemetry/live?companyId=1&unitEconomicNumber=TR-183H", JsonOptions);
        live!.Should().ContainSingle(p => p.IsMoving);
        var hist = await _client.GetFromJsonAsync<FleetEngineTelemetryHistoryLegacyDto[]>(
            "/api/v1/fleet/units/gps-telemetry/history?companyId=1&unitEconomicNumber=TR-183H", JsonOptions);
        hist!.Should().ContainSingle(h => h.FuelLevelPercent == 72.5 && h.EngineRpm == 1480);

        // L985
        var pfList = await _client.GetFromJsonAsync<PendingPreInvoiceListItemLegacyDto[]>(
            "/api/v1/billing/invoices/pending-preinvoices?companyId=1&folio=1830&status=PREFACTURADO", JsonOptions);
        pfList!.Should().ContainSingle(p => p.Id == preInvId && p.ShowDeleteButton);
        var delResp = await _client.DeleteAsync($"/api/v1/billing/invoices/pending-preinvoices/{preInvId}?companyId=1&user=admin");
        delResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
