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
    public async Task<Result<List<BankMovementSummaryDto>>> GetBankMovementsAsync(
        int? accountId = null,
        string? status = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.BankMovements
            .Include(m => m.Reconciliation)
            .AsNoTracking();

        if (accountId.HasValue && accountId.Value > 0)
        {
            query = query.Where(m => m.BankAccountId == accountId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(m => m.Status == status);
        }

        if (fromDate.HasValue)
        {
            query = query.Where(m => m.MovementDateUtc >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(m => m.MovementDateUtc <= toDate.Value);
        }

        var accountsDict = await _dbContext.BankAccounts
            .AsNoTracking()
            .ToDictionaryAsync(a => a.Id, a => a.Alias, cancellationToken);

        var list = await query
            .OrderByDescending(m => m.MovementDateUtc)
            .ToListAsync(cancellationToken);

        var dtos = list.Select(m => new BankMovementSummaryDto(
            m.Id,
            m.CompanyId,
            m.BankAccountId,
            accountsDict.TryGetValue(m.BankAccountId, out var alias) ? alias : "Cuenta General",
            m.MovementFolio,
            m.MovementType,
            m.Category,
            m.Amount,
            m.Currency,
            m.ExchangeRate,
            m.MovementDateUtc,
            m.Status,
            m.Concept,
            m.ReferenceNumber,
            m.BeneficiaryOrClientName,
            m.BeneficiaryRfc,
            m.Reconciliation != null && m.Reconciliation.IsReconciled
        )).ToList();

        return Result<List<BankMovementSummaryDto>>.Success(dtos);
    }

    public async Task<Result<List<BankInternalTransferDto>>> GetInternalTransfersAsync(
        int? sourceAccountId = null,
        int? destAccountId = null,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.BankInternalTransfers
            .AsNoTracking();

        if (sourceAccountId.HasValue && sourceAccountId.Value > 0)
        {
            query = query.Where(t => t.SourceBankAccountId == sourceAccountId.Value);
        }

        if (destAccountId.HasValue && destAccountId.Value > 0)
        {
            query = query.Where(t => t.DestinationBankAccountId == destAccountId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(t => t.Status == status);
        }

        var list = await query
            .OrderByDescending(t => t.TransferDateUtc)
            .Select(t => new BankInternalTransferDto(
                t.Id,
                t.CompanyId,
                t.TransferFolio,
                t.SourceBankAccountId,
                t.SourceAccountNumber,
                t.SourceBankName,
                t.SourceCurrency,
                t.SourceDebitReference,
                t.DestinationBankAccountId,
                t.DestinationAccountNumber,
                t.DestinationBankName,
                t.DestinationCurrency,
                t.DestinationCreditReference,
                t.TransferAmount,
                t.ExchangeRate,
                t.DestinationCreditedAmount,
                t.IsCurrencyExchange,
                t.TransferDateUtc,
                t.SpeiTrackingKey,
                t.Concept,
                t.PurposeCategory,
                t.Status,
                t.RequiresDualApproval,
                t.DualApprovalGranted,
                t.AuthorizedByUsername,
                t.AuthorizedAtUtc,
                t.AccountingJournalEntryFolio,
                t.Notes,
                t.CreatedAtUtc
            ))
            .ToListAsync(cancellationToken);

        return Result<List<BankInternalTransferDto>>.Success(list);
    }

    public async Task<Result<BankInternalTransferDto>> CreateInternalTransferAsync(CreateBankInternalTransferRequest request, CancellationToken cancellationToken = default)
    {
        var valResult = await _transferValidator.ValidateAsync(request, cancellationToken);
        if (!valResult.IsValid)
        {
            return Result<BankInternalTransferDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
        }

        var policy = _tenantPolicyProvider.GetPolicy<IBankingTreasuryPolicy>(request.CompanyId);
        var policyCheck = policy.ValidateInternalTransfer(request.TransferAmount, request.DualApprovalGranted);
        if (!policyCheck.IsSuccess)
        {
            return Result<BankInternalTransferDto>.Failure(policyCheck.Error);
        }

        var sourceAccount = await _dbContext.BankAccounts.FirstOrDefaultAsync(a => a.Id == request.SourceBankAccountId, cancellationToken);
        if (sourceAccount == null)
        {
            return Result<BankInternalTransferDto>.Failure($"La cuenta origen con ID {request.SourceBankAccountId} no existe.");
        }

        var destAccount = await _dbContext.BankAccounts.FirstOrDefaultAsync(a => a.Id == request.DestinationBankAccountId, cancellationToken);
        if (destAccount == null)
        {
            return Result<BankInternalTransferDto>.Failure($"La cuenta destino con ID {request.DestinationBankAccountId} no existe.");
        }

        if (sourceAccount.CurrentBalance < request.TransferAmount)
        {
            return Result<BankInternalTransferDto>.Failure($"Saldo insuficiente en la cuenta origen ({sourceAccount.Alias}: ${sourceAccount.CurrentBalance:N2} MXN).");
        }

        var nextId = (await _dbContext.BankInternalTransfers.CountAsync(cancellationToken)) + 1;
        var folio = $"TRASP-{DateTime.UtcNow:yyyyMM}-{nextId:D5}";
        var debitRef = $"CARGO-{DateTime.UtcNow:yyyyMMdd}-{nextId:D4}";
        var creditRef = $"ABONO-{DateTime.UtcNow:yyyyMMdd}-{nextId:D4}";
        var trackingKey = string.IsNullOrWhiteSpace(request.SpeiTrackingKey)
            ? $"SPEI-{DateTime.UtcNow:yyyyMMddHHmmss}-{nextId:D4}"
            : request.SpeiTrackingKey;

        var exchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1.0m;
        var isCurrencyExchange = sourceAccount.Currency != destAccount.Currency;
        var destinationCreditedAmount = isCurrencyExchange ? request.TransferAmount * exchangeRate : request.TransferAmount;

        sourceAccount.CurrentBalance -= request.TransferAmount;
        destAccount.CurrentBalance += destinationCreditedAmount;

        var debitMovement = new BankMovement
        {
            CompanyId = request.CompanyId,
            BankAccountId = sourceAccount.Id,
            MovementFolio = $"MOV-EG-{DateTime.UtcNow:yyyyMMdd}-{nextId:D4}",
            MovementType = "EGRESO",
            Category = "TRANSFERENCIA",
            Amount = request.TransferAmount,
            Currency = sourceAccount.Currency,
            ExchangeRate = 1.0m,
            MovementDateUtc = DateTime.UtcNow,
            Status = "REGISTRADO",
            Concept = $"Traspaso salida hacia {destAccount.Alias}: {request.Concept}",
            ReferenceNumber = trackingKey,
            BeneficiaryOrClientName = destAccount.Alias,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.AuthorizedByUsername ?? "tesoreria"
        };
        _dbContext.BankMovements.Add(debitMovement);

        var creditMovement = new BankMovement
        {
            CompanyId = request.CompanyId,
            BankAccountId = destAccount.Id,
            MovementFolio = $"MOV-IN-{DateTime.UtcNow:yyyyMMdd}-{nextId:D4}",
            MovementType = "INGRESO",
            Category = "TRANSFERENCIA",
            Amount = destinationCreditedAmount,
            Currency = destAccount.Currency,
            ExchangeRate = exchangeRate,
            MovementDateUtc = DateTime.UtcNow,
            Status = "REGISTRADO",
            Concept = $"Traspaso entrada desde {sourceAccount.Alias}: {request.Concept}",
            ReferenceNumber = trackingKey,
            BeneficiaryOrClientName = sourceAccount.Alias,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.AuthorizedByUsername ?? "tesoreria"
        };
        _dbContext.BankMovements.Add(creditMovement);

        await _dbContext.SaveChangesAsync(cancellationToken);

        var requiresDual = request.TransferAmount > policy.MaxTransferAmountWithoutDualApproval;

        var transfer = new BankInternalTransfer
        {
            CompanyId = request.CompanyId,
            TransferFolio = folio,
            SourceBankAccountId = sourceAccount.Id,
            SourceAccountNumber = sourceAccount.AccountNumber,
            SourceBankName = sourceAccount.BankName,
            SourceCurrency = sourceAccount.Currency,
            SourceDebitReference = debitRef,
            SourceBankMovementId = debitMovement.Id,
            DestinationBankAccountId = destAccount.Id,
            DestinationAccountNumber = destAccount.AccountNumber,
            DestinationBankName = destAccount.BankName,
            DestinationCurrency = destAccount.Currency,
            DestinationCreditReference = creditRef,
            DestinationBankMovementId = creditMovement.Id,
            TransferAmount = request.TransferAmount,
            ExchangeRate = exchangeRate,
            DestinationCreditedAmount = destinationCreditedAmount,
            IsCurrencyExchange = isCurrencyExchange,
            TransferDateUtc = DateTime.UtcNow,
            SpeiTrackingKey = trackingKey,
            Concept = request.Concept,
            PurposeCategory = request.PurposeCategory,
            Status = "APLICADO",
            RequiresDualApproval = requiresDual,
            DualApprovalGranted = request.DualApprovalGranted,
            AuthorizedByUsername = request.AuthorizedByUsername ?? "tesorero_general",
            AuthorizedAtUtc = DateTime.UtcNow,
            AccountingJournalEntryFolio = $"POL-DIARIO-TRASP-{nextId:D5}",
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.AuthorizedByUsername ?? "SYSTEM"
        };

        _dbContext.BankInternalTransfers.Add(transfer);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new BankInternalTransferDto(
            transfer.Id,
            transfer.CompanyId,
            transfer.TransferFolio,
            transfer.SourceBankAccountId,
            transfer.SourceAccountNumber,
            transfer.SourceBankName,
            transfer.SourceCurrency,
            transfer.SourceDebitReference,
            transfer.DestinationBankAccountId,
            transfer.DestinationAccountNumber,
            transfer.DestinationBankName,
            transfer.DestinationCurrency,
            transfer.DestinationCreditReference,
            transfer.TransferAmount,
            transfer.ExchangeRate,
            transfer.DestinationCreditedAmount,
            transfer.IsCurrencyExchange,
            transfer.TransferDateUtc,
            transfer.SpeiTrackingKey,
            transfer.Concept,
            transfer.PurposeCategory,
            transfer.Status,
            transfer.RequiresDualApproval,
            transfer.DualApprovalGranted,
            transfer.AuthorizedByUsername,
            transfer.AuthorizedAtUtc,
            transfer.AccountingJournalEntryFolio,
            transfer.Notes,
            transfer.CreatedAtUtc
        );

        return Result<BankInternalTransferDto>.Success(dto);
    }
}
