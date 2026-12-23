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
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Features.Lookups.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Lookups.Parity;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class Wave06PickLookupsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave06PickLookupsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task All469Wave06PickLookups_ShouldExecuteMetadataAndQueryEndpointsCleanly()
    {
        var keys = Wave06PickParityLookups.GetAllKeys();
        keys.Should().HaveCount(469);

        foreach (var key in keys)
        {
            var metaResp = await _client.GetAsync($"/api/v1/lookups/{key}/metadata");
            metaResp.StatusCode.Should().Be(HttpStatusCode.OK, $"Metadata for {key} must return 200 OK");
            var meta = await metaResp.Content.ReadFromJsonAsync<LookupMetadataDto>(JsonOptions);
            meta!.Columns.Should().NotBeEmpty();

            var queryResp = await _client.GetAsync($"/api/v1/lookups/{key}?companyId={CompanyOne}&limit=3");
            var queryBody = await queryResp.Content.ReadAsStringAsync();
            queryResp.StatusCode.Should().Be(HttpStatusCode.OK, $"Query for {key} must return 200 OK. Body: {queryBody}");
        }
    }

    [Fact]
    public async Task SeededWave06PickLookups_ShouldFilterByTextAndIsolateCompanyTenants()
    {
        var tag = Guid.NewGuid().ToString("N")[..8];
        var unitToken = $"MW6-{tag}";
        var ticketToken = $"PRW6-{tag}";
        var reqToken = $"RQW6-{tag}";
        var invToken = $"FXW6-{tag}";

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            db.Units.AddRange(
                new Unit(0, unitToken, $"V6{tag}1", $"P1{tag[..4]}", "Freightliner", 2025, "TRACTO", CompanyOne),
                new Unit(0, $"O-{unitToken}", $"V6{tag}2", $"P2{tag[..4]}", "Freightliner", 2025, "TRACTO", CompanyTwo));
            db.CanonicalInternalTickets.AddRange(
                new CanonicalInternalTicket { CompanyId = CompanyOne, Title = $"Proyecto {ticketToken}", Description = ticketToken, CreatedBy = "it" },
                new CanonicalInternalTicket { CompanyId = CompanyTwo, Title = $"Otro {ticketToken} C2", Description = $"O-{ticketToken}", CreatedBy = "it" });
            db.PurchaseRequisitions.AddRange(
                new PurchaseRequisition { CompanyId = CompanyOne, Folio = reqToken, RequestedByEmployeeName = "Taller", Department = "MTTO", CreatedBy = "it" },
                new PurchaseRequisition { CompanyId = CompanyTwo, Folio = $"O-{reqToken}", RequestedByEmployeeName = "Otro C2", Department = "MTTO", CreatedBy = "it" });
            db.CfdiBillingDocuments.AddRange(
                new CfdiBillingDocument { CompanyId = CompanyOne, Serie = "W6", Folio = invToken, RfcEmisor = "VTX260101AAA", RazonSocialEmisor = "Vortex", RfcReceptor = "XAXX010101000", RazonSocialReceptor = "Cliente", EstadoTimbrado = "TIMBRADO", CreatedBy = "it" },
                new CfdiBillingDocument { CompanyId = CompanyTwo, Serie = "W6", Folio = $"O-{invToken}", RfcEmisor = "OTR260101AAA", RazonSocialEmisor = "Otro C2", RfcReceptor = "XAXX010101000", RazonSocialReceptor = "Cliente", EstadoTimbrado = "TIMBRADO", CreatedBy = "it" });
            await db.SaveChangesAsync();
        }

        var checks = new (string Key, string Token)[]
        {
            ("pickmarcas", unitToken),
            ("pickproyectos", ticketToken),
            ("pickrequisicion", reqToken),
            ("pickusocfdi", invToken)
        };

        foreach (var (key, token) in checks)
        {
            var resp = await _client.GetAsync($"/api/v1/lookups/{key}?companyId={CompanyOne}&filter={token}&limit=10");
            var body = await resp.Content.ReadAsStringAsync();
            resp.StatusCode.Should().Be(HttpStatusCode.OK, $"Seeded lookup {key} failed: {body}");
            var items = await resp.Content.ReadFromJsonAsync<List<LookupItemDto>>(JsonOptions);
            items.Should().NotBeNull();
            items!.Should().NotBeEmpty($"Lookup {key} must return CompanyOne seeded item {token}");
            items.Should().NotContain(i => (i.Code != null && i.Code.StartsWith("O-")) || i.Description.Contains("C2"),
                $"Lookup {key} must isolate CompanyTwo items");
        }
    }
}
