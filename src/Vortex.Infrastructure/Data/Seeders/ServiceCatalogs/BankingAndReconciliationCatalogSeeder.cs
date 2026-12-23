using Vortex.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static partial class BankingAndReconciliationCatalogSeeder
{
    public static async Task SeedAsync(VortexDbContext dbContext, int companyId, CancellationToken ct = default)
    {
        if (await dbContext.BankingInstitutions.AnyAsync(b => b.CompanyId == companyId, ct))
            return;

        var banks = new List<BankingInstitution>
        {
            new() { CompanyId = companyId, BankCode = "012", Name = "BBVA", BusinessName = "BBVA México, S.A., Institución de Banca Múltiple", Rfc = "BBA830831LJ2", TaxName = "BBVA MÉXICO", FiscalCodeXml = "012", Status = "ACTIVO", CreatedBy = "SYSTEM" },
            new() { CompanyId = companyId, BankCode = "072", Name = "BANORTE", BusinessName = "Banco Mercantil del Norte, S.A.", Rfc = "BMN930209927", TaxName = "BANORTE", FiscalCodeXml = "072", Status = "ACTIVO", CreatedBy = "SYSTEM" },
            new() { CompanyId = companyId, BankCode = "014", Name = "SANTANDER", BusinessName = "Banco Santander México, S.A.", Rfc = "BSM970519DU8", TaxName = "SANTANDER", FiscalCodeXml = "014", Status = "ACTIVO", CreatedBy = "SYSTEM" },
            new() { CompanyId = companyId, BankCode = "002", Name = "BANAMEX", BusinessName = "Banco Nacional de México, S.A.", Rfc = "BNM840515ED1", TaxName = "CITIBANAMEX", FiscalCodeXml = "002", Status = "ACTIVO", CreatedBy = "SYSTEM" },
            new() { CompanyId = companyId, BankCode = "044", Name = "SCOTIABANK", BusinessName = "Scotiabank Inverlat, S.A.", Rfc = "SIN9412025I4", TaxName = "SCOTIABANK", FiscalCodeXml = "044", Status = "ACTIVO", CreatedBy = "SYSTEM" }
        };

        dbContext.BankingInstitutions.AddRange(banks);
        await dbContext.SaveChangesAsync(ct);

        var bbva = banks.First(b => b.BankCode == "012");
        var banorte = banks.First(b => b.BankCode == "072");
        var santander = banks.First(b => b.BankCode == "014");

        var accounts = new List<CompanyBankAccount>
        {
            new()
            {
                CompanyId = companyId,
                BankId = bbva.Id,
                AccountNumber = "0112345678",
                Clabe = "012180001123456789",
                Currency = "MXN",
                Alias = "BBVA Operativa Fletes",
                AccountType = "CHEQUES",
                AccountingAccount = "1120-001-001",
                InitialBalance = 2500000m,
                InitialBalanceDate = DateTime.UtcNow.AddMonths(-3),
                CurrentBalance = 2850000m,
                LedgerBalance = 2850000m,
                ContactName = "Lic. Roberto Garza",
                ContactPhone = "81-8300-1122",
                AffinityGroup = "OPERACIONES",
                Status = "ACTIVA",
                CreatedBy = "SYSTEM"
            },
            new()
            {
                CompanyId = companyId,
                BankId = banorte.Id,
                AccountNumber = "0845678901",
                Clabe = "072180008456789012",
                Currency = "MXN",
                Alias = "Banorte Concentradora Pagos",
                AccountType = "MAESTRA",
                AccountingAccount = "1120-001-002",
                InitialBalance = 4000000m,
                InitialBalanceDate = DateTime.UtcNow.AddMonths(-3),
                CurrentBalance = 4120500m,
                LedgerBalance = 4120500m,
                ContactName = "C.P. Sandra Morales",
                ContactPhone = "81-8300-3344",
                AffinityGroup = "TESORERIA",
                Status = "ACTIVA",
                CreatedBy = "SYSTEM"
            },
            new()
            {
                CompanyId = companyId,
                BankId = santander.Id,
                AccountNumber = "6550123456",
                Clabe = "014180655012345678",
                Currency = "USD",
                Alias = "Santander Cruces Binacionales USD",
                AccountType = "CHEQUES",
                AccountingAccount = "1120-002-001",
                ComplementaryAccountingAccount = "1120-002-002",
                InitialBalance = 150000m,
                InitialBalanceDate = DateTime.UtcNow.AddMonths(-3),
                CurrentBalance = 185000m,
                LedgerBalance = 185000m,
                ContactName = "Ing. David Villarreal",
                ContactPhone = "81-8300-5566",
                AffinityGroup = "INTERNACIONAL",
                Status = "ACTIVA",
                CreatedBy = "SYSTEM"
            }
        };

        dbContext.CompanyBankAccounts.AddRange(accounts);
        await dbContext.SaveChangesAsync(ct);

        var ctaOperativa = accounts.First(a => a.Alias.Contains("BBVA"));
        var ctaConcentradora = accounts.First(a => a.Alias.Contains("Banorte"));

        var beneficiaries = new List<BeneficiaryBankAccount>
        {
            new()
            {
                CompanyId = companyId,
                BeneficiaryType = "PROVEEDOR",
                BeneficiaryId = 101,
                BeneficiaryName = "Kenworth del Centro S.A. de C.V.",
                BankId = bbva.Id,
                AccountNumber = "0199887766",
                Clabe = "012180001998877665",
                Currency = "MXN",
                Branch = "Sucursal Central",
                Contact = "Carlos Treviño",
                Phone = "81-8190-2200",
                Email = "pagos@kwcentro.com.mx",
                Reference = "REF-KW-2026",
                Concept = "Pago de Refacciones y Mantenimiento",
                Alias = "KW Centro - Proveedor Refacciones",
                Status = "ACTIVA",
                CreatedBy = "SYSTEM"
            },
            new()
            {
                CompanyId = companyId,
                BeneficiaryType = "OPERADOR",
                BeneficiaryId = 205,
                BeneficiaryName = "Juan Pedro Pérez Martínez",
                BankId = santander.Id,
                AccountNumber = "6055443322",
                Clabe = "014180605544332211",
                Currency = "MXN",
                Branch = "Sucursal Transportistas",
                Contact = "Juan Pedro Pérez",
                Phone = "81-1234-5678",
                Email = "juan.perez@conductor.com",
                Reference = "NOM-OP-205",
                Concept = "Nómina y Liquidación de Fletes",
                Alias = "Operador Juan Pérez",
                Status = "ACTIVA",
                CreatedBy = "SYSTEM"
            },
            new()
            {
                CompanyId = companyId,
                BeneficiaryType = "PROPIETARIO",
                BeneficiaryId = 301,
                BeneficiaryName = "Autotransportes Fletera Fronteriza S.A.",
                BankId = banorte.Id,
                AccountNumber = "0721112233",
                Clabe = "072180007211122334",
                Currency = "MXN",
                Branch = "Sucursal Nuevo Laredo",
                Contact = "Lic. Jaime Quiroga",
                Phone = "867-710-9988",
                Email = "administracion@fleterafront.com",
                Reference = "PERM-301",
                Concept = "Liquidación de Fletes Permisionario",
                Alias = "Fletera Fronteriza Propietario",
                Status = "ACTIVA",
                CreatedBy = "SYSTEM"
            }
        };

        dbContext.BeneficiaryBankAccounts.AddRange(beneficiaries);

        var movements = new List<TreasuryMovementRecord>
        {
            new()
            {
                CompanyId = companyId,
                BankAccountId = ctaOperativa.Id,
                Folio = $"MOV-BNC-2026-00001",
                MovementDate = DateTime.UtcNow.AddDays(-10),
                OperationDate = DateTime.UtcNow.AddDays(-10),
                MovementType = "INGRESO",
                Amount = 145000m,
                Currency = "MXN",
                ExchangeRate = 1.0m,
                AmountInPesos = 145000m,
                Reference = "DEP-CLI-10243",
                Concept = "Depósito Cobro Flete Cliente Continental Automotive",
                BeneficiaryRfc = "CAU901201XX1",
                BeneficiaryName = "Continental Automotive Guadalajara",
                IsReconciled = true,
                ReconciledAtUtc = DateTime.UtcNow.AddDays(-5),
                ReconciledBy = "AUDITOR_SISTEMA",
                Status = "APLICADO",
                CreatedBy = "SYSTEM"
            },
            new()
            {
                CompanyId = companyId,
                BankAccountId = ctaOperativa.Id,
                Folio = $"MOV-BNC-2026-00002",
                MovementDate = DateTime.UtcNow.AddDays(-8),
                OperationDate = DateTime.UtcNow.AddDays(-8),
                MovementType = "EGRESO",
                Amount = 38500m,
                Currency = "MXN",
                ExchangeRate = 1.0m,
                AmountInPesos = 38500m,
                Reference = "SPEI-COMB-8890",
                Concept = "Transferencia Pago Diésel Estación Santa Catarina",
                BeneficiaryRfc = "ESC980101AA2",
                BeneficiaryName = "Estación Santa Catarina S.A.",
                IsReconciled = true,
                ReconciledAtUtc = DateTime.UtcNow.AddDays(-5),
                ReconciledBy = "AUDITOR_SISTEMA",
                Status = "APLICADO",
                CreatedBy = "SYSTEM"
            },
            new()
            {
                CompanyId = companyId,
                BankAccountId = ctaOperativa.Id,
                Folio = $"MOV-BNC-2026-00003",
                MovementDate = DateTime.UtcNow.AddDays(-3),
                OperationDate = DateTime.UtcNow.AddDays(-3),
                MovementType = "CHEQUE",
                Amount = 12400m,
                Currency = "MXN",
                ExchangeRate = 1.0m,
                AmountInPesos = 12400m,
                CheckNumber = 1045,
                Reference = "CHQ-1045",
                Concept = "Liquidación y Viáticos Operador Juan Pedro Pérez",
                BeneficiaryRfc = "PEMJ850212TT1",
                BeneficiaryName = "Juan Pedro Pérez Martínez",
                IsReconciled = false,
                Status = "EN_TRANSITO",
                CreatedBy = "SYSTEM"
            }
        };

        dbContext.TreasuryMovementRecords.AddRange(movements);

        var recPeriod = new BankReconciliationPeriod
        {
            CompanyId = companyId,
            BankAccountId = ctaOperativa.Id,
            Year = DateTime.UtcNow.Year,
            Month = DateTime.UtcNow.Month,
            PeriodStartDate = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc),
            PeriodEndDate = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.DaysInMonth(DateTime.UtcNow.Year, DateTime.UtcNow.Month), 0, 0, 0, DateTimeKind.Utc),
            StatementOpeningBalance = 2743500m,
            StatementClosingBalance = 2850000m,
            LedgerOpeningBalance = 2743500m,
            LedgerClosingBalance = 2850000m,
            TotalDepositsInTransit = 0m,
            TotalOutstandingChecks = 12400m,
            TotalBankFees = 0m,
            ReconciliationDiscrepancy = 0m,
            ReconciliationType = "AUTOMATICA",
            Status = "ABIERTA",
            CreatedBy = "SYSTEM"
        };

        dbContext.BankReconciliationPeriods.Add(recPeriod);
        await dbContext.SaveChangesAsync(ct);
    }
}
