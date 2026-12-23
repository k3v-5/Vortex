using System;
using System.Collections.Generic;
using System.Linq;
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
public class Wave05PickLookupsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave05PickLookupsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task All240Wave05PickLookups_ShouldExecuteMetadataAndLivePostgreSqlQueries()
    {
        var keys = Wave05PickParityLookups.GetAllKeys();
        keys.Should().HaveCount(240);

        foreach (var key in keys)
        {
            var metaResp = await _client.GetAsync($"/api/v1/lookups/{key}/metadata");
            metaResp.StatusCode.Should().Be(HttpStatusCode.OK, $"Metadata for {key} must return 200 OK");
            var meta = await metaResp.Content.ReadFromJsonAsync<LookupMetadataDto>(JsonOptions);
            meta!.Columns.Should().NotBeEmpty();

            var queryResp = await _client.GetAsync($"/api/v1/lookups/{key}?companyId={CompanyOne}&limit=3");
            var queryBody = await queryResp.Content.ReadAsStringAsync();
            queryResp.StatusCode.Should().Be(HttpStatusCode.OK, $"Live Postgres query for {key} must return 200 OK. Body: {queryBody}");
        }
    }

    [Fact]
    public async Task SeededPickLookups_ShouldFilterByTextAndIsolateCompanyTenantsOnPostgreSql()
    {
        var tag = Guid.NewGuid().ToString("N")[..8];
        var orderToken = $"PEDW5-{tag}";
        var storeToken = $"ALMW5-{tag}";
        var assetToken = $"FAW5-{tag}";
        var unitToken = $"UW5-{tag}";

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            db.CustomerFreightOrders.AddRange(
                new CustomerFreightOrder { CompanyId = CompanyOne, Folio = orderToken, OriginLocationName = "MTY", DestinationLocationName = "GDL", CreatedBy = "it" },
                new CustomerFreightOrder { CompanyId = CompanyTwo, Folio = $"OTHER-{orderToken}", OriginLocationName = "GDL", DestinationLocationName = "MTY", CreatedBy = "it" });
            db.WarehouseStores.AddRange(
                new WarehouseStore { CompanyId = CompanyOne, Code = storeToken, Name = $"Almacen {storeToken}", WarehouseType = WarehouseStoreType.GeneralRefacciones, IsActive = true, CreatedBy = "it" },
                new WarehouseStore { CompanyId = CompanyTwo, Code = $"O-{storeToken}", Name = $"Almacen {storeToken} C2", WarehouseType = WarehouseStoreType.GeneralRefacciones, IsActive = true, CreatedBy = "it" });
            db.FixedAssets.AddRange(
                new FixedAsset { CompanyId = CompanyOne, AssetCode = assetToken, Description = $"Activo {assetToken}", CreatedBy = "it" },
                new FixedAsset { CompanyId = CompanyTwo, AssetCode = $"O-{assetToken}", Description = $"Activo {assetToken} C2", CreatedBy = "it" });
            db.Units.AddRange(
                new Unit(0, unitToken, $"VIN{tag}1", $"PL1{tag[..4]}", "Kenworth", 2025, "TRACTO", CompanyOne),
                new Unit(0, $"O-{unitToken}", $"VIN{tag}2", $"PL2{tag[..4]}", "Kenworth", 2025, "TRACTO", CompanyTwo));
            await db.SaveChangesAsync();
        }

        var checks = new (string Key, string Token)[]
        {
            ("pickabcordenpedidofolio", orderToken),
            ("pickalmacen", storeToken),
            ("pickactivosfijos", assetToken),
            ("pickactivomotriz", unitToken)
        };

        foreach (var (key, token) in checks)
        {
            var resp = await _client.GetAsync($"/api/v1/lookups/{key}?companyId={CompanyOne}&filter={token}&limit=10");
            var body = await resp.Content.ReadAsStringAsync();
            resp.StatusCode.Should().Be(HttpStatusCode.OK, $"Seeded lookup {key} failed: {body}");
            var items = await resp.Content.ReadFromJsonAsync<List<LookupItemDto>>(JsonOptions);
            items.Should().NotBeNull();
            items!.Should().Contain(i => (i.Code != null && i.Code == token) || i.Description.Contains(token),
                $"Lookup {key} must return CompanyOne seeded item {token}");
            items.Should().NotContain(i => (i.Code != null && i.Code.StartsWith("O-")) || i.Description.Contains("C2"),
                $"Lookup {key} must isolate CompanyTwo items");
        }
    }
}
