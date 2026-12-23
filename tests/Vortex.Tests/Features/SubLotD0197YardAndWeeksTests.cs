using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0197YardAndWeeksTests
{
    private static VortexDbContext CreateDb(string name)
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    [Fact]
    public async Task AbcSalidasPatio_Should_ValidateRequiredFields_TransitionEntriesToFueraDePatio_AndRevertOnDelete()
    {
        using var db = CreateDb("D0197_YardDepartures");
        var entry1 = new YardVehicleMovementRecord
        {
            CompanyId = 71,
            ParkingTerminalId = 3,
            Vin = "1FTFW1E50NFA11111",
            TruckEconomicNumber = "TR-204",
            DriverName = "Raul Vega",
            LicensePlates = "98-AA-1B",
            OperationType = "ENTRADA",
            BlockName = "B1",
            StallName = "C04",
            RowName = "F1",
            WarehouseLocation = "PATIO NORTE",
            Status = "EN_PATIO"
        };
        var entry2 = new YardVehicleMovementRecord
        {
            CompanyId = 71,
            ParkingTerminalId = 3,
            Vin = "1FTFW1E50NFA22222",
            TruckEconomicNumber = "TR-204",
            DriverName = "Raul Vega",
            LicensePlates = "98-AA-1B",
            OperationType = "ENTRADA",
            BlockName = "B1",
            StallName = "C05",
            RowName = "F1",
            WarehouseLocation = "PATIO NORTE",
            Status = "EN_PATIO"
        };
        var otherCompanyEntry = new YardVehicleMovementRecord
        {
            CompanyId = 88,
            ParkingTerminalId = 3,
            Vin = "99999999999999999",
            WarehouseLocation = "PATIO OTRO",
            Status = "EN_PATIO"
        };
        db.YardVehicleMovementRecords.AddRange(entry1, entry2, otherCompanyEntry);
        await db.SaveChangesAsync();

        var service = new YardOperationsYmsService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<YardOperationsYmsService>.Instance);

        var activeEntries = await service.ListActiveYardEntriesLegacyAsync(71, 3, null, "1FTFW", "NORTE", "Raul");
        activeEntries.IsSuccess.Should().BeTrue();
        activeEntries.Value!.Should().HaveCount(2);

        (await service.RegisterYardDepartureBatchLegacyAsync(71, new RegisterYardDepartureBatchLegacyRequest(3, "", "MADRINA", "Raul", "TR-204", "OR", "DS", DateTime.UtcNow, "", [entry1.Id]), "U"))
            .Error.Should().Be("Placa Requerido.");
        (await service.RegisterYardDepartureBatchLegacyAsync(71, new RegisterYardDepartureBatchLegacyRequest(3, "98-AA-1B", "", "Raul", "TR-204", "OR", "DS", DateTime.UtcNow, "", [entry1.Id]), "U"))
            .Error.Should().Be("Tipo de Operacion Requerido.");
        (await service.RegisterYardDepartureBatchLegacyAsync(71, new RegisterYardDepartureBatchLegacyRequest(3, "98-AA-1B", "MADRINA", "", "TR-204", "OR", "DS", DateTime.UtcNow, "", [entry1.Id]), "U"))
            .Error.Should().Be("operador requerido.");
        (await service.RegisterYardDepartureBatchLegacyAsync(71, new RegisterYardDepartureBatchLegacyRequest(3, "98-AA-1B", "MADRINA", "Raul", "", "OR", "DS", DateTime.UtcNow, "", [entry1.Id]), "U"))
            .Error.Should().Be("Camion Requerido.");
        (await service.RegisterYardDepartureBatchLegacyAsync(71, new RegisterYardDepartureBatchLegacyRequest(3, "98-AA-1B", "MADRINA", "Raul", "TR-204", "OR", "DS", null, "", [entry1.Id]), "U"))
            .Error.Should().Be("Fecha salida requerida.");
        (await service.RegisterYardDepartureBatchLegacyAsync(71, new RegisterYardDepartureBatchLegacyRequest(3, "98-AA-1B", "MADRINA", "Raul", "TR-204", "OR", "DS", DateTime.UtcNow, "", []), "U"))
            .Error.Should().Be("No hay registros seleccionados para generar la Salida");

        var registered = await service.RegisterYardDepartureBatchLegacyAsync(
            71,
            new RegisterYardDepartureBatchLegacyRequest(3, "98-aa-1b", "MADRINA", "Raul Vega", "tr-204", "Patio Norte", "Puerto Altamira", new DateTime(2026, 3, 20, 14, 0, 0, DateTimeKind.Utc), "Salida lote", [entry1.Id, entry2.Id]),
            "YARD_USR");

        registered.IsSuccess.Should().BeTrue();
        registered.Value.Message.Should().Be("Salida Generada correctamente");
        registered.Value.Data.Details.Should().HaveCount(2);

        (await service.ListActiveYardEntriesLegacyAsync(71, 3)).Value!.Should().BeEmpty();
        (await db.YardVehicleMovementRecords.AsNoTracking().SingleAsync(x => x.Id == entry1.Id)).Status.Should().Be("FUERA_DE_PATIO");

        var duplicateDeparture = await service.RegisterYardDepartureBatchLegacyAsync(
            71,
            new RegisterYardDepartureBatchLegacyRequest(3, "98-AA-1B", "MADRINA", "Raul Vega", "TR-204", "Patio", "Puerto", DateTime.UtcNow, "", [entry1.Id]),
            "YARD_USR");
        duplicateDeparture.IsSuccess.Should().BeFalse();

        var deleted = await service.DeleteYardDepartureBatchLegacyAsync(71, registered.Value.Data.Id, "YARD_DEL");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Registro eliminado.");

        (await service.ListActiveYardEntriesLegacyAsync(71, 3)).Value!.Should().HaveCount(2);
        (await db.YardVehicleMovementRecords.AsNoTracking().SingleAsync(x => x.Id == entry1.Id)).Status.Should().Be("EN_PATIO");
    }

    [Fact]
    public async Task AbcSeguimientoMovimientosPatio_Should_TrackMovement_EnforceUniqueActiveOrder_Expenses_Coords_AndCascadeDelete()
    {
        using var db = CreateDb("D0197_YardTracking");
        var origin = new YardOriginDestinationLegacyRecord { CompanyId = 71, Name = "Terminal Veracruz", IsOrigin = true, Latitude = 19.1738m, Longitude = -96.1342m, Status = "ACTIVO" };
        var dest = new YardOriginDestinationLegacyRecord { CompanyId = 71, Name = "Patio Fiscal Teoloyucan", IsDestination = true, Latitude = 19.7440m, Longitude = -99.1819m, Status = "ACTIVO" };
        var tripType = new ContainerLegacyCatalogEntry { CompanyId = 71, CatalogType = "TRIP_TYPE", Code = "IMP", Name = "Importacion Llena", DisplayOrder = 1, IsActive = true };
        var expenseType = new YardMovementExpenseType { CompanyId = 71, YardExpenseCode = "MAN-EXT", ExpenseName = "Maniobra Grua", DefaultTariffAmount = 1200m, Status = "ACTIVO" };
        db.YardOriginDestinationLegacyRecords.AddRange(origin, dest);
        db.ContainerLegacyCatalogEntries.Add(tripType);
        db.YardMovementExpenseTypes.Add(expenseType);
        await db.SaveChangesAsync();

        var service = new TerminalYardControlService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<TerminalYardControlService>.Instance);

        var catalogs = await service.GetYardTrackingCatalogsLegacyAsync(71);
        catalogs.Value!.Locations.Should().HaveCount(2);
        catalogs.Value.TripTypes.Should().ContainSingle(t => t.Code == "IMP");
        catalogs.Value.ExpenseTypes.Should().ContainSingle(e => e.Code == "MAN-EXT");

        var coords = await service.GetLocationCoordinatesLegacyAsync(71, origin.Id, dest.Id);
        coords.Value!.OriginLatitude.Should().Be(19.1738m);
        coords.Value.DestinationLongitude.Should().Be(-99.1819m);

        var missingData = await service.SaveYardMovementTrackingLegacyAsync(
            71, new SaveYardMovementTrackingLegacyRequest(0, 0, "", "TR-01", null, origin.Id, dest.Id, "IMP", "Importacion", DateTime.UtcNow, null), "OP1");
        missingData.IsSuccess.Should().BeFalse();
        missingData.Error.Should().Be("¡Faltan datos, favor de verificar!");

        var saved = await service.SaveYardMovementTrackingLegacyAsync(
            71, new SaveYardMovementTrackingLegacyRequest(0, 0, "Jorge Ramos", "tr-501", "sp-09", origin.Id, dest.Id, "IMP", "Importacion Llena", new DateTime(2026, 4, 2, 10, 0, 0, DateTimeKind.Utc), "Prioridad"), "TRK_USR");
        saved.IsSuccess.Should().BeTrue();
        saved.Value.Message.Should().Be("¡Registro guardado correctamente!");
        saved.Value.Data.OriginName.Should().Be("Terminal Veracruz");
        saved.Value.Data.DestinationName.Should().Be("Patio Fiscal Teoloyucan");
        var movId = saved.Value.Data.Id;

        var secondSaved = await service.SaveYardMovementTrackingLegacyAsync(
            71, new SaveYardMovementTrackingLegacyRequest(0, 0, "Otro Operador", "tr-502", "sp-10", origin.Id, dest.Id, "IMP", "Importacion Llena", DateTime.UtcNow, null), "TRK_USR");
        var mov2Id = secondSaved.Value.Data.Id;

        var invalidOrder = await service.AddYardMovementOrderLegacyAsync(71, new AddYardMovementOrderLegacyRequest(movId, 0), "TRK_USR");
        invalidOrder.Error.Should().Be("¡Selecciona un pedido primero!");

        var addedOrder = await service.AddYardMovementOrderLegacyAsync(71, new AddYardMovementOrderLegacyRequest(movId, 4410, "PED-4410", "MSCU1234567"), "TRK_USR");
        addedOrder.IsSuccess.Should().BeTrue();
        addedOrder.Value.Message.Should().Be("¡Pedido guardado correctamente!");

        var dupOrder = await service.AddYardMovementOrderLegacyAsync(71, new AddYardMovementOrderLegacyRequest(mov2Id, 4410, "PED-4410", "MSCU1234567"), "TRK_USR");
        dupOrder.IsSuccess.Should().BeFalse();
        dupOrder.Error.Should().Be("¡El pedido ya esta en un movimiento de patio!");

        var addedExpense = await service.AddYardMovementExpenseLegacyAsync(71, new AddYardMovementExpenseLegacyRequest(movId, "Maniobra Grua", 1450.50m, "MXN", "SUP", "TKT-99", "Descarga patio"), "TRK_USR");
        addedExpense.IsSuccess.Should().BeTrue();
        addedExpense.Value.Message.Should().Be("¡Gasto guardado correctamente!");

        var fetched = await service.GetYardMovementTrackingByIdLegacyAsync(71, movId);
        fetched.Value!.Orders.Should().ContainSingle(o => o.OrderId == 4410);
        fetched.Value.Expenses.Should().ContainSingle(e => e.Amount == 1450.50m);

        var deleted = await service.DeleteYardMovementTrackingLegacyAsync(71, movId, "TRK_DEL");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be($"¡El registro <b>{movId}</b> fue Eliminado!.");

        var reusedOrder = await service.AddYardMovementOrderLegacyAsync(71, new AddYardMovementOrderLegacyRequest(mov2Id, 4410, "PED-4410", "MSCU1234567"), "TRK_USR");
        reusedOrder.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AbcSemanas_Should_ListTypes_ValidateOverlapPerCompanyAndType_SaveAndSoftDelete()
    {
        using var db = CreateDb("D0197_PayrollWeeks");
        db.PayrollPeriodTypeCatalogLegacyRecords.Add(new PayrollPeriodTypeCatalogLegacyRecord
        {
            CompanyId = 71,
            Nombre = "ESPECIAL OPERADORES",
            Diasperiodo = 7,
            Diaspago = 7,
            IsActive = true
        });
        await db.SaveChangesAsync();

        var service = new WorkforceAttendanceService(db, Mock.Of<ITenantPolicyProvider>());

        var weekTypes = await service.ListPayrollWeekTypesLegacyAsync(71);
        weekTypes.IsSuccess.Should().BeTrue();
        weekTypes.Value!.Should().Contain(t => t.Name == "ESPECIAL OPERADORES");
        weekTypes.Value!.Should().Contain(t => t.Name == "OPERADOR");

        var invertedDates = await service.SavePayrollWeekLegacyAsync(
            71, new SavePayrollWeekLegacyRequest(0, 1, 2026, 1, new DateTime(2026, 1, 10), new DateTime(2026, 1, 4), 2, "OPERADOR"), "NOM_USR");
        invertedDates.IsSuccess.Should().BeFalse();

        var week1 = await service.SavePayrollWeekLegacyAsync(
            71, new SavePayrollWeekLegacyRequest(0, 1, 2026, 1, new DateTime(2026, 1, 5), new DateTime(2026, 1, 11), 2, "OPERADOR", false, "Semana 1"), "NOM_USR");
        week1.IsSuccess.Should().BeTrue();
        week1.Value.Message.Should().Be("Registro guardado correctamente");

        var overlapSameType = await service.SavePayrollWeekLegacyAsync(
            71, new SavePayrollWeekLegacyRequest(0, 2, 2026, 1, new DateTime(2026, 1, 10), new DateTime(2026, 1, 16), 2, "OPERADOR", false, "Traslape"), "NOM_USR");
        overlapSameType.IsSuccess.Should().BeFalse();
        overlapSameType.Error.Should().Be("Las fechas ingresadas se traslapan con otra semana existente para el mismo tipo.");

        var sameDatesDifferentType = await service.SavePayrollWeekLegacyAsync(
            71, new SavePayrollWeekLegacyRequest(0, 1, 2026, 1, new DateTime(2026, 1, 5), new DateTime(2026, 1, 11), 3, "ADMINISTRATIVO", false, "Admin"), "NOM_USR");
        sameDatesDifferentType.IsSuccess.Should().BeTrue();

        var sameDatesDifferentCompany = await service.SavePayrollWeekLegacyAsync(
            72, new SavePayrollWeekLegacyRequest(0, 1, 2026, 1, new DateTime(2026, 1, 5), new DateTime(2026, 1, 11), 2, "OPERADOR", false, "Tenant 72"), "NOM_USR");
        sameDatesDifferentCompany.IsSuccess.Should().BeTrue();

        var selfUpdate = await service.SavePayrollWeekLegacyAsync(
            71, new SavePayrollWeekLegacyRequest(week1.Value.Data.Id, 1, 2026, 1, new DateTime(2026, 1, 5), new DateTime(2026, 1, 11), 2, "OPERADOR", true, "Cerrada"), "NOM_UPD");
        selfUpdate.IsSuccess.Should().BeTrue();
        selfUpdate.Value.Data.IsClosedForPayroll.Should().BeTrue();

        var deleted = await service.DeletePayrollWeekLegacyAsync(71, week1.Value.Data.Id, "NOM_DEL");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Registro eliminado correctamente");

        var afterDeleteReuse = await service.SavePayrollWeekLegacyAsync(
            71, new SavePayrollWeekLegacyRequest(0, 1, 2026, 1, new DateTime(2026, 1, 5), new DateTime(2026, 1, 11), 2, "OPERADOR"), "NOM_USR");
        afterDeleteReuse.IsSuccess.Should().BeTrue();
    }
}
