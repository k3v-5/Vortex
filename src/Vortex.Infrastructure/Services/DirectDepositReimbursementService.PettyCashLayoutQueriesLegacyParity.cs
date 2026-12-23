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

public partial class DirectDepositReimbursementService
{
    public async Task<Result<IReadOnlyList<TreasuryLayoutTemplateLegacyDto>>> GetPettyCashLayoutTemplatesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TreasuryLayoutTemplateLegacyDto>>.Failure("CompanyId inválido.", "VALIDATION");

        var items = await _dbContext.TreasuryLayoutTemplates
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted)
            .OrderBy(t => t.BankName).ThenBy(t => t.LayoutName)
            .ToListAsync(ct);

        return Result<IReadOnlyList<TreasuryLayoutTemplateLegacyDto>>.Success(
            items.Select(TreasuryLayoutParityHelper.MapTemplateDto).ToList());
    }

    public async Task<Result<TreasuryLayoutTemplateLegacyDto>> SavePettyCashLayoutTemplateLegacyAsync(
        SaveTreasuryLayoutTemplateLegacyRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.BankId <= 0 || string.IsNullOrWhiteSpace(request.LayoutName))
            return Result<TreasuryLayoutTemplateLegacyDto>.Failure("Banco y nombre de layout son obligatorios.", "VALIDATION");

        var actor = TreasuryLayoutParityHelper.NormalizeActor(user);
        var now = DateTime.UtcNow;
        TreasuryLayoutTemplate entity;

        if (request.Id > 0)
        {
            entity = await _dbContext.TreasuryLayoutTemplates
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct)
                ?? null!;
            if (entity == null)
                return Result<TreasuryLayoutTemplateLegacyDto>.Failure("Plantilla de layout no encontrada.", "NOT_FOUND");
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new TreasuryLayoutTemplate
            {
                CompanyId = companyId,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.TreasuryLayoutTemplates.Add(entity);
        }

        entity.BankId = request.BankId;
        entity.BankCode = (request.BankCode ?? string.Empty).Trim().ToUpperInvariant();
        entity.BankName = request.BankName.Trim().ToUpperInvariant();
        entity.LayoutName = request.LayoutName.Trim();
        entity.TreasuryType = string.IsNullOrWhiteSpace(request.TreasuryType) ? "CAJA_CHICA" : request.TreasuryType.Trim().ToUpperInvariant();
        entity.IsSameBank = request.IsSameBank;
        entity.FileExtension = string.IsNullOrWhiteSpace(request.FileExtension) ? "txt" : request.FileExtension.Trim().ToLowerInvariant();
        entity.FieldDelimiter = string.IsNullOrEmpty(request.FieldDelimiter) ? "|" : request.FieldDelimiter;
        entity.IncludeHeader = request.IncludeHeader;
        entity.IncludeSummary = request.IncludeSummary;
        entity.LegacyLayoutCode = request.LegacyLayoutCode?.Trim();
        entity.IsActive = request.IsActive;

        await _dbContext.SaveChangesAsync(ct);
        return Result<TreasuryLayoutTemplateLegacyDto>.Success(TreasuryLayoutParityHelper.MapTemplateDto(entity));
    }

    public async Task<Result<IReadOnlyList<TreasuryLayoutBankAccountLookupDto>>> GetPettyCashLayoutBankAccountsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TreasuryLayoutBankAccountLookupDto>>.Failure("CompanyId inválido.", "VALIDATION");

        var list = await TreasuryLayoutParityHelper.QueryTreasuryBankAccountsAsync(
            _dbContext, companyId, onlyPettyCash: true, onlyAdvancesAndExpenses: null, ct);
        return Result<IReadOnlyList<TreasuryLayoutBankAccountLookupDto>>.Success(list);
    }

    public async Task<Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>> GetPettyCashLayoutItemsLegacyAsync(
        int companyId,
        string? status = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>.Failure("CompanyId inválido.", "VALIDATION");

        var query = _dbContext.TreasuryLayoutDepositItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.TreasuryScope == "CAJA_CHICA" && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());
        if (fromDate.HasValue)
            query = query.Where(x => (x.DepositDateUtc ?? x.CreatedAtUtc) >= fromDate.Value);
        if (toDate.HasValue)
            query = query.Where(x => (x.DepositDateUtc ?? x.CreatedAtUtc) <= toDate.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(x => x.Folio.ToLower().Contains(term)
                                     || x.BeneficiaryName.ToLower().Contains(term)
                                     || (x.BatchToken != null && x.BatchToken.ToLower().Contains(term)));
        }

        var rows = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(ct);

        return Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>.Success(
            rows.Select(TreasuryLayoutParityHelper.MapDepositItemDto).ToList());
    }

    public async Task<Result<TreasuryLayoutDepositItemDto>> StagePettyCashLayoutItemLegacyAsync(
        StageTreasuryLayoutDepositItemRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TreasuryLayoutDepositItemDto>.Failure("CompanyId inválido.", "VALIDATION");

        var entity = new TreasuryLayoutDepositItem
        {
            CompanyId = companyId,
            TreasuryScope = "CAJA_CHICA",
            SourceEntityType = string.IsNullOrWhiteSpace(request.SourceEntityType) ? "PETTY_CASH_DISBURSEMENT" : request.SourceEntityType.Trim().ToUpperInvariant(),
            SourceEntityId = request.SourceEntityId,
            Folio = request.Folio.Trim().ToUpperInvariant(),
            DepositKind = string.IsNullOrWhiteSpace(request.DepositKind) ? "CAJA_CHICA" : request.DepositKind.Trim().ToUpperInvariant(),
            BusinessUnitName = (request.BusinessUnitName ?? string.Empty).Trim(),
            BeneficiaryEmployeeId = request.BeneficiaryEmployeeId,
            BeneficiaryName = request.BeneficiaryName.Trim(),
            DestinationBankId = request.DestinationBankId,
            DestinationBankName = request.DestinationBankName.Trim().ToUpperInvariant(),
            BeneficiaryBankAccount = (request.BeneficiaryBankAccount ?? string.Empty).Trim(),
            BeneficiaryClabe = (request.BeneficiaryClabe ?? string.Empty).Trim(),
            BeneficiaryCardNumber = (request.BeneficiaryCardNumber ?? string.Empty).Trim(),
            Amount = request.Amount,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
            ExchangeRate = request.ExchangeRate > 0m ? request.ExchangeRate : 1.0m,
            BankReadyFlag = request.BankReadyFlag,
            AccountingReadyFlag = request.AccountingReadyFlag,
            DepositDateUtc = request.DepositDateUtc,
            Status = "PENDIENTE",
            Notes = request.Notes?.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = TreasuryLayoutParityHelper.NormalizeActor(user)
        };

        _dbContext.TreasuryLayoutDepositItems.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<TreasuryLayoutDepositItemDto>.Success(TreasuryLayoutParityHelper.MapDepositItemDto(entity));
    }

    public async Task<Result<TreasuryLayoutGeneratedBatchLegacyDto>> GeneratePettyCashBatchLayoutLegacyAsync(
        GenerateTreasuryLayoutBatchLegacyRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.WithdrawalBankAccountId <= 0 || request.DepositItemIds.Count == 0)
            return Result<TreasuryLayoutGeneratedBatchLegacyDto>.Failure("Seleccione cuenta bancaria y depósitos pendientes.", "VALIDATION");

        var bankAccount = await _dbContext.BankAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == request.WithdrawalBankAccountId && b.CompanyId == companyId && !b.IsDeleted && b.IsActive, ct);
        if (bankAccount == null)
            return Result<TreasuryLayoutGeneratedBatchLegacyDto>.Failure("Cuenta bancaria de retiro no encontrada.", "NOT_FOUND");

        var items = await _dbContext.TreasuryLayoutDepositItems
            .Where(x => x.CompanyId == companyId
                        && x.TreasuryScope == "CAJA_CHICA"
                        && !x.IsDeleted
                        && request.DepositItemIds.Contains(x.Id))
            .ToListAsync(ct);

        if (items.Count != request.DepositItemIds.Distinct().Count())
            return Result<TreasuryLayoutGeneratedBatchLegacyDto>.Failure("Uno o más depósitos de caja chica no existen en la empresa.", "NOT_FOUND");

        if (items.Any(i => i.Status != "PENDIENTE"))
            return Result<TreasuryLayoutGeneratedBatchLegacyDto>.Failure("Todos los depósitos seleccionados deben estar en estatus PENDIENTE.", "CONFLICT");

        if (items.Any(i => !i.BankReadyFlag || i.Amount <= 0m))
            return Result<TreasuryLayoutGeneratedBatchLegacyDto>.Failure("Todos los depósitos deben tener información bancaria válida e importe positivo.", "VALIDATION");

        var templateLink = await _dbContext.BankAccountTreasuryLayoutLinks
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.CompanyId == companyId && !l.IsDeleted && l.BankAccountId == bankAccount.Id && l.Status == "ACTIVO", ct);

        TreasuryLayoutTemplate? template = templateLink != null
            ? await _dbContext.TreasuryLayoutTemplates.AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == templateLink.LayoutId && t.CompanyId == companyId && !t.IsDeleted, ct)
            : await _dbContext.TreasuryLayoutTemplates.AsNoTracking()
                .FirstOrDefaultAsync(t => t.CompanyId == companyId && !t.IsDeleted && t.IsActive && t.TreasuryType == "CAJA_CHICA", ct);

        var now = DateTime.UtcNow;
        var execDate = request.ExecutionDateUtc ?? now;
        var actor = TreasuryLayoutParityHelper.NormalizeActor(user);
        var batchToken = TreasuryLayoutParityHelper.GenerateLegacyBatchToken(actor, now);
        var (fileName, content, sha256) = TreasuryLayoutParityHelper.BuildLayoutPayload(
            "CAJA_CHICA", template, bankAccount, items, isSameBank: true, execDate, batchToken);

        var layOutBatch = new TreasuryLayOutBatch
        {
            CompanyId = companyId,
            LayoutFolio = batchToken,
            CorporateBankAccountId = bankAccount.Id,
            BankDestinationProtocol = template?.LayoutName ?? bankAccount.BankName,
            ExecutionDate = execDate,
            TotalTransactionsCount = items.Count,
            TotalBatchAmount = items.Sum(i => i.Amount),
            PayloadSha256Hash = sha256,
            Status = "GENERADO",
            CreatedAtUtc = now,
            CreatedBy = actor
        };
        _dbContext.TreasuryLayOutBatches.Add(layOutBatch);
        await _dbContext.SaveChangesAsync(ct);

        var archive = new TreasuryLayoutExecutionArchive
        {
            CompanyId = companyId,
            TreasuryScope = "CAJA_CHICA",
            BatchToken = batchToken,
            TreasuryLayOutBatchId = layOutBatch.Id,
            WithdrawalBankAccountId = bankAccount.Id,
            LayoutTemplateId = template?.Id,
            IsSameBank = true,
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

            if (item.SourceEntityType == "PETTY_CASH_DISBURSEMENT" && item.SourceEntityId > 0)
            {
                var disb = await _dbContext.PettyCashTreasuryDisbursements
                    .FirstOrDefaultAsync(p => p.Id == item.SourceEntityId && p.CompanyId == companyId && !p.IsDeleted, ct);
                if (disb != null)
                {
                    disb.BankLayoutToken = batchToken;
                    disb.LayoutGeneratedAtUtc = now;
                    disb.Status = "LAYOUT_GENERADO";
                    disb.UpdatedAtUtc = now;
                    disb.UpdatedBy = actor;
                }
            }
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<TreasuryLayoutGeneratedBatchLegacyDto>.Success(new TreasuryLayoutGeneratedBatchLegacyDto(
            batchToken,
            bankAccount.Id,
            items.Count,
            items.Sum(i => i.Amount),
            0,
            0m,
            layOutBatch.Id,
            new[] { TreasuryLayoutParityHelper.MapArchiveDto(archive) }));
    }

    public async Task<Result<IReadOnlyList<TreasuryLayoutExecutionArchiveDto>>> GetPettyCashLayoutHistoryLegacyAsync(
        int companyId,
        string? batchToken = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TreasuryLayoutExecutionArchiveDto>>.Failure("CompanyId inválido.", "VALIDATION");

        var query = _dbContext.TreasuryLayoutExecutionArchives
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && a.TreasuryScope == "CAJA_CHICA" && !a.IsDeleted);

        if (!string.IsNullOrWhiteSpace(batchToken))
            query = query.Where(a => a.BatchToken == batchToken.Trim());

        var list = await query
            .OrderByDescending(a => a.GeneratedAtUtc)
            .ToListAsync(ct);

        return Result<IReadOnlyList<TreasuryLayoutExecutionArchiveDto>>.Success(
            list.Select(TreasuryLayoutParityHelper.MapArchiveDto).ToList());
    }
}
