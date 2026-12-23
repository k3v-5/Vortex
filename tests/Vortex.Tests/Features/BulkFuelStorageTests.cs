using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Tests.Features
{
    public class BulkFuelStorageTests
    {
        [Fact]
        public void Policy_Default_Versus_Specialized_Rules_And_Seals_Are_Enforced()
        {
            var e1Policy = new DefaultBulkFuelStoragePolicy();
            var e2Policy = new StrictProfileBulkFuelStoragePolicy();

            e1Policy.MaxAllowedVolumetricLossPercentage.Should().Be(0.50m);
            e2Policy.MaxAllowedVolumetricLossPercentage.Should().Be(0.20m);

            e1Policy.MaxPipaReceptionDiscrepancyLiters.Should().Be(100.0m);
            e2Policy.MaxPipaReceptionDiscrepancyLiters.Should().Be(30.0m);

            e1Policy.DispensaryCalibrationIntervalDays.Should().Be(180);
            e2Policy.DispensaryCalibrationIntervalDays.Should().Be(90);

            e1Policy.TaxpayerRfc.Should().BeEmpty();
            e2Policy.TaxpayerRfc.Should().BeEmpty();

            e1Policy.ValidateWaterContamination(5.0m, out _).Should().BeTrue();
            e2Policy.ValidateWaterContamination(5.0m, out string violationE2).Should().BeFalse();
            violationE2.Should().Contain("Contaminación de agua");

            e1Policy.ValidateVolumetricVariance(0.35m, out _).Should().BeTrue();
            e2Policy.ValidateVolumetricVariance(0.35m, out string satViolation).Should().BeFalse();
            satViolation.Should().Contain("Varianza volumétrica");
        }

        [Fact]
        public async Task CreateTank_And_SyncVeederRoot_WaterContamination_LocksTank()
        {
            var (service, context) = BulkFuelStorageTestHelper.CreateTestContext(companyId: 2);
            var createRequest = new CreateBulkFuelStorageTankRequest(
                TankCode: "TNK-TEST-01",
                TankName: "Tanque Prueba Patio",
                YardLocation: "Patio Monterrey",
                FuelType: "DieselUba",
                NominalCapacityLiters: 50000m,
                SafeOperationalCapacityLiters: 47500m,
                CurrentVolumeLiters: 30000m,
                CurrentWaterLevelMm: 1.0m,
                CurrentTemperatureCelsius: 16.0m,
                CriticalLowLevelThresholdLiters: 10000m,
                HighLevelAlarmThresholdLiters: 45000m,
                HasVeederRootTelemetryProbe: true,
                TelemetryProbeModel: "TLS450Plus",
                TelemetryProbeSerialNumber: "VR-99120",
                AforoCertificateFolio: "AFO-2026-001"
            );

            var created = await service.CreateTankAsync(createRequest);

            created.Should().NotBeNull();
            created.Status.Should().Be("Operational");
            created.CurrentVolumeCompensated15CLiters.Should().BeGreaterThan(0);

            var synced = await service.SyncTankVeederRootProbeAsync(created.Id, 32000m, 17.0m, 4.5m);
            synced.Status.Should().Be("ContaminatedWaterLocked");
        }

        [Fact]
        public async Task CreateReception_WithValidPipaDischarge_UpdatesTankVolume_AndGeneratesSeal()
        {
            var (service, context) = BulkFuelStorageTestHelper.CreateTestContext(companyId: 1);
            var tank = new BulkFuelStorageTank
            {
                CompanyId = 1,
                TankCode = "TNK-01",
                TankName = "Tanque 1",
                YardLocation = "Patio Central",
                FuelType = "DieselUba",
                NominalCapacityLiters = 60000m,
                SafeOperationalCapacityLiters = 57000m,
                CurrentVolumeLiters = 20000m,
                CurrentVolumeCompensated15CLiters = 20000m,
                Status = "Operational"
            };
            context.BulkFuelStorageTanks.Add(tank);
            await context.SaveChangesAsync();

            var req = new CreateBulkFuelReceptionRequest(
                StorageTankId: tank.Id,
                VendorId: 10,
                VendorName: "Combustibles del Norte SA de CV",
                VendorRfc: "CNO980101XYZ",
                RemisionFolio: "REM-88192",
                SupplierInvoiceUuid: "UUID-FISC-2026-9901-0001",
                InvoicedLiters: 30000m,
                InvoicedUnitPriceMxn: 23.50m,
                CarrierTruckPlates: "88-AA-1A",
                PipaEconomicNumber: "P-101",
                PipaDriverName: "Roberto González",
                GrossWeightKg: 42000m,
                TareWeightKg: 16650m,
                ProbeVolumeBeforeDischargeLiters: 20000m,
                ProbeVolumeAfterDischargeLiters: 49950m,
                DischargeTemperatureCelsius: 16.0m,
                MeasuredWaterMm: 1.5m
            );

            var reception = await service.CreateReceptionAsync(req);

            reception.Should().NotBeNull();
            reception.Status.Should().Be("Approved");
            reception.PhysicalLitersReceived.Should().Be(29950m);
            reception.DigitalSealSha256.Should().StartWith("VTX-ANNEX30-SHA256-");

            var updatedTank = await context.BulkFuelStorageTanks.FindAsync(tank.Id);
            updatedTank!.CurrentVolumeLiters.Should().Be(49950m);
        }

        [Fact]
        public async Task CreateReception_WithExcessiveDiscrepancy_FlagsStatus()
        {
            var (service, context) = BulkFuelStorageTestHelper.CreateTestContext(companyId: 2);
            var tank = new BulkFuelStorageTank
            {
                CompanyId = 2,
                TankCode = "TNK-E2-01",
                TankName = "Tanque E2",
                YardLocation = "Patio Saltillo",
                FuelType = "DieselUba",
                NominalCapacityLiters = 50000m,
                SafeOperationalCapacityLiters = 47500m,
                CurrentVolumeLiters = 10000m,
                Status = "Operational"
            };
            context.BulkFuelStorageTanks.Add(tank);
            await context.SaveChangesAsync();

            var req = new CreateBulkFuelReceptionRequest(
                StorageTankId: tank.Id,
                VendorId: 10,
                VendorName: "Pemex Transformacion Industrial",
                VendorRfc: "PTI151101XXX",
                RemisionFolio: "REM-0012",
                SupplierInvoiceUuid: "UUID-FISC-2026-9902",
                InvoicedLiters: 30000m,
                InvoicedUnitPriceMxn: 24.10m,
                CarrierTruckPlates: "77-BB-2B",
                PipaEconomicNumber: "P-202",
                PipaDriverName: "Mario Morales",
                GrossWeightKg: 40000m,
                TareWeightKg: 15000m,
                ProbeVolumeBeforeDischargeLiters: 10000m,
                ProbeVolumeAfterDischargeLiters: 39850m,
                DischargeTemperatureCelsius: 15.0m,
                MeasuredWaterMm: 1.0m
            );

            var reception = await service.CreateReceptionAsync(req);

            reception.Status.Should().Be("DiscrepancyFlagged");
            reception.QualityInspectionPassed.Should().BeFalse();
            reception.DigitalSealSha256.Should().StartWith("VTX-SPEC-ANNEX30-SHA256-");
        }
    }
}
