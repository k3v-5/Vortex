using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class AccountingBudgetAndXmlLedgerService : IAccountingBudgetAndXmlLedgerService
{
    private readonly VortexDbContext _db;
    private readonly ITenantPolicyProvider _policyProvider;

    public AccountingBudgetAndXmlLedgerService(VortexDbContext db, ITenantPolicyProvider policyProvider)
    {
        _db = db;
        _policyProvider = policyProvider;
    }

    public async Task<Result<AccountingBudgetAndXmlLedgerSummaryDto>> GetSummaryAsync(int companyId, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);
        var policy = _policyProvider.GetPolicy<IAccountingBudgetAndXmlLedgerPolicy>(companyId);

        var budgets = await _db.AccountingAnnualBudgets.IgnoreQueryFilters()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .ToListAsync(ct);

        var periods = await _db.AccountingPeriodBalanceRecords.IgnoreQueryFilters()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .ToListAsync(ct);

        var xmlCount = await _db.SatElectronicAccountingXmlSubmissions.IgnoreQueryFilters()
            .CountAsync(x => x.CompanyId == companyId && !x.IsDeleted, ct);

        var batchCount = await _db.JournalPolicyRegenerationBatches.IgnoreQueryFilters()
            .CountAsync(x => x.CompanyId == companyId && !x.IsDeleted, ct);

        var totalAllocated = budgets.Sum(x => x.TotalAnnualBudget);
        var totalExecuted = budgets.Sum(x => x.ExecutedAmountYtd);
        var globalPct = totalAllocated > 0 ? Math.Round((totalExecuted / totalAllocated) * 100m, 2) : 0m;

        var openPeriods = periods.Count(x => x.PeriodLockStatus == "ABIERTO");
        var closedPeriods = periods.Count(x => x.PeriodLockStatus != "ABIERTO");

        return Result<AccountingBudgetAndXmlLedgerSummaryDto>.Success(new AccountingBudgetAndXmlLedgerSummaryDto(
            companyId,
            totalAllocated,
            totalExecuted,
            globalPct,
            openPeriods,
            closedPeriods,
            xmlCount,
            batchCount,
            policy.PolicyName
        ));
    }

    private static AccountingAnnualBudgetDto MapBudget(AccountingAnnualBudget x) => new(
        x.Id, x.CompanyId, x.FiscalYear, x.AccountId, x.AccountCode, x.AccountName, x.CostCenterCode,
        x.JanuaryBudget, x.FebruaryBudget, x.MarchBudget, x.AprilBudget, x.MayBudget, x.JuneBudget,
        x.JulyBudget, x.AugustBudget, x.SeptemberBudget, x.OctoberBudget, x.NovemberBudget, x.DecemberBudget,
        x.TotalAnnualBudget, x.ExecutedAmountYtd, x.RemainingBudgetAmount, x.ExecutionPercentage,
        x.Status, x.Notes, x.CreatedAtUtc
    );

    private async Task LogAuditAsync(int companyId, string entityName, int entityId, string action, string details, CancellationToken ct)
    {
        var hash = ComputeSha256($"{companyId}:{entityName}:{entityId}:{action}:{details}:{DateTime.UtcNow:O}");
        await _db.AccountingBudgetAndLedgerAuditLogs.AddAsync(new AccountingBudgetAndLedgerAuditLog
        {
            CompanyId = companyId,
            EntityName = entityName,
            EntityId = entityId,
            ActionType = action,
            PerformedBy = "Contraloría General",
            PerformedAtUtc = DateTime.UtcNow,
            Details = details.Length > 490 ? details[..490] : details,
            DigitalSignatureHash = hash
        }, ct);
    }

    private static string ComputeSha256(string input)
    {
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(input);
        return Convert.ToHexString(sha.ComputeHash(bytes));
    }
}
