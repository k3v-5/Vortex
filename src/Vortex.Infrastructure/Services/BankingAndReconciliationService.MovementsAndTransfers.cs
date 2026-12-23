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

public partial class BankingAndReconciliationService
{
    public async Task<Result<List<TreasuryMovementDto>>> GetTreasuryMovementsAsync(int companyId, int? bankAccountId = null, int? year = null, int? month = null, CancellationToken ct = default)
    {

        var query = _context.TreasuryMovementRecords
            .Include(m => m.BankAccount)
            .Where(m => m.CompanyId == companyId);

        if (bankAccountId.HasValue && bankAccountId.Value > 0)
            query = query.Where(m => m.BankAccountId == bankAccountId.Value);

        if (year.HasValue && year.Value > 0)
            query = query.Where(m => m.OperationDate.Year == year.Value);

        if (month.HasValue && month.Value > 0)
            query = query.Where(m => m.OperationDate.Month == month.Value);

        var list = await query
            .OrderByDescending(m => m.OperationDate)
            .ThenByDescending(m => m.Id)
            .Select(m => new TreasuryMovementDto(
                m.Id,
                m.CompanyId,
                m.BankAccountId,
                m.BankAccount != null ? m.BankAccount.Alias : string.Empty,
                m.BankAccount != null ? m.BankAccount.AccountNumber : string.Empty,
                m.Folio,
                m.MovementDate,
                m.OperationDate,
                m.MovementType,
                m.Amount,
                m.Currency,
                m.ExchangeRate,
                m.AmountInPesos,
                m.Reference,
                m.Concept,
                m.CheckNumber,
                m.BeneficiaryRfc,
                m.BeneficiaryName,
                m.IsReconciled,
                m.ReconciledAtUtc,
                m.ReconciledBy,
                m.ReconciliationNotes,
                m.Status,
                m.PolicyToken,
                m.UuidCfdi,
                m.SatStatus
            ))
            .ToListAsync(ct);

        return Result<List<TreasuryMovementDto>>.Success(list);
    }

    public async Task<Result<TreasuryMovementDto>> CreateTreasuryMovementAsync(int companyId, RegisterTreasuryMovementDto dto, string user, CancellationToken ct = default)
    {

        var account = await _context.CompanyBankAccounts
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == dto.BankAccountId, ct);
        if (account == null)
            return Result<TreasuryMovementDto>.Failure("La cuenta bancaria especificada no existe.");

        var count = await _context.TreasuryMovementRecords.CountAsync(m => m.CompanyId == companyId, ct);
        var folio = $"MOV-BNC-{DateTime.UtcNow.Year}-{(count + 1):D5}";
        var amountInPesos = dto.Currency == "USD" ? Math.Round(dto.Amount * dto.ExchangeRate, 2) : dto.Amount;

        var entity = new TreasuryMovementRecord
        {
            CompanyId = companyId,
            BankAccountId = dto.BankAccountId,
            Folio = folio,
            MovementDate = DateTime.UtcNow,
            OperationDate = dto.OperationDate,
            MovementType = dto.MovementType.Trim().ToUpperInvariant(),
            Amount = dto.Amount,
            Currency = dto.Currency.Trim().ToUpperInvariant(),
            ExchangeRate = dto.ExchangeRate,
            AmountInPesos = amountInPesos,
            Reference = dto.Reference?.Trim() ?? string.Empty,
            Concept = dto.Concept.Trim(),
            CheckNumber = dto.CheckNumber,
            BeneficiaryRfc = dto.BeneficiaryRfc?.Trim() ?? string.Empty,
            BeneficiaryName = dto.BeneficiaryName?.Trim() ?? string.Empty,
            Status = dto.MovementType == "CHEQUE" ? "EN_TRANSITO" : "APLICADO",
            IsReconciled = false,
            CreatedBy = user
        };

        if (entity.MovementType == "INGRESO" || entity.MovementType == "TRASPASO_ENTRADA")
        {
            account.CurrentBalance += dto.Amount;
            account.LedgerBalance += dto.Amount;
        }
        else
        {
            account.CurrentBalance -= dto.Amount;
            account.LedgerBalance -= dto.Amount;
        }

        _context.TreasuryMovementRecords.Add(entity);

        var audit = new BankingAuditLog
        {
            CompanyId = companyId,
            EventType = "MOVIMIENTO_REGISTRADO",
            EntityName = nameof(TreasuryMovementRecord),
            RecordId = 0,
            ActionDescription = $"Registro de movimiento {entity.MovementType} por ${dto.Amount:N2} {dto.Currency} en {account.Alias}",
            PerformedBy = user,
            SecurityHash = ComputeSha256($"{companyId}-{folio}-{dto.Amount}-{user}")
        };
        _context.BankingAuditLogs.Add(audit);

