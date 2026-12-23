using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Xunit;

namespace Vortex.Tests.Features;

public class FuelManagementIntegrationTests
{
    [Fact]
    public async Task Service_CreateStorageTankAsync_CreatesTankSuccessfully()
    {
        var (context, service, _) = FuelManagementTestHelper.CreateTestEnvironment(1);

        var request = new CreateFuelStorageTankRequest(
            TankCode: "TK-MTY-03",
            TankName: "Tanque Diésel Reserva MTY",
            YardLocationId: 1,
            YardLocationName: "Patio Monterrey",
            FuelType: "DIESEL_AUTOMOTRIZ_UBA",
            TotalCapacityLiters: 45000m,
            SafetyMinimumLiters: 8000m,
            ProbeTelemetryModel: "VEEDER_ROOT_TLS450",
            ProfecoCalibrationCertificateFolio: "PROFECO-CAL-2026-99",
            ProfecoCalibrationExpiryDateUtc: DateTime.UtcNow.AddYears(1)
        );

        var result = await service.CreateStorageTankAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TankCode.Should().Be("TK-MTY-03");
        result.Value.Status.Should().Be("ACTIVO");

        var dbTank = await context.FuelStorageTanks.FirstOrDefaultAsync(t => t.TankCode == "TK-MTY-03");
        dbTank.Should().NotBeNull();
        dbTank!.CompanyId.Should().Be(1);
    }

    [Fact]
    public async Task Service_UpdateTankTelemetryAsync_WithExcessiveWater_LocksTank()
    {
        var (context, service, _) = FuelManagementTestHelper.CreateTestEnvironment(1);

        var tank = new FuelStorageTank
        {
            TankCode = "TK-MTY-01",
            TankName = "Tanque Diésel Principal",
            YardLocationId = 1,
            YardLocationName = "Patio Monterrey",
            FuelType = "DIESEL_AUTOMOTRIZ_UBA",
            TotalCapacityLiters = 60000m,
            CurrentVolumeLiters = 35000m,
            SafetyMinimumLiters = 10000m,
            WaterHeightMm = 5.0m,
            Status = "ACTIVO",
            CompanyId = 1,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "System"
        };
        context.FuelStorageTanks.Add(tank);
        await context.SaveChangesAsync();

        var telemetryReq = new UpdateTankTelemetryRequest(
            CurrentVolumeLiters: 34800m,
            CurrentTemperatureCelsius: 22.0m,
            WaterHeightMm: 28.5m
        );

        var result = await service.UpdateTankTelemetryAsync(tank.Id, telemetryReq);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be("BLOQUEADO_AGUA");
        result.Value.WaterHeightMm.Should().Be(28.5m);

        var updatedTank = await context.FuelStorageTanks.FindAsync(tank.Id);
        updatedTank!.Status.Should().Be("BLOQUEADO_AGUA");
    }

    [Fact]
    public async Task Service_CreateTankRefillAsync_UpdatesTankVolumeAndDetectsShrinkage()
    {
        var (context, service, _) = FuelManagementTestHelper.CreateTestEnvironment(1);

        var tank = new FuelStorageTank
        {
            TankCode = "TK-NL-01",
            TankName = "Tanque Diésel Nuevo Laredo",
            YardLocationId = 2,
            YardLocationName = "Patio Nuevo Laredo",
            FuelType = "DIESEL_AUTOMOTRIZ_UBA",
            TotalCapacityLiters = 60000m,
            CurrentVolumeLiters = 20000m,
            SafetyMinimumLiters = 10000m,
            Status = "ACTIVO",
            CompanyId = 1,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "System"
        };
        context.FuelStorageTanks.Add(tank);
        await context.SaveChangesAsync();

        var refillReq = new CreateYardTankRefillRequest(
            TankId: tank.Id,
            VendorId: 10,
            VendorName: "Combustibles del Norte S.A. de C.V.",
            VendorRfc: "CNO980101AA1",
            InvoiceFolio: "FAC-DIESEL-8899",
            InvoiceUuid: "3fa85f64-5717-4562-b3fc-2c963f66afa6",
            DeliveryPipaPlate: "99-AA-1B",
            DeliveryPipaEconomicNumber: "PIPA-08",
            PipaDriverName: "Roberto González",
            GrossWeightKg: 42500m,
            TareWeightKg: 15500m,
            LitersInvoiced: 20000m,
            LitersBeforeRefill: 20000m,
            LitersAfterRefill: 39950m,
            UnitPriceNet: 21.50m,
            Subtotal: 430000m,
            IepsAmount: 110000m,
            IvaAmount: 68800m,
            TotalAmount: 608800m,
            ObservationNotes: "Descarga conforme en rampa 2"
        );

        var result = await service.CreateTankRefillAsync(refillReq);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.NetWeightKg.Should().Be(27000m);
        result.Value.LitersReceivedPhysical.Should().Be(19950m);
        result.Value.Status.Should().Be("CONFIRMADO_INVENTARIO");

        var updatedTank = await context.FuelStorageTanks.FindAsync(tank.Id);
        updatedTank!.CurrentVolumeLiters.Should().Be(39950m);
    }

