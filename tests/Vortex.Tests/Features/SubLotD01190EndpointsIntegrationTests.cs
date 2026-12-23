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
public class SubLotD01190EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01190EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync($"/api/v1/trip-logistics/legacy/fuel-loads?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/accounts-payable/invoices/legacy/po-receipts/candidates?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/commercial-agreements-pricing/imported-invoice-clients?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/accounts-payable/invoices/legacy/carrier-trips?carrierId=1&companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/extraordinary-expenses-audit/legacy/reason-mappings/1?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/trip-logistics/legacy/order-links?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01190Screens()
    {
        int loadId;
        long inboundId;
        int invId;
        int tripId;
        int reasonId;
        int orderLinkId;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var fuel = new TripFuelConciliationRecord { CompanyId = CompanyOne, TripMasterLogId = 0, FuelVoucherFolio = "V-190", GasStationName = "Gasolinera 190", Liters = 50m, TotalAmount = 1200m, IsConciliated = false, Status = "PENDIENTE" };
            var inv = new VendorPayableInvoice { CompanyId = CompanyOne, BeneficiaryId = 190, VendorRfc = "PROV900101AAA", VendorName = "Prov 190", InvoiceSeries = "F", InvoiceFolio = "190-INT", Subtotal = 800m, TotalAmount = 928m, CurrentBalance = 928m, IssueDate = DateTime.UtcNow, DueDate = DateTime.UtcNow.AddDays(15), ReceptionDate = DateTime.UtcNow, CreatedBy = "seed" };
            var inbound = new WarehouseInboundReceipt { CompanyId = CompanyOne, WarehouseStoreId = 1, ReceiptFolio = "ENT-INT-190", PurchaseOrderId = 190, PurchaseOrderFolio = "OC-190", SupplierId = 190, SupplierName = "Prov 190", SubtotalAmount = 800m, TotalAmount = 928m, Status = WarehouseInboundStatus.Recibido };
            var trip = new SubcontractedTripAssignment { CompanyId = CompanyOne, ThirdPartyCarrierId = 190, TripAssignmentOrderId = 190, AssignmentFolio = "VJ-INT-190", ClientName = "Cli 190", OriginCity = "CDMX", DestinationCity = "MTY", AgreedFreightRate = 4500m, Status = "Asignado" };
            var reason = new OperationCancellationReason { CompanyId = CompanyOne, Code = "MOT-190", Name = "Maniobra 190", IsActive = true };
            var orderLink = new TripCustomerOrderLink { CompanyId = CompanyOne, TripMasterLogId = 0, CustomerOrderId = 190, CustomerName = "Cli 190", DistributorCode = "D-190", DeliveryStatus = "PROGRAMADO" };
            db.TripFuelConciliationRecords.Add(fuel);
            db.VendorPayableInvoices.Add(inv);
            db.WarehouseInboundReceipts.Add(inbound);
            db.SubcontractedTripAssignments.Add(trip);
            db.OperationCancellationReasons.Add(reason);
            db.TripCustomerOrderLinks.Add(orderLink);
            await db.SaveChangesAsync();

            loadId = fuel.Id;
            inboundId = inbound.Id;
            invId = inv.Id;
            tripId = trip.Id;
            reasonId = reason.Id;
            orderLinkId = orderLink.Id;
        }

        // L1022
        var assignLoad = await _client.PostAsJsonAsync($"/api/v1/trip-logistics/legacy/fuel-loads/assign?companyId={CompanyOne}",
            new BatchAssignFuelLoadsBitacoraLegacyRequest(CompanyOne, 501, 201, new[] { loadId }, "qa"));
        assignLoad.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1023
        var matchPo = await _client.PostAsJsonAsync($"/api/v1/accounts-payable/invoices/legacy/po-receipts/match-batch?companyId={CompanyOne}",
            new BatchMatchInboundReceiptsLegacyRequest(CompanyOne, invId, new[] { inboundId }, User: "qa"));
        matchPo.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1024
        var importedResp = await _client.GetAsync($"/api/v1/commercial-agreements-pricing/imported-invoice-clients?companyId={CompanyOne}");
        importedResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1025
        var linkTrip = await _client.PostAsJsonAsync($"/api/v1/accounts-payable/invoices/legacy/carrier-trips/link?companyId={CompanyOne}",
            new BatchLinkCarrierTripsInvoiceLegacyRequest(CompanyOne, invId, 190, new[] { tripId }, "qa"));
        linkTrip.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1026
        var assignReason = await _client.PostAsJsonAsync($"/api/v1/extraordinary-expenses-audit/legacy/reason-mappings/assign?companyId={CompanyOne}",
            new BatchAssignReasonsConceptLegacyRequest(CompanyOne, 77, "CF-77", "Maniobra", new[] { reasonId }, "qa"));
        assignReason.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1027
        var assignOrder = await _client.PostAsJsonAsync($"/api/v1/trip-logistics/legacy/order-links/assign?companyId={CompanyOne}",
            new BatchLinkCustomerOrdersTripLegacyRequest(CompanyOne, 501, 201, new[] { orderLinkId }, "qa"));
        assignOrder.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
