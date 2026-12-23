using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.OperatorTripSettlements.Dtos;
using Vortex.Application.Features.OperatorTripSettlements.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services
{
    public partial class OperatorTripSettlementService : IOperatorTripSettlementService
    {
        private readonly VortexDbContext _dbContext;
        private readonly ITenantPolicyProvider _policyProvider;
        private readonly ITenantContext _tenantContext;
        private readonly ILogger<OperatorTripSettlementService> _logger;

        public OperatorTripSettlementService(
            VortexDbContext dbContext,
            ITenantPolicyProvider policyProvider,
            ITenantContext tenantContext,
            ILogger<OperatorTripSettlementService> logger)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
            _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<OperatorTripSettlementDashboardKpisDto> GetDashboardKpisAsync(int companyId, CancellationToken cancellationToken = default)
        {
            var settlements = await _dbContext.OperatorTripSettlements
                .AsNoTracking()
                .Where(s => s.CompanyId == companyId && !s.IsDeleted)
                .ToListAsync(cancellationToken);

            var holds = await _dbContext.OperatorTripSettlementDocumentHolds
                .AsNoTracking()
                .Where(h => h.CompanyId == companyId && !h.IsDeleted && !h.IsReleased)
                .ToListAsync(cancellationToken);

            var periods = await _dbContext.OperatorTripSettlementPeriods
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId && !p.IsDeleted)
                .ToListAsync(cancellationToken);

            var lines = await _dbContext.OperatorTripSettlementLines
                .AsNoTracking()
                .Where(l => l.CompanyId == companyId && !l.IsDeleted)
                .ToListAsync(cancellationToken);

            var mxnTotal = settlements.Where(s => s.Currency == "MXN" && s.Status != "CANCELADO").Sum(s => s.NetPayableAmount);
            var usdTotal = settlements.Where(s => s.Currency == "USD" && s.Status != "CANCELADO").Sum(s => s.NetPayableAmount);

            return new OperatorTripSettlementDashboardKpisDto
            {
                TotalDispersedAmountMxn = Math.Round(mxnTotal, 2),
                TotalDispersedAmountUsd = Math.Round(usdTotal, 2),
                TotalSettlementsCount = settlements.Count,
                PendingAuthorizationCount = settlements.Count(s => s.Status == "BORRADOR" || s.Status == "EN_REVISION"),
                ActiveDocumentHoldsCount = holds.Count,
                TotalRetainedAmount = Math.Round(holds.Sum(h => h.RetentionAmount), 2),
                SettledTripsCount = lines.Count,
                TotalFuelDeductionsAmount = Math.Round(settlements.Sum(s => s.TotalFuelExcessDeduction), 2),
                TotalAdvancesDeducted = Math.Round(settlements.Sum(s => s.TotalAdvancesDeduction), 2),
                ActivePeriodsCount = periods.Count(p => !p.IsClosed)
            };
        }

        public async Task<PagedResult<OperatorTripSettlementDto>> GetSettlementsAsync(
            int companyId,
            int? periodId,
            string? status,
            string? search,
            int page = 1,
            int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var query = _dbContext.OperatorTripSettlements
                .AsNoTracking()
                .Include(s => s.Lines)
                .Include(s => s.Expenses)
                .Include(s => s.DocumentHolds)
                .Where(s => s.CompanyId == companyId && !s.IsDeleted);

            if (periodId.HasValue && periodId.Value > 0)
                query = query.Where(s => s.SettlementPeriodId == periodId.Value);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(s => s.Status == status);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(s =>
                    s.SettlementFolio.ToLower().Contains(term) ||
                    s.OperatorName.ToLower().Contains(term) ||
                    s.TractorEconomicNumber.ToLower().Contains(term));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(s => s.SettlementDateUtc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var dtos = items.Select(MapToDto).ToList();

            return new PagedResult<OperatorTripSettlementDto>(dtos, totalCount, page, pageSize);
        }

        public async Task<OperatorTripSettlementDto?> GetSettlementByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var settlement = await _dbContext.OperatorTripSettlements
                .AsNoTracking()
                .Include(s => s.Lines)
                .Include(s => s.Expenses)
                .Include(s => s.DocumentHolds)
                .Include(s => s.AuditComments)
                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted, cancellationToken);

            return settlement == null ? null : MapToDto(settlement);
        }

        public async Task<CalculateSettlementPreviewResult> CalculateSettlementPreviewAsync(CalculateSettlementPreviewRequest request, CancellationToken cancellationToken = default)
        {
            var policy = _policyProvider.GetPolicy<IOperatorTripSettlementPolicy>(request.CompanyId);

            var (baseSalary, safetyBonus, crossBorderBonus) = policy.CalculateDriverSalary(
                request.LoadedKm,
                request.EmptyKm,
                request.BaseFreightAmount,
                request.IsB1CrossBorder);

            var (fuelDeduction, fuelExceeded, fuelVariance) = policy.CalculateFuelExcessDeduction(
                request.ActualFuelLiters,
                request.StandardFuelLiters,
                request.DieselPricePerLiter);

            var grossPay = baseSalary + safetyBonus + crossBorderBonus;

            decimal advancesDeduction = 0m;
            decimal expensesDeduction = 0m;
            foreach (var exp in request.Expenses)
            {
                if (exp.ExpenseCategory == "ANTICIPO")
                    advancesDeduction += exp.Amount;
                else
                    expensesDeduction += exp.Amount;
            }

            decimal totalHolds = 0m;
            foreach (var hold in request.DocumentHolds)
            {
                var holdAmount = hold.RetentionAmount > 0
                    ? hold.RetentionAmount
                    : policy.CalculateDocumentHoldAmount(hold.DocumentType, request.BaseFreightAmount);
                totalHolds += holdAmount;
            }

            var netPayable = grossPay - advancesDeduction - expensesDeduction - fuelDeduction - totalHolds;

            return await Task.FromResult(new CalculateSettlementPreviewResult
            {
                GrossPayAmount = Math.Round(grossPay, 2),
                SafetyBonusAmount = Math.Round(safetyBonus, 2),
                CrossBorderBonusAmount = Math.Round(crossBorderBonus, 2),
                TotalAdvancesDeduction = Math.Round(advancesDeduction, 2),
                TotalExpensesDeduction = Math.Round(expensesDeduction, 2),
                FuelDeductionAmount = Math.Round(fuelDeduction, 2),
                TotalRetainedDocumentAmount = Math.Round(totalHolds, 2),
                NetPayableAmount = Math.Round(netPayable, 2),
                HasPendingPodHold = request.DocumentHolds.Any(h => h.DocumentType.Contains("POD") || h.DocumentType.Contains("CARTA_PORTE")),
                FuelExceededTolerance = fuelExceeded,
                FuelVariancePercent = fuelVariance
            });
        }
    }
}
