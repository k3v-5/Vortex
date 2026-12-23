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
    private async Task SeedDemoPart22Async(CancellationToken cancellationToken)
    {

        var tnk1 = new FuelStorageTank
        {
            Id = 1,
            CompanyId = 1,
            TankCode = "TNK-MTY-01",
            TankName = "Tanque Principal Diésel UBA Patio Monterrey",
            YardLocationId = 1,
            YardLocationName = "Patio Central Monterrey",
            FuelType = "DIESEL_AUTOMOTRIZ_UBA",
            TotalCapacityLiters = 60000.0m,
            CurrentVolumeLiters = 42500.0m,
            SafetyMinimumLiters = 10000.0m,
            ProbeTelemetryModel = "VEEDER_ROOT_TLS450PLUS",
            CurrentTemperatureCelsius = 22.4m,
            WaterHeightMm = 1.2m,
            LastTelemetrySyncUtc = nowUtc,
            ProfecoCalibrationCertificateFolio = "PROFECO-NOM005-2025-883",
            ProfecoCalibrationExpiryDateUtc = nowUtc.AddMonths(10),
            Status = "ACTIVO"
        };

        var tnk2 = new FuelStorageTank
        {
            Id = 2,
            CompanyId = 1,
            TankCode = "TNK-MTY-02",
            TankName = "Tanque Urea Líquida Automotriz (DEF / AdBlue)",
            YardLocationId = 1,
            YardLocationName = "Patio Central Monterrey",
            FuelType = "UREA_DEF",
            TotalCapacityLiters = 15000.0m,
            CurrentVolumeLiters = 11200.0m,
            SafetyMinimumLiters = 3000.0m,
            ProbeTelemetryModel = "INCON_TS550",
            CurrentTemperatureCelsius = 20.1m,
            WaterHeightMm = 0.0m,
            LastTelemetrySyncUtc = nowUtc,
            ProfecoCalibrationCertificateFolio = "PROFECO-NOM005-2025-884",
            ProfecoCalibrationExpiryDateUtc = nowUtc.AddMonths(10),
            Status = "ACTIVO"
        };

        var tnk3 = new FuelStorageTank
        {
            Id = 3,
            CompanyId = 2,
            TankCode = "TNK-NLD-01",
            TankName = "Tanque Diésel Eficiencia Patio Nuevo Laredo",
            YardLocationId = 2,
            YardLocationName = "Terminal Transfronteriza Nuevo Laredo",
            FuelType = "DIESEL_AUTOMOTRIZ_UBA",
            TotalCapacityLiters = 50000.0m,
            CurrentVolumeLiters = 36800.0m,
            SafetyMinimumLiters = 8000.0m,
            ProbeTelemetryModel = "VEEDER_ROOT_TLS450PLUS",
            CurrentTemperatureCelsius = 24.5m,
            WaterHeightMm = 0.5m,
            LastTelemetrySyncUtc = nowUtc,
            ProfecoCalibrationCertificateFolio = "PROFECO-NOM005-2025-912",
            ProfecoCalibrationExpiryDateUtc = nowUtc.AddMonths(14),
            Status = "ACTIVO"
        };

        _context.FuelStorageTanks.AddRange(tnk1, tnk2, tnk3);


        var ref1 = new YardTankRefill
        {
            Id = 1,
            CompanyId = 1,
            RefillFolio = "REFILL-2026-001",
            TankId = 1,
            TankCode = "TNK-MTY-01",
            VendorId = 1,
            VendorName = "Combustibles del Norte S.A. de C.V.",
            VendorRfc = "CNO850912KL1",
            InvoiceFolio = "FACT-DIESEL-8901",
            InvoiceUuid = "B7A1C2D3-E4F5-6789-0123-456789ABCDEF",
            DeliveryPipaPlate = "54-AA-8B",
            DeliveryPipaEconomicNumber = "PIPA-20",
            PipaDriverName = "Jorge Mendoza",
            GrossWeightKg = 48500.0m,
            TareWeightKg = 14650.0m,
            FuelDensityCalculated = 0.8462m,
            LitersInvoiced = 40000.0m,
            LitersBeforeRefill = 2580.0m,
            LitersAfterRefill = 42500.0m,
            UnitPriceNet = 23.45m,
            Subtotal = 938000.0m,
            IepsAmount = 248000.0m,
            IvaAmount = 150080.0m,
            TotalAmount = 1336080.0m,
            Status = "CONFIRMADO_INVENTARIO",
            ObservationNotes = "Descarga conforme dentro de margen de merma de evaporación 0.20%."
        };

        var ref2 = new YardTankRefill
        {
            Id = 2,
            CompanyId = 1,
            RefillFolio = "REFILL-2026-002",
            TankId = 1,
            TankCode = "TNK-MTY-01",
            VendorId = 1,
            VendorName = "Combustibles del Norte S.A. de C.V.",
            VendorRfc = "CNO850912KL1",
            InvoiceFolio = "FACT-DIESEL-8945",
            InvoiceUuid = "C8B2D3E4-F506-7890-1234-567890BCDEF1",
            DeliveryPipaPlate = "62-BC-9C",
            DeliveryPipaEconomicNumber = "PIPA-34",
            PipaDriverName = "Roberto Garza",
            GrossWeightKg = 43200.0m,
            TareWeightKg = 14200.0m,
            FuelDensityCalculated = 0.8450m,
            LitersInvoiced = 35000.0m,
            LitersBeforeRefill = 10000.0m,
            LitersAfterRefill = 44700.0m,
            UnitPriceNet = 23.45m,
            Subtotal = 820750.0m,
            IepsAmount = 217000.0m,
            IvaAmount = 131320.0m,
            TotalAmount = 1169070.0m,
            Status = "OBSERVADO_FALTANTE",
            ObservationNotes = "Faltante físico de 300 L (0.85%). Excede margen de tolerancia. Se emite solicitud de nota de crédito."
        };

        _context.YardTankRefills.AddRange(ref1, ref2);


        var disp1 = new FuelDispenserTransaction
        {
            Id = 1,
            CompanyId = 1,
            TransactionFolio = "DISP-202604-001",
            TankId = 1,
            TankCode = "TNK-MTY-01",
            DispenserHoseCode = "BOMBA-01-MANG-A",
            UnitId = 1,
            EconomicNumber = "TR-101",
            OperatorId = 1,
            OperatorName = "Juan Pérez López",
            RfidCardNumber = "RFID-CARD-8891",
            TransactionDateUtc = nowUtc.AddHours(-12),
            OdometerKm = 125400.0m,
            EcmOdometerKm = 125395.0m,
            LitersDispensed = 450.0m,
            UnitCostPrice = 23.45m,
            PreviousOdometerKm = 124240.0m,
            EfficiencyStatus = "NORMAL",
            PhotoEvidenceUrl = "https://cdn.vortex.com/evidence/disp-001.jpg"
        };

        var disp2 = new FuelDispenserTransaction
        {
            Id = 2,
            CompanyId = 1,
            TransactionFolio = "DISP-202604-002",
            TankId = 1,
            TankCode = "TNK-MTY-01",
            DispenserHoseCode = "BOMBA-01-MANG-B",
            UnitId = 2,
            EconomicNumber = "TR-102",
            OperatorId = 2,
            OperatorName = "Roberto Gómez",
            RfidCardNumber = "RFID-CARD-8892",
            TransactionDateUtc = nowUtc.AddHours(-6),
            OdometerKm = 210800.0m,
            EcmOdometerKm = 210680.0m,
            LitersDispensed = 520.0m,
            UnitCostPrice = 23.45m,
            PreviousOdometerKm = 209700.0m,
            EfficiencyStatus = "BAJO_RENDIMIENTO_ALERTA",
            PhotoEvidenceUrl = "https://cdn.vortex.com/evidence/disp-002.jpg"
        };

        var disp3 = new FuelDispenserTransaction
        {
            Id = 3,
            CompanyId = 2,
            TransactionFolio = "DISP-202604-003",
            TankId = 3,
            TankCode = "TNK-NLD-01",
            DispenserHoseCode = "BOMBA-NLD-01",
            UnitId = 3,
            EconomicNumber = "TR-201",
            OperatorId = 3,
            OperatorName = "Guillermo Treviño",
            RfidCardNumber = "RFID-FAST-1092",
            TransactionDateUtc = nowUtc.AddHours(-2),
            OdometerKm = 88900.0m,
            EcmOdometerKm = 88898.0m,
            LitersDispensed = 380.0m,
            UnitCostPrice = 23.45m,
            PreviousOdometerKm = 87830.0m,
            EfficiencyStatus = "NORMAL",
            PhotoEvidenceUrl = "https://cdn.vortex.com/evidence/disp-003.jpg"
        };

        _context.FuelDispenserTransactions.AddRange(disp1, disp2, disp3);


        var vch1 = new RouteFuelVoucher
        {
            Id = 1,
            CompanyId = 1,
            VoucherFolio = "VALE-EXT-2026-0089",
            TripAssignmentFolio = "ASG-2026-001",
            UnitId = 1,
            EconomicNumber = "TR-101",
            OperatorId = 1,
            OperatorName = "Juan Pérez López",
            ExternalStationId = 1,
            StationName = "OXXO Gas Matehuala Km 180",
            StationBrandCode = "OXXO_GAS",
            LocationDescription = "Carretera Federal 57 Matehuala km 180",
            AuthorizedLiters = 300.0m,
            MaxAuthorizedAmount = 7500.0m,
            FuelType = "DIESEL_UBA",
            VoucherAuthCode = "948211",
            CardFolio = "EFECTIVALE-5541",
            Status = "DESPACHADO_CONFIRMADO",
            ConfirmedLiters = 298.5m,
            ConfirmedUnitPrice = 24.10m,
            ConfirmedTotalAmount = 7193.85m,
            ConfirmedAtUtc = nowUtc.AddHours(-4),
            ConfirmedInvoiceFolio = "OGAS-MAT-9921",
            ConfirmedInvoiceUuid = "E9C3F405-A617-8901-2345-678901CDEF23"
        };

        var vch2 = new RouteFuelVoucher
        {
            Id = 2,
            CompanyId = 1,
            VoucherFolio = "VALE-EXT-2026-0090",
            TripAssignmentFolio = "ASG-2026-002",
            UnitId = 2,
            EconomicNumber = "TR-102",
            OperatorId = 2,
            OperatorName = "Roberto Gómez",
            ExternalStationId = 2,
            StationName = "BP San Luis Potosí Libramiento",
            StationBrandCode = "BP",
            LocationDescription = "Libramiento Oriente SLP km 12",
            AuthorizedLiters = 400.0m,
            MaxAuthorizedAmount = 10000.0m,
            FuelType = "DIESEL_UBA",
            VoucherAuthCode = "319082",
            CardFolio = "EFECTIVALE-5542",
            Status = "EMITIDO"
        };

        _context.RouteFuelVouchers.AddRange(vch1, vch2);


        var recFuel1 = new FuelInvoiceReconciliationRecord
        {
            Id = 1,
            CompanyId = 1,
            ReconciliationFolio = "CONC-FUEL-2026-03",
            VendorId = 1,
            VendorName = "OXXO Gas Servicios del Centro",
            PeriodStartDateUtc = nowUtc.AddDays(-30),
            PeriodEndDateUtc = nowUtc.AddDays(-1),
            TotalVouchersCount = 8,
            TotalInvoicedLiters = 2400.0m,
            TotalVoucherLiters = 2400.0m,
            TotalInvoicedAmount = 57840.0m,
            TotalVoucherAmount = 57840.0m,
            ReconciliationStatus = "CONCILIADO_EXACTO",
            ResolutionNotes = "Conciliación mensual exacta al centavo. Aprobado para programación de pago en Cuentas por Pagar."
        };

        _context.FuelInvoiceReconciliationRecords.Add(recFuel1);
    }
}
