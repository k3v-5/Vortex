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
public class SubLotD01174EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01174EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/payroll/severance-raya-list?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/severance-raya-employer-obligations?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/severance-concept-totals/by-period?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/severance-concept-totals/by-date?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/regular-raya-list?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/provisions-report?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L926ToL931_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var today = DateTime.UtcNow.Date;

        (await _client.PostAsJsonAsync(
            "/api/v1/payroll/severance-raya-list",
            new SavePayrollSeveranceRayaLineLegacyRequest(
                CompanyOne, $"FIN-{suffix}", 1, "OPERADORES", "Vortex", "Raul Vega", $"VEGR85{suffix}",
                today.AddDays(-7), today, 1, 7000m, 3000m, 650m, 200m, 150m, null, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        var finResp = await _client.GetFromJsonAsync<PayrollSeveranceRayaSummaryLegacyDto>(
            $"/api/v1/payroll/severance-raya-list?companyId=1&payrollNumber=FIN-{suffix}", JsonOptions);
        finResp!.NetSettlementAmountTotal.Should().Be(9000m);

        (await _client.PostAsJsonAsync(
            "/api/v1/payroll/severance-raya-employer-obligations",
            new SavePayrollSeveranceEmployerObligationLegacyRequest(
                CompanyOne, $"OBL-{suffix}", 1, "OPERADORES", "Vortex", "Raul Vega", $"OBLG85{suffix}",
                today.AddDays(-7), today, 1, 900m, 400m, 250m, 150m, 50m, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        var oblResp = await _client.GetFromJsonAsync<PayrollSeveranceEmployerObligationSummaryLegacyDto>(
            $"/api/v1/payroll/severance-raya-employer-obligations?companyId=1&payrollNumber=OBL-{suffix}", JsonOptions);
        oblResp!.TotalEmployerObligationSum.Should().Be(1750m);

        (await _client.PostAsJsonAsync(
            "/api/v1/payroll/severance-concept-totals/by-period",
            new SavePayrollSeveranceConceptByDeptPeriodLegacyRequest(
                CompanyOne, 2, "QUINCENAL", 41, "QNA-41", 1, "TRAFICO", "Hugo Silva", "P010", "FINIQUITO",
                5200m, 4800m, 400m, 310m, 140m, today.Year, 1, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        var byPeriod = await _client.GetFromJsonAsync<PayrollSeveranceConceptSummaryResponseLegacyDto>(
            "/api/v1/payroll/severance-concept-totals/by-period?companyId=1&periodFromId=41&periodToId=41", JsonOptions);
        byPeriod!.CompanyHeader.CompanyId.Should().Be(CompanyOne);
        byPeriod.Rows.Should().NotBeEmpty();

        (await _client.PostAsJsonAsync(
            "/api/v1/payroll/severance-concept-totals/by-date",
            new SavePayrollSeveranceConceptByDateLegacyRequest(
                CompanyOne, today.Year, today.Month, "TRAFICO", "Hugo Silva", "P011", "VACACIONES PROP",
                2200m, 2000m, 200m, 150m, 60m, today, 1, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/payroll/severance-concept-totals/by-date?companyId=1&fiscalYear={today.Year}&monthNumber={today.Month}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/payroll/regular-raya-list",
            new SavePayrollRegularListaRayaLineLegacyRequest(
                CompanyOne, 41, $"RAY-{suffix}", 1, "OPERADORES", 2, 5, "TRAFICO", "Vortex", "Ivan Cruz", $"CRUI90{suffix}",
                1, 8000m, 1000m, 700m, 200m, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        var rayaResp = await _client.GetFromJsonAsync<PayrollRegularListaRayaSummaryLegacyDto>(
            $"/api/v1/payroll/regular-raya-list?companyId=1&payrollNumber=RAY-{suffix}", JsonOptions);
        rayaResp!.NetPayAmountTotal.Should().Be(8100m);

        (await _client.PostAsJsonAsync(
            "/api/v1/payroll/provisions-report",
            new SavePayrollProvisionReportLineLegacyRequest(
                CompanyOne, 41, $"PRV-{suffix}", 1, "OPERADORES", "Vortex", "Ivan Cruz", $"PRVC90{suffix}",
                3, 800m, 300m, 75m, 125m, 600m, 400m, "PROVISIONADO", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        var provResp = await _client.GetFromJsonAsync<PayrollProvisionReportSummaryLegacyDto>(
            $"/api/v1/payroll/provisions-report?companyId=1&payrollNumber=PRV-{suffix}", JsonOptions);
        provResp!.GrandTotalProvisions.Should().Be(2300m);
    }
}
