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
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01170EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01170EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/billing/invoices/pending-support-docs?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/warranty-claims-monitor?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/purchase-orders-monitor?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/yard-services-monitor?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/vendor-invoice-status-monitor?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/vendor-invoice-full-monitor?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L902ToL907_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var num = Math.Abs(suffix.GetHashCode()) % 9000 + 1000;
        var today = DateTime.UtcNow.Date;

        var docResp = await _client.PostAsJsonAsync(
            "/api/v1/billing/invoices/pending-support-docs",
            new SavePendingDeliverySupportDocLegacyRequest(
                CompanyOne, num, "MTY", $"BIT-{suffix}", "TR-10", "Operador", "POD", today, true, 1, "Pendiente", "admin"));
        docResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var docDto = await docResp.Content.ReadFromJsonAsync<PendingDeliverySupportDocMonitorLegacyDto>(JsonOptions);
        (await _client.PostAsync($"/api/v1/billing/invoices/pending-support-docs/{docDto!.Id}/authorize?companyId=1", null))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/billing/invoices/pending-support-docs?companyId=1&bitacoraFolio={suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var warResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/warranty-claims-monitor",
            new SaveFleetWarrantyClaimLegacyRequest(
                CompanyOne, $"GAR-{suffix}", "MAD-1", "CASCADIA", "ENG-1", $"VIN{suffix}", 2025, "Freightliner", today.AddDays(30), 25000m, 200000m, 10000m, 9000m, string.Empty, true, "admin"));
        warResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var warDto = await warResp.Content.ReadFromJsonAsync<FleetWarrantyClaimMonitorLegacyDto>(JsonOptions);
        (await _client.PostAsync($"/api/v1/commercial-agreements-pricing/warranty-claims-monitor/{warDto!.Id}/authorize?companyId=1", null))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/commercial-agreements-pricing/warranty-claims-monitor?companyId=1&search={suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var poResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/purchase-orders-monitor",
            new SavePurchaseOrderMonitorLegacyRequest(
                CompanyOne, $"OC-{suffix}", $"COD-{suffix}", "Refaccion OEM", "Proveedor Norte", "Solicitante", 4m, 1m, 500m, "PENDIENTE", "admin"));
        poResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var poDto = await poResp.Content.ReadFromJsonAsync<PurchaseOrderProductMonitorLegacyDto>(JsonOptions);
        (await _client.PostAsync($"/api/v1/corporate-governance/purchase-orders-monitor/{poDto!.Id}/authorize?companyId=1", null))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/corporate-governance/purchase-orders-monitor?companyId=1&orderFolio={suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/yard-services-monitor",
            new SaveYardServiceMonitorLegacyRequest(
                CompanyOne, "PATIO MTY", $"VIN{suffix}", "TR-10", $"SV-{suffix}", "Lavado", "Op", 5000m, 5200m, 1m, 350m, today, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/fleet/units/yard-services-monitor?companyId=1&vehicleVin={suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/vendor-invoice-status-monitor",
            new SaveVendorInvoiceStatusMonitorLegacyRequest(
                CompanyOne, $"CXP-{suffix}", $"FAC-{suffix}", $"UUID-{suffix}", 77, "AAA010101AA1", $"Proveedor {suffix}", today,
                "FLETE", 10000m, 5000m, "PENDIENTE", "VIGENTE", "LIMPIO", "10, 20, 10", "[[1,10,50]]", "[[FAC,200,doc.pdf]]", true, null, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/corporate-governance/vendor-invoice-status-monitor?companyId=1&vendorId=77"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/corporate-governance/vendor-invoice-full-monitor?companyId=1&vendorId=77"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
