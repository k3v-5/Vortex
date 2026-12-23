using Vortex.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static partial class SpecializedPayrollCatalogSeeder
{
    public static async Task SeedAsync(VortexDbContext dbContext, int companyId, CancellationToken ct = default)
    {
        await SeedStateTaxRatesAsync(dbContext, companyId);
        await SeedLaborProvisionsAsync(dbContext, companyId);
        await SeedAlimoniesAsync(dbContext, companyId);
        await SeedFonacotAsync(dbContext, companyId);
        await SeedYearEndBonusAsync(dbContext, companyId);
        await SeedPtuRecordsAsync(dbContext, companyId);
        await SeedFonacotBatchAsync(dbContext, companyId);

        await dbContext.SaveChangesAsync(ct);
    }

    private static async Task SeedStateTaxRatesAsync(VortexDbContext dbContext, int companyId)
    {
        if (await dbContext.StatePayrollTaxRateConfigurations.AnyAsync(s => s.CompanyId == companyId))
            return;

        var states = new List<StatePayrollTaxRateConfiguration>
        {
            new()
            {
                CompanyId = companyId,
                StateCode = "NL",
                StateName = "Nuevo León",
                TaxRatePercentage = 3.00m,
                AppliesToBonuses = true,
                AppliesToOvertime = true,
                AppliesToFoodVouchersExempt = false,
                MonthlyEstimatedBase = 12500000.00m,
                MonthlyTaxPayable = 375000.00m,
                Status = "ACTIVO"
            },
            new()
            {
                CompanyId = companyId,
                StateCode = "CDMX",
                StateName = "Ciudad de México",
                TaxRatePercentage = 3.00m,
                AppliesToBonuses = true,
                AppliesToOvertime = true,
                AppliesToFoodVouchersExempt = false,
                MonthlyEstimatedBase = 4200000.00m,
                MonthlyTaxPayable = 126000.00m,
                Status = "ACTIVO"
            },
            new()
            {
                CompanyId = companyId,
                StateCode = "JAL",
                StateName = "Jalisco",
                TaxRatePercentage = 3.00m,
                AppliesToBonuses = true,
                AppliesToOvertime = true,
                AppliesToFoodVouchersExempt = false,
                MonthlyEstimatedBase = 3800000.00m,
                MonthlyTaxPayable = 114000.00m,
                Status = "ACTIVO"
            },
            new()
            {
                CompanyId = companyId,
                StateCode = "QRO",
                StateName = "Querétaro",
                TaxRatePercentage = 2.50m,
                AppliesToBonuses = true,
                AppliesToOvertime = true,
                AppliesToFoodVouchersExempt = false,
                MonthlyEstimatedBase = 2900000.00m,
                MonthlyTaxPayable = 72500.00m,
                Status = "ACTIVO"
            },
            new()
            {
                CompanyId = companyId,
                StateCode = "TAMPS",
                StateName = "Tamaulipas",
                TaxRatePercentage = 3.00m,
                AppliesToBonuses = true,
                AppliesToOvertime = true,
                AppliesToFoodVouchersExempt = false,
                MonthlyEstimatedBase = 5100000.00m,
                MonthlyTaxPayable = 153000.00m,
                Status = "ACTIVO"
            }
        };
        dbContext.StatePayrollTaxRateConfigurations.AddRange(states);
    }

    private static async Task SeedLaborProvisionsAsync(VortexDbContext dbContext, int companyId)
    {
        if (await dbContext.PayrollLaborLiabilityProvisionRules.AnyAsync(r => r.CompanyId == companyId))
            return;

        var rules = new List<PayrollLaborLiabilityProvisionRule>
        {
            new()
            {
                CompanyId = companyId,
                ProvisionCode = "PROV_AGUINALDO",
                Name = "Provisión Mensual de Aguinaldo (Art. 87 LFT)",
                Description = "Devengamiento mensual de 1/12 parte de la gratificación anual de aguinaldo.",
                MonthlyAccrualPercentage = 8.33m,
                AccountingAccountCode = "501-02-001",
                LiabilityAccountCode = "205-01-001",
                DepartmentScope = "TODOS",
                AutoGenerateMonthlyLedgerPolicy = true,
                Status = "ACTIVO"
            },
            new()
            {
                CompanyId = companyId,
                ProvisionCode = "PROV_PRIMA_VACACIONAL",
                Name = "Provisión Prima Vacacional (Art. 80 LFT)",
                Description = "Provisión del 25% de prima vacacional devengada en base a la antigüedad.",
                MonthlyAccrualPercentage = 2.08m,
                AccountingAccountCode = "501-02-002",
                LiabilityAccountCode = "205-01-002",
                DepartmentScope = "TODOS",
                AutoGenerateMonthlyLedgerPolicy = true,
                Status = "ACTIVO"
            },
            new()
            {
                CompanyId = companyId,
                ProvisionCode = "PROV_PRIMA_ANTIGUEDAD",
                Name = "Provisión Prima de Antigüedad (Art. 162 LFT)",
                Description = "Reserva de pasivo contingente por 12 días por cada año de servicios.",
                MonthlyAccrualPercentage = 1.62m,
                AccountingAccountCode = "501-02-003",
                LiabilityAccountCode = "205-01-003",
                DepartmentScope = "TODOS",
                AutoGenerateMonthlyLedgerPolicy = true,
                Status = "ACTIVO"
            },
            new()
            {
                CompanyId = companyId,
                ProvisionCode = "PROV_ISN",
                Name = "Provisión Mensual Impuesto Sobre Nómina (ISN)",
                Description = "Cálculo y provisión del 3% estatal sobre masa salarial gravada.",
                MonthlyAccrualPercentage = 3.00m,
                AccountingAccountCode = "501-03-001",
                LiabilityAccountCode = "203-02-001",
                DepartmentScope = "TODOS",
                AutoGenerateMonthlyLedgerPolicy = true,
                Status = "ACTIVO"
            }
        };
        dbContext.PayrollLaborLiabilityProvisionRules.AddRange(rules);
    }

    private static async Task SeedAlimoniesAsync(VortexDbContext dbContext, int companyId)
    {
        if (await dbContext.EmployeeCourtOrderedAlimonyRecords.AnyAsync(a => a.CompanyId == companyId))
            return;

        var alimonies = new List<EmployeeCourtOrderedAlimonyRecord>
        {
            new()
            {
                CompanyId = companyId,
                EmployeeId = 104,
                EmployeeNumber = "OP-104",
                EmployeeFullName = "Juan Manuel Pérez Mendoza",
                CourtOrderNumber = "OF-2024-8841-FAM",
                FamilyCourtName = "Juzgado 5to de lo Familiar Monterrey, N.L.",
                BeneficiaryName = "María Elena Garza Castillo",
                DiscountType = "PORCENTAJE",
                DiscountPercentage = 30.00m,
                FixedDiscountAmount = 0.00m,
                ApplyToOrdinaries = true,
                ApplyToBonusAndPtu = true,
                PayInCash = false,
                BeneficiaryBankName = "BBVA México",
                BeneficiaryAccountNumber = "0112345678",
                BeneficiaryClabe = "012580001123456789",
                Status = "ACTIVO",
                Observations = "Descuento del 30% sobre percepciones netas incluyendo aguinaldo y PTU."
            },
            new()
            {
                CompanyId = companyId,
                EmployeeId = 212,
                EmployeeNumber = "OP-212",
                EmployeeFullName = "Roberto Carlos Silva Hernández",
                CourtOrderNumber = "JFAM-2025-1109",
                FamilyCourtName = "Juzgado 2do de Primera Instancia Familiar Saltillo, Coah.",
                BeneficiaryName = "Rosa Isela Treviño Morales",
                DiscountType = "PORCENTAJE",
                DiscountPercentage = 25.00m,
                FixedDiscountAmount = 0.00m,
                ApplyToOrdinaries = true,
                ApplyToBonusAndPtu = true,
                PayInCash = false,
                BeneficiaryBankName = "Banorte",
                BeneficiaryAccountNumber = "0845612390",
                BeneficiaryClabe = "072580008456123901",
                Status = "ACTIVO",
                Observations = "Pensión alimenticia definitiva para 2 menores acreedores alimentarios."
            }
        };
        dbContext.EmployeeCourtOrderedAlimonyRecords.AddRange(alimonies);
    }

    private static async Task SeedFonacotAsync(VortexDbContext dbContext, int companyId)
    {
        if (await dbContext.EmployeeFonacotCreditRecords.AnyAsync(f => f.CompanyId == companyId))
            return;

        var credits = new List<EmployeeFonacotCreditRecord>
        {
            new()
            {
                CompanyId = companyId,
                EmployeeId = 104,
                EmployeeNumber = "OP-104",
                EmployeeFullName = "Juan Manuel Pérez Mendoza",
                CreditNumber = "FON-8921045",
                MonthlyRetentionAmount = 1450.00m,
                PeriodRetentionAmount = 362.50m,
                TotalCreditAmount = 35000.00m,
                OutstandingBalance = 16150.00m,
                TotalTermsMonths = 24,
                MonthsPaid = 13,
                Status = "VIGENTE",
                Remarks = "Crédito en efectivo FONACOT."
            },
            new()
            {
                CompanyId = companyId,
                EmployeeId = 118,
                EmployeeNumber = "OP-118",
                EmployeeFullName = "Carlos Andrés Salinas Ramos",
                CreditNumber = "FON-7741209",
                MonthlyRetentionAmount = 1200.00m,
                PeriodRetentionAmount = 300.00m,
                TotalCreditAmount = 28000.00m,
                OutstandingBalance = 8400.00m,
                TotalTermsMonths = 24,
                MonthsPaid = 16,
                Status = "VIGENTE",
                Remarks = "Crédito mujer FONACOT línea blanca."
            },
            new()
            {
                CompanyId = companyId,
                EmployeeId = 15,
                EmployeeNumber = "ADM-05",
                EmployeeFullName = "Guadalupe Morales Villarreal",
                CreditNumber = "FON-9912034",
                MonthlyRetentionAmount = 850.00m,
                PeriodRetentionAmount = 425.00m,
                TotalCreditAmount = 18000.00m,
                OutstandingBalance = 5950.00m,
                TotalTermsMonths = 18,
                MonthsPaid = 11,
                Status = "VIGENTE",
                Remarks = "Crédito de nómina FONACOT."
            }
        };
        dbContext.EmployeeFonacotCreditRecords.AddRange(credits);
    }

    private static async Task SeedFonacotBatchAsync(VortexDbContext dbContext, int companyId)
    {
        if (await dbContext.FonacotLayoutBatchImportRecords.AnyAsync(b => b.CompanyId == companyId))
            return;

        dbContext.FonacotLayoutBatchImportRecords.Add(new FonacotLayoutBatchImportRecord
        {
            CompanyId = companyId,
            BatchFolio = "FON-2026-10",
            Year = 2026,
            Month = 10,
            TotalCreditsCount = 3,
            TotalBilledByFonacot = 3500.00m,
            TotalWithheldByPayroll = 3500.00m,
            DiscrepancyAmount = 0.00m,
            DiscrepancyStatus = "CUADRADO",
            FileName = "EmisionMensualFonacot_Octubre2026.txt",
            Status = "PROCESADO"
        });
    }
}
