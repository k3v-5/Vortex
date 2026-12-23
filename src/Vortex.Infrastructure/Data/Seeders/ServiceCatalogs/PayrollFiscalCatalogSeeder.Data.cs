using Vortex.Infrastructure.Data;
using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;
    public static partial class PayrollFiscalCatalogSeeder
    {
        private static void SeedSocialSecurityRates(VortexDbContext dbContext, int companyId, int fiscalYear)
        {
            dbContext.SocialSecurityContributionRateRules.AddRange(
                new SocialSecurityContributionRateRule
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    InsuranceBranchCode = "EYM_FIJA",
                    InsuranceBranchName = "Enfermedades y Maternidad (Cuota Fija)",
                    EmployerRatePercentage = 20.40m,
                    EmployeeRatePercentage = 0.00m,
                    ExemptUmasThreshold = 1.0m,
                    EffectiveDateUtc = new DateTime(fiscalYear, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                },
                new SocialSecurityContributionRateRule
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    InsuranceBranchCode = "EYM_EXCEDENTE",
                    InsuranceBranchName = "Enfermedades y Maternidad (Excedente 3 UMAs)",
                    EmployerRatePercentage = 1.10m,
                    EmployeeRatePercentage = 0.40m,
                    ExemptUmasThreshold = 3.0m,
                    EffectiveDateUtc = new DateTime(fiscalYear, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                },
                new SocialSecurityContributionRateRule
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    InsuranceBranchCode = "EYM_DINERO",
                    InsuranceBranchName = "Enfermedades y Maternidad (Prestaciones en Dinero)",
                    EmployerRatePercentage = 0.70m,
                    EmployeeRatePercentage = 0.25m,
                    EffectiveDateUtc = new DateTime(fiscalYear, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                },
                new SocialSecurityContributionRateRule
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    InsuranceBranchCode = "EYM_PENSIONADOS",
                    InsuranceBranchName = "Gastos Médicos para Pensionados",
                    EmployerRatePercentage = 1.05m,
                    EmployeeRatePercentage = 0.375m,
                    EffectiveDateUtc = new DateTime(fiscalYear, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                },
                new SocialSecurityContributionRateRule
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    InsuranceBranchCode = "RT",
                    InsuranceBranchName = "Seguro de Riesgo de Trabajo (Clase V Transporte)",
                    EmployerRatePercentage = 7.58875m,
                    EmployeeRatePercentage = 0.00m,
                    AppliesRiskClass = true,
                    RiskClassLevel = "V",
                    RiskPremiumRate = 7.58875m,
                    EffectiveDateUtc = new DateTime(fiscalYear, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                },
                new SocialSecurityContributionRateRule
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    InsuranceBranchCode = "IV",
                    InsuranceBranchName = "Invalidez y Vida",
                    EmployerRatePercentage = 1.75m,
                    EmployeeRatePercentage = 0.625m,
                    EffectiveDateUtc = new DateTime(fiscalYear, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                },
                new SocialSecurityContributionRateRule
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    InsuranceBranchCode = "GUARDERIA",
                    InsuranceBranchName = "Guarderías y Prestaciones Sociales",
                    EmployerRatePercentage = 1.00m,
                    EmployeeRatePercentage = 0.00m,
                    EffectiveDateUtc = new DateTime(fiscalYear, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                },
                new SocialSecurityContributionRateRule
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    InsuranceBranchCode = "RETIRO",
                    InsuranceBranchName = "Seguro de Retiro (SAR)",
                    EmployerRatePercentage = 2.00m,
                    EmployeeRatePercentage = 0.00m,
                    EffectiveDateUtc = new DateTime(fiscalYear, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                },
                new SocialSecurityContributionRateRule
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    InsuranceBranchCode = "CESANTIA_VEJEZ",
                    InsuranceBranchName = "Cesantía en Edad Avanzada y Vejez",
                    EmployerRatePercentage = 4.241m,
                    EmployeeRatePercentage = 1.125m,
                    EffectiveDateUtc = new DateTime(fiscalYear, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                },
                new SocialSecurityContributionRateRule
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    InsuranceBranchCode = "INFONAVIT",
                    InsuranceBranchName = "Aportación Patronal al INFONAVIT",
                    EmployerRatePercentage = 5.00m,
                    EmployeeRatePercentage = 0.00m,
                    EffectiveDateUtc = new DateTime(fiscalYear, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                }
            );
        }

        private static void SeedCanacarTariffsAndSeniority(VortexDbContext dbContext, int companyId, int fiscalYear)
        {
            dbContext.CanacarSbcAgreementTariffs.AddRange(
                new CanacarSbcAgreementTariff
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    OperatorCategoryCode = "OPE_FORANEO_TRACTO",
                    OperatorCategoryName = "Operador Foráneo Tractocamión Articulado",
                    BaseAgreedSbcDaily = 620.00m,
                    PerKmCompensationRate = 0.65m,
                    LocalTripFactorBonus = 120.00m,
                    AgreementOfficialFolio = "CANACAR-CONV-2026",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                },
                new CanacarSbcAgreementTariff
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    OperatorCategoryCode = "OPE_LOCAL",
                    OperatorCategoryName = "Operador de Patio / Maniobras Locales",
                    BaseAgreedSbcDaily = 450.00m,
                    PerKmCompensationRate = 0.00m,
                    LocalTripFactorBonus = 180.00m,
                    AgreementOfficialFolio = "CANACAR-CONV-2026",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                },
                new CanacarSbcAgreementTariff
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    OperatorCategoryCode = "OPE_TORTON",
                    OperatorCategoryName = "Operador de Unidad Rígida / Torton",
                    BaseAgreedSbcDaily = 510.00m,
                    PerKmCompensationRate = 0.50m,
                    LocalTripFactorBonus = 140.00m,
                    AgreementOfficialFolio = "CANACAR-CONV-2026",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                }
            );

            var factors = new (int years, int vacDays)[]
            {
                (1, 12), (2, 14), (3, 16), (4, 18), (5, 20),
                (6, 22), (7, 22), (8, 22), (9, 22), (10, 22)
            };

            foreach (var f in factors)
            {
                decimal factorCalc = Math.Round((365m + 15m + (f.vacDays * 0.25m)) / 365m, 6);
                dbContext.SeniorityIntegrationFactorRules.Add(new SeniorityIntegrationFactorRule
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    SeniorityYears = f.years,
                    VacationDays = f.vacDays,
                    VacationPremiumPercentage = 25.00m,
                    YearEndBonusDays = 15,
                    IntegrationFactor = factorCalc,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                });
            }
        }

        private static void SeedSampleVariabilityAndSua(VortexDbContext dbContext, int companyId, int fiscalYear)
        {
            dbContext.BimonthlyVariableSbcRecords.AddRange(
                new BimonthlyVariableSbcRecord
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    BimesterNumber = 1,
                    BimesterName = "Bimestre 1 (Ene-Feb)",
                    EmployeeId = 101,
                    EmployeeNumber = "EMP-101",
                    EmployeeFullName = "Roberto Mendoza Morales",
                    JobTitle = "Operador Foráneo Master",
                    SocialSecurityNumberNss = "42917500123",
                    FixedDailyWage = 450.00m,
                    TotalVariablePerceptionsInBimester = 14250.00m,
                    DaysWorkedInBimester = 58,
                    DailyVariableSbc = 245.69m,
                    IntegrationFactorApplied = 1.049315m,
                    PreviousIntegratedSbc = 472.19m,
                    NewIntegratedSbc = 717.88m,
                    EffectiveDateFromUtc = new DateTime(fiscalYear, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                    Status = "Calculated",
                    Notes = "Bonos de kilometraje devengados en el primer bimestre.",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                },
                new BimonthlyVariableSbcRecord
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    BimesterNumber = 1,
                    BimesterName = "Bimestre 1 (Ene-Feb)",
                    EmployeeId = 102,
                    EmployeeNumber = "EMP-102",
                    EmployeeFullName = "Juan Carlos Garza Rivas",
                    JobTitle = "Operador Transfer Fronterizo",
                    SocialSecurityNumberNss = "78946210345",
                    FixedDailyWage = 450.00m,
                    TotalVariablePerceptionsInBimester = 18400.00m,
                    DaysWorkedInBimester = 60,
                    DailyVariableSbc = 306.67m,
                    IntegrationFactorApplied = 1.050685m,
                    PreviousIntegratedSbc = 472.81m,
                    NewIntegratedSbc = 779.48m,
                    EffectiveDateFromUtc = new DateTime(fiscalYear, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                    Status = "Calculated",
                    Notes = "Cruces internacionales y maniobras en puente Nuevo Laredo.",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                },
                new BimonthlyVariableSbcRecord
                {
                    CompanyId = companyId,
                    FiscalYear = fiscalYear,
                    BimesterNumber = 1,
                    BimesterName = "Bimestre 1 (Ene-Feb)",
                    EmployeeId = 103,
                    EmployeeNumber = "EMP-103",
                    EmployeeFullName = "Miguel Ángel Treviño",
                    JobTitle = "Mecánico Diésel Especialista",
                    SocialSecurityNumberNss = "65891230498",
                    FixedDailyWage = 380.00m,
                    TotalVariablePerceptionsInBimester = 7500.00m,
                    DaysWorkedInBimester = 57,
                    DailyVariableSbc = 131.58m,
                    IntegrationFactorApplied = 1.052055m,
                    PreviousIntegratedSbc = 399.78m,
                    NewIntegratedSbc = 531.36m,
                    EffectiveDateFromUtc = new DateTime(fiscalYear, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                    Status = "Calculated",
                    Notes = "Guardias y horas extras de taller mecánico.",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                }
            );

            dbContext.SuaAffiliationMovementRecords.AddRange(
                new SuaAffiliationMovementRecord
                {
                    CompanyId = companyId,
                    MovementBatchFolio = "PENDING-BATCH",
                    EmployeeId = 101,
                    SocialSecurityNumberNss = "42917500123",
                    Curp = "MEMR800512HNLND01",
                    Rfc = "MEMR800512H89",
                    EmployeeFullName = "Roberto Mendoza Morales",
                    MovementTypeCode = "08",
                    MovementTypeDescription = "Modificación de Salario por Variabilidad",
                    MovementDateUtc = new DateTime(fiscalYear, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                    IntegratedDailySalarySbc = 717.88m,
                    ExportStatus = "Pending",
                    FormattedSuaLayoutLine = "4291750012308010320260071788",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                },
                new SuaAffiliationMovementRecord
                {
                    CompanyId = companyId,
                    MovementBatchFolio = "PENDING-BATCH",
                    EmployeeId = 102,
                    SocialSecurityNumberNss = "78946210345",
                    Curp = "GARJ850920HTMRA02",
                    Rfc = "GARJ850920K23",
                    EmployeeFullName = "Juan Carlos Garza Rivas",
                    MovementTypeCode = "08",
                    MovementTypeDescription = "Modificación de Salario por Variabilidad",
                    MovementDateUtc = new DateTime(fiscalYear, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                    IntegratedDailySalarySbc = 779.48m,
                    ExportStatus = "Pending",
                    FormattedSuaLayoutLine = "7894621034508010320260077948",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM_SEED"
                }
            );
        }
    }
