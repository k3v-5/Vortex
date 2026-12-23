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
    private async Task SeedDemoPart58Async(CancellationToken cancellationToken)
    {
        if (_context.CustomerFreightOrders.Local.Count >= 3 || !await _context.CustomerFreightOrders.AnyAsync(cancellationToken))
        {
            var fo4 = new CustomerFreightOrder
            {
                CompanyId = 2,
                Folio = "PED-2026-00004",
                BookingReference = "BKG-RAI-9901",
                CustomerId = 201,
                CustomerName = "General Motors de México S de RL de CV",
                CustomerPurchaseOrder = "GM-PO-2026-8812",
                CommercialAgreementCode = "CONV-AUTO-GM",
                CommercialAgreementName = "Convenio Automotriz Binacional Just-in-Time",
                Status = FreightOrderStatus.ConfirmadoPendienteAsignar,
                CargoType = FreightCargoType.AutomotrizPartes,
                OrderDateUtc = DateTime.UtcNow.AddDays(-2),
                ScheduledLoadingDateUtc = DateTime.UtcNow.AddDays(1),
                EstimatedDeliveryDateUtc = DateTime.UtcNow.AddDays(2),
                OriginLocationName = "Complejo Ramos Arizpe Coahuila",
                OriginAddress = "Carretera Monterrey-Saltillo Km 14",
                DestinationLocationName = "Assembly Plant Arlington TX",
                DestinationAddress = "2525 E Abram St, Arlington TX",
                TotalWeightKg = 19500.0m,
                TotalPieces = 640,
                EstimatedKm = 690.0m,
                IsFullTrip = true,
                FreightRateAmount = 58000.00m,
                VatPercentage = 16.0m,
                VatAmount = 9280.00m,
                VatRetentionPercentage = 4.0m,
                VatRetentionAmount = 2320.00m,
                TotalAmount = 64960.00m,
                Currency = "MXN",
                Notes = "[Seguridad / FAST] Componentes de motor para ensamble de camionetas Tahoe/Suburban",
                ConfirmationDigitalSealSha256 = "a1b2c3d4e5f6a7b8c9d01234567890abcdef1234567890abcdef1234567890abcdef",
                CreatedBy = "DATA_SEEDER"
            };

            fo4.Products.Add(new FreightOrderItemProduct
            {
                SatProductServiceCode = "25171500",
                Description = "Cabezas de motor maquinadas en aluminio para V8",
                Quantity = 320,
                UnitOfMeasure = "PIEZA",
                SatUnitCode = "H87",
                WeightKg = 9800.0m,
                VolumeM3 = 30.0m,
                PackagingType = FreightOrderPackagingType.TarimaPallet,
                SatPackagingCode = "4G",
                IsHazardousMaterial = false,
                EstimatedValueMxn = 1200000.0m,
                Notes = "Contenedores plásticos retornables con código Datamatrix"
            });

            fo4.Products.Add(new FreightOrderItemProduct
            {
                SatProductServiceCode = "25171600",
                Description = "Cigüeñales forjados de alta precisión para transmisión automática",
                Quantity = 320,
                UnitOfMeasure = "PIEZA",
                SatUnitCode = "H87",
                WeightKg = 9700.0m,
                VolumeM3 = 28.0m,
                PackagingType = FreightOrderPackagingType.TarimaPallet,
                SatPackagingCode = "4G",
                IsHazardousMaterial = false,
                EstimatedValueMxn = 950000.0m,
                Notes = "Inhibidor de corrosión VCI en empaque individual"
            });

            fo4.Charges.Add(new FreightOrderCommercialCharge
            {
                ConceptCode = "FLETE_BASE",
                ConceptDescription = "Flete Binacional Ramos Arizpe a Arlington TX",
                Subtotal = 58000.00m,
                VatPercentage = 16.0m,
                VatAmount = 9280.00m,
                VatRetentionPercentage = 4.0m,
                VatRetentionAmount = 2320.00m,
                TotalAmount = 64960.00m,
                Currency = "MXN",
                BillableToCustomer = true
            });

            var fo5 = new CustomerFreightOrder
            {
                CompanyId = 2,
                Folio = "PED-2026-00005",
                BookingReference = "BKG-RAI-9902",
                CustomerId = 202,
                CustomerName = "BASF Mexicana SA de CV",
                CustomerPurchaseOrder = "PO-BASF-7719",
                CommercialAgreementCode = "CONV-HAZMAT-CHEM",
                CommercialAgreementName = "Convenio Especializado Químicos y HazMat",
                Status = FreightOrderStatus.EnTransito,
                CargoType = FreightCargoType.PeligrosaHazMat,
                OrderDateUtc = DateTime.UtcNow.AddDays(-1),
                ScheduledLoadingDateUtc = DateTime.UtcNow.AddDays(-1),
                EstimatedDeliveryDateUtc = DateTime.UtcNow.AddDays(1),
                OriginLocationName = "Planta Altamira Tamaulipas",
                OriginAddress = "Puerto Industrial Altamira Lote 4",
                DestinationLocationName = "Terminal Laredo TX",
                DestinationAddress = "Mines Road 8820, Laredo TX",
                TotalWeightKg = 21000.0m,
                TotalPieces = 80,
                EstimatedKm = 590.0m,
                IsFullTrip = true,
                FreightRateAmount = 68000.00m,
                VatPercentage = 16.0m,
                VatAmount = 10880.00m,
                VatRetentionPercentage = 4.0m,
                VatRetentionAmount = 2720.00m,
                TotalAmount = 76160.00m,
                Currency = "MXN",
                AssignmentOrderId = 201,
                AssignmentOrderFolio = "ASIG-2026-00201",
                AssignedTractorCode = "TR-201",
                AssignedTrailerCode = "REM-201",
                AssignedDriverFullName = "Roberto Sánchez Mendoza",
                Notes = "[HAZMAT / Seguridad] Resinas sintéticas inflamables. Kit de derrames obligatorio",
                ConfirmationDigitalSealSha256 = "f0e1d2c3b4a596877869504132231405abcdef0123456789abcdef0123456789",
                CreatedBy = "DATA_SEEDER"
            };

            fo5.Products.Add(new FreightOrderItemProduct
            {
                SatProductServiceCode = "12142100",
                Description = "Solución de resina poliéster insaturada líquida",
                Quantity = 80,
                UnitOfMeasure = "TAMBO",
                SatUnitCode = "XBX",
                WeightKg = 21000.0m,
                VolumeM3 = 42.0m,
                PackagingType = FreightOrderPackagingType.TamboBarril,
                SatPackagingCode = "1A1",
                IsHazardousMaterial = true,
                HazMatCode = "UN1866",
                CustomsPedimentoNumber = "26-24-3450-6001234",
                EstimatedValueMxn = 890000.0m,
                Notes = "Líquido inflamable Clase 3 GE III. Cartelera UN1866 en 4 lados"
            });

            fo5.Charges.Add(new FreightOrderCommercialCharge
            {
                ConceptCode = "FLETE_BASE",
                ConceptDescription = "Flete Altamira a Laredo TX con Custodia HazMat",
                Subtotal = 68000.00m,
                VatPercentage = 16.0m,
                VatAmount = 10880.00m,
                VatRetentionPercentage = 4.0m,
                VatRetentionAmount = 2720.00m,
                TotalAmount = 76160.00m,
                Currency = "MXN",
                BillableToCustomer = true
            });

            fo5.Attachments.Add(new FreightOrderAttachment
            {
                DocumentTypeName = "MSDS",
                FileName = "MSDS_UN1866_Resina_BASF.pdf",
                FileExtension = "pdf",
                FileSizeBytes = 345000,
                StorageUrl = "https://vortex-files.s3.amazonaws.com/hazmat/MSDS_UN1866.pdf",
                MimeType = "application/pdf",
                UploadedByUser = "SUPERVISOR_HAZMAT_E2",
                HashSha256 = "5a6b7c8d9e0f1a2b3c4d5e6f7a8b9c0d123456789abcdef0123456789abcdef0"
            });

            _context.CustomerFreightOrders.AddRange(fo4, fo5);
            await _context.SaveChangesAsync(cancellationToken);

            var cloneLog = new FreightOrderCloningLog
            {
                CompanyId = 1,
                SourceFreightOrderId = 1,
                SourceFolio = "PED-2026-00001",
                TargetFreightOrderId = 3,
                TargetFolio = "PED-2026-00003",
                ClonedByUser = "DESPACHADOR_ZACATECAS",
                ClonedAtUtc = DateTime.UtcNow.AddDays(-2),
                TargetScheduledLoadingDateUtc = DateTime.UtcNow.AddDays(2),
                Status = "Exitoso",
                Notes = "Clonación semanal de flete recurrente de cerveza"
            };
            _context.FreightOrderCloningLogs.Add(cloneLog);
        }
    }
}