    [Fact]
    public async Task Service_DispenseFuelTransactionAsync_ValidatesOdometerAndCalculatesEfficiency()
    {
        var (context, service, _) = FuelManagementTestHelper.CreateTestEnvironment(1);

        var tank = new FuelStorageTank
        {
            TankCode = "TK-MTY-01",
            TankName = "Tanque Diésel Principal",
            YardLocationId = 1,
            YardLocationName = "Patio Monterrey",
            FuelType = "DIESEL_AUTOMOTRIZ_UBA",
            TotalCapacityLiters = 60000m,
            CurrentVolumeLiters = 40000m,
            SafetyMinimumLiters = 10000m,
            Status = "ACTIVO",
            CompanyId = 1,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "System"
        };
        context.FuelStorageTanks.Add(tank);
        await context.SaveChangesAsync();

        var dispenseReq = new DispenseFuelTransactionRequest(
            TankId: tank.Id,
            DispenserHoseCode: "BOMBA-01-MANG-A",
            UnitId: 101,
            EconomicNumber: "ECO-101",
            OperatorId: 50,
            OperatorName: "Juan Pérez",
            RfidCardNumber: "RFID-ECO-101-HEX",
            OdometerKm: 151000m,
            EcmOdometerKm: 151010m,
            LitersDispensed: 400m,
            UnitCostPrice: 24.80m,
            PreviousOdometerKm: 150000m,
            PhotoEvidenceUrl: "https://storage.vortex.com/evidence/disp-101.jpg"
        );

        var result = await service.DispenseFuelTransactionAsync(dispenseReq);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.DistanceTraveledKm.Should().Be(1000m);
        result.Value.CalculatedEfficiencyKmpl.Should().Be(2.50m);
        result.Value.EfficiencyStatus.Should().Be("NORMAL");

        var updatedTank = await context.FuelStorageTanks.FindAsync(tank.Id);
        updatedTank!.CurrentVolumeLiters.Should().Be(39600m);
    }

    [Fact]
    public async Task Service_CreateAndConfirmRouteVoucherAsync_UpdatesStatusAndCalculatesVariance()
    {
        var (context, service, _) = FuelManagementTestHelper.CreateTestEnvironment(1);

        var createReq = new CreateRouteFuelVoucherRequest(
            TripAssignmentFolio: "ASG-2026-900",
            UnitId: 102,
            EconomicNumber: "ECO-102",
            OperatorId: 52,
            OperatorName: "Carlos Garza",
            ExternalStationId: 10,
            StationName: "Estación Anáhuac",
            StationBrandCode: "OXXO_GAS",
            LocationDescription: "Carretera Nacional Km 250",
            AuthorizedLiters: 500m,
            MaxAuthorizedAmount: 12500m,
            FuelType: "DIESEL_UBA",
            CardFolio: "EDENRED-8899-7711"
        );

        var createResult = await service.CreateRouteVoucherAsync(createReq);

        createResult.IsSuccess.Should().BeTrue();
        createResult.Value.Should().NotBeNull();
        createResult.Value!.Status.Should().Be("EMITIDO");
        createResult.Value.VoucherAuthCode.Should().NotBeNullOrWhiteSpace();

        var voucherId = createResult.Value.Id;

        var confirmReq = new ConfirmRouteFuelVoucherRequest(
            ConfirmedLiters: 508m,
            ConfirmedUnitPrice: 24.90m,
            ConfirmedTotalAmount: 12649.20m,
            ConfirmedInvoiceFolio: "TCK-OXXO-9912",
            ConfirmedInvoiceUuid: "9fa85f64-5717-4562-b3fc-2c963f66afa7"
        );

        var confirmResult = await service.ConfirmRouteVoucherAsync(voucherId, confirmReq);

        confirmResult.IsSuccess.Should().BeTrue();
        confirmResult.Value!.Status.Should().Be("DESPACHADO_CONFIRMADO");
        confirmResult.Value.ConfirmedLiters.Should().Be(508m);
        confirmResult.Value.ConfirmedInvoiceFolio.Should().Be("TCK-OXXO-9912");
    }

