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
    private async Task SeedDemoPart07Async(CancellationToken cancellationToken)
    {

        var invProv1 = new VendorInvoice
        {
            Id = 1,
            CompanyId = 1,
            VendorId = 101,
            VendorRfc = "TPS850612AB3",
            VendorLegalName = "Tracto Partes y Servicios Diésel del Norte S.A. de C.V.",
            VendorTradeName = "Tractopartes del Norte",
            Series = "A",
            Folio = "4501",
            Uuid = "88A1B2C3-D4E5-4F6A-B7C8-D9E0F1A2B3C4",
            IssueDateUtc = DateTime.UtcNow.AddDays(-10),
            StampedAtUtc = DateTime.UtcNow.AddDays(-10),
            Currency = "MXN",
            ExchangeRate = 1.0m,
            Subtotal = 32000.0m,
            DiscountAmount = 0m,
            VatAmount = 5120.0m,
            VatRetentionAmount = 0m,
            IncomeTaxRetentionAmount = 0m,
            TotalAmount = 37120.0m,
            CurrentBalance = 37120.0m,
            PaymentMethod = "PPD",
            PaymentForm = "03",
            CfdiUsage = "G03",
            ExpenseCategory = "REFACCIONES_TALLER",
            Status = "EN_CONTRARECIBO",
            CreditDays = 30,
            DueDateUtc = DateTime.UtcNow.AddDays(20),
            PurchaseOrderId = 1,
            PurchaseOrderFolio = "OC-2026-0001",
            WorkOrderId = 1,
            WorkOrderFolio = "OS-2026-0001",
            ContraReciboId = 1,
            ContraReciboFolio = "CR-2026-0001",
            IsThreeWayMatched = true,
            MatchingNotes = "Emparejamiento 3-way match conforme contra OC-2026-0001 y recepción en almacén.",
            IsSatCompliant = true,
            SatValidationMessage = "Proveedor con opinión positiva 32-D vigente.",
            Notes = "Juego de balatas, filtros de combustible y bandas para tracto TR-101."
        };

        var invProv2 = new VendorInvoice
        {
            Id = 2,
            CompanyId = 1,
            VendorId = 102,
            VendorRfc = "SAE120415G77",
            VendorLegalName = "Servicio de Autotransporte y Enlace Especializado S.A. de C.V.",
            VendorTradeName = "Enlace Express",
            Series = "FL",
            Folio = "1022",
            Uuid = "99B2C3D4-E5F6-4A7B-C8D9-E0F1A2B3C4D5",
            IssueDateUtc = DateTime.UtcNow.AddDays(-6),
            StampedAtUtc = DateTime.UtcNow.AddDays(-6),
            Currency = "MXN",
            ExchangeRate = 1.0m,
            Subtotal = 50000.0m,
            DiscountAmount = 0m,
            VatAmount = 8000.0m,
            VatRetentionAmount = 2000.0m, 
            IncomeTaxRetentionAmount = 0m,
            TotalAmount = 56000.0m,
            CurrentBalance = 56000.0m,
            PaymentMethod = "PPD",
            PaymentForm = "03",
            CfdiUsage = "G03",
            ExpenseCategory = "FLETE_SUBARRENDADO",
            Status = "VALIDADA_SAT",
            CreditDays = 15,
            DueDateUtc = DateTime.UtcNow.AddDays(9),
            PurchaseOrderId = null,
            IsThreeWayMatched = true,
            MatchingNotes = "Servicio de flete subarrendado para apoyo en pico de demanda Monterrey - Laredo.",
            IsSatCompliant = true,
            SatValidationMessage = "Retención fiscal 4% IVA aplicada conforme a ley.",
            Notes = "Flete viaje redondo Monterrey a Nuevo Laredo con caja seca 53'."
        };

        var invProv3 = new VendorInvoice
        {
            Id = 3,
            CompanyId = 2,
            VendorId = 103,
            VendorRfc = "MEVA880312KL9",
            VendorLegalName = "Alejandro Mendoza Valdés",
            VendorTradeName = "Ingeniería de Diagnóstico Cummins",
            Series = "C",
            Folio = "88",
            Uuid = "AA3C4D5E-F6A7-4B8C-D9E0-F1A2B3C4D5E6",
            IssueDateUtc = DateTime.UtcNow.AddDays(-4),
            StampedAtUtc = DateTime.UtcNow.AddDays(-4),
            Currency = "MXN",
            ExchangeRate = 1.0m,
            Subtotal = 18000.0m,
            DiscountAmount = 0m,
            VatAmount = 2880.0m,
            VatRetentionAmount = 0m,
            IncomeTaxRetentionAmount = 225.0m, 
            TotalAmount = 20655.0m,
            CurrentBalance = 20655.0m,
            PaymentMethod = "PPD",
            PaymentForm = "03",
            CfdiUsage = "G03",
            ExpenseCategory = "REFACCIONES_TALLER",
            Status = "VALIDADA_SAT",
            CreditDays = 30,
            DueDateUtc = DateTime.UtcNow.AddDays(26),
            WorkOrderId = 2,
            WorkOrderFolio = "OS-2026-0004",
            IsThreeWayMatched = true,
            MatchingNotes = "Seguridad Compliance: Calibración electrónica de módulos ECM motor Cummins ISX15.",
            IsSatCompliant = true,
            SatValidationMessage = "Proveedor Persona Física RESICO con retención 1.25% ISR auditada.",
            Notes = "Servicio de reprogramación electrónica y diagnóstico en patio Silao."
        };

        var cr1 = new VendorContraRecibo
        {
            Id = 1,
            CompanyId = 1,
            Folio = "CR-2026-0001",
            VendorId = 101,
            VendorLegalName = "Tracto Partes y Servicios Diésel del Norte S.A. de C.V.",
            VendorRfc = "TPS850612AB3",
            ReceptionDateUtc = DateTime.UtcNow.AddDays(-5),
            ScheduledPaymentDateUtc = DateTime.UtcNow.AddDays(15),
            TotalInvoicesCount = 1,
            TotalAmount = 37120.0m,
            OutstandingAmount = 37120.0m,
            Status = "AUTORIZADO_PAGO",
            ReceivedBy = "Almacén Central Monterrey",
            AuthorizedBy = "Gerente de Finanzas y CxP",
            PaymentReference = "PROG-VIERNES-SEMANA-42",
            Notes = "Contra-recibo autorizado para pago en dispersión semanal BBVA."
        };

        cr1.Items.Add(new VendorContraReciboItem
        {
            Id = 1,
            VendorContraReciboId = 1,
            VendorInvoiceId = 1,
            InvoiceSeries = "A",
            InvoiceFolio = "4501",
            InvoiceUuid = "88A1B2C3-D4E5-4F6A-B7C8-D9E0F1A2B3C4",
            OriginalInvoiceAmount = 37120.0m,
            AmountToPay = 37120.0m,
            RemainingBalance = 37120.0m,
            InvoiceIssueDateUtc = DateTime.UtcNow.AddDays(-10),
            InvoiceDueDateUtc = DateTime.UtcNow.AddDays(20)
        });

        var sched1 = new VendorPaymentSchedule
        {
            Id = 1,
            CompanyId = 1,
            BatchFolio = "PAG-BTH-2026-0001",
            ScheduledDateUtc = DateTime.UtcNow.AddDays(15),
            BankAccountId = 1,
            BankAccountAlias = "Concentradora BBVA Monterrey",
            TotalInvoicesCount = 1,
            TotalVendorsCount = 1,
            TotalDisbursementAmountMxn = 37120.0m,
            Status = "PROGRAMADO",
            AuthorizedBy = "TESORERIA_CENTRAL",
            BankSpeiBatchReference = "SPEI-CXP-20261015-001",
            Notes = "Lote de dispersión semanal a proveedores de refacciones."
        };

        _context.VendorInvoices.AddRange(invProv1, invProv2, invProv3);
        _context.VendorContraRecibos.Add(cr1);
        _context.VendorPaymentSchedules.Add(sched1);
    }
}
