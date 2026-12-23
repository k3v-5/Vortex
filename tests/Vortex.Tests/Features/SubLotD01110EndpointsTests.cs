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
public class SubLotD01110EndpointsTests : IAsyncLifetime
{
    private const int TenantCompanyId = 1;
    private const int OtherCompanyId = 2;

    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01110EndpointsTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
            CompanyId = TenantCompanyId
        });
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await loginResp.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOptions);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Theory]
    [InlineData("/api/v1/driver-expenses/legacy/worker-policies")]
    [InlineData("/api/v1/workforce/external-workers/legacy")]
    public async Task D01110_StrictCompanyEndpoints_ShouldRejectZeroCompany_AndReturn200WhenValid(string basePath)
    {
        using var badReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId=0");
        badReq.Headers.Add("X-Company-Id", "0");
        var badResp = await _client.SendAsync(badReq);
        badResp.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        using var okReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId={TenantCompanyId}");
        okReq.Headers.Add("X-Company-Id", $"{TenantCompanyId}");
        var okResp = await _client.SendAsync(okReq);
        okResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task D01110_HttpRoundtrip_ShouldValidateCrudRulesConflictsAndTenantIsolation()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();

        // 1. Employee Types (abcTipoTrabajador.aspx) + Conflict on System Record
        var badEmpType = await _client.PostAsJsonAsync(
            $"/api/v1/payroll/employee-types/legacy?companyId={TenantCompanyId}",
            new SaveEmployeeTypeLegacyRequest(0, TenantCompanyId, "", "ACTIVO"));
        badEmpType.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var sysTypeResp = await _client.PostAsJsonAsync(
            $"/api/v1/payroll/employee-types/legacy?companyId={TenantCompanyId}",
            new SaveEmployeeTypeLegacyRequest(0, TenantCompanyId, $"SYS_{suffix}", "ACTIVO", false, 4, "ADM"));
        sysTypeResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var sysTypeDto = await sysTypeResp.Content.ReadFromJsonAsync<EmployeeTypeLegacyDto>(JsonOptions);
        sysTypeDto!.IsSystemRecord.Should().BeTrue();

        var delSysResp = await _client.DeleteAsync($"/api/v1/payroll/employee-types/legacy/{sysTypeDto.Id}?companyId={TenantCompanyId}");
        delSysResp.StatusCode.Should().Be(HttpStatusCode.Conflict);

        // 2. External Workers (abcTrabajadoreExterno.aspx) + Conflict + Tenant Isolation
        var badExt = await _client.PostAsJsonAsync(
            $"/api/v1/workforce/external-workers/legacy?companyId={TenantCompanyId}",
            new SaveExternalWorkerLegacyRequest(0, TenantCompanyId, "", "Sin Nombre"));
        badExt.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var createExt = await _client.PostAsJsonAsync(
            $"/api/v1/workforce/external-workers/legacy?companyId={TenantCompanyId}",
            new SaveExternalWorkerLegacyRequest(0, TenantCompanyId, $"Pedro_{suffix}", "Contratista Sur", "Clave!123", true, true, "ADM"));
        createExt.StatusCode.Should().Be(HttpStatusCode.OK);
        var extDto = await createExt.Content.ReadFromJsonAsync<ExternalWorkerLegacyDto>(JsonOptions);
        extDto!.HasAccessKey.Should().BeTrue();

        var dupExt = await _client.PostAsJsonAsync(
            $"/api/v1/workforce/external-workers/legacy?companyId={TenantCompanyId}",
            new SaveExternalWorkerLegacyRequest(0, TenantCompanyId, $"PEDRO_{suffix}", "CONTRATISTA SUR", null, false, false, "ADM"));
        dupExt.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var otherTenantGet = await _client.GetAsync($"/api/v1/workforce/external-workers/legacy/{extDto.Id}?companyId={OtherCompanyId}");
        otherTenantGet.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var delExt = await _client.DeleteAsync($"/api/v1/workforce/external-workers/legacy/{extDto.Id}?companyId={TenantCompanyId}");
        delExt.StatusCode.Should().Be(HttpStatusCode.OK);

        // 3. Route Legs (abcTramos / abcTramosCompleta) + Salary Calc + Clone + Return + Safe Delete
        var badLeg = await _client.PostAsJsonAsync(
            $"/api/v1/route-planning/legs/legacy-complete?companyId={TenantCompanyId}",
            new SaveRouteLegCompleteLegacyRequest(CompanyId: TenantCompanyId, OriginLocationId: 1, OriginLocationName: "A", DestinationLocationId: 2, DestinationLocationName: "B", DistanceKm: 0m));
        badLeg.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var saveLeg = await _client.PostAsJsonAsync(
            $"/api/v1/route-planning/legs/legacy-complete?companyId={TenantCompanyId}",
            new SaveRouteLegCompleteLegacyRequest(
                0, TenantCompanyId, $"LEG_{suffix}", null, 1, "Monterrey", 2, "Saltillo",
                85.5m, 1.5m, 90, 105, 3.0m, 2.5m, "NORTE", "practical", "TRACTO", "T3S2",
                "CARGADO", null, "POR_KILOMETRO", 5.0m, "MXN", 3.0m, 0m, 0m, 24.0m, 20.0m,
                25.6m, -100.3m, 25.4m, -100.9m, null, false, false, false, false, false, true, true, null, null, null, "ADM"));
        saveLeg.StatusCode.Should().Be(HttpStatusCode.OK);
        var legDto = await saveLeg.Content.ReadFromJsonAsync<RouteLegCompleteLegacyDto>(JsonOptions);
        legDto!.SctAxleCount.Should().Be(5);

        var salaryResp = await _client.PostAsJsonAsync(
            "/api/v1/route-planning/legs/calculate-operator-salary",
            new CalculateOperatorLegSalaryRequest("POR_KILOMETRO", 5.0m, "MXN", 20m, 85.5m, 53.13m));
        salaryResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var salaryDto = await salaryResp.Content.ReadFromJsonAsync<OperatorLegSalaryResultDto>(JsonOptions);
        salaryDto!.SueldoOperadorMxn.Should().Be(427.50m);

        var returnLegResp = await _client.PostAsync(
            $"/api/v1/route-planning/legs/{legDto.Id}/return-leg?companyId={TenantCompanyId}",
            null);
        returnLegResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var returnLegDto = await returnLegResp.Content.ReadFromJsonAsync<RouteLegCompleteLegacyDto>(JsonOptions);
        returnLegDto!.IsReturnLeg.Should().BeTrue();
        returnLegDto.OriginLocationName.Should().Be("Saltillo");

        (await _client.DeleteAsync($"/api/v1/route-planning/legs/{returnLegDto.Id}/legacy-safe?companyId={TenantCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.DeleteAsync($"/api/v1/route-planning/legs/{legDto.Id}/legacy-safe?companyId={TenantCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