    [Fact]
    public async Task Service_RunFuelReconciliationAsync_MatchesAndReconciles()
    {
        var (context, service, _) = FuelManagementTestHelper.CreateTestEnvironment(1);

        var voucher = new RouteFuelVoucher
        {
            VoucherFolio = "VALE-EXT-2026-00099",
            VoucherAuthCode = "998877",
            TripAssignmentFolio = "ASG-2026-880",
            UnitId = 101,
            EconomicNumber = "ECO-101",
            OperatorId = 50,
            OperatorName = "Juan Pérez",
            ExternalStationId = 10,
            StationName = "Estación BP Monterrey",
            StationBrandCode = "BP",
            AuthorizedLiters = 400m,
            MaxAuthorizedAmount = 10000m,
            ConfirmedLiters = 400m,
            ConfirmedUnitPrice = 25.00m,
            ConfirmedTotalAmount = 10000m,
            ConfirmedAtUtc = DateTime.UtcNow.AddDays(-2),
            Status = "DESPACHADO_CONFIRMADO",
            CompanyId = 1,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "System"
        };
        context.RouteFuelVouchers.Add(voucher);
        await context.SaveChangesAsync();

        var recReq = new RunFuelReconciliationRequest(
            VendorId: 10,
            VendorName: "BP Estaciones",
            PeriodStartDateUtc: DateTime.UtcNow.AddDays(-7),
            PeriodEndDateUtc: DateTime.UtcNow,
            TotalInvoicedLiters: 400m,
            TotalInvoicedAmount: 10000.20m,
            ResolutionNotes: "Conciliación semanal periodo 42"
        );

        var result = await service.ProcessFuelReconciliationAsync(recReq);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.ReconciliationStatus.Should().Be("CONCILIADO_EXACTO");
        result.Value.TotalVouchersCount.Should().Be(1);

        var updatedVoucher = await context.RouteFuelVouchers.FindAsync(voucher.Id);
        updatedVoucher!.Status.Should().Be("CONCILIADO_CXP");
    }

    [Fact]
    public async Task Service_GetFuelManagementSummaryAsync_CalculatesAggregatesCorrectly()
    {
        var (context, service, _) = FuelManagementTestHelper.CreateTestEnvironment(1);

        var tank = new FuelStorageTank
        {
            TankCode = "TK-01",
            TankName = "Tanque Test",
            YardLocationId = 1,
            YardLocationName = "Patio Test",
            FuelType = "DIESEL_AUTOMOTRIZ_UBA",
            TotalCapacityLiters = 50000m,
            CurrentVolumeLiters = 30000m,
            SafetyMinimumLiters = 10000m,
            Status = "ACTIVO",
            CompanyId = 1,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "System"
        };
        context.FuelStorageTanks.Add(tank);

        var tx = new FuelDispenserTransaction
        {
            TransactionFolio = "DISP-01",
            TankId = 1,
            TankCode = "TK-01",
            DispenserHoseCode = "B-01",
            UnitId = 101,
            EconomicNumber = "ECO-101",
            OperatorId = 50,
            OperatorName = "Juan",
            LitersDispensed = 500m,
            UnitCostPrice = 25m,
            PreviousOdometerKm = 100000m,
            OdometerKm = 101225m,
            EfficiencyStatus = "NORMAL",
            CompanyId = 1,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "System"
        };
        context.FuelDispenserTransactions.Add(tx);
        await context.SaveChangesAsync();

        var result = await service.GetFuelManagementSummaryAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.ActiveTanksCount.Should().Be(1);
        result.Value.TotalStoredVolumeLiters.Should().Be(30000m);
        result.Value.DispenserTransactionsCount.Should().Be(1);
        result.Value.AverageFleetEfficiencyKmpl.Should().Be(2.45m);
    }

    [Fact]
    public void TenantPolicyProvider_ResolvesSpecializedPolicyForCompany2()
    {
        var (_, _, policyProvider) = FuelManagementTestHelper.CreateTestEnvironment(2);

        var policy = policyProvider.GetPolicy<IFuelManagementPolicy>(2);

        policy.Should().NotBeNull();
        policy.Should().BeOfType<StrictProfileFuelManagementPolicy>();
    }
}
