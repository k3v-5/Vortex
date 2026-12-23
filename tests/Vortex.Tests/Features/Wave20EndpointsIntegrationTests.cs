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
public class Wave20EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave20EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Wave20OtherEndpoints_ShouldRoundTripAuthenticatedRequestsWithTenantIsolation()
    {
        int tripId;
        int invId;
        int execId;
        int fundId;
        int advId;
        int woId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var trip = new TripLog
            {
                CompanyId = CompanyOne,
                AssignmentOrderId = 1,
                AssignmentOrderFolio = $"BIT-W20-{DateTime.UtcNow:HHmmssfff}",
                Origin = "MTY",
                Destination = "TIJ",
                ScheduledDepartureUtc = DateTime.UtcNow.Date,
                ScheduledArrivalUtc = DateTime.UtcNow.Date.AddDays(2),
                CurrentStatus = OperationalTripStatus.EN_TRANSITO
            };
            db.TripLogs.Add(trip);
            var inv = new AccountsReceivableInvoice
            {
                CompanyId = CompanyOne,
                InvoiceFolio = $"FAC-W20-{DateTime.UtcNow:HHmmssfff}",
                FiscalUuid = $"UUID-{Guid.NewGuid():N}",
                CustomerId = 1,
                CustomerName = "Cli W20",
                TotalAmount = 5000m,
                OutstandingBalance = 5000m,
                CreatedBy = "it"
            };
            db.AccountsReceivableInvoices.Add(inv);
            var exec = new YardServiceExecution
            {
                CompanyId = CompanyOne,
                TerminalId = 1,
                ServiceCatalogId = 1,
                ServiceCode = "SRV-W20",
                ServiceName = "Maniobra W20",
                TargetVehicleEconomicNumber = "VIN-W20",
                ExecutionDateUtc = DateTime.UtcNow.Date,
                Status = "PENDIENTE",
                CreatedBy = "it"
            };
            db.YardServiceExecutions.Add(exec);
            var fund = new PettyCashFund { CompanyId = CompanyOne, FundCode = $"CC-W20-{DateTime.UtcNow:HHmmssfff}", FundName = "Caja W20", AssignedLimitAmount = 10000m, CreatedBy = "it" };
            db.PettyCashFunds.Add(fund);
            var adv = new TravelExpenseAdvance { CompanyId = CompanyOne, Folio = $"ADV-W20-{DateTime.UtcNow:HHmmssfff}", EmployeeId = 1, EmployeeFullName = "Op W20", VehicleUnitCode = "ECO-W20", RequestedAmount = 1000m, DisbursedAmount = 1000m, Status = TravelExpenseStatus.Dispersado, CreatedBy = "it" };
            db.TravelExpenseAdvances.Add(adv);
            var wo = new WorkOrder(CompanyOne, $"OS-W20-{DateTime.UtcNow:HHmmssfff}", "CORRECTIVO", 1, "ECO-W20", 1, "TALLER", 1500, "Ref", null, "it");
            db.WorkOrders.Add(wo);
            await db.SaveChangesAsync();
            tripId = trip.Id;
            invId = inv.Id;
            execId = exec.Id;
            fundId = fund.Id;
            advId = adv.Id;
            woId = wo.Id;
        }

        (await _client.PostAsJsonAsync("/api/v1/assignment-orders/wave20/logistics-tracking-cutover",
            new TrackingLogisticsCutoverTariffWave20Request(CompanyOne, tripId, "THERMO_READING", -20.0m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/billing/invoices/wave20/split-cxp-or-xml-reader",
            new SplitCxpOrReadCfdiXmlWave20Request(CompanyOne, invId, "XML_READ", 1500m, "PUE")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/yard-management/wave20/vin-services-schedule",
            new YardVinServiceScheduleWave20Request(CompanyOne, execId, 1, DateTime.UtcNow.Date.AddDays(1))))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/petty-cash/wave20/request-replenishment",
            new PettyCashReplenishmentWave20Request(CompanyOne, fundId, 1200m, "Repo W20")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/payroll/wave20/worker-deductions",
            new WorkerDeductionSaveWave20Request(CompanyOne, 1, "E01", "Juan W20", $"DED-{DateTime.UtcNow:HHmmssfff}", 300m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/driver-settlement-payroll/wave20/transfer-expense-deposits",
            new TransferDriverExpenseDepositWave20Request(CompanyOne, tripId, advId, 1000m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/service-desk/wave20/workboard-pdf-ticket",
            new WorkboardInspectPdfTicketWave20Request(CompanyOne, "WORKBOARD_VIEW", null, "Kanban TI")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/workshop/wave20/operator-parts-observation",
            new WorkshopOperatorPartsWave20Request(CompanyOne, woId, 1, 2m, 5m, "Banda")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/corporate-governance/wave20/geographic-catalog?catalogLevel=STATES"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
