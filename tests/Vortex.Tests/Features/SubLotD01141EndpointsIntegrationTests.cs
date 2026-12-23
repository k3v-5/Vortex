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
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01141EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01141EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
        using var anonClient = _factory.CreateClient();

        (await anonClient.GetAsync("/api/v1/workshop/complete-checklist/1?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anonClient.GetAsync("/api/v1/treasury/accounts/vendor-invoices-browser?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anonClient.GetAsync("/api/v1/treasury/accounts/deposit-collection-applications?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anonClient.GetAsync("/api/v1/treasury/accounts/legacy-bank-reconciliations/accounts?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anonClient.GetAsync("/api/v1/treasury/accounts/legacy-bank-reconciliations/statements?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anonClient.GetAsync("/api/v1/billing/invoices/monthly-toll-reconciliations?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L728ToL733_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        // L728: Plantilla posicional + validación 400 + 200 OK
        var tplResp = await _client.PostAsJsonAsync("/api/v1/workshop/checklist-designer/templates",
            new SaveDynamicChecklistTemplateLegacyRequest(0, CompanyOne, "Posicional HTTP", "Desc", "[{\"id\":\"1\",\"type\":\"checkbox\",\"text\":\"Frenos\",\"x\":10,\"y\":20,\"width\":200}]", "admin"));
        tplResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var tpl = await tplResp.Content.ReadFromJsonAsync<DynamicChecklistTemplateItemLegacyDto>(JsonOptions);

        (await _client.GetAsync($"/api/v1/workshop/complete-checklist/{tpl!.Id}?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);

        var badChecklist = await _client.PostAsJsonAsync("/api/v1/workshop/complete-checklist/generate-html",
            new CompletePositionalChecklistLegacyRequest(CompanyOne, tpl.Id, "Titulo", "", "admin"));
        badChecklist.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var goodChecklist = await _client.PostAsJsonAsync("/api/v1/workshop/complete-checklist/generate-html",
            new CompletePositionalChecklistLegacyRequest(CompanyOne, tpl.Id, "Checklist HTTP L728", "[{\"elementId\":\"1\",\"checked\":true}]", "admin"));
        goodChecklist.StatusCode.Should().Be(HttpStatusCode.OK);

        // L729 & L730: Browsers CxP proveedores y depósitos cobranza
        (await _client.GetAsync($"/api/v1/treasury/accounts/vendor-invoices-browser?companyId={CompanyOne}&onlyPending=true")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/treasury/accounts/deposit-collection-applications?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);

        // L731 & L732: Conciliación bancaria v1/v2 (seed cuenta bancaria + header + validación documento inválido -> 400 + adjunto CARATULA -> 200)
        int bankAccountId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var acct = new BankAccount
            {
                CompanyId = CompanyOne,
                BankName = "Santander",
                AccountNumber = $"099{Random.Shared.Next(1000, 9999)}",
                Clabe = "014580000000000001",
                Alias = "Santander HTTP",
                CurrentBalance = 15000m
            };
            db.BankAccounts.Add(acct);
            await db.SaveChangesAsync();
            bankAccountId = acct.Id;
        }

        (await _client.GetAsync($"/api/v1/treasury/accounts/legacy-bank-reconciliations/accounts?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);

        var hdrResp = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/legacy-bank-reconciliations",
            new UpsertLegacyBankReconciliationHeaderRequest(
                0, CompanyOne, bankAccountId, 2026, 11,
                new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 11, 30, 0, 0, 0, DateTimeKind.Utc),
                0, 15000m, "TEMPORAL", "admin"));
        hdrResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var hdr = await hdrResp.Content.ReadFromJsonAsync<LegacyBankReconciliationHeaderStateDto>(JsonOptions);

        var badDocResp = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/legacy-bank-reconciliations/dossier-documents",
            new AttachBankReconciliationDossierDocRequest(CompanyOne, hdr!.Id, "INVALIDO", "x.pdf", "SHA", 100, "admin"));
        badDocResp.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var okDocResp = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/legacy-bank-reconciliations/dossier-documents",
            new AttachBankReconciliationDossierDocRequest(CompanyOne, hdr.Id, "CARATULA", "caratula.pdf", "SHA-256", 2048, "admin"));
        okDocResp.StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.GetAsync($"/api/v1/treasury/accounts/legacy-bank-reconciliations/{hdr.Id}?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/treasury/accounts/legacy-bank-reconciliations/statements?companyId={CompanyOne}&bankReconciliationRecordId={hdr.Id}")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/treasury/accounts/legacy-bank-reconciliations/{hdr.Id}/summary?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);

        // L733: Conciliación mensual peajes CxP
        var createToll = await _client.PostAsJsonAsync("/api/v1/billing/invoices/monthly-toll-reconciliations",
            new CreateOrRecalculateMonthlyTollPayableReconciliationRequest(
                CompanyOne, "IAVE", null, "UUID-HTTP-733",
                new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 11, 30, 0, 0, 0, DateTimeKind.Utc),
                "Mensual HTTP", "admin"));
        createToll.StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.GetAsync($"/api/v1/billing/invoices/monthly-toll-reconciliations?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
