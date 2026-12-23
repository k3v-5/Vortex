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

public partial class TreasuryReconciliationService
{
    public async Task<Result<TreasuryLayoutValidationResultDto>> ValidateTreasuryLayoutSelectionLegacyAsync(
        int companyId,
        ValidateTreasuryLayoutRequest request,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.WithdrawalBankAccountId <= 0 || request.DepositItemIds.Count == 0)
            return Result<TreasuryLayoutValidationResultDto>.Failure("Seleccione cuenta bancaria y depósitos a validar.", "VALIDATION");

        var bankAccount = await _dbContext.BankAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == request.WithdrawalBankAccountId && b.CompanyId == companyId && !b.IsDeleted && b.IsActive, ct);
        if (bankAccount == null)
            return Result<TreasuryLayoutValidationResultDto>.Failure("Cuenta bancaria de retiro no encontrada.", "NOT_FOUND");

        var items = await _dbContext.TreasuryLayoutDepositItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId
                        && x.TreasuryScope == "ANTICIPOS_GASTOS"
                        && !x.IsDeleted
                        && request.DepositItemIds.Contains(x.Id))
            .ToListAsync(ct);

        var (sameTpl, interTpl) = await ResolveSameAndInterbankTemplatesAsync(companyId, bankAccount.Id, bankAccount.BankName, ct);
        var issues = new List<TreasuryLayoutItemValidationIssueDto>(items.Count);
        var validCount = 0;
        var invalidCount = 0;
        var validAmount = 0m;

        foreach (var item in items)
        {
            var reason = ValidateSingleItem(item, bankAccount, sameTpl, interTpl, request.ValidateSameCurrency);
            if (reason == null)
            {
                validCount++;
                validAmount += item.Amount;
                issues.Add(new TreasuryLayoutItemValidationIssueDto(item.Id, item.Folio, true, "OK"));
            }
            else
            {
                invalidCount++;
                issues.Add(new TreasuryLayoutItemValidationIssueDto(item.Id, item.Folio, false, reason));
            }
        }

        if (items.Count != request.DepositItemIds.Distinct().Count())
        {
            invalidCount += request.DepositItemIds.Distinct().Count() - items.Count;
            issues.Add(new TreasuryLayoutItemValidationIssueDto(0, "N/A", false, "Uno o más depósitos solicitados no existen en la empresa."));
        }

        return Result<TreasuryLayoutValidationResultDto>.Success(new TreasuryLayoutValidationResultDto(
            invalidCount == 0 && validCount > 0,
            validCount,
            invalidCount,
            validAmount,
            sameTpl?.LayoutName,
            interTpl?.LayoutName,
            issues));
    }

    public async Task<Result<TreasuryLayoutGeneratedBatchLegacyDto>> GenerateTreasuryAdvanceExpenseLayoutLegacyAsync(
        int companyId,
        GenerateTreasuryLayoutBatchLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.WithdrawalBankAccountId <= 0 || request.DepositItemIds.Count == 0)
            return Result<TreasuryLayoutGeneratedBatchLegacyDto>.Failure("Seleccione cuenta bancaria y depósitos a dispersar.", "VALIDATION");

        var bankAccount = await _dbContext.BankAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == request.WithdrawalBankAccountId && b.CompanyId == companyId && !b.IsDeleted && b.IsActive, ct);
        if (bankAccount == null)
            return Result<TreasuryLayoutGeneratedBatchLegacyDto>.Failure("Cuenta bancaria de retiro no encontrada.", "NOT_FOUND");

        var items = await _dbContext.TreasuryLayoutDepositItems
            .Where(x => x.CompanyId == companyId
                        && x.TreasuryScope == "ANTICIPOS_GASTOS"
                        && !x.IsDeleted
                        && request.DepositItemIds.Contains(x.Id))
            .ToListAsync(ct);

        if (items.Count != request.DepositItemIds.Distinct().Count())
            return Result<TreasuryLayoutGeneratedBatchLegacyDto>.Failure("Uno o más depósitos no fueron encontrados.", "NOT_FOUND");

        var (sameTpl, interTpl) = await ResolveSameAndInterbankTemplatesAsync(companyId, bankAccount.Id, bankAccount.BankName, ct);
        foreach (var item in items)
        {
            var err = ValidateSingleItem(item, bankAccount, sameTpl, interTpl, validateSameCurrency: true);
            if (err != null)
                return Result<TreasuryLayoutGeneratedBatchLegacyDto>.Failure($"{item.Folio}: {err}", "CONFLICT");
        }

        var now = DateTime.UtcNow;
        var execDate = request.ExecutionDateUtc ?? now;
        var actor = TreasuryLayoutParityHelper.NormalizeActor(user);
        var batchToken = TreasuryLayoutParityHelper.GenerateLegacyBatchToken(actor, now);

        var sameBankItems = items.Where(i => IsSameBankTransfer(i, bankAccount)).ToList();
        var interbankItems = items.Where(i => !IsSameBankTransfer(i, bankAccount)).ToList();

        var layOutBatch = new TreasuryLayOutBatch
        {
            CompanyId = companyId,
            LayoutFolio = batchToken,
            CorporateBankAccountId = bankAccount.Id,
            BankDestinationProtocol = $"{sameTpl?.LayoutName ?? bankAccount.BankName}/{interTpl?.LayoutName ?? "SPEI"}",
            ExecutionDate = execDate,
            TotalTransactionsCount = items.Count,
            TotalBatchAmount = items.Sum(i => i.Amount),
            PayloadSha256Hash = string.Empty,
            Status = "GENERADO",
            CreatedAtUtc = now,
            CreatedBy = actor
        };
        _dbContext.TreasuryLayOutBatches.Add(layOutBatch);
        await _dbContext.SaveChangesAsync(ct);

        var archives = new List<TreasuryLayoutExecutionArchiveDto>();
        if (sameBankItems.Count > 0)
        {
            var arc = await PersistArchiveAndBindItemsAsync(
                companyId, layOutBatch.Id, bankAccount, sameTpl, sameBankItems, isSameBank: true, execDate, batchToken, now, actor, ct);
            archives.Add(TreasuryLayoutParityHelper.MapArchiveDto(arc));
        }

        if (interbankItems.Count > 0)
        {
            var arc = await PersistArchiveAndBindItemsAsync(
                companyId, layOutBatch.Id, bankAccount, interTpl, interbankItems, isSameBank: false, execDate, batchToken, now, actor, ct);
            archives.Add(TreasuryLayoutParityHelper.MapArchiveDto(arc));
        }

        layOutBatch.PayloadSha256Hash = archives.FirstOrDefault()?.ContentSha256 ?? string.Empty;
        await _dbContext.SaveChangesAsync(ct);

        return Result<TreasuryLayoutGeneratedBatchLegacyDto>.Success(new TreasuryLayoutGeneratedBatchLegacyDto(
            batchToken,
            bankAccount.Id,
            sameBankItems.Count,
            sameBankItems.Sum(i => i.Amount),
            interbankItems.Count,
            interbankItems.Sum(i => i.Amount),
            layOutBatch.Id,
            archives));
    }

    private async Task<TreasuryLayoutExecutionArchive> PersistArchiveAndBindItemsAsync(
        int companyId,
        int layOutBatchId,
        BankAccount bankAccount,
        TreasuryLayoutTemplate? template,
        IReadOnlyList<TreasuryLayoutDepositItem> items,
        bool isSameBank,
        DateTime execDate,
        string batchToken,
        DateTime now,
        string actor,
        CancellationToken ct)
    {
        var (fileName, content, sha256) = TreasuryLayoutParityHelper.BuildLayoutPayload(
            "ANTICIPOS_GASTOS", template, bankAccount, items, isSameBank, execDate, batchToken);

        var archive = new TreasuryLayoutExecutionArchive
        {
            CompanyId = companyId,
            TreasuryScope = "ANTICIPOS_GASTOS",
            BatchToken = batchToken,
            TreasuryLayOutBatchId = layOutBatchId,
            WithdrawalBankAccountId = bankAccount.Id,
            LayoutTemplateId = template?.Id,
            IsSameBank = isSameBank,
            ItemsCount = items.Count,
            TotalAmount = items.Sum(i => i.Amount),
            FileName = fileName,
            LayoutContent = content,
            ContentSha256 = sha256,
            Status = "ACTIVO",
            GeneratedAtUtc = now,
            GeneratedBy = actor,
            CreatedAtUtc = now,
            CreatedBy = actor
        };
        _dbContext.TreasuryLayoutExecutionArchives.Add(archive);

        foreach (var item in items)
        {
            item.BatchToken = batchToken;
            item.WithdrawalBankAccountId = bankAccount.Id;
            item.LayoutTemplateId = template?.Id;
            item.LayoutGeneratedAtUtc = now;
            item.LayoutGeneratedBy = actor;
            item.Status = "LAYOUT_GENERADO";
            item.UpdatedAtUtc = now;
            item.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return archive;
    }

    private async Task<(TreasuryLayoutTemplate? SameBank, TreasuryLayoutTemplate? Interbank)> ResolveSameAndInterbankTemplatesAsync(
        int companyId,
        int bankAccountId,
        string bankName,
        CancellationToken ct)
    {
        var links = await _dbContext.BankAccountTreasuryLayoutLinks
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && !l.IsDeleted && l.BankAccountId == bankAccountId && l.Status == "ACTIVO")
            .ToListAsync(ct);

        var templates = await _dbContext.TreasuryLayoutTemplates
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted && t.IsActive)
            .ToListAsync(ct);

        var sameLink = links.FirstOrDefault(l => !l.LayoutType.Contains("INTERBANC", StringComparison.OrdinalIgnoreCase));
        var interLink = links.FirstOrDefault(l => l.LayoutType.Contains("INTERBANC", StringComparison.OrdinalIgnoreCase));

        var sameTpl = (sameLink != null ? templates.FirstOrDefault(t => t.Id == sameLink.LayoutId) : null)
                      ?? templates.FirstOrDefault(t => t.IsSameBank && t.BankName.Equals(bankName, StringComparison.OrdinalIgnoreCase));
        var interTpl = (interLink != null ? templates.FirstOrDefault(t => t.Id == interLink.LayoutId) : null)
                       ?? templates.FirstOrDefault(t => !t.IsSameBank);

        return (sameTpl, interTpl);
    }

    private static bool IsSameBankTransfer(TreasuryLayoutDepositItem item, BankAccount withdrawalAccount) =>
        !string.IsNullOrWhiteSpace(withdrawalAccount.BankName)
        && string.Equals(item.DestinationBankName, withdrawalAccount.BankName, StringComparison.OrdinalIgnoreCase);

    private static string? ValidateSingleItem(
        TreasuryLayoutDepositItem item,
        BankAccount bankAccount,
        TreasuryLayoutTemplate? sameTpl,
        TreasuryLayoutTemplate? interTpl,
        bool validateSameCurrency)
    {
        if (item.Status != "PENDIENTE")
            return $"El depósito se encuentra en estatus {item.Status}.";
        if (item.Amount <= 0m)
            return "El importe del depósito debe ser mayor a cero.";
        if (!item.BankReadyFlag)
            return "Falta validación bancaria (verBanco = false).";
        if (!item.AccountingReadyFlag)
            return "Falta validación contable (verContable = false).";
        if (validateSameCurrency && !string.Equals(item.Currency, bankAccount.Currency, StringComparison.OrdinalIgnoreCase))
            return $"Moneda incompatible: depósito {item.Currency} vs cuenta {bankAccount.Currency}.";

        var isSame = IsSameBankTransfer(item, bankAccount);
        if (isSame && string.IsNullOrWhiteSpace(item.BeneficiaryBankAccount) && string.IsNullOrWhiteSpace(item.BeneficiaryCardNumber))
            return "Falta cuenta o tarjeta destino para dispersión mismo banco.";
        if (!isSame && string.IsNullOrWhiteSpace(item.BeneficiaryClabe) && string.IsNullOrWhiteSpace(item.BeneficiaryBankAccount))
            return "Falta CLABE interbancaria o cuenta destino para SPEI.";
        if (isSame && sameTpl == null)
            return "La cuenta no tiene layout mismo banco configurado.";
        if (!isSame && interTpl == null)
            return "La cuenta no tiene layout interbancario configurado.";

        return null;
    }
}
