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
    private async Task SeedDemoPart68Async(CancellationToken cancellationToken)
    {

        if (!await _context.CreditNotes.AnyAsync(cancellationToken))
        {
            var nc1 = new CreditNote
            {
                CompanyId = 1,
                Folio = "NC-202610-00001",
                Serie = "NC",
                CustomerId = 1,
                CustomerName = "NUEVA WALMART DE MEXICO S DE RL DE CV",
                CustomerRfc = "NWM9709244W4",
                CustomerTaxRegime = "601",
                CustomerZipCode = "02300",
                Currency = "MXN",
                ExchangeRate = 1.0m,
                Subtotal = 5000.00m,
                VatRate = 0.16m,
                VatAmount = 800.00m,
                RetentionVatAmount = 200.00m,
                TotalAmount = 5600.00m,
                AvailableBalance = 2600.00m,
                Status = CreditNoteStatus.PartiallyApplied,
                ConceptType = CreditNoteConceptType.CommercialDiscount,
                ReasonNotes = "Bonificación comercial autorizada por volumen de fletes mensuales.",
                FiscalUuid = "A1111111-2222-3333-4444-555555555555",
                TimbradoAtUtc = DateTime.UtcNow.AddDays(-2),
                PacProvider = BillingPacProvider.Edicom,
                SatSeal = "SAT-SEAL-NC-001",
                CfdiSeal = "CFDI-SEAL-NC-001",
                SecurityHashSha256 = "c019283019283019283019283019283019283019283019283019283019283019",
                RequiresDualApproval = false,
                IsApproved = true,
                ApprovedByUser = "GERENTE_COBRANZA",
                ApprovedAtUtc = DateTime.UtcNow.AddDays(-2),
                CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
                CreatedBy = "SISTEMA"
            };

            nc1.Items.Add(new CreditNoteItem
            {
                SatProductCode = "84111506",
                SatUnitCode = "ACT",
                Description = "BONIFICACIÓN COMERCIAL POR VOLUMEN MENSUAL EN RUTA MÉXICO - MONTERREY",
                Quantity = 1.0m,
                UnitPrice = 5000.00m,
                Subtotal = 5000.00m,
                VatAmount = 800.00m,
                RetentionVatAmount = 200.00m,
                TotalAmount = 5600.00m,
                RelatedFreightInvoiceId = 1,
                RelatedInvoiceFolio = "FA-001000",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
                CreatedBy = "SISTEMA"
            });

            nc1.Applications.Add(new CreditNoteApplication
            {
                CompanyId = 1,
                FreightInvoiceId = 1,
                InvoiceFolio = "FA-001000",
                InvoiceFiscalUuid = "C0A192B3-784E-4192-BC44-9182374619AA",
                PreviousInvoiceBalance = 50400.00m,
                AppliedAmount = 3000.00m,
                RemainingInvoiceBalance = 47400.00m,
                InstallmentNumber = 1,
                AppliedAtUtc = DateTime.UtcNow.AddDays(-1),
                AppliedByUser = "ANALISTA_COBRANZA",
                ApplicationNotes = "Aplicación parcial a factura FA-001000 de Walmart",
                SecurityTokenSha256 = "app-token-sha256-0001",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
                CreatedBy = "ANALISTA_COBRANZA"
            });

            var nc2 = new CreditNote
            {
                CompanyId = 2,
                Folio = "NC-202610-00002",
                Serie = "NC",
                CustomerId = 3,
                CustomerName = "NISSAN MEXICANA SA DE CV",
                CustomerRfc = "NME6109304V2",
                CustomerTaxRegime = "601",
                CustomerZipCode = "20290",
                Currency = "MXN",
                ExchangeRate = 1.0m,
                Subtotal = 12000.00m,
                VatRate = 0.16m,
                VatAmount = 1920.00m,
                RetentionVatAmount = 480.00m,
                TotalAmount = 13440.00m,
                AvailableBalance = 13440.00m,
                Status = CreditNoteStatus.ReadyToStamp,
                ConceptType = CreditNoteConceptType.RateOrFuelAdjustment,
                ReasonNotes = "Ajuste tarifario convenido en ruta Silao con aprobación dual.",
                SecurityHashSha256 = "c029283019283019283019283019283019283019283019283019283019283020",
                RequiresDualApproval = true,
                IsApproved = true,
                ApprovedByUser = "DIR_FINANZAS_Y_COMERCIAL",
                ApprovedAtUtc = DateTime.UtcNow.AddHours(-6),
                CreatedAtUtc = DateTime.UtcNow.AddHours(-10),
                CreatedBy = "SISTEMA"
            };

            nc2.Items.Add(new CreditNoteItem
            {
                SatProductCode = "84111506",
                SatUnitCode = "ACT",
                Description = "AJUSTE POR SOBREPRECIO EN TRAMO SILAO - TOLUCA",
                Quantity = 1.0m,
                UnitPrice = 12000.00m,
                Subtotal = 12000.00m,
                VatAmount = 1920.00m,
                RetentionVatAmount = 480.00m,
                TotalAmount = 13440.00m,
                RelatedFreightInvoiceId = 2,
                RelatedInvoiceFolio = "FA-001001",
                CreatedAtUtc = DateTime.UtcNow.AddHours(-10),
                CreatedBy = "SISTEMA"
            });

            _context.CreditNotes.AddRange(nc1, nc2);
        }


        if (!await _context.PaymentReceiptComplements.AnyAsync(cancellationToken))
        {
            var rep1 = new PaymentReceiptComplement
            {
                CompanyId = 1,
                Folio = "REP-202610-00001",
                Serie = "REP",
                CustomerId = 1,
                CustomerName = "NUEVA WALMART DE MEXICO S DE RL DE CV",
                CustomerRfc = "NWM9709244W4",
                CustomerTaxRegime = "601",
                CustomerZipCode = "02300",
                PaymentDateUtc = DateTime.UtcNow.AddDays(-1),
                PaymentFormSat = "03",
                Currency = "MXN",
                ExchangeRate = 1.0m,
                TotalAmountPaid = 47400.00m,
                OperationReference = "SPEI-BBVA-998822",
                SenderBankName = "BBVA MEXICO",
                SenderAccountOrClabe = "012180001234567890",
                ReceiverBankName = "BANORTE",
                ReceiverAccountOrClabe = "072180009876543210",
                TotalTaxBaseIva16 = 42321.43m,
                TotalTaxAmountIva16 = 6771.43m,
                TotalTaxRetentionIva = 1692.86m,
                Status = PaymentReceiptStatus.Stamped,
                FiscalUuid = "B1111111-2222-3333-4444-555555555555",
                TimbradoAtUtc = DateTime.UtcNow.AddDays(-1),
                PacProvider = BillingPacProvider.Edicom,
                SatSeal = "SAT-SEAL-REP-001",
                CfdiSeal = "CFDI-SEAL-REP-001",
                SecurityHashSha256 = "rep-hash-sha256-0001",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
                CreatedBy = "TESORERIA"
            };

            rep1.RelatedDocuments.Add(new PaymentReceiptDocRelated
            {
                FreightInvoiceId = 1,
                InvoiceFiscalUuid = "C0A192B3-784E-4192-BC44-9182374619AA",
                InvoiceSerie = "FA",
                InvoiceFolio = "FA-001000",
                InstallmentNumber = 1,
                PreviousBalanceAmount = 47400.00m,
                PaidAmount = 47400.00m,
                RemainingBalanceAmount = 0.00m,
                BaseAmountIva = 42321.43m,
                TaxAmountIva = 6771.43m,
                RetentionTaxAmount = 1692.86m,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
                CreatedBy = "TESORERIA"
            });

            _context.PaymentReceiptComplements.Add(rep1);
        }


        if (!await _context.CollectionForecastRecords.AnyAsync(cancellationToken))
        {
            var forecast1 = new CollectionForecastRecord
            {
                CompanyId = 1,
                CustomerId = 1,
                CustomerName = "NUEVA WALMART DE MEXICO S DE RL DE CV",
                FreightInvoiceId = 1,
                InvoiceFolio = "FA-001000",
                InvoiceIssueDateUtc = DateTime.UtcNow.AddDays(-20),
                DueDateUtc = DateTime.UtcNow.AddDays(10),
                OverdueDays = 0,
                TotalInvoiceAmount = 50400.00m,
                TotalAppliedCreditNotes = 3000.00m,
                TotalPaidAmount = 47400.00m,
                CurrentBalance = 0.00m,
                ProjectedCollectionAmount = 0.00m,
                CustomerPromiseDateUtc = DateTime.UtcNow.AddDays(-1),
                RiskLevel = CollectionForecastRiskLevel.LowRisk,
                CollectorNotes = "Factura liquidada al 100% mediante bonificación NC y REP bancario.",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SISTEMA"
            };

            var forecast2 = new CollectionForecastRecord
            {
                CompanyId = 2,
                CustomerId = 3,
                CustomerName = "NISSAN MEXICANA SA DE CV",
                FreightInvoiceId = 2,
                InvoiceFolio = "FA-001001",
                InvoiceIssueDateUtc = DateTime.UtcNow.AddDays(-10),
                DueDateUtc = DateTime.UtcNow.AddDays(20),
                OverdueDays = 0,
                TotalInvoiceAmount = 42560.00m,
                TotalAppliedCreditNotes = 0.00m,
                TotalPaidAmount = 0.00m,
                CurrentBalance = 42560.00m,
                ProjectedCollectionAmount = 42560.00m,
                CustomerPromiseDateUtc = DateTime.UtcNow.AddDays(15),
                RiskLevel = CollectionForecastRiskLevel.LowRisk,
                CollectorNotes = "Programación semanal de pago confirmada por cuentas por pagar Nissan.",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SISTEMA"
            };

            _context.CollectionForecastRecords.AddRange(forecast1, forecast2);
        }
    }
}
