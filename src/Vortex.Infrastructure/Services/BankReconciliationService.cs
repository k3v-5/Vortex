using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.BankReconciliation.DTOs;
using Vortex.Application.Features.BankReconciliation.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class BankReconciliationService : IBankReconciliationService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;

    public BankReconciliationService(VortexDbContext dbContext, ITenantPolicyProvider policyProvider)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
    }

    public async Task<Result<List<BankStatementItemDto>>> GetStatementItemsAsync(
        int companyId,
        int? bankAccountId,
        string? status,
        CancellationToken ct = default)
    {
        var query = _dbContext.BankStatementItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (bankAccountId.HasValue)
            query = query.Where(x => x.BankAccountId == bankAccountId.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status);

        var list = await query
            .OrderByDescending(x => x.OperationDateUtc)
            .Select(x => MapStatementItemToDto(x))
            .ToListAsync(ct);

        return Result<List<BankStatementItemDto>>.Success(list);
    }

    public async Task<Result<BankStatementItemDto>> CreateStatementItemAsync(
        int companyId,
        CreateBankStatementItemRequest request,
        CancellationToken ct = default)
    {
        var entity = new BankStatementItem
        {
            CompanyId = companyId,
            BankAccountId = request.BankAccountId,
            BankAccountAlias = request.BankAccountAlias,
            OperationDateUtc = request.OperationDateUtc,
            ValueDateUtc = request.ValueDateUtc,
            BankReference = request.BankReference,
            SpeiTrackingKey = request.SpeiTrackingKey,
            CheckNumber = request.CheckNumber,
            TransactionCode = string.IsNullOrWhiteSpace(request.TransactionCode) ? "TFR" : request.TransactionCode,
            MovementType = request.MovementType,
            Concept = request.Concept,
            DetailedDescription = request.DetailedDescription,
            CounterpartyName = request.CounterpartyName,
            CounterpartyRfc = request.CounterpartyRfc,
            Amount = request.Amount,
            RunningBalance = request.RunningBalance,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency,
            Status = "PENDIENTE",
            Notes = request.Notes
        };

        _dbContext.BankStatementItems.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<BankStatementItemDto>.Success(MapStatementItemToDto(entity));
    }

    private static BankStatementItemDto MapStatementItemToDto(BankStatementItem x) =>
        new(
            x.Id,
            x.CompanyId,
            x.BankAccountId,
            x.BankAccountAlias,
            x.OperationDateUtc,
            x.ValueDateUtc,
            x.BankReference,
            x.SpeiTrackingKey,
            x.CheckNumber,
            x.TransactionCode,
            x.MovementType,
            x.Concept,
            x.DetailedDescription,
            x.CounterpartyName,
            x.CounterpartyRfc,
            x.Amount,
            x.RunningBalance,
            x.Currency,
            x.Status,
            x.BankReconciliationRecordId,
            x.MatchedBankMovementId,
            x.MatchedAtUtc,
            x.MatchedBy,
            x.Notes,
            x.CreatedAtUtc
        );

    private static BankReconciliationMatchDto MapMatchToDto(BankReconciliationMatch x) =>
        new(
            x.Id,
            x.BankReconciliationRecordId,
            x.BankStatementItemId,
            x.BankMovementId,
            x.StatementAmount,
            x.BookAmount,
            x.VarianceAmount,
            x.MatchType,
            x.Status,
            x.MatchReason,
            x.AuthorizedBy,
            x.CreatedAtUtc
        );

    private static BankReconciliationRecordDto MapReconciliationToDto(BankReconciliationRecord x) =>
        new(
            x.Id,
            x.CompanyId,
            x.Folio,
            x.BankAccountId,
            x.BankAccountAlias,
            x.PeriodYear,
            x.PeriodMonth,
            x.PeriodStartDateUtc,
            x.PeriodEndDateUtc,
            x.InitialBookBalance,
            x.FinalBookBalance,
            x.InitialStatementBalance,
            x.FinalStatementBalance,
            x.TotalStatementItemsCount,
            x.ReconciledItemsCount,
            x.PendingItemsCount,
            x.ReconciledDebitsAmount,
            x.ReconciledCreditsAmount,
            x.OutstandingDepositsInTransit,
            x.OutstandingChecksInTransit,
            x.UnreconciledBankCharges,
            x.DifferenceAmount,
            x.Status,
            x.ClosedAtUtc,
            x.ClosedBy,
            x.AuditNotes,
            x.Matches.Select(MapMatchToDto).ToList(),
            x.CreatedAtUtc
        );

    private static CashFlowForecastItemDto MapForecastItemToDto(CashFlowForecastItem x) =>
        new(
            x.Id,
            x.CompanyId,
            x.BankAccountId,
            x.BankAccountAlias,
            x.ForecastDateUtc,
            x.ForecastWeekNumber,
            x.ForecastYear,
            x.FlowType,
            x.Category,
            x.Concept,
            x.ProjectedAmountMxn,
            x.ActualExecutedAmountMxn,
            x.VarianceMxn,
            x.CertaintyLevel,
            x.Status,
            x.Notes,
            x.CreatedAtUtc
        );
}
