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
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01144EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01144EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/fleet/units/maneuver-invoice-reconciliation/1/links"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/consignment-exit-reconciliation/1/margin"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/yard-maneuver-reconciliation/1/links"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/permit-carrier-trip-reconciliation/1/links"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/whatsapp-rule-groups"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/beneficiary-cfdi-xml-configs"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L746ToL751_HttpEndpoints_ShouldValidateBadInputAndPersistEndToEnd()
    {
        int invManId;
        int invConsId;
        int invYardId;
        int invPermId;
        int voucherSeed = Random.Shared.Next(100000, 900000);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var suffix = Guid.NewGuid().ToString("N")[..6];

            var invMan = new VendorInvoice
            {
                CompanyId = CompanyOne, VendorId = 746, VendorRfc = "MAN010101AAA", VendorLegalName = "MAN HTTP",
                Series = "M", Folio = $"746-{suffix}", Uuid = $"U746-{suffix}", IssueDateUtc = DateTime.UtcNow,
                DueDateUtc = DateTime.UtcNow.AddDays(30), Subtotal = 1800m, TotalAmount = 2088m, CurrentBalance = 2088m
            };
            var invCons = new VendorInvoice
            {
                CompanyId = CompanyOne, VendorId = 747, VendorRfc = "CON010101AAA", VendorLegalName = "CON HTTP",
                Series = "C", Folio = $"747-{suffix}", Uuid = $"U747-{suffix}", IssueDateUtc = DateTime.UtcNow,
                DueDateUtc = DateTime.UtcNow.AddDays(30), Subtotal = 5000m, TotalAmount = 5800m, CurrentBalance = 5800m
            };
            var invYard = new VendorInvoice
            {
                CompanyId = CompanyOne, VendorId = 748, VendorRfc = "YRD010101AAA", VendorLegalName = "YRD HTTP",
                Series = "Y", Folio = $"748-{suffix}", Uuid = $"U748-{suffix}", IssueDateUtc = DateTime.UtcNow,
                DueDateUtc = DateTime.UtcNow.AddDays(30), Subtotal = 1200m, TotalAmount = 1392m, CurrentBalance = 1392m
            };
            var invPerm = new VendorInvoice
            {
                CompanyId = CompanyOne, VendorId = 749, VendorRfc = "PRM010101AAA", VendorLegalName = "PRM HTTP",
                Series = "P", Folio = $"749-{suffix}", Uuid = $"U749-{suffix}", IssueDateUtc = DateTime.UtcNow,
                DueDateUtc = DateTime.UtcNow.AddDays(30), Subtotal = 7500m, TotalAmount = 8700m, CurrentBalance = 8700m
            };
            db.VendorInvoices.AddRange(invMan, invCons, invYard, invPerm);
            await db.SaveChangesAsync();

            invManId = invMan.Id;
            invConsId = invCons.Id;
            invYardId = invYard.Id;
            invPermId = invPerm.Id;
        }

        // FluentValidation 400 checks
        (await _client.PostAsJsonAsync("/api/v1/fleet/units/maneuver-invoice-reconciliation/link",
            new LinkManeuverVouchersToInvoiceLegacyRequest(CompanyOne, invManId, new List<ManeuverVoucherItemInputDto>(), "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/whatsapp-rule-groups",
            new SaveUserWhatsAppRuleGroupLegacyRequest(CompanyOne, null, 1, "admin", "RULE_WA", "Desc", "", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await _client.PutAsJsonAsync("/api/v1/treasury/accounts/beneficiary-cfdi-xml-configs/toggle",
            new ToggleBeneficiaryCfdiXmlNodeParamLegacyRequest(CompanyOne, 1, 1, "Municipio", true, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // L746: Link maneuver + send to CxP
        (await _client.PostAsJsonAsync("/api/v1/fleet/units/maneuver-invoice-reconciliation/link",
            new LinkManeuverVouchersToInvoiceLegacyRequest(CompanyOne, invManId,
                new List<ManeuverVoucherItemInputDto> { new(voucherSeed + 1, "T-746", "MAN HTTP", DateTime.UtcNow, 1800m) }, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/fleet/units/maneuver-invoice-reconciliation/send-cxp",
            new SendManeuverInvoiceToCxPLegacyRequest(CompanyOne, invManId, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L747: Link consignment exit matching Subtotal=5000 + send to CxP
        (await _client.PostAsJsonAsync("/api/v1/fleet/units/consignment-exit-reconciliation/link",
            new LinkConsignmentExitsToInvoiceLegacyRequest(CompanyOne, invConsId,
                new List<ConsignmentWarehouseExitInputDto> { new(voucherSeed + 2, 10, "ALM HTTP", "CON HTTP", DateTime.UtcNow, 2m, 5000m) }, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/fleet/units/consignment-exit-reconciliation/send-cxp",
            new SendConsignmentExitInvoiceToCxPLegacyRequest(CompanyOne, invConsId, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L748: Yard maneuver voucher link + send to CxP
        (await _client.PostAsJsonAsync("/api/v1/fleet/units/yard-maneuver-reconciliation/link",
            new LinkYardManeuverVouchersToInvoiceLegacyRequest(CompanyOne, invYardId,
                new List<YardManeuverVoucherInputDto> { new(voucherSeed + 3, 9001, "MSCU9990001", "YRD HTTP", DateTime.UtcNow, 1200m) }, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/fleet/units/yard-maneuver-reconciliation/send-cxp",
            new SendYardManeuverVoucherInvoiceToCxPLegacyRequest(CompanyOne, invYardId, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L749: Permit carrier trip link + list
        (await _client.PostAsJsonAsync("/api/v1/fleet/units/permit-carrier-trip-reconciliation/link",
            new LinkPermitCarrierTripsToInvoiceLegacyRequest(CompanyOne, invPermId,
                new List<PermitCarrierTripInputDto> { new(voucherSeed + 4, 9002, "HLXU9990002", "PRM HTTP", DateTime.UtcNow, 7500m) }, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/fleet/units/permit-carrier-trip-reconciliation/{invPermId}/links?companyId={CompanyOne}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L750: WhatsApp rule group save + list
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/whatsapp-rule-groups",
            new SaveUserWhatsAppRuleGroupLegacyRequest(CompanyOne, null, 750, "ops_user", $"WA_{voucherSeed}", "Regla Operativa", "120363011122233344@g.us", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/corporate-governance/whatsapp-rule-groups?targetUserId=750&companyId={CompanyOne}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L751: Beneficiary CFDI XML config upsert + whitelisted toggle
        var upsertResp = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/beneficiary-cfdi-xml-configs",
            new UpsertBeneficiaryCfdiXmlConfigLegacyRequest(CompanyOne, voucherSeed + 5, "CLIENTE CFDI HTTP", "CCF010101AA1", false, false, false, "admin"));
        upsertResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var cfg = await upsertResp.Content.ReadFromJsonAsync<BeneficiaryCfdiXmlNodeConfigLegacyDto>(JsonOptions);

        (await _client.PutAsJsonAsync("/api/v1/treasury/accounts/beneficiary-cfdi-xml-configs/toggle",
            new ToggleBeneficiaryCfdiXmlNodeParamLegacyRequest(CompanyOne, cfg!.Id, cfg.BeneficiaryId, "Localidad", true, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
