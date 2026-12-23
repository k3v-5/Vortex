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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01119EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01119EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            if (!await db.Companies.IgnoreQueryFilters().AnyAsync(c => c.Id == CompanyTwo))
            {
                db.Companies.Add(new Company(CompanyTwo, "Vortex Logistics Dos SA", "Vortex Dos", "VLD020202BBB", "VL2"));
                await db.SaveChangesAsync();
            }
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
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task AllD01119Routes_ShouldRequireAuthorization()
    {
        using var anon = _factory.CreateClient();
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-mail?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-notes?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-parameters-system?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-permission-ro?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-series-catalog?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-type-catalog?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PricingMailAndNotesEndpoints_ShouldSupportCrudAndTenantIsolation()
    {
        var saveMailResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/legacy/pricing-mail?companyId=1",
            new SavePricingMailConfigLegacyRequest(
                0, CompanyOne, "pricing.out@vortex.local", "pricing.out", "SecOut1", "smtp.vortex.local", "587",
                "SALIDA", true, "Mensaje base", "<b>Vortex ERP</b>", true, "admin"));
        saveMailResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var mailItem = await saveMailResp.Content.ReadFromJsonAsync<PricingMailConfigItemLegacyDto>(JsonOptions);
        mailItem!.UseTls.Should().BeFalse();
        mailItem.MaskedCredential.Should().NotBe("SecOut1");

        var getMailC2 = await _client.GetFromJsonAsync<PricingMailDualConfigLegacyDto>(
            "/api/v1/commercial-agreements-pricing/legacy/pricing-mail?companyId=2", JsonOptions);
        getMailC2!.Items.Should().BeEmpty();

        var saveNoteResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/legacy/pricing-notes?companyId=1",
            new SavePricingNoteLegacyRequest(0, CompanyOne, "Nota comercial integracion", "admin"));
        saveNoteResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var note = await saveNoteResp.Content.ReadFromJsonAsync<PricingNoteCatalogLegacyDto>(JsonOptions);

        var delCrossTenant = await _client.DeleteAsync($"/api/v1/commercial-agreements-pricing/legacy/pricing-notes/{note!.Id}?companyId=2");
        delCrossTenant.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var delOk = await _client.DeleteAsync($"/api/v1/commercial-agreements-pricing/legacy/pricing-notes/{note.Id}?companyId=1");
        delOk.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task PricingParametersPermissionsSeriesAndTypesEndpoints_ShouldWorkEndToEnd()
    {
        var catalogs = await _client.GetFromJsonAsync<PricingSystemParameterCatalogsLegacyDto>(
            "/api/v1/commercial-agreements-pricing/legacy/pricing-parameters-system/catalogs?companyId=1", JsonOptions);
        catalogs!.ParameterTypes.Should().NotBeEmpty();

        var sysParams = await _client.GetFromJsonAsync<List<PricingSystemParameterExtendedLegacyDto>>(
            "/api/v1/commercial-agreements-pricing/legacy/pricing-parameters-system?companyId=1", JsonOptions);
        sysParams!.Should().Contain(p => p.Code == "KMS_RUTA");

        var saveParamResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/legacy/pricing-parameters-system?companyId=1",
            new SavePricingSystemParameterExtendedRequest(
                0, CompanyOne, "CRUCE_INT", "Cruce Internacional", "Recargo aduanal", 1, 1, 4, 4,
                false, 1.25m, 0.75m, 0m, 0m, false, 1, "FIJO", "admin"));
        saveParamResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var users = await _client.GetFromJsonAsync<List<PricingAuthHierarchyUserOptionLegacyDto>>(
            "/api/v1/commercial-agreements-pricing/legacy/pricing-permission-ro/users?companyId=1", JsonOptions);
        users!.Should().NotBeEmpty();

        var savePermResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/legacy/pricing-permission-ro?companyId=1",
            new SavePricingAuthPermissionLegacyRequest(0, CompanyOne, users![0].UserId, 15.5000m, "Nivel 1", "admin"));
        savePermResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var perm = await savePermResp.Content.ReadFromJsonAsync<PricingAuthHierarchyPermissionLegacyDto>(JsonOptions);
        perm!.AllowedValue.Should().Be(15.5000m);

        var seriesTypes = await _client.GetFromJsonAsync<List<PricingSeriesTypeOptionLegacyDto>>(
            "/api/v1/commercial-agreements-pricing/legacy/pricing-series-catalog/types?companyId=1&typeKey=TipoSerie", JsonOptions);
        seriesTypes!.Should().Contain(t => t.SeriesType == "COTIZACION");

        var negSeriesResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/legacy/pricing-series-catalog?companyId=1",
            new SavePricingSeriesCatalogLegacyRequest(0, CompanyOne, "COTIZACION", "PRICING", "SNEG", -1, "COT", false, false, false, false, 0, 0, string.Empty, "admin"));
        negSeriesResp.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var saveSeriesResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/legacy/pricing-series-catalog?companyId=1",
            new SavePricingSeriesCatalogLegacyRequest(0, CompanyOne, "COTIZACION", "PRICING", "serie_int", 100, "COT", false, false, false, false, 0, 0, string.Empty, "admin"));
        saveSeriesResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var series = await saveSeriesResp.Content.ReadFromJsonAsync<PricingSeriesCatalogLegacyDto>(JsonOptions);
        series!.SeriesName.Should().Be("SERIE_INT");

        var saveCatalogTypeResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/legacy/pricing-type-catalog?companyId=1",
            new SavePricingCatalogTypeLegacyRequest(0, CompanyOne, "Embalaje", true, false, [new(0, "Tarima"), new(0, "Granel")], "admin"));
        saveCatalogTypeResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var catalogType = await saveCatalogTypeResp.Content.ReadFromJsonAsync<PricingCatalogTypeLegacyDto>(JsonOptions);

        var answers = await _client.GetFromJsonAsync<List<PricingCatalogTypeAnswerLegacyDto>>(
            $"/api/v1/commercial-agreements-pricing/legacy/pricing-type-catalog/{catalogType!.Id}/answers?companyId=1", JsonOptions);
        answers!.Should().HaveCount(2);
    }
}
