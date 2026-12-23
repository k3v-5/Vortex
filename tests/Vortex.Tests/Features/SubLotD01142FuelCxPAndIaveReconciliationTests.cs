using System;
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
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01142FuelCxPAndIaveReconciliationTests
{
    [Fact]
    public async Task L735_FuelPeriodCxPReconciliation_ShouldValidateToleranceAndGuardDeviationApproval()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01142Fuel_{Guid.NewGuid()}")
            .Options;

        var db = new VortexDbContext(options);
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(c => c.CurrentCompanyId).Returns(1);
        tenantCtx.Setup(c => c.CurrentUser).Returns("combustible_admin");

        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<IFuelDieselPolicy>(It.IsAny<int>()))
            .Returns(new DefaultFuelDieselPolicy());

        db.FuelLoadingEvents.Add(new FuelLoadingEvent
        {
            CompanyId = 1,
            LoadingFolio = "CARGA-100",
            VehicleCode = "T-50",
            DriverId = 10,
            DriverFullName = "Pedro Gomez",
            TripFolio = "VJ-50",
            FuelCardNumber = "FC-10",
            TicketNumber = "TK-10",
            AuthorizationCode = "AU-10",
            GasStationId = 1,
            GasStationName = "Estacion Centro",
            FuelDateUtc = new DateTime(2026, 11, 10, 10, 0, 0, DateTimeKind.Utc),
            LitersLoaded = 1000m,
            CostPerLiter = 24m,
            TotalCost = 24000m,
            OdometerAtLoading = 125000m
        });
        await db.SaveChangesAsync();

        var service = new FuelDieselService(db, tenantCtx.Object, policyProvider.Object);

        var deviant = await service.ExecuteFuelPeriodCxPReconciliationLegacyAsync(
            new ExecuteFuelPeriodCxPReconciliationRequest(
                1, "CONC-COMB-01", 88, "ESTACION CENTRO",
                new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 11, 15, 23, 59, 59, DateTimeKind.Utc),
                1, 1000m, 26500m, null, null, null, "auditor"));

        deviant.IsSuccess.Should().BeTrue();
        deviant.Value!.ReconciliationStatus.Should().Be("DIFERENCIA_DETECTADA");
        deviant.Value.AmountDiscrepancy.Should().Be(-2500m);

        var blockedPass = await service.ApproveAndPassFuelPeriodToCxPLegacyAsync(
            new ApproveFuelPeriodCxPReconciliationRequest(1, deviant.Value.Id, false, null, "auditor"));
        blockedPass.IsSuccess.Should().BeFalse();

        var forcedPass = await service.ApproveAndPassFuelPeriodToCxPLegacyAsync(
            new ApproveFuelPeriodCxPReconciliationRequest(1, deviant.Value.Id, true, "Aprobado con nota de cargo proveedor", "auditor"));
        forcedPass.IsSuccess.Should().BeTrue();
        forcedPass.Value!.ReconciliationStatus.Should().Be("PASADO_CXP");

        var exact = await service.ExecuteFuelPeriodCxPReconciliationLegacyAsync(
            new ExecuteFuelPeriodCxPReconciliationRequest(
                1, "CONC-COMB-02", 88, "ESTACION CENTRO",
                new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 11, 15, 23, 59, 59, DateTimeKind.Utc),
                1, 1000m, 24000m, null, null, "Cierre exacto", "auditor"));
        exact.IsSuccess.Should().BeTrue();
        exact.Value!.ReconciliationStatus.Should().Be("CONCILIADO_EXACTO");
    }

    [Fact]
    public async Task L736_IaveTollReconciliation_ShouldSupportManualMatchOperatorChargeEditsAutoMatchAndCancel()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01142Iave_{Guid.NewGuid()}")
            .Options;

        var db = new VortexDbContext(options);
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(c => c.CurrentCompanyId).Returns(1);
        tenantCtx.Setup(c => c.CurrentUser).Returns("peajes_admin");

        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<ICorporateGovernancePolicy>(It.IsAny<int>()))
            .Returns(new DefaultCorporateGovernancePolicy());

        var unit = new Unit(201, "T-201", "VIN201", "PLACA201", "KENWORTH", 2024, "TRACTOCAMION", 1);
        db.Units.Add(unit);

        var order = new AssignmentOrder(1, "OA", "OA-201", "SENCILLO", "QRO", "MTY");
        db.AssignmentOrders.Add(order);
        db.TollBooths.Add(new TollBooth
        {
            CompanyId = 1,
            BoothCode = "PAL",
            BoothName = "PALMILLAS",
            HighwayRoute = "MEX-QRO",
            RateAxles5 = 420m
        });
        await db.SaveChangesAsync();

        order.AssignResources(unit.Id, 15);
        order.SetSchedule(DateTime.UtcNow.AddHours(-4), DateTime.UtcNow.AddHours(4));
        await db.SaveChangesAsync();

        var tx1 = new IaveTagTransaction
        {
            CompanyId = 1,
            TagNumber = "IAVE-201",
            VehicleUnitNumber = "T-201",
            TollBoothName = "PALMILLAS",
            LaneNumber = "C01",
            CrossingDateTimeUtc = DateTime.UtcNow,
            DebitedAmount = 420m,
            AxlesDetected = 5,
            ReconciliationStatus = "Pending"
        };
        var tx2 = new IaveTagTransaction
        {
            CompanyId = 1,
            TagNumber = "IAVE-999",
            VehicleUnitNumber = "T-999",
            TollBoothName = "TEPOTZOTLAN",
            LaneNumber = "C02",
            CrossingDateTimeUtc = DateTime.UtcNow,
            DebitedAmount = 500m,
            AxlesDetected = 5,
            ReconciliationStatus = "Pending"
        };
        db.IaveTagTransactions.AddRange(tx1, tx2);
        await db.SaveChangesAsync();

        var service = new CorporateGovernanceService(db, policyProvider.Object, tenantCtx.Object, NullLogger<CorporateGovernanceService>.Instance);

        var auto = await service.AutoReconcileIaveCrossingsLegacyAsync(
            new AutoReconcileIaveCrossingsRequest(1, null, null, 5m, "admin"));
        auto.IsSuccess.Should().BeTrue();
        auto.Value!.MatchedCount.Should().Be(1);
        auto.Value.UnmatchedCount.Should().Be(1);

        var blockedCharge = await service.ChargeIaveCrossingToOperatorLegacyAsync(
            new ChargeIaveCrossingToOperatorRequest(1, tx1.Id, "Op Uno", 420m, "Cruce duplicado", "admin"));
        blockedCharge.IsSuccess.Should().BeFalse();

        var updated = await service.UpdateIaveCrossingBoothOrAmountLegacyAsync(
            new UpdateIaveCrossingBoothOrAmountRequest(1, tx2.Id, 520m, "TEPOTZOTLAN SUR", "admin"));
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.DebitedAmount.Should().Be(520m);
        updated.Value.TollBoothName.Should().Be("TEPOTZOTLAN SUR");

        var charged = await service.ChargeIaveCrossingToOperatorLegacyAsync(
            new ChargeIaveCrossingToOperatorRequest(1, tx2.Id, "Mario Lopez", 520m, "Cruce sin viaje asignado", "admin"));
        charged.IsSuccess.Should().BeTrue();
        charged.Value!.ChargedToOperator.Should().BeTrue();

        var cancelled = await service.CancelIaveCrossingReconciliationLegacyAsync(
            new CancelIaveCrossingReconciliationRequest(1, charged.Value.MatchId, "admin"));
        cancelled.IsSuccess.Should().BeTrue();
        (await db.IaveTagTransactions.FindAsync(tx2.Id))!.ReconciliationStatus.Should().Be("Pending");
    }
}
