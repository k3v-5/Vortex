using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01123LegacyParityTests
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private static VortexDbContext CreateDb(string name)
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static async Task SeedCompaniesAsync(VortexDbContext db)
    {
        db.Companies.AddRange(
            new Company(CompanyOne, "Vortex Transportes Uno SA", "Vortex Uno", "VTU010101AAA", "V1"),
            new Company(CompanyTwo, "Vortex Transportes Dos SA", "Vortex Dos", "VTD020202BBB", "V2"));
        await db.SaveChangesAsync();
    }

    private static ITenantContext CreateTenant(int companyId = CompanyOne)
    {
        var tc = new TenantContext();
        tc.SetTenant(companyId, "qa.parity");
        return tc;
    }

    private static FleetMasterService CreateFleetService(VortexDbContext db, int companyId = CompanyOne) => new(
        db,
        Mock.Of<ITenantPolicyProvider>(),
        CreateTenant(companyId),
        NullLogger<FleetMasterService>.Instance,
        Mock.Of<IValidator<CreateUnitRequest>>(),
        Mock.Of<IValidator<UpdateUnitRequest>>(),
        Mock.Of<IValidator<CreateCompanyRequest>>(),
        Mock.Of<IValidator<UpdateCompanyRequest>>());

    private static WorkshopService CreateWorkshopService(VortexDbContext db, int companyId = CompanyOne) => new(
        db,
        Mock.Of<ITenantPolicyProvider>(),
        CreateTenant(companyId),
        Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
        Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
        Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
        Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
        Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
        Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());

    private static TreasuryService CreateTreasuryService(VortexDbContext db, int companyId = CompanyOne) => new(
        db,
        Mock.Of<ITenantPolicyProvider>(),
        CreateTenant(companyId),
        Mock.Of<IPacTimbradoService>(),
        NullLogger<TreasuryService>.Instance,
        Mock.Of<IValidator<CreateBankAccountRequest>>(),
        Mock.Of<IValidator<CreateBankMovementRequest>>(),
        Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
        Mock.Of<IValidator<CreatePaymentComplementRequest>>());

    private static InvoiceService CreateInvoiceService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IPacTimbradoService>());

    [Fact]
    public async Task GeofenceAndDollyAlertsAndTireWarehouse_ShouldFilterAcknowledgeAndStripCommas()
    {
        await using var db = CreateDb(nameof(GeofenceAndDollyAlertsAndTireWarehouse_ShouldFilterAcknowledgeAndStripCommas));
        await SeedCompaniesAsync(db);

        var geofenceAlert = new TelemetryAlertEvent
        {
            CompanyId = CompanyOne,
            UnitId = 101,
            UnitEconomicNumber = "TR-101",
            AlertType = "GEOCERCA_SALIDA",
            Severity = "CRITICA",
            GeofenceName = "Patio Monterrey",
            TimestampUtc = DateTime.UtcNow,
            SpeedKmH = 88.5,
            Message = "Salida fuera de ruta"
        };
        db.TelemetryAlertEvents.Add(geofenceAlert);

        var dollyAlert = new DollyMaintenanceAlertRecord
        {
            CompanyId = CompanyOne,
            DollyId = 31,
            DollyNumber = "DL-031",
            DollyType = "H",
            FifthWheelSlackMm = 2.5m,
            AirBrakeResponseMs = 310m,
            OperationalStatus = "CRITICO"
        };
        db.DollyMaintenanceAlertRecords.Add(dollyAlert);

        db.TireWarehouseStockLegacyRecords.AddRange(
            new TireWarehouseStockLegacyRecord
            {
                CompanyId = CompanyOne,
                WarehouseId = 7,
                WarehouseName = "Almacén Central",
                SubWarehouseName = "Rack Nuevas",
                TireCode = "LL-900",
                DotSerialNumber = "DOT2026X",
                TireName = "Radial Direccional 295",
                Brand = "MICHELIN",
                SupplierName = "Llantera del Norte",
                UnitEconomicNumber = "TR-101",
                EntryDateUtc = new DateTime(2026, 9, 5, 0, 0, 0, DateTimeKind.Utc),
                TreadDepthMm = 21.5m,
                UnitCost = 8500m
            },
            new TireWarehouseStockLegacyRecord
            {
                CompanyId = CompanyTwo,
                WarehouseId = 9,
                WarehouseName = "Otro",
                TireCode = "LL-999",
                TireName = "Otra Empresa"
            });
        await db.SaveChangesAsync();

        var fleetSvc = CreateFleetService(db);
        var alerts = await fleetSvc.ListGeofenceAlertsLegacyAsync(CompanyOne, "CRITICA", null, false, "Monterrey");
        alerts.Value.Should().ContainSingle(a => a.UnitEconomicNumber == "TR-101" && a.SpeedKmH == 88.5m);

        var ack = await fleetSvc.AcknowledgeGeofenceAlertLegacyAsync(CompanyOne, geofenceAlert.Id, "monitor.qa");
        ack.IsSuccess.Should().BeTrue();
        ack.Value!.IsAcknowledged.Should().BeTrue();
        ack.Value.AcknowledgedBy.Should().Be("monitor.qa");

        var workshopSvc = CreateWorkshopService(db);
        var resolvedDolly = await workshopSvc.ResolveDollyMaintenanceAlertLegacyAsync(CompanyOne, dollyAlert.Id, "taller.qa");
        resolvedDolly.IsSuccess.Should().BeTrue();
        resolvedDolly.Value!.OperationalStatus.Should().Be("ATENDIDA");

        var warehouses = await workshopSvc.ListTireWarehousesLegacyAsync(CompanyOne);
        warehouses.Value.Should().ContainSingle(w => w.Id == 7 && w.Name == "Almacén Central");

        var stock = await workshopSvc.ListTireWarehouseStockLegacyAsync(new TireWarehouseStockFilterRequest(
            CompanyOne,
            7,
            "Rack",
            null,
            "LL-900,",
            "DOT2026X",
            "Radial",
            "MICHELIN,",
            "Norte",
            "TR-101",
            new DateTime(2026, 9, 1),
            new DateTime(2026, 9, 30)));
        stock.IsSuccess.Should().BeTrue();
        stock.Value.Should().ContainSingle(s => s.Brand == "MICHELIN" && s.UnitCost == 8500m);
    }

    [Fact]
    public async Task WorkerCardsAndReceivablesAging_ShouldEnforceUniquenessAndCalculateAgingBuckets()
    {
        await using var db = CreateDb(nameof(WorkerCardsAndReceivablesAging_ShouldEnforceUniquenessAndCalculateAgingBuckets));
        await SeedCompaniesAsync(db);

        var cutoff = new DateTime(2026, 10, 15, 0, 0, 0, DateTimeKind.Utc);
        var invCurrent = new Invoice("F-1", "A", CompanyOne, 501, "CLI1", "Cliente Uno SA", "601", "64000", "G03");
        invCurrent.IssueDateUtc = cutoff;
        invCurrent.AddItem("78101800", "Flete", "E48", "SERVICIO", 1m, 1000m, 0.16m, 0.04m);

        var invAged = new Invoice("F-2", "A", CompanyOne, 501, "CLI1", "Cliente Uno SA", "601", "64000", "G03");
        invAged.IssueDateUtc = cutoff.AddDays(-95);
        invAged.AddItem("78101800", "Flete 2", "E48", "SERVICIO", 1m, 2000m, 0.16m, 0.04m);
        db.Invoices.AddRange(invCurrent, invAged);
        await db.SaveChangesAsync();

        var treasurySvc = CreateTreasuryService(db);

        var firstAssign = await treasurySvc.AssignWorkerCardLegacyAsync(
            CompanyOne,
            new AssignWorkerCardRequest(CompanyOne, 10, "****1010", "SiVale", 200, "Pedro Ramirez", "tes.qa"),
            "tes.qa");
        firstAssign.IsSuccess.Should().BeTrue();

        var dupCard = await treasurySvc.AssignWorkerCardLegacyAsync(
            CompanyOne,
            new AssignWorkerCardRequest(CompanyOne, 10, "****1010", "SiVale", 201, "Otro Chofer", "tes.qa"),
            "tes.qa");
        dupCard.IsSuccess.Should().BeFalse();
        dupCard.ErrorCode.Should().Be("CONFLICT");
        dupCard.Error.Should().Be("La tarjeta que intenta dar de alta ya esta relacionada a un operador, NO se guardará.");

        var dupWorker = await treasurySvc.AssignWorkerCardLegacyAsync(
            CompanyOne,
            new AssignWorkerCardRequest(CompanyOne, 11, "****1111", "Edenred", 200, "Pedro Ramirez", "tes.qa"),
            "tes.qa");
        dupWorker.IsSuccess.Should().BeFalse();
        dupWorker.ErrorCode.Should().Be("CONFLICT");
        dupWorker.Error.Should().Be("El operador ya cuenta con una tarjeta relacionada, NO se guardará.");

        var removed = await treasurySvc.RemoveWorkerCardLegacyAsync(
            CompanyOne,
            new RemoveWorkerCardRequest(CompanyOne, 10, 200, "tes.qa"),
            "tes.qa");
        removed.IsSuccess.Should().BeTrue();
        removed.Value.Should().Be("Eliminado correctamente.");

        var aging = await treasurySvc.QueryReceivablesAgingLegacyAsync(CompanyOne, "Uno", "ALTO", cutoff);
        aging.IsSuccess.Should().BeTrue();
        aging.Value!.TotalCurrent.Should().Be(1120m);
        aging.Value.TotalOver90.Should().Be(2240m);
        aging.Value.GrandTotalBalance.Should().Be(3360m);
        aging.Value.Rows[0].RiskLevel.Should().Be("ALTO");
        aging.Value.Rows[0].OverdueInvoicesCount.Should().Be(1);
    }

    [Fact]
    public async Task InvoiceOrderAttachment_ShouldListAttachPreventDuplicatesAndDetachOrders()
    {
        await using var db = CreateDb(nameof(InvoiceOrderAttachment_ShouldListAttachPreventDuplicatesAndDetachOrders));
        await SeedCompaniesAsync(db);

        var inv = new Invoice("FAC-900", "A", CompanyOne, 601, "CLX010101X", "Logistica Norte SA", "601", "64000", "G03");
        var order1 = new CustomerFreightOrder
        {
            CompanyId = CompanyOne,
            Folio = "PED-101",
            BookingReference = "BK-101",
            CustomerName = "Logistica Norte SA",
            CommercialAgreementName = "CONV-NORTE",
            CustomerPurchaseOrder = "OC-101",
            IsFullTrip = true,
            AssignedDriverFullName = "Raul Castro",
            FreightRateAmount = 5000m,
            TotalAmount = 5600m,
            Status = FreightOrderStatus.EntregadoPendienteFacturar
        };
        var cancelledOrder = new CustomerFreightOrder
        {
            CompanyId = CompanyOne,
            Folio = "PED-999",
            CustomerName = "Cancelado",
            Status = FreightOrderStatus.Cancelado
        };
        db.Invoices.Add(inv);
        db.CustomerFreightOrders.AddRange(order1, cancelledOrder);
        await db.SaveChangesAsync();

        var svc = CreateInvoiceService(db);

        var clientName = await svc.GetInvoiceClientForOrderAttachLegacyAsync(CompanyOne, inv.Id);
        clientName.Value.Should().Be("Logistica Norte SA");

        var availBefore = await svc.ListAvailableOrdersForInvoiceLegacyAsync(
            new AvailableOrderForInvoiceFilterRequest(CompanyOne, inv.Id, null, null, null, "Norte", null, null, true, null, null, null));
        availBefore.Value.Should().ContainSingle(o => o.OrderId == order1.Id);

        var attached = await svc.AttachOrderToInvoiceLegacyAsync(
            CompanyOne,
            new AttachOrderToInvoiceRequest(CompanyOne, inv.Id, order1.Id, "/brwAnadirQuitarPedidoToFactura.aspx", false, "Anexo 1", "bill.qa"),
            "bill.qa");
        attached.IsSuccess.Should().BeTrue();
        attached.Value!.OrderFolio.Should().Be("PED-101");

        var dupAttach = await svc.AttachOrderToInvoiceLegacyAsync(
            CompanyOne,
            new AttachOrderToInvoiceRequest(CompanyOne, inv.Id, order1.Id, null, false, null, "bill.qa"),
            "bill.qa");
        dupAttach.ErrorCode.Should().Be("CONFLICT");

        var availAfterAttach = await svc.ListAvailableOrdersForInvoiceLegacyAsync(
            new AvailableOrderForInvoiceFilterRequest(CompanyOne, inv.Id, null, null, null, null, null, null, null, null, null, null));
        availAfterAttach.Value.Should().BeEmpty();

        var detached = await svc.DetachOrderFromInvoiceLegacyAsync(
            CompanyOne,
            new DetachOrderFromInvoiceRequest(CompanyOne, inv.Id, order1.Id, null, "bill.qa"),
            "bill.qa");
        detached.Value.Should().Be("Pedido eliminado de la factura correctamente.");
    }
}
