using Vortex.Application.Features.CostAccountingAndBudget.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class CostAccountingAndBudgetService
{
    public async Task<Result<PagedResult<AnnualBudgetDto>>> GetAnnualBudgetsAsync(int companyId, int? fiscalYear = null, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.AnnualBudgets
                .Where(b => b.CompanyId == companyId && !b.IsDeleted);

            if (fiscalYear.HasValue && fiscalYear.Value > 0)
            {
                query = query.Where(b => b.FiscalYear == fiscalYear.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderByDescending(b => b.FiscalYear)
                .ThenBy(b => b.AccountCode)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new AnnualBudgetDto(
                    b.Id,
                    b.CompanyId,
                    b.FiscalYear,
                    b.AccountId,
                    b.AccountCode,
                    b.AccountDescription,
                    b.CostCenterId,
                    b.CostCenterCode,
                    b.January,
                    b.February,
                    b.March,
                    b.April,
                    b.May,
                    b.June,
                    b.July,
                    b.August,
                    b.September,
                    b.October,
                    b.November,
                    b.December,
                    b.TotalAnnualBudget,
                    b.TotalExecutedAmount,
                    b.TotalAnnualBudget > 0 ? Math.Round(((b.TotalExecutedAmount - b.TotalAnnualBudget) / b.TotalAnnualBudget) * 100m, 2) : 0m,
                    b.Status,
                    b.Observations,
                    b.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<PagedResult<AnnualBudgetDto>>.Success(new PagedResult<AnnualBudgetDto>(items, totalCount, pageNumber, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar presupuestos anuales para CompanyId {CompanyId}", companyId);
            return Result<PagedResult<AnnualBudgetDto>>.Failure("Error al consultar el presupuesto anual contable.");
        }
    }

    public async Task<Result<AnnualBudgetDto>> CreateAnnualBudgetAsync(CreateAnnualBudgetRequest request, string userName, CancellationToken cancellationToken = default)
    {
        try
        {
            var total = request.January + request.February + request.March + request.April +
                        request.May + request.June + request.July + request.August +
                        request.September + request.October + request.November + request.December;

            var entity = new AnnualBudget
            {
                CompanyId = request.CompanyId,
                FiscalYear = request.FiscalYear,
                AccountId = request.AccountId,
                AccountCode = request.AccountCode.Trim(),
                AccountDescription = request.AccountDescription.Trim(),
                CostCenterId = request.CostCenterId,
                CostCenterCode = request.CostCenterCode ?? string.Empty,
                January = request.January,
                February = request.February,
                March = request.March,
                April = request.April,
                May = request.May,
                June = request.June,
                July = request.July,
                August = request.August,
                September = request.September,
                October = request.October,
                November = request.November,
                December = request.December,
                TotalAnnualBudget = total,
                TotalExecutedAmount = 0.00m,
                Status = "Autorizado",
                Observations = request.Observations ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = userName
            };

            _dbContext.AnnualBudgets.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<AnnualBudgetDto>.Success(new AnnualBudgetDto(
                entity.Id,
                entity.CompanyId,
                entity.FiscalYear,
                entity.AccountId,
                entity.AccountCode,
                entity.AccountDescription,
                entity.CostCenterId,
                entity.CostCenterCode,
                entity.January,
                entity.February,
                entity.March,
                entity.April,
                entity.May,
                entity.June,
                entity.July,
                entity.August,
                entity.September,
                entity.October,
                entity.November,
                entity.December,
                entity.TotalAnnualBudget,
                entity.TotalExecutedAmount,
                0m,
                entity.Status,
                entity.Observations,
                entity.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear presupuesto anual para cuenta {AccountCode}", request.AccountCode);
            return Result<AnnualBudgetDto>.Failure("No fue posible registrar la partida presupuestal.");
        }
    }

    public async Task<Result<AnnualBudgetDto>> CreateBudgetExecutionAsync(int budgetId, decimal executedAmount, int companyId, string userName, CancellationToken cancellationToken = default)
    {
        try
        {
            var budget = await _dbContext.AnnualBudgets
                .FirstOrDefaultAsync(b => b.Id == budgetId && b.CompanyId == companyId && !b.IsDeleted, cancellationToken);

            if (budget == null)
            {
                return Result<AnnualBudgetDto>.Failure($"No se localizó la partida presupuestal {budgetId}.");
            }

            var policy = _tenantPolicyProvider.GetPolicy<ICostAccountingAndBudgetPolicy>(companyId);
            var validation = policy.ValidateBudgetVariance(budget.TotalAnnualBudget, budget.TotalExecutedAmount + executedAmount, companyId);
            if (!validation.IsValid)
            {
                return Result<AnnualBudgetDto>.Failure(validation.Reason);
            }

            budget.TotalExecutedAmount += executedAmount;
            budget.UpdatedAtUtc = DateTime.UtcNow;
            budget.UpdatedBy = userName;

            await _dbContext.SaveChangesAsync(cancellationToken);

            var variancePct = budget.TotalAnnualBudget > 0
                ? Math.Round(((budget.TotalExecutedAmount - budget.TotalAnnualBudget) / budget.TotalAnnualBudget) * 100m, 2)
                : 0m;

            return Result<AnnualBudgetDto>.Success(new AnnualBudgetDto(
                budget.Id,
                budget.CompanyId,
                budget.FiscalYear,
                budget.AccountId,
                budget.AccountCode,
                budget.AccountDescription,
                budget.CostCenterId,
                budget.CostCenterCode,
                budget.January,
                budget.February,
                budget.March,
                budget.April,
                budget.May,
                budget.June,
                budget.July,
                budget.August,
                budget.September,
                budget.October,
                budget.November,
                budget.December,
                budget.TotalAnnualBudget,
                budget.TotalExecutedAmount,
                variancePct,
                budget.Status,
                budget.Observations,
                budget.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar ejecución en presupuesto {BudgetId}", budgetId);
            return Result<AnnualBudgetDto>.Failure("Error al registrar la ejecución presupuestal.");
        }
    }

    public async Task<Result<PagedResult<BudgetOperationalGoalDto>>> GetBudgetGoalsAsync(int companyId, int? fiscalYear = null, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.BudgetOperationalGoals
                .Where(g => g.CompanyId == companyId && !g.IsDeleted);

            if (fiscalYear.HasValue && fiscalYear.Value > 0)
            {
                query = query.Where(g => g.FiscalYear == fiscalYear.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderByDescending(g => g.FiscalYear)
                .ThenBy(g => g.ConceptCode)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(g => new BudgetOperationalGoalDto(
                    g.Id,
                    g.CompanyId,
                    g.FiscalYear,
                    g.ConceptId,
                    g.ConceptCode,
                    g.ConceptName,
                    g.UnitOfMeasure,
                    g.TargetCategory,
                    g.JanuaryTarget,
                    g.FebruaryTarget,
                    g.MarchTarget,
                    g.AprilTarget,
                    g.MayTarget,
                    g.JuneTarget,
                    g.JulyTarget,
                    g.AugustTarget,
                    g.SeptemberTarget,
                    g.OctoberTarget,
                    g.NovemberTarget,
                    g.DecemberTarget,
                    g.AnnualTargetTotal,
                    g.AchievedActualTotal,
                    g.AnnualTargetTotal > 0 ? Math.Round((g.AchievedActualTotal / g.AnnualTargetTotal) * 100m, 2) : 0m,
                    g.Status,
                    g.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<PagedResult<BudgetOperationalGoalDto>>.Success(new PagedResult<BudgetOperationalGoalDto>(items, totalCount, pageNumber, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar metas operativas y presupuestales para CompanyId {CompanyId}", companyId);
            return Result<PagedResult<BudgetOperationalGoalDto>>.Failure("Error al consultar las metas presupuestales.");
        }
    }

    public async Task<Result<BudgetOperationalGoalDto>> CreateBudgetGoalAsync(CreateBudgetGoalRequest request, string userName, CancellationToken cancellationToken = default)
    {
        try
        {
            var total = request.JanuaryTarget + request.FebruaryTarget + request.MarchTarget + request.AprilTarget +
                        request.MayTarget + request.JuneTarget + request.JulyTarget + request.AugustTarget +
                        request.SeptemberTarget + request.OctoberTarget + request.NovemberTarget + request.DecemberTarget;

            var entity = new BudgetOperationalGoal
            {
                CompanyId = request.CompanyId,
                FiscalYear = request.FiscalYear,
                ConceptId = request.ConceptId,
                ConceptCode = request.ConceptCode.Trim().ToUpperInvariant(),
                ConceptName = request.ConceptName.Trim(),
                UnitOfMeasure = request.UnitOfMeasure.Trim(),
                TargetCategory = request.TargetCategory.Trim(),
                JanuaryTarget = request.JanuaryTarget,
                FebruaryTarget = request.FebruaryTarget,
                MarchTarget = request.MarchTarget,
                AprilTarget = request.AprilTarget,
                MayTarget = request.MayTarget,
                JuneTarget = request.JuneTarget,
                JulyTarget = request.JulyTarget,
                AugustTarget = request.AugustTarget,
                SeptemberTarget = request.SeptemberTarget,
                OctoberTarget = request.OctoberTarget,
                NovemberTarget = request.NovemberTarget,
                DecemberTarget = request.DecemberTarget,
                AnnualTargetTotal = total,
                AchievedActualTotal = 0.00m,
                Status = "Activa",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = userName
            };

            _dbContext.BudgetOperationalGoals.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<BudgetOperationalGoalDto>.Success(new BudgetOperationalGoalDto(
                entity.Id,
                entity.CompanyId,
                entity.FiscalYear,
                entity.ConceptId,
                entity.ConceptCode,
                entity.ConceptName,
                entity.UnitOfMeasure,
                entity.TargetCategory,
                entity.JanuaryTarget,
                entity.FebruaryTarget,
                entity.MarchTarget,
                entity.AprilTarget,
                entity.MayTarget,
                entity.JuneTarget,
                entity.JulyTarget,
                entity.AugustTarget,
                entity.SeptemberTarget,
                entity.OctoberTarget,
                entity.NovemberTarget,
                entity.DecemberTarget,
                entity.AnnualTargetTotal,
                0m,
                0m,
                entity.Status,
                entity.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar meta presupuestal {ConceptCode}", request.ConceptCode);
            return Result<BudgetOperationalGoalDto>.Failure("No fue posible registrar la meta presupuestal.");
        }
    }
}
