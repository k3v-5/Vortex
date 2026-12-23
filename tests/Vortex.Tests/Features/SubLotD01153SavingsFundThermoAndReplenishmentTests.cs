using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01153SavingsFundThermoAndReplenishmentTests
{
    private static VortexDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"VortexD01153FleetFuel_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static FleetMasterService CreateFleetService(VortexDbContext db, int companyId = 1)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        return new FleetMasterService(
            db, policyMock.Object, tenantMock.Object, NullLogger<FleetMasterService>.Instance,
            new Vortex.Application.Features.FleetMaster.Validators.CreateUnitValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.UpdateUnitValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.CreateCompanyValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.UpdateCompanyValidator());
    }

    private static FuelDieselService CreateFuelService(VortexDbContext db, int companyId = 1)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        return new FuelDieselService(db, tenantMock.Object, policyMock.Object);
    }

    [Fact]
    public async Task L802_SavingsFundAmortization_ShouldEnforceMaxCapAndExactInstallmentBalanceToZero()
    {
        using var db = CreateDb();
        var svc = CreateFleetService(db);

        var overLimit = await svc.PreviewSavingsFundScheduleLegacyAsync(new CalculateSavingsFundAmortizationLegacyRequest(
            1, "EMP-100", "JUAN PEREZ", "SEMANAL", 5000m, 6500m, 10m, 4, DateTime.UtcNow, "admin"));
        overLimit.IsFailure.Should().BeTrue();

        var created = await svc.CreateSavingsFundScheduleLegacyAsync(new CalculateSavingsFundAmortizationLegacyRequest(
            1, "EMP-100", "JUAN PEREZ", "SEMANAL", 5000m, 4000m, 10m, 4, new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc), "admin"));

        created.IsSuccess.Should().BeTrue();
        created.Value!.CapitalPerInstallment.Should().Be(1000m);
        created.Value.TotalInterestAmount.Should().Be(400m);
        created.Value.TotalPayableAmount.Should().Be(4400m);
        created.Value.InstallmentAmount.Should().Be(1100m);
        created.Value.Installments.Should().HaveCount(4);
        created.Value.Installments[0].RemainingBalance.Should().Be(3300m);
        created.Value.Installments[3].RemainingBalance.Should().Be(0m);
    }

    [Fact]
    public async Task L804_ReeferEfficiencyDetail_ShouldAggregateOperatingHoursLitersAndPenalties()
    {
        using var db = CreateDb();
        db.ReeferFuelVouchersAndEfficiencies.Add(new ReeferFuelVoucherAndEfficiency
        {
            CompanyId = 1,
            ColdChainTripOrderId = 10,
            VoucherFolio = "VT-2026-00001",
            ReeferEquipmentCode = "TH-901",
            TrailerEconomicNumber = "RM-440",
            OperatorName = "PEDRO LUNA",
            InitialEngineHours = 100m,
            FinalEngineHours = 110m,
            TotalOperatingHours = 10m,
            LoadedLiters = 42m,
            StandardExpectedRateLitersPerHour = 3.5m,
            ExpectedConsumptionLiters = 35m,
            ActualRateLitersPerHour = 4.2m,
            DifferenceLiters = 7m,
            FuelUnitPrice = 24m,
            TotalCostAmount = 1008m,
            ExcessiveConsumptionPenaltyAmount = 168m,
            EfficiencyStatus = "EXCESO_CONSUMO",
            CreatedBy = "admin",
            CreatedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        var svc = CreateFuelService(db);
        var res = await svc.QueryReeferEfficiencyDetailReportLegacyAsync(1, reeferEquipmentCode: "TH-901");
        res.IsSuccess.Should().BeTrue();
        res.Value!.TotalVouchersCount.Should().Be(1);
        res.Value.TotalOperatingHours.Should().Be(10m);
        res.Value.TotalLoadedLiters.Should().Be(42m);
        res.Value.WeightedActualRateLitersPerHour.Should().Be(4.2m);
        res.Value.TotalPenaltyAmount.Should().Be(168m);
    }

    [Fact]
    public async Task L805_PettyCashReplenishment_ShouldExcludeEliminatedMovementsAndComputeBalance()
    {
        using var db = CreateDb();
        var svc = CreateFleetService(db);

        await svc.UpsertPettyCashReplenishmentMovementLegacyAsync(new UpsertPettyCashReplenishmentMovementLegacyRequest(
            1, "REP-805", "CAJA CENTRAL", 1, DateTime.UtcNow, 3000m, 1250m,
            "ANA GOMEZ", "COMPROBADO", "FACTURA", "F-11", "REFACCIONES SA", "Filtro", 10, 11, "admin"));
        await svc.UpsertPettyCashReplenishmentMovementLegacyAsync(new UpsertPettyCashReplenishmentMovementLegacyRequest(
            1, "REP-805", "CAJA CENTRAL", 2, DateTime.UtcNow, 3000m, 999m,
            "ANA GOMEZ", "ELIMINADO", "FACTURA", "F-12", "REFACCIONES SA", "Cancelado", null, null, "admin"));

        var summary = await svc.QueryPettyCashReplenishmentDetailLegacyAsync(1, "REP-805", excludeEliminated: true);
        summary.IsSuccess.Should().BeTrue();
        summary.Value!.RequestedAmount.Should().Be(3000m);
        summary.Value.VouchedAmount.Should().Be(1250m);
        summary.Value.RemainingBalance.Should().Be(1750m);
        summary.Value.Movements.Should().ContainSingle(m => m.MovementFolio == 1 && m.HasPdf && m.HasXml);
    }
}
