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
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01145EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01145EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/corporate-governance/dynamic-grid-columns"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/dispatch-document-configs"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/company-config/payment-cutoff-days"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/company-settlement-rules"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/company-payroll-config"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/workshop/maintenance-pdf-templates"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L752ToL757_HttpEndpoints_ShouldValidateBadInputAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        // FluentValidation 400 checks
        (await _client.PutAsJsonAsync("/api/v1/corporate-governance/company-config/core-identity",
            new UpdateCompanyCoreIdentityLegacyRequest(CompanyOne, "VTX", "VORTEX SA", "SHORT", null, null, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await _client.PutAsJsonAsync("/api/v1/corporate-governance/company-config/frontend-color",
            new UpdateCompanyFrontendColorLegacyRequest(CompanyOne, "HDR", "", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await _client.PostAsJsonAsync("/api/v1/payroll/company-payroll-config",
            new UpsertCompanyPayrollConfigSettingLegacyRequest(CompanyOne, "INVALID_TYPE", "K1", "N1", true, 1, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // L752: Dynamic grid column upsert + visibility toggle + label update
        var colResp = await _client.PostAsJsonAsync("/api/v1/corporate-governance/dynamic-grid-columns",
            new UpsertModuleDynamicGridColumnLegacyRequest(CompanyOne, "Liquidacion_v3.aspx", $"COL_{suffix}", "Folio HTTP", true, 1, "admin"));
        colResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var colDto = await colResp.Content.ReadFromJsonAsync<ModuleDynamicGridColumnConfigLegacyDto>(JsonOptions);
        (await _client.PutAsJsonAsync("/api/v1/corporate-governance/dynamic-grid-columns/visibility",
            new ToggleModuleDynamicGridColumnVisibilityLegacyRequest(CompanyOne, colDto!.Id, false, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L753: Dispatch document visibility upsert + toggle
        var docResp = await _client.PostAsJsonAsync("/api/v1/fleet/units/dispatch-document-configs",
            new UpsertDispatchDocumentConfigLegacyRequest(CompanyOne, $"DOC_{suffix}", "Carta Porte HTTP", true, 1, "admin"));
        docResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var docDto = await docResp.Content.ReadFromJsonAsync<DispatchDocumentVisibilityConfigLegacyDto>(JsonOptions);
        (await _client.PutAsJsonAsync("/api/v1/fleet/units/dispatch-document-configs/toggle",
            new ToggleDispatchDocumentVisibilityLegacyRequest(CompanyOne, docDto!.Id, false, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L754: Company config - cutoff day, mileage type, color & stamping
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/company-config/payment-cutoff-days",
            new AddCompanyPaymentCutoffDayLegacyRequest(CompanyOne, $"DIA_{suffix}", null, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/company-config/unit-mileage-types",
            new AddCompanyUnitMileageTypeLegacyRequest(CompanyOne, $"ECM_{suffix}", "TRACTOCAMION", "SENCILLO", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PutAsJsonAsync("/api/v1/corporate-governance/company-config/frontend-color",
            new UpdateCompanyFrontendColorLegacyRequest(CompanyOne, $"ACCENT_{suffix}", "#0F172A", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PutAsJsonAsync("/api/v1/corporate-governance/company-config/stamping-ccp",
            new UpdateCompanyStampingAndCcpLegacyRequest(CompanyOne, "PAC_VORTEX", "4.0", true, "3.1", false, true, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L755: Settlement rule upsert + toggle
        var settResp = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/company-settlement-rules",
            new UpsertCompanySettlementRuleLegacyRequest(CompanyOne, $"RULE_{suffix}", "Regla Liquidacion HTTP", "LIQUIDACION", true, "admin"));
        settResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var settDto = await settResp.Content.ReadFromJsonAsync<CompanySettlementRuleActivationLegacyDto>(JsonOptions);
        (await _client.PutAsJsonAsync("/api/v1/treasury/accounts/company-settlement-rules/toggle",
            new ToggleCompanySettlementRuleStatusLegacyRequest(CompanyOne, settDto!.Id, false, "Ajuste HTTP", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L756: Payroll config upsert + toggle
        var payResp = await _client.PostAsJsonAsync("/api/v1/payroll/company-payroll-config",
            new UpsertCompanyPayrollConfigSettingLegacyRequest(CompanyOne, "COLUMNA_REPORTE", $"PAY_{suffix}", "Columna HTTP", true, 1, "admin"));
        payResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var payDto = await payResp.Content.ReadFromJsonAsync<CompanyPayrollConfigSettingLegacyDto>(JsonOptions);
        (await _client.PutAsJsonAsync("/api/v1/payroll/company-payroll-config/toggle",
            new ToggleCompanyPayrollConfigSettingLegacyRequest(CompanyOne, payDto!.Id, false, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L757: Maintenance order PDF template assign + delete
        var tplResp = await _client.PostAsJsonAsync("/api/v1/workshop/maintenance-pdf-templates",
            new AssignMaintenanceOrderPdfTemplateLegacyRequest(CompanyOne, 757, "CORRECTIVO", Random.Shared.Next(1000, 99999), "ORDEN_MTTO", $"TPL-{suffix}", "admin"));
        tplResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var tplDto = await tplResp.Content.ReadFromJsonAsync<MaintenanceOrderPdfTemplateLinkLegacyDto>(JsonOptions);
        (await _client.DeleteAsync($"/api/v1/workshop/maintenance-pdf-templates/{tplDto!.Id}?companyId={CompanyOne}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
