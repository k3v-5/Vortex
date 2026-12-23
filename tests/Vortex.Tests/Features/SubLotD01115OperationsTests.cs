using System;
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

public class SubLotD01115OperationsTests
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private static VortexDbContext CreateDb(string prefix)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(0);
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid()}")
            .Options;
        var db = new VortexDbContext(options, tenantMock.Object);
        db.Companies.AddRange(
            new Company(CompanyOne, "Empresa 1 SA de CV", "Empresa 1", "E1010101AAA", "EMP1"),
            new Company(CompanyTwo, "Empresa 2 SA de CV", "Empresa 2", "E2020202BBB", "EMP2"));
        db.SaveChanges();
        return db;
    }

    [Fact]
    public async Task L572_AbcValesDieselThermo_ShouldEnforceHoursContinuityTempGuardAndSettlement()
    {
        await using var db = CreateDb("D01115_DieselThermo");
        var order = new AssignmentOrder(CompanyOne, "OA", "OA-572", "SENCILLO", "MTY", "NLD");
        db.AssignmentOrders.Add(order);
        await db.SaveChangesAsync();

        var service = new ReeferColdChainService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            NullLogger<ReeferColdChainService>.Instance);

        var badOrderHours = await service.SaveDieselThermoHoursLegacyAsync(new SaveDieselThermoHoursLegacyRequest(
            CompanyOne, order.Id, 11, "REM-11", null, 150m, 140m, 140m, 40m, 25m, -18m, null, "disp1"));
        badOrderHours.IsSuccess.Should().BeFalse();

        var saved = await service.SaveDieselThermoHoursLegacyAsync(new SaveDieselThermoHoursLegacyRequest(
            CompanyOne, order.Id, 11, "REM-11", null, 100m, 112.50m, 100m, 50m, 24.50m, -18.5m, "Carga inicial", "disp1"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.HoursDelta.Should().Be(12.50m);
        saved.Value.LitersPerHourRate.Should().Be(4.0000m);
        saved.Value.TotalFuelAmount.Should().Be(1225.00m);

        var hotTempReject = await service.UpdateThermoTripMilestoneLegacyAsync(new UpdateThermoTripMilestoneLegacyRequest(
            CompanyOne, order.Id, 11, "CARGANDO", ActualTemperatureCelsius: 2.0m, MaxExpectedTemperatureCelsius: -10.0m, MaxStartEditHoursWindow: 12, "disp1"));
        hotTempReject.IsSuccess.Should().BeFalse();

        var unloadBeforeLoad = await service.UpdateThermoTripMilestoneLegacyAsync(new UpdateThermoTripMilestoneLegacyRequest(
            CompanyOne, order.Id, 11, "DESCARGANDO", ActualTemperatureCelsius: -18m, MaxExpectedTemperatureCelsius: -10m, MaxStartEditHoursWindow: 12, "disp1"));
        unloadBeforeLoad.IsSuccess.Should().BeFalse();

        var loaded = await service.UpdateThermoTripMilestoneLegacyAsync(new UpdateThermoTripMilestoneLegacyRequest(
            CompanyOne, order.Id, 11, "CARGANDO", -17m, -10m, 12, "disp1"));
        loaded.IsSuccess.Should().BeTrue();
        loaded.Value!.TripStatus.Should().Be("CARGANDO");

        var logEntity = await db.ReeferDieselLogs.IgnoreQueryFilters().FirstAsync(l => l.Id == loaded.Value.Id);
        logEntity.LoadingStartedAtUtc = DateTime.UtcNow.AddHours(-20);
        await db.SaveChangesAsync();

        var expiredWindow = await service.UpdateThermoTripMilestoneLegacyAsync(new UpdateThermoTripMilestoneLegacyRequest(
            CompanyOne, order.Id, 11, "CARGANDO", -17m, -10m, MaxStartEditHoursWindow: 8, "disp1"));
        expiredWindow.IsSuccess.Should().BeFalse();

        var settled = await service.SettleDieselThermoLogsLegacyAsync(new SettleDieselThermoLogsLegacyRequest(
            CompanyOne, 9001, new[] { saved.Value.Id }, StandardExpectedLitersPerHour: 3.5m, FuelUnitPrice: 24.50m, "liq1"));
        settled.IsSuccess.Should().BeTrue();
        settled.Value!.ExpectedLiters.Should().Be(43.7500m);
        settled.Value.VarianceLiters.Should().Be(6.2500m);
        settled.Value.ExcessDeductionAmount.Should().Be(153.13m);

        var modifySettled = await service.SaveDieselThermoHoursLegacyAsync(new SaveDieselThermoHoursLegacyRequest(
            CompanyOne, order.Id, 11, "REM-11", null, 100m, 120m, 100m, 55m, 24.50m, -18m, null, "disp1"));
        modifySettled.IsSuccess.Should().BeFalse();

        var nextOrder = new AssignmentOrder(CompanyOne, "OA", "OA-573", "SENCILLO", "NLD", "MTY");
        db.AssignmentOrders.Add(nextOrder);
        await db.SaveChangesAsync();

        var rollbackHours = await service.SaveDieselThermoHoursLegacyAsync(new SaveDieselThermoHoursLegacyRequest(
            CompanyOne, nextOrder.Id, 11, "REM-11", null, 110m, 125m, 110m, 20m, 24.50m, -18m, null, "disp1"));
        rollbackHours.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task L575_AbcValvulasNeumaticasRemolque_ShouldEnforceDuplicatesAndCallerAuditLogging()
    {
        await using var db = CreateDb("D01115_Valvulas");
        var service = new TrailerAirBrakeAndSuspensionService(
            db,
            Array.Empty<ITrailerAirBrakeAndSuspensionPolicy>(),
            NullLogger<TrailerAirBrakeAndSuspensionService>.Instance);

        var created = await service.SavePneumaticValveLegacyAsync(new SavePneumaticValveLegacyRequest(
            0, CompanyOne, "VLV-001", "ValvulaRelay", "Bendix", "R-12-900", 120m, 4.5m, null, "OPERATIVA", null, "Instalacion inicial", "taller_juan"));
        created.IsSuccess.Should().BeTrue();
        created.Value!.ValveCode.Should().Be("VLV-001");

        var duplicate = await service.SavePneumaticValveLegacyAsync(new SavePneumaticValveLegacyRequest(
            0, CompanyOne, "vlv-001", "ModuladorABS", "Wabco", "W-999", 115m, 5m, null, null, null, null, "taller_juan"));
        duplicate.IsSuccess.Should().BeFalse();

        var crossTenant = await service.SavePneumaticValveLegacyAsync(new SavePneumaticValveLegacyRequest(
            0, CompanyTwo, "VLV-001", "ValvulaRelay", "Bendix", "R-12-900", 120m, 4.5m, null, null, null, null, "taller_c2"));
        crossTenant.IsSuccess.Should().BeTrue();

        var del = await service.DeletePneumaticValveLegacyAsync(CompanyOne, created.Value.Id, "supervisor_ana");
        del.IsSuccess.Should().BeTrue();

        var logs = await db.TrailerBrakeAuditLogs.IgnoreQueryFilters().Where(l => l.CompanyId == CompanyOne && l.EntityId == created.Value.Id).ToListAsync();
        logs.Select(l => l.Action).Should().BeEquivalentTo(new[] { "CREATE_VALVE", "DECOMMISSION_VALVE" });
        logs.Should().Contain(l => l.PerformedBy == "taller_juan");
        logs.Should().Contain(l => l.PerformedBy == "supervisor_ana");
    }

    [Fact]
    public async Task L576_AbcVentaInternaRefacciones_ShouldValidateStockSerialStagingAndCreateLoansAndDeductions()
    {
        await using var db = CreateDb("D01115_VentaInterna");
        var emp = new Employee(0, CompanyOne, "EMP-576", "Roberto", null, "Diaz", null, "DIR900101AA1", "DIR900101HDFRN01", "MECANICO", "r@vortex.mx", "5511002200");
        var wh = new WarehouseLocation { CompanyId = CompanyOne, WarehouseCode = "ALM-MTY", WarehouseName = "Almacen MTY", Status = "ACTIVE" };
        db.Employees.Add(emp);
        db.WarehouseLocations.Add(wh);
        await db.SaveChangesAsync();

        var partSerial = new WarehousePartItem
        {
            CompanyId = CompanyOne,
            WarehouseId = wh.Id,
            WarehouseCode = wh.WarehouseCode,
            PartNumber = "LLANTA-295",
            Description = "Llanta Direccional 295/80",
            CurrentStock = 10m,
            RequiresSerialNumberTracking = true
        };
        var partNormal = new WarehousePartItem
        {
            CompanyId = CompanyOne,
            WarehouseId = wh.Id,
            WarehouseCode = wh.WarehouseCode,
            PartNumber = "FILTRO-OIL",
            Description = "Filtro Aceite",
            CurrentStock = 5m,
            RequiresSerialNumberTracking = false
        };
        db.WarehousePartItems.AddRange(partSerial, partNormal);
        await db.SaveChangesAsync();

        var service = new InternalSparePartsSaleService(db);

        var pm = await service.SavePaymentMethodAsync(new SaveInternalSalePaymentMethodRequest(0, CompanyOne, "METODO_PAGO", "DESC", "Descuento Nomina", "alm1"));
        pm.IsSuccess.Should().BeTrue();

        var header = await service.SaveSaleHeaderAsync(new SaveInternalSparePartsSaleRequest(
            0, CompanyOne, DateTime.UtcNow, DateTime.UtcNow, wh.Id, emp.Id, null, "DESC", "PPD", "Uniforme/Llanta", "Venta test", "alm1"));
        header.IsSuccess.Should().BeTrue();

        var overStock = await service.AddOrUpdateItemAsync(new AddInternalSparePartsSaleItemRequest(
            0, CompanyOne, header.Value!.Id, partNormal.Id, 20m, 100m, 10m, null, "alm1"));
        overStock.IsSuccess.Should().BeFalse();

        var itemSerial = await service.AddOrUpdateItemAsync(new AddInternalSparePartsSaleItemRequest(
            0, CompanyOne, header.Value.Id, partSerial.Id, 2m, 3000m, 15m, null, "alm1"));
        itemSerial.IsSuccess.Should().BeTrue();
        itemSerial.Value!.TotalNetAmount.Should().Be(6900.00m);

        var closeNeedSerial = await service.CloseSaleAsync(new CloseInternalSparePartsSaleRequest(
            CompanyOne, header.Value.Id, "STG-576", 4, null, "alm1"));
        closeNeedSerial.IsSuccess.Should().BeTrue();
        closeNeedSerial.Value!.IsClosed.Should().BeFalse();
        closeNeedSerial.Value.RequiresSerialSelection.Should().BeTrue();
        closeNeedSerial.Value.PendingSerialPartItemIds.Should().Contain(partSerial.Id);
        (await db.WarehousePartItems.IgnoreQueryFilters().FirstAsync(p => p.Id == partSerial.Id)).CurrentStock.Should().Be(10m);

        db.WarehouseExpressSerialStagingRecords.Add(new WarehouseExpressSerialStagingRecord
        {
            CompanyId = CompanyOne,
            WarehouseId = wh.Id,
            PartItemId = partSerial.Id,
            StagingToken = "STG-576",
            RequestedQuantity = 2m,
            SerialNumbersCsv = "SN-001,SN-002",
            IsConsumed = false
        });
        await db.SaveChangesAsync();

        var closedOk = await service.CloseSaleAsync(new CloseInternalSparePartsSaleRequest(
            CompanyOne, header.Value.Id, "STG-576", 4, null, "alm1"));
        closedOk.IsSuccess.Should().BeTrue();
        closedOk.Value!.IsClosed.Should().BeTrue();
        closedOk.Value.LoanAgreementId.Should().BeGreaterThan(0);
        closedOk.Value.Sale!.Documents.Should().ContainSingle(d => d.ContentType == "application/pdf");
        (await db.WarehousePartItems.IgnoreQueryFilters().FirstAsync(p => p.Id == partSerial.Id)).CurrentStock.Should().Be(8m);

        var loan = await db.EmployeeLoans.IgnoreQueryFilters().FirstAsync(l => l.Id == closedOk.Value.LoanAgreementId);
        loan.PrincipalAmount.Should().Be(6900.00m);
        loan.InstallmentAmount.Should().Be(1725.00m);

        var delSettledLock = await service.DeleteSaleAsync(CompanyOne, header.Value.Id, "alm1");
        delSettledLock.IsSuccess.Should().BeFalse();

        var partnerHeader = await service.SaveSaleHeaderAsync(new SaveInternalSparePartsSaleRequest(
            0, CompanyOne, DateTime.UtcNow, DateTime.UtcNow, wh.Id, null, 77, "DESC", "PPD", "Permisionario", null, "alm1"));
        await service.AddOrUpdateItemAsync(new AddInternalSparePartsSaleItemRequest(
            0, CompanyOne, partnerHeader.Value!.Id, partNormal.Id, 1m, 500m, 10m, null, "alm1"));
        var partnerClose = await service.CloseSaleAsync(new CloseInternalSparePartsSaleRequest(
            CompanyOne, partnerHeader.Value.Id, null, 1, null, "alm1"));
        partnerClose.Value!.IsClosed.Should().BeTrue();
        partnerClose.Value.PartnerDeductionId.Should().BeGreaterThan(0);
    }
}
