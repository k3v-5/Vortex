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
public class SubLotD01139EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01139EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
        using var anonClient = _factory.CreateClient();

        (await anonClient.GetAsync("/api/v1/workshop/trailer-nom068-certificates?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anonClient.GetAsync("/api/v1/workshop/checklist-designer/templates?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anonClient.GetAsync("/api/v1/workshop/checklist-manager/completions?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anonClient.GetAsync("/api/v1/corporate-governance/yard-pre-cooling-certificates?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anonClient.GetAsync("/api/v1/corporate-governance/yard-dock-appointments?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anonClient.GetAsync("/api/v1/billing-cfdi/issued-cfdi-counters?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L716ToL720_WorkshopNom068AndChecklists_HttpEndpoints_ShouldWorkEndToEnd()
    {
        // L716: NOM-068 Remolques
        var certResp = await _client.PostAsJsonAsync("/api/v1/workshop/trailer-nom068-certificates",
            new SaveTrailerNom068InspectionCertificateLegacyRequest(
                0, CompanyOne, "REM-HTTP-01", "1UYVS2530AM999001", "88HTTP1",
                "UVA-CENTRO", "LIC-123", "HOL-900", 90m, 92m, 88m, 94m, null, "OK HTTP", "admin"));
        certResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/workshop/trailer-nom068-certificates?companyId={CompanyOne}&trailerNumber=REM-HTTP")).StatusCode.Should().Be(HttpStatusCode.OK);

        // L719: Checklist Designer (inválido sin elementos -> 400; válido -> 200)
        var badTpl = await _client.PostAsJsonAsync("/api/v1/workshop/checklist-designer/templates",
            new SaveDynamicChecklistTemplateLegacyRequest(0, CompanyOne, "Invalido", null, "", "admin"));
        badTpl.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var tplResp = await _client.PostAsJsonAsync("/api/v1/workshop/checklist-designer/templates",
            new SaveDynamicChecklistTemplateLegacyRequest(0, CompanyOne, "Checklist HTTP", "Desc", "[{\"id\":\"1\",\"type\":\"checkbox\",\"text\":\"Frenos OK\"}]", "admin"));
        tplResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var tpl = await tplResp.Content.ReadFromJsonAsync<DynamicChecklistTemplateItemLegacyDto>(JsonOptions);

        // L720: Checklist Manager Completion
        var compResp = await _client.PostAsJsonAsync("/api/v1/workshop/checklist-manager/completions",
            new SaveDynamicChecklistCompletionLegacyRequest(0, CompanyOne, tpl!.Id, "Ejecución HTTP", "[{\"id\":\"1\",\"type\":\"checkbox\",\"text\":\"Frenos OK\",\"checked\":true}]", "admin"));
        compResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/workshop/checklist-manager/completions?companyId={CompanyOne}&checklistTemplateId={tpl.Id}")).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task L717L718L721_PreCoolingDockAndIssuedCfdi_HttpEndpoints_ShouldWorkEndToEnd()
    {
        // L717: Pre-Enfriado
        var preResp = await _client.PostAsJsonAsync("/api/v1/corporate-governance/yard-pre-cooling-certificates",
            new SaveYardPreCoolingCertificateLegacyRequest(
                0, CompanyOne, "TR-HTTP-1", "TK-HTTP", "Patio Sur",
                28m, 12m, -2m, -3m, 60, true, "Inspector HTTP", "Listo carga", "admin"));
        preResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/corporate-governance/yard-pre-cooling-certificates?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);

        // L721: Citas Muelle Dock
        var start = DateTime.UtcNow.AddHours(2);
        var dockResp = await _client.PostAsJsonAsync("/api/v1/corporate-governance/yard-dock-appointments",
            new SaveYardDockAppointmentLegacyRequest(
                0, CompanyOne, "Patio Sur", "CARGA", start, start.AddHours(1),
                $"DOCK-{Random.Shared.Next(100, 999)}", "99HTTP9", "Chofer HTTP", "Caja refrigerada", 18, "admin"));
        dockResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/corporate-governance/yard-dock-appointments?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);

        // L718: CFDI Emitidos
        var cfdiResp = await _client.GetAsync($"/api/v1/billing-cfdi/issued-cfdi-counters?companyId={CompanyOne}");
        cfdiResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
