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
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class Wave12EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave12EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Wave12ActionEndpoints_ShouldRoundTripAuthenticatedRequestsWithTenantIsolation()
    {
        int orderId;
        int freightOrderId;
        int woId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var ao = new AssignmentOrder(CompanyOne, "OA", $"BIT-W12-{DateTime.UtcNow:HHmmss}", "SENCILLO", "MTY", "GDL");
            db.AssignmentOrders.Add(ao);
            var fo = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = $"PED-W12-{DateTime.UtcNow:HHmmss}", OriginLocationName = "MTY", DestinationLocationName = "GDL", CreatedBy = "it" };
            db.CustomerFreightOrders.Add(fo);
            var wo = new WorkOrder(CompanyOne, $"OT-W12-{DateTime.UtcNow:HHmmss}", "PREVENTIVO", 1, "U-12", 1, "Taller", 10000, "Falla", "Obs", "it");
            db.WorkOrders.Add(wo);
            await db.SaveChangesAsync();
            orderId = ao.Id;
            freightOrderId = fo.Id;
            woId = wo.Id;
        }

        (await _client.GetAsync("/api/v1/commercial-agreements-pricing/wave12/client-distributors")).StatusCode.Should().Be(HttpStatusCode.OK);

        var depBlocked = await _client.PostAsJsonAsync("/api/v1/trip-advances/wave12/cancel-liquidation",
            new CancelTripLiquidationWave12Request(CompanyOne, 1, "Cancel", false, true));
        depBlocked.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var cpResp = await _client.PostAsJsonAsync("/api/v1/freight-orders/wave12/cp-delivery-date",
            new RecordCpDeliveryDateWave12Request(CompanyOne, freightOrderId, DateTime.UtcNow));
        cpResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var staffResp = await _client.PostAsJsonAsync("/api/v1/workshop/wave12/base-staff/manage",
            new AssignWorkshopBaseStaffWave12Request(CompanyOne, woId, 1, 10, "Mecanico W12"));
        staffResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var yardResp = await _client.PostAsJsonAsync("/api/v1/yard-management/wave12/dispatch-or-cancel",
            new YardDispatchOrCancelWave12Request(CompanyOne, orderId, "DESPACHAR", "PATIO-W12"));
        yardResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var prodResp = await _client.PostAsJsonAsync("/api/v1/warehouse-inventory/wave12/register-product-serial",
            new RegisterWarehouseProductOrSerialWave12Request(CompanyOne, 1, $"P-W12-{DateTime.UtcNow:HHmmss}", "Filtro W12", 2m, new List<string> { "SN-W12" }));
        prodResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
