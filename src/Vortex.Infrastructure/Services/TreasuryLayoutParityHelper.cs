using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

internal static class TreasuryLayoutParityHelper
{
    internal static string NormalizeActor(string? user) =>
        string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

    internal static string GenerateLegacyBatchToken(string? user, DateTime utcNow)
    {
        var raw = NormalizeActor(user).ToUpperInvariant();
        var cleanChars = raw.Where(char.IsLetterOrDigit).Take(12).ToArray();
        var prefix = cleanChars.Length > 0 ? new string(cleanChars) : "USER";
        return $"{prefix}{utcNow:ddMMyyHHmmss}";
    }

    internal static (string FileName, string Content, string Sha256) BuildLayoutPayload(
        string scope,
        TreasuryLayoutTemplate? template,
        BankAccount withdrawalAccount,
        IReadOnlyList<TreasuryLayoutDepositItem> items,
        bool isSameBank,
        DateTime executionDateUtc,
        string batchToken)
    {
        var ext = template?.FileExtension ?? "txt";
        var sep = string.IsNullOrEmpty(template?.FieldDelimiter) ? "|" : template.FieldDelimiter;
        var modeTag = isSameBank ? "MISMO_BANCO" : "INTERBANCARIO";
        var safeScope = scope.ToLowerInvariant();
        var fileName = $"{safeScope}_{modeTag}_{batchToken}.{ext}";

        var sb = new StringBuilder();
        if (template?.IncludeHeader == true)
        {
            sb.AppendLine(string.Join(sep,
                "TIPO", batchToken, withdrawalAccount.BankName, withdrawalAccount.AccountNumber,
                executionDateUtc.ToString("yyyyMMdd", CultureInfo.InvariantCulture),
                items.Count.ToString(CultureInfo.InvariantCulture),
                items.Sum(i => i.Amount).ToString("0.00", CultureInfo.InvariantCulture)));
        }

        foreach (var item in items)
        {
            var destAccount = isSameBank
                ? (!string.IsNullOrWhiteSpace(item.BeneficiaryBankAccount) ? item.BeneficiaryBankAccount : item.BeneficiaryCardNumber)
                : (!string.IsNullOrWhiteSpace(item.BeneficiaryClabe) ? item.BeneficiaryClabe : item.BeneficiaryBankAccount);

            sb.AppendLine(string.Join(sep,
                item.Folio,
                withdrawalAccount.AccountNumber,
                destAccount,
                item.DestinationBankName,
                item.Amount.ToString("0.00", CultureInfo.InvariantCulture),
                item.Currency,
                item.BeneficiaryName,
                $"{item.DepositKind}-{item.Folio}"));
        }

        if (template?.IncludeSummary == true)
        {
            sb.AppendLine(string.Join(sep,
                "TOTAL",
                items.Count.ToString(CultureInfo.InvariantCulture),
                items.Sum(i => i.Amount).ToString("0.00", CultureInfo.InvariantCulture)));
        }

        var content = sb.ToString();
                var sha256 = Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(content);
        return (fileName, content, sha256);
    }

    internal static async Task<bool> IsReferenceDuplicateAsync(
        VortexDbContext db,
        int companyId,
        int withdrawalBankAccountId,
        string normalizedReference,
        int excludeDepositItemId,
        CancellationToken ct)
    {
        var dupItem = await db.TreasuryLayoutDepositItems
            .AnyAsync(x => x.CompanyId == companyId
                           && !x.IsDeleted
                           && x.Id != excludeDepositItemId
                           && x.WithdrawalBankAccountId == withdrawalBankAccountId
                           && x.Status != "CANCELADO"
                           && x.ReferenceNumber == normalizedReference, ct);
        if (dupItem)
            return true;

        var dupMovement = await db.BankMovements
            .AnyAsync(m => m.CompanyId == companyId
                           && !m.IsDeleted
                           && m.BankAccountId == withdrawalBankAccountId
                           && m.Status != "CANCELADO"
                           && m.ReferenceNumber == normalizedReference, ct);
        return dupMovement;
    }

    internal static async Task<bool> IsAccountingPeriodClosedAsync(
        VortexDbContext db,
        int companyId,
        DateTime movementDateUtc,
        CancellationToken ct)
    {
        return await db.AccountingPeriods
            .AnyAsync(p => p.CompanyId == companyId
                           && p.StartDateUtc <= movementDateUtc
                           && p.EndDateUtc >= movementDateUtc
                           && p.Status == "CERRADO", ct);
    }

