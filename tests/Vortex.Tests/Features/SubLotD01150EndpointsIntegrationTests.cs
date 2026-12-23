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
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01150EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01150EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
        using var anon = _factory.CreateClient();

        (await anon.GetAsync("/api/v1/corporate-governance/batch-cxp-accounting"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/crm-contacts"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/vendor-receipt-vouchers"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/yard-gate-control"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/agreement-route-details/1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/ally-carrier-agreements"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L782ToL787_HttpEndpoints_ShouldValidateBadInputAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        // FluentValidation 400 checks
        var badCxp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/batch-cxp-accounting/process",
            new ProcessBatchCxpAccountingLegacyRequest(CompanyOne, new List<int>(), "admin"));
        badCxp.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var badAlly = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/ally-carrier-agreements",
            new UpsertAllyCarrierAgreementLegacyRequest(CompanyOne, "", "Ally", "A", "B", "T", 0m, "MXN", DateTime.UtcNow, null, true, "admin"));
        badAlly.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // L782: Batch CxP Accounting
        var cxpResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/batch-cxp-accounting",
            new UpsertBatchCxpQueueItemLegacyRequest(CompanyOne, "Prov Test", "A", $"F-{suffix}", $"UUID-{suffix}", $"POL-{suffix}", DateTime.UtcNow, 3000m, "admin"));
        cxpResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var cxpDto = await cxpResp.Content.ReadFromJsonAsync<BatchCxpAccountingResultRowLegacyDto>(JsonOptions);

        var procCxpResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/batch-cxp-accounting/process",
            new ProcessBatchCxpAccountingLegacyRequest(CompanyOne, new List<int> { cxpDto!.Id }, "admin"));
        procCxpResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L783: CRM Contacts
        var crmResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/crm-contacts",
            new SaveCrmContactDirectoryLegacyRequest(CompanyOne, null, 783, "Empresa CRM", 1, "Matriz", $"Contacto {suffix}", "COMERCIAL", "c@crm.test", "5551112233", "Rep", "FTL", "admin"));
        crmResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var crmDto = await crmResp.Content.ReadFromJsonAsync<CrmContactDirectoryLegacyDto>(JsonOptions);

        var noteResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/crm-contacts/follow-ups",
            new CreateCrmContactTaskOrNoteLegacyRequest(CompanyOne, crmDto!.Id, "NOTA", "Seguimiento inicial", null, null, "admin"));
        noteResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L784: Vendor Receipt Voucher
        var crResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/vendor-receipt-vouchers",
            new UpsertVendorInvoiceReceiptVoucherLegacyRequest(CompanyOne, $"CR-{suffix}", "Beneficiario 1", "MTY", DateTime.UtcNow, null, "001", 2, 1000m, 160m, 0m, "admin"));
        crResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L785: Yard Gate Control
        var gateInResp = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/yard-gate-control/check-in",
            new RegisterYardGateCheckInLegacyRequest(CompanyOne, $"U-{suffix}", null, "Patio Central", "G1", "Chofer 1", "S1", null, "admin"));
        gateInResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var gateDto = await gateInResp.Content.ReadFromJsonAsync<YardGateUnitMovementLegacyDto>(JsonOptions);

        var gateOutResp = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/yard-gate-control/check-out",
            new RegisterYardGateCheckOutLegacyRequest(CompanyOne, gateDto!.Id, null, "admin"));
        gateOutResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L786: Agreement Route Details
        var agreementId = 786000 + Random.Shared.Next(1, 999);
        var segResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/agreement-route-details",
            new AddAgreementRouteSegmentLegacyRequest(CompanyOne, agreementId, null, 10, "MTY", "GDL", "CARGADO", "SENCILLO", null, 750m, 1400m, false, false, false, 0, false, false, "admin"));
        segResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L787: Ally Carrier Agreements
        var allyResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/ally-carrier-agreements",
            new UpsertAllyCarrierAgreementLegacyRequest(CompanyOne, $"ALI-{suffix}", "Aliado Norte", "MTY", "QRO", "Caja 53", 22000m, "MXN", DateTime.UtcNow, null, true, "admin"));
        allyResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
