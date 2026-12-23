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
public class SubLotD01146EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01146EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/corporate-governance/email-templates"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/manual-beneficiary-email-templates"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/pdf-template-selections"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/reshipment-rules"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/business-rules"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/executive-bi/dynamic-web-controls"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L758ToL763_HttpEndpoints_ShouldValidateBadInputAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        // FluentValidation 400 checks
        var badEmail = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/email-templates",
            new SaveCompanyEmailTemplateLegacyRequest(CompanyOne, null, "CFDI", "", "Cuerpo", null, "admin"));
        badEmail.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var badManual = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/manual-beneficiary-email-templates",
            new SaveManualBeneficiaryEmailTemplateLegacyRequest(CompanyOne, null, 0, "Ben", "CFDI", "Asunto", "Msg", "a@b.test", "admin"));
        badManual.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var badWebCtrl = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/dynamic-web-controls",
            new SaveDynamicWebControlRuleLegacyRequest(CompanyOne, "Mod", "Sub", "Button", "btn1", "Visible", "boolean", "NOT_A_BOOL", true, "admin"));
        badWebCtrl.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // L758: Company Email Template
        var emailType = $"FACTURA_{suffix}";
        var emailResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/email-templates",
            new SaveCompanyEmailTemplateLegacyRequest(CompanyOne, null, emailType, "Asunto |FOLIO|", "Hola|*HTML|br*|Adjunto", "cc@vortex.test", "admin"));
        emailResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var emailDto = await emailResp.Content.ReadFromJsonAsync<CompanyEmailTemplateConfigLegacyDto>(JsonOptions);
        emailDto!.BodyHtml.Should().Be("Hola<br/>Adjunto");
        emailDto.EditorBody.Should().Be("Hola|*HTML|br*|Adjunto");

        var emailGet = await _client.GetAsync($"/api/v1/corporate-governance/email-templates/by-type?templateType={emailType}");
        emailGet.StatusCode.Should().Be(HttpStatusCode.OK);

        // L759: Manual Beneficiary Email Template (create + duplicate guard + delete)
        var manualResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/manual-beneficiary-email-templates",
            new SaveManualBeneficiaryEmailTemplateLegacyRequest(CompanyOne, null, 75901, "Cliente Prueba", emailType, "Envio", "Cuerpo|*HTML|br*|OK", "dest@vortex.test", "admin"));
        manualResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var manualDto = await manualResp.Content.ReadFromJsonAsync<ManualBeneficiaryEmailTemplateLegacyDto>(JsonOptions);
        manualDto!.BodyHtml.Should().Be("Cuerpo<br/>OK");

        var dupManual = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/manual-beneficiary-email-templates",
            new SaveManualBeneficiaryEmailTemplateLegacyRequest(CompanyOne, null, 75901, "Cliente Prueba", emailType, "Envio 2", "Cuerpo 2", "dest@vortex.test", "admin"));
        dupManual.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var delManual = await _client.DeleteAsync($"/api/v1/corporate-governance/manual-beneficiary-email-templates/{manualDto.Id}");
        delManual.StatusCode.Should().Be(HttpStatusCode.OK);

        // L760: PDF Template Selection
        var pdfResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/pdf-template-selections",
            new SaveCompanyPdfTemplateSelectionLegacyRequest(CompanyOne, "LIQUIDACION_B1", 42, $"LIQ_{suffix}", "admin"));
        pdfResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var pdfDto = await pdfResp.Content.ReadFromJsonAsync<CompanyPdfTemplateSelectionLegacyDto>(JsonOptions);
        pdfDto!.PreviewTokenKey.Should().Be("TokenLiquidacion");

        // L761: Reshipment Rules
        var reshipResp = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/reshipment-rules",
            new UpsertCompanyReshipmentRuleLegacyRequest(CompanyOne, $"REEMB_{suffix}", "Regla Reembarque", "Desc", true, "admin"));
        reshipResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var reshipDto = await reshipResp.Content.ReadFromJsonAsync<CompanyReshipmentRuleLegacyDto>(JsonOptions);

        var toggleReship = await _client.PutAsJsonAsync(
            "/api/v1/fleet/units/reshipment-rules/toggle",
            new ToggleCompanyReshipmentRuleLegacyRequest(CompanyOne, reshipDto!.Id, false, "admin"));
        toggleReship.StatusCode.Should().Be(HttpStatusCode.OK);

        // L762: Business Rules
        var ruleResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/business-rules",
            new UpsertCompanyBusinessRuleLegacyRequest(CompanyOne, $"RULE_{suffix}", "Regla Negocio", "BILLING", true, "admin"));
        ruleResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var ruleDto = await ruleResp.Content.ReadFromJsonAsync<CompanyBusinessRuleLegacyDto>(JsonOptions);

        var toggleRule = await _client.PutAsJsonAsync(
            "/api/v1/corporate-governance/business-rules/toggle",
            new ToggleCompanyBusinessRuleLegacyRequest(CompanyOne, ruleDto!.Id, false, "Ajuste operativo", "admin"));
        toggleRule.StatusCode.Should().Be(HttpStatusCode.OK);

        // L763: Dynamic Web Control Rules
        var ctrlResp = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/dynamic-web-controls",
            new SaveDynamicWebControlRuleLegacyRequest(CompanyOne, "Despacho", "Ordenes", "Button", $"btn_{suffix}", "Visible", "boolean", "true", true, "admin"));
        ctrlResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var ctrlDto = await ctrlResp.Content.ReadFromJsonAsync<DynamicWebControlRuleLegacyDto>(JsonOptions);
        ctrlDto!.ComponentValue.Should().Be("True");

        var ctrlListResp = await _client.GetAsync($"/api/v1/executive-bi/dynamic-web-controls?componentId=btn_{suffix}");
        ctrlListResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var ctrlList = await ctrlListResp.Content.ReadFromJsonAsync<List<DynamicWebControlRuleLegacyDto>>(JsonOptions);
        ctrlList.Should().ContainSingle(x => x.Id == ctrlDto.Id);
    }
}
