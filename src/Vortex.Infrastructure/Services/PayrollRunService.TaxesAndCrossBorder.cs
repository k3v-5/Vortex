using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Features.PayrollRuns.DTOs;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class PayrollRunService
{
    public async Task<Result<StatePayrollTaxConfigDto>> UpdateStateTaxConfigAsync(int companyId, UpsertStateTaxConfigRequest request, CancellationToken ct = default)
    {
        try
        {
            var config = await _dbContext.StatePayrollTaxConfigs
                .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.StateCode == request.StateCode && !c.IsDeleted, ct);

            decimal totalEffective = request.TaxRatePercentage + request.SurchargeOrEcologicalRatePercentage;

            if (config == null)
            {
                config = new StatePayrollTaxConfig
                {
                    CompanyId = companyId,
                    StateCode = request.StateCode.ToUpperInvariant(),
                    StateName = request.StateName,
                    TaxRatePercentage = request.TaxRatePercentage,
                    SurchargeOrEcologicalRatePercentage = request.SurchargeOrEcologicalRatePercentage,
                    TotalEffectiveRate = totalEffective,
                    AllowsExemptBonuses = request.AllowsExemptBonuses,
                    LegalTreasuryKey = request.LegalTreasuryKey ?? string.Empty,
                    IsActive = true,
                    CreatedBy = "SYSTEM",
                    CreatedAtUtc = DateTime.UtcNow
                };
                _dbContext.StatePayrollTaxConfigs.Add(config);
            }
            else
            {
                config.StateName = request.StateName;
                config.TaxRatePercentage = request.TaxRatePercentage;
                config.SurchargeOrEcologicalRatePercentage = request.SurchargeOrEcologicalRatePercentage;
                config.TotalEffectiveRate = totalEffective;
                config.AllowsExemptBonuses = request.AllowsExemptBonuses;
                config.LegalTreasuryKey = request.LegalTreasuryKey ?? config.LegalTreasuryKey;
                config.UpdatedAtUtc = DateTime.UtcNow;
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<StatePayrollTaxConfigDto>.Success(MapStateTaxToDto(config));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error configurando impuesto estatal para empresa {CompanyId}", companyId);
            return Result<StatePayrollTaxConfigDto>.Failure("Error al guardar la configuración de impuesto estatal.");
        }
    }

    public async Task<List<StatePayrollTaxConfigDto>> GetStateTaxConfigsAsync(int companyId, CancellationToken ct = default)
    {
        var items = await _dbContext.StatePayrollTaxConfigs
            .Where(c => c.CompanyId == companyId && !c.IsDeleted)
            .OrderBy(c => c.StateCode)
            .ToListAsync(ct);

        if (!items.Any())
        {
            var defaults = new List<StatePayrollTaxConfig>
            {
                new() { CompanyId = companyId, StateCode = "NL", StateName = "Nuevo León", TaxRatePercentage = 0.03m, TotalEffectiveRate = 0.03m, LegalTreasuryKey = "ISN-NL-01", IsActive = true },
                new() { CompanyId = companyId, StateCode = "TAM", StateName = "Tamaulipas", TaxRatePercentage = 0.03m, TotalEffectiveRate = 0.03m, LegalTreasuryKey = "ISN-TAM-01", IsActive = true },
                new() { CompanyId = companyId, StateCode = "COA", StateName = "Coahuila", TaxRatePercentage = 0.02m, TotalEffectiveRate = 0.02m, LegalTreasuryKey = "ISN-COA-01", IsActive = true },
                new() { CompanyId = companyId, StateCode = "CDMX", StateName = "Ciudad de México", TaxRatePercentage = 0.03m, TotalEffectiveRate = 0.03m, LegalTreasuryKey = "ISN-CDMX-01", IsActive = true }
            };
            _dbContext.StatePayrollTaxConfigs.AddRange(defaults);
            await _dbContext.SaveChangesAsync(ct);
            items = defaults;
        }

        return items.Select(MapStateTaxToDto).ToList();
    }

    public async Task<Result<CrossBorderPayrollBatchDto>> GenerateCrossBorderBatchAsync(int companyId, GenerateCrossBorderBatchRequest request, CancellationToken ct = default)
    {
        try
        {
            string folio = $"USA-{request.FiscalYear}-{request.PeriodNumber:D2}";
            var policy = _policyProvider.GetPolicy<IPayrollRunPolicy>(companyId);

            if (policy.EnforceCrossBorderUsdValidation() && request.ExchangeRateUsdMxn <= 0)
            {
                return Result<CrossBorderPayrollBatchDto>.Failure("Política binacional Seguridad: Debe especificarse una tasa de cambio oficial DOF válida.");
            }

            int driverCount = 5;
            decimal grossUsd = 12500.00m;
            decimal withholdingUsd = Math.Round(grossUsd * 0.15m, 2);
            decimal netUsd = grossUsd - withholdingUsd;
            decimal grossMxn = Math.Round(grossUsd * request.ExchangeRateUsdMxn, 2);

            var batch = new CrossBorderPayrollBatch
            {
                CompanyId = companyId,
                BatchFolio = folio,
                FiscalYear = request.FiscalYear,
                PeriodNumber = request.PeriodNumber,
                Description = request.Description,
                ExchangeRateUsdMxn = request.ExchangeRateUsdMxn,
                TotalDriversCount = driverCount,
                TotalGrossUsd = grossUsd,
                TotalGrossMxnEquivalent = grossMxn,
                TotalWithholdingUsd = withholdingUsd,
                TotalNetPayableUsd = netUsd,
                PaymentStatus = CrossBorderPaymentStatus.LayoutGenerado,
                AchPaymentBatchReference = $"ACH-{DateTime.UtcNow:yyyyMMdd}-{folio}",
                CreatedBy = "SYSTEM",
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.CrossBorderPayrollBatches.Add(batch);
            await _dbContext.SaveChangesAsync(ct);

            return Result<CrossBorderPayrollBatchDto>.Success(MapCrossBorderToDto(batch));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generando lote de nómina USA para empresa {CompanyId}", companyId);
            return Result<CrossBorderPayrollBatchDto>.Failure("Error al generar la nómina de operadores transfronterizos.");
        }
    }

    public async Task<PagedResult<CrossBorderPayrollBatchDto>> GetCrossBorderBatchesPagedAsync(int companyId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _dbContext.CrossBorderPayrollBatches
            .Where(b => b.CompanyId == companyId && !b.IsDeleted)
            .OrderByDescending(b => b.FiscalYear)
            .ThenByDescending(b => b.PeriodNumber);

        int total = await query.CountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        return PagedResult<CrossBorderPayrollBatchDto>.Create(items.Select(MapCrossBorderToDto).ToList(), total, page, pageSize);
    }

    public async Task<Result<OperatorSalaryBandCategoryDto>> UpdateOperatorSalaryBandAsync(int companyId, UpsertOperatorSalaryBandRequest request, CancellationToken ct = default)
    {
        try
        {
            var band = await _dbContext.OperatorSalaryBandCategories
                .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.CategoryCode == request.CategoryCode && !b.IsDeleted, ct);

            if (band == null)
            {
                band = new OperatorSalaryBandCategory
                {
                    CompanyId = companyId,
                    CategoryCode = request.CategoryCode.ToUpperInvariant(),
                    CategoryName = request.CategoryName,
                    OperationType = request.OperationType ?? "FORANEO",
                    BaseSalaryWeekly = request.BaseSalaryWeekly,
                    GuaranteedDailyRate = request.GuaranteedDailyRate,
                    RatePerKilometer = request.RatePerKilometer,
                    PerformanceFuelBonusTarget = request.PerformanceFuelBonusTarget,
                    FuelBonusAmountPerTarget = request.FuelBonusAmountPerTarget,
                    IsActive = true,
                    CreatedBy = "SYSTEM",
                    CreatedAtUtc = DateTime.UtcNow
                };
                _dbContext.OperatorSalaryBandCategories.Add(band);
            }
            else
            {
                band.CategoryName = request.CategoryName;
                band.OperationType = request.OperationType ?? band.OperationType;
                band.BaseSalaryWeekly = request.BaseSalaryWeekly;
                band.GuaranteedDailyRate = request.GuaranteedDailyRate;
                band.RatePerKilometer = request.RatePerKilometer;
                band.PerformanceFuelBonusTarget = request.PerformanceFuelBonusTarget;
                band.FuelBonusAmountPerTarget = request.FuelBonusAmountPerTarget;
                band.UpdatedAtUtc = DateTime.UtcNow;
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<OperatorSalaryBandCategoryDto>.Success(MapOperatorBandToDto(band));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error configurando categoría salarial de operador para empresa {CompanyId}", companyId);
            return Result<OperatorSalaryBandCategoryDto>.Failure("Error al guardar la categoría salarial de operador.");
        }
    }

    public async Task<List<OperatorSalaryBandCategoryDto>> GetOperatorSalaryBandsAsync(int companyId, CancellationToken ct = default)
    {
        var items = await _dbContext.OperatorSalaryBandCategories
            .Where(b => b.CompanyId == companyId && !b.IsDeleted)
            .OrderBy(b => b.CategoryCode)
            .ToListAsync(ct);

        if (!items.Any())
        {
            var defaults = new List<OperatorSalaryBandCategory>
            {
                new() { CompanyId = companyId, CategoryCode = "OP-FORANEO-A", CategoryName = "Operador Foráneo Sencillo A", OperationType = "FORANEO", BaseSalaryWeekly = 4200.00m, GuaranteedDailyRate = 600.00m, RatePerKilometer = 2.10m, PerformanceFuelBonusTarget = 2.65m, FuelBonusAmountPerTarget = 500.00m, IsActive = true },
                new() { CompanyId = companyId, CategoryCode = "OP-FULL-A", CategoryName = "Operador Full / Doble Semirremolque", OperationType = "FULL", BaseSalaryWeekly = 5250.00m, GuaranteedDailyRate = 750.00m, RatePerKilometer = 2.45m, PerformanceFuelBonusTarget = 2.15m, FuelBonusAmountPerTarget = 750.00m, IsActive = true },
                new() { CompanyId = companyId, CategoryCode = "OP-TRANSFER-USA", CategoryName = "Operador Cruce Fronterizo / Transfer", OperationType = "TRANSFER", BaseSalaryWeekly = 6000.00m, GuaranteedDailyRate = 857.14m, RatePerKilometer = 2.80m, PerformanceFuelBonusTarget = 2.50m, FuelBonusAmountPerTarget = 800.00m, IsActive = true }
            };
            _dbContext.OperatorSalaryBandCategories.AddRange(defaults);
            await _dbContext.SaveChangesAsync(ct);
            items = defaults;
        }

        return items.Select(MapOperatorBandToDto).ToList();
    }

    public async Task<List<PayrollCostCenterItemDto>> GetCostCenterDistributionAsync(int companyId, CancellationToken ct = default)
    {
        var items = await _dbContext.PayrollCostCenterItems
            .Where(c => c.CompanyId == companyId && !c.IsDeleted)
            .OrderBy(c => c.CostCenterCode)
            .ToListAsync(ct);

        if (!items.Any())
        {
            var defaults = new List<PayrollCostCenterItem>
            {
                new() { CompanyId = companyId, CostCenterCode = "CC-TRF-01", CostCenterName = "Tráfico y Operación Foránea", DepartmentCode = "TRAFICO", TotalPerceptionsAllocated = 350000.00m, TotalDeductionsAllocated = 68000.00m, TotalNetAllocated = 282000.00m, AccountingLedgerAccount = "5101-001", IsActive = true },
                new() { CompanyId = companyId, CostCenterCode = "CC-TLL-01", CostCenterName = "Mantenimiento y Talleres", DepartmentCode = "MANTENIMIENTO", TotalPerceptionsAllocated = 120000.00m, TotalDeductionsAllocated = 24000.00m, TotalNetAllocated = 96000.00m, AccountingLedgerAccount = "5102-001", IsActive = true },
                new() { CompanyId = companyId, CostCenterCode = "CC-ADM-01", CostCenterName = "Administración y Corporativo", DepartmentCode = "ADMIN", TotalPerceptionsAllocated = 180000.00m, TotalDeductionsAllocated = 36000.00m, TotalNetAllocated = 144000.00m, AccountingLedgerAccount = "5201-001", IsActive = true }
            };
            _dbContext.PayrollCostCenterItems.AddRange(defaults);
            await _dbContext.SaveChangesAsync(ct);
            items = defaults;
        }

        return items.Select(MapCostCenterToDto).ToList();
    }
}
