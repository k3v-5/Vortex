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
    private async Task SeedDemoPart57Async(CancellationToken cancellationToken)
    {
if (!await _context.CustomerFreightOrders.AnyAsync(cancellationToken))
        {

            var fo1 = new CustomerFreightOrder
            {
                CompanyId = 1,
                Folio = "PED-2026-00001",
                BookingReference = "BKG-TN-8821",
                CustomerId = 101,
                CustomerName = "Cervecería Modelo de México S de RL de CV",
                CustomerPurchaseOrder = "PO-MOD-2026-901",
                CommercialAgreementCode = "CONV-BEV-2026",
                CommercialAgreementName = "Convenio Cervecería Rutas Noreste",
                Status = FreightOrderStatus.ConfirmadoPendienteAsignar,
                CargoType = FreightCargoType.GeneralSeca,
                OrderDateUtc = DateTime.UtcNow.AddDays(-3),
                ScheduledLoadingDateUtc = DateTime.UtcNow.AddDays(1),
                EstimatedDeliveryDateUtc = DateTime.UtcNow.AddDays(2),
                OriginLocationName = "Planta Zacatecas",
                OriginAddress = "Carretera Federal 45 Km 12, Calera Zacatecas",
                DestinationLocationName = "Cedis Monterrey",
                DestinationAddress = "Av. Ruiz Cortines 1200, Guadalupe NL",
                TotalWeightKg = 24500.0m,
                TotalPieces = 1400,
                EstimatedKm = 480.0m,
                IsFullTrip = true,
                FreightRateAmount = 32000.00m,
                VatPercentage = 16.0m,
                VatAmount = 5120.00m,
                VatRetentionPercentage = 4.0m,
                VatRetentionAmount = 1280.00m,
                TotalAmount = 35840.00m,
                Currency = "MXN",
                Notes = "Carga paletizada con film estirable de seguridad",
                ConfirmationDigitalSealSha256 = "d1e2f3a4b5c6d7e8f90123456789abcdef0123456789abcdef0123456789abcdef",
                CreatedBy = "DATA_SEEDER"
            };

            fo1.Products.Add(new FreightOrderItemProduct
            {
                SatProductServiceCode = "50202200",
                Description = "Cerveza clara y oscura en envase no retornable",
                Quantity = 1400,
                UnitOfMeasure = "CAJA",
                SatUnitCode = "XBX",
                WeightKg = 24500.0m,
                VolumeM3 = 45.0m,
                PackagingType = FreightOrderPackagingType.TarimaPallet,
                SatPackagingCode = "4G",
                IsHazardousMaterial = false,
                EstimatedValueMxn = 480000.0m,
                Notes = "Manejo cuidadoso, tarimas flejadas"
            });

            fo1.Charges.Add(new FreightOrderCommercialCharge
            {
                ConceptCode = "FLETE_BASE",
                ConceptDescription = "Flete Terrestre Zacatecas a Monterrey",
                Subtotal = 32000.00m,
                VatPercentage = 16.0m,
                VatAmount = 5120.00m,
                VatRetentionPercentage = 4.0m,
                VatRetentionAmount = 1280.00m,
                TotalAmount = 35840.00m,
                Currency = "MXN",
                BillableToCustomer = true
            });

            fo1.Attachments.Add(new FreightOrderAttachment
            {
                DocumentTypeName = "OrdenCompraCliente",
                FileName = "PO-MOD-2026-901.pdf",
                FileExtension = "pdf",
                FileSizeBytes = 184500,
                StorageUrl = "https://vortex-files.s3.amazonaws.com/orders/PO-MOD-2026-901.pdf",
                MimeType = "application/pdf",
                UploadedByUser = "EJECUTIVO_CUENTA_E1",
                HashSha256 = "3f8b1c4e5a6d708192a3b4c5d6e7f809123456789abcdef0123456789abcdef0"
            });

            var fo2 = new CustomerFreightOrder
            {
                CompanyId = 1,
                Folio = "PED-2026-00002",
                BookingReference = "BKG-TN-8822",
                CustomerId = 102,
                CustomerName = "Mabe Electrodomésticos SA de CV",
                CustomerPurchaseOrder = "PO-MAB-4412",
                CommercialAgreementCode = "CONV-MABE-EXP",
                CommercialAgreementName = "Convenio Electrodomésticos Exportación",
                Status = FreightOrderStatus.AsignadoEnDespacho,
                CargoType = FreightCargoType.GeneralSeca,
                OrderDateUtc = DateTime.UtcNow.AddDays(-2),
                ScheduledLoadingDateUtc = DateTime.UtcNow,
                EstimatedDeliveryDateUtc = DateTime.UtcNow.AddDays(1),
                OriginLocationName = "Planta San Luis Potosí",
                OriginAddress = "Eje 120 Zona Industrial SLP",
                DestinationLocationName = "Laredo TX",
                DestinationAddress = "Interamerica Blvd, Laredo Texas",
                TotalWeightKg = 18200.0m,
                TotalPieces = 320,
                EstimatedKm = 620.0m,
                IsFullTrip = true,
                FreightRateAmount = 45000.00m,
                VatPercentage = 16.0m,
                VatAmount = 7200.00m,
                VatRetentionPercentage = 4.0m,
                VatRetentionAmount = 1800.00m,
                TotalAmount = 50400.00m,
                Currency = "MXN",
                AssignmentOrderId = 101,
                AssignmentOrderFolio = "ASIG-2026-00101",
                AssignedTractorCode = "TR-01",
                AssignedTrailerCode = "REM-01",
                AssignedDriverFullName = "Juan Pérez García",
                Notes = "Carga de estufas y lavadoras para cruce internacional",
                ConfirmationDigitalSealSha256 = "c2d3e4f5a6b7c8d9e01234567890abcdef1234567890abcdef1234567890abcdef",
                CreatedBy = "DATA_SEEDER"
            };

            fo2.Products.Add(new FreightOrderItemProduct
            {
                SatProductServiceCode = "52141500",
                Description = "Estufas de gas domésticas 30 pulgadas",
                Quantity = 160,
                UnitOfMeasure = "PIEZA",
                SatUnitCode = "H87",
                WeightKg = 9100.0m,
                VolumeM3 = 38.0m,
                PackagingType = FreightOrderPackagingType.CajaCarton,
                SatPackagingCode = "4G",
                IsHazardousMaterial = false,
                EstimatedValueMxn = 640000.0m,
                Notes = "No apilar más de 3 niveles"
            });

            fo2.Products.Add(new FreightOrderItemProduct
            {
                SatProductServiceCode = "52141600",
                Description = "Lavadoras automáticas de carga frontal",
                Quantity = 160,
                UnitOfMeasure = "PIEZA",
                SatUnitCode = "H87",
                WeightKg = 9100.0m,
                VolumeM3 = 36.0m,
                PackagingType = FreightOrderPackagingType.CajaCarton,
                SatPackagingCode = "4G",
                IsHazardousMaterial = false,
                EstimatedValueMxn = 720000.0m,
                Notes = "Sujeción lateral con barras de impacto"
            });

            fo2.Charges.Add(new FreightOrderCommercialCharge
            {
                ConceptCode = "FLETE_BASE",
                ConceptDescription = "Flete Terrestre SLP a Laredo TX",
                Subtotal = 45000.00m,
                VatPercentage = 16.0m,
                VatAmount = 7200.00m,
                VatRetentionPercentage = 4.0m,
                VatRetentionAmount = 1800.00m,
                TotalAmount = 50400.00m,
                Currency = "MXN",
                BillableToCustomer = true
            });

            var fo3 = new CustomerFreightOrder
            {
                CompanyId = 1,
                Folio = "PED-2026-00003",
                BookingReference = "BKG-TN-8823",
                CustomerId = 101,
                CustomerName = "Cervecería Modelo de México S de RL de CV",
                CustomerPurchaseOrder = "PO-MOD-2026-778",
                CommercialAgreementCode = "CONV-BEV-2026",
                CommercialAgreementName = "Convenio Cervecería Rutas Noreste",
                Status = FreightOrderStatus.EntregadoPendienteFacturar,
                CargoType = FreightCargoType.GeneralSeca,
                OrderDateUtc = DateTime.UtcNow.AddDays(-4),
                ScheduledLoadingDateUtc = DateTime.UtcNow.AddDays(-2),
                EstimatedDeliveryDateUtc = DateTime.UtcNow.AddDays(-1),
                ActualDeliveryDateUtc = DateTime.UtcNow.AddDays(-1),
                OriginLocationName = "Planta Zacatecas",
                OriginAddress = "Carretera Federal 45 Km 12, Calera Zacatecas",
                DestinationLocationName = "Cedis Guadalajara",
                DestinationAddress = "Periférico Sur 4500, Tlaquepaque Jalisco",
                TotalWeightKg = 25000.0m,
                TotalPieces = 1500,
                EstimatedKm = 340.0m,
                IsFullTrip = true,
                FreightRateAmount = 28000.00m,
                VatPercentage = 16.0m,
                VatAmount = 4480.00m,
                VatRetentionPercentage = 4.0m,
                VatRetentionAmount = 1120.00m,
                TotalAmount = 31360.00m,
                Currency = "MXN",
                Notes = "Entregado a entera satisfacción sin faltantes ni averías",
                ConfirmationDigitalSealSha256 = "b1c2d3e4f5a6b7c8d9e01234567890abcdef1234567890abcdef1234567890abcdef",
                CreatedBy = "DATA_SEEDER"
            };

            fo3.Products.Add(new FreightOrderItemProduct
            {
                SatProductServiceCode = "50202200",
                Description = "Cerveza en barril retornable de acero inoxidable",
                Quantity = 1500,
                UnitOfMeasure = "BARRIL",
                SatUnitCode = "XBX",
                WeightKg = 25000.0m,
                VolumeM3 = 48.0m,
                PackagingType = FreightOrderPackagingType.TamboBarril,
                SatPackagingCode = "1A1",
                IsHazardousMaterial = false,
                EstimatedValueMxn = 520000.0m,
                Notes = "Barriles sellados con marchamo de fábrica"
            });

            fo3.Charges.Add(new FreightOrderCommercialCharge
            {
                ConceptCode = "FLETE_BASE",
                ConceptDescription = "Flete Terrestre Zacatecas a Guadalajara",
                Subtotal = 28000.00m,
                VatPercentage = 16.0m,
                VatAmount = 4480.00m,
                VatRetentionPercentage = 4.0m,
                VatRetentionAmount = 1120.00m,
                TotalAmount = 31360.00m,
                Currency = "MXN",
                BillableToCustomer = true
            });
            _context.CustomerFreightOrders.AddRange(fo1, fo2, fo3);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
