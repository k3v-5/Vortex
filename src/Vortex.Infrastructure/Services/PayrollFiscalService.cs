using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services
{
    public partial class PayrollFiscalService : IPayrollFiscalService
    {
        private readonly VortexDbContext _dbContext;
        private readonly IEnumerable<IPayrollFiscalPolicy> _policies;
        private readonly ITenantPolicyProvider? _policyProvider;

        public PayrollFiscalService(
            VortexDbContext dbContext,
            IEnumerable<IPayrollFiscalPolicy> policies,
            ITenantPolicyProvider? policyProvider = null)
        {
            _dbContext = dbContext;
            _policies = policies;
            _policyProvider = policyProvider;
        }

        private IPayrollFiscalPolicy GetPolicy(int companyId)
        {
            if (_policyProvider != null)
            {
                return _policyProvider.GetPolicy<IPayrollFiscalPolicy>(companyId);
            }

            var strictKey = $"Policy.Strict.{nameof(IPayrollFiscalPolicy)}";
            var legacyKey = $"Policy.Specialized.{nameof(IPayrollFiscalPolicy)}";
            const string globalKey = "Tenant.OperationalProfile";

            var rules = _dbContext.TenantBusinessRules
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(r => r.CompanyId == companyId && !r.IsDeleted &&
                            (r.RuleKey == strictKey || r.RuleKey == legacyKey || r.RuleKey == globalKey))
                .ToList();

            bool? isSpecializedRule = null;
            var specific = rules.FirstOrDefault(r => r.RuleKey == strictKey) ?? rules.FirstOrDefault(r => r.RuleKey == legacyKey);
            if (specific != null)
            {
                isSpecializedRule = specific.IsActive && (specific.RuleValue == "true" || specific.RuleValue == "1");
            }
            else
            {
                var globalRule = rules.FirstOrDefault(r => r.RuleKey == globalKey);
                if (globalRule != null && globalRule.IsActive)
                {
                    isSpecializedRule = string.Equals(globalRule.RuleValue, "STRICT", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(globalRule.RuleValue, "SPECIALIZED", StringComparison.OrdinalIgnoreCase);
                }
            }

            var policy = TenantPolicyDefaults.ResolveFromCollection(_policies, companyId, p => p.CompanyId, isSpecializedRule);
            return policy ?? new PayrollFiscalDefaultPolicy();
        }

        public async Task<PayrollFiscalKpiSummaryDto> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default)
        {
            var fiscalYear = await StatutoryReferenceResolver.ResolveActiveFiscalYearAsync(_dbContext, companyId, ct: ct);

            var uma = await StatutoryReferenceResolver.ResolveStatutoryDailyRateAsync(_dbContext, companyId, "UMA", fiscalYear, ct);
            var umi = await StatutoryReferenceResolver.ResolveStatutoryDailyRateAsync(_dbContext, companyId, "UMI_INFONAVIT", fiscalYear, ct);
            var smg = await StatutoryReferenceResolver.ResolveMinimumWageGeneralAsync(_dbContext, companyId, fiscalYear, ct);
            var smBorder = await StatutoryReferenceResolver.ResolveStatutoryDailyRateAsync(_dbContext, companyId, "SALARIO_MINIMO_ZLFN", fiscalYear, ct);

            var bracketQuery = _dbContext.TaxWithholdingBracketRecords
                .AsNoTracking()
                .Where(b => !b.IsDeleted && b.IsActive && b.FiscalYear == fiscalYear && (b.CompanyId == companyId || b.CompanyId == 0));

            var bracketCompanyId = await bracketQuery.AnyAsync(b => b.CompanyId == companyId, ct) ? companyId : 0;
            var bracketCount = await bracketQuery.CountAsync(b => b.CompanyId == bracketCompanyId, ct);

            var imssQuery = _dbContext.SocialSecurityContributionRateRules
                .AsNoTracking()
                .Where(r => !r.IsDeleted && r.IsActive && r.FiscalYear == fiscalYear && (r.CompanyId == companyId || r.CompanyId == 0));

            var imssCompanyId = await imssQuery.AnyAsync(r => r.CompanyId == companyId, ct) ? companyId : 0;
            var imssRates = await imssQuery.Where(r => r.CompanyId == imssCompanyId).ToListAsync(ct);

            var avgEmployerRate = imssRates.Any() ? imssRates.Sum(r => r.EmployerRatePercentage) : 0m;

            var variabilityCount = await _dbContext.BimonthlyVariableSbcRecords
                .CountAsync(v => v.CompanyId == companyId && v.FiscalYear == fiscalYear, ct);

            var pendingSua = await _dbContext.SuaAffiliationMovementRecords
                .CountAsync(s => s.CompanyId == companyId && s.ExportStatus == "Pending", ct);

            return new PayrollFiscalKpiSummaryDto(
                CurrentUmaDaily: uma,
                CurrentUmiDaily: umi,
                MinimumWageGeneral: smg,
                MinimumWageBorder: smBorder,
                TotalTaxBracketsConfigured: bracketCount,
                ImssAverageEmployerRate: Math.Round(avgEmployerRate, 2),
                WorkersWithBimonthlyVariability: variabilityCount,
                PendingSuaMovementsCount: pendingSua
            );
        }
    }
}
