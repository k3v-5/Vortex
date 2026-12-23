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
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01143EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01143EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/fleet/units/lease-invoice-reconciliation/1/margin"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/fuel-bitacora-reconciliation/1/links"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fuel-diesel/cxp-reconciliation/1/links"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fuel-diesel/invoice-reconciliation/1/margin"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/billing/invoices/toll-ticket-reconciliation/pending"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/iave-invoice-reconciliation/1/margin"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L740ToL745_HttpEndpoints_ShouldValidateBadInputAndPersistEndToEnd()
    {
        int leaseInvId;
        int unitId;
        int fuelLoadId1;
        int fuelLoadId2;
        int tripOrderId;
        int fuelCxPId;
        int fuelInvId;
        int tollInvId;
        int iaveInvId;
        int tollTxId;
        int iaveTxId;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var suffix = Guid.NewGuid().ToString("N")[..6];

            var unit = new Unit(0, $"U743-{suffix}", $"VIN{suffix}", $"PL{suffix}", "KENWORTH", 2025, "TRACTOCAMION", CompanyOne);
            db.Units.Add(unit);

            var order = new AssignmentOrder(CompanyOne, "OA", $"OA-{suffix}", "SENCILLO", "MTY", "QRO");
            db.AssignmentOrders.Add(order);

            var leaseInv = new VendorInvoice
            {
                CompanyId = CompanyOne, VendorId = 740, VendorRfc = "ARR010101AAA", VendorLegalName = "ARR HTTP",
                Series = "A", Folio = $"740-{suffix}", Uuid = $"U740-{suffix}", IssueDateUtc = DateTime.UtcNow,
                DueDateUtc = DateTime.UtcNow.AddDays(30), TotalAmount = 15000m, CurrentBalance = 15000m
            };
            var fuelCxP = new VendorInvoice
            {
                CompanyId = CompanyOne, VendorId = 742, VendorRfc = "GAS010101AAA", VendorLegalName = "GAS HTTP",
                Series = "G", Folio = $"742-{suffix}", Uuid = $"U742-{suffix}", IssueDateUtc = DateTime.UtcNow,
                DueDateUtc = DateTime.UtcNow.AddDays(30), TotalAmount = 4800m, CurrentBalance = 4800m
            };
            var fuelInv = new VendorInvoice
            {
                CompanyId = CompanyOne, VendorId = 743, VendorRfc = "DIE010101AAA", VendorLegalName = "DIE HTTP",
                Series = "D", Folio = $"743-{suffix}", Uuid = $"U743-{suffix}", IssueDateUtc = DateTime.UtcNow,
                DueDateUtc = DateTime.UtcNow.AddDays(30), TotalAmount = 6000m, CurrentBalance = 6000m
            };
            var tollInv = new VendorInvoice
            {
                CompanyId = CompanyOne, VendorId = 744, VendorRfc = "CAP010101AAA", VendorLegalName = "CAP HTTP",
                Series = "C", Folio = $"744-{suffix}", Uuid = $"U744-{suffix}", IssueDateUtc = DateTime.UtcNow,
                DueDateUtc = DateTime.UtcNow.AddDays(30), TotalAmount = 250m, CurrentBalance = 250m
            };
            var iaveInv = new VendorInvoice
            {
                CompanyId = CompanyOne, VendorId = 745, VendorRfc = "IAV010101AAA", VendorLegalName = "IAV HTTP",
                Series = "I", Folio = $"745-{suffix}", Uuid = $"U745-{suffix}", IssueDateUtc = DateTime.UtcNow,
                DueDateUtc = DateTime.UtcNow.AddDays(30), TotalAmount = 350m, CurrentBalance = 350m
            };
            db.VendorInvoices.AddRange(leaseInv, fuelCxP, fuelInv, tollInv, iaveInv);

            var load1 = new FuelLoadingEvent
            {
                CompanyId = CompanyOne, LoadingFolio = $"FL1-{suffix}", VehicleCode = unit.EconomicNumber,
                DriverId = 1, DriverFullName = "Operador HTTP", GasStationId = 1, GasStationName = "Estacion HTTP",
                FuelDateUtc = DateTime.UtcNow, LitersLoaded = 200m, CostPerLiter = 24m, TotalCost = 4800m,
                OdometerAtLoading = 50500m, PreviousOdometer = 50000m, KilometersTraveled = 500m
            };
            var load2 = new FuelLoadingEvent
            {
                CompanyId = CompanyOne, LoadingFolio = $"FL2-{suffix}", VehicleCode = unit.EconomicNumber,
                DriverId = 1, DriverFullName = "Operador HTTP", GasStationId = 1, GasStationName = "Estacion HTTP",
                FuelDateUtc = DateTime.UtcNow, LitersLoaded = 250m, CostPerLiter = 24m, TotalCost = 6000m,
                OdometerAtLoading = 51000m
            };
            db.FuelLoadingEvents.AddRange(load1, load2);

            var tollTx = new IaveTagTransaction
            {
                CompanyId = CompanyOne, TagNumber = $"TAG744-{suffix}", VehicleUnitNumber = unit.EconomicNumber,
                TollBoothName = "CASETA 744", LaneNumber = "L1", CrossingDateTimeUtc = DateTime.UtcNow, DebitedAmount = 250m
            };
            var iaveTx = new IaveTagTransaction
            {
                CompanyId = CompanyOne, TagNumber = $"TAG745-{suffix}", VehicleUnitNumber = unit.EconomicNumber,
                TollBoothName = "CASETA 745", LaneNumber = "L2", CrossingDateTimeUtc = DateTime.UtcNow, DebitedAmount = 350m
            };
            db.IaveTagTransactions.AddRange(tollTx, iaveTx);
            await db.SaveChangesAsync();

            order.AssignResources(unit.Id, 1);
            await db.SaveChangesAsync();

            unitId = unit.Id;
            tripOrderId = order.Id;
            leaseInvId = leaseInv.Id;
            fuelCxPId = fuelCxP.Id;
            fuelInvId = fuelInv.Id;
            tollInvId = tollInv.Id;
            iaveInvId = iaveInv.Id;
            fuelLoadId1 = load1.Id;
            fuelLoadId2 = load2.Id;
            tollTxId = tollTx.Id;
            iaveTxId = iaveTx.Id;
        }

        // FluentValidation 400 checks
        (await _client.PutAsJsonAsync("/api/v1/fuel-diesel/cxp-reconciliation/fuel-load",
            new UpdateFuelLoadLitersOrPriceLegacyRequest(CompanyOne, fuelLoadId1, 0m, null, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await _client.PostAsJsonAsync("/api/v1/billing/invoices/toll-ticket-reconciliation/action",
            new LinkOrUnlinkTollTicketsInvoiceLegacyRequest(CompanyOne, tollInvId, "INVALID", new List<int> { tollTxId }, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/iave-invoice-reconciliation/import-excel",
            new ImportIaveExcelToInvoiceLegacyRequest(CompanyOne, iaveInvId, new List<IaveExcelImportRowLegacyDto>(), "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // L740: Link lease unit + send to CxP
        (await _client.PostAsJsonAsync("/api/v1/fleet/units/lease-invoice-reconciliation/link",
            new LinkLeaseUnitToInvoiceLegacyRequest(CompanyOne, leaseInvId, unitId, 15000m, "HTTP Lease", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/fleet/units/lease-invoice-reconciliation/send-cxp",
            new SendLeaseInvoiceToCxPLegacyRequest(CompanyOne, leaseInvId, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L741: Link fuel load to bitacora + verify list
        (await _client.PostAsJsonAsync("/api/v1/fleet/units/fuel-bitacora-reconciliation/link",
            new LinkFuelLoadToTripBitacorasLegacyRequest(CompanyOne, fuelLoadId1, new List<int> { tripOrderId }, false, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/fleet/units/fuel-bitacora-reconciliation/{fuelLoadId1}/links?companyId={CompanyOne}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L742: Update liters + link fuel load to CxP
        (await _client.PutAsJsonAsync("/api/v1/fuel-diesel/cxp-reconciliation/fuel-load",
            new UpdateFuelLoadLitersOrPriceLegacyRequest(CompanyOne, fuelLoadId1, 200m, null, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/fuel-diesel/cxp-reconciliation/link",
            new LinkFuelLoadsToCxPLegacyRequest(CompanyOne, fuelCxPId, new List<int> { fuelLoadId1 }, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L743: Update commission + link load2 to invoice + send to CxP
        (await _client.PutAsJsonAsync("/api/v1/fuel-diesel/invoice-reconciliation/commission",
            new UpdateFuelInvoiceCommissionLegacyRequest(CompanyOne, fuelInvId, 0m, 0m, 0m, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/fuel-diesel/invoice-reconciliation/link",
            new LinkFuelLoadsToVendorInvoiceLegacyRequest(CompanyOne, fuelInvId, new List<int> { fuelLoadId2 }, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/fuel-diesel/invoice-reconciliation/send-cxp",
            new SendFuelInvoiceReconciliationToCxPLegacyRequest(CompanyOne, fuelInvId, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L744: Inserta toll ticket + send to CxP
        (await _client.PostAsJsonAsync("/api/v1/billing/invoices/toll-ticket-reconciliation/action",
            new LinkOrUnlinkTollTicketsInvoiceLegacyRequest(CompanyOne, tollInvId, "Inserta", new List<int> { tollTxId }, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/billing/invoices/toll-ticket-reconciliation/send-cxp",
            new SendTollInvoiceToCxPLegacyRequest(CompanyOne, tollInvId, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L745: Batch link IAVE crossing + send to CxP
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/iave-invoice-reconciliation/link-batch",
            new ReconcileIaveWithInvoiceBatchLegacyRequest(CompanyOne, iaveInvId, new List<int> { iaveTxId }, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/iave-invoice-reconciliation/send-cxp",
            new SendIaveInvoiceToCxPLegacyRequest(CompanyOne, iaveInvId, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
