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
public class SubLotD01167EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01167EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/corporate-governance/system-modules-catalog?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/executive-bi/sat-art69b-blacklist?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/workshop/tires-tread-inventory?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/biometric-check-logs?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/page-visits-audit?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/workshop/trailer-maintenance-orders?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L884ToL889_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();

        (await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/sat-art69b-blacklist",
            new UpsertSatArt69BBlacklistEntryLegacyRequest(CompanyOne, "SHORT", "Invalid RFC", "DEFINITIVO", "", null, "", null, "", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        (await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/system-modules-catalog",
            new UpsertSystemModuleCatalogLegacyRequest(CompanyOne, 510, "Flota", "Auditoria", $"Op-{suffix}", "WebForms", $"brwTest_{suffix}.aspx", 8.0m, "Admin", true, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/corporate-governance/system-modules-catalog?companyId=1&optionName={suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var rfc = $"EFOS{suffix}AB";
        (await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/sat-art69b-blacklist",
            new UpsertSatArt69BBlacklistEntryLegacyRequest(CompanyOne, rfc, $"Facturero {suffix}", "PRESUNTO", "DOF-1", DateTime.UtcNow, "", null, "Alerta SAT", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/executive-bi/sat-art69b-blacklist/verify-rfc?companyId=1&taxpayerRfc={rfc}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/workshop/tires-tread-inventory",
            new UpsertTireTreadInventoryLegacyRequest(CompanyOne, $"TIRE-{suffix}", $"DOT-{suffix}", "Michelin", "XZE", "295/75R22.5", "TRACCION", "T-101", "Eje 2", 4.2m, 3.0m, 0, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/workshop/tires-tread-inventory?companyId=1&filter={suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/payroll/biometric-check-logs",
            new UpsertBiometricAttendancePunchLegacyRequest(CompanyOne, 21, 3, 505, $"Reloj {suffix}", $"EMP-{suffix}", "Operador Prueba", "ENTRADA", "ROSTRO", false, DateTime.UtcNow, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/payroll/biometric-check-logs?companyId=1&search={suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/page-visits-audit",
            new RecordSystemPageAccessAuditLegacyRequest(CompanyOne, 1, $"brw_{suffix}.aspx", "Consulta", "admin", "127.0.0.1", 10, 2, DateTime.UtcNow, 45)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/corporate-governance/page-visits-audit?companyId=1&filter={suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/workshop/trailer-maintenance-orders",
            new UpsertTrailerMaintenanceOrderBrowserRequest(CompanyOne, $"MR-{suffix}", "R-501", "Caja 53", "PREVENTIVO", "ALTA", "Taller Norte", "Mec 1", "PROGRAMADA", 3500m, DateTime.UtcNow, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/workshop/trailer-maintenance-orders?companyId=1&trailerNumber=R-501"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
