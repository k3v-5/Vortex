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
    public async Task<Result<List<TreasuryBankAccountDto>>> GetTreasuryBankAccountsAsync(
        TreasuryBankAccountFilterRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<List<TreasuryBankAccountDto>>.Failure("Empresa inválida.");

        var query = _context.TreasuryBankAccountCatalogRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == request.CompanyId);

        if (request.BankId.HasValue)
            query = query.Where(x => x.BankId == request.BankId.Value);

        if (!string.IsNullOrWhiteSpace(request.Status))
            query = query.Where(x => x.Status == request.Status.Trim());

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(x => x.AccountNumber.ToLower().Contains(search) || x.AccountAlias.ToLower().Contains(search));
        }

        var list = await query.OrderBy(x => x.AccountNumber).Select(x => new TreasuryBankAccountDto(
            x.Id,
            x.CompanyId,
            x.BankId,
            x.AccountNumber,
            x.Clabe,
            x.Currency,
            x.BankContactName,
            x.ContactPhone,
            x.Comments,
            x.Status,
            x.AccountAlias,
            x.AccountType,
            x.GeneralLedgerAccount,
            x.ComplementaryLedgerAccount,
            x.InitialBalance,
            x.CurrentBalance,
            x.InitialBalanceDate,
            x.IsActiveForTreasury,
            x.GeneratesDepositVoucher,
            x.AssignedBankClientNumber
        )).ToListAsync(ct);

        return Result<List<TreasuryBankAccountDto>>.Success(list);
    }

    public async Task<Result<TreasuryBankAccountDto>> CreateTreasuryBankAccountAsync(
        CreateTreasuryBankAccountRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.BankId <= 0)
            return Result<TreasuryBankAccountDto>.Failure("Datos de cuenta bancaria inválidos.");

        var exists = await _context.TreasuryBankAccountCatalogRecords
            .AnyAsync(x => x.CompanyId == request.CompanyId && x.AccountNumber == request.AccountNumber.Trim(), ct);

        if (exists)
            return Result<TreasuryBankAccountDto>.Failure($"La cuenta bancaria '{request.AccountNumber}' ya existe para la empresa.");

        var entity = new TreasuryBankAccountCatalogRecord
        {
            CompanyId = request.CompanyId,
            BankId = request.BankId,
            AccountNumber = request.AccountNumber.Trim(),
            Clabe = request.Clabe?.Trim() ?? string.Empty,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim(),
            BankContactName = request.BankContactName?.Trim() ?? string.Empty,
            ContactPhone = request.ContactPhone?.Trim() ?? string.Empty,
            Comments = request.Comments?.Trim() ?? string.Empty,
            AccountAlias = request.AccountAlias?.Trim() ?? string.Empty,
            AccountType = string.IsNullOrWhiteSpace(request.AccountType) ? "CHEQUES" : request.AccountType.Trim(),
            GeneralLedgerAccount = request.GeneralLedgerAccount?.Trim() ?? string.Empty,
            ComplementaryLedgerAccount = request.ComplementaryLedgerAccount?.Trim() ?? string.Empty,
            InitialBalance = request.InitialBalance,
            CurrentBalance = request.InitialBalance,
            InitialBalanceDate = DateTime.UtcNow,
            IsActiveForTreasury = true,
            GeneratesDepositVoucher = true,
            AssignedBankClientNumber = request.AssignedBankClientNumber?.Trim() ?? string.Empty,
            Status = "ACTIVA"
        };

        _context.TreasuryBankAccountCatalogRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<TreasuryBankAccountDto>.Success(new TreasuryBankAccountDto(
            entity.Id, entity.CompanyId, entity.BankId, entity.AccountNumber, entity.Clabe, entity.Currency,
            entity.BankContactName, entity.ContactPhone, entity.Comments, entity.Status, entity.AccountAlias,
            entity.AccountType, entity.GeneralLedgerAccount, entity.ComplementaryLedgerAccount, entity.InitialBalance,
            entity.CurrentBalance, entity.InitialBalanceDate, entity.IsActiveForTreasury, entity.GeneratesDepositVoucher,
            entity.AssignedBankClientNumber
        ));
    }

    public async Task<Result<TreasuryBankAccountDto>> UpdateTreasuryBankAccountAsync(
        int id,
        UpdateTreasuryBankAccountRequest request,
        CancellationToken ct = default)
    {
        var entity = await _context.TreasuryBankAccountCatalogRecords.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity == null)
            return Result<TreasuryBankAccountDto>.Failure("La cuenta bancaria no existe.");

        if (request.BankContactName != null) entity.BankContactName = request.BankContactName.Trim();
        if (request.ContactPhone != null) entity.ContactPhone = request.ContactPhone.Trim();
        if (request.Comments != null) entity.Comments = request.Comments.Trim();
        if (request.Status != null) entity.Status = request.Status.Trim();
        if (request.AccountAlias != null) entity.AccountAlias = request.AccountAlias.Trim();
        if (request.GeneralLedgerAccount != null) entity.GeneralLedgerAccount = request.GeneralLedgerAccount.Trim();
        if (request.ComplementaryLedgerAccount != null) entity.ComplementaryLedgerAccount = request.ComplementaryLedgerAccount.Trim();
        if (request.IsActiveForTreasury.HasValue) entity.IsActiveForTreasury = request.IsActiveForTreasury.Value;
        if (request.GeneratesDepositVoucher.HasValue) entity.GeneratesDepositVoucher = request.GeneratesDepositVoucher.Value;

        await _context.SaveChangesAsync(ct);

        return Result<TreasuryBankAccountDto>.Success(new TreasuryBankAccountDto(
            entity.Id, entity.CompanyId, entity.BankId, entity.AccountNumber, entity.Clabe, entity.Currency,
            entity.BankContactName, entity.ContactPhone, entity.Comments, entity.Status, entity.AccountAlias,
            entity.AccountType, entity.GeneralLedgerAccount, entity.ComplementaryLedgerAccount, entity.InitialBalance,
            entity.CurrentBalance, entity.InitialBalanceDate, entity.IsActiveForTreasury, entity.GeneratesDepositVoucher,
            entity.AssignedBankClientNumber
        ));
    }

    public async Task<Result<List<TreasuryBankStatementItemDto>>> GetTreasuryBankStatementsAsync(
        TreasuryBankStatementFilterRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<List<TreasuryBankStatementItemDto>>.Failure("Empresa inválida.");

        var query = _context.TreasuryBankStatementItemRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == request.CompanyId);

        if (!string.IsNullOrWhiteSpace(request.BankAccountNumber))
            query = query.Where(x => x.BankAccountNumber == request.BankAccountNumber.Trim());

        if (request.StartDate.HasValue)
            query = query.Where(x => x.StatementDate >= request.StartDate.Value);

        if (request.EndDate.HasValue)
            query = query.Where(x => x.StatementDate <= request.EndDate.Value);

        if (!string.IsNullOrWhiteSpace(request.Reference))
            query = query.Where(x => x.Reference.Contains(request.Reference.Trim()));

        var list = await query.OrderByDescending(x => x.StatementDate).Select(x => new TreasuryBankStatementItemDto(
            x.Id, x.CompanyId, x.BankReconciliationId, x.MovementId, x.BankAccountNumber, x.StatementDate,
            x.ValueDate, x.Reference, x.Amount, x.MovementType, x.Comments, x.Token, x.OperationDescription,
            x.DetailedDescription, x.TransactionCode, x.BranchCode, x.StatementBalance, x.MovementName, x.CheckNumber
        )).ToListAsync(ct);

        return Result<List<TreasuryBankStatementItemDto>>.Success(list);
    }

    public async Task<Result<int>> ImportBankStatementAsync(
        TreasuryImportBankStatementBatchRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || string.IsNullOrWhiteSpace(request.BankAccountNumber) || request.Items == null || request.Items.Count == 0)
            return Result<int>.Failure("Datos de importación de estado de cuenta inválidos.");

        var count = 0;
        foreach (var item in request.Items)
        {
            var entity = new TreasuryBankStatementItemRecord
            {
                CompanyId = request.CompanyId,
                BankAccountNumber = request.BankAccountNumber.Trim(),
                StatementDate = request.StatementDate,
                ValueDate = item.ValueDate ?? request.StatementDate,
                Reference = item.Reference?.Trim() ?? string.Empty,
                Amount = item.Amount,
                MovementType = item.MovementType,
                OperationDescription = item.OperationDescription?.Trim() ?? string.Empty,
                DetailedDescription = item.DetailedDescription?.Trim() ?? string.Empty,
                TransactionCode = item.TransactionCode?.Trim() ?? string.Empty,
                BranchCode = item.BranchCode?.Trim() ?? string.Empty,
                StatementBalance = item.StatementBalance,
                CheckNumber = item.CheckNumber?.Trim() ?? string.Empty,
                MovementName = item.MovementType == 1 ? "ABONO" : "CARGO",
                Token = Guid.NewGuid().ToString("N")
            };

            _context.TreasuryBankStatementItemRecords.Add(entity);
            count++;
        }

        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(count);
    }
}
