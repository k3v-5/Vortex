using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0123ParityTests
{
    private VortexDbContext CreateDbContext(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private FuelAndDieselService CreateFuelAndDieselService(VortexDbContext db)
    {
        var sp = new ServiceCollection()
            .AddTransient<DefaultFuelAndDieselPolicy>()
            .AddTransient<StrictProfileFuelAndDieselPolicy>()
            .BuildServiceProvider();
        return new FuelAndDieselService(db, new TenantPolicyProvider(sp), NullLogger<FuelAndDieselService>.Instance);
    }

    private FuelManagementService CreateFuelManagementService(VortexDbContext db, int companyId = 1)
    {
        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<IFuelManagementPolicy>(It.IsAny<int>()))
            .Returns(new DefaultFuelManagementPolicy());
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenantCtx.Setup(t => t.CurrentUser).Returns("comb.admin");

        return new FuelManagementService(
            db,
            policyProvider.Object,
            tenantCtx.Object,
            NullLogger<FuelManagementService>.Instance,
            new CreateFuelStorageTankValidator(),
            new UpdateTankTelemetryValidator(),
            new CreateYardTankRefillValidator(),
            new DispenseFuelTransactionValidator(),
            new CreateRouteFuelVoucherValidator(),
            new ConfirmRouteFuelVoucherValidator(),
            new RunFuelReconciliationValidator());
    }

    [Fact]
    public async Task AbcCargaAutoconsumo_ValidatesDateAndInvoiceRule_UpdatesTankAndBlocksDeleteAfterCxp()
    {
        using var db = CreateDbContext(nameof(AbcCargaAutoconsumo_ValidatesDateAndInvoiceRule_UpdatesTankAndBlocksDeleteAfterCxp));
        var tank = new FuelStorageTank
        {
            CompanyId = 1,
            TankCode = "TQ-AUTO-01",
            TankName = "Tanque Patio Autoconsumo 1",
            TotalCapacityLiters = 50000m,
            CurrentVolumeLiters = 4000m
        };
        db.FuelStorageTanks.Add(tank);
        db.WorkflowActiveValidationRules.Add(new WorkflowActiveValidationRule
        {
            CompanyId = 1,
            WorkflowArea = "COMBUSTIBLE",
            ValidationRuleCode = "VALIDA_FACTURA_REQUERIDA_CARGAAUTOCONSUMO",
            ValidationRuleName = "Factura obligatoria autoconsumo",
            IsActiveForCompany = true
        });
        await db.SaveChangesAsync();

        var service = CreateFuelManagementService(db, 1);
        var validator = new SaveAutoconsumoLoadRequestValidator();

        var noDateRes = await service.SaveAutoconsumoLoadAsync(new SaveAutoconsumoLoadRequest(
            null, 1, tank.Id, 10, "Pemex Transformación", "PTR900101XXX", "Juan Pipa", "PIPA-01",
            null, 5000m, "REM-1", null, 30000m, 14000m, 0.845m, 19.50m, 0m, 16m, null, null,
            101, "FAC-01", "UUID-01", null, null, "Carga 1", "admin"));
        noDateRes.IsSuccess.Should().BeFalse();
        noDateRes.Error.Should().Be("La fecha es obligatoria para la carga, por favor seleccione una fecha de carga.");

        var noInvoiceRes = await service.SaveAutoconsumoLoadAsync(new SaveAutoconsumoLoadRequest(
            null, 1, tank.Id, 10, "Pemex Transformación", "PTR900101XXX", "Juan Pipa", "PIPA-01",
            DateTime.UtcNow, 5000m, "REM-1", null, 30000m, 14000m, 0.845m, 19.50m, 0m, 16m, null, null,
            null, null, null, null, null, "Sin factura", "admin"));
        noInvoiceRes.IsSuccess.Should().BeFalse();
        noInvoiceRes.Error.Should().Be("La factura es obligatoria para la carga, por favor seleccione una factura.");

        var volRes = await service.GetTankCurrentVolumeLitersAsync(tank.Id);
        volRes.Value.Should().Be(4000m);

        var okSave = await service.SaveAutoconsumoLoadAsync(new SaveAutoconsumoLoadRequest(
            null, 1, tank.Id, 10, "Pemex Transformación", "PTR900101XXX", "Juan Pipa", "PIPA-01",
            DateTime.UtcNow, 6000m, "REM-2", null, 32000m, 14000m, 0.845m, 19.50m, 1200m, 16m, null, null,
            101, "FAC-AUTO-101", "UUID-AUTO-101", 88, null, "Descarga certificada", "comb.admin"));
        okSave.IsSuccess.Should().BeTrue();
        okSave.Value.Message.Should().Be("Se ha generado la Carga.");
        okSave.Value.LitersBeforeRefill.Should().Be(4000m);
        okSave.Value.LitersAfterRefill.Should().Be(10000m);
        okSave.Value.NetWeightKg.Should().Be(18000m);
        (await db.FuelStorageTanks.FindAsync(tank.Id))!.CurrentVolumeLiters.Should().Be(10000m);

        var cxpRes = await service.SendAutoconsumoToAccountsPayableAsync(okSave.Value.RefillId, null, null, "comb.admin");
        cxpRes.IsSuccess.Should().BeTrue();
        cxpRes.Value.SentToAccountsPayable.Should().BeTrue();

        var delBlocked = await service.DeleteAutoconsumoLoadAsync(okSave.Value.RefillId, "comb.admin");
        delBlocked.IsSuccess.Should().BeFalse();

        // Save second unprotected refill and verify clean delete restores tank liters
        var okSave2 = await service.SaveAutoconsumoLoadAsync(new SaveAutoconsumoLoadRequest(
            null, 1, tank.Id, 10, "Pemex", "PTR900101XXX", "Juan Pipa", "PIPA-02",
            DateTime.UtcNow, 1500m, "REM-3", null, 10000m, 8000m, 0.845m, 20.00m, 0m, 16m, null, null,
            102, "FAC-AUTO-102", "UUID-102", null, null, "Segunda carga", "comb.admin"));
        okSave2.IsSuccess.Should().BeTrue();
        (await db.FuelStorageTanks.FindAsync(tank.Id))!.CurrentVolumeLiters.Should().Be(11500m);

        var delOk = await service.DeleteAutoconsumoLoadAsync(okSave2.Value.RefillId, "comb.admin");
        delOk.IsSuccess.Should().BeTrue();
        delOk.Value.Should().Be("Se eliminó la carga.");
        (await db.FuelStorageTanks.FindAsync(tank.Id))!.CurrentVolumeLiters.Should().Be(10000m);
        (await validator.ValidateAsync(new SaveAutoconsumoLoadRequest(null, 1, tank.Id, 10, "P", "RFC", null, null, null, 100m, null, null, 0m, 0m, 0.845m, 20m, 0m, 16m, null, null, null, null, null, null, null, null, "u"))).IsValid.Should().BeFalse();
    }

    [Fact]
    public async Task AbcCargaDiesel_ValidatesSupplierTaxBreakdownDuplicates_AndDeleteLocks()
    {
        using var db = CreateDbContext(nameof(AbcCargaDiesel_ValidatesSupplierTaxBreakdownDuplicates_AndDeleteLocks));
        var now = DateTime.UtcNow;

        db.WorkflowActiveValidationRules.AddRange(
            new WorkflowActiveValidationRule { CompanyId = 1, WorkflowArea = "DIESEL", ValidationRuleCode = "DESGLOZAR_IEPS_CARGA_DIESEL", ValidationRuleName = "Desglosa IEPS", IsActiveForCompany = true },
            new WorkflowActiveValidationRule { CompanyId = 1, WorkflowArea = "DIESEL", ValidationRuleCode = "CALCULA_IMPORTE_CARGA_DIESEL_ULTIMA_ENTRADA", ValidationRuleName = "Ultimo precio autoconsumo", IsActiveForCompany = true },
            new WorkflowActiveValidationRule { CompanyId = 1, WorkflowArea = "DIESEL", ValidationRuleCode = "NO_PERMITE_MODIFICAR_PRECIO_CARGA_AUTOCONSUMO", ValidationRuleName = "Bloquea precio", IsActiveForCompany = true });

        db.TaxFuelIepsCostParameters.Add(new TaxFuelIepsCostParameter
        {
            CompanyId = 1,
            FuelTypeId = 1,
            FuelTypeDescription = "Diesel",
            DecreeDateUtc = now.AddDays(-10),
            EffectiveStartDateUtc = now.AddDays(-10),
            EffectiveEndDateUtc = now.AddDays(20),
            IncentiveAmountPerLiter = 1.50m,
            QuotaAmountPerLiter = 6.00m,
            Status = "Vigente"
        });

        db.YardTankRefills.Add(new YardTankRefill
        {
            CompanyId = 1,
            RefillFolio = "AUTO-LAST-01",
            TankId = 55,
            TankCode = "TQ-55",
            LitersInvoiced = 5000m,
            UnitPriceNet = 20.50m,
            Status = "CONFIRMADO_INVENTARIO"
        });

        db.ErpAccountingPeriods.Add(new ErpAccountingPeriod
        {
            CompanyId = 1,
            FiscalYear = 2026,
            PeriodMonth = 1,
            PeriodName = "2026-01",
            StartDateUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDateUtc = new DateTime(2026, 1, 31, 23, 59, 59, DateTimeKind.Utc),
            IsClosed = true
        });
        await db.SaveChangesAsync();

        var service = CreateFuelAndDieselService(db);
        var validator = new SaveLegacyDieselChargeRequestValidator();

        var missingSource = await service.SaveLegacyDieselChargeAsync(new SaveLegacyDieselChargeRequest(
            null, 1, 10, "U-10", 5, "Op Uno", 1, "TRIP-1", null, "Diesel", now, 120000m, 119000m,
            "TKT-1", null, null, null, null, null, null, "Est 1", 100m, 22m, 16m, null, null, null, null, 0m, 0m, 100m, false, null, "user"));
        missingSource.IsSuccess.Should().BeFalse();
        missingSource.Error.Should().Be("Es necesario seleccionar por lo menos un proveedor o un almacén para guardar");
        (await validator.ValidateAsync(new SaveLegacyDieselChargeRequest(
            null, 1, 10, "U-10", 5, "Op Uno", null, null, null, "Diesel", now, 120000m, 119000m,
            "TKT-1", null, 0, 0, 0, 0, null, null, 100m, 22m, 16m, null, null, null, null, 0m, 0m, 100m, false, null, "user")))
            .Errors.Should().Contain(e => e.ErrorMessage == "Es necesario seleccionar por lo menos un proveedor o un almacén para guardar");

        // Mode B (PricesIncludeTax = true) + Urea verification matching abcCargaDiesel.aspx math
        var taxModeB = await service.CalculateFuelTaxBreakdownAsync(1, now, "Diesel", new FuelTaxBreakdownInputDto(
            Liters: 100m, UnitPrice: 24.70m, IvaPercentage: 16m, IepsFactorPerLiter: 1.50m,
            SplitIeps: true, PricesIncludeTax: true, NetTotalOverride: null,
            UreaLiters: 20m, UreaUnitPrice: 12.00m, TankLiters: 98m));
        taxModeB.IsSuccess.Should().BeTrue();
        taxModeB.Value.TotalAmount.Should().Be(2470m);
        taxModeB.Value.IepsAmount.Should().Be(150m);
        taxModeB.Value.BaseIvaAmount.Should().Be(2000m);
        taxModeB.Value.IvaAmount.Should().Be(320m);
        taxModeB.Value.SubtotalAmount.Should().Be(2150m);
        taxModeB.Value.UreaSubtotal.Should().Be(240m);
        taxModeB.Value.UreaIva.Should().Be(38.4m);
        taxModeB.Value.UreaIeps.Should().Be(0m);
        taxModeB.Value.UreaTotal.Should().Be(278.4m);
        taxModeB.Value.TankDifferenceLiters.Should().Be(2m);

        // Warehouse last price + Mode A IEPS parameter (100L @ $20.50 from YardTankRefill, IEPS 1.50/L -> Base 2050, IEPS 150, IVA 328, Total 2528)
        var saved = await service.SaveLegacyDieselChargeAsync(new SaveLegacyDieselChargeRequest(
            null, 1, 10, "U-10", 5, "Op Uno", 1, "TRIP-1", null, "Diesel", now, 125000m, 124500m,
            "TKT-900", null, null, 55, 77, null, null, "Patio Central", 100m, 99.99m, 16m,
            null, null, false, null, 10m, 15m, 100m, false, "Carga patio + urea", "diesel.user"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value.Message.Should().Be($"El registro {saved.Value.ChargeId} fue actualizado!.");
        saved.Value.FiscalBreakdown.ResolvedUnitPrice.Should().Be(20.50m);
        saved.Value.FiscalBreakdown.TotalAmount.Should().Be(2528m);

        var dupSave = await service.SaveLegacyDieselChargeAsync(new SaveLegacyDieselChargeRequest(
            null, 1, 10, "U-10", 5, "Op Uno", 1, "TRIP-1", null, "Diesel", now, 125000m, 124500m,
            "TKT-900", null, null, 55, null, null, null, "Patio Central", 100m, 20.50m, 16m,
            null, null, false, null, 0m, 0m, 100m, false, "Duplicada", "diesel.user"));
        dupSave.IsSuccess.Should().BeFalse();
        dupSave.Error.Should().Be("Carga duplicada, favor de revisar.");

        var delOk = await service.DeleteLegacyDieselChargeAsync(1, saved.Value.ChargeId, "diesel.user");
        delOk.IsSuccess.Should().BeTrue();
        delOk.Value.Should().Be($"Se eliminó el registro {saved.Value.ChargeId}");

        // Check liquidation & closed period delete locks (-1 / -2)
        var liqCharge = new FuelCharge { CompanyId = 1, Folio = "CRG-LIQ-1", UnitId = 10, UnitCode = "U-10", TicketNumber = "TK-L1", Status = FuelChargeStatus.DispersadoLiquidacion, SettlementFolio = "LIQ-1", DispatchedAtUtc = now };
        var closedCharge = new FuelCharge { CompanyId = 1, Folio = "CRG-CLS-1", UnitId = 10, UnitCode = "U-10", TicketNumber = "TK-C1", Status = FuelChargeStatus.Pendiente, DispatchedAtUtc = new DateTime(2026, 1, 15, 10, 0, 0, DateTimeKind.Utc) };
        db.FuelCharges.AddRange(liqCharge, closedCharge);
        await db.SaveChangesAsync();

        (await service.DeleteLegacyDieselChargeAsync(1, liqCharge.Id, "u")).Error.Should().Be("Carga relacionada a una liquidación. No es posible eliminar.");
        (await service.DeleteLegacyDieselChargeAsync(1, closedCharge.Id, "u")).Error.Should().Be("Carga con póliza en un periodo cerrado. No es posible eliminar.");
    }

    [Fact]
    public async Task AbcCargaDieselPorBitacora_ReturnsTripChargesAndGpsTelemetryDistance()
    {
        using var db = CreateDbContext(nameof(AbcCargaDieselPorBitacora_ReturnsTripChargesAndGpsTelemetryDistance));
        var t0 = DateTime.UtcNow.AddHours(-10);
        var order = new AssignmentOrder(1, "OA", "OA-2026-077", "SENCILLO", "MTY", "GDL");
        db.AssignmentOrders.Add(order);
        await db.SaveChangesAsync();

        db.FuelCharges.Add(new FuelCharge
        {
            CompanyId = 1, Folio = "CRG-TRIP-1", UnitId = 44, UnitCode = "ECO-44", DriverId = 9, DriverFullName = "R. Garza",
            TripId = order.Id, TripFolio = "OA-2026-077", StationId = 1, StationName = "Matehuala", TicketNumber = "TK-77",
            LitersCharged = 320m, UnitPrice = 24m, TotalAmount = 7680m, DispatchedAtUtc = t0.AddHours(4)
        });
        var fix1 = new VehiclePositionFix(0, 1, 44, "ECO-44", "DEV-44", 25.6, -100.3, 0) { FixTimestampUtc = t0 };
        fix1.EngineMetrics = new VehicleEngineTelemetry(0, 0, 450100.0, 90.0);
        var fix2 = new VehiclePositionFix(0, 1, 44, "ECO-44", "DEV-44", 20.6, -103.3, 0) { FixTimestampUtc = t0.AddHours(9) };
        fix2.EngineMetrics = new VehicleEngineTelemetry(0, 0, 450950.0, 40.0);
        db.VehiclePositionFixes.AddRange(fix1, fix2);
        await db.SaveChangesAsync();

        var service = CreateFuelAndDieselService(db);
        var report = await service.GetTripLogDieselChargesWithGpsAsync(1, order.Id, "OA-2026-077");

        report.IsSuccess.Should().BeTrue();
        report.Value.Charges.Should().ContainSingle(c => c.Folio == "CRG-TRIP-1");
        report.Value.GpsSummary.TelemetryAvailable.Should().BeTrue();
        report.Value.GpsSummary.StartOdometerKm.Should().Be(450100.0);
        report.Value.GpsSummary.EndOdometerKm.Should().Be(450950.0);
        report.Value.GpsSummary.DistanceKm.Should().Be(850.0);
        report.Value.GpsSummary.TotalLitersDispatched.Should().Be(320m);
    }
}
