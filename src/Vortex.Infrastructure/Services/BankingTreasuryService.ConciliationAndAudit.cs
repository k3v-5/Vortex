using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class BankingTreasuryService
{
    public async Task<Result<BankConciliationAuditRecordDto>> CloseConciliationAsync(CloseBankConciliationRequest request, CancellationToken cancellationToken = default)
    {
        var valResult = await _conciliationValidator.ValidateAsync(request, cancellationToken);
        if (!valResult.IsValid)
        {
            return Result<BankConciliationAuditRecordDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
        }

        var account = await _dbContext.BankAccounts.FirstOrDefaultAsync(a => a.Id == request.BankAccountId, cancellationToken);
        if (account == null)
        {
            return Result<BankConciliationAuditRecordDto>.Failure($"La cuenta bancaria con ID {request.BankAccountId} no existe.");
        }

        var policy = _tenantPolicyProvider.GetPolicy<IBankingTreasuryPolicy>(request.CompanyId);

        var adjustedStatementBalance = request.StatementClosingBalance + request.DepositsInTransit - request.OutstandingChecksInTransit;
        var variance = Math.Abs(adjustedStatementBalance - request.BookClosingBalance);

        var varianceCheck = policy.ValidateReconciliationBalance(variance);
        if (!varianceCheck.IsSuccess)
        {
            return Result<BankConciliationAuditRecordDto>.Failure(varianceCheck.Error);
        }

        var isSquare = variance <= policy.AllowedReconciliationVarianceTolerance;

        var nextId = (await _dbContext.BankConciliationAuditRecords.CountAsync(cancellationToken)) + 1;
        var folio = $"CONC-{account.BankName}-{request.PeriodCode}-{nextId:D4}";

        var reconciledItemsCount = await _dbContext.BankMovements
            .CountAsync(m => m.BankAccountId == account.Id && m.Status == "CONCILIADO", cancellationToken);

        var digitalSeal = policy.GenerateConciliationDigitalSeal(
            folio,
            account.Id,
            request.PeriodCode,
            request.StatementClosingBalance,
            request.BookClosingBalance,
            reconciledItemsCount,
            request.ClosedByUsername,
            request.CompanyId);

        var record = new BankConciliationAuditRecord
        {
            CompanyId = request.CompanyId,
            ConciliationFolio = folio,
            BankAccountId = account.Id,
            BankAccountAlias = account.Alias,
            PeriodCode = request.PeriodCode,
            StatementClosingBalance = request.StatementClosingBalance,
            BookClosingBalance = request.BookClosingBalance,
            DepositsInTransit = request.DepositsInTransit,
            OutstandingChecksInTransit = request.OutstandingChecksInTransit,
            AdjustedStatementBalance = adjustedStatementBalance,
            VarianceAmount = variance,
            IsBalancedSquare = isSquare,
            TotalReconciledItems = reconciledItemsCount,
            DigitalSealSha256 = digitalSeal,
            ClosedByUsername = request.ClosedByUsername,
            ClosedAtUtc = DateTime.UtcNow,
            AuditComments = request.AuditComments ?? "Conciliación cerrada y cuadrada según políticas de tesorería.",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.ClosedByUsername
        };

        _dbContext.BankConciliationAuditRecords.Add(record);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new BankConciliationAuditRecordDto(
            record.Id,
            record.CompanyId,
            record.ConciliationFolio,
            record.BankAccountId,
            record.BankAccountAlias,
            record.PeriodCode,
            record.StatementClosingBalance,
            record.BookClosingBalance,
            record.DepositsInTransit,
            record.OutstandingChecksInTransit,
            record.AdjustedStatementBalance,
            record.VarianceAmount,
            record.IsBalancedSquare,
            record.TotalReconciledItems,
            record.DigitalSealSha256,
            record.ClosedByUsername,
            record.ClosedAtUtc,
            record.AuditComments
        );

        return Result<BankConciliationAuditRecordDto>.Success(dto);
    }

    public async Task<Result<List<BankConciliationAuditRecordDto>>> GetConciliationAuditRecordsAsync(int? accountId = null, string? periodCode = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.BankConciliationAuditRecords.AsNoTracking();

        if (accountId.HasValue && accountId.Value > 0)
        {
            query = query.Where(r => r.BankAccountId == accountId.Value);
        }

        if (!string.IsNullOrWhiteSpace(periodCode))
        {
            query = query.Where(r => r.PeriodCode == periodCode);
        }

        var list = await query
            .OrderByDescending(r => r.ClosedAtUtc)
            .Select(r => new BankConciliationAuditRecordDto(
                r.Id,
                r.CompanyId,
                r.ConciliationFolio,
                r.BankAccountId,
                r.BankAccountAlias,
                r.PeriodCode,
                r.StatementClosingBalance,
                r.BookClosingBalance,
                r.DepositsInTransit,
                r.OutstandingChecksInTransit,
                r.AdjustedStatementBalance,
                r.VarianceAmount,
                r.IsBalancedSquare,
                r.TotalReconciledItems,
                r.DigitalSealSha256,
                r.ClosedByUsername,
                r.ClosedAtUtc,
                r.AuditComments
            ))
            .ToListAsync(cancellationToken);

        return Result<List<BankConciliationAuditRecordDto>>.Success(list);
    }
}
