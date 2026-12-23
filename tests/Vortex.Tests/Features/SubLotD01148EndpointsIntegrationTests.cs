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
public class SubLotD01148EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01148EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/corporate-governance/warehouse-receipt-confirmations"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/workshop/receipt-confirmations"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/cafeteria-ticket-confirmations"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/warehouse-transfer-confirmations"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fuel-diesel/self-consumption-transfer-confirmations"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/electronic-accounting-trial-balance?periodId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L770ToL775_HttpEndpoints_ShouldValidateBadInputAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        // FluentValidation 400 checks
        var badWhBatch = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/warehouse-receipt-confirmations/confirm-batch",
            new ConfirmWarehouseItemReceiptsBatchLegacyRequest(CompanyOne, new List<int>(), 1, "TRABAJADOR", "123", "admin"));
        badWhBatch.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var badCafBatch = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/cafeteria-ticket-confirmations/confirm-batch",
            new ConfirmCafeteriaTicketsBatchLegacyRequest(CompanyOne, new List<int>(), "21/11/2026", "12:00", "admin"));
        badCafBatch.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var badBalanzaGen = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/electronic-accounting-trial-balance/generate-file",
            new GenerateElectronicAccountingTrialBalanceFileLegacyRequest(CompanyOne, 0, "INVALID", "PDF", null, "admin"));
        badBalanzaGen.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // L770: Warehouse Receipt Confirmations
        var whResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/warehouse-receipt-confirmations",
            new UpsertWarehouseItemReceiptLegacyRequest(CompanyOne, $"ART-{suffix}", "Bateria 12V", "Almacen 1", 2m, 1500m, 480m, "Solicitante 1", null, "TR-01", "admin"));
        whResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var whDto = await whResp.Content.ReadFromJsonAsync<WarehouseItemReceiptLegacyDto>(JsonOptions);

        var whConfirmResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/warehouse-receipt-confirmations/confirm-batch",
            new ConfirmWarehouseItemReceiptsBatchLegacyRequest(CompanyOne, new List<int> { whDto!.Id }, 101, "TRABAJADOR", "PASS101", "admin"));
        whConfirmResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L771: Workshop Receipt Confirmations
        var wkResp = await _client.PostAsJsonAsync(
            "/api/v1/workshop/receipt-confirmations",
            new UpsertWorkshopPartReceiptLegacyRequest(CompanyOne, 801, 401, 55, $"REF-{suffix}", "Amortiguador", "Taller 1", 4m, 950m, "admin"));
        wkResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var wkDto = await wkResp.Content.ReadFromJsonAsync<WorkshopPartReceiptLegacyDto>(JsonOptions);

        var wkConfirmResp = await _client.PostAsJsonAsync(
            "/api/v1/workshop/receipt-confirmations/confirm-batch",
            new ConfirmWorkshopPartReceiptsBatchLegacyRequest(CompanyOne, new List<int> { wkDto!.Id }, 55, "TRABAJADOR", "PIN55", "admin"));
        wkConfirmResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L772: Cafeteria Ticket Confirmations
        var cafResp = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/cafeteria-ticket-confirmations",
            new UpsertCafeteriaTicketLegacyRequest(CompanyOne, $"TCK-{suffix}", "Operador Comedor", DateTime.UtcNow, 95m, "admin"));
        cafResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var cafDto = await cafResp.Content.ReadFromJsonAsync<CafeteriaTicketLegacyDto>(JsonOptions);

        var cafConfirmResp = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/cafeteria-ticket-confirmations/confirm-batch",
            new ConfirmCafeteriaTicketsBatchLegacyRequest(CompanyOne, new List<int> { cafDto!.Id }, "21/11/2026", "13:45", "admin"));
        cafConfirmResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L773: Inter-Warehouse Transfer Confirmations
        var trResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/warehouse-transfer-confirmations",
            new UpsertInterWarehouseTransferLegacyRequest(CompanyOne, $"TRP-{suffix}", 1, 3, "Almacen Sur", "Aceite 15W40", 50m, DateTime.UtcNow, "admin"));
        trResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var trDto = await trResp.Content.ReadFromJsonAsync<InterWarehouseTransferLegacyDto>(JsonOptions);

        var trConfirmResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/warehouse-transfer-confirmations/confirm",
            new ConfirmInterWarehouseTransferLegacyRequest(CompanyOne, trDto!.Id, 50m, DateTime.UtcNow, "admin"));
        trConfirmResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L774: Self-Consumption Fuel Transfer Confirmations
        var scResp = await _client.PostAsJsonAsync(
            "/api/v1/fuel-diesel/self-consumption-transfer-confirmations",
            new UpsertSelfConsumptionFuelTransferLegacyRequest(CompanyOne, $"AUTO-{suffix}", 1, 4, "Tanque Patio 4", 2500m, DateTime.UtcNow, "admin"));
        scResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var scDto = await scResp.Content.ReadFromJsonAsync<SelfConsumptionFuelTransferLegacyDto>(JsonOptions);

        var scConfirmResp = await _client.PostAsJsonAsync(
            "/api/v1/fuel-diesel/self-consumption-transfer-confirmations/confirm",
            new ConfirmSelfConsumptionFuelTransferLegacyRequest(CompanyOne, scDto!.Id, 2500m, DateTime.UtcNow, "admin"));
        scConfirmResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L775: Electronic Accounting Trial Balance
        var periodId = 775000 + Random.Shared.Next(1, 999);
        var balLineResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/electronic-accounting-trial-balance",
            new UpsertElectronicAccountingTrialBalanceLineLegacyRequest(
                CompanyOne, periodId, 2026, 11, "VTX850101AAA", "N", $"102-{suffix}", "Bancos", "102.01", 1, 1000m, 500m, 200m, "admin"));
        balLineResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var balGenResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/electronic-accounting-trial-balance/generate-file",
            new GenerateElectronicAccountingTrialBalanceFileLegacyRequest(CompanyOne, periodId, "N", "XML", null, "admin"));
        balGenResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var balExport = await balGenResp.Content.ReadFromJsonAsync<ElectronicAccountingTrialBalanceExportLegacyDto>(JsonOptions);
        balExport!.FileName.Should().Be("VTX850101AAA202611BN.xml");
    }
}
