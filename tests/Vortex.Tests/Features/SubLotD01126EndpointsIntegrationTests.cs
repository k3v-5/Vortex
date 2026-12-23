using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01126EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01126EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            if (!await db.Companies.IgnoreQueryFilters().AnyAsync(c => c.Id == CompanyTwo))
            {
                db.Companies.Add(new Company(CompanyTwo, "Vortex Logistics Dos SA", "Vortex Dos", "VLD020202BBB", "VL2"));
                await db.SaveChangesAsync();
            }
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
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task WeightsDimensionsAudit_Endpoint_ShouldSupportBrowseAndCreation()
    {
        // 1. Browse
        var browseResp = await _client.GetAsync("/api/v1/executive-bi/audits/weights-dimensions");
        browseResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // 2. Validate Config
        var configResp = await _client.PostAsync("/api/v1/executive-bi/audits/weights-dimensions/validate-config?configType=T3S2&grossWeightKg=45000&totalLengthMeters=22.5", null);
        configResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // 3. Create
        var req = new CreateWeightsDimensionsAuditRequest(
            "FOL-INT-001", 10, null, null, null, "T3S2", 45000m, 22.0m, DateTime.UtcNow, "Caseta Querétaro", "Inspector García", "Todo en orden");
        var createResp = await _client.PostAsJsonAsync("/api/v1/executive-bi/audits/weights-dimensions", req);
        createResp.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task SupplierFiscalRisk_Endpoint_ShouldSupportBrowseAndScanning()
    {
        // 1. Browse
        var browseResp = await _client.GetAsync("/api/v1/executive-bi/audits/supplier-fiscal-risk");
        browseResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // 2. Batch Scan
        var scanReq = new BatchSupplierRiskScanRequest(new long[] { 1, 2, 3 }, "Escaneo trimestral SAT 69-B");
        var scanResp = await _client.PostAsJsonAsync("/api/v1/executive-bi/audits/supplier-fiscal-risk/batch-scan", scanReq);
        scanResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task PneumaticSystemAudit_Endpoint_ShouldSupportBrowseAndCreation()
    {
        // 1. Browse
        var browseResp = await _client.GetAsync("/api/v1/workshop/pneumatic-systems/audits");
        browseResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // 2. Metrics
        var metricsResp = await _client.GetAsync("/api/v1/workshop/pneumatic-systems/metrics");
        metricsResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // 3. Create
        var req = new CreatePneumaticSystemAuditRequest(
            15, null, DateTime.UtcNow, 1, 120m, 130m, 100m, 0.8m, "OPTIMO", "OPTIMO", "OPTIMO", 0, "Inspección integrada");
        var createResp = await _client.PostAsJsonAsync("/api/v1/workshop/pneumatic-systems/audits", req);
        createResp.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task YardFuelSelfConsumption_Endpoint_ShouldSupportBrowseMetricsAndAdjustments()
    {
        // 1. Browse movements
        var browseResp = await _client.GetAsync("/api/v1/fuel-diesel/self-consumption/movements");
        browseResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // 2. Warehouse metrics
        var metricsResp = await _client.GetAsync("/api/v1/fuel-diesel/self-consumption/warehouses/1/metrics");
        metricsResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // 3. Adjustment
        var adjReq = new CreateYardFuelAdjustmentRequest(
            1, "DIESEL", 25000m, 100m, 100m, "Ajuste de prueba integración", DateTime.UtcNow);
        var adjResp = await _client.PostAsJsonAsync("/api/v1/fuel-diesel/self-consumption/adjustments", adjReq);
        adjResp.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task VendorAdvancesAndPettyCash_Endpoints_ShouldSupportListing()
    {
        // 1. Vendor advances list
        var advanceResp = await _client.GetAsync("/api/v1/treasury/accounts/vendor-advances");
        advanceResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // 2. Petty cash list
        var pettyResp = await _client.GetAsync("/api/v1/treasury/accounts/petty-cash-expenses");
        pettyResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
