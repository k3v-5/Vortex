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
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01163EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01163EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _client.Timeout = TimeSpan.FromMinutes(3);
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
        anon.Timeout = TimeSpan.FromMinutes(3);

        (await anon.GetAsync("/api/v1/payroll/overtime-authorizations?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/executive-bi/insurance-indemnity-recoveries?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/travel-expense-informative-reports?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/ctpat-security-inspections?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/executive-bi/nom068-physical-inspections?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L860ToL865_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        // L860-L861: Overtime authorizations
        var heResp = await _client.PostAsJsonAsync("/api/v1/payroll/overtime-authorizations",
            new UpsertOvertimeAuthorizationLegacyRequest(0, CompanyOne, $"HE-{suffix}", 91, $"NOM-{suffix}", $"Emp {suffix}", "OPERACIONES", "TRIPLE", DateTime.UtcNow, "19:00", "21:00", 2m, 100m, "Urgencia", "admin"));
        heResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var heDto = await heResp.Content.ReadFromJsonAsync<OvertimeAuthorizationLegacyDto>(JsonOptions);
        heDto!.TotalAmountMxn.Should().Be(600m);
        (await _client.PostAsJsonAsync("/api/v1/payroll/overtime-authorizations/process",
            new ProcessOvertimeAuthorizationLegacyRequest(CompanyOne, heDto.Id, "RH", true, "rhadmin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L862: Insurance indemnities
        (await _client.PostAsJsonAsync("/api/v1/executive-bi/insurance-indemnity-recoveries",
            new UpsertInsuranceIndemnityRecoveryLegacyRequest(0, CompanyOne, 55, "AXA", "Cristales", 5000m, 6000m, $"SPEI-{suffix}", DateTime.UtcNow, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await _client.PostAsJsonAsync("/api/v1/executive-bi/insurance-indemnity-recoveries",
            new UpsertInsuranceIndemnityRecoveryLegacyRequest(0, CompanyOne, 55, "AXA", "Cristales", 12000m, 2000m, $"SPEI-{suffix}", DateTime.UtcNow, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L863: Travel expense informative report
        var repResp = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/travel-expense-informative-reports",
            new UpsertTravelExpenseInformativeReportLegacyRequest(
                0, CompanyOne, $"INF-{suffix}", $"Op {suffix}", "Cruce fronterizo", "Notas", 2000m, DateTime.UtcNow.AddDays(-1), DateTime.UtcNow, "COMPROBADO",
                [new SaveTravelExpenseInformativeLineInput("Peaje", 1100m, 1000m)], "admin"));
        repResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var repDto = await repResp.Content.ReadFromJsonAsync<TravelExpenseInformativeReportLegacyDto>(JsonOptions);
        (await _client.GetAsync($"/api/v1/treasury/accounts/travel-expense-informative-reports/{repDto!.Id}?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L864: CTPAT 17-point inspections
        var ctpatResp = await _client.PostAsJsonAsync("/api/v1/fleet/units/ctpat-security-inspections",
            new UpsertCtpatSecurityInspectionLegacyRequest(0, CompanyOne, $"CTP-{suffix}", DateTime.UtcNow, $"T-{suffix}", $"R-{suffix}", "CAJA_53", $"ISO-{suffix}", true, true, false, 17, "OPERADOR", "INSPECTOR", "admin"));
        ctpatResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L865: NOM068 inspections
        var nomResp = await _client.PostAsJsonAsync("/api/v1/executive-bi/nom068-physical-inspections",
            new UpsertNom068PhysicalMechanicalInspectionLegacyRequest(0, CompanyOne, $"NOM-{suffix}", $"T-{suffix}", "OPERADOR", "INSPECTOR", DateTime.UtcNow, "PREVIA_VIAJE", "RECHAZADO", false, 300, "Llanta lisa", "admin"));
        nomResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await nomResp.Content.ReadFromJsonAsync<Nom068PhysicalMechanicalInspectionLegacyDto>(JsonOptions))!.IsOutOfService.Should().BeTrue();
    }
}
