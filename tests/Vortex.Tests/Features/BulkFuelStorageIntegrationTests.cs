using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Tests.Features
{
    public class BulkFuelStorageIntegrationTests
    {
        [Fact]
        public async Task CreateDispensation_DispensesLiters_AndAdvancesElectronicTotalizer()
        {
            var (service, context) = BulkFuelStorageTestHelper.CreateTestContext(companyId: 1);
            var tank = new BulkFuelStorageTank
            {
                CompanyId = 1,
                TankCode = "TNK-01",
                TankName = "Tanque Patio",
                YardLocation = "Patio Central",
                FuelType = "DieselUba",
                NominalCapacityLiters = 60000m,
                SafeOperationalCapacityLiters = 57000m,
                CurrentVolumeLiters = 30000m,
                CurrentVolumeCompensated15CLiters = 30000m,
                Status = "Operational"
            };
            var pump = new FuelDispensaryPump
            {
                CompanyId = 1,
                StorageTankId = 0,
                DispensaryCode = "DSP-01A",
                DispensaryName = "Bomba 1",
                CurrentElectronicTotalizerLiters = 100000m,
                CurrentMechanicalTotalizerLiters = 100000m,
                IsActive = true
            };
            context.BulkFuelStorageTanks.Add(tank);
            await context.SaveChangesAsync();
            pump.StorageTankId = tank.Id;
            context.FuelDispensaryPumps.Add(pump);
            await context.SaveChangesAsync();

            var req = new CreateYardFuelDispensationRequest(
                StorageTankId: tank.Id,
                DispensaryPumpId: pump.Id,
                TractorId: 101,
                TractorCode: "TR-101",
                TractorLicensePlate: "55-TR-1A",
                OperatorId: 5,
                OperatorName: "Juan Pérez",
                RfidTagOrVoucherCode: "RFID-9901-TR101",
                WorkOrderOrTripFolio: "VIAJE-2026-00412",
                LitersToDispense: 650.0m,
                OdometerKm: 145200m,
                EngineHours: 4890m
            );

            var disp = await service.CreateDispensationAsync(req);

            disp.Should().NotBeNull();
            disp.LitersDispensed.Should().Be(650.0m);
            disp.StartTotalizerLiters.Should().Be(100000m);
            disp.EndTotalizerLiters.Should().Be(100650m);
            disp.TotalCostMxn.Should().Be(650.0m * 24.50m);

            var updatedPump = await context.FuelDispensaryPumps.FindAsync(pump.Id);
            updatedPump!.CurrentElectronicTotalizerLiters.Should().Be(100650m);

            var updatedTank = await context.BulkFuelStorageTanks.FindAsync(tank.Id);
            updatedTank!.CurrentVolumeLiters.Should().Be(30000m - 650m);
        }

        [Fact]
        public async Task CreateTransfer_DeductsFromSource_AndConfirmTransfer_AddsToTarget()
        {
            var (service, context) = BulkFuelStorageTestHelper.CreateTestContext(companyId: 1);
            var tankSource = new BulkFuelStorageTank
            {
                CompanyId = 1,
                TankCode = "TNK-MTY-01",
                TankName = "Tanque Mty",
                YardLocation = "Patio Monterrey",
                NominalCapacityLiters = 60000m,
                SafeOperationalCapacityLiters = 57000m,
                CurrentVolumeLiters = 40000m,
                Status = "Operational"
            };
            var tankTarget = new BulkFuelStorageTank
            {
                CompanyId = 1,
                TankCode = "TNK-SLT-01",
                TankName = "Tanque Slt",
                YardLocation = "Patio Saltillo",
                NominalCapacityLiters = 40000m,
                SafeOperationalCapacityLiters = 38000m,
                CurrentVolumeLiters = 10000m,
                Status = "Operational"
            };
            context.BulkFuelStorageTanks.AddRange(tankSource, tankTarget);
            await context.SaveChangesAsync();

            var createReq = new CreateBulkFuelTransferRequest(
                SourceTankId: tankSource.Id,
                TargetTankId: tankTarget.Id,
                TransferredLitersSent: 10000m,
                SourceTemperatureCelsius: 16.0m,
                TransportVehiclePlate: "99-PP-1B",
                DriverName: "Carlos Almaguer",
                AuthorizedBy: "Jefe de Logística"
            );

            var transfer = await service.CreateTransferAsync(createReq);
            transfer.Status.Should().Be("Requested");

            var srcAfterSend = await context.BulkFuelStorageTanks.FindAsync(tankSource.Id);
            srcAfterSend!.CurrentVolumeLiters.Should().Be(30000m);

            var confirmReq = new ConfirmBulkFuelTransferRequest(
                TransferId: transfer.Id,
                TransferredLitersReceived: 9980m,
                TargetTemperatureCelsius: 15.5m,
                ConfirmedBy: "Jefe Patio Saltillo",
                Notes: "Recibido conforme en patio Saltillo"
            );
            var confirmed = await service.ConfirmTransferAsync(confirmReq);

            confirmed.Status.Should().Be("Confirmed");
            confirmed.TransferredLitersReceived.Should().Be(9980m);
            confirmed.InTransitLossLiters.Should().Be(20m);

            var tgtAfterConfirm = await context.BulkFuelStorageTanks.FindAsync(tankTarget.Id);
            tgtAfterConfirm!.CurrentVolumeLiters.Should().Be(19980m);
        }

        [Fact]
        public async Task RejectTransfer_ReintegratesVolumeToSourceTank()
        {
            var (service, context) = BulkFuelStorageTestHelper.CreateTestContext(companyId: 1);
            var tankSource = new BulkFuelStorageTank
            {
                CompanyId = 1,
                TankCode = "TNK-SRC",
                TankName = "Origen",
                YardLocation = "Patio 1",
                NominalCapacityLiters = 50000m,
                CurrentVolumeLiters = 25000m,
                Status = "Operational"
            };
            var tankTarget = new BulkFuelStorageTank
            {
                CompanyId = 1,
                TankCode = "TNK-TGT",
                TankName = "Destino",
                YardLocation = "Patio 2",
                NominalCapacityLiters = 50000m,
                CurrentVolumeLiters = 5000m,
                Status = "Operational"
            };
            context.BulkFuelStorageTanks.AddRange(tankSource, tankTarget);
            await context.SaveChangesAsync();

            var createReq = new CreateBulkFuelTransferRequest(
                SourceTankId: tankSource.Id,
                TargetTankId: tankTarget.Id,
                TransferredLitersSent: 5000m,
                SourceTemperatureCelsius: 15.0m,
                TransportVehiclePlate: "33-AA-3A",
                DriverName: "Operador Traslado",
                AuthorizedBy: "Supervisor"
            );
            var transfer = await service.CreateTransferAsync(createReq);

            var rejected = await service.RejectTransferAsync(new RejectBulkFuelTransferRequest(
                TransferId: transfer.Id,
                RejectionReason: "Pipa de traslado con fuga neumática, viaje cancelado",
                RejectedBy: "Seguridad Patrimonial"
            ));

            rejected.Status.Should().Be("Rejected");
            var src = await context.BulkFuelStorageTanks.FindAsync(tankSource.Id);
            src!.CurrentVolumeLiters.Should().Be(25000m);
        }

        [Fact]
        public async Task ExecuteAnnex30Reconciliation_ComputesMaterialBalance_AndChecksSatCompliance()
        {
            var (service, context) = BulkFuelStorageTestHelper.CreateTestContext(companyId: 2);
            var tank = new BulkFuelStorageTank
            {
                CompanyId = 2,
                TankCode = "TNK-SLT-01",
                TankName = "Tanque Saltillo SAT",
                YardLocation = "Patio Saltillo",
                FuelType = "DieselUba",
                NominalCapacityLiters = 50000m,
                SafeOperationalCapacityLiters = 47500m,
                CurrentVolumeLiters = 35000m,
                Status = "Operational"
            };
            context.BulkFuelStorageTanks.Add(tank);
            await context.SaveChangesAsync();

            var req = new ExecuteAnnex30ReconciliationRequest(
                StorageTankId: tank.Id,
                ReconciliationDate: DateTime.UtcNow.Date,
                PhysicalVeederRootClosingLiters: 35025m,
                AverageTemperatureCelsius: 15.2m,
                AuditorComments: "Cierre diario conciliado con telemetría de sonda Veeder-Root TLS-450"
            );

            var rec = await service.ExecuteAnnex30ReconciliationAsync(req);

            rec.Should().NotBeNull();
            rec.IsWithinSatTolerance.Should().BeTrue();
            rec.Status.Should().Be("Balanced");
            rec.SatAnnex30JsonHash.Should().NotBeNullOrEmpty();
            rec.DigitalSignatureSha256.Should().StartWith("VTX-SPEC-ANNEX30-SHA256-");
        }
    }
}
