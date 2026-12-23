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
public class SubLotD01175EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01175EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/payroll/annual-provisions-report?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/ordinary-stamp-report?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/aguinaldo-stamp-report?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/department-concept-totals?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/worker-department-concept-totals?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/variability-imss-report?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L932ToL937_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var liqId = Math.Abs(suffix.GetHashCode()) % 9000 + 2000;
        var today = DateTime.UtcNow.Date;

        (await _client.PostAsJsonAsync(
            "/api/v1/payroll/annual-provisions-report",
            new SavePayrollAnnualProvisionReportLegacyRequest(
                CompanyOne, today.Year, $"AN-{suffix}", 1, "OPERADORES", "Vortex", "Luis Solis", $"SOLL85{suffix}",
                3, 1200m, 500m, 125m, 275m, 900m, 400m, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        var annual = await _client.GetFromJsonAsync<PayrollAnnualProvisionSummaryLegacyDto>(
            $"/api/v1/payroll/annual-provisions-report?companyId=1&payrollNumber=AN-{suffix}", JsonOptions);
        annual!.GrandTotalProvisions.Should().Be(3400m);

        var ordSave = await _client.PostAsJsonAsync(
            "/api/v1/payroll/ordinary-stamp-report",
            new SavePayrollOrdinaryStampRecordLegacyRequest(
                CompanyOne, liqId, 20, 40, $"ON-{suffix}", 1, 2, 1, $"F-{suffix}", "NOM", "Luis Solis", "luis@vortex.mx",
                today.AddDays(-5), 88, $"REF-{suffix}", 9100m, "admin"));
        ordSave.StatusCode.Should().Be(HttpStatusCode.OK);
        var ordSaved = await ordSave.Content.ReadFromJsonAsync<PayrollOrdinaryStampRowLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync(
            "/api/v1/payroll/ordinary-stamp-report/stamp",
            new BatchStampPayrollReceiptsLegacyRequest(CompanyOne, new List<int> { ordSaved!.Id }, "4.0", null, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/payroll/ordinary-stamp-report?companyId=1&liquidationId={liqId}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var agSave = await _client.PostAsJsonAsync(
            "/api/v1/payroll/aguinaldo-stamp-report",
            new SavePayrollAguinaldoStampRecordLegacyRequest(
                CompanyOne, liqId + 1, 20, 40, $"AG-{suffix}", $"A-{suffix}", "AGU", "Luis Solis", today, 89, $"REF-AG-{suffix}", 11000m, "admin"));
        agSave.StatusCode.Should().Be(HttpStatusCode.OK);
        var agSaved = await agSave.Content.ReadFromJsonAsync<PayrollAguinaldoStampRowLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync(
            "/api/v1/payroll/aguinaldo-stamp-report/stamp",
            new BatchStampPayrollReceiptsLegacyRequest(CompanyOne, new List<int> { agSaved!.Id }, "4.0", null, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/payroll/aguinaldo-stamp-report?companyId=1&liquidationId={liqId + 1}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/payroll/department-concept-totals",
            new SavePayrollDepartmentConceptLegacyRequest(
                CompanyOne, 1, "SEMANAL", 50, "SEM-50", 1, 3, "TRAFICO", "P01", "SUELDO", 15000m, today.Year, 1, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/payroll/department-concept-totals?companyId=1&periodFromId=50&periodToId=50"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/payroll/worker-department-concept-totals",
            new SavePayrollWorkerDeptConceptLegacyRequest(
                CompanyOne, 1, "SEMANAL", 50, "SEM-50", 1, "TRAFICO", "Luis Solis", "P01", "SUELDO", 6500m, 6000m, 500m, 450m, 200m, today.Year, 1, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/payroll/worker-department-concept-totals?companyId=1&periodFromId=50&periodToId=50"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var varSave = await _client.PostAsJsonAsync(
            "/api/v1/payroll/variability-imss-report",
            new SavePayrollVariabilityImssLegacyRequest(
                CompanyOne, today.Year, 3, liqId, $"VR-{suffix}", 1, "Luis Solis", $"11{liqId:D9}"[..11], 400m, 35m, 435m, true, "admin"));
        varSave.StatusCode.Should().Be(HttpStatusCode.OK);
        var varSaved = await varSave.Content.ReadFromJsonAsync<PayrollVariabilityImssRowLegacyDto>(JsonOptions);
        var batchRes = await _client.PostAsJsonAsync(
            "/api/v1/payroll/variability-imss-report/apply-sbc",
            new ApplyPayrollVariabilityBatchLegacyRequest(CompanyOne, 3, new List<int> { varSaved!.Id }, "admin"));
        batchRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var batchBody = await batchRes.Content.ReadFromJsonAsync<PayrollVariabilityBatchResultLegacyDto>(JsonOptions);
        batchBody!.TotalUpdated.Should().Be(1);
    }
}
