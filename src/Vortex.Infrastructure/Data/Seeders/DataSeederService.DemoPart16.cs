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
    private async Task SeedDemoPart16Async(CancellationToken cancellationToken)
    {

        var cta1 = new ChartOfAccount
        {
            Id = 1,
            CompanyId = 1,
            AccountNumber = "102.01.001",
            AccountName = "BBVA Bancomer Cuenta Operativa MTY",
            SatGroupingCode = "102.01",
            AccountLevel = 3,
            Nature = "DEUDORA",
            ParentAccountNumber = "102.01",
            IsAffectable = true,
            IsActive = true
        };
        var cta2 = new ChartOfAccount
        {
            Id = 2,
            CompanyId = 1,
            AccountNumber = "105.01.001",
            AccountName = "Clientes Nacionales del Transporte S.A.",
            SatGroupingCode = "105.01",
            AccountLevel = 3,
            Nature = "DEUDORA",
            ParentAccountNumber = "105.01",
            IsAffectable = true,
            IsActive = true
        };
        var cta3 = new ChartOfAccount
        {
            Id = 3,
            CompanyId = 1,
            AccountNumber = "201.01.001",
            AccountName = "Proveedores Nacionales de Refacciones y Diésel",
            SatGroupingCode = "201.01",
            AccountLevel = 3,
            Nature = "ACREEDORA",
            ParentAccountNumber = "201.01",
            IsAffectable = true,
            IsActive = true
        };
        var cta4 = new ChartOfAccount
        {
            Id = 4,
            CompanyId = 1,
            AccountNumber = "401.01.001",
            AccountName = "Ingresos por Servicios de Fletes Carretera Nacional",
            SatGroupingCode = "401.01",
            AccountLevel = 3,
            Nature = "ACREEDORA",
            ParentAccountNumber = "401.01",
            IsAffectable = true,
            IsActive = true
        };
        var cta5 = new ChartOfAccount
        {
            Id = 5,
            CompanyId = 1,
            AccountNumber = "501.01.001",
            AccountName = "Costo de Combustible Diésel Operativo",
            SatGroupingCode = "501.01",
            AccountLevel = 3,
            Nature = "DEUDORA",
            ParentAccountNumber = "501.01",
            IsAffectable = true,
            IsActive = true
        };

        var cta6 = new ChartOfAccount
        {
            Id = 6,
            CompanyId = 2,
            AccountNumber = "102.01.002",
            AccountName = "Banorte Operativa Bajío - Vortex Logistics",
            SatGroupingCode = "102.01",
            AccountLevel = 3,
            Nature = "DEUDORA",
            ParentAccountNumber = "102.01",
            IsAffectable = true,
            IsActive = true
        };
        var cta7 = new ChartOfAccount
        {
            Id = 7,
            CompanyId = 2,
            AccountNumber = "201.01.002",
            AccountName = "Proveedores Certificados Seguridad / OEA",
            SatGroupingCode = "201.01",
            AccountLevel = 3,
            Nature = "ACREEDORA",
            ParentAccountNumber = "201.01",
            IsAffectable = true,
            IsActive = true
        };

        _context.ChartOfAccounts.AddRange(cta1, cta2, cta3, cta4, cta5, cta6, cta7);


        var bal1 = new TrialBalance
        {
            Id = 1,
            CompanyId = 1,
            FiscalYear = 2026,
            FiscalMonth = 9,
            BalanceType = "NORMAL",
            DeliveryDateUtc = DateTime.UtcNow.AddDays(-10),
            TotalInitialDebit = 60000.00m,
            TotalInitialCredit = 60000.00m,
            TotalPeriodDebit = 150000.00m,
            TotalPeriodCredit = 150000.00m,
            TotalEndingDebit = 210000.00m,
            TotalEndingCredit = 210000.00m,
            Status = "VALIDADA_SAT",
            ValidationRemarks = "Balanza de Comprobación cuadrada y validada bajo el Anexo 24 del SAT.",
            GeneratedBy = "Lic. Gerardo Ramos (Contralor)"
        };

        var bItem1 = new TrialBalanceItem
        {
            Id = 1,
            CompanyId = 1,
            TrialBalanceId = 1,
            AccountNumber = "102.01.001",
            SatGroupingCode = "102.01",
            AccountName = "BBVA Bancomer Cuenta Operativa MTY",
            InitialDebit = 20000m,
            InitialCredit = 0m,
            PeriodDebit = 80000m,
            PeriodCredit = 50000m,
            EndingDebit = 50000m,
            EndingCredit = 0m
        };
        var bItem2 = new TrialBalanceItem
        {
            Id = 2,
            CompanyId = 1,
            TrialBalanceId = 1,
            AccountNumber = "401.01.001",
            SatGroupingCode = "401.01",
            AccountName = "Ingresos por Servicios de Fletes Carretera Nacional",
            InitialDebit = 0m,
            InitialCredit = 40000m,
            PeriodDebit = 0m,
            PeriodCredit = 100000m,
            EndingDebit = 0m,
            EndingCredit = 140000m
        };
        var bItem3 = new TrialBalanceItem
        {
            Id = 3,
            CompanyId = 1,
            TrialBalanceId = 1,
            AccountNumber = "501.01.001",
            SatGroupingCode = "501.01",
            AccountName = "Costo de Combustible Diésel Operativo",
            InitialDebit = 40000m,
            InitialCredit = 0m,
            PeriodDebit = 70000m,
            PeriodCredit = 0m,
            EndingDebit = 110000m,
            EndingCredit = 0m
        };
        var bItem4 = new TrialBalanceItem
        {
            Id = 4,
            CompanyId = 1,
            TrialBalanceId = 1,
            AccountNumber = "201.01.001",
            SatGroupingCode = "201.01",
            AccountName = "Proveedores Nacionales de Refacciones y Diésel",
            InitialDebit = 0m,
            InitialCredit = 20000m,
            PeriodDebit = 0m,
            PeriodCredit = 0m,
            EndingDebit = 0m,
            EndingCredit = 20000m
        };

        _context.TrialBalances.Add(bal1);
        _context.TrialBalanceItems.AddRange(bItem1, bItem2, bItem3, bItem4);


        var voucher1 = new AccountingVoucher
        {
            Id = 1,
            CompanyId = 1,
            Folio = "POL-EGR-202610-0001",
            VoucherType = "EGRESO",
            AccountingDateUtc = DateTime.UtcNow.AddDays(-3),
            Concept = "PAGO FACTURA DIESEL COMBUTEC SA DE CV VIAJE V-10492",
            TotalDebit = 45240.00m,
            TotalCredit = 45240.00m,
            Status = "AUDITADA",
            ReferenceOrigin = "CXP_FACTURA",
            ReferenceId = 1
        };

        var entry1 = new AccountingVoucherEntry
        {
            Id = 1,
            CompanyId = 1,
            AccountingVoucherId = 1,
            ChartOfAccountId = 3,
            AccountNumber = "201.01.001",
            AccountName = "Proveedores Nacionales de Refacciones y Diésel",
            Concept = "CARGO A PROVEEDOR COMBUTEC SA DE CV",
            Debit = 45240.00m,
            Credit = 0.00m,
            EntryOrder = 1
        };

        var sup1 = new VoucherFiscalSupport
        {
            Id = 1,
            CompanyId = 1,
            AccountingVoucherEntryId = 1,
            SupportType = "CFDI_NACIONAL",
            Uuid = "a1b2c3d4-e5f6-7a8b-9c0d-1e2f3a4b5c6d",
            Rfc = "CUM980415XYZ",
            Amount = 45240.00m,
            Currency = "MXN",
            ExchangeRate = 1.0m
        };

        var sup2 = new VoucherFiscalSupport
        {
            Id = 2,
            CompanyId = 1,
            AccountingVoucherEntryId = 1,
            SupportType = "TRANSFERENCIA_SPEI",
            Amount = 45240.00m,
            Currency = "MXN",
            ExchangeRate = 1.0m,
            SourceBank = "BBVA",
            SourceAccount = "012180001928374650",
            TargetBank = "SANTANDER",
            TargetAccount = "014180605928374112",
            BeneficiaryName = "COMBUTEC SA DE CV",
            PaymentDateUtc = DateTime.UtcNow.AddDays(-3)
        };

        var entry2 = new AccountingVoucherEntry
        {
            Id = 2,
            CompanyId = 1,
            AccountingVoucherId = 1,
            ChartOfAccountId = 1,
            AccountNumber = "102.01.001",
            AccountName = "BBVA Bancomer Cuenta Operativa MTY",
            Concept = "SALIDA DE BANCOS DISPERSION SPEI PAGO PROVEEDOR",
            Debit = 0.00m,
            Credit = 45240.00m,
            EntryOrder = 2
        };

        _context.AccountingVouchers.Add(voucher1);
        _context.AccountingVoucherEntries.AddRange(entry1, entry2);
        _context.VoucherFiscalSupports.AddRange(sup1, sup2);


        var fp1 = new AccountingFiscalPeriod { Id = 1, CompanyId = 1, FiscalYear = 2026, FiscalMonth = 8, PeriodStatus = "CERRADO_DEFINITIVO", ClosedAtUtc = DateTime.UtcNow.AddMonths(-2), ClosedBy = "CONTRALOR" };
        var fp2 = new AccountingFiscalPeriod { Id = 2, CompanyId = 1, FiscalYear = 2026, FiscalMonth = 9, PeriodStatus = "CERRADO_PREVIO", ClosedAtUtc = DateTime.UtcNow.AddDays(-10), ClosedBy = "CONTRALOR" };
        var fp3 = new AccountingFiscalPeriod { Id = 3, CompanyId = 1, FiscalYear = 2026, FiscalMonth = 10, PeriodStatus = "ABIERTO" };

        var fp4 = new AccountingFiscalPeriod { Id = 4, CompanyId = 2, FiscalYear = 2026, FiscalMonth = 8, PeriodStatus = "CERRADO_DEFINITIVO", ClosedAtUtc = DateTime.UtcNow.AddMonths(-2), ClosedBy = "DIRECCION_FINANCIERA" };
        var fp5 = new AccountingFiscalPeriod { Id = 5, CompanyId = 2, FiscalYear = 2026, FiscalMonth = 9, PeriodStatus = "CERRADO_PREVIO", ClosedAtUtc = DateTime.UtcNow.AddDays(-12), ClosedBy = "DIRECCION_FINANCIERA" };
        var fp6 = new AccountingFiscalPeriod { Id = 6, CompanyId = 2, FiscalYear = 2026, FiscalMonth = 10, PeriodStatus = "ABIERTO" };

        _context.AccountingFiscalPeriods.AddRange(fp1, fp2, fp3, fp4, fp5, fp6);
    }
}
