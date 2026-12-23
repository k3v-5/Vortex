using Vortex.Infrastructure.Data;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static partial class SpecializedPayrollCatalogSeeder
{
    private static async Task SeedYearEndBonusAsync(VortexDbContext dbContext, int companyId)
    {
        if (await dbContext.YearEndBonusCalculationRecords.AnyAsync(b => b.CompanyId == companyId && b.FiscalYear == 2026))
            return;

        var policy = Vortex.Infrastructure.Tenancy.TenantPolicyProvider.ResolveIsStrictFromDb<Vortex.Domain.Policies.ISpecializedPayrollPolicy>(dbContext, companyId)
            ? (Vortex.Domain.Policies.ISpecializedPayrollPolicy)new Vortex.Domain.Policies.SpecializedPayrollSpecializedPolicy()
            : new Vortex.Domain.Policies.SpecializedPayrollDefaultPolicy();
        var statutoryDays = policy.GetStatutoryBonusDays();
        var umaValue = await Vortex.Infrastructure.Services.StatutoryReferenceResolver.ResolveUmaDailyAsync(dbContext, companyId, 2026);
        if (umaValue <= 0m)
            umaValue = PayrollFiscalCatalogSeeder.CanonicalUmaDailyAmount;
        var exemptLimit = policy.GetBonusExemptUmas() * umaValue;

        var samples = new List<(string No, string Name, string Dept, string Pos, decimal Daily, int DaysWorked, decimal NonFiscal)>
        {
            ("OP-101", "Héctor Manuel Cavazos Flores", "OPERACIONES", "Operador Tractocamión Foráneo", 850.00m, 365, 4500.00m),
            ("OP-104", "Juan Manuel Pérez Mendoza", "OPERACIONES", "Operador Full Grano", 780.00m, 365, 3800.00m),
            ("MEC-12", "Fernando Javier Rangel Soto", "TALLER", "Mecánico Diesel Master", 620.00m, 360, 2500.00m),
            ("LOG-08", "Ana Patricia Cantú Hinojosa", "TRAFICO", "Coordinador de Despacho", 720.00m, 365, 3000.00m),
            ("ADM-05", "Guadalupe Morales Villarreal", "ADMINISTRATIVO", "Contador General", 950.00m, 365, 5000.00m)
        };

        foreach (var s in samples)
        {
            var propDays = Math.Round((decimal)s.DaysWorked / 365.0m * statutoryDays, 2);
            var grossFiscal = Math.Round(propDays * s.Daily, 2);
            var exempt = Math.Min(grossFiscal, exemptLimit);
            var taxable = Math.Max(0.00m, grossFiscal - exempt);
            var isr = Math.Round(taxable * 0.185m, 2);
            var netFiscal = grossFiscal - isr;
            var netTotal = netFiscal + s.NonFiscal;

            dbContext.YearEndBonusCalculationRecords.Add(new YearEndBonusCalculationRecord
            {
                CompanyId = companyId,
                FiscalYear = 2026,
                EmployeeId = int.Parse(s.No.Replace("OP-", "").Replace("MEC-", "").Replace("LOG-", "").Replace("ADM-", "")),
                EmployeeNumber = s.No,
                EmployeeFullName = s.Name,
                Department = s.Dept,
                JobPosition = s.Pos,
                HireDate = DateTime.UtcNow.AddYears(-3),
                DailySalary = s.Daily,
                IntegratedSalarySbc = s.Daily * 1.0452m,
                DaysWorkedInYear = s.DaysWorked,
                StatutoryBonusDays = statutoryDays,
                ProportionalBonusDays = propDays,
                GrossBonusAmountFiscal = grossFiscal,
                ExemptAmountUmas = exempt,
                TaxableAmount = taxable,
                WithheldIsrAmount = isr,
                NetFiscalBonusPayable = netFiscal,
                NonFiscalBonusAmount = s.NonFiscal,
                TotalNetBonusPayable = netTotal,
                PaymentStatus = "AUTORIZADO",
                DisbursementDateUtc = DateTime.UtcNow,
                BankAccountOrClabe = "01258000" + s.No.Replace("-", "").PadLeft(10, '0'),
                BankName = "BBVA México",
                TreasuryDisbursementFolio = "DISP-AGU-2026-00" + s.No.Replace("-", ""),
                FiscalUuid = Guid.NewGuid().ToString(),
                StampedAtUtc = DateTime.UtcNow.AddMinutes(-30),
                Notes = "Aguinaldo anual calculado conforme a política corporativa."
            });
        }
    }

    private static async Task SeedPtuRecordsAsync(VortexDbContext dbContext, int companyId)
    {
        if (await dbContext.PtuProfitSharingCalculationRecords.AnyAsync(p => p.CompanyId == companyId && p.FiscalYear == 2025))
            return;

        var policy = Vortex.Infrastructure.Tenancy.TenantPolicyProvider.ResolveIsStrictFromDb<Vortex.Domain.Policies.ISpecializedPayrollPolicy>(dbContext, companyId)
            ? (Vortex.Domain.Policies.ISpecializedPayrollPolicy)new Vortex.Domain.Policies.SpecializedPayrollSpecializedPolicy()
            : new Vortex.Domain.Policies.SpecializedPayrollDefaultPolicy();
        var samples = new List<(string No, string Name, string Dept, int Days, decimal Accrued, decimal Raw, decimal AvgPrior)>
        {
            ("OP-101", "Héctor Manuel Cavazos Flores", "OPERACIONES", 340, 285000.00m, 48200.00m, 38000.00m),
            ("OP-104", "Juan Manuel Pérez Mendoza", "OPERACIONES", 355, 298000.00m, 51400.00m, 42000.00m),
            ("MEC-12", "Fernando Javier Rangel Soto", "TALLER", 330, 210000.00m, 36200.00m, 31000.00m),
            ("LOG-08", "Ana Patricia Cantú Hinojosa", "TRAFICO", 365, 260000.00m, 44800.00m, 39000.00m),
            ("ADM-05", "Guadalupe Morales Villarreal", "ADMINISTRATIVO", 365, 345000.00m, 58900.00m, 49000.00m)
        };

        var ptuUma = await Vortex.Infrastructure.Services.StatutoryReferenceResolver.ResolveUmaDailyAsync(dbContext, companyId, 2025);
        if (ptuUma <= 0m)
            ptuUma = PayrollFiscalCatalogSeeder.CanonicalUmaDailyAmount;

        foreach (var s in samples)
        {
            var monthlySalary = s.Accrued / 12.0m;
            var capped = policy.CalculateCappedPtu(s.Raw, monthlySalary, s.AvgPrior);
            var exempt = Math.Min(capped, policy.GetPtuExemptUmas() * ptuUma);
            var taxable = Math.Max(0.00m, capped - exempt);
            var isr = Math.Round(taxable * 0.16m, 2);
            var net = capped - isr;

            dbContext.PtuProfitSharingCalculationRecords.Add(new PtuProfitSharingCalculationRecord
            {
                CompanyId = companyId,
                FiscalYear = 2025,
                EmployeeId = int.Parse(s.No.Replace("OP-", "").Replace("MEC-", "").Replace("LOG-", "").Replace("ADM-", "")),
                EmployeeNumber = s.No,
                EmployeeFullName = s.Name,
                Department = s.Dept,
                DaysWorkedInFiscalYear = s.Days,
                AnnualAccruedSalary = s.Accrued,
                PtuPortionDaysFactor = Math.Round(s.Raw * 0.5m, 2),
                PtuPortionSalaryFactor = Math.Round(s.Raw * 0.5m, 2),
                RawPtuAmount = s.Raw,
                ThreeMonthsSalaryCap = monthlySalary * 3.0m,
                ThreeYearsPtuAverageCap = s.AvgPrior,
                FinalCappedPtuAmount = capped,
                ExemptAmountUmas = exempt,
                TaxableAmount = taxable,
                WithheldIsrAmount = isr,
                NetPtuPayable = net,
                PaymentStatus = "AUTORIZADO",
                DisbursementDateUtc = DateTime.UtcNow,
                BankAccountOrClabe = "01258000" + s.No.Replace("-", "").PadLeft(10, '0'),
                TreasuryDisbursementFolio = "DISP-PTU-2025-00" + s.No.Replace("-", ""),
                FiscalUuid = Guid.NewGuid().ToString(),
                StampedAtUtc = DateTime.UtcNow.AddMinutes(-15),
                Remarks = "PTU generado con tope Art. 127 LFT fracción VIII."
            });
        }
    }
}
