using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.OperatorCompensation.Dtos;
using Vortex.Application.Features.OperatorCompensation.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class OperatorCompensationService : IOperatorCompensationService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;

    public OperatorCompensationService(VortexDbContext dbContext, ITenantPolicyProvider policyProvider)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
    }


    public async Task<OperatorCompensationDashboardKpis> GetDashboardKpisAsync(int companyId, CancellationToken cancellationToken = default)
    {

        var activeScales = await _dbContext.OperatorWageScales
            .CountAsync(s => s.CompanyId == companyId && s.IsActive, cancellationToken);

        var totalRules = await _dbContext.OperatorWageMatrixRules
            .CountAsync(r => r.CompanyId == companyId && r.IsActive, cancellationToken);

        var pendingSua = await _dbContext.OperatorSuaAffiliationMovements
            .CountAsync(m => m.CompanyId == companyId && m.Status == "REGISTERED", cancellationToken);

        var debts = await _dbContext.OperatorDebtBalances
            .Where(d => d.CompanyId == companyId && d.Status == "ACTIVE")
            .ToListAsync(cancellationToken);

        int debtorCount = debts.Select(d => d.EmployeeId).Distinct().Count();
        decimal totalDebt = debts.Sum(d => d.BalanceRemaining);

        var rates = await _dbContext.OperatorWageMatrixRules
            .Where(r => r.CompanyId == companyId && r.IsActive)
            .Select(r => r.LoadedRatePerKmPrimaryOperator)
            .ToListAsync(cancellationToken);

        decimal avgRate = rates.Any() ? Math.Round(rates.Average(), 2) : 3.50m;

        return new OperatorCompensationDashboardKpis(
            TotalActiveWageScales: activeScales,
            TotalMatrixRulesCount: totalRules,
            PendingSuaMovementsCount: pendingSua,
            OperatorsWithActiveDebtCount: debtorCount,
            TotalOutstandingOperatorDebtAmount: totalDebt,
            AverageRatePerKmLoaded: avgRate
        );
    }

    public async Task<List<OperatorWageCategoryDto>> GetWageCategoriesAsync(int companyId, CancellationToken cancellationToken = default)
    {

        return await _dbContext.OperatorWageCategories
            .Where(c => c.CompanyId == companyId)
            .OrderBy(c => c.CategoryCode)
            .Select(c => new OperatorWageCategoryDto(
                c.Id,
                c.CompanyId,
                c.CategoryCode,
                c.Name,
                c.Description,
                c.GeneralLedgerAccountId,
                c.IsActive
            ))
            .ToListAsync(cancellationToken);
    }

    public async Task<OperatorWageCategoryDto> CreateWageCategoryAsync(CreateWageCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new OperatorWageCategory
        {
            CompanyId = request.CompanyId,
            CategoryCode = request.CategoryCode.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            Description = request.Description,
            GeneralLedgerAccountId = request.GeneralLedgerAccountId,
            IsActive = true
        };

        _dbContext.OperatorWageCategories.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new OperatorWageCategoryDto(
            entity.Id,
            entity.CompanyId,
            entity.CategoryCode,
            entity.Name,
            entity.Description,
            entity.GeneralLedgerAccountId,
            entity.IsActive
        );
    }

    public async Task<List<OperatorWageScaleDto>> GetWageScalesAsync(int companyId, CancellationToken cancellationToken = default)
    {

        return await _dbContext.OperatorWageScales
            .Where(s => s.CompanyId == companyId)
            .Include(s => s.MatrixRules)
            .OrderByDescending(s => s.EffectiveDate)
            .Select(s => new OperatorWageScaleDto(
                s.Id,
                s.CompanyId,
                s.Code,
                s.Name,
                s.Description,
                s.ScaleType,
                s.EffectiveDate,
                s.IsActive,
                s.MatrixRules.Count
            ))
            .ToListAsync(cancellationToken);
    }

    public async Task<OperatorWageScaleDto> CreateWageScaleAsync(CreateWageScaleRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new OperatorWageScale
        {
            CompanyId = request.CompanyId,
            Code = request.Code.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            Description = request.Description,
            ScaleType = request.ScaleType,
            EffectiveDate = request.EffectiveDate,
            IsActive = true
        };

        _dbContext.OperatorWageScales.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new OperatorWageScaleDto(
            entity.Id,
            entity.CompanyId,
            entity.Code,
            entity.Name,
            entity.Description,
            entity.ScaleType,
            entity.EffectiveDate,
            entity.IsActive,
            0
        );
    }
}
