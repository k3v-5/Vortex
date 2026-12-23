using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class BankingAndReconciliationService : IBankingAndReconciliationService
{
    private readonly VortexDbContext _context;
    private readonly ILogger<BankingAndReconciliationService> _logger;

    public BankingAndReconciliationService(
        VortexDbContext context,
        ILogger<BankingAndReconciliationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    private IBankingAndReconciliationPolicy GetPolicy(int companyId)
    {
        var rule = _context.TenantBusinessRules
            .AsNoTracking()
            .FirstOrDefault(r => r.CompanyId == companyId &&
                                 (r.RuleKey == "Banking.Policy" || r.RuleKey == "Tenant.OperationalProfile" || r.RuleKey == "Tenant.Profile") &&
                                 r.IsActive && !r.IsDeleted);

        if (rule?.RuleValue?.Contains("STRICT", StringComparison.OrdinalIgnoreCase) == true ||
            rule?.RuleValue?.Contains("SPECIALIZED", StringComparison.OrdinalIgnoreCase) == true)
        {
            return new StrictProfileBankingPolicy();
        }

        return new DefaultBankingPolicy();
    }

    public async Task<Result<BankingKpiSummaryDto>> GetKpiSummaryAsync(int companyId, CancellationToken ct = default)
    {

        var totalInstitutions = await _context.BankingInstitutions.CountAsync(b => b.CompanyId == companyId, ct);
        var activeAccounts = await _context.CompanyBankAccounts.CountAsync(a => a.CompanyId == companyId && a.Status == "ACTIVA", ct);

        var mxnLiquidity = await _context.CompanyBankAccounts
            .Where(a => a.CompanyId == companyId && a.Currency == "MXN" && a.Status == "ACTIVA")
            .SumAsync(a => (decimal?)a.CurrentBalance, ct) ?? 0m;

        var usdLiquidity = await _context.CompanyBankAccounts
            .Where(a => a.CompanyId == companyId && a.Currency == "USD" && a.Status == "ACTIVA")
            .SumAsync(a => (decimal?)a.CurrentBalance, ct) ?? 0m;

        var pendingTransfers = await _context.InterbankTransferRecords
            .CountAsync(t => t.CompanyId == companyId && t.Status == "REGISTRADO", ct);

        var activeReconciliations = await _context.BankReconciliationPeriods
            .CountAsync(p => p.CompanyId == companyId && p.Status == "ABIERTA", ct);

        var unreconciledMovs = await _context.TreasuryMovementRecords
            .CountAsync(m => m.CompanyId == companyId && !m.IsReconciled, ct);

        var summary = new BankingKpiSummaryDto(
            totalInstitutions,
            activeAccounts,
            mxnLiquidity,
            usdLiquidity,
            pendingTransfers,
            activeReconciliations,
            unreconciledMovs
        );

        return Result<BankingKpiSummaryDto>.Success(summary);
    }

    private static string ComputeSha256(string raw)
    {
        return Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(raw);
    }
}
