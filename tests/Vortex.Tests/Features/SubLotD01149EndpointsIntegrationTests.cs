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
public class SubLotD01149EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01149EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/treasury/accounts/electronic-accounting/fiscal-periods"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/electronic-accounting/chart-accounts"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/electronic-accounting/chart-xmls"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/electronic-accounting/trial-balance-xmls"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/electronic-accounting/policies"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L776ToL781_HttpEndpoints_ShouldValidateBadInputAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        // FluentValidation 400 checks (AF without NumOrden, DE without NumTramite)
        var badAf = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/electronic-accounting/policies",
            new UpsertElectronicAccountingPolicyHeaderLegacyRequest(CompanyOne, 1, "AF", "", null, "admin"));
        badAf.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var badDe = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/electronic-accounting/policies",
            new UpsertElectronicAccountingPolicyHeaderLegacyRequest(CompanyOne, 1, "DE", null, "", "admin"));
        badDe.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // L779: Fiscal period
        var fiscalYear = 2020 + Random.Shared.Next(1, 50);
        var periodResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/electronic-accounting/fiscal-periods",
            new UpsertElectronicAccountingFiscalPeriodLegacyRequest(
                CompanyOne, fiscalYear, 10,
                new DateTime(fiscalYear, 10, 1, 0, 0, 0, DateTimeKind.Utc),
                new DateTime(fiscalYear, 10, 31, 0, 0, 0, DateTimeKind.Utc),
                "VTX850101AAA", "1.3", false, "admin"));
        periodResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var periodDto = await periodResp.Content.ReadFromJsonAsync<ElectronicAccountingFiscalPeriodLegacyDto>(JsonOptions);

        // L777 & L778: Chart account + CT XML
        var acctResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/electronic-accounting/chart-accounts",
            new UpsertElectronicAccountingChartAccountLegacyRequest(
                CompanyOne, $"102-{suffix}", "Bancos", null, "102.01", 1, "D", true, "admin"));
        acctResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var chartXmlResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/electronic-accounting/chart-xmls/generate",
            new GenerateElectronicAccountingChartXmlLegacyRequest(CompanyOne, periodDto!.Id, 1, true, "admin"));
        chartXmlResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var chartXmlDto = await chartXmlResp.Content.ReadFromJsonAsync<ElectronicAccountingChartXmlLegacyDto>(JsonOptions);
        chartXmlDto!.FileName.Should().Be($"VTX850101AAA{fiscalYear}10CT.xml");

        // L776: Trial balance line + XML
        var lineResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/electronic-accounting-trial-balance",
            new UpsertElectronicAccountingTrialBalanceLineLegacyRequest(
                CompanyOne, periodDto.Id, fiscalYear, 10, "VTX850101AAA", "N", $"102-{suffix}", "Bancos", "102.01", 1, 1000m, 500m, 200m, "admin"));
        lineResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var balXmlResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/electronic-accounting/trial-balance-xmls/generate",
            new GenerateAndSaveTrialBalanceXmlLegacyRequest(CompanyOne, periodDto.Id, "N", "XML", null, "admin"));
        balXmlResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var balXmlDto = await balXmlResp.Content.ReadFromJsonAsync<ElectronicAccountingTrialBalanceXmlLegacyDto>(JsonOptions);
        balXmlDto!.FileName.Should().Be($"VTX850101AAA{fiscalYear}10BN.xml");

        // L780 & L781: Policy header + entry + PL XML
        var polResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/electronic-accounting/policies",
            new UpsertElectronicAccountingPolicyHeaderLegacyRequest(CompanyOne, periodDto.Id, "DE", null, $"TRAM{suffix}", "admin"));
        polResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var polDto = await polResp.Content.ReadFromJsonAsync<ElectronicAccountingPolicyHeaderLegacyDto>(JsonOptions);

        var entryResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/electronic-accounting/policies/entries",
            new AddElectronicAccountingPolicyEntryLegacyRequest(
                CompanyOne, polDto!.Id, $"P-{suffix}", DateTime.UtcNow, "Poliza Ingreso", $"102-{suffix}", "Bancos", 800m, 800m, null, "admin"));
        entryResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var polXmlResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/electronic-accounting/policies/generate-xml",
            new GenerateElectronicAccountingPolicyXmlLegacyRequest(CompanyOne, polDto.Id, "admin"));
        polXmlResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var polXmlDto = await polXmlResp.Content.ReadFromJsonAsync<ElectronicAccountingPolicyHeaderLegacyDto>(JsonOptions);
        polXmlDto!.FileName.Should().Be($"VTX850101AAA{fiscalYear}10PL.xml");
    }
}
