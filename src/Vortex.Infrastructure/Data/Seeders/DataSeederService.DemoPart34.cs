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
    private async Task SeedDemoPart34Async(CancellationToken cancellationToken)
    {

        var ben1 = new DisbursementPaymentBeneficiary
        {
            Id = 1,
            CompanyId = 1,
            BeneficiaryCode = "BEN-KW-01",
            Rfc = "KIM901012AB1",
            BusinessName = "Kenworth Mexicana S.A. de C.V.",
            ContactName = "Lic. Alberto Gómez (Crédito y Cobranza)",
            Email = "cobranza@kenworth.com.mx",
            Telephone = "818-765-4321",
            BankName = "BBVA México",
            BankClabe = "012180001234567890",
            BankAccountNumber = "0123456789",
            Currency = "MXN",
            CreditDaysDefault = 30,
            CreditLimitAmount = 1500000.0m,
            IsActive = true,
            DefaultAccountingAccountCode = "201-01-001",
            Notes = "Proveedor estratégico de tractocamiones T680 y refacciones originales PACCAR."
        };

        var ben2 = new DisbursementPaymentBeneficiary
        {
            Id = 2,
            CompanyId = 1,
            BeneficiaryCode = "BEN-DDR-01",
            Rfc = "DDR850612KL9",
            BusinessName = "Distribuidora Diésel y Refacciones Monterrey S.A. de C.V.",
            ContactName = "Ing. Roberto Cavazos",
            Email = "facturacion@refaccionesmty.com",
            Telephone = "818-333-9900",
            BankName = "Citibanamex",
            BankClabe = "002180009876543210",
            BankAccountNumber = "9876543210",
            Currency = "MXN",
            CreditDaysDefault = 15,
            CreditLimitAmount = 500000.0m,
            IsActive = true,
            DefaultAccountingAccountCode = "201-01-002",
            Notes = "Proveedor local de filtros Fleetguard, balatas y mangueras hidráulicas."
        };

        var taxInv1 = new VendorTaxInvoiceValidation
        {
            Id = 1,
            CompanyId = 1,
            SatUuid = "A1B2C3D4-E5F6-7890-ABCD-EF1234567890",
            Series = "KW",
            Folio = "10920",
            StampedDateUtc = DateTime.UtcNow.AddDays(-2),
            IssuerRfc = "KIM901012AB1",
            IssuerBusinessName = "Kenworth Mexicana S.A. de C.V.",
            ReceiverRfc = "TNO950101AAA",
            CfdiType = "I",
            Currency = "MXN",
            ExchangeRate = 1.0m,
            Subtotal = 37000.0m,
            VatTransferred16 = 5920.0m,
            VatTransferred8 = 0.0m,
            VatRetained = 0.0m,
            IsrRetained = 0.0m,
            Total = 42920.0m,
            PaymentMethod = "PPD",
            PaymentForm = "99",
            SatStatus = "Vigente",
            IsEfosBlacklisted = false,
            EfosStatusDescription = "Validado formalmente ante el SAT con estatus vigente y sin lista 69-B",
            RawXmlContent = "<cfdi:Comprobante UUID='A1B2C3D4-E5F6-7890-ABCD-EF1234567890' Total='42920.00' />",
            IsAssignedToContraReceipt = true,
            AssignedContraReceiptId = 1
        };

        var taxInv2 = new VendorTaxInvoiceValidation
        {
            Id = 2,
            CompanyId = 1,
            SatUuid = "B2C3D4E5-F6A1-8901-BCDE-F12345678901",
            Series = "DDR",
            Folio = "4029",
            StampedDateUtc = DateTime.UtcNow.AddDays(-1),
            IssuerRfc = "DDR850612KL9",
            IssuerBusinessName = "Distribuidora Diésel y Refacciones Monterrey S.A. de C.V.",
            ReceiverRfc = "TNO950101AAA",
            CfdiType = "I",
            Currency = "MXN",
            ExchangeRate = 1.0m,
            Subtotal = 18500.0m,
            VatTransferred16 = 2960.0m,
            VatTransferred8 = 0.0m,
            VatRetained = 0.0m,
            IsrRetained = 0.0m,
            Total = 21460.0m,
            PaymentMethod = "PPD",
            PaymentForm = "99",
            SatStatus = "Vigente",
            IsEfosBlacklisted = false,
            EfosStatusDescription = "Validado formalmente ante el SAT con estatus vigente y sin lista 69-B",
            RawXmlContent = "<cfdi:Comprobante UUID='B2C3D4E5-F6A1-8901-BCDE-F12345678901' Total='21460.00' />",
            IsAssignedToContraReceipt = false
        };

        var taxInv3 = new VendorTaxInvoiceValidation
        {
            Id = 3,
            CompanyId = 1,
            SatUuid = "C3D4E5F6-A1B2-9012-CDEF-123456789012",
            Series = "EFO",
            Folio = "101",
            StampedDateUtc = DateTime.UtcNow.AddDays(-5),
            IssuerRfc = "EFO190204XY9",
            IssuerBusinessName = "Servicios Integrales Fantasma S.A. de C.V.",
            ReceiverRfc = "TNO950101AAA",
            CfdiType = "I",
            Currency = "MXN",
            ExchangeRate = 1.0m,
            Subtotal = 15000.0m,
            VatTransferred16 = 2400.0m,
            VatTransferred8 = 0.0m,
            VatRetained = 0.0m,
            IsrRetained = 0.0m,
            Total = 17400.0m,
            PaymentMethod = "PPD",
            PaymentForm = "99",
            SatStatus = "Vigente",
            IsEfosBlacklisted = true,
            EfosStatusDescription = "Detectado en lista 69-B presuntos EFOS SAT - Pago Bloqueado",
            RawXmlContent = "<cfdi:Comprobante UUID='C3D4E5F6-A1B2-9012-CDEF-123456789012' Total='17400.00' />",
            IsAssignedToContraReceipt = false
        };

        var f37ContraReceipt1 = new VendorContraReceipt
        {
            Id = 1,
            CompanyId = 1,
            ContraReceiptFolio = "CR-2026-00088",
            VendorId = 1,
            VendorRfc = "KIM901012AB1",
            VendorBusinessName = "Kenworth Mexicana S.A. de C.V.",
            ReceptionDateUtc = DateTime.UtcNow.AddDays(-2),
            ScheduledPaymentDateUtc = DateTime.UtcNow.AddDays(28),
            Status = ContraReceiptStatus.ApprovedForPayment,
            Currency = "MXN",
            ExchangeRate = 1.0m,
            SubtotalAmount = 37000.0m,
            VatTransferred16Amount = 5920.0m,
            VatTransferred8BorderAmount = 0.0m,
            VatRetainedAmount = 0.0m,
            IsrRetainedAmount = 0.0m,
            TotalAmount = 42920.0m,
            TotalPaidAmount = 0.0m,
            BalanceRemainingAmount = 42920.0m,
            PaymentMethodPreferred = "PPD",
            PaymentTermsNotes = "30 días de crédito comercial",
            ReceptionNotes = "Recepción de refacciones originales para mantenimientos preventivos flota Kenworth.",
            ReceivedByEmployeeName = "Lic. Recepcionista CxP",
            ApprovedBySupervisorName = "C.P. Supervisor Cuentas por Pagar",
            ApprovedAtUtc = DateTime.UtcNow.AddDays(-1)
        };

        var f37CrItem1 = new VendorContraReceiptInvoiceItem
        {
            Id = 1,
            VendorContraReceiptId = 1,
            PurchaseOrderId = 1,
            PurchaseOrderFolio = "OC-2026-088",
            InvoiceSeries = "KW",
            InvoiceFolio = "10920",
            SatUuid = "A1B2C3D4-E5F6-7890-ABCD-EF1234567890",
            InvoiceDateUtc = DateTime.UtcNow.AddDays(-2),
            DueDateUtc = DateTime.UtcNow.AddDays(28),
            Subtotal = 37000.0m,
            VatAmount = 5920.0m,
            VatRetainedAmount = 0.0m,
            IsrRetainedAmount = 0.0m,
            TotalAmount = 42920.0m,
            AmountPaid = 0.0m,
            PendingBalance = 42920.0m,
            AccountingExpenseAccountCode = "601-01-001",
            ExpenseConceptDescription = "Juegos de balatas de servicio pesado y filtros diésel",
            IsXmlValidatedAgainstSat = true,
            TaxStatus = VendorTaxStatus.SatValidActive
        };
        f37ContraReceipt1.Invoices.Add(f37CrItem1);

        var diot1 = new DiotTaxTransactionRecord
        {
            Id = 1,
            CompanyId = 1,
            FiscalYear = DateTime.UtcNow.Year,
            FiscalMonth = DateTime.UtcNow.Month,
            BatchFolio = $"DIOT-{DateTime.UtcNow.Year}{DateTime.UtcNow.Month:D2}-CR-2026-00088",
            OperationType = DiotVendorOperationType.GoodsAcquisition,
            VendorType = "04",
            VendorRfc = "KIM901012AB1",
            VendorBusinessName = "Kenworth Mexicana S.A. de C.V.",
            CountryCode = "MEX",
            InvoiceSeriesAndFolio = "KW-10920",
            SatUuid = "A1B2C3D4-E5F6-7890-ABCD-EF1234567890",
            PaymentDisbursedDateUtc = DateTime.UtcNow.AddDays(-1),
            ElectronicPaymentFolioOrSpei = "SPEI-BBVA-9902188",
            BaseAmount16Vat = 37000.0m,
            PaidVat16Amount = 5920.0m,
            BaseAmount8VatBorder = 0.0m,
            PaidVat8BorderAmount = 0.0m,
            BaseAmount0Vat = 0.0m,
            ExemptAmount = 0.0m,
            RetainedVatAmount = 0.0m,
            RetainedIsrAmount = 0.0m,
            TotalDisbursedPaymentAmount = 42920.0m,
            ExpenseAccountCode = "601-01-001",
            ConceptNotes = "Compra de refacciones de mantenimiento fleetguard/kenworth",
            IsIncludedInOfficialDeclarationFile = false
        };

        _context.DisbursementPaymentBeneficiaries.Add(ben1);
        _context.DisbursementPaymentBeneficiaries.Add(ben2);
        _context.VendorTaxInvoiceValidations.Add(taxInv1);
        _context.VendorTaxInvoiceValidations.Add(taxInv2);
        _context.VendorTaxInvoiceValidations.Add(taxInv3);
        _context.VendorContraReceipts.Add(f37ContraReceipt1);
        _context.DiotTaxTransactionRecords.Add(diot1);
    }
}
