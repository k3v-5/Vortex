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
public class SubLotD01157EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01157EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/corporate-governance/edi-received-orders?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/petty-cash-statement?companyId=1&pettyCashBoxId=1&startDateUtc=2026-01-01&endDateUtc=2026-01-02"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/crm-executives?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/unlinked-audited-expenses?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/pending-orders-mass-delete?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/company-fiscal-profiles?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L824ToL829_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        (await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/crm-executives",
            new SaveCrmExecutiveLegacyRequest(CompanyOne, 0, "", "ACTIVO", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/edi-received-orders",
            new UpsertExternalEdiOrderLegacyRequest(
                CompanyOne, $"EDI-{suffix}", 10, "BMW", "SLP", "NLD", DateTime.UtcNow, false, "Partes", "1", "PENDIENTE", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/corporate-governance/edi-received-orders?companyId=1&ediReference=EDI-{suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var t0 = DateTime.UtcNow.AddDays(-2);
        (await _client.PostAsJsonAsync("/api/v1/fleet/units/petty-cash-statement",
            new RecordPettyCashStatementMovementLegacyRequest(
                CompanyOne, 9, "Caja MTY", DateTime.UtcNow.AddDays(-1), "APLICADO", "VIATICOS", "Op", "Op", 500m, 100m, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/fleet/units/petty-cash-statement?companyId=1&pettyCashBoxId=9&startDateUtc={Uri.EscapeDataString(t0.ToString("O"))}&endDateUtc={Uri.EscapeDataString(DateTime.UtcNow.ToString("O"))}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/crm-executives",
            new SaveCrmExecutiveLegacyRequest(CompanyOne, 0, $"Exec {suffix}", "ACTIVO", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync("/api/v1/fleet/units/unlinked-audited-expenses",
            new RecordUnlinkedAuditedExpenseLegacyRequest(
                CompanyOne, $"EXP-{suffix}", $"Op {suffix}", $"BIT-{suffix}", "Caseta", 350m, DateTime.UtcNow, false, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/pending-orders-mass-delete",
            new UpsertPendingOrderForMassDeleteLegacyRequest(
                CompanyOne, 5501, "ACME", 4, "CONV", DateTime.UtcNow, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/pending-orders-mass-delete/execute",
            new MassDeletePendingOrdersLegacyRequest(CompanyOne, [5501], "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/company-fiscal-profiles",
            new UpsertCompanyFiscalProfileLegacyRequest(
                CompanyOne, $"Empresa {suffix}", $"VLO{suffix}99", "601", "CSD-100", DateTime.UtcNow.AddDays(90), "FA", "CP", "ACTIVO", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
