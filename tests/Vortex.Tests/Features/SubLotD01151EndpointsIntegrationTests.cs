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
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01151EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01151EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Endpoints_UnauthenticatedRequests_ShouldReturnUnauthorized()
    {
        using var anon = _factory.CreateClient();

        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/sales-agreements-browse"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/vehicle-route-tariffs"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/freight-cost-quotations/1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/crm-quotations"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/warehouse-critical-stock?warehouseCode=ALM1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/vendor-portal-accounts"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L788ToL793_HttpEndpoints_ShouldValidateBadInputAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        // FluentValidation 400 checks
        var badAgreement = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/sales-agreements-browse",
            new SaveCommercialSalesAgreementBrowseLegacyRequest(CompanyOne, null, "", "Name", "Unit", "Client", "O", null, "D", "F", "S", null, 100m, 10, 10, 0m, false, false, false, "ACTIVO", true, false, "admin"));
        badAgreement.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var badPortal = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/vendor-portal-accounts",
            new UpsertVendorPortalAccountLegacyRequest(CompanyOne, null, 1, "Prov", "usr", "123", true, "admin"));
        badPortal.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // L788: Sales agreement browse
        var agResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/sales-agreements-browse",
            new SaveCommercialSalesAgreementBrowseLegacyRequest(CompanyOne, null, $"CV-{suffix}", $"Ruta {suffix}", "NORTE", "Cliente API", "MTY", null, "GDL", "FORANEO", "SECA", "TABULADO", 21000m, 750, 760, 0m, true, false, false, "ACTIVO", true, false, "admin"));
        agResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L789: Vehicle route tariffs
        var tariffResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/vehicle-route-tariffs",
            new UpsertVehicleRouteTariffConfigLegacyRequest(CompanyOne, null, "MADRINA", "FORANEO", "AUTOS", "SENCILLO", $"Cli-{suffix}", "BAJIO", "CENTRO", 32m, 15000m, 2500m, 4m, 1000m, 10m, 250m, false, DateTime.UtcNow, true, "OK", "admin"));
        tariffResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L790: Freight cost quotation
        var fqResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/freight-cost-quotations",
            new SaveFreightCostQuotationLegacyRequest(CompanyOne, null, 790, $"Cli-{suffix}", "T-1", "R-1", null, "MTY-CDMX", 40000m, 35000m, 20m, 1000m, 2.5m, 24m, 20m, 0m, 2500m, 200m, 1500m, 300m, "admin"));
        fqResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L791: CRM Quotation + Line
        var crmQResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/crm-quotations",
            new SaveCrmSalesQuotationLegacyRequest(CompanyOne, null, 791, $"CliCrm-{suffix}", "CRM010101AA1", DateTime.UtcNow, "PESOS", 20m, "Servicio FTL", "admin"));
        crmQResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var crmQDto = await crmQResp.Content.ReadFromJsonAsync<CrmSalesQuotationLegacyDto>(JsonOptions);

        var crmLineResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/crm-quotations/lines",
            new AddCrmSalesQuotationLineLegacyRequest(CompanyOne, crmQDto!.Id, 1, "Flete", 5000m, 16m, 4m, "admin"));
        crmLineResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L792: Warehouse critical stock
        var whResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/warehouse-critical-stock",
            new UpsertWarehouseCriticalStockItemLegacyRequest(CompanyOne, $"ALM{suffix}", "Almacen Norte", "Luis", "MTY", "LLANTAS", $"PRD-{suffix}", "Llanta Traccion", 2m, 5m, 15m, "P1", "A1", "B1", "admin"));
        whResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L793: Vendor portal account
        var vpResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/vendor-portal-accounts",
            new UpsertVendorPortalAccountLegacyRequest(CompanyOne, null, 793, $"Prov-{suffix}", $"portal_{suffix}", "StrongPass#2026", true, "admin"));
        vpResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
