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
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01195EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01195EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync($"/api/v1/fleet/units/legacy/cedula-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/billing-cfdi/legacy/stamped-cfdis-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/customer-payment-applications/legacy/collection-monthly-cutoff?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/customer-payment-applications/legacy/collection-weekly-cutoff?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/fleet/units/legacy/equipment-placements-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/commercial-channels/legacy/commission-agents/options?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01195Screens()
    {
        int placementId;
        int agentId;
        var nowUtc = DateTime.UtcNow;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            db.TripProfitabilities.Add(new TripProfitabilityAnalysis
            {
                CompanyId = CompanyOne,
                TripFolio = "BIT-INT-195",
                CustomerName = "Cliente Integracion 195",
                Origin = "MTY",
                Destination = "SLP",
                TractorUnitCode = "UN-195-INT",
                DriverFullName = "Operador Integracion 195",
                TotalDistanceKm = 500m,
                FreightRevenue = 15000m,
                DriverPayrollCost = 2000m,
                DieselFuelCost = 4500m,
                TollCost = 1100m,
                AdministrativeExpensesCost = 450m,
                MaintenanceProjectedCost = 500m,
                TotalOperatingCost = 8550m,
                ContributionMargin = 6450m,
                CreatedAtUtc = nowUtc
            });

            db.CfdiBillingDocuments.Add(new CfdiBillingDocument
            {
                CompanyId = CompanyOne,
                Serie = "F",
                Folio = "INT-1053",
                TipoComprobante = "I",
                UuidSat = "UUID-INT-1053",
                RfcReceptor = "CLI950101AAA",
                RazonSocialReceptor = "Cliente CFDI Integracion 195",
                RfcEmisor = "VTX010101VTX",
                RazonSocialEmisor = "Vortex Logistics",
                FechaEmision = nowUtc,
                FechaTimbrado = nowUtc,
                EstadoTimbrado = "TimbradoSAT",
                Subtotal = 2000m,
                Total = 2320m
            });

            var deposit = new CustomerBankDepositRecord
            {
                CompanyId = CompanyOne,
                Folio = "DEP-INT-195",
                BeneficiarioId = 951,
                ClienteNombre = "Cliente Cobranza Int 195",
                BancoNombre = "BBVA",
                FechaDeposito = nowUtc,
                ImporteTotal = 9000m,
                ImporteAplicado = 9000m,
                SaldoDisponible = 0m,
                Estatus = "Aplicado",
                CreatedBy = "seed"
            };
            db.CustomerBankDepositRecords.Add(deposit);
            await db.SaveChangesAsync();

            db.CustomerPaymentApplicationRecords.Add(new CustomerPaymentApplicationRecord
            {
                CompanyId = CompanyOne,
                DepositoId = deposit.Id,
                Folio = "PAG-INT-195",
                BeneficiarioId = 951,
                ClienteNombre = "Cliente Cobranza Int 195",
                FechaAplicacion = nowUtc,
                MontoTotalAplicado = 9000m,
                SaldoRestanteDeposito = 0m,
                Estatus = "Aplicado",
                CreatedBy = "seed"
            });

            var placement = new FleetEquipmentPlacement
            {
                CompanyId = CompanyOne,
                PlacementFolio = "COL-INT-195",
                CustomerId = 952,
                CustomerName = "Planta Bajio Int",
                OriginLocationName = "Leon",
                DestinationLocationName = "Monterrey",
                UnitCode = "ECO-952",
                TrailerCode = "TR-952",
                PlacementDateUtc = nowUtc,
                TargetLoadingDateUtc = nowUtc.AddHours(4),
                Status = "PROGRAMADO",
                TariffAmount = 14200m,
                CreatedBy = "seed"
            };
            db.FleetEquipmentPlacements.Add(placement);

            var agent = new ExternalCommissionAgentRecord
            {
                CompanyId = CompanyOne,
                AgentCode = "COM-INT-195",
                AgentFullName = "Agente Comisionista Int 195",
                TaxIdRfc = "AGE950101AAA",
                BankClabe = "012180009988776655",
                TotalSalesAttributedMxn = 60000m,
                CommissionAccruedMxn = 4500m,
                CommissionPaidMxn = 0m,
                BalanceOutstandingMxn = 4500m,
                CreatedBy = "seed"
            };
            db.ExternalCommissionAgentRecords.Add(agent);
            await db.SaveChangesAsync();

            placementId = placement.Id;
            agentId = agent.Id;
        }

        // L1052
        var cedulaResp = await _client.GetAsync($"/api/v1/fleet/units/legacy/cedula-report?companyId={CompanyOne}");
        cedulaResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var cedula = await cedulaResp.Content.ReadFromJsonAsync<TripCostCedulaReportResultLegacyDto>(JsonOptions);
        cedula!.TotalCostoDiesel.Should().BeGreaterOrEqualTo(4500m);

        // L1053
        var stampedResp = await _client.GetAsync($"/api/v1/billing-cfdi/legacy/stamped-cfdis-report?companyId={CompanyOne}&folio=INT-1053");
        stampedResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var stamped = await stampedResp.Content.ReadFromJsonAsync<StampedCfdisReportResultLegacyDto>(JsonOptions);
        stamped!.TotalCount.Should().Be(1);

        // L1054 & L1055
        var monthlyResp = await _client.GetAsync($"/api/v1/customer-payment-applications/legacy/collection-monthly-cutoff?companyId={CompanyOne}&clientId=951");
        monthlyResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var monthly = await monthlyResp.Content.ReadFromJsonAsync<CollectionMonthlyCutoffReportResultLegacyDto>(JsonOptions);
        monthly!.AccumulatedAppliedTotal.Should().Be(9000m);

        var weeklyResp = await _client.GetAsync($"/api/v1/customer-payment-applications/legacy/collection-weekly-cutoff?companyId={CompanyOne}&clientId=951");
        weeklyResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var weekly = await weeklyResp.Content.ReadFromJsonAsync<CollectionWeeklyCutoffReportResultLegacyDto>(JsonOptions);
        weekly!.TotalCollected.Should().Be(9000m);

        // L1056
        var dispatchResp = await _client.PostAsync($"/api/v1/fleet/units/legacy/equipment-placements/{placementId}/dispatch?companyId={CompanyOne}", null);
        dispatchResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var dispatchResult = await dispatchResp.Content.ReadFromJsonAsync<DispatchEquipmentPlacementResultLegacyDto>(JsonOptions);
        dispatchResult!.NewStatus.Should().Be("DESPACHADO");

        var placementsResp = await _client.GetAsync($"/api/v1/fleet/units/legacy/equipment-placements-report?companyId={CompanyOne}&originLocation=Leon");
        placementsResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var placements = await placementsResp.Content.ReadFromJsonAsync<EquipmentPlacementReportResultLegacyDto>(JsonOptions);
        placements!.DispatchedCount.Should().BeGreaterOrEqualTo(1);

        // L1057
        var agentReportResp = await _client.GetAsync($"/api/v1/commercial-channels/legacy/commission-agents/report?companyId={CompanyOne}&commissionAgentId={agentId}&currency=DOLA");
        agentReportResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var cxpResp = await _client.PostAsJsonAsync(
            $"/api/v1/commercial-channels/legacy/commission-agents/generate-cxp?companyId={CompanyOne}",
            new GenerateCommissionPayableLegacyRequest(
                CompanyOne,
                17.50m,
                new[] { new CommissionAgentPayableSelectionItemLegacyRequest(agentId, "DOLA", 4500m) },
                "admin"));
        cxpResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var cxp = await cxpResp.Content.ReadFromJsonAsync<GenerateCommissionPayableResultLegacyDto>(JsonOptions);
        cxp!.Currency.Should().Be("USD");
        cxp.Message.Should().StartWith("Se creó la CXP correctamente con el ID: ");
    }
}
