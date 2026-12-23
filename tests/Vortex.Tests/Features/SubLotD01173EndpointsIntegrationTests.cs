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
public class SubLotD01173EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01173EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/workshop/master-bitacora-report?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/workshop/open-orders-monitor?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/vin-consolidations?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/client-vendor-netting?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/salary-simulator?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/receipt-cost-centers?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L920ToL925_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var num = Math.Abs(suffix.GetHashCode()) % 9000 + 1000;
        var today = DateTime.UtcNow.Date;

        (await _client.PostAsJsonAsync(
            "/api/v1/workshop/master-bitacora-report",
            new SaveWorkshopMasterBitacoraRecordLegacyRequest(
                CompanyOne, $"OT-{suffix}", "TALLER MTY", "TR-20", "Cambio Llanta", "PREVENTIVO", "MES", 1m, 3200m, today, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/workshop/master-bitacora-report?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/workshop/open-orders-monitor",
            new SaveOpenMaintenanceOrderMonitorLegacyRequest(
                CompanyOne, num, "TR-20", "TALLER MTY", "Freno aire", today, 4, "Yellow", "Black", 9, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/workshop/open-orders-monitor?companyId=1&workOrderId={num}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/vin-consolidations",
            new SaveVinTripConsolidationMonitorLegacyRequest(
                CompanyOne, num, 2026, $"BIT-{suffix}", $"ASG-{suffix}", "Nissan", "AGS", "VER", 14000m, "CONSOLIDADO", today, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/corporate-governance/vin-consolidations?companyId=1&vinId={num}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var netResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/client-vendor-netting",
            new CreateClientVendorNettingHeaderLegacyRequest(CompanyOne, 300, $"Cliente {suffix}", 1m, today, "admin"));
        netResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var netDto = await netResp.Content.ReadFromJsonAsync<ClientVendorNettingHeaderLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync(
            $"/api/v1/corporate-governance/client-vendor-netting/{netDto!.Id}/lines",
            new AddClientVendorNettingLineLegacyRequest(CompanyOne, netDto.Id, "COMPROBANTE_FISCAL", 1, $"F-{suffix}", 300, 5000m, 4000m, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsync($"/api/v1/corporate-governance/client-vendor-netting/{netDto.Id}/apply?companyId=1", null))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/payroll/salary-simulator/calculate",
            new CalculatePayrollSalarySimulationLegacyRequest(
                CompanyOne, $"Trabajador {suffix}", "MENSUAL", 30, 108.57m, 15m, 12m, 25m, 18000m, null, 12m, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/payroll/salary-simulator?companyId=1&workerName={suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var ccResp = await _client.PostAsJsonAsync(
            "/api/v1/payroll/receipt-cost-centers",
            new SavePayrollReceiptCostCenterLegacyRequest(
                CompanyOne, num, $"NOM-{suffix}", 1, 22, $"Op {suffix}", 8500m, 0, string.Empty, string.Empty, "admin"));
        ccResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var ccDto = await ccResp.Content.ReadFromJsonAsync<PayrollReceiptCostCenterLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync(
            "/api/v1/payroll/receipt-cost-centers/batch-assign",
            new BatchAssignReceiptCostCenterLegacyRequest(CompanyOne, [ccDto!.Id], 501, "CC-OP", "Operacion", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsync($"/api/v1/payroll/receipt-cost-centers/{ccDto.Id}/clear?companyId=1", null))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