        await _context.SaveChangesAsync(ct);

        var resultDto = new TreasuryMovementDto(
            entity.Id,
            entity.CompanyId,
            entity.BankAccountId,
            account.Alias,
            account.AccountNumber,
            entity.Folio,
            entity.MovementDate,
            entity.OperationDate,
            entity.MovementType,
            entity.Amount,
            entity.Currency,
            entity.ExchangeRate,
            entity.AmountInPesos,
            entity.Reference,
            entity.Concept,
            entity.CheckNumber,
            entity.BeneficiaryRfc,
            entity.BeneficiaryName,
            entity.IsReconciled,
            entity.ReconciledAtUtc,
            entity.ReconciledBy,
            entity.ReconciliationNotes,
            entity.Status,
            entity.PolicyToken,
            entity.UuidCfdi,
            entity.SatStatus
        );

        return Result<TreasuryMovementDto>.Success(resultDto);
    }

    public async Task<Result<List<InterbankTransferDto>>> GetInterbankTransfersAsync(int companyId, CancellationToken ct = default)
    {

        var list = await _context.InterbankTransferRecords
            .Include(t => t.SourceBankAccount)
            .Include(t => t.TargetBankAccount)
            .Where(t => t.CompanyId == companyId)
            .OrderByDescending(t => t.TransferDate)
            .Select(t => new InterbankTransferDto(
                t.Id,
                t.CompanyId,
                t.TransferFolio,
                t.TransferDate,
                t.SourceBankAccountId,
                t.SourceBankAccount != null ? t.SourceBankAccount.Alias : string.Empty,
                t.SourceBankAccount != null ? t.SourceBankAccount.AccountNumber : string.Empty,
                t.TargetBankAccountId,
                t.TargetBankAccount != null ? t.TargetBankAccount.Alias : string.Empty,
                t.TargetBankAccount != null ? t.TargetBankAccount.AccountNumber : string.Empty,
                t.SourceAmount,
                t.SourceCurrency,
                t.TargetAmount,
                t.TargetCurrency,
                t.ExchangeRate,
                t.BankFee,
                t.BankFeeVat,
                t.Reference,
                t.Concept,
                t.Status,
                t.ConfirmedBy,
                t.ConfirmedAtUtc,
                t.SourceMovementId,
                t.TargetMovementId
            ))
            .ToListAsync(ct);

        return Result<List<InterbankTransferDto>>.Success(list);
    }

    public async Task<Result<InterbankTransferDto>> ProcessInterbankTransferAsync(int companyId, ExecuteInterbankTransferDto dto, string user, CancellationToken ct = default)
    {
        var policy = GetPolicy(companyId);

        var sourceAcc = await _context.CompanyBankAccounts
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == dto.SourceBankAccountId, ct);
        if (sourceAcc == null)
            return Result<InterbankTransferDto>.Failure("Cuenta bancaria de origen no encontrada.");

        var targetAcc = await _context.CompanyBankAccounts
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == dto.TargetBankAccountId, ct);
        if (targetAcc == null)
            return Result<InterbankTransferDto>.Failure("Cuenta bancaria de destino no encontrada.");

        var totalDeduction = dto.Amount + dto.BankFee + Math.Round(dto.BankFee * 0.16m, 2);
        if (sourceAcc.CurrentBalance < totalDeduction)
            return Result<InterbankTransferDto>.Failure($"Saldo insuficiente en la cuenta origen '{sourceAcc.Alias}'. Saldo disponible: ${sourceAcc.CurrentBalance:N2}, Requerido: ${totalDeduction:N2}.");

        decimal targetAmount;
        if (sourceAcc.Currency == targetAcc.Currency)
        {
            targetAmount = dto.Amount;
        }
        else if (sourceAcc.Currency == "USD" && targetAcc.Currency == "MXN")
        {
            targetAmount = Math.Round(dto.Amount * dto.ExchangeRate, 2);
        }
        else 
        {
            targetAmount = dto.ExchangeRate > 0 ? Math.Round(dto.Amount / dto.ExchangeRate, 2) : dto.Amount;
        }

        var count = await _context.InterbankTransferRecords.CountAsync(t => t.CompanyId == companyId, ct);
        var folio = $"TRF-{DateTime.UtcNow.Year}-{(count + 1):D5}";

        var sourceMov = new TreasuryMovementRecord
        {
            CompanyId = companyId,
            BankAccountId = sourceAcc.Id,
            Folio = $"MOV-TRF-OUT-{(count + 1):D5}",
            MovementDate = DateTime.UtcNow,
            OperationDate = DateTime.UtcNow,
            MovementType = "TRASPASO_SALIDA",
            Amount = dto.Amount,
            Currency = sourceAcc.Currency,
            ExchangeRate = dto.ExchangeRate,
            AmountInPesos = sourceAcc.Currency == "USD" ? Math.Round(dto.Amount * dto.ExchangeRate, 2) : dto.Amount,
            Reference = folio,
            Concept = $"Traspaso interbancario a '{targetAcc.Alias}': {dto.Concept}",
            Status = "APLICADO",
            CreatedBy = user
        };
        _context.TreasuryMovementRecords.Add(sourceMov);

        var targetMov = new TreasuryMovementRecord
        {
            CompanyId = companyId,
            BankAccountId = targetAcc.Id,
            Folio = $"MOV-TRF-IN-{(count + 1):D5}",
            MovementDate = DateTime.UtcNow,
            OperationDate = DateTime.UtcNow,
            MovementType = "TRASPASO_ENTRADA",
            Amount = targetAmount,
            Currency = targetAcc.Currency,
            ExchangeRate = dto.ExchangeRate,
            AmountInPesos = targetAcc.Currency == "USD" ? Math.Round(targetAmount * dto.ExchangeRate, 2) : targetAmount,
            Reference = folio,
            Concept = $"Traspaso recibido de '{sourceAcc.Alias}': {dto.Concept}",
            Status = "APLICADO",
            CreatedBy = user
        };
        _context.TreasuryMovementRecords.Add(targetMov);

        sourceAcc.CurrentBalance -= totalDeduction;
        sourceAcc.LedgerBalance -= totalDeduction;
        targetAcc.CurrentBalance += targetAmount;
        targetAcc.LedgerBalance += targetAmount;

        var transfer = new InterbankTransferRecord
        {
            CompanyId = companyId,
            TransferFolio = folio,
            TransferDate = DateTime.UtcNow,
            SourceBankAccountId = sourceAcc.Id,
            TargetBankAccountId = targetAcc.Id,
            SourceAmount = dto.Amount,
            SourceCurrency = sourceAcc.Currency,
            TargetAmount = targetAmount,
            TargetCurrency = targetAcc.Currency,
            ExchangeRate = dto.ExchangeRate,
            BankFee = dto.BankFee,
            BankFeeVat = Math.Round(dto.BankFee * 0.16m, 2),
            Reference = dto.Reference?.Trim() ?? folio,
            Concept = dto.Concept.Trim(),
            Status = "CONFIRMADO",
            ConfirmedBy = user,
            ConfirmedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _context.InterbankTransferRecords.Add(transfer);

        var audit = new BankingAuditLog
        {
            CompanyId = companyId,
            EventType = "TRASPASO_INTERBANCARIO_CONFIRMADO",
            EntityName = nameof(InterbankTransferRecord),
            RecordId = 0,
            ActionDescription = $"Traspaso {folio} de {sourceAcc.Alias} a {targetAcc.Alias} por ${dto.Amount:N2} {sourceAcc.Currency}",
            PerformedBy = user,
            SecurityHash = ComputeSha256($"{companyId}-{folio}-{dto.Amount}-{user}")
        };
        _context.BankingAuditLogs.Add(audit);

        await _context.SaveChangesAsync(ct);

        transfer.SourceMovementId = sourceMov.Id;
        transfer.TargetMovementId = targetMov.Id;
        await _context.SaveChangesAsync(ct);

        var resultDto = new InterbankTransferDto(
            transfer.Id,
            transfer.CompanyId,
            transfer.TransferFolio,
            transfer.TransferDate,
            transfer.SourceBankAccountId,
            sourceAcc.Alias,
            sourceAcc.AccountNumber,
            transfer.TargetBankAccountId,
            targetAcc.Alias,
            targetAcc.AccountNumber,
            transfer.SourceAmount,
            transfer.SourceCurrency,
            transfer.TargetAmount,
            transfer.TargetCurrency,
            transfer.ExchangeRate,
            transfer.BankFee,
            transfer.BankFeeVat,
            transfer.Reference,
            transfer.Concept,
            transfer.Status,
            transfer.ConfirmedBy,
            transfer.ConfirmedAtUtc,
            transfer.SourceMovementId,
            transfer.TargetMovementId
        );

        return Result<InterbankTransferDto>.Success(resultDto);
    }
}
