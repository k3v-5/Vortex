using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<BankLedgerMovementSummaryLegacyDto>> QueryBankMovementsLegacyAsync(
        int companyId,
        string accountCode,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? counterpartyAccount = null,
        string? movementType = null,
        string? beneficiary = null,
        string? reference = null,
        string? policyStatus = null,
        int? depositId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || string.IsNullOrWhiteSpace(accountCode))
            return Result<BankLedgerMovementSummaryLegacyDto>.Failure("CompanyId y AccountCode son obligatorios.", "VALIDATION_ERROR");

        var winStart = (startDateUtc ?? DateTime.UtcNow.Date).Date;
        var winEnd = (endDateUtc ?? DateTime.UtcNow.Date).Date;
        if (winStart > winEnd)
            return Result<BankLedgerMovementSummaryLegacyDto>.Failure("La fecha inicial no puede superar a la final.", "INVALID_DATE_RANGE");

        var normalizedAccount = accountCode.Trim().ToUpperInvariant();
        var query = _context.BankLedgerMovementLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.AccountCode == normalizedAccount && x.MovementDateUtc.Date >= winStart && x.MovementDateUtc.Date <= winEnd);

        if (!string.IsNullOrWhiteSpace(counterpartyAccount))
            query = query.Where(x => x.CounterpartyAccount.Contains(counterpartyAccount.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(movementType) && !string.Equals(movementType.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.MovementType == movementType.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(beneficiary))
            query = query.Where(x => x.BeneficiaryName.Contains(beneficiary.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(reference))
            query = query.Where(x => x.ReferenceCode.Contains(reference.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(policyStatus) && !string.Equals(policyStatus.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => string.Equals(x.PolicyStatus, policyStatus.Trim(), StringComparison.OrdinalIgnoreCase));
        if (depositId.HasValue && depositId.Value > 0)
            query = query.Where(x => x.DepositId == depositId.Value);

        var rows = await query.OrderBy(x => x.MovementDateUtc).ThenBy(x => x.Id).ToListAsync(ct);

        // Legacy brwMovimientosBanco.aspx.cs calculates running balance excluding "SALDO INICIAL" rows.
        var initialBalance = rows.Count > 0 ? rows[0].InitialBalance : 0m;
        var running = initialBalance;
        var items = new List<BankLedgerMovementLegacyDto>(rows.Count);
        foreach (var row in rows)
        {
            if (!string.Equals(row.Concept, "SALDO INICIAL", StringComparison.OrdinalIgnoreCase))
                running += row.MovementDirection == -1 ? -row.WithdrawalAmount : row.DepositAmount;
            items.Add(MapBankMovementDto(row, running));
        }

        var statementFile = rows.Select(r => r.StatementPdfFileName).FirstOrDefault(f => !string.IsNullOrWhiteSpace(f)) ?? string.Empty;
        return Result<BankLedgerMovementSummaryLegacyDto>.Success(
            new BankLedgerMovementSummaryLegacyDto(
                initialBalance,
                rows.Sum(r => r.WithdrawalAmount),
                rows.Sum(r => r.DepositAmount),
                running,
                !string.IsNullOrWhiteSpace(statementFile),
                statementFile,
                items));
    }

    public async Task<Result<BankLedgerMovementLegacyDto>> SaveBankMovementLegacyAsync(
        SaveBankLedgerMovementLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveBankLedgerMovementLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<BankLedgerMovementLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new BankLedgerMovementLegacyRecord
        {
            CompanyId = request.CompanyId,
            AccountCode = request.AccountCode.Trim().ToUpperInvariant(),
            CounterpartyAccount = request.CounterpartyAccount.Trim().ToUpperInvariant(),
            MovementType = string.IsNullOrWhiteSpace(request.MovementType) ? "TRANSFERENCIA" : request.MovementType.Trim().ToUpperInvariant(),
            MovementDirection = request.MovementDirection,
            Concept = request.Concept.Trim(),
            BeneficiaryName = request.BeneficiaryName.Trim(),
            ReferenceCode = request.ReferenceCode.Trim().ToUpperInvariant(),
            DepositId = request.DepositId,
            MovementDateUtc = (request.MovementDateUtc ?? DateTime.UtcNow).Date,
            InitialBalance = request.InitialBalance,
            WithdrawalAmount = request.WithdrawalAmount,
            DepositAmount = request.DepositAmount,
            PolicyNumber = request.PolicyNumber.Trim().ToUpperInvariant(),
            PolicyStatus = string.IsNullOrWhiteSpace(request.PolicyStatus) ? "Activa" : request.PolicyStatus.Trim(),
            AttachedDocCount = request.AttachedDocCount,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _context.BankLedgerMovementLegacyRecords.Add(entity);
        await _context.SaveChangesAsync(ct);
        var running = entity.InitialBalance + (entity.MovementDirection == -1 ? -entity.WithdrawalAmount : entity.DepositAmount);
        return Result<BankLedgerMovementLegacyDto>.Success(MapBankMovementDto(entity, running));
    }

    public async Task<Result<BankLedgerMovementLegacyDto>> UpdateBankMovementEditableLegacyAsync(
        int companyId,
        int recordId,
        SaveBankLedgerMovementLegacyRequest request,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<BankLedgerMovementLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var val = await new SaveBankLedgerMovementLegacyRequestValidator().ValidateAsync(request with { CompanyId = companyId }, ct);
        if (!val.IsValid)
            return Result<BankLedgerMovementLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var entity = await _context.BankLedgerMovementLegacyRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == recordId, ct);
        if (entity == null)
            return Result<BankLedgerMovementLegacyDto>.Failure("No se encontró el movimiento bancario para editar.", "NOT_FOUND");

        entity.CounterpartyAccount = request.CounterpartyAccount.Trim().ToUpperInvariant();
        entity.MovementType = string.IsNullOrWhiteSpace(request.MovementType) ? entity.MovementType : request.MovementType.Trim().ToUpperInvariant();
        entity.MovementDirection = request.MovementDirection;
        entity.Concept = request.Concept.Trim();
        entity.BeneficiaryName = request.BeneficiaryName.Trim();
        entity.ReferenceCode = request.ReferenceCode.Trim().ToUpperInvariant();
        entity.WithdrawalAmount = request.WithdrawalAmount;
        entity.DepositAmount = request.DepositAmount;
        entity.PolicyNumber = request.PolicyNumber.Trim().ToUpperInvariant();
        entity.PolicyStatus = string.IsNullOrWhiteSpace(request.PolicyStatus) ? entity.PolicyStatus : request.PolicyStatus.Trim();
        entity.AttachedDocCount = request.AttachedDocCount;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _context.SaveChangesAsync(ct);
        var running = entity.InitialBalance + (entity.MovementDirection == -1 ? -entity.WithdrawalAmount : entity.DepositAmount);
        return Result<BankLedgerMovementLegacyDto>.Success(MapBankMovementDto(entity, running));
    }

    public async Task<Result<string>> AttachBankStatementPdfLegacyAsync(
        AttachBankStatementPdfLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new AttachBankStatementPdfLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<string>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "PDF_ONLY_ALLOWED");

        // Legacy brwMovimientosBanco.aspx.cs enforces statement dates strictly covering Day 1..DaysInMonth.
        var s = request.StartDateUtc.Date;
        var e = request.EndDateUtc.Date;
        var lastDay = new DateTime(s.Year, s.Month, DateTime.DaysInMonth(s.Year, s.Month));
        if (s.Day != 1 || e != lastDay)
            return Result<string>.Failure(
                "El rango de fechas debe cubrir todo el mes calendario (del día 1 al último día).",
                "FULL_MONTH_RANGE_REQUIRED");

        var acct = request.AccountCode.Trim().ToUpperInvariant();
        var rows = await _context.BankLedgerMovementLegacyRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.AccountCode == acct && x.MovementDateUtc.Date >= s && x.MovementDateUtc.Date <= e)
            .ToListAsync(ct);
        if (rows.Count == 0)
            return Result<string>.Failure("No existen movimientos en el periodo mensual para adjuntar estado de cuenta.", "NOT_FOUND");

        var fileName = request.FileName.Trim();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        foreach (var row in rows)
        {
            row.StatementPdfFileName = fileName;
            row.UpdatedAtUtc = now;
            row.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success(fileName);
    }

    public async Task<Result<bool>> DeleteBankStatementPdfLegacyAsync(
        int companyId,
        string accountCode,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || string.IsNullOrWhiteSpace(accountCode))
            return Result<bool>.Failure("CompanyId y AccountCode son obligatorios.", "VALIDATION_ERROR");

        var acct = accountCode.Trim().ToUpperInvariant();
        var rows = await _context.BankLedgerMovementLegacyRecords
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.AccountCode == acct && x.StatementPdfFileName != string.Empty)
            .ToListAsync(ct);
        if (rows.Count == 0)
            return Result<bool>.Failure("No existe archivo PDF de estado de cuenta adjunto para esta cuenta.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        foreach (var row in rows)
        {
            row.StatementPdfFileName = string.Empty;
            row.UpdatedAtUtc = now;
            row.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private static BankLedgerMovementLegacyDto MapBankMovementDto(BankLedgerMovementLegacyRecord e, decimal runningBalance) =>
        new(
            e.Id, e.CompanyId, e.AccountCode, e.CounterpartyAccount, e.MovementType, e.MovementDirection,
            e.Concept, e.BeneficiaryName, e.ReferenceCode, e.DepositId, e.MovementDateUtc,
            e.WithdrawalAmount, e.DepositAmount, runningBalance, e.PolicyNumber, e.PolicyStatus,
            string.Equals(e.PolicyStatus, "Cancelada", StringComparison.OrdinalIgnoreCase),
            e.AttachedDocCount > 0,
            !string.IsNullOrWhiteSpace(e.PolicyNumber),
            e.StatementPdfFileName);
}
