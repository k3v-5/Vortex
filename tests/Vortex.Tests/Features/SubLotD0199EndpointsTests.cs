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
public class SubLotD0199EndpointsTests : IAsyncLifetime
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD0199EndpointsTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
            CompanyId = 1
        });
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await loginResp.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOptions);
        auth.Should().NotBeNull();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Theory]
    [InlineData("/api/v1/direct-deposit-reimbursements/legacy/bank-accounts")]
    [InlineData("/api/v1/direct-deposit-reimbursements/legacy/cxp-expense-concepts")]
    [InlineData("/api/v1/direct-deposit-reimbursements/legacy/bank-accounts/1/next-check")]
    [InlineData("/api/v1/direct-deposit-reimbursements/legacy/bank-accounts/1/skip-policy")]
    [InlineData("/api/v1/direct-deposit-reimbursements/legacy/complete-deposits/1/evidences")]
    [InlineData("/api/v1/direct-deposit-reimbursements/legacy/complete-deposits/1/label-prints")]
    [InlineData("/api/v1/direct-deposit-reimbursements/legacy/reimbursement-requests/pick")]
    [InlineData("/api/v1/workshop/legacy/service-requests/unit-subtypes")]
    [InlineData("/api/v1/workshop/legacy/service-requests/box-lines")]
    [InlineData("/api/v1/workshop/legacy/service-requests/find-trailers")]
    [InlineData("/api/v1/workshop/legacy/service-requests/pick")]
    [InlineData("/api/v1/driver-expenses/legacy/allowance-schedules")]
    [InlineData("/api/v1/driver-expenses/legacy/viaticos/pending-union")]
    [InlineData("/api/v1/driver-expenses/legacy/viaticos/1/union-links")]
    public async Task D0199_GetEndpoints_Should_EnforceStrictTenantId_AndReturn200WhenValid(string basePath)
    {
        using var badReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId=0");
        badReq.Headers.Add("X-Company-Id", "0");
        var badRes = await _client.SendAsync(badReq);
        badRes.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        using var okReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId=1");
        okReq.Headers.Add("X-Company-Id", "1");
        var okRes = await _client.SendAsync(okReq);
        okRes.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task D0199_PostEndpoints_Should_PersistAndQueryAcrossTreasuryWorkshopAndViaticos()
    {
        var reqSimple = new SaveSimpleDirectDepositLegacyRequest(
            0, 1, 10, "Admin", 20, "OPERADOR", "Beneficiario HTTP", "00112233", "BBVA", null, 1200m,
            "Prueba HTTP simple", null, "TRANSFERENCIA", null, null, "admin");
        var simpleResp = await _client.PostAsJsonAsync("/api/v1/direct-deposit-reimbursements/legacy/simple-deposits?companyId=1", reqSimple);
        simpleResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var simpleDto = await simpleResp.Content.ReadFromJsonAsync<SimpleDirectDepositLegacyDto>(JsonOptions);
        simpleDto.Should().NotBeNull();
        simpleDto!.Amount.Should().Be(1200m);

        var srvReq = new SaveServicePlacementRequestLegacy(
            0, 1, DateTime.UtcNow.AddDays(1), "Caja 53", "Trafico HTTP", null, "Obs HTTP",
            1, "Patio Central", null, null, null, null, null, null, null, "admin");
        var srvResp = await _client.PostAsJsonAsync("/api/v1/workshop/legacy/service-requests?companyId=1", srvReq);
        srvResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var srvDto = await srvResp.Content.ReadFromJsonAsync<ServicePlacementRequestDto>(JsonOptions);
        srvDto!.Status.Should().Be("REGISTRADO");

        var tariffReq = new SaveTravelAllowanceRateScheduleRequest(
            0, 1, "EFECTIVO", "EFECTIVO", "DIARIO", "A", 180m, DateTime.UtcNow.AddMonths(3), true, "admin");
        var tariffResp = await _client.PostAsJsonAsync("/api/v1/driver-expenses/legacy/allowance-schedules?companyId=1", tariffReq);
        tariffResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
