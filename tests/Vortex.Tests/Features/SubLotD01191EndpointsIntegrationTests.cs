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
public class SubLotD01191EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01191EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync($"/api/v1/accounts-payable/invoices/legacy/trip-authorizations?carrierId=1&companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/trip-logistics/legacy/delivery-attachments-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/car-hauler/legacy/edi-control-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/specialized-operations-payroll/legacy/amarradores-grouped-receipts?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/specialized-operations-payroll/legacy/amarradores-grouped-summary?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/trip-advances/legacy/travel-advances-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01191Screens()
    {
        int tripAssignmentId;
        int tripLogId;
        int vinMasterId;
        int receiptId;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var inv = new VendorPayableInvoice { CompanyId = CompanyOne, BeneficiaryId = 191, VendorRfc = "P191010101AAA", VendorName = "Prov 191", InvoiceSeries = "P", InvoiceFolio = "191-INT", Subtotal = 500m, TotalAmount = 580m, CurrentBalance = 580m, IssueDate = DateTime.UtcNow, DueDate = DateTime.UtcNow.AddDays(10), ReceptionDate = DateTime.UtcNow, CreatedBy = "seed" };
            var carrierTrip = new SubcontractedTripAssignment { CompanyId = CompanyOne, ThirdPartyCarrierId = 191, TripAssignmentOrderId = 191, AssignmentFolio = "VJ-191-INT", ClientName = "Cli 191", OriginCity = "AGS", DestinationCity = "GDL", AgreedFreightRate = 500m, Status = "Asignado" };
            var log = new TripMasterLog { CompanyId = CompanyOne, Folio = "BIT-191-INT", AssignmentOrderId = 191, UnitId = 1, UnitEconomicNumber = "TR-191", PrimaryOperatorId = 1, PrimaryOperatorName = "OP 191", ScheduledDepartureUtc = DateTime.UtcNow, ScheduledArrivalUtc = DateTime.UtcNow.AddHours(5) };
            var vin = new VehicleVinMaster { CompanyId = CompanyOne, Vin = "KMH191INT00000191", OemManufacturer = "HYUNDAI", CurrentStatus = "EnTransito" };
            var period = new CargoLashingPayrollPeriod { CompanyId = CompanyOne, PeriodFolio = "AM-191-INT", PeriodName = "S1", PeriodNumber = 1, FiscalYear = 2026 };
            db.VendorPayableInvoices.Add(inv);
            db.SubcontractedTripAssignments.Add(carrierTrip);
            db.TripMasterLogs.Add(log);
            db.VehicleVinMasters.Add(vin);
            db.CargoLashingPayrollPeriods.Add(period);
            await db.SaveChangesAsync();

            var receipt = new CargoLashingPayrollReceipt { CompanyId = CompanyOne, PeriodId = period.Id, WorkerId = 191, WorkerName = "AM INT", EmployeeNumber = "AM-191", ReceiptDate = DateTime.UtcNow.Date, GrossPerceptions = 900m, TotalDeductions = 50m, NetPayment = 850m, Status = "GENERATED" };
            db.VendorPayableTripAssociations.Add(new VendorPayableTripAssociation { CompanyId = CompanyOne, VendorPayableInvoiceId = inv.Id, TripId = carrierTrip.Id, TripFolio = carrierTrip.AssignmentFolio, AllocatedAmount = 500m, CreatedBy = "seed" });
            db.CargoLashingPayrollReceipts.Add(receipt);
            db.TripCashAdvanceDisbursements.Add(new TripCashAdvanceDisbursement { CompanyId = CompanyOne, AdvanceNumber = "ANT-191-INT", AssignmentOrderId = 191, TripReference = "BIT-191-INT", OperatorId = 1, OperatorName = "OP 191", ConceptId = 0, Amount = 450m, RecipientAccount = string.Empty, CreatedAtUtc = DateTime.UtcNow });
            await db.SaveChangesAsync();

            tripAssignmentId = carrierTrip.Id;
            tripLogId = log.Id;
            vinMasterId = vin.Id;
            receiptId = receipt.Id;
        }

        // L1028
        var authTrips = await _client.PostAsJsonAsync($"/api/v1/accounts-payable/invoices/legacy/trip-authorizations/authorize?companyId={CompanyOne}",
            new BatchTripIdsLegacyRequest(CompanyOne, new[] { tripAssignmentId }, "qa"));
        authTrips.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1029
        var libResp = await _client.PostAsJsonAsync($"/api/v1/trip-logistics/legacy/delivery-attachments-report/batch-liberate?companyId={CompanyOne}",
            new BatchLiberateTripsLegacyRequest(CompanyOne, new[] { tripLogId }, "qa"));
        libResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1030
        var ediResp = await _client.PostAsJsonAsync($"/api/v1/car-hauler/legacy/edi-control-report/mark-reported?companyId={CompanyOne}",
            new BatchMarkHyundaiEdiReportedLegacyRequest(CompanyOne, new[] { vinMasterId }, "qa"));
        ediResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1031 & L1032
        var stampResp = await _client.PostAsJsonAsync($"/api/v1/specialized-operations-payroll/legacy/amarradores-grouped-receipts/stamp?companyId={CompanyOne}",
            new BatchCargoLashingReceiptIdsLegacyRequest(CompanyOne, new[] { receiptId }, "qa"));
        stampResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/specialized-operations-payroll/legacy/amarradores-grouped-summary?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);

        // L1033
        var advReport = await _client.GetFromJsonAsync<TravelExpenseAdvanceReportResultLegacyDto>(
            $"/api/v1/trip-advances/legacy/travel-advances-report?companyId={CompanyOne}", JsonOptions);
        advReport!.Items.Should().Contain(i => i.AdvanceNumber == "ANT-191-INT" && i.RowColorHex == "#FC9B9B");
    }
}
