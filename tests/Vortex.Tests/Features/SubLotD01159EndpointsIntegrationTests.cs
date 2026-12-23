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
public class SubLotD01159EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01159EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/corporate-governance/vendor-compliance-documents?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/billing/invoices/pending-vin-billing?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/billing/invoices/pending-stamp-preinvoices?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/finiquito-stamping-report?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/weekly-cash-flow-forecast?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L836ToL841_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        (await _client.PostAsJsonAsync("/api/v1/billing/invoices/pending-vin-billing/preinvoice",
            new GeneratePreInvoiceFromPendingVinsLegacyRequest(CompanyOne, 90, [], "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var docResp = await _client.PostAsJsonAsync("/api/v1/corporate-governance/vendor-compliance-documents",
            new UpsertVendorComplianceDocumentLegacyRequest(
                0, CompanyOne, 505, $"Prov {suffix}", "PRO010203AA1", "OPINION_32D", $"32D-{suffix}",
                $"32d_{suffix}.pdf", "HASH01", DateTime.UtcNow.AddDays(-5), DateTime.UtcNow.AddDays(60), null, "admin"));
        docResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var doc = await docResp.Content.ReadFromJsonAsync<VendorComplianceDocumentLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/vendor-compliance-documents/verify",
            new VerifyVendorComplianceDocumentLegacyRequest(CompanyOne, doc!.Id, true, "OK", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/corporate-governance/vendor-compliance-documents?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync("/api/v1/billing/invoices/pending-vin-billing",
            new UpsertPendingVinBillingItemLegacyRequest(
                0, CompanyOne, 91, "HONDA", "SUR", "DIST GDL", $"BIT-{suffix}", 701, DateTime.UtcNow,
                "EL SALTO", "TOLUCA", "TOLUCA", $"REF-{suffix}", 9901, $"VIN{suffix}0001", 9500m, "MXN", 500m, "T1", "CP1")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/billing/invoices/pending-vin-billing/match-vins",
            new MatchUploadedVinsLegacyRequest(CompanyOne, 91, [$"VIN{suffix}0001"])))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/billing/invoices/pending-vin-billing?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var preResp = await _client.PostAsJsonAsync("/api/v1/billing/invoices/pending-stamp-preinvoices",
            new UpsertPendingStampPreInvoiceLegacyRequest(
                0, CompanyOne, 3, "NISSAN", "NV", $"PF-{suffix}", "NISSAN", "NME920202AA1",
                "AGS", "CDMX", "PLANTA", "DIST", DateTime.UtcNow, 12000m, 800m, true, true, "NISSAN_V3"));
        preResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var preDto = await preResp.Content.ReadFromJsonAsync<PendingStampPreInvoiceLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync("/api/v1/billing/invoices/pending-stamp-preinvoices/attach-support",
            new AttachSupportToPendingStampPreInvoiceLegacyRequest(CompanyOne, preDto!.Id, $"sop_{suffix}", "xlsx", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var finResp = await _client.PostAsJsonAsync("/api/v1/payroll/finiquito-stamping-report",
            new UpsertSettlementCfdiReportItemLegacyRequest(
                0, CompanyOne, $"FIN-{suffix}", "FN", "2026-48", $"E-{suffix}", "PEDRO GOMEZ", "GOMP850101AA1", 20, "REF1", 18000m, 2000m, "FINKOK"));
        finResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var finDto = await finResp.Content.ReadFromJsonAsync<SettlementCfdiStampReportLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync("/api/v1/payroll/finiquito-stamping-report/stamp",
            new StampSettlementCfdiLegacyRequest(CompanyOne, new List<int> { finDto!.Id }, "FINKOK", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/payroll/finiquito-stamping-report/{finDto.Id}/documents?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync("/api/v1/treasury/accounts/weekly-cash-flow-forecast",
            new UpsertWeeklyCashFlowForecastLegacyRequest(
                0, CompanyOne, DateTime.UtcNow, 2026, 48, "INGRESO", "Fletes", 85000m, 85000m, "ALTO", "CONFIRMADO", "Flujo semanal", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/treasury/accounts/weekly-cash-flow-forecast?companyId=1&weekYear=2026&weekNumber=48"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
