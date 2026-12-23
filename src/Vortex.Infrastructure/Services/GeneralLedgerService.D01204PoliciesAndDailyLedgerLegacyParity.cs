using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class GeneralLedgerService
{
    public async Task<Result<InProcessPoliciesReportResultLegacyDto>> QueryInProcessPoliciesReportLegacyAsync(
        int companyId,
        bool fiscalAccountingMode = false,
        string? bankAccount = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? entryNumber = null,
        int? fiscalMonth = null,
        int? fiscalYear = null,
        string? concept = null,
        string? folio = null,
        string? originSource = null,
        string? sourceSystem = null,
        string? beneficiary = null,
        string? status = null,
        string? entryType = null,
        int maxRows = 500,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<InProcessPoliciesReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default (brwReporteImprimirPolizasEnProceso.aspx.cs L36-37): 1st day of month .. Today
        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(nowUtc.Year, nowUtc.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(
            rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd,
            DateTimeKind.Utc);

        var allCompany = await _dbContext.AccountingJournalEntries
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(e => e.Vouchers.Where(v => !v.IsDeleted))
            .Where(e => !e.IsDeleted && e.CompanyId == companyId)
            .ToListAsync(ct);

        var availableOrigins = allCompany
            .Where(e => !string.IsNullOrWhiteSpace(e.OriginSource))
            .Select(e => e.OriginSource!.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(s => s)
            .ToList();

        var availableSystems = allCompany
            .Where(e => !string.IsNullOrWhiteSpace(e.SourceModule))
            .Select(e => e.SourceModule!.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(s => s)
            .ToList();

        var availableStatuses = allCompany
            .Select(e => e.Status.ToString())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(s => s)
            .ToList();

        var filtered = allCompany
            .Where(e => e.EntryDateUtc >= start && e.EntryDateUtc <= end);

        if (fiscalAccountingMode)
            filtered = filtered.Where(e => e.FiscalBalanceEnabled);

        if (!string.IsNullOrWhiteSpace(bankAccount))
        {
            var term = bankAccount.Trim();
            filtered = filtered.Where(e => e.BankAccount != null && e.BankAccount.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(entryNumber))
        {
            var term = entryNumber.Trim();
            filtered = filtered.Where(e => e.Folio.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            filtered = filtered.Where(e => e.Folio.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (fiscalMonth is > 0)
            filtered = filtered.Where(e => e.FiscalMonth == fiscalMonth.Value);

        if (fiscalYear is > 0)
            filtered = filtered.Where(e => e.FiscalYear == fiscalYear.Value);

        if (!string.IsNullOrWhiteSpace(concept))
        {
            var term = concept.Trim();
            filtered = filtered.Where(e => e.Concept.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(originSource))
            filtered = filtered.Where(e => string.Equals(e.OriginSource?.Trim(), originSource.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(sourceSystem))
            filtered = filtered.Where(e => string.Equals(e.SourceModule?.Trim(), sourceSystem.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(beneficiary))
        {
            var term = beneficiary.Trim();
            filtered = filtered.Where(e => e.BeneficiaryName != null && e.BeneficiaryName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "ALL", StringComparison.OrdinalIgnoreCase))
            filtered = filtered.Where(e => string.Equals(e.Status.ToString(), status.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(entryType) && !string.Equals(entryType, "ALL", StringComparison.OrdinalIgnoreCase))
            filtered = filtered.Where(e => string.Equals(e.EntryType.ToString(), entryType.Trim(), StringComparison.OrdinalIgnoreCase));

        var effectiveMax = maxRows > 0 ? Math.Min(maxRows, 2000) : 500;
        var rows = filtered
            .OrderByDescending(e => e.EntryDateUtc)
            .ThenByDescending(e => e.Id)
            .Take(effectiveMax)
            .Select(e => new InProcessPolicyReportItemLegacyDto(
                e.Id,
                e.Folio,
                e.Series,
                e.EntryType.ToString(),
                e.OriginSource ?? string.Empty,
                e.FiscalYear,
                e.FiscalMonth,
                e.BeneficiaryName ?? string.Empty,
                e.EntryDateUtc,
                e.Concept,
                e.TotalDebits,
                e.TotalCredits,
                e.SourceModule ?? string.Empty,
                e.Status.ToString(),
                e.CreatedBy,
                e.CreatedAtUtc,
                e.FiscalBalanceEnabled,
                e.Vouchers.Count))
            .ToList();

        return Result<InProcessPoliciesReportResultLegacyDto>.Success(
            new InProcessPoliciesReportResultLegacyDto(
                companyId,
                start,
                end,
                fiscalAccountingMode,
                rows.Count,
                rows.Sum(r => r.TotalDebits),
                rows.Sum(r => r.TotalCredits),
                availableOrigins,
                availableSystems,
                availableStatuses,
                rows));
    }

    public async Task<Result<BatchPrintPoliciesResultLegacyDto>> BatchPrintInProcessPoliciesLegacyAsync(
        BatchPrintPoliciesLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new BatchPrintPoliciesLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<BatchPrintPoliciesResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entries = await _dbContext.AccountingJournalEntries
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(e => !e.IsDeleted && e.CompanyId == request.CompanyId && request.JournalEntryIds.Contains(e.Id))
            .ToListAsync(ct);

        if (entries.Count == 0)
            return Result<BatchPrintPoliciesResultLegacyDto>.Failure("No se encontraron pólizas seleccionadas.", "NOT_FOUND");

        var manifest = $"POL-{request.CompanyId}-{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
        return Result<BatchPrintPoliciesResultLegacyDto>.Success(
            new BatchPrintPoliciesResultLegacyDto(
                entries.Count,
                entries.Sum(e => e.TotalDebits),
                entries.Sum(e => e.TotalCredits),
                manifest,
                "Polizas generadas para impresion."));
    }

    public async Task<Result<DailyJournalBookReportResultLegacyDto>> QueryDailyJournalBookReportLegacyAsync(
        int companyId,
        string? entryType = null,
        string? fromNumber = null,
        string? toNumber = null,
        bool allEntries = false,
        bool filterByDate = true,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? accountCode = null,
        string? costCenter = null,
        string? originSource = null,
        string? beneficiary = null,
        string? reference = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<DailyJournalBookReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(nowUtc.Year, nowUtc.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(
            rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd,
            DateTimeKind.Utc);

        var itemsQuery = _dbContext.AccountingJournalEntryItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(i => i.JournalEntry)
            .Where(i => !i.IsDeleted && i.JournalEntry != null && !i.JournalEntry.IsDeleted && i.JournalEntry.CompanyId == companyId);

        var rawLines = await itemsQuery.ToListAsync(ct);

        var origins = rawLines
            .Select(l => l.JournalEntry!.OriginSource)
            .Where(o => !string.IsNullOrWhiteSpace(o))
            .Select(o => o!.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(o => o)
            .ToList();

        IEnumerable<Domain.Entities.AccountingJournalEntryItem> filtered = rawLines;

        if (filterByDate)
            filtered = filtered.Where(l => l.JournalEntry!.EntryDateUtc >= start && l.JournalEntry.EntryDateUtc <= end);

        if (!string.IsNullOrWhiteSpace(entryType) && !string.Equals(entryType, "ALL", StringComparison.OrdinalIgnoreCase))
            filtered = filtered.Where(l => string.Equals(l.JournalEntry!.EntryType.ToString(), entryType.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!allEntries)
        {
            if (!string.IsNullOrWhiteSpace(fromNumber))
                filtered = filtered.Where(l => string.Compare(l.JournalEntry!.Folio, fromNumber.Trim(), StringComparison.OrdinalIgnoreCase) >= 0);
            if (!string.IsNullOrWhiteSpace(toNumber))
                filtered = filtered.Where(l => string.Compare(l.JournalEntry!.Folio, toNumber.Trim(), StringComparison.OrdinalIgnoreCase) <= 0);
        }

        if (!string.IsNullOrWhiteSpace(accountCode))
            filtered = filtered.Where(l => l.AccountCode.Contains(accountCode.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(costCenter))
            filtered = filtered.Where(l => l.CostCenterCode != null && l.CostCenterCode.Contains(costCenter.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(originSource))
            filtered = filtered.Where(l => string.Equals(l.JournalEntry!.OriginSource?.Trim(), originSource.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(beneficiary))
            filtered = filtered.Where(l => l.JournalEntry!.BeneficiaryName != null && l.JournalEntry.BeneficiaryName.Contains(beneficiary.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(reference))
            filtered = filtered.Where(l => l.Reference.Contains(reference.Trim(), StringComparison.OrdinalIgnoreCase));

        var rows = filtered
            .OrderBy(l => l.JournalEntry!.EntryDateUtc)
            .ThenBy(l => l.AccountingJournalEntryId)
            .ThenBy(l => l.LineNumber)
            .Select(l => new DailyJournalBookLineLegacyDto(
                l.AccountingJournalEntryId,
                l.Id,
                l.JournalEntry!.Folio,
                l.JournalEntry.EntryType.ToString(),
                l.JournalEntry.EntryDateUtc,
                l.AccountCode,
                l.AccountName,
                l.CostCenterCode ?? string.Empty,
                l.JournalEntry.OriginSource ?? string.Empty,
                l.JournalEntry.BeneficiaryName ?? string.Empty,
                l.Reference,
                string.IsNullOrWhiteSpace(l.LineConcept) ? l.JournalEntry.Concept : l.LineConcept,
                l.Debit,
                l.Credit))
            .ToList();

        var sumDebits = rows.Sum(r => r.Debit);
        var sumCredits = rows.Sum(r => r.Credit);

        return Result<DailyJournalBookReportResultLegacyDto>.Success(
            new DailyJournalBookReportResultLegacyDto(
                companyId,
                start,
                end,
                rows.Count,
                sumDebits,
                sumCredits,
                Math.Abs(sumDebits - sumCredits) < 0.01m,
                origins,
                rows));
    }
}
