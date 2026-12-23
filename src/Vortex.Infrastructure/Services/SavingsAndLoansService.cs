using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.SavingsAndLoans.DTOs;
using Vortex.Application.Features.SavingsAndLoans.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class SavingsAndLoansService : ISavingsAndLoansService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<SavingsAndLoansService> _logger;

    public SavingsAndLoansService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<SavingsAndLoansService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    #region Resumen Ejecutivo

    public async Task<Result<SavingsAndLoansSummaryDto>> GetSummaryAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            int activePeriods = await _dbContext.SavingsFundCycles
                .CountAsync(p => p.CompanyId == companyId && p.Status == "ACTIVO" && !p.IsDeleted, ct);

            int enrolledWorkers = await _dbContext.EmployeeSavingsAccounts
                .CountAsync(a => a.CompanyId == companyId && a.Status == "ACTIVO" && !a.IsDeleted, ct);

            decimal totalSavings = await _dbContext.EmployeeSavingsAccounts
                .Where(a => a.CompanyId == companyId && !a.IsDeleted)
                .SumAsync(a => a.TotalAccumulatedSavings, ct);

            var activeLoans = await _dbContext.SavingsLoans
                .Where(l => l.CompanyId == companyId && l.Status == "ACTIVO" && !l.IsDeleted)
                .ToListAsync(ct);

            int activeLoansCount = activeLoans.Count;
            decimal totalLoansBalance = activeLoans.Sum(l => l.TotalAmountPayable - l.TotalAmountPaid);

            var activeSupports = await _dbContext.OperatorEconomicSupports
                .Where(s => s.CompanyId == companyId && s.Status == "ACTIVO" && !s.IsDeleted)
                .ToListAsync(ct);

            int activeSupportsCount = activeSupports.Count;
            decimal totalSupportsDisbursed = activeSupports.Sum(s => s.TotalAmountApproved);

            int activeAgreements = await _dbContext.SupplierCommercialAgreements
                .CountAsync(a => a.CompanyId == companyId && a.Status == "ACTIVO" && !a.IsDeleted, ct);

            var summary = new SavingsAndLoansSummaryDto(
                activePeriods,
                enrolledWorkers,
                totalSavings,
                activeLoansCount,
                totalLoansBalance,
                activeSupportsCount,
                totalSupportsDisbursed,
                activeAgreements);

            return Result<SavingsAndLoansSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs ejecutivos de caja de ahorro en empresa {CompanyId}", companyId);
            return Result<SavingsAndLoansSummaryDto>.Failure($"Error al calcular KPIs: {ex.Message}");
        }
    }

    #endregion
}
