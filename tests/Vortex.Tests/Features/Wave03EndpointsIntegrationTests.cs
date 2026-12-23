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
using Vortex.Application.Features.FleetMaster.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Features.Payroll.Dtos;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class Wave03EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave03EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
        var gets = new[]
        {
            $"/api/v1/payroll/legacy/workers-cover-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/workers-kardex-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/retroactive-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/severance-followup-report?companyId={CompanyOne}",
            $"/api/v1/treasury/accounts/legacy/account-transfers-report?companyId={CompanyOne}",
            $"/api/v1/treasury/accounts/legacy/invoice-balances-litigation-report?companyId={CompanyOne}",
            $"/api/v1/fleet/units/legacy/traffic-master-report?companyId={CompanyOne}",
            $"/api/v1/fleet/units/legacy/units-master-report?companyId={CompanyOne}",
            $"/api/v1/fleet/units/legacy/trips-generic-report?companyId={CompanyOne}",
            $"/api/v1/fleet/units/legacy/trips-without-rate-report?companyId={CompanyOne}",
            $"/api/v1/fleet/units/legacy/vins-billing-report?companyId={CompanyOne}",
            $"/api/v1/fleet/units/legacy/business-units-summary-report?companyId={CompanyOne}",
            $"/api/v1/fleet/units/legacy/serial-number-tracking-report?companyId={CompanyOne}",
            $"/api/v1/fleet/units/legacy/owner-generated-trips-report?companyId={CompanyOne}",
            $"/api/v1/fleet/units/legacy/unit-insurances-monitor?companyId={CompanyOne}",
            $"/api/v1/corporate-governance/legacy/master-routes-browser?companyId={CompanyOne}",
            $"/api/v1/corporate-governance/legacy/client-routes-browser?companyId={CompanyOne}",
            $"/api/v1/corporate-governance/legacy/route-checkpoints-browser?companyId={CompanyOne}",
            $"/api/v1/corporate-governance/legacy/route-transit-times-browser?companyId={CompanyOne}",
            $"/api/v1/purchase-orders/legacy/requisitions-to-po-report?companyId={CompanyOne}",
            $"/api/v1/purchase-orders/legacy/parts-requisitions-report?companyId={CompanyOne}",
            $"/api/v1/purchase-orders/legacy/warehouse-req-to-po-history-report?companyId={CompanyOne}",
            $"/api/v1/warehouse-inventory/legacy/warehouse-outbound-report?companyId={CompanyOne}",
            $"/api/v1/warehouse-inventory/legacy/warehouse-outbound-master-report?companyId={CompanyOne}",
            $"/api/v1/trip-advances/legacy/viaticos-balances-summary?companyId={CompanyOne}",
            $"/api/v1/trip-advances/legacy/viaticos-vouchers-review?companyId={CompanyOne}",
            $"/api/v1/freight-orders/legacy/orders-tracking-report?companyId={CompanyOne}",
            $"/api/v1/freight-orders/legacy/trip-tracking-v2-report?companyId={CompanyOne}",
            $"/api/v1/work-orders/legacy/maintenance-incidents-tracking?companyId={CompanyOne}",
            $"/api/v1/work-orders/legacy/external-maintenance-tracking?companyId={CompanyOne}",
            $"/api/v1/yard-operations/legacy/yard-movements-tracking?companyId={CompanyOne}",
            $"/api/v1/yard-operations/legacy/transfer-movements-tracking?companyId={CompanyOne}",
            $"/api/v1/yard-operations/legacy/service-requests-tracking?companyId={CompanyOne}",
            $"/api/v1/service-desk/legacy/tickets-tracking-report?companyId={CompanyOne}",
            $"/api/v1/service-desk/legacy/it-tickets-tracking-report?companyId={CompanyOne}",
            $"/api/v1/billing-cfdi/legacy/pac-stamping-followup-report?companyId={CompanyOne}",
            $"/api/v1/tire-lifecycle/legacy/tires-traffic-light-report?companyId={CompanyOne}",
            $"/api/v1/cargo-insurance/legacy/road-accidents-browser?companyId={CompanyOne}"
        };

        foreach (var route in gets)
            (await anon.GetAsync(route)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        (await anon.PostAsJsonAsync($"/api/v1/purchase-orders/legacy/requisitions-to-po-report/generate-po?companyId={CompanyOne}", new GeneratePoFromRequisitionsWave03Request([1], 1, "Prov"))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllWave03Screens()
    {
        int empId;
        int toolId;
        int unitId;
        int orderId;
        int movId;
        int reqId;
        int whReqId;
        int poId;
        int ownerId;
        int ymId;
        int ticketId;
        int siniestroId;
        var now = DateTime.UtcNow;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            var emp = new Employee(0, CompanyOne, "EMP-INT-W3", "Mario", null, "Ruiz", "Vega", "RUVM850101AAA", "RUVM850101HDFNZL01", "OPERADOR", "mruiz@vortex.mx", "5552223344");
            var bank = new BankAccount(0, CompanyOne, "BBVA", "889900", "012180008899001122", "INT-W3");
            var unit = new Unit { CompanyId = CompanyOne, EconomicNumber = "TR-INT-W3", Vin = "VININTW3001", Plate = "PLINTW3", Brand = "Kenworth", ModelYear = 2025, UnitType = "TRACTO", Status = "ACTIVO", CreatedBy = "seed" };
            var order = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = "PED-INT-W3", CustomerId = 1, CustomerName = "Cli Int W3", Status = FreightOrderStatus.EnTransito, OrderDateUtc = now, CreatedBy = "seed" };
            var pr = new PurchaseRequisition { CompanyId = CompanyOne, Folio = "REQ-INT-W3", RequestedByEmployeeId = 1, RequestedByEmployeeName = "Ana", Department = "TALLER", EstimatedSubtotal = 1000m, EstimatedTotal = 1160m, Status = RequisitionStatus.Aprobada, CreatedBy = "seed" };
            var whReq = new WarehouseRequisition { CompanyId = CompanyOne, RequisitionFolio = "SOL-INT-W3", WarehouseId = 1, RequestedBy = "Luis", TotalEstimatedCost = 800m, RequisitionStatus = "PENDIENTE", CreatedBy = "seed" };
            var po = new PurchaseOrder(CompanyOne, "OC-INT-W3", 10, "Prov Int", 1, "Ana", 1, "ALM", "TALLER", "MXN", null, "seed");
            var owner = new OwnerPayTripDispatchOrderRecord { CompanyId = CompanyOne, OrderId = 901, UnitNumber = "PROP-INT", OrderStatus = "ACTIVO", TripStartDateUtc = now };
            var ym = new InternalYardHostlerMovementRecord { CompanyId = CompanyOne, Folio = "PAT-INT-W3", YardName = "Patio Int", TrailerOrContainerCode = "REM-INT-1", OriginSpot = "A", DestinationSpot = "B", MovementType = "ACOMODO", Status = "PENDIENTE", CreatedBy = "seed" };
            var tk = new ServiceDeskTicket { CompanyId = CompanyOne, TicketFolio = "TK-INT-W3", Title = "Int W3", TicketType = "SOPORTE", SystemModuleCategory = "TI", Status = "EN_REVISION", ReportedAtUtc = now, CreatedBy = "seed" };
            var sin = new AccidentSiniestroRecord { CompanyId = CompanyOne, SiniestroFolio = "SIN-INT-W3", InsuranceReportNumber = "REP-INT", UnitEconomicNumber = "TR-INT-W3", OperatorName = "Mario", IncidentDateUtc = now, HighwayLocationDescription = "Km 10", SiniestroType = "COLISION", SiniestroSeverity = "BAJA", CreatedBy = "seed" };

            db.Employees.Add(emp);
            db.BankAccounts.Add(bank);
            db.Units.Add(unit);
            db.CustomerFreightOrders.Add(order);
            db.PurchaseRequisitions.Add(pr);
            db.WarehouseRequisitions.Add(whReq);
            db.PurchaseOrders.Add(po);
            db.OwnerPayTripDispatchOrderRecords.Add(owner);
            db.InternalYardHostlerMovementRecords.Add(ym);
            db.ServiceDeskTickets.Add(tk);
            db.AccidentSiniestroRecords.Add(sin);
            await db.SaveChangesAsync();

            var tool = new AssignedToolLoanRecord { CompanyId = CompanyOne, WorkerId = emp.Id, WorkerName = emp.FullName, WarehouseId = 1, ToolId = 9, ToolName = "Gato", BitacoraFolio = "BIT-INT", LoanDateUtc = now, AssignedQty = 2m, PendingReturnQty = 2m, CreatedBy = "seed" };
            var mov = new BankMovement(0, CompanyOne, bank.Id, "TR-INT-W3", "TRASPASO", "TRASPASO", 5000m, "Traspaso Int", "REF-INT");
            db.AssignedToolLoanRecords.Add(tool);
            db.BankMovements.Add(mov);
            await db.SaveChangesAsync();

            empId = emp.Id; toolId = tool.Id; unitId = unit.Id; orderId = order.Id; movId = mov.Id;
            reqId = pr.Id; whReqId = whReq.Id; poId = po.Id; ownerId = owner.Id; ymId = ym.Id;
            ticketId = tk.Id; siniestroId = sin.Id;
        }

        var gets = new[]
        {
            $"/api/v1/payroll/legacy/workers-cover-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/workers-kardex-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/retroactive-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/severance-followup-report?companyId={CompanyOne}",
            $"/api/v1/treasury/accounts/legacy/account-transfers-report?companyId={CompanyOne}",
            $"/api/v1/treasury/accounts/legacy/invoice-balances-litigation-report?companyId={CompanyOne}",
            $"/api/v1/fleet/units/legacy/traffic-master-report?companyId={CompanyOne}",
            $"/api/v1/fleet/units/legacy/units-master-report?companyId={CompanyOne}",
            $"/api/v1/fleet/units/legacy/trips-generic-report?companyId={CompanyOne}",
            $"/api/v1/fleet/units/legacy/trips-without-rate-report?companyId={CompanyOne}",
            $"/api/v1/fleet/units/legacy/vins-billing-report?companyId={CompanyOne}",
            $"/api/v1/fleet/units/legacy/business-units-summary-report?companyId={CompanyOne}",
            $"/api/v1/fleet/units/legacy/serial-number-tracking-report?companyId={CompanyOne}",
            $"/api/v1/fleet/units/legacy/owner-generated-trips-report?companyId={CompanyOne}",
            $"/api/v1/fleet/units/legacy/unit-insurances-monitor?companyId={CompanyOne}",
            $"/api/v1/corporate-governance/legacy/master-routes-browser?companyId={CompanyOne}",
            $"/api/v1/corporate-governance/legacy/client-routes-browser?companyId={CompanyOne}",
            $"/api/v1/corporate-governance/legacy/route-checkpoints-browser?companyId={CompanyOne}",
            $"/api/v1/corporate-governance/legacy/route-transit-times-browser?companyId={CompanyOne}",
            $"/api/v1/purchase-orders/legacy/requisitions-to-po-report?companyId={CompanyOne}",
            $"/api/v1/purchase-orders/legacy/parts-requisitions-report?companyId={CompanyOne}",
            $"/api/v1/purchase-orders/legacy/warehouse-req-to-po-history-report?companyId={CompanyOne}",
            $"/api/v1/warehouse-inventory/legacy/warehouse-outbound-report?companyId={CompanyOne}",
            $"/api/v1/warehouse-inventory/legacy/warehouse-outbound-master-report?companyId={CompanyOne}",
            $"/api/v1/trip-advances/legacy/viaticos-balances-summary?companyId={CompanyOne}",
            $"/api/v1/trip-advances/legacy/viaticos-vouchers-review?companyId={CompanyOne}",
            $"/api/v1/freight-orders/legacy/orders-tracking-report?companyId={CompanyOne}",
            $"/api/v1/freight-orders/legacy/trip-tracking-v2-report?companyId={CompanyOne}",
            $"/api/v1/work-orders/legacy/maintenance-incidents-tracking?companyId={CompanyOne}",
            $"/api/v1/work-orders/legacy/external-maintenance-tracking?companyId={CompanyOne}",
            $"/api/v1/yard-operations/legacy/yard-movements-tracking?companyId={CompanyOne}",
            $"/api/v1/yard-operations/legacy/transfer-movements-tracking?companyId={CompanyOne}",
            $"/api/v1/yard-operations/legacy/service-requests-tracking?companyId={CompanyOne}",
            $"/api/v1/service-desk/legacy/tickets-tracking-report?companyId={CompanyOne}",
            $"/api/v1/service-desk/legacy/it-tickets-tracking-report?companyId={CompanyOne}",
            $"/api/v1/billing-cfdi/legacy/pac-stamping-followup-report?companyId={CompanyOne}",
            $"/api/v1/tire-lifecycle/legacy/tires-traffic-light-report?companyId={CompanyOne}",
            $"/api/v1/cargo-insurance/legacy/road-accidents-browser?companyId={CompanyOne}",
            $"/api/v1/cargo-insurance/legacy/road-accidents-browser/{siniestroId}?companyId={CompanyOne}"
        };

        foreach (var route in gets)
            (await _client.GetAsync(route)).StatusCode.Should().Be(HttpStatusCode.OK, $"GET {route}");

        (await _client.PostAsJsonAsync($"/api/v1/payroll/legacy/workers-cover-report/export?companyId={CompanyOne}", new ExportWorkersCoverWave03Request([empId]))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/payroll/legacy/severance-followup-report/return-tool?companyId={CompanyOne}", new ReturnSeveranceToolWave03Request(toolId, 1m))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsync($"/api/v1/treasury/accounts/legacy/account-transfers-report/{movId}/cancel?companyId={CompanyOne}", null)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/fleet/units/legacy/units-master-report/export?companyId={CompanyOne}", new ExportUnitsMasterWave03Request([unitId]))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/fleet/units/legacy/trips-without-rate-report/control-desk-status?companyId={CompanyOne}", new UpdateTripControlDeskStatusWave03Request(orderId, "PENDIENTE"))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsync($"/api/v1/fleet/units/legacy/owner-generated-trips-report/{ownerId}/cancel?companyId={CompanyOne}", null)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/purchase-orders/legacy/parts-requisitions-report/{whReqId}/decide?companyId={CompanyOne}", new DecidePartsRequisitionWave03Request("AUTHORIZE"))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/purchase-orders/legacy/requisitions-to-po-report/add-items-to-po?companyId={CompanyOne}", new AddRequisitionItemsToPoWave03Request(poId, [reqId]))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/purchase-orders/legacy/requisitions-to-po-report/generate-po?companyId={CompanyOne}", new GeneratePoFromRequisitionsWave03Request([reqId], 10, "Prov Int"))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/trip-advances/legacy/viaticos-balances-to-agreement?companyId={CompanyOne}", new ConvertViaticosToAgreementWave03Request(empId, "Mario Ruiz", 1000m, 4))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/freight-orders/legacy/trip-tracking-v2-report/{orderId}/update-logistics?companyId={CompanyOne}", new UpdateTripTrackingLogisticsWave03Request(ContainerNumber: "CONT-INT"))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/yard-operations/legacy/yard-movements-tracking/{ymId}/update-trailer?companyId={CompanyOne}", new UpdateTrackingTrailerWave03Request("REM-INT-2"))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/service-desk/legacy/tickets-tracking-report/{ticketId}/transition?companyId={CompanyOne}", new TransitionTicketWave03Request("SEND_VORTEX"))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsync($"/api/v1/service-desk/legacy/it-tickets-tracking-report/auto-close?companyId={CompanyOne}&daysThreshold=3", null)).StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
