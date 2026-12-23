using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01123EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01123EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            if (!await db.Companies.IgnoreQueryFilters().AnyAsync(c => c.Id == CompanyTwo))
            {
                db.Companies.Add(new Company(CompanyTwo, "Vortex Logistics Dos SA", "Vortex Dos", "VLD020202BBB", "VL2"));
                await db.SaveChangesAsync();
            }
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
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task AllD01123Routes_ShouldRequireAuthorization()
    {
        using var anon = _factory.CreateClient();
        (await anon.GetAsync("/api/v1/fleet/units/legacy/geofence-alerts?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/workshop/legacy/dolly-maintenance-alerts?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/workshop/legacy/tire-warehouse/warehouses?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/workshop/legacy/tire-warehouse?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/legacy/worker-cards?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/legacy/receivables-aging?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/billing/invoices/legacy/order-attachments/1/client?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/billing/invoices/legacy/order-attachments/1/available-orders?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task FleetWorkshopTreasuryAndBillingD01123Endpoints_ShouldWorkEndToEnd()
    {
        int alertId;
        int dollyId;
        int invoiceId;
        int orderId;
        int cardNumber = Math.Abs(Guid.NewGuid().GetHashCode() % 90000) + 10000;
        int workerId = cardNumber + 1;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            var alert = new TelemetryAlertEvent
            {
                CompanyId = CompanyOne,
                UnitId = 440,
                UnitEconomicNumber = "TR-440-D123",
                AlertType = "EXCESO_VELOCIDAD",
                Severity = "ALTA",
                GeofenceName = "Saltillo",
                Message = "Exceso API D123"
            };
            db.TelemetryAlertEvents.Add(alert);

            var dolly = new DollyMaintenanceAlertRecord
            {
                CompanyId = CompanyOne,
                DollyId = 88,
                DollyNumber = "DL-88-API",
                DollyType = "A",
                FifthWheelSlackMm = 1.9m,
                AirBrakeResponseMs = 240m,
                OperationalStatus = "PREVENTIVO"
            };
            db.DollyMaintenanceAlertRecords.Add(dolly);

            db.TireWarehouseStockLegacyRecords.Add(new TireWarehouseStockLegacyRecord
            {
                CompanyId = CompanyOne,
                WarehouseId = 15,
                WarehouseName = "Llantas Norte API",
                TireCode = $"LL-{cardNumber}",
                Brand = "BRIDGESTONE",
                UnitCost = 9100m
            });

            var inv = new Invoice($"FA-{cardNumber}", "A", CompanyOne, 770, "CLX770101XX1", "Cliente D123 SA", "601", "64000", "G03");
            inv.AddItem("78101800", "Flete API", "E48", "SERVICIO", 1m, 2500m, 0.16m, 0.04m);
            db.Invoices.Add(inv);

            var ord = new CustomerFreightOrder
            {
                CompanyId = CompanyOne,
                Folio = $"PD-{cardNumber}",
                CustomerName = "Cliente D123 SA",
                TotalAmount = 2800m,
                Status = FreightOrderStatus.EntregadoPendienteFacturar
            };
            db.CustomerFreightOrders.Add(ord);

            await db.SaveChangesAsync();
            alertId = alert.Id;
            dollyId = dolly.Id;
            invoiceId = inv.Id;
            orderId = ord.Id;
        }

        var ackResp = await _client.PostAsJsonAsync(
            $"/api/v1/fleet/units/legacy/geofence-alerts/{alertId}/acknowledge?companyId=1",
            new AcknowledgeGeofenceAlertRequest(CompanyOne, "api.fleet"));
        ackResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await ackResp.Content.ReadFromJsonAsync<GeofenceAlertRowDto>(JsonOptions))!.IsAcknowledged.Should().BeTrue();

        var resolveResp = await _client.PostAsJsonAsync(
            $"/api/v1/workshop/legacy/dolly-maintenance-alerts/{dollyId}/resolve?companyId=1",
            new ResolveDollyMaintenanceAlertRequest(CompanyOne, "OK", "api.wh"));
        resolveResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var tires = await _client.GetFromJsonAsync<System.Collections.Generic.List<TireWarehouseStockRowDto>>(
            $"/api/v1/workshop/legacy/tire-warehouse?companyId=1&code=LL-{cardNumber}", JsonOptions);
        tires!.Should().ContainSingle(t => t.Brand == "BRIDGESTONE");

        var assignResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/legacy/worker-cards/assign?companyId=1",
            new AssignWorkerCardRequest(CompanyOne, cardNumber, $"****{cardNumber % 10000:D4}", "SiVale", workerId, "Chofer API", "api.tes"));
        assignResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var dupResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/legacy/worker-cards/assign?companyId=1",
            new AssignWorkerCardRequest(CompanyOne, cardNumber, $"****{cardNumber % 10000:D4}", "SiVale", workerId + 5, "Otro", "api.tes"));
        dupResp.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var aging = await _client.GetFromJsonAsync<ReceivableAgingSummaryResponseDto>(
            "/api/v1/treasury/accounts/legacy/receivables-aging?companyId=1&filtro=D123", JsonOptions);
        aging!.GrandTotalBalance.Should().BeGreaterThanOrEqualTo(2800m);

        var attachResp = await _client.PostAsJsonAsync(
            "/api/v1/billing/invoices/legacy/order-attachments/attach?companyId=1",
            new AttachOrderToInvoiceRequest(CompanyOne, invoiceId, orderId, "/brwAnadirQuitarPedidoToFactura.aspx", false, "API", "api.bill"));
        attachResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var detachResp = await _client.PostAsJsonAsync(
            "/api/v1/billing/invoices/legacy/order-attachments/detach?companyId=1",
            new DetachOrderFromInvoiceRequest(CompanyOne, invoiceId, orderId, null, "api.bill"));
        detachResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
