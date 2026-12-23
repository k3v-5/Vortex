using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<List<TreasuryBankTransactionDto>>> GetTreasuryBankTransactionsAsync(
        TreasuryBankTransactionFilterRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<List<TreasuryBankTransactionDto>>.Failure("Empresa inválida.");

        var query = _context.TreasuryBankTransactionRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == request.CompanyId);

        if (!string.IsNullOrWhiteSpace(request.OwnBankAccount))
            query = query.Where(x => x.OwnBankAccount == request.OwnBankAccount.Trim());

        if (request.StartDate.HasValue)
            query = query.Where(x => x.TransactionDate >= request.StartDate.Value);

        if (request.EndDate.HasValue)
            query = query.Where(x => x.TransactionDate <= request.EndDate.Value);

        if (!string.IsNullOrWhiteSpace(request.Status))
            query = query.Where(x => x.Status == request.Status.Trim());

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(x => x.Concept.ToLower().Contains(search) || x.BeneficiaryName.ToLower().Contains(search));
        }

        var list = await query.OrderByDescending(x => x.TransactionDate).Select(x => new TreasuryBankTransactionDto(
            x.Id,
            x.CompanyId,
            x.Amount,
            x.Concept,
            x.TransactionDate,
            x.BankDate,
            x.WorkerId,
            x.BeneficiaryId,
            x.BeneficiaryName,
            x.MovementType,
            x.Status,
            x.MovementReason,
            x.OwnBankAccount,
            x.ThirdPartyAccount,
            x.OwnBankAccountId,
            x.ThirdPartyAccountId,
            x.Reference,
            x.RunningBalance,
            x.CommissionAmount,
            x.ExchangeRate,
            x.IsConciliated,
            x.ConciliationDate,
            x.AccountingVoucherId
        )).ToListAsync(ct);

        return Result<List<TreasuryBankTransactionDto>>.Success(list);
    }

    public async Task<Result<TreasuryBankTransactionDto>> CreateTreasuryBankTransactionAsync(
        CreateTreasuryBankTransactionRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.Amount <= 0)
            return Result<TreasuryBankTransactionDto>.Failure("Datos de transacción bancaria inválidos.");

        var account = await _context.TreasuryBankAccountCatalogRecords
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.AccountNumber == request.OwnBankAccount.Trim(), ct);

        var runningBalance = (account?.CurrentBalance ?? 0m) + (request.MovementType == 1 ? request.Amount : -request.Amount);

        var entity = new TreasuryBankTransactionRecord
        {
            CompanyId = request.CompanyId,
            Amount = request.Amount,
            Concept = request.Concept.Trim(),
            TransactionDate = request.TransactionDate,
            BankDate = request.TransactionDate,
            OwnBankAccount = request.OwnBankAccount.Trim(),
            MovementType = request.MovementType,
            MovementReason = request.MovementReason?.Trim() ?? string.Empty,
            ThirdPartyAccount = request.ThirdPartyAccount?.Trim() ?? string.Empty,
            WorkerId = request.WorkerId,
            BeneficiaryId = request.BeneficiaryId,
            BeneficiaryName = request.BeneficiaryName?.Trim() ?? string.Empty,
            Reference = request.Reference?.Trim() ?? string.Empty,
            RunningBalance = runningBalance,
            CommissionAmount = request.CommissionAmount ?? 0m,
            ExchangeRate = request.ExchangeRate ?? 1.0000m,
            AccountingVoucherId = request.AccountingVoucherId,
            Status = "REGISTRADO",
            IsConciliated = false
        };

        if (account != null)
        {
            account.CurrentBalance = runningBalance;
        }

        _context.TreasuryBankTransactionRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        var dto = new TreasuryBankTransactionDto(
            entity.Id,
            entity.CompanyId,
            entity.Amount,
            entity.Concept,
            entity.TransactionDate,
            entity.BankDate,
            entity.WorkerId,
            entity.BeneficiaryId,
            entity.BeneficiaryName,
            entity.MovementType,
            entity.Status,
            entity.MovementReason,
            entity.OwnBankAccount,
            entity.ThirdPartyAccount,
            entity.OwnBankAccountId,
            entity.ThirdPartyAccountId,
            entity.Reference,
            entity.RunningBalance,
            entity.CommissionAmount,
            entity.ExchangeRate,
            entity.IsConciliated,
            entity.ConciliationDate,
            entity.AccountingVoucherId
        );

        return Result<TreasuryBankTransactionDto>.Success(dto);
    }

    public async Task<Result<bool>> ConciliateBankTransactionAsync(
        ConciliateBankTransactionRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.TransactionId <= 0)
            return Result<bool>.Failure("Datos de conciliación inválidos.");

        var transaction = await _context.TreasuryBankTransactionRecords
            .FirstOrDefaultAsync(x => x.Id == request.TransactionId && x.CompanyId == request.CompanyId, ct);

        if (transaction == null)
            return Result<bool>.Failure("La transacción bancaria no existe.");

        if (transaction.IsConciliated)
            return Result<bool>.Failure("La transacción bancaria ya se encuentra conciliada.");

        transaction.IsConciliated = true;
        transaction.ConciliationDate = DateTime.UtcNow;
        transaction.Status = "CONCILIADO";

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
