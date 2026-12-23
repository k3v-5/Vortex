using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private async Task SeedDemoPart69Async(CancellationToken cancellationToken)
    {

        if (!await _context.TowingEquipments.AnyAsync(cancellationToken))
        {
            var remolque1 = new TowingEquipment
            {
                CompanyId = 1,
                EquipmentCode = "REM-5301",
                EquipmentType = TowingEquipmentType.DryVan53,
                Brand = "Utility",
                ModelYear = "2024",
                SerialNumber = "1UYVS2537RA098124",
                LicensePlate = "88-UA-1A",
                SctPermitNumber = "SCT-REM-2024-991",
                AxleCount = 2,
                TireCount = 8,
                SuspensionType = "Neumática Hendrickson",
                MinimumTireTreadDepthMm = 6.5m,
                HasReeferUnit = false,
                CurrentKilometers = 18450,
                NextScheduledMaintenanceKm = 30000,
                CurrentLocationYard = "Patio Central Monterrey",
                OwnershipType = "Flota Propia",
                IsAvailableForDispatch = true,
                Status = TowingEquipmentStatus.ActiveAvailable,
                SecurityDigitalSealSha256 = "STD-MTTO-7A2B9C8D1E2F3A4B5C6D7E8F9A0B1C2D",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "DATA_SEEDER"
            };

            var towingReefer1 = new TowingEquipment
            {
                CompanyId = 2,
                EquipmentCode = "REF-5302",
                EquipmentType = TowingEquipmentType.ReeferVan53,
                Brand = "Great Dane",
                ModelYear = "2025",
                SerialNumber = "1GRAN5328SA441902",
                LicensePlate = "77-RA-2B",
                SctPermitNumber = "SCT-REF-2025-442",
                AxleCount = 2,
                TireCount = 8,
                SuspensionType = "Neumática Vantraax",
                MinimumTireTreadDepthMm = 7.0m,
                HasReeferUnit = true,
                ReeferBrand = ReeferBrandType.Carrier,
                ReeferModel = "Vector 8500 MT",
                ReeferSerialNumber = "CARR-VEC-998231",
                ReeferEngineHours = 320,
                TargetSetPointTemperatureCelsius = -18.0m,
                LastReeferCalibrationDateUtc = DateTime.UtcNow.AddDays(-15),
                CurrentKilometers = 9200,
                NextScheduledMaintenanceKm = 15000,
                NextScheduledReeferServiceHours = 500,
                CurrentLocationYard = "Patio Cross-Dock Nuevo Laredo",
                OwnershipType = "Flota Propia",
                IsAvailableForDispatch = true,
                Status = TowingEquipmentStatus.ActiveAvailable,
                SecurityDigitalSealSha256 = "VTXSEC-MTTO-4B5C6D7E8F9A0B1C2D3E4F5A6B7C8D9E0F1A2B3C4D5E6F7A8B9C0D1E2F3A4B5C",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "DATA_SEEDER"
            };

            var dolly1 = new TowingEquipment
            {
                CompanyId = 1,
                EquipmentCode = "DOL-0101",
                EquipmentType = TowingEquipmentType.DollyTandemAxle,
                Brand = "Gallegos",
                ModelYear = "2023",
                SerialNumber = "3GALD2203PA881273",
                LicensePlate = "99-DL-3C",
                SctPermitNumber = "SCT-DOL-2023-118",
                AxleCount = 2,
                TireCount = 8,
                SuspensionType = "Mecánica Balancín",
                MinimumTireTreadDepthMm = 6.0m,
                HasReeferUnit = false,
                CurrentKilometers = 45000,
                NextScheduledMaintenanceKm = 60000,
                CurrentLocationYard = "Patio Central Monterrey",
                OwnershipType = "Flota Propia",
                IsAvailableForDispatch = true,
                Status = TowingEquipmentStatus.ActiveAvailable,
                SecurityDigitalSealSha256 = "STD-MTTO-DOL-99887766554433221100AABBCC",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "DATA_SEEDER"
            };

            _context.TowingEquipments.AddRange(remolque1, towingReefer1, dolly1);
        }


        if (!await _context.BulkFuelStorageTanks.AnyAsync(cancellationToken))
        {
            var tankMty = new BulkFuelStorageTank
            {
                CompanyId = 1,
                TankCode = "TNK-MTY-01",
                TankName = "Tanque Diésel Principal Patio Monterrey",
                YardLocation = "Patio Monterrey Central",
                FuelType = "DieselUba",
                NominalCapacityLiters = 60000.0m,
                SafeOperationalCapacityLiters = 57000.0m,
                CurrentVolumeLiters = 42500.0m,
                CurrentVolumeCompensated15CLiters = 42350.0m,
                CurrentWaterLevelMm = 2.0m,
                CurrentTemperatureCelsius = 18.0m,
                CriticalLowLevelThresholdLiters = 9000.0m,
                HighLevelAlarmThresholdLiters = 54000.0m,
                HasVeederRootTelemetryProbe = true,
                TelemetryProbeModel = "VeederRoot_TLS450Plus",
                TelemetryProbeSerialNumber = "VR-TLS450-MTY-9912",
                LastAforoCalibrationDateUtc = DateTime.UtcNow.AddDays(-60),
                AforoCertificateFolio = "AFO-NOM005-2026-081",
                Status = "Operational",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "DATA_SEEDER"
            };

            var tankSlt = new BulkFuelStorageTank
            {
                CompanyId = 2,
                TankCode = "TNK-SLT-01",
                TankName = "Tanque Diésel Patio Saltillo Seguridad",
                YardLocation = "Patio Saltillo Derramadero",
                FuelType = "DieselUba",
                NominalCapacityLiters = 40000.0m,
                SafeOperationalCapacityLiters = 38000.0m,
                CurrentVolumeLiters = 28000.0m,
                CurrentVolumeCompensated15CLiters = 27920.0m,
                CurrentWaterLevelMm = 1.0m,
                CurrentTemperatureCelsius = 16.5m,
                CriticalLowLevelThresholdLiters = 10000.0m,
                HighLevelAlarmThresholdLiters = 36000.0m,
                HasVeederRootTelemetryProbe = true,
                TelemetryProbeModel = "VeederRoot_TLS450Plus",
                TelemetryProbeSerialNumber = "VR-TLS450-SLT-4402",
                LastAforoCalibrationDateUtc = DateTime.UtcNow.AddDays(-30),
                AforoCertificateFolio = "AFO-VTXSEC-2026-044",
                Status = "Operational",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "DATA_SEEDER"
            };

            _context.BulkFuelStorageTanks.AddRange(tankMty, tankSlt);
            await _context.SaveChangesAsync(cancellationToken);

            var pump1 = new FuelDispensaryPump
            {
                CompanyId = 1,
                StorageTankId = tankMty.Id,
                TankCode = tankMty.TankCode,
                DispensaryCode = "DSP-MTY-01A",
                DispensaryName = "Dispensario Alto Flujo Bahía 1 - Manguera A",
                BrandModel = "Wayne Helix 5000 High-Flow",
                PumpSerialNumber = "WYN-HLX-90021A",
                CurrentMechanicalTotalizerLiters = 1250000.0m,
                CurrentElectronicTotalizerLiters = 1250000.0m,
                FlowRateLitersPerMinute = 120.0m,
                LastProverCalibrationDateUtc = DateTime.UtcNow.AddDays(-45),
                CalibrationCertificateFolio = "UV-PROFECO-2026-118",
                VolumetricErrorPercentage = 0.05m,
                CalibrationLeadSealFolio = "SEAL-LEAD-882194",
                IsNom005Certified = true,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "DATA_SEEDER"
            };

            var pump2 = new FuelDispensaryPump
            {
                CompanyId = 2,
                StorageTankId = tankSlt.Id,
                TankCode = tankSlt.TankCode,
                DispensaryCode = "DSP-SLT-01A",
                DispensaryName = "Dispensario Certificado Seguridad Bahía 1",
                BrandModel = "Gilbarco Encore 700 S",
                PumpSerialNumber = "GLB-ENC-77033S",
                CurrentMechanicalTotalizerLiters = 820000.0m,
                CurrentElectronicTotalizerLiters = 820000.0m,
                FlowRateLitersPerMinute = 110.0m,
                LastProverCalibrationDateUtc = DateTime.UtcNow.AddDays(-20),
                CalibrationCertificateFolio = "UV-VTXSEC-2026-092",
                VolumetricErrorPercentage = 0.02m,
                CalibrationLeadSealFolio = "SEAL-LEAD-773301",
                IsNom005Certified = true,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "DATA_SEEDER"
            };

            _context.FuelDispensaryPumps.AddRange(pump1, pump2);
        }


        await _context.SaveChangesAsync(cancellationToken);

        await ResyncMasterSequencesAsync(cancellationToken);


        if (_context.Database.IsNpgsql())
        {
            try
            {
                var sqlSync = @"DO $$
DECLARE
    r RECORD;
BEGIN
    FOR r IN (
        SELECT c.relname AS seq_name,
               n.nspname AS schema_name,
               t.relname AS table_name,
               a.attname AS column_name
        FROM pg_class c
        JOIN pg_namespace n ON n.oid = c.relnamespace
        JOIN pg_depend d ON d.objid = c.oid
        JOIN pg_class t ON t.oid = d.refobjid
        JOIN pg_attribute a ON a.attrelid = t.oid AND a.attnum = d.refobjsubid
        WHERE c.relkind = 'S'
    ) LOOP
        EXECUTE format('SELECT setval(''%I.%I'', coalesce((SELECT max(%I) FROM %I.%I), 1))',
                       r.schema_name, r.seq_name, r.column_name, r.schema_name, r.table_name);
    END LOOP;
END $$;";
                await _context.Database.ExecuteSqlRawAsync(sqlSync, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "No se pudieron sincronizar automáticamente las secuencias de PostgreSQL.");
            }
        }


        _logger.LogInformation("Siembra de datos de demostración completada exitosamente.");
    }
}
