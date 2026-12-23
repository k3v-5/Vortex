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
    public async Task<Result<AuxiliaryAccountingLedgerReportLegacyDto>> QueryAuxiliaryLedgerDetailLegacyAsync(
        int companyId,
        string? startAccount = null,
        string? endAccount = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? beneficiary = null,
        string? reference = null,
        string? concept = null,
        string? policyNumber = null,
        string? policyType = null,
        string? policyStatus = null,
        string? originSystem = null,
        string? sortBy = null,
        bool sortDescending = false,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AuxiliaryAccountingLedgerReportLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.AuxiliaryAccountingLedgerEntryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(startAccount))
        {
            var sAcc = startAccount.Trim();
            query = query.Where(x => string.Compare(x.AccountNumber, sAcc, StringComparison.Ordinal) >= 0);
        }

        if (!string.IsNullOrWhiteSpace(endAccount))
        {
            var eAcc = endAccount.Trim();
            query = query.Where(x => string.Compare(x.AccountNumber, eAcc, StringComparison.Ordinal) <= 0);
        }

        if (startDateUtc.HasValue)
            query = query.Where(x => x.EntryDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.EntryDateUtc <= endDateUtc.Value);

        if (!string.IsNullOrWhiteSpace(beneficiary))
            query = query.Where(x => x.BeneficiaryName != null && x.BeneficiaryName.Contains(beneficiary.Trim()));

        if (!string.IsNullOrWhiteSpace(reference))
            query = query.Where(x => x.Reference != null && x.Reference.Contains(reference.Trim()));

        if (!string.IsNullOrWhiteSpace(concept))
            query = query.Where(x => x.Concept != null && x.Concept.Contains(concept.Trim()));

        if (!string.IsNullOrWhiteSpace(policyNumber))
            query = query.Where(x => x.PolicyNumber.Contains(policyNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(policyType))
            query = query.Where(x => x.PolicyType == policyType.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(policyStatus))
            query = query.Where(x => x.PolicyStatus == policyStatus.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(originSystem))
            query = query.Where(x => x.OriginSystem == originSystem.Trim().ToUpperInvariant());

        var rows = await query.OrderBy(x => x.AccountNumber).ThenBy(x => x.EntryDateUtc).ThenBy(x => x.Id).ToListAsync(ct);

        decimal running = 0m;
        var dtos = new List<AuxiliaryAccountingLedgerEntryLegacyDto>(rows.Count);
        foreach (var row in rows)
        {
            running += row.DebitAmount - row.CreditAmount;
            dtos.Add(new AuxiliaryAccountingLedgerEntryLegacyDto(
                row.Id, row.CompanyId, row.AccountNumber, row.AccountName, row.PolicyNumber,
                row.PolicyType, row.PolicyStatus, row.OriginSystem, row.BeneficiaryName, row.Reference,
                row.Concept, row.EntryDateUtc, row.DebitAmount, row.CreditAmount, running,
                row.SettlementId, row.AdvanceDepositId, row.JournalVoucherDetailId));
        }

        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            dtos = (sortBy.Trim().ToUpperInvariant(), sortDescending) switch
            {
                ("DEBITAMOUNT", true) => dtos.OrderByDescending(d => d.DebitAmount).ToList(),
                ("DEBITAMOUNT", false) => dtos.OrderBy(d => d.DebitAmount).ToList(),
                ("CREDITAMOUNT", true) => dtos.OrderByDescending(d => d.CreditAmount).ToList(),
                ("CREDITAMOUNT", false) => dtos.OrderBy(d => d.CreditAmount).ToList(),
                ("ENTRYDATE", true) => dtos.OrderByDescending(d => d.EntryDateUtc).ToList(),
                ("ENTRYDATE", false) => dtos.OrderBy(d => d.EntryDateUtc).ToList(),
                ("POLICYNUMBER", true) => dtos.OrderByDescending(d => d.PolicyNumber).ToList(),
                ("POLICYNUMBER", false) => dtos.OrderBy(d => d.PolicyNumber).ToList(),
                _ => dtos
            };
        }

        var totalDebits = dtos.Sum(x => x.DebitAmount);
        var totalCredits = dtos.Sum(x => x.CreditAmount);
        return Result<AuxiliaryAccountingLedgerReportLegacyDto>.Success(
            new AuxiliaryAccountingLedgerReportLegacyDto(totalDebits, totalCredits, totalDebits - totalCredits, dtos));
    }

    public async Task<Result<AuxiliaryAccountingLedgerEntryLegacyDto>> UpsertAuxiliaryLedgerEntryLegacyAsync(
        UpsertAuxiliaryAccountingLedgerEntryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertAuxiliaryAccountingLedgerEntryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<AuxiliaryAccountingLedgerEntryLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var entity = new AuxiliaryAccountingLedgerEntryRecord
        {
            CompanyId = request.CompanyId,
            AccountNumber = request.AccountNumber.Trim(),
            AccountName = request.AccountName.Trim(),
            PolicyNumber = request.PolicyNumber.Trim(),
            PolicyType = request.PolicyType.Trim().ToUpperInvariant(),
            PolicyStatus = request.PolicyStatus.Trim().ToUpperInvariant(),
            OriginSystem = request.OriginSystem.Trim().ToUpperInvariant(),
            BeneficiaryName = request.BeneficiaryName?.Trim(),
            Reference = request.Reference?.Trim(),
            Concept = request.Concept?.Trim(),
            EntryDateUtc = request.EntryDateUtc,
            DebitAmount = request.DebitAmount,
            CreditAmount = request.CreditAmount,
            SettlementId = request.SettlementId,
            AdvanceDepositId = request.AdvanceDepositId,
            JournalVoucherDetailId = request.JournalVoucherDetailId,
            CreatedBy = request.User.Trim(),
            CreatedAtUtc = nowUtc
        };

        _context.AuxiliaryAccountingLedgerEntryRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<AuxiliaryAccountingLedgerEntryLegacyDto>.Success(new AuxiliaryAccountingLedgerEntryLegacyDto(
            entity.Id, entity.CompanyId, entity.AccountNumber, entity.AccountName, entity.PolicyNumber,
            entity.PolicyType, entity.PolicyStatus, entity.OriginSystem, entity.BeneficiaryName,
            entity.Reference, entity.Concept, entity.EntryDateUtc, entity.DebitAmount, entity.CreditAmount,
            entity.DebitAmount - entity.CreditAmount, entity.SettlementId, entity.AdvanceDepositId, entity.JournalVoucherDetailId));
    }

    public async Task<Result<List<AuxiliaryAccountLookupResultLegacyDto>>> SearchAuxiliaryAccountsLegacyAsync(
        int companyId,
        string criteria,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || string.IsNullOrWhiteSpace(criteria))
            return Result<List<AuxiliaryAccountLookupResultLegacyDto>>.Failure("CompanyId y criterio son obligatorios.", "VALIDATION_ERROR");

        var term = criteria.Trim();
        var distinctAccounts = await _context.AuxiliaryAccountingLedgerEntryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId &&
                        (x.AccountNumber.Contains(term) || x.AccountName.Contains(term)))
            .Select(x => new { x.AccountNumber, x.AccountName })
            .Distinct()
            .OrderBy(x => x.AccountNumber)
            .ToListAsync(ct);

        return Result<List<AuxiliaryAccountLookupResultLegacyDto>>.Success(
            distinctAccounts.Select(a => new AuxiliaryAccountLookupResultLegacyDto(a.AccountNumber, a.AccountName)).ToList());
    }
}
