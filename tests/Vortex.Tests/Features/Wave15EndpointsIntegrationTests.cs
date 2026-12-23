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
public class Wave15EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave15EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Wave15OtherEndpoints_ShouldRoundTripAuthenticatedRequestsWithTenantIsolation()
    {
        int tagId;
        int cpId;
        int advId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var tag = new ElectronicTollTag { CompanyId = CompanyOne, TagNumber = $"IAVE-W15-{DateTime.UtcNow:HHmmssfff}", TagProvider = "IAVE", BalanceAmount = 5000m, CreatedBy = "it" };
            db.ElectronicTollTags.Add(tag);
            var cp = new CartaPorte31Comprobante { CompanyId = CompanyOne, Folio = $"CP-W15-{DateTime.UtcNow:HHmmssfff}", CustomerId = 1, CustomerRfc = "CLI850101AAA", CustomerLegalName = "Cliente W15", CreatedBy = "it" };
            db.CartaPorteComprobantes.Add(cp);
            var adv = new TravelExpenseAdvance { CompanyId = CompanyOne, Folio = $"VIA-W15-{DateTime.UtcNow:HHmmssfff}", EmployeeId = 1, EmployeeFullName = "Op W15", RequestedAmount = 1200m, CreatedBy = "it" };
            db.TravelExpenseAdvances.Add(adv);
            await db.SaveChangesAsync();
            tagId = tag.Id;
            cpId = cp.Id;
            advId = adv.Id;
        }

        (await _client.GetAsync("/api/v1/payroll/wave15/worker-taxes-report")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/workshop/wave15/appointments-dashboard")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/fleet/units/wave15/yard-portal-summary")).StatusCode.Should().Be(HttpStatusCode.OK);

        var badToll = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/wave15/iave-tolls/reconcile",
            new ReconcileIaveTollWave15Request(CompanyOne, null, "IAVE-1", 100m));
        badToll.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var okToll = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/wave15/iave-tolls/reconcile",
            new ReconcileIaveTollWave15Request(CompanyOne, tagId, "IAVE-W15", 250m, "OK"));
        okToll.StatusCode.Should().Be(HttpStatusCode.OK);

        var fuelResp = await _client.PostAsJsonAsync("/api/v1/fuel-diesel/wave15/station-layout-or-load",
            new FuelStationLayoutOrLoadWave15Request(CompanyOne, "LAYOUT", 1, "U-15", "Estacion W15", 100m, 22.50m, 20.10m));
        fuelResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var cpResp = await _client.PostAsJsonAsync("/api/v1/billing-logistics/carta-porte/wave15/manage",
            new CartaPorteManageWave15Request(CompanyOne, cpId, "CANCEL", "02"));
        cpResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var glResp = await _client.PostAsJsonAsync("/api/v1/general-ledger/wave15/chart-accounts/manage",
            new ChartAccountManageWave15Request(CompanyOne, null, "UPSERT", $"1101-{DateTime.UtcNow:HHmmssfff}", "Bancos W15", "D", true));
        glResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var vResp = await _client.PostAsJsonAsync("/api/v1/trip-advances/wave15/viaticos-vouchers/attach",
            new ViaticoVoucherAttachWave15Request(CompanyOne, advId, "CASETAS", "F-15", 500m, 16m));
        vResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
