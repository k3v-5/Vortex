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
public class SubLotD01180EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01180EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/fleet/units/dispatch-compliance-orders?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/carrier-permit-dispatches?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldPersistAndExecuteAllD01180Flows()
    {
        var today = DateTime.UtcNow.Date;

        var saveComp = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/dispatch-compliance-orders",
            new SaveDispatchComplianceOrderLegacyRequest(1, "OC-8001", 10, "Op Uno", "Op Dos", "CAJA-80", WorkerDocsStatus: "ADVERTENCIA_2", User: "admin"));
        saveComp.StatusCode.Should().Be(HttpStatusCode.OK);
        var compDto = await saveComp.Content.ReadFromJsonAsync<DispatchComplianceOrderLegacyDto>(JsonOptions);

        var execComp = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/dispatch-compliance-orders/execute",
            new ExecuteCompliantDispatchLegacyRequest(1, compDto!.Id, User: "admin"));
        execComp.StatusCode.Should().Be(HttpStatusCode.OK);
        var execRes = await execComp.Content.ReadFromJsonAsync<ExecuteCompliantDispatchResultLegacyDto>(JsonOptions);
        execRes!.Warnings.Should().ContainSingle();

        var savePerm = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/carrier-permit-dispatches",
            new SaveCarrierPermitDispatchLegacyRequest(1, "PERM-8001", 80, "Permisionario HTTP", true, false, today, today.AddDays(2), "SUAT-8001", "", true, "admin"));
        savePerm.StatusCode.Should().Be(HttpStatusCode.OK);
        var permDto = await savePerm.Content.ReadFromJsonAsync<CarrierPermitDispatchLegacyDto>(JsonOptions);

        var assignLetter = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/carrier-permit-dispatches/assign-instruction-letter",
            new AssignInstructionLetterLegacyRequest(1, permDto!.Id, "CI-8001", "admin"));
        assignLetter.StatusCode.Should().Be(HttpStatusCode.OK);

        var genPerm = await _client.PostAsync(
            $"/api/v1/fleet/units/carrier-permit-dispatches/{permDto.Id}/generate?companyId=1&user=admin", null);
        genPerm.StatusCode.Should().Be(HttpStatusCode.OK);
        var permGenDto = await genPerm.Content.ReadFromJsonAsync<CarrierPermitDispatchLegacyDto>(JsonOptions);
        permGenDto!.InstructionStatus.Should().Be("GENERADA");
    }
}
