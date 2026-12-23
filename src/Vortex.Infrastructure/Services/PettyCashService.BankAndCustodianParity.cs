using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PettyCashService
{
    public async Task<Result<PettyCashFundResponseDto>> SaveFundWithResponsibleAsync(
        SavePettyCashFundLegacyRequest dto,
        CancellationToken ct = default)
    {
        var validator = new SavePettyCashFundLegacyRequestValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<PettyCashFundResponseDto>.Failure(validation.Errors[0].ErrorMessage);

        var performer = string.IsNullOrWhiteSpace(dto.PerformedBy) ? "SYSTEM" : dto.PerformedBy.Trim();
        PettyCashFund fund;

        if (dto.Id.HasValue && dto.Id.Value > 0)
        {
            fund = await _context.PettyCashFunds
                .FirstOrDefaultAsync(f => f.Id == dto.Id.Value && f.CompanyId == dto.CompanyId && !f.IsDeleted, ct)
                ?? null!;

            if (fund == null)
                return Result<PettyCashFundResponseDto>.Failure($"Fondo de caja chica con ID {dto.Id.Value} no encontrado.");

            fund.UpdatedAtUtc = DateTime.UtcNow;
            fund.UpdatedBy = performer;
        }
        else
        {
            var code = dto.FundCode.Trim().ToUpperInvariant();
            var exists = await _context.PettyCashFunds
                .AnyAsync(f => f.CompanyId == dto.CompanyId && f.FundCode == code && !f.IsDeleted, ct);
            if (exists)
                return Result<PettyCashFundResponseDto>.Failure($"Ya existe un fondo con el código '{code}' en esta empresa.");

            fund = new PettyCashFund
            {
                CompanyId = dto.CompanyId,
                FundCode = code,
                CurrentBalance = dto.AssignedLimitAmount,
                PendingReplenishmentAmount = 0m,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _context.PettyCashFunds.Add(fund);
        }

        fund.FundName = dto.FundName.Trim().ToUpperInvariant();
        fund.CustodianEmployeeId = dto.CustodianEmployeeId;
        fund.ResponsibleBeneficiaryId = dto.ResponsibleBeneficiaryId > 0 ? dto.ResponsibleBeneficiaryId : null;
        fund.CustodianFullName = dto.CustodianFullName?.Trim() ?? string.Empty;
        fund.AssignedLimitAmount = dto.AssignedLimitAmount;
        fund.BankAccountId = dto.BankAccountId;
        fund.GeneralLedgerAccount = dto.GeneralLedgerAccount?.Trim() ?? string.Empty;
        fund.IsDebtorAccount = dto.IsDebtorAccount;
        fund.Status = string.IsNullOrWhiteSpace(dto.Status) ? "ACTIVA" : dto.Status.Trim().ToUpperInvariant();

        await _context.SaveChangesAsync(ct);
        return await GetFundByIdAsync(fund.Id, dto.CompanyId, ct);
    }

    public async Task<Result<PettyCashFundResponseDto>> IncreaseFundAmountFromBankAsync(
        IncreasePettyCashFundAmountRequest dto,
        CancellationToken ct = default)
    {
        var validator = new IncreasePettyCashFundAmountRequestValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<PettyCashFundResponseDto>.Failure(validation.Errors[0].ErrorMessage);

        var fund = await _context.PettyCashFunds
            .FirstOrDefaultAsync(f => f.Id == dto.FundId && f.CompanyId == dto.CompanyId && !f.IsDeleted, ct);

        if (fund == null)
            return Result<PettyCashFundResponseDto>.Failure($"Fondo de caja chica con ID {dto.FundId} no encontrado.");

        decimal.TryParse(dto.AmountText.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var amount);
        var performer = string.IsNullOrWhiteSpace(dto.PerformedBy) ? "SYSTEM" : dto.PerformedBy.Trim();

        fund.CurrentBalance += amount;
        fund.AssignedLimitAmount += amount;
        fund.UpdatedAtUtc = DateTime.UtcNow;
        fund.UpdatedBy = performer;

        var movement = new PettyCashTransaction
        {
            CompanyId = dto.CompanyId,
            PettyCashFundId = fund.Id,
            TransactionFolio = $"MOV-CC-{DateTime.UtcNow:yyyyMMddHHmmss}-{fund.Id}",
            TransactionDateUtc = DateTime.UtcNow,
            TransactionType = "FONDEO_BANCO",
            BeneficiaryEmployeeId = fund.CustodianEmployeeId > 0 ? fund.CustodianEmployeeId : null,
            BeneficiaryName = fund.CustodianFullName,
            ConceptDescription = $"Aumento de importe a fondo de caja chica desde cuenta {dto.BankAccountNumber ?? "Bancaria"}",
            Subtotal = amount,
            TaxAmount = 0m,
            RetainedTaxAmount = 0m,
            TotalAmount = amount,
            Status = "COMPROBADO",
            AuthorizedBy = performer,
            AuthorizedAtUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = performer
        };

        _context.PettyCashTransactions.Add(movement);
        _context.PettyCashAuditLogs.Add(new PettyCashAuditLog
        {
            CompanyId = dto.CompanyId,
            EntityName = "PettyCashFund",
            EntityId = fund.Id,
            Action = "INCREASE_FUND_BANK",
            PerformedBy = performer,
            TimestampUtc = DateTime.UtcNow,
            DetailsJson = $"{{\"Amount\":{amount},\"BankAccountId\":{dto.BankAccountId ?? 0}}}",
            SecurityHashHmacSha256 = ComputeAuditHash($"INCREASE|{fund.Id}|{amount}|{performer}")
        });

        await _context.SaveChangesAsync(ct);
        return await GetFundByIdAsync(fund.Id, dto.CompanyId, ct);
    }

    public async Task<Result<string>> UndoBankLayoutByTokenAsync(
        UndoPettyCashLayoutByTokenRequest dto,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Token))
            return Result<string>.Failure("Ocurrio un error, consulte a soporte");

        var items = await _context.PettyCashReplenishments
            .Where(r => r.CompanyId == dto.CompanyId && r.BankLayoutToken == dto.Token.Trim() && !r.IsDeleted)
            .ToListAsync(ct);

        if (items.Count == 0)
            return Result<string>.Failure("Ocurrio un error, consulte a soporte");

        var hasReferenced = items.Any(r =>
            !string.IsNullOrWhiteSpace(r.BankDisbursementReference) ||
            string.Equals(r.Status, "DISPERSADA_BANCO", StringComparison.OrdinalIgnoreCase));

        if (hasReferenced)
            return Result<string>.Failure("Existe por lo menos un deposito con este Token que ya tiene referencia, NO se realiza la acción");

        var performer = string.IsNullOrWhiteSpace(dto.PerformedBy) ? "SYSTEM" : dto.PerformedBy.Trim();
        foreach (var item in items)
        {
            item.BankLayoutToken = null;
            item.Status = "SOLICITADA";
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = performer;
        }

        _context.PettyCashAuditLogs.Add(new PettyCashAuditLog
        {
            CompanyId = dto.CompanyId,
            EntityName = "PettyCashReplenishment",
            EntityId = items[0].Id,
            Action = "UNDO_BANK_LAYOUT_TOKEN",
            PerformedBy = performer,
            TimestampUtc = DateTime.UtcNow,
            DetailsJson = $"{{\"Token\":\"{dto.Token.Trim()}\",\"Count\":{items.Count}}}",
            SecurityHashHmacSha256 = ComputeAuditHash($"UNDO|{dto.Token.Trim()}|{items.Count}|{performer}")
        });

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"Layout con token : {dto.Token.Trim()} deshecho");
    }

    public async Task<Result<string>> CancelDisbursementReferenceAsync(
        CancelPettyCashDisbursementReferenceRequest dto,
        CancellationToken ct = default)
    {
        var replenishment = await _context.PettyCashReplenishments
            .Include(r => r.PettyCashFund)
            .FirstOrDefaultAsync(r => r.Id == dto.ReplenishmentId && r.CompanyId == dto.CompanyId && !r.IsDeleted, ct);

        if (replenishment == null)
            return Result<string>.Failure($"Reposición con ID {dto.ReplenishmentId} no encontrada.");

        var performer = string.IsNullOrWhiteSpace(dto.PerformedBy) ? "SYSTEM" : dto.PerformedBy.Trim();
        if (string.Equals(replenishment.Status, "DISPERSADA_BANCO", StringComparison.OrdinalIgnoreCase) && replenishment.PettyCashFund != null)
        {
            replenishment.PettyCashFund.CurrentBalance = Math.Max(0m, replenishment.PettyCashFund.CurrentBalance - replenishment.TotalReplenishmentAmount);
            replenishment.Status = "AUTORIZADA_TESORERIA";
        }

        replenishment.BankDisbursementReference = null;
        replenishment.DisbursementDateUtc = null;
        replenishment.UpdatedAtUtc = DateTime.UtcNow;
        replenishment.UpdatedBy = performer;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Referencia Eliminada Correctamente.");
    }
}
