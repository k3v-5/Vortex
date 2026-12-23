using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FinancialStatements.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FinancialStatementService
{
    public async Task<Result<List<AccountingPeriodControlDto>>> GetAccountingPeriodsAsync(int companyId, int fiscalYear, CancellationToken ct = default)
    {

        var periods = await _dbContext.AccountingPeriodControls
            .IgnoreQueryFilters()
            .Where(p => p.CompanyId == companyId && p.FiscalYear == fiscalYear && !p.IsDeleted)
            .OrderBy(p => p.FiscalMonth)
            .ToListAsync(ct);

        var dtos = periods.Select(p => new AccountingPeriodControlDto(
            Id: p.Id,
            CompanyId: p.CompanyId,
            FiscalYear: p.FiscalYear,
            FiscalMonth: p.FiscalMonth,
            MonthName: p.MonthName,
            Status: p.Status,
            ClosedAtUtc: p.ClosedAtUtc,
            ClosedByUser: p.ClosedByUser,
            TotalDebitsMxn: p.TotalDebitsMxn,
            TotalCreditsMxn: p.TotalCreditsMxn,
            NetIncomeMxn: p.NetIncomeMxn,
            ClosingHashSha256: p.ClosingHashSha256
        )).ToList();

        return Result<List<AccountingPeriodControlDto>>.Success(dtos);
    }

    public async Task<Result<AccountingPeriodControlDto>> ClosePeriodAsync(int companyId, CloseAccountingPeriodCommand cmd, string user, CancellationToken ct = default)
    {

        var val = await _closePeriodValidator.ValidateAsync(cmd, ct);
        if (!val.IsValid)
            return Result<AccountingPeriodControlDto>.Failure(val.Errors[0].ErrorMessage, "FIN_VALIDATION_ERROR");

        var policy = _policyProvider.GetPolicy<IFinancialStatementPolicy>(companyId);

        var check = policy.ValidateAccountingPeriodClosure(
            fiscalYear: cmd.FiscalYear,
            fiscalMonth: cmd.FiscalMonth,
            hasUnbalancedEntries: false,
            authorizationTokenHmac: cmd.AuthorizationTokenHmac
        );

        if (!check.IsSuccess)
            return Result<AccountingPeriodControlDto>.Failure(check.Error, check.ErrorCode);

        var period = await _dbContext.AccountingPeriodControls
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.FiscalYear == cmd.FiscalYear && p.FiscalMonth == cmd.FiscalMonth && !p.IsDeleted, ct);

        if (period == null)
            return Result<AccountingPeriodControlDto>.Failure("Periodo contable no encontrado.", "FIN_NOT_FOUND");

        period.Status = "Cerrado";
        period.ClosedAtUtc = DateTime.UtcNow;
        period.ClosedByUser = string.IsNullOrWhiteSpace(user) ? "AdminContabilidad" : user;
        period.ClosingHashSha256 = ComputeSha256($"CLOSING-{companyId}-{cmd.FiscalYear}-{cmd.FiscalMonth}-{period.NetIncomeMxn}");
        period.UpdatedAtUtc = DateTime.UtcNow;
        period.UpdatedBy = user;

        await _dbContext.SaveChangesAsync(ct);

        var dto = new AccountingPeriodControlDto(
            Id: period.Id,
            CompanyId: period.CompanyId,
            FiscalYear: period.FiscalYear,
            FiscalMonth: period.FiscalMonth,
            MonthName: period.MonthName,
            Status: period.Status,
            ClosedAtUtc: period.ClosedAtUtc,
            ClosedByUser: period.ClosedByUser,
            TotalDebitsMxn: period.TotalDebitsMxn,
            TotalCreditsMxn: period.TotalCreditsMxn,
            NetIncomeMxn: period.NetIncomeMxn,
            ClosingHashSha256: period.ClosingHashSha256
        );

        return Result<AccountingPeriodControlDto>.Success(dto);
    }

    public async Task<Result<List<CompanyAccountingParameterDto>>> GetAccountingParametersAsync(int companyId, string? grouping, CancellationToken ct = default)
    {

        var query = _dbContext.CompanyAccountingParameters
            .IgnoreQueryFilters()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted);

        if (!string.IsNullOrWhiteSpace(grouping))
            query = query.Where(p => p.Grouping == grouping.ToUpper());

        var list = await query.OrderBy(p => p.Grouping).ThenBy(p => p.ParameterKey).ToListAsync(ct);

        var dtos = list.Select(p => new CompanyAccountingParameterDto(
            Id: p.Id,
            CompanyId: p.CompanyId,
            Grouping: p.Grouping,
            ParameterKey: p.ParameterKey,
            PossibleValues: p.PossibleValues,
            CaptureValueAllowed: p.CaptureValueAllowed,
            ManualCaptureAllowed: p.ManualCaptureAllowed,
            ParameterValue: p.ParameterValue,
            RequiresAccountCode: p.RequiresAccountCode,
            AccountId: p.AccountId,
            AccountCode: p.AccountCode,
            AccountName: p.AccountName,
            Description: p.Description,
            Status: p.Status,
            UpdatedAtUtc: p.UpdatedAtUtc
        )).ToList();

        return Result<List<CompanyAccountingParameterDto>>.Success(dtos);
    }

    public async Task<Result<CompanyAccountingParameterDto>> UpdateAccountingParameterAsync(int id, UpdateCompanyAccountingParameterCommand cmd, string user, CancellationToken ct = default)
    {
        var val = await _updateParamValidator.ValidateAsync(cmd, ct);
        if (!val.IsValid)
            return Result<CompanyAccountingParameterDto>.Failure(val.Errors[0].ErrorMessage, "FIN_VALIDATION_ERROR");

        var param = await _dbContext.CompanyAccountingParameters
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted, ct);

        if (param == null)
            return Result<CompanyAccountingParameterDto>.Failure("Parámetro no encontrado.", "FIN_NOT_FOUND");

        param.ParameterValue = cmd.ParameterValue.Trim();
        param.AccountId = cmd.AccountId;
        param.AccountCode = cmd.AccountCode?.Trim();
        param.AccountName = cmd.AccountName?.Trim();
        param.Status = cmd.Status;
        param.UpdatedAtUtc = DateTime.UtcNow;
        param.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;

        await _dbContext.SaveChangesAsync(ct);

        var dto = new CompanyAccountingParameterDto(
            Id: param.Id,
            CompanyId: param.CompanyId,
            Grouping: param.Grouping,
            ParameterKey: param.ParameterKey,
            PossibleValues: param.PossibleValues,
            CaptureValueAllowed: param.CaptureValueAllowed,
            ManualCaptureAllowed: param.ManualCaptureAllowed,
            ParameterValue: param.ParameterValue,
            RequiresAccountCode: param.RequiresAccountCode,
            AccountId: param.AccountId,
            AccountCode: param.AccountCode,
            AccountName: param.AccountName,
            Description: param.Description,
            Status: param.Status,
            UpdatedAtUtc: param.UpdatedAtUtc
        );

        return Result<CompanyAccountingParameterDto>.Success(dto);
    }

    public async Task<Result<AccountingAuxiliaryLedgerResultDto>> GetAuxiliaryLedgerAsync(int companyId, AccountingAuxiliaryLedgerQuery query, CancellationToken ct = default)
    {

        var q = _dbContext.AccountingAuxiliaryLedgerEntries
            .IgnoreQueryFilters()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted);

        if (!string.IsNullOrWhiteSpace(query.StartAccountCode))
            q = q.Where(e => string.Compare(e.AccountCode, query.StartAccountCode) >= 0);

        if (!string.IsNullOrWhiteSpace(query.EndAccountCode))
            q = q.Where(e => string.Compare(e.AccountCode, query.EndAccountCode) <= 0);

        if (query.OnlyFiscal)
            q = q.Where(e => e.IsFiscal);

        var list = await q.OrderBy(e => e.AccountCode).ThenBy(e => e.EntryDateUtc).ToListAsync(ct);

        decimal totDebits = list.Sum(e => e.DebitMxn);
        decimal totCredits = list.Sum(e => e.CreditMxn);
        decimal totFinal = totDebits - totCredits;

        var entries = list.Select(e => new AccountingAuxiliaryLedgerLineDto(
            Id: e.Id,
            JournalEntryId: e.JournalEntryId,
            JournalEntryFolio: e.JournalEntryFolio,
            JournalEntryType: e.JournalEntryType,
            EntryDateUtc: e.EntryDateUtc,
            AccountCode: e.AccountCode,
            AccountName: e.AccountName,
            BeneficiaryName: e.BeneficiaryName,
            Reference: e.Reference,
            Concept: e.Concept,
            DebitMxn: e.DebitMxn,
            CreditMxn: e.CreditMxn,
            RunningBalanceMxn: e.RunningBalanceMxn,
            IsFiscal: e.IsFiscal,
            CfdiUuid: e.CfdiUuid
        )).ToList();

        var result = new AccountingAuxiliaryLedgerResultDto(
            StartAccountCode: query.StartAccountCode,
            EndAccountCode: query.EndAccountCode,
            StartDateUtc: query.StartDateUtc,
            EndDateUtc: query.EndDateUtc,
            TotalInitialBalanceMxn: 0m,
            TotalDebitsMxn: totDebits,
            TotalCreditsMxn: totCredits,
            TotalFinalBalanceMxn: totFinal,
            Entries: entries
        );

        return Result<AccountingAuxiliaryLedgerResultDto>.Success(result);
    }

    public async Task<Result<bool>> TransferJournalDetailMovementAsync(int companyId, TransferPolicyDetailMovementCommand cmd, string user, CancellationToken ct = default)
    {

        var val = await _transferMovementValidator.ValidateAsync(cmd, ct);
        if (!val.IsValid)
            return Result<bool>.Failure(val.Errors[0].ErrorMessage, "FIN_VALIDATION_ERROR");

        var policy = _policyProvider.GetPolicy<IFinancialStatementPolicy>(companyId);

        var check = policy.ValidateAccountMovementReclassification(
            amountMxn: cmd.AmountMxn,
            sourceAccount: cmd.SourceAccountCode,
            targetAccount: cmd.TargetAccountCode,
            authorizationTokenHmac: cmd.AuthorizationTokenHmac
        );

        if (!check.IsSuccess)
            return Result<bool>.Failure(check.Error, check.ErrorCode);

        var entry = await _dbContext.AccountingAuxiliaryLedgerEntries
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.Id == cmd.SourceMovementId && e.CompanyId == companyId && !e.IsDeleted, ct);

        if (entry == null)
            return Result<bool>.Failure("Movimiento contable de origen no encontrado.", "FIN_NOT_FOUND");

        entry.AccountCode = cmd.TargetAccountCode.Trim();
        entry.Concept = $"{entry.Concept} (Reclasificado de {cmd.SourceAccountCode}: {cmd.ReclassificationReason})";
        entry.UpdatedAtUtc = DateTime.UtcNow;
        entry.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
