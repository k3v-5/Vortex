using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01136TreasuryFuelTests
{
    private static (VortexDbContext db, TreasuryService treasuryService) CreateHarness()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"SubLotD01136TreasFuel_{Guid.NewGuid()}")
            .Options;

        var db = new VortexDbContext(options);
        var tenantCtxMock = new Mock<ITenantContext>();
        tenantCtxMock.Setup(c => c.CurrentCompanyId).Returns(1);
        tenantCtxMock.Setup(c => c.CurrentUser).Returns("test_admin");
        var tenantCtx = tenantCtxMock.Object;

        var treasuryService = new TreasuryService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tenantCtx,
            Mock.Of<IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(),
            Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
            Mock.Of<IValidator<CreatePaymentComplementRequest>>()
        );

        return (db, treasuryService);
    }

    [Fact]
    public async Task FuelDieselDispatch_ShouldCalculateCostAndSupportCancellation()
    {
        var (_, treasuryService) = CreateHarness();

        // 1. Registro exitoso de despacho
        var save = await treasuryService.SaveFuelDieselDispatchAsync(new SaveFuelDieselDispatchLegacyRequest(
            0, 1, DateTime.UtcNow, "T-101", "Roberto Gomez", "Estación Central", 1, 450.5000m, 24.2500m, 125400m, "DIESEL", "Carga inicial", "admin"));
        save.IsSuccess.Should().BeTrue();
        save.Value.TotalCost.Should().Be(Math.Round(450.5000m * 24.2500m, 4));
        save.Value.Status.Should().Be("REGISTRADO");

        // 2. Consulta de despacho
        var list = await treasuryService.GetFuelDieselDispatchesAsync(1, "T-101");
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);

        // 3. Cancelación justificada
        var cancel = await treasuryService.CancelFuelDieselDispatchAsync(new CancelFuelDieselDispatchLegacyRequest(
            save.Value.Id, 1, "Carga duplicada por error en bomba", "admin"));
        cancel.IsSuccess.Should().BeTrue();

        // 4. Verificar estatus cancelado
        var listAfter = await treasuryService.GetFuelDieselDispatchesAsync(1, "T-101", "CANCELADO");
        listAfter.IsSuccess.Should().BeTrue();
        listAfter.Value.Should().HaveCount(1);
    }

    [Fact]
    public async Task FuelDieselSettlementPending_ShouldSupportBatchLiquidationAndDelinking()
    {
        var (db, treasuryService) = CreateHarness();

        // Sembrar cargas pendientes
        db.FuelDieselSettlementPendingRecords.AddRange(
            new FuelDieselSettlementPendingRecord
            {
                CompanyId = 1,
                FuelChargeId = 1001,
                ChargeDate = DateTime.UtcNow.AddDays(-2),
                UnitCode = "T-201",
                DriverName = "Carlos Perez",
                TripFolio = "V-8801",
                VolumeLiters = 500m,
                TotalAmount = 12000m,
                SettlementStatus = "PENDIENTE",
                CreatedBy = "SYSTEM"
            },
            new FuelDieselSettlementPendingRecord
            {
                CompanyId = 1,
                FuelChargeId = 1002,
                ChargeDate = DateTime.UtcNow.AddDays(-1),
                UnitCode = "T-202",
                DriverName = "Luis Martinez",
                TripFolio = "V-8802",
                VolumeLiters = 600m,
                TotalAmount = 14400m,
                SettlementStatus = "PENDIENTE",
                CreatedBy = "SYSTEM"
            });
        await db.SaveChangesAsync();

        // 1. Liquidar lote
        var liq = await treasuryService.ExecuteFuelDieselSettlementBatchAsync(new ExecuteFuelDieselSettlementBatchLegacyRequest(
            1, new List<int> { 1001, 1002 }, 1, "LIQ-2026-001", "admin"));
        liq.IsSuccess.Should().BeTrue();
        liq.Value.Should().Be(2);

        var listLiq = await treasuryService.GetFuelDieselSettlementPendingListAsync(1, settlementStatus: "LIQUIDADO");
        listLiq.IsSuccess.Should().BeTrue();
        listLiq.Value.Should().HaveCount(2);
        listLiq.Value.Should().OnlyContain(x => x.SettlementFolio == "LIQ-2026-001");

        // 2. Desligar (quitar liquidación)
        var delink = await treasuryService.ExecuteFuelDieselSettlementBatchAsync(new ExecuteFuelDieselSettlementBatchLegacyRequest(
            1, new List<int> { 1001 }, 2, null, "admin"));
        delink.IsSuccess.Should().BeTrue();
        delink.Value.Should().Be(1);

        var listDelink = await treasuryService.GetFuelDieselSettlementPendingListAsync(1, settlementStatus: "DESLIGADO");
        listDelink.IsSuccess.Should().BeTrue();
        listDelink.Value.Should().HaveCount(1);
    }

    [Fact]
    public async Task FuelDieselMaster_ShouldCalculateEfficiencyAndSupportDeletion()
    {
        var (_, treasuryService) = CreateHarness();

        // 1. Validación: Odómetro final menor a inicial debe fallar
        var failOdo = await treasuryService.SaveFuelDieselMasterAsync(new SaveFuelDieselMasterLegacyRequest(
            0, 1, DateTime.UtcNow, 10, "T-301", 20, "Mario Soto", 30, "BIT-101", null, 1, 1, "TCK-9901",
            400m, 395m, 9600m, 250000m, 249000m, "DESCARGADO", "admin"));
        failOdo.IsSuccess.Should().BeFalse();
        failOdo.Error.Should().Contain("odómetro");

        // 2. Guardado exitoso con cálculo de rendimiento: (251200 - 250000) / 400 = 1200 / 400 = 3.0 km/lt
        var ok = await treasuryService.SaveFuelDieselMasterAsync(new SaveFuelDieselMasterLegacyRequest(
            0, 1, DateTime.UtcNow, 10, "T-301", 20, "Mario Soto", 30, "BIT-101", null, 1, 1, "TCK-9901",
            400m, 398m, 9600m, 250000m, 251200m, "DESCARGADO", "admin"));
        ok.IsSuccess.Should().BeTrue();
        ok.Value.EfficiencyKmPerLiter.Should().Be(3.0000m);

        // 3. Consulta
        var list = await treasuryService.GetFuelDieselMasterListAsync(1, "T-301");
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);

        // 4. Eliminación
        var del = await treasuryService.DeleteFuelDieselMasterAsync(new DeleteFuelDieselMasterLegacyRequest(
            ok.Value.Id, 1, "Duplicado por descarga manual", "admin"));
        del.IsSuccess.Should().BeTrue();

        var listAfter = await treasuryService.GetFuelDieselMasterListAsync(1, "T-301");
        listAfter.IsSuccess.Should().BeTrue();
        listAfter.Value.Should().BeEmpty();
    }
}
