using Vortex.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;
    public static partial class PayrollFiscalCatalogSeeder
    {
        public const decimal CanonicalUmaDailyAmount = 117.89m;

        public static async Task SeedAsync(VortexDbContext dbContext, int companyId, int fiscalYear = 2026, CancellationToken ct = default, bool forceRecreate = false)
        {
            if (forceRecreate)
            {
                var existingBrackets = await dbContext.TaxWithholdingBracketRecords.Where(b => b.CompanyId == companyId && b.FiscalYear == fiscalYear).ToListAsync(ct);
                dbContext.TaxWithholdingBracketRecords.RemoveRange(existingBrackets);

                var existingRefs = await dbContext.StatutoryReferenceValues.Where(r => r.CompanyId == companyId && r.FiscalYear == fiscalYear).ToListAsync(ct);
                dbContext.StatutoryReferenceValues.RemoveRange(existingRefs);

                var existingRates = await dbContext.SocialSecurityContributionRateRules.Where(r => r.CompanyId == companyId && r.FiscalYear == fiscalYear).ToListAsync(ct);
                dbContext.SocialSecurityContributionRateRules.RemoveRange(existingRates);

                var existingTariffs = await dbContext.CanacarSbcAgreementTariffs.Where(t => t.CompanyId == companyId && t.FiscalYear == fiscalYear).ToListAsync(ct);
                dbContext.CanacarSbcAgreementTariffs.RemoveRange(existingTariffs);

                var existingFactors = await dbContext.SeniorityIntegrationFactorRules.Where(f => f.CompanyId == companyId && f.FiscalYear == fiscalYear).ToListAsync(ct);
                dbContext.SeniorityIntegrationFactorRules.RemoveRange(existingFactors);

                await dbContext.SaveChangesAsync(ct);
            }

            var hasBrackets = await dbContext.TaxWithholdingBracketRecords.AnyAsync(b => b.CompanyId == companyId && b.FiscalYear == fiscalYear, ct);
            if (hasBrackets) return;

            SeedTaxBracketsAndSubsidies(dbContext, companyId, fiscalYear);
            SeedStatutoryReferences(dbContext, companyId, fiscalYear);
            SeedSocialSecurityRates(dbContext, companyId, fiscalYear);
            SeedCanacarTariffsAndSeniority(dbContext, companyId, fiscalYear);
            SeedSampleVariabilityAndSua(dbContext, companyId, fiscalYear);

            await dbContext.SaveChangesAsync(ct);
        }

        private static void SeedTaxBracketsAndSubsidies(VortexDbContext dbContext, int companyId, int fiscalYear)
        {
            var monthlyIsr = new (decimal lower, decimal upper, decimal fee, decimal pct)[]
            {
                (0.01m, 746.04m, 0.00m, 1.92m),
                (746.05m, 6332.05m, 14.32m, 6.40m),
                (6332.06m, 11128.01m, 371.83m, 10.88m),
                (11128.02m, 12935.82m, 893.63m, 16.00m),
                (12935.83m, 15487.71m, 1182.88m, 17.92m),
                (15487.72m, 31236.49m, 1640.18m, 21.36m),
                (31236.50m, 49233.00m, 5001.65m, 23.52m),
                (49233.01m, 93993.90m, 9236.89m, 30.00m),
                (93993.91m, 125325.20m, 22665.17m, 32.00m),
                (125325.21m, 375975.61m, 32691.18m, 34.00m),
                (375975.62m, 9999999.00m, 117912.32m, 35.00m)
            };

            foreach (var item in monthlyIsr)
            {
                dbContext.TaxWithholdingBracketRecords.Add(new TaxWithholdingBracketRecord
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    BracketType = "ISR",
                    Periodicity = "Monthly",
                    LowerLimit = item.lower,
                    UpperLimit = item.upper,
                    FixedFee = item.fee,
                    OverLimitPercentage = item.pct,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                });

                dbContext.TaxWithholdingBracketRecords.Add(new TaxWithholdingBracketRecord
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    BracketType = "ISR",
                    Periodicity = "Biweekly",
                    LowerLimit = Math.Round(item.lower / 2m, 2),
                    UpperLimit = Math.Round(item.upper / 2m, 2),
                    FixedFee = Math.Round(item.fee / 2m, 2),
                    OverLimitPercentage = item.pct,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                });

                dbContext.TaxWithholdingBracketRecords.Add(new TaxWithholdingBracketRecord
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    BracketType = "ISR",
                    Periodicity = "Weekly",
                    LowerLimit = Math.Round(item.lower / 4.3333m, 2),
                    UpperLimit = Math.Round(item.upper / 4.3333m, 2),
                    FixedFee = Math.Round(item.fee / 4.3333m, 2),
                    OverLimitPercentage = item.pct,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                });
            }

            dbContext.TaxWithholdingBracketRecords.Add(new TaxWithholdingBracketRecord
            {
                CompanyId = companyId,
                FiscalYear = fiscalYear,
                BracketType = "EMPLOYMENT_SUBSIDY",
                Periodicity = "Monthly",
                LowerLimit = 0.01m,
                UpperLimit = 9081.00m,
                FixedFee = 0.00m,
                OverLimitPercentage = 0.00m,
                EmploymentSubsidyAmount = 390.12m,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM_SEED"
            });
            dbContext.TaxWithholdingBracketRecords.Add(new TaxWithholdingBracketRecord
            {
                CompanyId = companyId,
                FiscalYear = fiscalYear,
                BracketType = "EMPLOYMENT_SUBSIDY",
                Periodicity = "Biweekly",
                LowerLimit = 0.01m,
                UpperLimit = 4540.50m,
                FixedFee = 0.00m,
                OverLimitPercentage = 0.00m,
                EmploymentSubsidyAmount = 195.06m,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM_SEED"
            });
            dbContext.TaxWithholdingBracketRecords.Add(new TaxWithholdingBracketRecord
            {
                CompanyId = companyId,
                FiscalYear = fiscalYear,
                BracketType = "EMPLOYMENT_SUBSIDY",
                Periodicity = "Weekly",
                LowerLimit = 0.01m,
                UpperLimit = 2095.77m,
                FixedFee = 0.00m,
                OverLimitPercentage = 0.00m,
                EmploymentSubsidyAmount = 90.03m,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM_SEED"
            });
        }

        private static void SeedStatutoryReferences(VortexDbContext dbContext, int companyId, int fiscalYear)
        {
            dbContext.StatutoryReferenceValues.AddRange(
                new StatutoryReferenceValue
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    ReferenceTypeCode = "UMA",
                    ReferenceName = "Unidad de Medida y Actualización (UMA)",
                    DailyAmount = 117.89m,
                    MonthlyAmount = 3583.86m,
                    AnnualAmount = 43006.27m,
                    EffectiveDateUtc = new DateTime(fiscalYear, 2, 1, 0, 0, 0, DateTimeKind.Utc),
                    PublishedGazetteOfficialSource = "DOF",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                },
                new StatutoryReferenceValue
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    ReferenceTypeCode = "UMI_INFONAVIT",
                    ReferenceName = "Unidad Mixta Infonavit (UMI)",
                    DailyAmount = 109.45m,
                    MonthlyAmount = 3327.28m,
                    AnnualAmount = 39927.36m,
                    EffectiveDateUtc = new DateTime(fiscalYear, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    PublishedGazetteOfficialSource = "INFONAVIT",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                },
                new StatutoryReferenceValue
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    ReferenceTypeCode = "SALARIO_MINIMO_GENERAL",
                    ReferenceName = "Salario Mínimo General (SMG)",
                    DailyAmount = 278.80m,
                    MonthlyAmount = 8475.52m,
                    AnnualAmount = 101762.00m,
                    EffectiveDateUtc = new DateTime(fiscalYear, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    PublishedGazetteOfficialSource = "CONASAMI / DOF",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                },
                new StatutoryReferenceValue
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    ReferenceTypeCode = "SALARIO_MINIMO_ZLFN",
                    ReferenceName = "Salario Mínimo Zona Libre Frontera Norte (ZLFN)",
                    DailyAmount = 419.88m,
                    MonthlyAmount = 12764.35m,
                    AnnualAmount = 153256.20m,
                    EffectiveDateUtc = new DateTime(fiscalYear, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    PublishedGazetteOfficialSource = "CONASAMI / DOF",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                }
            );
        }
    }
