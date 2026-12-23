using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static class OperatorCompensationCatalogSeeder
{
    public static async Task SeedAsync(VortexDbContext dbContext, int companyId, CancellationToken cancellationToken = default)
    {
        if (await dbContext.OperatorWageCategories.IgnoreQueryFilters().AnyAsync(c => c.CompanyId == companyId, cancellationToken))
            return;

        var cat1 = new OperatorWageCategory
        {
            CompanyId = companyId,
            CategoryCode = "CAT-OP-FORANEO-A",
            Name = "Operador Foráneo Quinta Rueda A",
            Description = "Operador de larga distancia con más de 3 años de antigüedad y certificación Seguridad.",
            IsActive = true
        };
        var cat2 = new OperatorWageCategory
        {
            CompanyId = companyId,
            CategoryCode = "CAT-OP-FULL-B",
            Name = "Operador Full / Doble Semirremolque",
            Description = "Operador certificado con licencia tipo E para configuraciones articuladas T3-S2-R4.",
            IsActive = true
        };
        dbContext.OperatorWageCategories.AddRange(cat1, cat2);
        await dbContext.SaveChangesAsync(cancellationToken);

        var scale = new OperatorWageScale
        {
            CompanyId = companyId,
            Code = "TAB-CARRETERO-2026",
            Name = "Tabulador General de Rutas Nacionales 2026",
            Description = "Tabulador estándar por tramo kilométrico cargado y vacío.",
            ScaleType = "KILOMETER",
            EffectiveDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            IsActive = true
        };
        dbContext.OperatorWageScales.Add(scale);
        await dbContext.SaveChangesAsync(cancellationToken);

        var rule1 = new OperatorWageMatrixRule
        {
            CompanyId = companyId,
            WageScaleId = scale.Id,
            WageCategoryId = cat1.Id,
            RuleName = "Ruta Corta 0 - 400 KM",
            MinKilometers = 0,
            MaxKilometers = 400,
            LoadedRatePerKmPrimaryOperator = 3.80m,
            EmptyRatePerKmPrimaryOperator = 2.40m,
            LoadedRatePerKmSecondaryOperator = 2.00m,
            EmptyRatePerKmSecondaryOperator = 1.30m,
            HazMatLoadedSurchargePerKm = 0.50m,
            FullDoubleTrailerSurchargePerKm = 0.60m,
            BorderTransferFixedBonus = 800.00m,
            EffectiveFrom = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            IsActive = true
        };
        var rule2 = new OperatorWageMatrixRule
        {
            CompanyId = companyId,
            WageScaleId = scale.Id,
            WageCategoryId = cat1.Id,
            RuleName = "Ruta Mediana 401 - 1000 KM",
            MinKilometers = 401,
            MaxKilometers = 1000,
            LoadedRatePerKmPrimaryOperator = 3.40m,
            EmptyRatePerKmPrimaryOperator = 2.10m,
            LoadedRatePerKmSecondaryOperator = 1.80m,
            EmptyRatePerKmSecondaryOperator = 1.20m,
            HazMatLoadedSurchargePerKm = 0.45m,
            FullDoubleTrailerSurchargePerKm = 0.55m,
            BorderTransferFixedBonus = 1000.00m,
            EffectiveFrom = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            IsActive = true
        };
        var rule3 = new OperatorWageMatrixRule
        {
            CompanyId = companyId,
            WageScaleId = scale.Id,
            WageCategoryId = cat2.Id,
            RuleName = "Ruta Larga > 1000 KM",
            MinKilometers = 1001,
            MaxKilometers = 99999,
            LoadedRatePerKmPrimaryOperator = 3.10m,
            EmptyRatePerKmPrimaryOperator = 1.95m,
            LoadedRatePerKmSecondaryOperator = 1.65m,
            EmptyRatePerKmSecondaryOperator = 1.10m,
            HazMatLoadedSurchargePerKm = 0.40m,
            FullDoubleTrailerSurchargePerKm = 0.50m,
            BorderTransferFixedBonus = 1200.00m,
            EffectiveFrom = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            IsActive = true
        };
        dbContext.OperatorWageMatrixRules.AddRange(rule1, rule2, rule3);

        var baseConfig = new OperatorBaseSalaryConfiguration
        {
            CompanyId = companyId,
            WorkerType = "OPERATOR_LONG_HAUL",
            TripType = "LONG_HAUL",
            GuaranteedWeeklySalary = 3500.00m,
            MinimumDailyWage = 650.00m,
            PunctualityBonusWeekly = 500.00m,
            SafetyFuelPerformanceBonusPerKm = 0.25m,
            IsActive = true
        };
        dbContext.OperatorBaseSalaryConfigurations.Add(baseConfig);

        var suaMov = new OperatorSuaAffiliationMovement
        {
            CompanyId = companyId,
            EmployeeId = 1,
            EmployeeNumber = "OP-1001",
            FullName = "Carlos Ramirez Gomez",
            SocialSecurityNumber = "12987654321",
            Curp = "RAGC850315HNLMR01",
            MovementType = "WAGE_MODIFICATION",
            PreviousContributionWageSbc = 820.00m,
            NewContributionWageSbc = 910.00m,
            MovementDate = DateTime.UtcNow.Date,
            IsExportedToSua = false,
            Status = "REGISTERED",
            Notes = "Ajuste anual por revisión de tabulador salarial."
        };
        dbContext.OperatorSuaAffiliationMovements.Add(suaMov);

        var debt = new OperatorDebtBalance
        {
            CompanyId = companyId,
            EmployeeId = 2,
            EmployeeNumber = "OP-1002",
            DebtType = "DIESEL_DEFICIT",
            FolioReference = "DEV-DSL-2026-0045",
            OriginalAmount = 3200.00m,
            BalanceRemaining = 1600.00m,
            MaxDeductionPerSettlement = 800.00m,
            IsRestructured = true,
            Status = "ACTIVE"
        };
        dbContext.OperatorDebtBalances.Add(debt);

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
