using Vortex.Infrastructure.Data;
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static partial class SpecializedOperationsPayrollCatalogSeeder
{
    public static async Task SeedAsync(VortexDbContext dbContext, int companyId, int fiscalYear = 2026, CancellationToken ct = default)
    {
        var hasPeriods = await dbContext.OperatorSchoolPayrollPeriods.AnyAsync(p => p.CompanyId == companyId && p.FiscalYear == fiscalYear, ct);
        if (hasPeriods) return;

        var policy = Vortex.Infrastructure.Tenancy.TenantPolicyProvider.ResolveIsStrictFromDb<Vortex.Domain.Policies.ISpecializedOperationsPayrollPolicy>(dbContext, companyId)
            ? (Vortex.Domain.Policies.ISpecializedOperationsPayrollPolicy)new Vortex.Domain.Policies.SpecializedOperationsPayrollSpecializedPolicy()
            : new Vortex.Domain.Policies.SpecializedOperationsPayrollStandardPolicy();
        var isStrictSox = policy.RequiresStrictSoxCompliance;

        var cadetTariff = new OperatorSchoolPayrollTariff
        {
            CompanyId = companyId,
            FiscalYear = fiscalYear,
            TariffCode = "TAR-ESC-2026-STD",
            ProgramLevel = policy.CadetProgramLevel,
            DailyStipendAmount = policy.GetDefaultCadetDailyStipend(),
            GuaranteedMinimumDailyWage = policy.CadetGuaranteedMinimumDailyWage,
            DailyImssWithholding = policy.CadetDailyImssWithholding,
            DailyUnionFeeWithholding = 5.00m,
            DailyIsrBaseSalary = policy.CadetDailyIsrBaseSalary,
            IsrWithholdingPercentage = policy.CadetIsrWithholdingPercentage,
            MealAllowanceDaily = 75.00m,
            RequiresSimulatorApproval = policy.RequiresSimulatorApprovalForCadet(),
            IsActive = true,
            CreatedBy = "SEEDER"
        };
        dbContext.OperatorSchoolPayrollTariffs.Add(cadetTariff);

        var cadetPeriod = new OperatorSchoolPayrollPeriod
        {
            CompanyId = companyId,
            FiscalYear = fiscalYear,
            PeriodNumber = 1,
            PeriodFolio = $"ESC-{fiscalYear}-P01",
            PeriodName = $"Semana 01 {fiscalYear} - Academia de Operadores",
            StartDate = new DateTime(fiscalYear, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDate = new DateTime(fiscalYear, 1, 7, 0, 0, 0, DateTimeKind.Utc),
            Status = "AUTHORIZED",
            TotalDisbursedPerceptions = isStrictSox ? 28500.00m : 18200.00m,
            TotalDisbursedDeductions = isStrictSox ? 2450.00m : 1350.00m,
            TotalNetDisbursed = isStrictSox ? 26050.00m : 16850.00m,
            TotalCadetsEnrolled = 6,
            AuthorizationToken = isStrictSox ? "AUTH-VTX-SPEC-ESC-P01" : "AUTH-VTX-STD-ESC-P01",
            CreatedBy = "SEEDER"
        };
        dbContext.OperatorSchoolPayrollPeriods.Add(cadetPeriod);
        await dbContext.SaveChangesAsync(ct);

        var cadets = new[]
        {
            (101, "Alan Gómez Morales", "CAD-001", 6.0m, 92.5m, "012180001234567891"),
            (102, "Brenda Soto Silva", "CAD-002", 6.0m, 88.0m, "012180001234567892"),
            (103, "Carlos Vega Tovar", "CAD-003", 5.0m, 76.5m, "012180001234567893")
        };

        foreach (var c in cadets)
        {
            var gross = (c.Item4 * cadetTariff.DailyStipendAmount) + (c.Item4 * cadetTariff.MealAllowanceDaily) + (c.Item5 >= 80 ? 350.00m : 0m);
            var ded = (c.Item4 * cadetTariff.DailyImssWithholding) + (c.Item4 * cadetTariff.DailyUnionFeeWithholding);
            dbContext.OperatorSchoolPayrollReceipts.Add(new OperatorSchoolPayrollReceipt
            {
                CompanyId = companyId,
                PeriodId = cadetPeriod.Id,
                OperatorId = c.Item1,
                OperatorName = c.Item2,
                OperatorEmployeeNumber = c.Item3,
                ReceiptDate = cadetPeriod.EndDate,
                DaysAttended = c.Item4,
                DaysAbsentUnjustified = 6 - c.Item4,
                DailyRate = cadetTariff.DailyStipendAmount,
                GrossPerceptions = gross,
                TotalDeductions = ded,
                NetPayment = gross - ded,
                SimulatorEvaluationScore = c.Item5,
                MeetsAttendanceIncentive = c.Item5 >= 80,
                AttendanceBonus = c.Item5 >= 80 ? 350.00m : 0m,
                Status = "AUTHORIZED",
                BankClabe = c.Item6,
                BankDepositReference = $"DEP-ESC-01-{c.Item3}",
                AuthorizationToken = cadetPeriod.AuthorizationToken,
                AuthorizedAtUtc = DateTime.UtcNow,
                AuthorizedBy = "PAYROLL_DIRECTOR",
                CreatedBy = "SEEDER"
            });
        }

        var lashingTariff = new CargoLashingTariffRule
        {
            CompanyId = companyId,
            FiscalYear = fiscalYear,
            TariffCode = "TAR-AMR-2026-STD",
            PlatformType = policy.CargoLashingPlatformType,
            DayShiftRate = policy.CargoLashingDayShiftRate,
            NightShiftRate = policy.CargoLashingNightShiftRate,
            DinnerAllowanceRate = 85.00m,
            HolidayShiftRate = policy.CargoLashingHolidayShiftRate,
            OutOfTownDayRate = policy.CargoLashingOutOfTownDayRate,
            OutOfTownNightRate = policy.CargoLashingOutOfTownNightRate,
            OutOfTownHolidayRate = policy.CargoLashingOutOfTownHolidayRate,
            HazmatRiskSurchargeRate = policy.GetCargoLashingHazmatSurchargeRate(),
            MinimumDailyGuaranteedWage = policy.CargoLashingMinimumDailyWage,
            MinimumWeeklyGuaranteedWage = policy.GetMinimumWeeklyLashingWage(),
            UnionFeePercentage = 0.025m,
            IsActive = true,
            CreatedBy = "SEEDER"
        };
        dbContext.CargoLashingTariffRules.Add(lashingTariff);

        var lashingPeriod = new CargoLashingPayrollPeriod
        {
            CompanyId = companyId,
            FiscalYear = fiscalYear,
            PeriodNumber = 1,
            PeriodFolio = $"AMR-{fiscalYear}-P01",
            PeriodName = $"Semana 01 {fiscalYear} - Trincado y Amarre de Patios",
            StartDate = new DateTime(fiscalYear, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDate = new DateTime(fiscalYear, 1, 7, 0, 0, 0, DateTimeKind.Utc),
            Status = "AUTHORIZED",
            TotalDisbursedPerceptions = isStrictSox ? 36800.00m : 24500.00m,
            TotalDisbursedDeductions = isStrictSox ? 920.00m : 612.50m,
            TotalNetDisbursed = isStrictSox ? 35880.00m : 23887.50m,
            TotalWorkersCount = 5,
            AuthorizationToken = isStrictSox ? "AUTH-VTX-SPEC-AMR-P01" : "AUTH-VTX-STD-AMR-P01",
            CreatedBy = "SEEDER"
        };
        dbContext.CargoLashingPayrollPeriods.Add(lashingPeriod);
        await dbContext.SaveChangesAsync(ct);

        var lashers = new[]
        {
            (201, "Daniel Hernández Ríos", "AMR-01", 5, 2, 0, isStrictSox ? 4 : 0, "012180009876543211"),
            (202, "Esteban Cruz Delgado", "AMR-02", 4, 3, 1, isStrictSox ? 5 : 0, "012180009876543212")
        };

        foreach (var l in lashers)
        {
            var dayPay = l.Item4 * lashingTariff.DayShiftRate;
            var nightPay = l.Item5 * lashingTariff.NightShiftRate;
            var holPay = l.Item6 * lashingTariff.HolidayShiftRate;
            var hazPay = l.Item7 * (lashingTariff.DayShiftRate * (1 + lashingTariff.HazmatRiskSurchargeRate));
            var gross = dayPay + nightPay + holPay + hazPay;
            var ded = Math.Round(gross * lashingTariff.UnionFeePercentage, 2);

            dbContext.CargoLashingPayrollReceipts.Add(new CargoLashingPayrollReceipt
            {
                CompanyId = companyId,
                PeriodId = lashingPeriod.Id,
                WorkerId = l.Item1,
                WorkerName = l.Item2,
                EmployeeNumber = l.Item3,
                ReceiptDate = lashingPeriod.EndDate,
                DayShiftsCompleted = l.Item4,
                NightShiftsCompleted = l.Item5,
                HolidayShiftsCompleted = l.Item6,
                HazmatLashingsCompleted = l.Item7,
                GrossPerceptions = gross,
                GuaranteedMinimumAdjustment = 0,
                TotalDeductions = ded,
                NetPayment = gross - ded,
                Status = "AUTHORIZED",
                BankClabe = l.Item8,
                BankDepositReference = $"DEP-AMR-01-{l.Item3}",
                AuthorizationToken = lashingPeriod.AuthorizationToken,
                AuthorizedAtUtc = DateTime.UtcNow,
                AuthorizedBy = "PAYROLL_DIRECTOR",
                CreatedBy = "SEEDER"
            });
        }

        dbContext.SpecializedProductivityBonusRules.AddRange(
            new SpecializedProductivityBonusRule
            {
                CompanyId = companyId,
                BonusCode = "BON-DIESEL-01",
                BonusName = "Bono por Rendimiento Óptimo de Diésel (km/L)",
                PositionCategory = "OPERATOR_FIFTH_WHEEL",
                CalculationMetric = "DIESEL_EFFICIENCY",
                TargetThreshold = 2.65m,
                BaseBonusAmount = 1500.00m,
                OverachievementBonusAmount = 2500.00m,
                IsTaxable = true,
                IsActive = true,
                CreatedBy = "SEEDER"
            },
            new SpecializedProductivityBonusRule
            {
                CompanyId = companyId,
                BonusCode = "BON-OTD-01",
                BonusName = "Bono por Cero Demoras en Citas de Entrega (OTD)",
                PositionCategory = "OPERATOR_FULL",
                CalculationMetric = "ON_TIME_DELIVERY",
                TargetThreshold = 95.00m,
                BaseBonusAmount = 1200.00m,
                OverachievementBonusAmount = 1800.00m,
                IsTaxable = true,
                IsActive = true,
                CreatedBy = "SEEDER"
            },
            new SpecializedProductivityBonusRule
            {
                CompanyId = companyId,
                BonusCode = "BON-SAFETY-01",
                BonusName = "Premio Cero Incidentes y Manejo Defensivo",
                PositionCategory = "OPERATOR_ROAD",
                CalculationMetric = "ACCIDENT_FREE",
                TargetThreshold = 100.00m,
                BaseBonusAmount = 2000.00m,
                OverachievementBonusAmount = 3000.00m,
                IsTaxable = false,
                IsActive = true,
                CreatedBy = "SEEDER"
            }
        );

        dbContext.CorporateBenefitPackageRules.AddRange(
            new CorporateBenefitPackageRule
            {
                CompanyId = companyId,
                PackageCode = "PREST-OPE-CARRETERA",
                PackageName = "Paquete Integral Operadores de Carretera",
                ApplicableCategory = "OPERATOR_ROAD",
                GroceryVoucherMonthlyAmount = policy.GroceryVoucherRoadAmount,
                SavingsFundEmployerMatchPercentage = policy.SavingsFundRoadMatchPercentage,
                LifeInsuranceCoverageAmount = policy.LifeInsuranceRoadCoverage,
                TransportationStipendDailyAmount = 80.00m,
                MajorMedicalInsuranceCoverage = policy.MajorMedicalRoadCoverage,
                IsActive = true,
                CreatedBy = "SEEDER"
            },
            new CorporateBenefitPackageRule
            {
                CompanyId = companyId,
                PackageCode = "PREST-YARD-TALLER",
                PackageName = "Paquete Personal de Patios y Mantenimiento",
                ApplicableCategory = "MECHANIC_YARD",
                GroceryVoucherMonthlyAmount = policy.GroceryVoucherYardAmount,
                SavingsFundEmployerMatchPercentage = policy.SavingsFundYardMatchPercentage,
                LifeInsuranceCoverageAmount = policy.LifeInsuranceYardCoverage,
                TransportationStipendDailyAmount = 60.00m,
                MajorMedicalInsuranceCoverage = policy.MajorMedicalYardCoverage,
                IsActive = true,
                CreatedBy = "SEEDER"
            }
        );

        dbContext.FleetGroupDeductionRules.AddRange(
            new FleetGroupDeductionRule
            {
                CompanyId = companyId,
                DeductionCode = "DED-RADIO-SAT",
                DeductionName = "Cuota Semanal de Radio y Enlace Satelital Móvil",
                TargetGroup = "ALL_OPERATORS",
                DeductionType = "FIXED_AMOUNT",
                AmountOrPercentage = 75.00m,
                Frequency = "WEEKLY",
                SatDeductionKey = "004",
                AccountingAccountCode = "2105-001-002",
                RequiresSoxTokenToModify = isStrictSox,
                IsActive = true,
                CreatedBy = "SEEDER"
            },
            new FleetGroupDeductionRule
            {
                CompanyId = companyId,
                DeductionCode = "DED-FONDO-HERRAMIENTA",
                DeductionName = "Fondo de Reposición de Herramientas y Candados de Quinta Rueda",
                TargetGroup = "FLATBED_FLEET",
                DeductionType = "FIXED_AMOUNT",
                AmountOrPercentage = 50.00m,
                Frequency = "WEEKLY",
                SatDeductionKey = "004",
                AccountingAccountCode = "2105-001-005",
                RequiresSoxTokenToModify = isStrictSox,
                IsActive = true,
                CreatedBy = "SEEDER"
            }
        );

        dbContext.ExtraordinaryPayrollReceiptRecords.Add(new ExtraordinaryPayrollReceiptRecord
        {
            CompanyId = companyId,
            ReceiptFolio = "REC-EXT-20260115-1001",
            EmployeeId = 501,
            EmployeeName = "Fernando Almaguer Lozano",
            EmployeeNumber = "OPE-501",
            ReceiptType = "TRIP_LIQUIDATION_LINKED",
            LinkedTripLiquidationId = 9021,
            IssueDate = new DateTime(fiscalYear, 1, 15, 0, 0, 0, DateTimeKind.Utc),
            TotalPerceptions = 8500.00m,
            TotalDeductions = 1200.00m,
            NetAmount = 7300.00m,
            ReasonDescription = "Complemento de liquidación viaje Nuevo Laredo - CDMX por maniobra extraordinaria nocturna",
            Status = "AUTHORIZED",
            CfdiUuid = Guid.NewGuid().ToString().ToUpperInvariant(),
            AuthorizationToken = isStrictSox ? "AUTH-VTX-SPEC-EXT-9021" : "AUTH-VTX-STD-EXT-9021",
            AuthorizedAtUtc = DateTime.UtcNow,
            AuthorizedBy = "PAYROLL_DIRECTOR",
            CreatedBy = "SEEDER"
        });

        await dbContext.SaveChangesAsync(ct);
    }
}
