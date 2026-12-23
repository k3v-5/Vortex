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
    private async Task SeedDemoPart67Async(CancellationToken cancellationToken)
    {

        if (!await _context.CustomerAddendaDefinitions.AnyAsync(cancellationToken))
        {
            var addendaWalmart = new CustomerAddendaDefinition
            {
                CompanyId = 1,
                CustomerId = 1,
                CustomerName = "WALMART DE MEXICO S DE RL DE CV",
                AddendaType = CustomerAddendaType.Walmart,
                VendorCode = "VEND-WAL-9941",
                CustomerGln = "7504000107903",
                StoreCedisCode = "CEDIS-MEX-01",
                RequiresPurchaseOrder = true,
                RequiresDeliveryNote = true,
                XmlSchemaTemplate = "<requestAddendaWalmart vendor='{VendorCode}' po='{PurchaseOrder}' />",
                IsActive = true,
                CreatedBy = "SYSTEM"
            };

            var addendaSoriana = new CustomerAddendaDefinition
            {
                CompanyId = 1,
                CustomerId = 2,
                CustomerName = "TIENDAS SORIANA SA DE CV",
                AddendaType = CustomerAddendaType.Soriana,
                VendorCode = "SOR-PROV-4421",
                CustomerGln = "7504000100003",
                StoreCedisCode = "CEDIS-MTY-04",
                RequiresPurchaseOrder = true,
                RequiresDeliveryNote = false,
                XmlSchemaTemplate = "<requestAddendaSoriana proveedor='{VendorCode}' orden='{PurchaseOrder}' />",
                IsActive = true,
                CreatedBy = "SYSTEM"
            };

            var addendaNissan = new CustomerAddendaDefinition
            {
                CompanyId = 2,
                CustomerId = 3,
                CustomerName = "NISSAN MEXICANA SA DE CV",
                AddendaType = CustomerAddendaType.NissanAutomotive,
                VendorCode = "NMEX-VEND-8812",
                CustomerGln = "7501000223401",
                StoreCedisCode = "PLANT-A1-AGS",
                RequiresPurchaseOrder = true,
                RequiresDeliveryNote = true,
                XmlSchemaTemplate = "<nissan:AddendaAutomotive vendorId='{VendorCode}' part='TRANSPORTE' />",
                IsActive = true,
                CreatedBy = "SYSTEM"
            };

            var addendaGm = new CustomerAddendaDefinition
            {
                CompanyId = 2,
                CustomerId = 4,
                CustomerName = "GENERAL MOTORS DE MEXICO S DE RL",
                AddendaType = CustomerAddendaType.GeneralMotors,
                VendorCode = "GM-LOG-5511",
                CustomerGln = "7502000334502",
                StoreCedisCode = "RAMOS-ARIZPE-DOCK2",
                RequiresPurchaseOrder = true,
                RequiresDeliveryNote = true,
                XmlSchemaTemplate = "<gm:FreightAddenda supplier='{VendorCode}' po='{PurchaseOrder}' />",
                IsActive = true,
                CreatedBy = "SYSTEM"
            };

            _context.CustomerAddendaDefinitions.AddRange(addendaWalmart, addendaSoriana, addendaNissan, addendaGm);
        }


        if (!await _context.FreightInvoices.AnyAsync(cancellationToken))
        {
            var freightInv1 = new FreightInvoice
            {
                CompanyId = 1,
                Folio = "FA-001001",
                Serie = "FA",
                CustomerId = 1,
                CustomerName = "WALMART DE MEXICO S DE RL DE CV",
                CustomerRfc = "WME651204B62",
                CustomerTaxRegime = "601",
                CustomerZipCode = "02300",
                CfdiUse = "G03",
                PaymentMethod = "PPD",
                PaymentForm = "99",
                Currency = "MXN",
                ExchangeRate = 1.0m,
                Subtotal = 45000.00m,
                VatRate = 0.16m,
                VatAmount = 7200.00m,
                RetentionVatRate = 0.04m,
                RetentionVatAmount = 1800.00m,
                TotalAmount = 50400.00m,
                PacProvider = BillingPacProvider.Edicom,
                PacEnvironment = "PRODUCCION",
                FiscalUuid = "4B87C2DE-82F9-4EE7-9D25-E013A95E9511",
                SatSeal = "SAT-SEAL-8F32B904128A4BCDFE",
                CfdiSeal = "CFDI-SEAL-710AC389BFEE1192A0",
                SatCertificateNumber = "30001000000500003416",
                TimbradoAtUtc = DateTime.UtcNow.AddDays(-3),
                Status = FreightInvoiceStatus.Stamped,
                SecurityHashSha256 = "c1a92e47201bfa8291402fe9bc489aef0218b0c827361849a629402948bc8192",
                HasAddenda = true,
                AddendaType = CustomerAddendaType.Walmart,
                HasCartaPorteComplement = true,
                CartaPorteVersion = "3.1",
                IdCcp = "CCC018F3B92E8104E92810492810A11",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-3),
                CreatedBy = "FACTURACION_USER"
            };

            freightInv1.Items.Add(new FreightInvoiceItem
            {
                TripAssignmentId = 101,
                TripFolio = "VIAJE-2026-0891",
                SatProductCode = "78101802",
                SatUnitCode = "E48",
                Description = "SERVICIO DE TRANSPORTE DE CARGA FEDERAL RUTA MONTERREY - GUADALAJARA",
                Quantity = 1.0m,
                UnitPrice = 45000.00m,
                Subtotal = 45000.00m,
                VatAmount = 7200.00m,
                RetentionVatAmount = 1800.00m,
                TotalAmount = 50400.00m,
                StretchOrigin = "Monterrey, N.L.",
                StretchDestination = "Guadalajara, JAL.",
                DistanceKm = 780.0m
            });

            freightInv1.AddendaPayloads.Add(new FreightInvoiceAddendaPayload
            {
                PurchaseOrderNumber = "PO-WAL-889102",
                DeliveryNoteNumber = "REM-00912",
                CedisStoreCode = "CEDIS-MEX-01",
                PayloadXml = "<cfdi:Addenda><requestAddendaCommercial type='Walmart'><purchaseOrder>PO-WAL-889102</purchaseOrder></requestAddendaCommercial></cfdi:Addenda>",
                GeneratedAtUtc = DateTime.UtcNow.AddDays(-3),
                Status = "Transmitted"
            });

            var freightInv2 = new FreightInvoice
            {
                CompanyId = 2,
                Folio = "FB-002001",
                Serie = "FB",
                CustomerId = 3,
                CustomerName = "NISSAN MEXICANA SA DE CV",
                CustomerRfc = "NME730209P90",
                CustomerTaxRegime = "601",
                CustomerZipCode = "20290",
                CfdiUse = "G03",
                PaymentMethod = "PPD",
                PaymentForm = "99",
                Currency = "MXN",
                ExchangeRate = 1.0m,
                Subtotal = 38000.00m,
                VatRate = 0.16m,
                VatAmount = 6080.00m,
                RetentionVatRate = 0.04m,
                RetentionVatAmount = 1520.00m,
                TotalAmount = 42560.00m,
                PacProvider = BillingPacProvider.Diverza,
                PacEnvironment = "PRODUCCION",
                FiscalUuid = "89AC01EF-5B23-410A-B319-7F0291EA4802",
                SatSeal = "SAT-SEAL-3B90184A22091CDEF9",
                CfdiSeal = "CFDI-SEAL-8012A3401B2E348901",
                SatCertificateNumber = "30001000000500008892",
                TimbradoAtUtc = DateTime.UtcNow.AddDays(-2),
                Status = FreightInvoiceStatus.Stamped,
                SecurityHashSha256 = "d2b81938f0923a81290349bca02198428901feacb091823904a89012389fac12",
                HasAddenda = true,
                AddendaType = CustomerAddendaType.NissanAutomotive,
                HasCartaPorteComplement = true,
                CartaPorteVersion = "3.1",
                IdCcp = "CCC029AF18209384729103847291B22",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
                CreatedBy = "FACTURACION_ESTRICTA"
            };

            freightInv2.Items.Add(new FreightInvoiceItem
            {
                TripAssignmentId = 102,
                TripFolio = "VIAJE-2026-0892",
                SatProductCode = "78101802",
                SatUnitCode = "E48",
                Description = "SERVICIO DE FLETE AUTOMOTRIZ Seguridad RUTA AGUASCALIENTES - SILAO",
                Quantity = 1.0m,
                UnitPrice = 38000.00m,
                Subtotal = 38000.00m,
                VatAmount = 6080.00m,
                RetentionVatAmount = 1520.00m,
                TotalAmount = 42560.00m,
                StretchOrigin = "Aguascalientes, AGS.",
                StretchDestination = "Silao, GTO.",
                DistanceKm = 145.0m
            });

            var freightInv3 = new FreightInvoice
            {
                CompanyId = 1,
                Folio = "FA-001002",
                Serie = "FA",
                CustomerId = 2,
                CustomerName = "TIENDAS SORIANA SA DE CV",
                CustomerRfc = "TSO991022PB1",
                CustomerTaxRegime = "601",
                CustomerZipCode = "64000",
                CfdiUse = "G03",
                PaymentMethod = "PPD",
                PaymentForm = "99",
                Currency = "MXN",
                ExchangeRate = 1.0m,
                Subtotal = 28500.00m,
                VatRate = 0.16m,
                VatAmount = 4560.00m,
                RetentionVatRate = 0.04m,
                RetentionVatAmount = 1140.00m,
                TotalAmount = 31920.00m,
                PacProvider = BillingPacProvider.Edicom,
                PacEnvironment = "PRODUCCION",
                Status = FreightInvoiceStatus.Draft,
                SecurityHashSha256 = "a910238491028309182390182309182309128309128309182309182309182309",
                HasAddenda = false,
                AddendaType = CustomerAddendaType.None,
                HasCartaPorteComplement = true,
                CartaPorteVersion = "3.1",
                IdCcp = "CCC039AF18209384729103847291C33",
                CreatedAtUtc = DateTime.UtcNow.AddHours(-14),
                CreatedBy = "SISTEMA"
            };

            freightInv3.Items.Add(new FreightInvoiceItem
            {
                TripAssignmentId = 103,
                TripFolio = "VIAJE-2026-0893",
                SatProductCode = "78101802",
                SatUnitCode = "E48",
                Description = "SERVICIO DE FLETE CONSOLIDADO SAN LUIS POTOSI - QUERETARO",
                Quantity = 1.0m,
                UnitPrice = 28500.00m,
                Subtotal = 28500.00m,
                VatAmount = 4560.00m,
                RetentionVatAmount = 1140.00m,
                TotalAmount = 31920.00m,
                StretchOrigin = "San Luis Potosí, SLP.",
                StretchDestination = "Querétaro, QRO.",
                DistanceKm = 210.0m
            });

            _context.FreightInvoices.AddRange(freightInv1, freightInv2, freightInv3);
        }
    }
}
