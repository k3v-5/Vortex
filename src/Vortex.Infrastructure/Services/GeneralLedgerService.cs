using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class GeneralLedgerService : IGeneralLedgerService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateJournalEntryCommand> _createEntryValidator;
    private readonly IValidator<ApplyJournalEntryCommand> _applyEntryValidator;
    private readonly IValidator<CancelJournalEntryCommand> _cancelEntryValidator;
    private readonly IValidator<CreateAccountingAccountCommand> _createAccountValidator;
    private readonly IValidator<UpdatePeriodStatusAndLocksCommand> _updatePeriodValidator;
    private readonly IValidator<GenerateDiotLayoutCommand> _generateDiotValidator;

    public GeneralLedgerService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateJournalEntryCommand> createEntryValidator,
        IValidator<ApplyJournalEntryCommand> applyEntryValidator,
        IValidator<CancelJournalEntryCommand> cancelEntryValidator,
        IValidator<CreateAccountingAccountCommand> createAccountValidator,
        IValidator<UpdatePeriodStatusAndLocksCommand> updatePeriodValidator,
        IValidator<GenerateDiotLayoutCommand> generateDiotValidator)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _createEntryValidator = createEntryValidator ?? throw new ArgumentNullException(nameof(createEntryValidator));
        _applyEntryValidator = applyEntryValidator ?? throw new ArgumentNullException(nameof(applyEntryValidator));
        _cancelEntryValidator = cancelEntryValidator ?? throw new ArgumentNullException(nameof(cancelEntryValidator));
        _createAccountValidator = createAccountValidator ?? throw new ArgumentNullException(nameof(createAccountValidator));
        _updatePeriodValidator = updatePeriodValidator ?? throw new ArgumentNullException(nameof(updatePeriodValidator));
        _generateDiotValidator = generateDiotValidator ?? throw new ArgumentNullException(nameof(generateDiotValidator));
    }

    public async Task<Result<GeneralLedgerStatsDto>> GetGeneralLedgerStatsAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var entries = await _dbContext.AccountingJournalEntries
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId)
            .ToListAsync(ct);

        int totalEntries = entries.Count;
        decimal totalDebits = entries.Sum(e => e.TotalDebits);
        decimal totalCredits = entries.Sum(e => e.TotalCredits);
        int balancedCount = entries.Count(e => e.IsBalanced);
        decimal balancedPct = totalEntries > 0 ? Math.Round((decimal)balancedCount / totalEntries * 100m, 1) : 100m;

        var periods = await _dbContext.GeneralLedgerPeriods
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId)
            .ToListAsync(ct);

        int openPeriods = periods.Count(p => p.Status == GeneralLedgerPeriodStatus.Open);
        int closedPeriods = periods.Count(p => p.Status == GeneralLedgerPeriodStatus.Closed);

        decimal diotTotal = await _dbContext.DiotVendorOperationRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId)
            .SumAsync(r => (decimal?)r.TotalPaidAmount, ct) ?? 0m;

        return Result<GeneralLedgerStatsDto>.Success(new GeneralLedgerStatsDto(
            totalEntries,
            totalDebits,
            totalCredits,
            balancedPct,
            openPeriods,
            closedPeriods,
            diotTotal
        ));
    }
}
