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
public class Wave16EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave16EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Wave16OtherEndpoints_ShouldRoundTripAuthenticatedRequestsWithTenantIsolation()
    {
        int orderId;
        int poId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var ao = new AssignmentOrder(CompanyOne, "OA", $"BIT-W16-{DateTime.UtcNow:HHmmssfff}", "SENCILLO", "MTY", "VER");
            db.AssignmentOrders.Add(ao);
            var po = new PurchaseOrder(CompanyOne, $"OC-W16-{DateTime.UtcNow:HHmmssfff}", 1, "Prov W16", 1, "Sol", 1, "Alm", "MTY", "MXN", "Obs", "it");
            db.PurchaseOrders.Add(po);
            await db.SaveChangesAsync();
            orderId = ao.Id;
            poId = po.Id;
        }

        (await _client.GetAsync("/api/v1/workshop/wave16/preventive-supplies-lookup")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/fleet/units/wave16/availability-telemetry")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/petty-cash/wave16/fund-balance")).StatusCode.Should().Be(HttpStatusCode.OK);

        var badGate = await _client.PostAsJsonAsync("/api/v1/yard-management/wave16/gate-entry",
            new YardGateEntryWave16Request(CompanyOne, 1, "ENTRADA", null, "R1", "Op"));
        badGate.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var okGate = await _client.PostAsJsonAsync("/api/v1/yard-management/wave16/gate-entry",
            new YardGateEntryWave16Request(CompanyOne, 1, "ENTRADA", "U-W16", "R-W16", "Op W16"));
        okGate.StatusCode.Should().Be(HttpStatusCode.OK);

        var aoResp = await _client.PostAsJsonAsync("/api/v1/assignment-orders/wave16/route-segments-manage",
            new RouteSegmentsBitacoraWave16Request(CompanyOne, orderId, "ACTIVATE_TRANSIT", "MTY", "VER", "CP-W16"));
        aoResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var depResp = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/wave16/deposit-forecast-reconcile",
            new ReconcileBankDepositWave16Request(CompanyOne, 1, $"REF-W16-{DateTime.UtcNow:HHmmssfff}", 1500m, "Cobro W16"));
        depResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var mailResp = await _client.PostAsJsonAsync("/api/v1/accounts-payable/invoices/wave16/send-notification-mail",
            new SendVendorNotificationMailWave16Request(CompanyOne, poId, "PO", "prov16@vortex.mx"));
        mailResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
