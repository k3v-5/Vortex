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

public partial class TreasuryReconciliationService
{
    private const string ViaticosTreasuryScope = "VIATICOS";

    public async Task<Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>> GetViaticosTreasurySelectionLegacyAsync(
        int companyId,
        string? status = null,
        int? bankId = null,
        int? employeeId = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>.Failure("CompanyId inválido.", "VALIDATION");

        var query = _dbContext.TreasuryLayoutDepositItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.TreasuryScope == ViaticosTreasuryScope && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            query = st switch
            {
                "SOLICITADO" => query.Where(x => x.Status == "PENDIENTE"
                                                 || x.Status == "AUTORIZADO"
                                                 || x.Status == "SOLICITADO"),
                "PAGADO" => query.Where(x => x.Status == "PAGADO"
                                             || x.Status == "LAYOUT_GENERADO"
                                             || x.Status == "CON_REFERENCIA"
                                             || x.Status == "POLIZA_GENERADA"
                                             || x.Status == "DEPOSITADO"
                                             || x.Status == "CON_POLIZA_SIN_REF"),
                _ => query.Where(x => x.Status == st)
            };
        }

        if (bankId.HasValue && bankId.Value > 0)
            query = query.Where(x => x.DestinationBankId == bankId.Value);
        if (employeeId.HasValue && employeeId.Value > 0)
            query = query.Where(x => x.BeneficiaryEmployeeId == employeeId.Value);
        if (fromDate.HasValue)
            query = query.Where(x => (x.DepositDateUtc ?? x.CreatedAtUtc) >= fromDate.Value);
        if (toDate.HasValue)
            query = query.Where(x => (x.DepositDateUtc ?? x.CreatedAtUtc) <= toDate.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(x => x.Folio.ToUpper().Contains(term)
                                     || x.BeneficiaryName.ToUpper().Contains(term)
                                     || (x.BatchToken != null && x.BatchToken.ToUpper().Contains(term))
                                     || (x.ReferenceNumber != null && x.ReferenceNumber.ToUpper().Contains(term)));
        }