    internal static async Task<int> CreateBalancedPolicyVoucherAsync(
        VortexDbContext db,
        int companyId,
        TreasuryLayoutDepositItem item,
        BankAccount bankAccount,
        DateTime voucherDateUtc,
        string concept,
        string actor,
        CancellationToken ct)
    {
        var maxFolio = await db.JournalVouchers
            .Where(v => v.CompanyId == companyId && v.VoucherType == "EGRESOS")
            .Select(v => (int?)v.Folio)
            .MaxAsync(ct) ?? 0;

        var voucher = new JournalVoucher
        {
            CompanyId = companyId,
            FiscalYear = voucherDateUtc.Year,
            PeriodNumber = voucherDateUtc.Month,
            VoucherType = "EGRESOS",
            Series = "EGR",
            Folio = maxFolio + 1,
            Concept = concept,
            VoucherDateUtc = voucherDateUtc,
            TotalDebits = item.Amount,
            TotalCredits = item.Amount,
            IsBalanced = true,
            Status = "CONTABILIZADA",
            Beneficiary = item.BeneficiaryName,
            BeneficiaryType = item.TreasuryScope,
            SourceModule = $"TESORERIA_{item.TreasuryScope}",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor,
            Items = new List<JournalVoucherItem>
            {
                new()
                {
                    LineNumber = 1,
                    AccountId = item.BeneficiaryEmployeeId,
                    AccountNumber = item.TreasuryScope == "CAJA_CHICA" ? "1105-001" : "1130-001",
                    AccountName = item.TreasuryScope == "CAJA_CHICA" ? "FONDO FIJO CAJA CHICA" : "DEUDORES DIVERSOS / ANTICIPOS",
                    MovementType = "CARGO",
                    DebitAmount = item.Amount,
                    CreditAmount = 0m,
                    Concept = concept,
                    Reference = item.ReferenceNumber ?? item.Folio
                },
                new()
                {
                    LineNumber = 2,
                    AccountId = bankAccount.Id,
                    AccountNumber = $"1102-{bankAccount.Id:D3}",
                    AccountName = $"BANCOS {bankAccount.BankName} {bankAccount.AccountNumber}",
                    MovementType = "ABONO",
                    DebitAmount = 0m,
                    CreditAmount = item.Amount,
                    Concept = concept,
                    Reference = item.ReferenceNumber ?? item.Folio
                }
            }
        };

        db.JournalVouchers.Add(voucher);
        await db.SaveChangesAsync(ct);
        return voucher.Id;
    }

    internal static TreasuryLayoutTemplateLegacyDto MapTemplateDto(TreasuryLayoutTemplate t) =>
        new(t.Id, t.CompanyId, t.BankId, t.BankCode, t.BankName, t.LayoutName, t.TreasuryType,
            t.IsSameBank, t.FileExtension, t.FieldDelimiter, t.IncludeHeader, t.IncludeSummary,
            t.LegacyLayoutCode, t.IsActive);

    internal static TreasuryLayoutDepositItemDto MapDepositItemDto(TreasuryLayoutDepositItem d) =>
        new(d.Id, d.CompanyId, d.TreasuryScope, d.SourceEntityType, d.SourceEntityId, d.Folio,
            d.DepositKind, d.BusinessUnitName, d.BeneficiaryEmployeeId, d.BeneficiaryName,
            d.DestinationBankId, d.DestinationBankName, d.BeneficiaryBankAccount, d.BeneficiaryClabe,
            d.BeneficiaryCardNumber, d.Amount, d.Currency, d.ExchangeRate, d.BankReadyFlag,
            d.AccountingReadyFlag, d.BatchToken, d.WithdrawalBankAccountId, d.LayoutTemplateId,
            d.PaymentMethodCode, d.CheckNumber, d.CheckFormatCode, d.ReferenceNumber,
            d.DepositDateUtc, d.MovementDateUtc, d.LinkedBankMovementId, d.LinkedJournalVoucherId,
            d.HasJournalVoucher, d.LinkedAgreementId, d.LinkedSettlementId,
            d.HasPendingExpenseSettlement, d.Status);

    internal static TreasuryLayoutExecutionArchiveDto MapArchiveDto(TreasuryLayoutExecutionArchive a) =>
        new(a.Id, a.CompanyId, a.TreasuryScope, a.BatchToken, a.WithdrawalBankAccountId,
            a.LayoutTemplateId, a.IsSameBank, a.ItemsCount, a.TotalAmount, a.FileName,
            a.LayoutContent, a.ContentSha256, a.Status, a.GeneratedAtUtc, a.GeneratedBy);

    internal static async Task<IReadOnlyList<TreasuryLayoutBankAccountLookupDto>> QueryTreasuryBankAccountsAsync(
        VortexDbContext db,
        int companyId,
        bool? onlyPettyCash,
        bool? onlyAdvancesAndExpenses,
        CancellationToken ct)
    {
        var profilesQuery = db.BankAccountTreasuryProfiles
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted && p.Status == "ACTIVO");

        if (onlyPettyCash == true)
            profilesQuery = profilesQuery.Where(p => p.ShowPettyCash);
        if (onlyAdvancesAndExpenses == true)
            profilesQuery = profilesQuery.Where(p => p.ShowAdvancesAndExpenses);

        var profiles = await profilesQuery.ToListAsync(ct);
        var accounts = await db.BankAccounts
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && a.IsActive)
            .ToListAsync(ct);
        var links = await db.BankAccountTreasuryLayoutLinks
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && !l.IsDeleted && l.Status == "ACTIVO")
            .ToListAsync(ct);

        var result = new List<TreasuryLayoutBankAccountLookupDto>();
        foreach (var account in accounts)
        {
            var profile = profiles.FirstOrDefault(p => p.BankAccountId == account.Id);
            if ((onlyPettyCash == true || onlyAdvancesAndExpenses == true) && profile == null)
                continue;

            var sameBankLink = links.FirstOrDefault(l => l.BankAccountId == account.Id && !l.LayoutType.Contains("INTERBANC", StringComparison.OrdinalIgnoreCase));
            var interbankLink = links.FirstOrDefault(l => l.BankAccountId == account.Id && l.LayoutType.Contains("INTERBANC", StringComparison.OrdinalIgnoreCase));

            result.Add(new TreasuryLayoutBankAccountLookupDto(
                account.Id,
                profile?.BankCatalogId ?? 0,
                account.BankName,
                account.AccountNumber,
                account.Clabe,
                account.Currency,
                account.Alias,
                profile?.CheckFormatId,
                profile?.PolicyGenerationMode,
                profile?.SkipClientDepositPolicy ?? false,
                sameBankLink?.LayoutId,
                interbankLink?.LayoutId));
        }

        return result;
    }
}
