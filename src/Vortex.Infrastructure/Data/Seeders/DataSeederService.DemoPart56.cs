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
    private async Task SeedDemoPart56Async(CancellationToken cancellationToken)
    {

        if (!await _context.TransferCustomsCrossings.AnyAsync(cancellationToken))
        {
            var cruz1 = new TransferCustomsCrossing
            {
                CompanyId = 1,
                Folio = "TRANS-2026-00001",
                AssignmentOrderId = 101,
                CustomerId = 1,
                CustomerName = "Ternium México SA de CV",
                IsCompanyOwnedVehicle = true,
                TractorUnitId = 1,
                TractorUnitCode = "TR-01",
                Trailer1Id = 1,
                Trailer1Code = "REM-101",
                TransferDriverId = 1,
                TransferDriverFullName = "Juan Pérez García",
                DriverGafeteUnico = "GUT-NL-2026-0012",
                DriverFastCardId = "FAST-USA-771199",
                CrossingType = TransferCrossingType.ExportacionMexUsa,
                CustomsBridgeName = "Puente del Comercio Mundial (Nuevo Laredo / Laredo TX)",
                CustomsPortCode = "240",
                OriginLocation = "Patio Central Nuevo Laredo MX",
                DestinationLocation = "Bodega Laredo Texas USA",
                DodaQrBarcode = "DODA|240|26|24|3456|7001234|TERNIUM|20261014",
                MexicanCustomsPedimentoNumber = "26-24-3456-7001234",
                UsCustomsEntryNumber = "CBP-7501-11223344",
                SecuritySealNumber = "SEAL-ISO-009988",
                CrossingCost = 250.00m,
                Currency = "USD",
                ScheduledCrossingDateUtc = DateTime.UtcNow.AddHours(-6),
                ActualDepartureUtc = DateTime.UtcNow.AddHours(-5),
                ActualBridgeCrossingUtc = DateTime.UtcNow.AddHours(-4),
                ActualDeliveryUtc = DateTime.UtcNow.AddHours(-2),
                Status = TransferCrossingStatus.CruzoCompletado,
                SatInspectionResult = SatCustomsInspectionResult.VerdeDesaduanamientoLibre,
                CbpInspectionStatus = CbpInspectionStatus.ClearedDirect,
                DigitalSignatureHash = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855",
                Notes = "Cruce de exportación exitoso sin demoras en garita",
                CreatedBy = "DATA_SEEDER"
            };

            var cruz2 = new TransferCustomsCrossing
            {
                CompanyId = 1,
                Folio = "TRANS-2026-00002",
                AssignmentOrderId = 102,
                CustomerId = 2,
                CustomerName = "Caterpillar México S de RL",
                IsCompanyOwnedVehicle = true,
                TractorUnitId = 2,
                TractorUnitCode = "TR-02",
                Trailer1Id = 2,
                Trailer1Code = "REM-102",
                TransferDriverId = 2,
                TransferDriverFullName = "Carlos Gómez Ruiz",
                DriverGafeteUnico = "GUT-NL-2026-0044",
                DriverFastCardId = "FAST-USA-882200",
                CrossingType = TransferCrossingType.ImportacionUsaMex,
                CustomsBridgeName = "Puente Colombia - Solidaridad (Anáhuac NL / Laredo TX)",
                CustomsPortCode = "240",
                OriginLocation = "Terminal Intermodal Laredo USA",
                DestinationLocation = "Patio Fronterizo Colombia NL",
                DodaQrBarcode = "DODA|240|26|24|3456|7001235|CAT|20261014",
                MexicanCustomsPedimentoNumber = "26-24-3456-7001235",
                SecuritySealNumber = "SEAL-ISO-009989",
                CrossingCost = 260.00m,
                Currency = "USD",
                ScheduledCrossingDateUtc = DateTime.UtcNow.AddHours(-2),
                ActualDepartureUtc = DateTime.UtcNow.AddHours(-1),
                Status = TransferCrossingStatus.EnTransitoPuente,
                SatInspectionResult = SatCustomsInspectionResult.PendienteModulacion,
                CbpInspectionStatus = CbpInspectionStatus.ClearedDirect,
                Notes = "En tránsito sobre puente internacional Colombia",
                CreatedBy = "DATA_SEEDER"
            };

            var cruz3 = new TransferCustomsCrossing
            {
                CompanyId = 2,
                Folio = "TRANS-2026-00003",
                AssignmentOrderId = 201,
                CustomerId = 3,
                CustomerName = "HEB Grocery Company LP",
                IsCompanyOwnedVehicle = true,
                TractorUnitId = 21,
                TractorUnitCode = "TR-201",
                Trailer1Id = 31,
                Trailer1Code = "REEF-201",
                TransferDriverId = 11,
                TransferDriverFullName = "Roberto Sánchez Mendoza",
                DriverGafeteUnico = "GUT-ANAM-2026-9901",
                DriverFastCardId = "FAST-987654321",
                CrossingType = TransferCrossingType.ExportacionMexUsa,
                CustomsBridgeName = "Puente del Comercio Mundial (Nuevo Laredo / Laredo TX)",
                CustomsPortCode = "240",
                OriginLocation = "Patio Cadena de Frío Nuevo Laredo MX",
                DestinationLocation = "HEB Distribution Center San Antonio TX",
                DodaQrBarcode = "DODA|240|26|24|9988|8822119|HEB|20261014",
                MexicanCustomsPedimentoNumber = "26-24-9988-8822119",
                UsCustomsEntryNumber = "CBP-7501-99887766",
                SecuritySealNumber = "SEAL-VTXSEC-HIGH-991188",
                CrossingCost = 320.00m,
                Currency = "USD",
                ScheduledCrossingDateUtc = DateTime.UtcNow.AddMinutes(-45),
                ActualDepartureUtc = DateTime.UtcNow.AddMinutes(-40),
                ActualBridgeCrossingUtc = DateTime.UtcNow.AddMinutes(-20),
                Status = TransferCrossingStatus.EnInspeccionAduanal,
                SatInspectionResult = SatCustomsInspectionResult.VerdeDesaduanamientoLibre,
                CbpInspectionStatus = CbpInspectionStatus.SecondaryNonIntrusiveScan,
                DigitalSignatureHash = "f2d81a260dea8a100dd517984e53c56a7523d46940c036eb37ad169e5ec2f6e8",
                Notes = "Carga perecedera refrigerada a -18°C con sello Seguridad de alta seguridad",
                CreatedBy = "DATA_SEEDER"
            };

            _context.TransferCustomsCrossings.AddRange(cruz1, cruz2, cruz3);
            await _context.SaveChangesAsync(cancellationToken);

            var f59Cp1 = new TransferCustomsCrossingCheckpoint
            {
                CompanyId = 1,
                TransferCrossingId = cruz1.Id,
                CheckpointStage = "SalidaPatioOrigen",
                TimestampUtc = DateTime.UtcNow.AddHours(-5),
                LocationName = "Patio Central Nuevo Laredo",
                BridgeWaitTimeMinutes = 0,
                SatResult = SatCustomsInspectionResult.PendienteModulacion,
                CbpResult = CbpInspectionStatus.NoAplica,
                Observations = "Despacho autorizado e inspección física de unidad completa",
                ReportedByUser = "DESPACHADOR_E1",
                CreatedBy = "DATA_SEEDER"
            };

            var f59Cp2 = new TransferCustomsCrossingCheckpoint
            {
                CompanyId = 1,
                TransferCrossingId = cruz1.Id,
                CheckpointStage = "ModulacionSATSemaforo",
                TimestampUtc = DateTime.UtcNow.AddHours(-4),
                LocationName = "Garita Fiscal Aduana Nuevo Laredo",
                BridgeWaitTimeMinutes = 35,
                SatResult = SatCustomsInspectionResult.VerdeDesaduanamientoLibre,
                CbpResult = CbpInspectionStatus.PendienteInspeccion,
                Observations = "Lectura DODA exitosa, semáforo fiscal en Verde (Desaduanamiento libre)",
                ReportedByUser = "OPERADOR_TRANSFER_01",
                CreatedBy = "DATA_SEEDER"
            };

            var f59Cp3 = new TransferCustomsCrossingCheckpoint
            {
                CompanyId = 2,
                TransferCrossingId = cruz3.Id,
                CheckpointStage = "InspeccionCBPGaritaUsa",
                TimestampUtc = DateTime.UtcNow.AddMinutes(-15),
                LocationName = "CBP World Trade Bridge Inspection Station Laredo TX",
                BridgeWaitTimeMinutes = 20,
                SatResult = SatCustomsInspectionResult.VerdeDesaduanamientoLibre,
                CbpResult = CbpInspectionStatus.SecondaryNonIntrusiveScan,
                Observations = "Canalizado a escaneo de rayos Gamma NII por protocolo aleatorio de cadena de frío",
                ReportedByUser = "SUPERVISOR_TRAFICO_E2",
                CreatedBy = "DATA_SEEDER"
            };

            _context.TransferCustomsCrossingCheckpoints.AddRange(f59Cp1, f59Cp2, f59Cp3);

            var tar1 = new BridgeCrossingTariff
            {
                CompanyId = 1,
                CustomsBridgeName = "Puente del Comercio Mundial (Nuevo Laredo / Laredo TX)",
                ServiceType = ManeuverServiceType.CruceTransferOrdinario,
                BaseAmount = 250.00m,
                VatPercentage = 16.0m,
                VatAmount = 40.00m,
                VatRetentionPercentage = 4.0m,
                VatRetentionAmount = 10.00m,
                TotalAmount = 280.00m,
                Currency = "USD",
                BillableToCustomer = true,
                IsActive = true,
                Notes = "Tarifa estándar de cruce transfer para tracto propio o permisionario",
                CreatedBy = "DATA_SEEDER"
            };

            var tar2 = new BridgeCrossingTariff
            {
                CompanyId = 1,
                CustomsBridgeName = "Puente del Comercio Mundial (Nuevo Laredo / Laredo TX)",
                ServiceType = ManeuverServiceType.ManiobraRampaAduanal,
                BaseAmount = 1200.00m,
                VatPercentage = 16.0m,
                VatAmount = 192.00m,
                VatRetentionPercentage = 4.0m,
                VatRetentionAmount = 48.00m,
                TotalAmount = 1344.00m,
                Currency = "MXN",
                BillableToCustomer = true,
                IsActive = true,
                Notes = "Maniobra de rampa por inspección aduanal",
                CreatedBy = "DATA_SEEDER"
            };

            var tar3 = new BridgeCrossingTariff
            {
                CompanyId = 2,
                CustomsBridgeName = "Puente del Comercio Mundial (Nuevo Laredo / Laredo TX)",
                ServiceType = ManeuverServiceType.CruceTransferReefer,
                BaseAmount = 320.00m,
                VatPercentage = 16.0m,
                VatAmount = 51.20m,
                VatRetentionPercentage = 4.0m,
                VatRetentionAmount = 12.80m,
                TotalAmount = 358.40m,
                Currency = "USD",
                BillableToCustomer = true,
                IsActive = true,
                Notes = "Cruce de exportación refrigerada con protocolo Seguridad y FAST",
                CreatedBy = "DATA_SEEDER"
            };

            var tar4 = new BridgeCrossingTariff
            {
                CompanyId = 2,
                CustomsBridgeName = "Puente del Comercio Mundial (Nuevo Laredo / Laredo TX)",
                ServiceType = ManeuverServiceType.MovimientoEnFalsoDryRun,
                BaseAmount = 180.00m,
                VatPercentage = 16.0m,
                VatAmount = 28.80m,
                VatRetentionPercentage = 4.0m,
                VatRetentionAmount = 7.20m,
                TotalAmount = 201.60m,
                Currency = "USD",
                BillableToCustomer = true,
                IsActive = true,
                Notes = "Cargo por movimiento en falso (Dry Run) al 100% de política",
                CreatedBy = "DATA_SEEDER"
            };

            _context.BridgeCrossingTariffs.AddRange(tar1, tar2, tar3, tar4);

            var vale1 = new CustomsManeuverVoucher
            {
                CompanyId = 1,
                Folio = "VALE-2026-00001",
                ProviderId = 1,
                ProviderName = "Maniobras y Enlaces Fronterizos SA de CV",
                AssignmentOrderId = 101,
                TransferCrossingId = cruz1.Id,
                TractorUnitId = 1,
                TractorUnitCode = "TR-01",
                OperatorId = 1,
                OperatorFullName = "Juan Pérez García",
                ServiceType = ManeuverServiceType.ManiobraRampaAduanal,
                IssueDateUtc = DateTime.UtcNow.AddDays(-2),
                Subtotal = 1500.00m,
                VatPercentage = 16.0m,
                VatAmount = 240.00m,
                VatRetentionPercentage = 4.0m,
                VatRetentionAmount = 60.00m,
                TotalAmount = 1680.00m,
                Currency = "MXN",
                Status = ManeuverVoucherStatus.Autorizado,
                AuthorizedBy = "JEFE_PATIO_E1",
                AuthorizedAtUtc = DateTime.UtcNow.AddDays(-2),
                QrCodePayload = "VALE|VALE-2026-00001|1|1680.00|MXN|20261012120000",
                DigitalSignatureHash = "1a2b3c4d5e6f708192a3b4c5d6e7f809123456789abcdef0123456789abcdef0",
                Notes = "Maniobra de apertura de sellos y rampa para inspección fiscal",
                CreatedBy = "DATA_SEEDER"
            };

            var vale2 = new CustomsManeuverVoucher
            {
                CompanyId = 2,
                Folio = "VALE-2026-00002",
                ProviderId = 2,
                ProviderName = "Transfer & Logistics Frontera Norte SA de CV",
                AssignmentOrderId = 201,
                TransferCrossingId = cruz3.Id,
                TractorUnitId = 21,
                TractorUnitCode = "TR-201",
                OperatorId = 11,
                OperatorFullName = "Roberto Sánchez Mendoza",
                ServiceType = ManeuverServiceType.DesengancheEngancheDropHook,
                IssueDateUtc = DateTime.UtcNow.AddDays(-1),
                Subtotal = 1800.00m,
                VatPercentage = 16.0m,
                VatAmount = 288.00m,
                VatRetentionPercentage = 4.0m,
                VatRetentionAmount = 72.00m,
                TotalAmount = 2016.00m,
                Currency = "MXN",
                Status = ManeuverVoucherStatus.ConciliadoFactura,
                AuthorizedBy = "DIRECTOR_LOGISTICA_E2",
                AuthorizedAtUtc = DateTime.UtcNow.AddDays(-1),
                QrCodePayload = "VALE|VALE-2026-00002|2|2016.00|MXN|20261013143000",
                DigitalSignatureHash = "9f8e7d6c5b4a39281716253445566778899aabbccddeeff00112233445566778",
                Notes = "Drop & Hook en patio refrigerado de Laredo Texas",
                CreatedBy = "DATA_SEEDER"
            };

            _context.CustomsManeuverVouchers.AddRange(vale1, vale2);
            await _context.SaveChangesAsync(cancellationToken);

            var conc1 = new ManeuverVoucherReconciliation
            {
                CompanyId = 2,
                Folio = "CONC-MAN-2026-00001",
                ProviderId = 2,
                ProviderName = "Transfer & Logistics Frontera Norte SA de CV",
                ProviderRfc = "TLF080915XYZ",
                InvoiceUuid = "d4b8e21a-4567-4890-a123-bcdef0123456",
                InvoiceFolio = "FAC-9912",
                InvoiceDateUtc = DateTime.UtcNow.AddDays(-1),
                InvoiceTotalAmount = 2016.00m,
                ManeuverVoucherId = vale2.Id,
                ManeuverVoucherFolio = vale2.Folio,
                VoucherTotalAmount = 2016.00m,
                DiscrepancyAmount = 0.00m,
                Status = VoucherReconciliationStatus.ConciliadoConforme,
                ReconciliationDateUtc = DateTime.UtcNow,
                ReconciledBy = "CONTRALORIA_E2",
                CxPPaymentReference = "PROG-PAGO-CXP-2026-4412",
                Notes = "Conciliación conforme 100% sin discrepancias",
                DigitalSignatureHash = "bb88aa7766554433221100ffeeddccbbaa99887766554433221100ffeeddccbb",
                CreatedBy = "DATA_SEEDER"
            };

            _context.ManeuverVoucherReconciliations.Add(conc1);
        }
    }
}