        var rows = await query.OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct);
        return Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>.Success(
            rows.Select(TreasuryLayoutParityHelper.MapDepositItemDto).ToList());
    }

    public async Task<Result<TreasuryLayoutDepositItemDto>> StageViaticosDepositFromAdvanceLegacyAsync(
        StageViaticosDepositFromAdvanceRequest request,
        CancellationToken ct = default)
    {
        var val = await new StageViaticosDepositFromAdvanceRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TreasuryLayoutDepositItemDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION");

        var advance = await _dbContext.TravelExpenseAdvances
            .FirstOrDefaultAsync(a => a.Id == request.TravelExpenseAdvanceId
                                      && a.CompanyId == request.CompanyId
                                      && !a.IsDeleted, ct);
        if (advance == null)
            return Result<TreasuryLayoutDepositItemDto>.Failure("Solicitud de viáticos no encontrada.", "NOT_FOUND");
        if (advance.Status == TravelExpenseStatus.Cancelado)
            return Result<TreasuryLayoutDepositItemDto>.Failure("La solicitud de viáticos se encuentra cancelada.", "CONFLICT");

        var amount = request.OverrideAmount ?? (advance.AuthorizedAmount > 0m ? advance.AuthorizedAmount : advance.RequestedAmount);
        if (amount <= 0m)
            return Result<TreasuryLayoutDepositItemDto>.Failure("El importe del depósito de viáticos debe ser mayor a cero.", "VALIDATION");

        var duplicateActive = await _dbContext.TreasuryLayoutDepositItems
            .AnyAsync(x => x.CompanyId == request.CompanyId
                           && x.TreasuryScope == ViaticosTreasuryScope
                           && !x.IsDeleted
                           && x.Status != "CANCELADO"
                           && x.SourceEntityId == advance.Id, ct);
        if (duplicateActive)
            return Result<TreasuryLayoutDepositItemDto>.Failure(
                $"La solicitud {advance.Folio} ya cuenta con un depósito activo en layout de viáticos.", "CONFLICT");

        var actor = TreasuryLayoutParityHelper.NormalizeActor(request.User);
        var entity = new TreasuryLayoutDepositItem
        {
            CompanyId = request.CompanyId,
            TreasuryScope = ViaticosTreasuryScope,
            SourceEntityType = "TRAVEL_EXPENSE_ADVANCE",
            SourceEntityId = advance.Id,
            Folio = $"VIAT-{advance.Folio}",
            DepositKind = "VIATICOS",
            BusinessUnitName = string.IsNullOrWhiteSpace(advance.TripAssignmentFolio) ? "VIATICOS" : advance.TripAssignmentFolio,
            BeneficiaryEmployeeId = advance.EmployeeId,
            BeneficiaryName = advance.EmployeeFullName,
            DestinationBankId = request.DestinationBankId,
            DestinationBankName = request.DestinationBankName.Trim().ToUpperInvariant(),
            BeneficiaryBankAccount = (request.BeneficiaryBankAccount ?? string.Empty).Trim(),
            BeneficiaryClabe = (request.BeneficiaryClabe ?? string.Empty).Trim(),
            BeneficiaryCardNumber = (request.BeneficiaryCardNumber ?? string.Empty).Trim(),
            Amount = amount,
            Currency = "MXN",
            ExchangeRate = 1.0m,
            BankReadyFlag = true,
            AccountingReadyFlag = true,
            WithdrawalBankAccountId = request.WithdrawalBankAccountId,
            Status = "PENDIENTE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _dbContext.TreasuryLayoutDepositItems.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<TreasuryLayoutDepositItemDto>.Success(TreasuryLayoutParityHelper.MapDepositItemDto(entity));
    }

    public async Task<Result<ViaticosLayoutGeneratedBatchLegacyDto>> GenerateViaticosTreasuryLayoutBatchLegacyAsync(
        GenerateViaticosLayoutBatchLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new GenerateViaticosLayoutBatchLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ViaticosLayoutGeneratedBatchLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION");

        var bankAccount = await _dbContext.BankAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == request.WithdrawalBankAccountId
                                      && b.CompanyId == request.CompanyId
                                      && !b.IsDeleted
                                      && b.IsActive, ct);
        if (bankAccount == null)
            return Result<ViaticosLayoutGeneratedBatchLegacyDto>.Failure("Cuenta bancaria propia no encontrada o inactiva.", "NOT_FOUND");

        var distinctIds = request.DepositItemIds.Distinct().ToList();
        var items = await _dbContext.TreasuryLayoutDepositItems
            .Where(x => x.CompanyId == request.CompanyId
                        && x.TreasuryScope == ViaticosTreasuryScope
                        && !x.IsDeleted
                        && distinctIds.Contains(x.Id))
            .ToListAsync(ct);

        if (items.Count != distinctIds.Count)
            return Result<ViaticosLayoutGeneratedBatchLegacyDto>.Failure("Uno o más depósitos de viáticos no existen en la empresa.", "NOT_FOUND");

        var (sameTpl, interTpl) = await ResolveSameAndInterbankTemplatesAsync(request.CompanyId, bankAccount.Id, bankAccount.BankName, ct);
        foreach (var item in items)
        {
            var err = ValidateSingleItem(item, bankAccount, sameTpl, interTpl, request.ValidateSameCurrency);
            if (err != null)
                return Result<ViaticosLayoutGeneratedBatchLegacyDto>.Failure($"{item.Folio}: {err}", "CONFLICT");
        }

        var now = DateTime.UtcNow;
        var execDate = request.ExecutionDateUtc ?? now;
        var actor = TreasuryLayoutParityHelper.NormalizeActor(request.User);
        var batchToken = TreasuryLayoutParityHelper.GenerateLegacyBatchToken(actor, now);

        var sameBankItems = items.Where(i => IsSameBankTransfer(i, bankAccount)).ToList();
        var interbankItems = items.Where(i => !IsSameBankTransfer(i, bankAccount)).ToList();

        var layOutBatch = new TreasuryLayOutBatch
        {
            CompanyId = request.CompanyId,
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
            var arc = await PersistViaticosArchiveAsync(
                request.CompanyId, layOutBatch.Id, bankAccount, sameTpl, sameBankItems, true, execDate, batchToken, now, actor, ct);
            archives.Add(TreasuryLayoutParityHelper.MapArchiveDto(arc));
        }
        if (interbankItems.Count > 0)
        {
            var arc = await PersistViaticosArchiveAsync(
                request.CompanyId, layOutBatch.Id, bankAccount, interTpl, interbankItems, false, execDate, batchToken, now, actor, ct);
            archives.Add(TreasuryLayoutParityHelper.MapArchiveDto(arc));
        }

        layOutBatch.PayloadSha256Hash = archives.FirstOrDefault()?.ContentSha256 ?? string.Empty;
        var notificationsQueued = 0;
        if (request.SendEmailNotifications)
        {
            notificationsQueued = await QueueViaticoDepositNotificationsAsync(request.CompanyId, items, batchToken, now, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        var batchResult = new TreasuryLayoutGeneratedBatchLegacyDto(
            batchToken,
            bankAccount.Id,
            sameBankItems.Count,
            sameBankItems.Sum(i => i.Amount),
            interbankItems.Count,
            interbankItems.Sum(i => i.Amount),
            layOutBatch.Id,
            archives);

        return Result<ViaticosLayoutGeneratedBatchLegacyDto>.Success(
            new ViaticosLayoutGeneratedBatchLegacyDto(batchResult, notificationsQueued));
    }

    public async Task<Result<string>> DeleteUnpaidViaticoDepositLegacyAsync(
        int companyId,
        int depositItemId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || depositItemId <= 0)
            return Result<string>.Failure("Identificador de depósito inválido.", "VALIDATION");

        var item = await _dbContext.TreasuryLayoutDepositItems
            .FirstOrDefaultAsync(x => x.Id == depositItemId
                                      && x.CompanyId == companyId
                                      && x.TreasuryScope == ViaticosTreasuryScope
                                      && !x.IsDeleted, ct);
        if (item == null)
            return Result<string>.Failure("Depósito de viáticos no encontrado.", "NOT_FOUND");

        if (!string.IsNullOrWhiteSpace(item.ReferenceNumber)
            || item.LinkedBankMovementId.HasValue
            || item.Status is "PAGADO" or "CON_REFERENCIA" or "POLIZA_GENERADA" or "DEPOSITADO" or "CON_POLIZA_SIN_REF")
        {
            return Result<string>.Failure("No es posible eliminar un depósito de viáticos que ya fue pagado o referenciado.", "CONFLICT");
        }

        item.Status = "CANCELADO";
        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = TreasuryLayoutParityHelper.NormalizeActor(user);
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"{item.Id} Eliminado.");
    }

    public Task<Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>> SaveViaticosDepositReferencesLegacyAsync(
        int companyId,
        SaveTreasuryDepositReferencesLegacyRequest request,
        string user,
        CancellationToken ct = default) =>
        TreasuryLayoutLifecycleHelper.SaveReferencesCoreAsync(_dbContext, companyId, ViaticosTreasuryScope, request, user, ct);

    public Task<Result<TreasuryLayoutDepositItemDto>> GenerateViaticosPolicyWithoutReferenceLegacyAsync(
        int companyId,
        GenerateTreasuryPolicyWithoutReferenceRequest request,
        string user,
        CancellationToken ct = default) =>
        TreasuryLayoutLifecycleHelper.GeneratePolicyWithoutReferenceCoreAsync(_dbContext, companyId, ViaticosTreasuryScope, request, user, ct);

    public Task<Result<string>> CancelViaticosDepositLegacyAsync(
        int companyId,
        CancelTreasuryLayoutDepositRequest request,
        string user,
        CancellationToken ct = default) =>
        TreasuryLayoutLifecycleHelper.CancelDepositCoreAsync(_dbContext, companyId, ViaticosTreasuryScope, request, user, ct);

    public Task<Result<int>> UndoViaticosLayoutByTokenLegacyAsync(
        int companyId,
        UndoTreasuryLayoutByTokenRequest request,
        string user,
        CancellationToken ct = default) =>
        TreasuryLayoutLifecycleHelper.UndoLayoutByTokenCoreAsync(_dbContext, companyId, ViaticosTreasuryScope, request, user, ct);

    public async Task<Result<IReadOnlyList<ViaticosPolicyPrintItemDto>>> GetViaticosPolicyPrintSummaryLegacyAsync(
        int companyId,
        IReadOnlyList<int> depositItemIds,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || depositItemIds == null || depositItemIds.Count == 0)
            return Result<IReadOnlyList<ViaticosPolicyPrintItemDto>>.Failure("Debe seleccionar al menos 1 póliza para poder imprimir.", "VALIDATION");

        var distinctIds = depositItemIds.Distinct().ToList();
        var items = await _dbContext.TreasuryLayoutDepositItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId
                        && x.TreasuryScope == ViaticosTreasuryScope
                        && !x.IsDeleted
                        && distinctIds.Contains(x.Id)
                        && (x.HasJournalVoucher || x.LinkedJournalVoucherId.HasValue))
            .OrderBy(x => x.Id)
            .Select(x => new ViaticosPolicyPrintItemDto(
                x.Id,
                x.Folio,
                x.LinkedJournalVoucherId,
                x.LinkedBankMovementId,
                x.BeneficiaryName,
                x.Amount,
                x.Currency,
                x.ReferenceNumber,
                x.BatchToken,
                x.Status))
            .ToListAsync(ct);

        if (items.Count == 0)
            return Result<IReadOnlyList<ViaticosPolicyPrintItemDto>>.Failure("Debe seleccionar al menos 1 póliza para poder imprimir.", "VALIDATION");

        return Result<IReadOnlyList<ViaticosPolicyPrintItemDto>>.Success(items);
    }
}
