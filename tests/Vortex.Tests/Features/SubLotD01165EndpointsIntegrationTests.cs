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
public class SubLotD01165EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01165EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/billing/invoices/invoice-release-locks?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/general-ledger-mayor?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/carrier-rig-vins?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/trip-settlement-control?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/prior-settlement-balances?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/settlement-fuel-bonus-audits?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L872ToL877_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        // L872: Invoice start-date release
        (await _client.PostAsJsonAsync("/api/v1/billing/invoices/invoice-release-locks",
            new UpsertInvoiceStartDateReleaseLegacyRequest(0, CompanyOne, 5001, "F", 5001, 10, $"Cliente {suffix}", DateTime.UtcNow, 11, 22, "PESOS", 18000m, false, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/billing/invoices/invoice-release-locks/toggle",
            new ToggleInvoiceReleaseStatusLegacyRequest(CompanyOne, 5001, true, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L873: General Ledger Mayor
        (await _client.PostAsJsonAsync("/api/v1/treasury/accounts/general-ledger-mayor",
            new UpsertGeneralLedgerMayorEntryLegacyRequest(0, CompanyOne, 200, "2101-01", "Proveedores", $"P-{suffix}", "EGRESO", DateTime.UtcNow, "CC-02", 5000m, 1000m, 500m, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L874: Carrier Rig VIN links
        var vinResp = await _client.PostAsJsonAsync("/api/v1/corporate-governance/carrier-rig-vins",
            new UpsertCarrierRigVinLegacyRequest(0, CompanyOne, 10, "Nissan", $"VIN{suffix}999", $"REF-{suffix}", "admin"));
        vinResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var vinDto = await vinResp.Content.ReadFromJsonAsync<CarrierRigVinBitacoraLinkLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/carrier-rig-vins/link",
            new LinkVinToBitacoraLegacyRequest(CompanyOne, vinDto!.Id, 888, "Carga madrina", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L875: Trip settlement control
        var ctrlResp = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/trip-settlement-control",
            new UpsertDriverTripSettlementControlLegacyRequest(0, CompanyOne, 77, 15, $"Op {suffix}", 888, $"BIT-{suffix}", 1, 3200m, 500m, 500m, "admin"));
        ctrlResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var ctrlDto = await ctrlResp.Content.ReadFromJsonAsync<DriverTripSettlementControlLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync("/api/v1/treasury/accounts/trip-settlement-control/real-km",
            new UpdateSettlementBitacoraRealKmLegacyRequest(CompanyOne, ctrlDto!.Id, 520m, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L876: Prior settlement agreements
        var balResp = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/prior-settlement-balances",
            new UpsertPriorSettlementBalanceLegacyRequest(0, CompanyOne, 15, $"Op {suffix}", $"LIQ-{suffix}", 2400m, "admin"));
        balResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var balDto = await balResp.Content.ReadFromJsonAsync<PriorSettlementAgreementBalanceLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync("/api/v1/treasury/accounts/prior-settlement-balances/generate-agreement",
            new GenerateGroupedAgreementLegacyRequest(CompanyOne, 15, new List<int> { balDto!.Id }, "CONVENIO", "SEMANAL", 4, DateTime.UtcNow, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L877: Fuel bonus audit
        (await _client.PostAsJsonAsync("/api/v1/treasury/accounts/settlement-fuel-bonus-audits",
            new UpsertSettlementFuelBonusAuditLegacyRequest(0, CompanyOne, $"LIQ-{suffix}", 15, $"Op {suffix}", 1000m, 330m, 350m, 2.8m, 22m, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
