using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ElectronicAccountingService
{
    public async Task<Result<IReadOnlyList<int>>> ListElectronicAccountingAccountLevelsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<int>>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        await EnsureDefaultAccountsAndCodesAsync(companyId, ct);

        var levels = await _context.AccountingAccounts
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId)
            .Select(a => a.Level)
            .Distinct()
            .OrderBy(l => l)
            .ToListAsync(ct);

        return Result<IReadOnlyList<int>>.Success(levels);
    }

    public async Task<Result<LegacyTrialBalanceAccountLookupDto>> FindElectronicAccountingAccountLegacyAsync(
        int companyId,
        string accountNumber,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<LegacyTrialBalanceAccountLookupDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");
        if (string.IsNullOrWhiteSpace(accountNumber))
            return Result<LegacyTrialBalanceAccountLookupDto>.Failure("Cuenta no Existe!.", "NOT_FOUND");

        await EnsureDefaultAccountsAndCodesAsync(companyId, ct);

        var code = accountNumber.Trim();
        var account = await _context.AccountingAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.AccountNumber == code, ct);

        if (account == null)
            return Result<LegacyTrialBalanceAccountLookupDto>.Failure("Cuenta no Existe!.", "NOT_FOUND");

        return Result<LegacyTrialBalanceAccountLookupDto>.Success(new LegacyTrialBalanceAccountLookupDto(
            account.Id,
            account.AccountNumber,
            account.AccountName,
            account.Level,
            account.Nature,
            account.IsAffectable,
            account.SatGroupingCode));
    }

    public async Task<Result<LegacyTrialBalanceReportResultDto>> GetComprobacionTrialBalanceReportLegacyAsync(
        int companyId,
        bool isExtraordinaryPeriod = false,
        int? fiscalYear = null,
        int? periodNumber = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? accountStart = null,
        string? accountEnd = null,
        int? accountLevel = null,
        bool onlyAccountsWithMovement = false,
        bool includeInitialBalances = true,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<LegacyTrialBalanceReportResultDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var year = fiscalYear ?? DateTime.UtcNow.Year;
        var period = periodNumber ?? (isExtraordinaryPeriod ? 13 : DateTime.UtcNow.Month);
        var start = NormalizeTrialStart(startDateUtc ?? new DateTime(year, 1, 1));
        var end = NormalizeTrialEnd(endDateUtc ?? DateTime.UtcNow);

        return await BuildTrialBalanceReportCoreAsync(
            companyId,
            "COMPROBACION",
            isExtraordinaryPeriod,
            isExtraordinaryPeriod ? year : null,
            isExtraordinaryPeriod ? period : null,
            isExtraordinaryPeriod ? null : start,
            isExtraordinaryPeriod ? null : end,
            "APLICADA",
            accountStart,
            accountEnd,
            accountLevel,
            onlyAccountsWithMovement,
            includeInitialBalances,
            ct);
    }

    public async Task<Result<LegacyTrialBalanceReportResultDto>> GetFiscalTrialBalanceReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? voucherStatus = null,
        string? accountStart = null,
        string? accountEnd = null,
        int? accountLevel = null,
        bool onlyAccountsWithMovement = false,
        bool includeInitialBalances = true,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<LegacyTrialBalanceReportResultDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var start = NormalizeTrialStart(startDateUtc ?? new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1));
        var end = NormalizeTrialEnd(endDateUtc ?? DateTime.UtcNow);
        var normalizedStatus = string.IsNullOrWhiteSpace(voucherStatus) ? "APLICADA" : voucherStatus.Trim().ToUpperInvariant();

        return await BuildTrialBalanceReportCoreAsync(
            companyId,
            "FISCAL",
            false,
            null,
            null,
            start,
            end,
            normalizedStatus,
            accountStart,
            accountEnd,
            accountLevel,
            onlyAccountsWithMovement,
            includeInitialBalances,
            ct);
    }

    public async Task<Result<LegacyTrialBalanceXmlExportDto>> GetComprobacionTrialBalanceSatXmlLegacyAsync(
        int companyId,
        int fiscalYear,
        int periodNumber,
        string? sendType = null,
        string? companyRfc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || fiscalYear < 2000 || periodNumber < 1 || periodNumber > 13)
            return Result<LegacyTrialBalanceXmlExportDto>.Failure("Parámetros de periodo fiscal inválidos.", "VALIDATION_ERROR");

        var report = await BuildTrialBalanceReportCoreAsync(
            companyId,
            "COMPROBACION",
            true,
            fiscalYear,
            periodNumber,
            null,
            null,
            "APLICADA",
            null,
            null,
            null,
            onlyAccountsWithMovement: false,
            includeInitialBalances: true,
            ct);

        if (!report.IsSuccess)
            return Result<LegacyTrialBalanceXmlExportDto>.Failure(report.Error ?? "No fue posible generar balanza.", report.ErrorCode);

        var rfc = string.IsNullOrWhiteSpace(companyRfc) ? "XAXX010101000" : companyRfc.Trim().ToUpperInvariant();
        var tipoEnvio = string.IsNullOrWhiteSpace(sendType) ? "N" : sendType.Trim().ToUpperInvariant();
        var fileName = $"{rfc}{fiscalYear}{periodNumber:D2}B{tipoEnvio}.xml";
        XNamespace ns = "www.sat.gob.mx/esquemas/ContabilidadE/1_3/BalanzaComprobacion";

        var doc = new XDocument(
            new XDeclaration("1.0", "UTF-8", "yes"),
            new XElement(ns + "Balanza",
                new XAttribute("Version", "1.3"),
                new XAttribute("RFC", rfc),
                new XAttribute("Mes", periodNumber.ToString("D2")),
                new XAttribute("Anio", fiscalYear),
                new XAttribute("TipoEnvio", tipoEnvio),
                report.Value!.Rows.Select(r => new XElement(ns + "Ctas",
                    new XAttribute("NumCta", r.AccountNumber),
                    new XAttribute("SaldoIni", r.InitialBalance.ToString("F2")),
                    new XAttribute("Debe", r.PeriodDebit.ToString("F2")),
                    new XAttribute("Haber", r.PeriodCredit.ToString("F2")),
                    new XAttribute("SaldoFin", r.EndingBalance.ToString("F2"))))));

        return Result<LegacyTrialBalanceXmlExportDto>.Success(new LegacyTrialBalanceXmlExportDto(
            companyId,
            fiscalYear,
            periodNumber,
            tipoEnvio,
            fileName,
            doc.ToString(),
            report.Value.Rows.Count,
            report.Value.TotalPeriodDebit,
            report.Value.TotalPeriodCredit));
    }

    private async Task<Result<LegacyTrialBalanceReportResultDto>> BuildTrialBalanceReportCoreAsync(
        int companyId,
        string reportMode,
        bool isExtraordinaryPeriod,
        int? fiscalYear,
        int? periodNumber,
        DateTime? startDateUtc,
        DateTime? endDateUtc,
        string voucherStatusFilter,
        string? accountStart,
        string? accountEnd,
        int? accountLevel,
        bool onlyAccountsWithMovement,
        bool includeInitialBalances,
        CancellationToken ct)
    {
        await EnsureDefaultAccountsAndCodesAsync(companyId, ct);

        var acctQuery = _context.AccountingAccounts
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId);

        if (accountLevel is > 0)
            acctQuery = acctQuery.Where(a => a.Level == accountLevel.Value);

        if (!string.IsNullOrWhiteSpace(accountStart))
        {
            var startCode = accountStart.Trim();
            acctQuery = acctQuery.Where(a => string.Compare(a.AccountNumber, startCode) >= 0);
        }

        if (!string.IsNullOrWhiteSpace(accountEnd))
        {
            var endCode = accountEnd.Trim();
            acctQuery = acctQuery.Where(a => string.Compare(a.AccountNumber, endCode) <= 0);
        }

        var accounts = await acctQuery.OrderBy(a => a.AccountNumber).ToListAsync(ct);

        var itemsQuery = _context.JournalVoucherItems
            .Include(i => i.JournalVoucher)
            .AsNoTracking()
            .Where(i => i.JournalVoucher != null && i.JournalVoucher.CompanyId == companyId);

        if (!string.Equals(voucherStatusFilter, "TODAS", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(voucherStatusFilter, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            itemsQuery = itemsQuery.Where(i => i.JournalVoucher!.Status == voucherStatusFilter);
        }

        var allCompanyItems = await itemsQuery.ToListAsync(ct);

        List<JournalVoucherItem> periodItems;
        List<JournalVoucherItem> priorItems;

        if (isExtraordinaryPeriod)
        {
            var targetYear = fiscalYear!.Value;
            var targetPeriod = periodNumber!.Value;
            periodItems = allCompanyItems
                .Where(i => i.JournalVoucher!.FiscalYear == targetYear && i.JournalVoucher.PeriodNumber == targetPeriod)
                .ToList();
            priorItems = includeInitialBalances
                ? allCompanyItems.Where(i => i.JournalVoucher!.FiscalYear < targetYear
                    || (i.JournalVoucher.FiscalYear == targetYear && i.JournalVoucher.PeriodNumber < targetPeriod)).ToList()
                : new List<JournalVoucherItem>();
        }
        else
        {
            var start = startDateUtc!.Value;
            var end = endDateUtc!.Value;
            periodItems = allCompanyItems
                .Where(i => i.JournalVoucher!.VoucherDateUtc >= start && i.JournalVoucher.VoucherDateUtc <= end)
                .ToList();
            priorItems = includeInitialBalances
                ? allCompanyItems.Where(i => i.JournalVoucher!.VoucherDateUtc < start).ToList()
                : new List<JournalVoucherItem>();
        }

        var rows = new List<LegacyTrialBalanceRowDto>(accounts.Count);
        foreach (var acc in accounts)
        {
            var pItems = periodItems.Where(i => i.AccountId == acc.Id || i.AccountNumber == acc.AccountNumber).ToList();
            var periodDebit = pItems.Sum(i => i.DebitAmount);
            var periodCredit = pItems.Sum(i => i.CreditAmount);

            if (onlyAccountsWithMovement && periodDebit == 0m && periodCredit == 0m)
                continue;

            decimal initDebit = 0m;
            decimal initCredit = 0m;
            if (includeInitialBalances)
            {
                var pre = priorItems.Where(i => i.AccountId == acc.Id || i.AccountNumber == acc.AccountNumber).ToList();
                initDebit = pre.Sum(i => i.DebitAmount);
                initCredit = pre.Sum(i => i.CreditAmount);
            }

            var initialNet = acc.Nature == "ACREEDORA" ? initCredit - initDebit : initDebit - initCredit;
            var endingDebit = initDebit + periodDebit;
            var endingCredit = initCredit + periodCredit;
            var endingNet = acc.Nature == "ACREEDORA" ? endingCredit - endingDebit : endingDebit - endingCredit;

            rows.Add(new LegacyTrialBalanceRowDto(
                acc.Id,
                acc.AccountNumber,
                acc.AccountName,
                acc.SatGroupingCode,
                acc.Level,
                acc.Nature,
                acc.IsAffectable,
                initialNet,
                initDebit,
                initCredit,
                periodDebit,
                periodCredit,
                endingDebit,
                endingCredit,
                endingNet));
        }

        // Legacy parity (SumaSaldoInicial/Cargos/Abonos/Saldo): sum totals only for Afectable accounts
        var affectableRows = rows.Where(r => r.IsAffectable).ToList();
        var totalInit = affectableRows.Sum(r => r.InitialBalance);
        var totalDebit = affectableRows.Sum(r => r.PeriodDebit);
        var totalCredit = affectableRows.Sum(r => r.PeriodCredit);
        var totalEnding = affectableRows.Sum(r => r.EndingBalance);

        return Result<LegacyTrialBalanceReportResultDto>.Success(new LegacyTrialBalanceReportResultDto(
            companyId,
            reportMode,
            isExtraordinaryPeriod,
            fiscalYear,
            periodNumber,
            startDateUtc,
            endDateUtc,
            voucherStatusFilter,
            onlyAccountsWithMovement,
            includeInitialBalances,
            totalInit,
            totalDebit,
            totalCredit,
            totalEnding,
            Math.Abs(totalDebit - totalCredit) <= 0.01m,
            rows.Count,
            rows));
    }

    private static DateTime NormalizeTrialStart(DateTime dt) =>
        DateTime.SpecifyKind(dt.Date, DateTimeKind.Utc);

    private static DateTime NormalizeTrialEnd(DateTime dt) =>
        DateTime.SpecifyKind(dt.TimeOfDay == TimeSpan.Zero ? dt.Date.AddDays(1).AddTicks(-1) : dt, DateTimeKind.Utc);
}
