using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ProfitSharingService
{
    private async Task EnsureInitialSeedDataAsync(int companyId, int fiscalYear, CancellationToken cancellationToken)
    {
        if (await _dbContext.ProfitSharingReceipts.AnyAsync(r => r.CompanyId == companyId && r.FiscalYear == fiscalYear, cancellationToken))
            return;

        var policy = _policyProvider.GetPolicy<IProfitSharingPolicy>(companyId);
        var umaValue = await StatutoryReferenceResolver.ResolveUmaDailyAsync(_dbContext, companyId, fiscalYear, cancellationToken);
        if (umaValue <= 0m)
            umaValue = Data.Seeders.ServiceCatalogs.PayrollFiscalCatalogSeeder.CanonicalUmaDailyAmount;

        if (!await _dbContext.PayrollProvisions.AnyAsync(p => p.CompanyId == companyId, cancellationToken))
        {
            var provPtu = new PayrollProvision
            {
                CompanyId = companyId,
                ProvisionCode = "PROV_PTU",
                ProvisionName = "Provisión Anual de Reparto de Utilidades (PTU)",
                Category = "LABOR_LIABILITY",
                CalculationFormula = "BASE_SALARIAL * 0.0833",
                PercentageRate = policy.SuggestedMonthlyPtuProvisionRate,
                FixedMonthlyAmount = 0m,
                PaymentPeriodicity = "ANNUAL",
                DebitAccountingAccount = "5101-002-001", 
                CreditAccountingAccount = "2104-001-001", 
                DisplayOrder = 1,
                IsActive = true,
                CreatedBy = "SEED"
            };

            var provAguinaldo = new PayrollProvision
            {
                CompanyId = companyId,
                ProvisionCode = "PROV_AGUINALDO",
                ProvisionName = "Provisión Pasivo Laboral Aguinaldo LFT",
                Category = "LABOR_LIABILITY",
                CalculationFormula = "BASE_SALARIAL * 0.0416",
                PercentageRate = 0.0416m,
                FixedMonthlyAmount = 0m,
                PaymentPeriodicity = "ANNUAL",
                DebitAccountingAccount = "5101-002-002",
                CreditAccountingAccount = "2104-001-002",
                DisplayOrder = 2,
                IsActive = true,
                CreatedBy = "SEED"
            };

            _dbContext.PayrollProvisions.AddRange(provPtu, provAguinaldo);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        if (!await _dbContext.PayrollEmployerLiabilities.AnyAsync(o => o.CompanyId == companyId, cancellationToken))
        {
            var obligations = new List<PayrollEmployerLiability>
            {
                new() { CompanyId = companyId, LiabilityCode = "IMSS_CUOTA_PATRONAL", ConceptName = "Cuota Patronal IMSS (EyM, RT, IV, Guarderías)", LiabilityType = "SOCIAL_SECURITY", RatePercentage = 0.2045m, IsFiscal = true, DebitAccount = "5101-003-001", CreditAccount = "2104-002-001", SatCode = "OP001", DisplayOrder = 1, CreatedBy = "SEED" },
                new() { CompanyId = companyId, LiabilityCode = "INFONAVIT_5PCT", ConceptName = "Aportación Patronal Vivienda INFONAVIT 5%", LiabilityType = "HOUSING", RatePercentage = 0.0500m, IsFiscal = true, DebitAccount = "5101-003-002", CreditAccount = "2104-002-002", SatCode = "OP002", DisplayOrder = 2, CreatedBy = "SEED" },
                new() { CompanyId = companyId, LiabilityCode = "SAR_RETIRO_2PCT", ConceptName = "Aportación Patronal Retiro SAR 2%", LiabilityType = "SOCIAL_SECURITY", RatePercentage = 0.0200m, IsFiscal = true, DebitAccount = "5101-003-003", CreditAccount = "2104-002-003", SatCode = "OP003", DisplayOrder = 3, CreatedBy = "SEED" },
                new() { CompanyId = companyId, LiabilityCode = "ISN_ESTATAL_3PCT", ConceptName = "Impuesto Estatal Sobre Nóminas (ISN 3%)", LiabilityType = "STATE_TAX", RatePercentage = 0.0300m, IsFiscal = true, DebitAccount = "5101-003-004", CreditAccount = "2104-002-004", SatCode = "OP004", DisplayOrder = 4, CreatedBy = "SEED" }
            };
            _dbContext.PayrollEmployerLiabilities.AddRange(obligations);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        var seedEmployees = new[]
        {
            new { Id = 101, Num = "OP-1042", Name = "Roberto Hernandez Vazquez", Dept = "Operaciones Carretera", Pos = "Operador Tracto Foráneo", Daily = 620.00m, Days = 340m, Sal = 210800m, Avg3Y = 18500m, Status = "AUTHORIZED" },
            new { Id = 102, Num = "OP-1088", Name = "Miguel Angel Torres Garcia", Dept = "Operaciones Fronterizas", Pos = "Operador Transfer B1", Daily = 710.00m, Days = 355m, Sal = 252050m, Avg3Y = 22400m, Status = "AUTHORIZED" },
            new { Id = 103, Num = "MC-2015", Name = "Carlos Eduardo Lopez Peña", Dept = "Taller Central", Pos = "Mecánico Diesel Master", Daily = 550.00m, Days = 330m, Sal = 181500m, Avg3Y = 14200m, Status = "CALCULATED" },
            new { Id = 104, Num = "OP-1110", Name = "Juan Jose Ramirez Morales", Dept = "Operaciones Carretera", Pos = "Operador Full Grano", Daily = 650.00m, Days = 310m, Sal = 201500m, Avg3Y = 16800m, Status = "DISPERSED" },
            new { Id = 105, Num = "TI-3004", Name = "Alejandro Mendoza Ruiz", Dept = "Tecnologías de Información", Pos = "Ingeniero de Software ERP", Daily = 850.00m, Days = 365m, Sal = 310250m, Avg3Y = 28000m, Status = "STAMPED" }
        };

        var ptuDaysFactor = 0.062500m;
        var ptuSalariesFactor = 0.078500m;

        int folioIndex = 1;
        foreach (var emp in seedEmployees)
        {
            var ptuDays = Math.Round(emp.Days * ptuDaysFactor * 1000m / 365m, 2);
            var ptuSalaries = Math.Round(emp.Sal * ptuSalariesFactor * 0.12m, 2);
            var rawPtu = ptuDays + ptuSalaries;

            var threeMonthsCap = emp.Daily * 90m;
            var legalCap = policy.CalculateLegalPtuCap(emp.Daily, emp.Avg3Y);
            var capApplied = rawPtu > legalCap;
            var grossPayable = capApplied ? legalCap : rawPtu;

            var exempt = policy.CalculateTaxExemption(grossPayable, umaValue);
            var taxable = Math.Max(0m, grossPayable - exempt);
            var isr = policy.CalculateEstimatedIncomeTax(taxable, emp.Daily * 30m);
            var net = grossPayable - isr;

            var receipt = new ProfitSharingReceipt
            {
                CompanyId = companyId,
                FiscalYear = fiscalYear,
                Series = "PTU",
                Folio = folioIndex++,
                EmployeeId = emp.Id,
                EmployeeNumber = emp.Num,
                EmployeeFullName = emp.Name,
                DepartmentName = emp.Dept,
                JobPosition = emp.Pos,
                HireDate = new DateTime(2021, 3, 15, 0, 0, 0, DateTimeKind.Utc),
                DailyWage = emp.Daily,
                MonthlyWage = emp.Daily * 30m,
                DaysWorkedInYear = emp.Days,
                SalariesEarnedInYear = emp.Sal,
                PtuByDaysFactor = ptuDaysFactor,
                PtuBySalariesFactor = ptuSalariesFactor,
                PtuAmountByDays = ptuDays,
                PtuAmountBySalaries = ptuSalaries,
                ThreeMonthsSalaryCap = threeMonthsCap,
                ThreeYearsAveragePtuCap = emp.Avg3Y,
                AppliedPtuCap = legalCap,
                WasCapApplied = capApplied,
                GrossPtuPayable = grossPayable,
                UmaValueApplied = umaValue,
                ExemptAmount = exempt,
                TaxableAmount = taxable,
                WithheldIncomeTax = isr,
                NetPtuToPay = net,
                FiscalPaymentAmount = net,
                NonFiscalPaymentAmount = 0m,
                Status = emp.Status,
                SubStatus = emp.Status == "AUTHORIZED" ? "AUTORIZADO_SPEI" : (emp.Status == "DISPERSED" ? "DISPERSADO_BANCO" : "REVISION"),
                AuthorizedBy = emp.Status != "CALCULATED" ? "CONTABILIDAD_CENTRAL" : null,
                AuthorizedAtUtc = emp.Status != "CALCULATED" ? DateTime.UtcNow.AddDays(-2) : null,
                BankLayoutFolio = emp.Status is "DISPERSED" or "STAMPED" ? $"SPEI-PTU-{fiscalYear}-001" : null,
                DispersedAtUtc = emp.Status is "DISPERSED" or "STAMPED" ? DateTime.UtcNow.AddDays(-1) : null,
                FiscalUuid = emp.Status == "STAMPED" ? Guid.NewGuid().ToString().ToUpper() : null,
                StampedAtUtc = emp.Status == "STAMPED" ? DateTime.UtcNow.AddHours(-12) : null,
                CreatedBy = "SEED"
            };

            receipt.Items.Add(new ProfitSharingReceiptItem
            {
                ConceptCode = "PERC_PTU_GRAVADA",
                ConceptDescription = "Participación de los Trabajadores en las Utilidades (Gravado)",
                ItemType = "PERCEPTION",
                Amount = taxable,
                TaxableAmount = taxable,
                ExemptAmount = 0m,
                SatConceptCode = "003",
                CreatedBy = "SEED"
            });

            receipt.Items.Add(new ProfitSharingReceiptItem
            {
                ConceptCode = "PERC_PTU_EXENTA",
                ConceptDescription = "Participación de los Trabajadores en las Utilidades (Exento 15 UMAs)",
                ItemType = "PERCEPTION",
                Amount = exempt,
                TaxableAmount = 0m,
                ExemptAmount = exempt,
                SatConceptCode = "003",
                CreatedBy = "SEED"
            });

            receipt.Items.Add(new ProfitSharingReceiptItem
            {
                ConceptCode = "DED_ISR_PTU",
                ConceptDescription = "Retención de Impuesto Sobre la Renta (ISR PTU Art. 174 RISR)",
                ItemType = "DEDUCTION",
                Amount = isr,
                TaxableAmount = 0m,
                ExemptAmount = 0m,
                SatConceptCode = "002",
                CreatedBy = "SEED"
            });

            _dbContext.ProfitSharingReceipts.Add(receipt);
        }

        var marbete = new ProfitSharingMarbeteRecord
        {
            CompanyId = companyId,
            FiscalYear = fiscalYear,
            MarbeteFolio = $"MAR-PTU-{fiscalYear}-0001",
            EmployeeId = 101,
            EmployeeNumber = "OP-1042",
            EmployeeFullName = "Roberto Hernandez Vazquez",
            AmountPaid = 19850.00m,
            PaymentMethod = "TRANSFER_SPEI",
            PhysicalReceiptBatchCode = "LOTE-CARRETERA-2026-A",
            BoxArchiveLocation = "ARCHIVERO-EXPEDIENTES-ZONA-B1",
            IsSigned = true,
            SignedAtUtc = DateTime.UtcNow.AddDays(-1),
            SignedByWitness = "Lic. Carlos Valenzuela - Jurídico Laboral",
            DigitalFingerprintSha256 = "E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855",
            Notes = "Recibo y constancia de pago de utilidades firmada de conformidad.",
            CreatedBy = "SEED"
        };
        _dbContext.ProfitSharingMarbetes.Add(marbete);

        for (int month = 1; month <= 3; month++)
        {
            var entry = new PayrollProvisionEntry
            {
                CompanyId = companyId,
                FiscalYear = fiscalYear,
                Month = month,
                EntryFolio = $"PRV-{fiscalYear}-{month:D2}-PTU",
                ProvisionId = 1,
                ProvisionCode = "PROV_PTU",
                CostCenterCode = "CC-FLOTA-NORTE",
                DepartmentName = "Operaciones de Transporte Foráneo",
                BasePayrollAmount = 1450000.00m,
                ProvisionRateApplied = policy.SuggestedMonthlyPtuProvisionRate,
                ProvisionAmountCalculated = Math.Round(1450000.00m * policy.SuggestedMonthlyPtuProvisionRate, 2),
                AccumulatedYearToDateAmount = Math.Round(1450000.00m * policy.SuggestedMonthlyPtuProvisionRate * month, 2),
                Status = "POSTED",
                PostedBy = "CONTRALORIA_CORPORATIVA",
                PostedAtUtc = DateTime.UtcNow.AddMonths(-3 + month),
                CreatedBy = "SEED"
            };
            _dbContext.PayrollProvisionEntries.Add(entry);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
