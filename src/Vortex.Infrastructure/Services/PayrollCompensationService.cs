using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.PayrollCompensation.DTOs;
using Vortex.Application.Features.PayrollCompensation.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class PayrollCompensationService : IPayrollCompensationService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<PayrollCompensationService> _logger;

    public PayrollCompensationService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ILogger<PayrollCompensationService> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<PayrollCompensationKpiSummaryDto>> GetKpiSummaryAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var batches = await _context.AnnualBonusBatches
                .AsNoTracking()
                .Where(b => b.CompanyId == companyId)
                .ToListAsync(ct);

            decimal totalProjected = batches.Sum(b => b.TotalGrossAmount);
            int totalBatches = batches.Count;
            int stampedBatches = batches.Count(b => b.Status == AnnualBonusBatchStatus.StampedCfdi);
            decimal stampedPct = totalBatches > 0 ? Math.Round((decimal)stampedBatches / totalBatches * 100m, 2) : 0m;

            int totalSeverance = await _context.EmploymentSeveranceSettlements
                .AsNoTracking()
                .Where(s => s.CompanyId == companyId)
                .CountAsync(ct);

            decimal totalDeductions = await _context.PayrollScheduledDeductions
                .AsNoTracking()
                .Where(d => d.CompanyId == companyId && d.IsActive)
                .SumAsync(d => (decimal?)d.BalanceRemaining, ct) ?? 0m;

            var avgSeniority = await _context.AnnualBonusEmployeeReceipts
                .AsNoTracking()
                .Where(r => r.CompanyId == companyId)
                .AverageAsync(r => (decimal?)r.SeniorityYears, ct) ?? 3.5m;

            var summary = new PayrollCompensationKpiSummaryDto(
                TotalBonusProjected: totalProjected,
                TotalBonusStampedPercentage: stampedPct,
                TotalSeveranceSettlementsCount: totalSeverance,
                TotalActiveDeductionsBalance: totalDeductions,
                AverageSeniorityYears: Math.Round(avgSeniority, 1)
            );

            return Result<PayrollCompensationKpiSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculando KPIs de compensaciones para empresa {CompanyId}", companyId);
            return Result<PayrollCompensationKpiSummaryDto>.Failure("No fue posible calcular los indicadores de compensación y finiquitos.");
        }
    }
}
