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
public class SubLotD01156EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01156EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/fleet/units/owner-pay-dispatch?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/attachment-dossiers?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/dispatch-document-packets?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/employee-uniforms/operator-endowments?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/corporate-governance/ecm-telemetry-history?companyId=1&unitCode=TR1&startDateUtc=2026-01-01&endDateUtc=2026-01-02"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L818ToL823_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        var badEndowment = await _client.PostAsJsonAsync(
            "/api/v1/employee-uniforms/operator-endowments",
            new UpsertOperatorUniformEndowmentLegacyRequest(
                CompanyOne, $"DOT-{suffix}", "OP-1", "Op", "ITEM", "Desc", "M", 0, 100m, DateTime.UtcNow, "ENTREGADO", "admin"));
        badEndowment.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var orderUpsert = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/owner-pay-dispatch",
            new UpsertOwnerPayDispatchOrderLegacyRequest(
                CompanyOne, 7701, 2, 9, $"TR-{suffix}", false, false, false, false, false, null, false, null, "admin"));
        orderUpsert.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/fleet/units/owner-pay-dispatch/execute",
            new ExecuteOwnerPayTripDispatchLegacyRequest(CompanyOne, 7701, DateTime.UtcNow, DateTime.UtcNow.AddHours(6), "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync("/api/v1/fleet/units/attachment-dossiers",
            new UpsertTripAttachmentDossierLegacyRequest(
                CompanyOne, $"EXP-{suffix}", $"BIT-{suffix}", "ACME", "Luis", $"TR-{suffix}", "POD", "POD", null, 2, 2, true, "LIBERADO", null, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/fleet/units/attachment-dossiers?companyId=1&tripFolio=BIT-{suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync("/api/v1/fleet/units/dispatch-document-packets",
            new UpsertTripDispatchDocumentPacketLegacyRequest(
                CompanyOne, $"DESP-{suffix}", 7701, 55, "CP-1", "Carta Porte", "CARTAPORTE", null, null, true, "TOK-1", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/fleet/units/dispatch-document-packets/approve",
            new ApproveDispatchDocumentPacketLegacyRequest(CompanyOne, $"DESP-{suffix}", "CP-1", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync("/api/v1/employee-uniforms/operator-endowments",
            new UpsertOperatorUniformEndowmentLegacyRequest(
                CompanyOne, $"DOT-{suffix}", "OP-99", "Mario", "CASCO", "Casco Seguridad", "U", 1, 320m, DateTime.UtcNow, "ENTREGADO", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/employee-uniforms/operator-endowments?companyId=1&operatorEmployeeNumber=OP-99"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var t0 = DateTime.UtcNow.AddHours(-2);
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/ecm-telemetry-history",
            new RecordEcmHistoryPositionLegacyRequest(
                CompanyOne, "V2", $"TR-{suffix}", t0, true, 80m, false, 5000m, 400m, 3m, 3.5m, 25.6m, -100.3m, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/corporate-governance/ecm-telemetry-history?companyId=1&unitCode=TR-{suffix}&startDateUtc={Uri.EscapeDataString(t0.AddMinutes(-5).ToString("O"))}&endDateUtc={Uri.EscapeDataString(DateTime.UtcNow.ToString("O"))}&historyVersion=V2"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
