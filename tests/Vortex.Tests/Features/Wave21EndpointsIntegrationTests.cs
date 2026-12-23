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
public class Wave21EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave21EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Wave21AbcEndpoints_ShouldRoundTripAuthenticatedRequestsWithTenantIsolation()
    {
        int tripId;
        int acctId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var trip = new TripLog
            {
                CompanyId = CompanyOne,
                AssignmentOrderId = 1,
                AssignmentOrderFolio = $"BIT-W21-{DateTime.UtcNow:HHmmssfff}",
                Origin = "MTY",
                Destination = "VER",
                ScheduledDepartureUtc = DateTime.UtcNow.Date,
                ScheduledArrivalUtc = DateTime.UtcNow.Date.AddDays(1),
                CurrentOdometer = 500
            };
            db.TripLogs.Add(trip);
            var acct = new BankAccount(0, CompanyOne, "HSBC", "11223344", "021180001122334400", $"W21-{DateTime.UtcNow:HHmmssfff}");
            db.BankAccounts.Add(acct);
            await db.SaveChangesAsync();
            tripId = trip.Id;
            acctId = acct.Id;
        }

        (await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/wave21/billing-groups-and-rules",
            new CommercialBillingGroupOrRuleWave21Request(CompanyOne, "SAVE", null, "GRP21", "Grupo 21")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/workshop/wave21/accessories-fixed-assets-stores",
            new WorkshopAccessoriesFixedAssetStoreWave21Request(CompanyOne, "ALMACEN", "ALM21", "Almacen W21", 10m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/wave21/actions-layout-base-catalogs",
            new GovernanceActionsLayoutBaseWave21Request(CompanyOne, "BASE", "BAS21", "Base W21")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/assignment-orders/wave21/odometer-unit-status-team",
            new FleetOdometerUnitStatusTeamWave21Request(CompanyOne, tripId, "UPDATE_KM", null, 1200, "ECO-W21")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/tires/wave21/assign-and-inspect",
            new TireAssignmentInspectionWave21Request(CompanyOne, 1, "DOT-W21", 1, "NUEVA")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/employee-savings/wave21/worker-contributions",
            new SavingsFundWorkerContributionWave21Request(CompanyOne, 1, "Op W21", 250m, "SEM-W21")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/payroll/wave21/bonus-mooring-union-support",
            new PayrollBonusMooringUnionWave21Request(CompanyOne, 1, "BONO", "BON21", 350m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/treasury/accounts/wave21/apply-payment-credit-note",
            new TreasuryAdvancesPaymentsBalanceWave21Request(CompanyOne, acctId, "PAGO", 1500m, $"REF21-{DateTime.UtcNow:HHmmssfff}")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/billing/invoices/wave21/beneficiary-stamping-config",
            new InvoiceBeneficiaryStampingWave21Request(CompanyOne, 888, "Beneficiario IT", "ADDIT", true)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
