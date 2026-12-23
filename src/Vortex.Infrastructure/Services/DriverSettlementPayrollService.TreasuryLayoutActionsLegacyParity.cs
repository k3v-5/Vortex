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

public partial class DriverSettlementPayrollService
{
    public async Task<Result<GenerateSettlementLayoutBatchResultDto>> GenerateSettlementLayoutBatchLegacyAsync(
        GenerateSettlementLayoutBatchRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0 || request.WithdrawalBankAccountId <= 0)
            return Result<GenerateSettlementLayoutBatchResultDto>.Failure("Empresa y cuenta de retiro requeridas.", "VALIDATION");
        if (!SettlementTreasuryLayoutHelper.IsValidScope(request.Scope))
            return Result<GenerateSettlementLayoutBatchResultDto>.Failure("Alcance de liquidación inválido.", "VALIDATION");
        if (request.DepositItemIds == null || request.DepositItemIds.Count == 0)
            return Result<GenerateSettlementLayoutBatchResultDto>.Failure("No se Generó ningún deposito.", "VALIDATION");

        var bankAccount = await _context.BankAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == request.WithdrawalBankAccountId && b.CompanyId == request.CompanyId && !b.IsDeleted && b.IsActive, cancellationToken);
        if (bankAccount == null)
            return Result<GenerateSettlementLayoutBatchResultDto>.Failure("Cuenta bancaria propia no encontrada o inactiva.", "NOT_FOUND");

        var items = await _context.TreasuryLayoutDepositItems
            .Where(x => x.CompanyId == request.CompanyId && x.TreasuryScope == request.Scope && !x.IsDeleted && request.DepositItemIds.Contains(x.Id))
            .ToListAsync(cancellationToken);

        if (items.Count == 0)
            return Result<GenerateSettlementLayoutBatchResultDto>.Failure("No se Generó ningún deposito.", "NOT_FOUND");
        if (items.Any(x => !x.BankReadyFlag || !x.AccountingReadyFlag))
            return Result<GenerateSettlementLayoutBatchResultDto>.Failure("Existen liquidaciones sin cuenta bancaria o cuenta contable válida.", "CONFLICT");

        var actor = TreasuryLayoutParityHelper.NormalizeActor(request.User);
        var execDate = request.ExecutionDateUtc ?? DateTime.UtcNow;
        var batchToken = TreasuryLayoutParityHelper.GenerateLegacyBatchToken(actor, execDate);
        var requiresEvidence = await SettlementTreasuryLayoutHelper.ResolveRequiresEvidenceAsync(_context, request.CompanyId, cancellationToken);

        var templates = await _context.TreasuryLayoutTemplates
            .AsNoTracking()
            .Where(t => t.CompanyId == request.CompanyId && !t.IsDeleted && t.IsActive)
            .ToListAsync(cancellationToken);

        var sameTemplate = templates.FirstOrDefault(t => t.IsSameBank && string.Equals(t.BankName, bankAccount.BankName, StringComparison.OrdinalIgnoreCase))
            ?? templates.FirstOrDefault(t => t.IsSameBank);
        var interTemplate = templates.FirstOrDefault(t => !t.IsSameBank && string.Equals(t.BankName, bankAccount.BankName, StringComparison.OrdinalIgnoreCase))
            ?? templates.FirstOrDefault(t => !t.IsSameBank);

        foreach (var item in items)
        {
            item.BatchToken = batchToken;
            item.WithdrawalBankAccountId = bankAccount.Id;
            item.LayoutGeneratedAtUtc = execDate;
            item.LayoutGeneratedBy = actor;
            item.Status = "LAYOUT_GENERADO";
            item.UpdatedAtUtc = execDate;
            item.UpdatedBy = actor;
        }
        await _context.SaveChangesAsync(cancellationToken);

        TreasuryLayoutExecutionArchiveDto? sameArchiveDto = null;
        TreasuryLayoutExecutionArchiveDto? interArchiveDto = null;

        if (request.Scope == SettlementTreasuryScopes.Socios)
        {
            var arch = await SettlementTreasuryLayoutHelper.CreateAndStoreArchiveAsync(
                _context, request.CompanyId, request.Scope, sameTemplate, bankAccount, items, true, execDate, batchToken, actor, cancellationToken);
            sameArchiveDto = TreasuryLayoutParityHelper.MapArchiveDto(arch);
        }
        else
        {
            var sameItems = items.Where(i => string.Equals(i.DestinationBankName, bankAccount.BankName, StringComparison.OrdinalIgnoreCase)).ToList();
            var interItems = items.Where(i => !string.Equals(i.DestinationBankName, bankAccount.BankName, StringComparison.OrdinalIgnoreCase)).ToList();
            if (sameItems.Count > 0)
            {
                var a = await SettlementTreasuryLayoutHelper.CreateAndStoreArchiveAsync(
                    _context, request.CompanyId, request.Scope, sameTemplate, bankAccount, sameItems, true, execDate, batchToken, actor, cancellationToken);
                sameArchiveDto = TreasuryLayoutParityHelper.MapArchiveDto(a);
            }
            if (interItems.Count > 0)
            {
                var a = await SettlementTreasuryLayoutHelper.CreateAndStoreArchiveAsync(
                    _context, request.CompanyId, request.Scope, interTemplate, bankAccount, interItems, false, execDate, batchToken, actor, cancellationToken);
                interArchiveDto = TreasuryLayoutParityHelper.MapArchiveDto(a);
            }
        }

        string? warning = sameTemplate == null && interTemplate == null
            ? $"No se pudo generar el LAYOUT configurado previamente para la cuenta: {bankAccount.AccountNumber}."
            : null;

        return Result<GenerateSettlementLayoutBatchResultDto>.Success(new GenerateSettlementLayoutBatchResultDto(
            batchToken, request.Scope, items.Count, items.Sum(i => i.Amount), requiresEvidence, sameArchiveDto, interArchiveDto, warning));
    }

    public async Task<Result<SettlementPolicyPeriodResultDto>> SaveSettlementDepositReferenceLegacyAsync(
        SaveSettlementDepositReferenceRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0 || request.DepositItemId <= 0 || request.WithdrawalBankAccountId <= 0)
            return Result<SettlementPolicyPeriodResultDto>.Failure("Parámetros inválidos para guardar referencia.", "VALIDATION");
        if (string.IsNullOrWhiteSpace(request.ReferenceNumber))
            return Result<SettlementPolicyPeriodResultDto>.Failure("La referencia bancaria es obligatoria.", "VALIDATION");

        var item = await _context.TreasuryLayoutDepositItems
            .FirstOrDefaultAsync(x => x.Id == request.DepositItemId && x.CompanyId == request.CompanyId && x.TreasuryScope == request.Scope && !x.IsDeleted, cancellationToken);
        var ext = await _context.SettlementTreasuryDepositExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.TreasuryLayoutDepositItemId == request.DepositItemId && !e.IsDeleted, cancellationToken);
        if (item == null || ext == null)
            return Result<SettlementPolicyPeriodResultDto>.Failure("Depósito de liquidación no encontrado.", "NOT_FOUND");
        if (item.Status == "CANCELADO")
            return Result<SettlementPolicyPeriodResultDto>.Failure("El depósito se encuentra cancelado.", "CONFLICT");

        var requiresEvidence = await SettlementTreasuryLayoutHelper.ResolveRequiresEvidenceAsync(_context, request.CompanyId, cancellationToken);
        if (requiresEvidence && string.IsNullOrWhiteSpace(request.EvidenceContentBase64))
            return Result<SettlementPolicyPeriodResultDto>.Failure("Para actualizar la referencia es requerida la evidencia.", "EVIDENCE_REQUIRED");

        var bankAccount = await _context.BankAccounts
            .FirstOrDefaultAsync(b => b.Id == request.WithdrawalBankAccountId && b.CompanyId == request.CompanyId && !b.IsDeleted && b.IsActive, cancellationToken);
        if (bankAccount == null)
            return Result<SettlementPolicyPeriodResultDto>.Failure("Cuenta bancaria no encontrada o inactiva.", "NOT_FOUND");

        var normRef = request.ReferenceNumber.Trim().ToUpperInvariant();
        if (await TreasuryLayoutParityHelper.IsReferenceDuplicateAsync(_context, request.CompanyId, bankAccount.Id, normRef, item.Id, cancellationToken))
            return Result<SettlementPolicyPeriodResultDto>.Failure($"La referencia bancaria {normRef} ya está registrada en la cuenta.", "CONFLICT");

        var depDate = request.DepositDateUtc ?? DateTime.UtcNow;
        var (periodCode, periodMsg) = await SettlementTreasuryLayoutHelper.EvaluateSettlementPeriodAsync(
            _context, request.CompanyId, depDate, item.DepositDateUtc, cancellationToken);
        if (periodCode < 0)
        {
            return Result<SettlementPolicyPeriodResultDto>.Success(
                new SettlementPolicyPeriodResultDto(periodCode, false, periodMsg!, SettlementTreasuryLayoutHelper.MapDto(item, ext)));
        }

        var methodCode = string.IsNullOrWhiteSpace(request.PaymentMethodCode) ? "03" : request.PaymentMethodCode.Trim().ToUpperInvariant();
        var isCheck = methodCode is "02" or "CHEQUE";
        if (isCheck && (!request.CheckNumber.HasValue || request.CheckNumber.Value <= 0))
            return Result<SettlementPolicyPeriodResultDto>.Failure("El consecutivo de cheque debe ser mayor a cero para pagos con cheque.", "VALIDATION");

        if (!string.IsNullOrWhiteSpace(request.EvidenceContentBase64))
        {
            var (_, normFile, evExt, sha, evErr) = SettlementTreasuryLayoutHelper.ValidateEvidencePayload(request.EvidenceFileName, request.EvidenceContentBase64);
            if (evErr != null)
                return Result<SettlementPolicyPeriodResultDto>.Failure(evErr, "VALIDATION");
            ext.EvidenceFileName = normFile;
            ext.EvidenceFileExtension = evExt;
            ext.EvidenceContentBase64 = request.EvidenceContentBase64.Trim();
            ext.EvidenceSha256 = sha;
        }

        var actor = TreasuryLayoutParityHelper.NormalizeActor(request.User);
        var now = DateTime.UtcNow;
        if (!item.LinkedBankMovementId.HasValue)
        {
            var mov = new BankMovement
            {
                CompanyId = request.CompanyId,
                BankAccountId = bankAccount.Id,
                MovementFolio = $"LIQ-{item.Folio}-{normRef}",
                MovementType = "EGRESO",
                Category = request.Scope,
                Amount = item.Amount,
                Currency = item.Currency,
                ExchangeRate = 1.0m,
                MovementDateUtc = depDate,
                Status = "REGISTRADO",
                Concept = $"Depósito liquidación {item.Folio} - {item.BeneficiaryName}",
                ReferenceNumber = normRef,
                BeneficiaryOrClientName = item.BeneficiaryName,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.BankMovements.Add(mov);
            await _context.SaveChangesAsync(cancellationToken);
            item.LinkedBankMovementId = mov.Id;
        }
        else
        {
            var mov = await _context.BankMovements.FirstOrDefaultAsync(m => m.Id == item.LinkedBankMovementId.Value && m.CompanyId == request.CompanyId, cancellationToken);
            if (mov != null)
            {
                mov.ReferenceNumber = normRef;
                mov.MovementDateUtc = depDate;
                mov.UpdatedAtUtc = now;
                mov.UpdatedBy = actor;
            }
        }

        item.WithdrawalBankAccountId = bankAccount.Id;
        item.PaymentMethodCode = methodCode;
        item.CheckNumber = isCheck ? request.CheckNumber : null;
        item.ReferenceNumber = normRef;
        item.DepositDateUtc = depDate;
        item.MovementDateUtc = depDate;
        item.ReferenceSavedAtUtc = now;
        item.ReferenceSavedBy = actor;
        item.Status = "DEPOSITADO";
        item.UpdatedAtUtc = now;
        item.UpdatedBy = actor;

        if (!item.HasJournalVoucher)
        {
            item.LinkedJournalVoucherId = await TreasuryLayoutParityHelper.CreateBalancedPolicyVoucherAsync(
                _context, request.CompanyId, item, bankAccount, depDate, $"Póliza liquidación {item.Folio} Ref {normRef}", actor, cancellationToken);
            item.HasJournalVoucher = true;
        }

        ext.UpdatedAtUtc = now;
        ext.UpdatedBy = actor;
        await _context.SaveChangesAsync(cancellationToken);

        return Result<SettlementPolicyPeriodResultDto>.Success(new SettlementPolicyPeriodResultDto(
            item.Id, true, "Referencia Bancaria Guardada.", SettlementTreasuryLayoutHelper.MapDto(item, ext)));
    }

    public async Task<Result<SaveSettlementMassiveReferencesResultDto>> SaveSettlementMassiveReferencesLegacyAsync(
        SaveSettlementMassiveReferencesRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0 || request.DepositItemIds == null || request.DepositItemIds.Count == 0)
            return Result<SaveSettlementMassiveReferencesResultDto>.Failure("No se seleccionó ninguna liquidación.", "VALIDATION");

        var succeeded = 0;
        var failed = new List<int>();
        foreach (var id in request.DepositItemIds.Distinct())
        {
            var res = await SaveSettlementDepositReferenceLegacyAsync(new SaveSettlementDepositReferenceRequest(
                request.CompanyId, request.Scope, request.WithdrawalBankAccountId, id, request.ReferenceNumber,
                "03", null, request.DepositDateUtc, null, null, request.User), cancellationToken);
            if (res.IsSuccess && res.Value.Succeeded)
                succeeded++;
            else
                failed.Add(id);
        }

        var msg = succeeded == request.DepositItemIds.Distinct().Count()
            ? "Referencia(s) Bancaria Guardada(s) Correctamente."
            : $"Se agregó correctamente la referencia a {succeeded} liquidaciones.";

        return Result<SaveSettlementMassiveReferencesResultDto>.Success(
            new SaveSettlementMassiveReferencesResultDto(request.DepositItemIds.Distinct().Count(), succeeded, failed, msg));
    }

    public async Task<Result<SettlementTreasuryDepositItemDto>> GenerateSettlementPolicyWithoutReferenceLegacyAsync(
        GenerateSettlementPolicyWithoutRefRequest request,
        CancellationToken cancellationToken = default)
    {
        var inner = await TreasuryLayoutLifecycleHelper.GeneratePolicyWithoutReferenceCoreAsync(
            _context, request.CompanyId, request.Scope,
            new GenerateTreasuryPolicyWithoutReferenceRequest(request.CompanyId, request.DepositItemId, request.WithdrawalBankAccountId, request.DepositDateUtc, request.User),
            TreasuryLayoutParityHelper.NormalizeActor(request.User), cancellationToken);

        if (!inner.IsSuccess)
            return Result<SettlementTreasuryDepositItemDto>.Failure(inner.Error ?? "Error al generar póliza.", inner.ErrorCode);

        var item = await _context.TreasuryLayoutDepositItems.AsNoTracking().FirstAsync(x => x.Id == request.DepositItemId, cancellationToken);
        var ext = await _context.SettlementTreasuryDepositExtensions.AsNoTracking().FirstOrDefaultAsync(e => e.TreasuryLayoutDepositItemId == request.DepositItemId && !e.IsDeleted, cancellationToken);
        return Result<SettlementTreasuryDepositItemDto>.Success(SettlementTreasuryLayoutHelper.MapDto(item, ext));
    }

    public async Task<Result<string>> RemoveSettlementDepositEvidenceLegacyAsync(
        int companyId, string scope, int depositItemId, string user, CancellationToken cancellationToken = default)
    {
        var ext = await _context.SettlementTreasuryDepositExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.SettlementScope == scope && e.TreasuryLayoutDepositItemId == depositItemId && !e.IsDeleted, cancellationToken);
        if (ext == null)
            return Result<string>.Failure("Depósito no encontrado.", "NOT_FOUND");
        if (string.IsNullOrWhiteSpace(ext.EvidenceSha256))
            return Result<string>.Failure("El depósito no tiene evidencia adjunta.", "VALIDATION");

        ext.EvidenceFileName = null;
        ext.EvidenceFileExtension = null;
        ext.EvidenceContentBase64 = null;
        ext.EvidenceSha256 = null;
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = TreasuryLayoutParityHelper.NormalizeActor(user);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Evidencia eliminada.");
    }

    public async Task<Result<SettlementTreasuryDepositItemDto>> CancelSettlementReferenceLegacyAsync(
        CancelSettlementReferenceOrDepositRequest request, CancellationToken cancellationToken = default)
    {
        var item = await _context.TreasuryLayoutDepositItems.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.DepositItemId && x.CompanyId == request.CompanyId && x.TreasuryScope == request.Scope && !x.IsDeleted, cancellationToken);
        if (item == null)
            return Result<SettlementTreasuryDepositItemDto>.Failure("Depósito no encontrado.", "NOT_FOUND");
        if (item.DepositDateUtc.HasValue && await TreasuryLayoutParityHelper.IsAccountingPeriodClosedAsync(_context, request.CompanyId, item.DepositDateUtc.Value, cancellationToken))
            return Result<SettlementTreasuryDepositItemDto>.Failure("No se puede cancelar la referencia porque el periodo contable está cerrado.", "CONFLICT");

        var inner = await TreasuryLayoutLifecycleHelper.CancelReferenceCoreAsync(
            _context, request.CompanyId, request.Scope,
            new CancelTreasuryDepositReferenceRequest(request.CompanyId, request.DepositItemId, request.Reason, request.User),
            TreasuryLayoutParityHelper.NormalizeActor(request.User), cancellationToken);
        if (!inner.IsSuccess)
            return Result<SettlementTreasuryDepositItemDto>.Failure(inner.Error ?? "Error al cancelar referencia.", inner.ErrorCode);

        var updated = await _context.TreasuryLayoutDepositItems.AsNoTracking().FirstAsync(x => x.Id == request.DepositItemId, cancellationToken);
        var ext = await _context.SettlementTreasuryDepositExtensions.AsNoTracking().FirstOrDefaultAsync(e => e.TreasuryLayoutDepositItemId == request.DepositItemId && !e.IsDeleted, cancellationToken);
        return Result<SettlementTreasuryDepositItemDto>.Success(SettlementTreasuryLayoutHelper.MapDto(updated, ext));
    }

    public async Task<Result<string>> CancelSettlementDepositLegacyAsync(
        CancelSettlementReferenceOrDepositRequest request, CancellationToken cancellationToken = default)
    {
        var item = await _context.TreasuryLayoutDepositItems
            .FirstOrDefaultAsync(x => x.Id == request.DepositItemId && x.CompanyId == request.CompanyId && x.TreasuryScope == request.Scope && !x.IsDeleted, cancellationToken);
        if (item == null)
            return Result<string>.Failure("Depósito no encontrado.", "NOT_FOUND");
        if (!string.IsNullOrWhiteSpace(item.ReferenceNumber) || item.Status == "DEPOSITADO")
            return Result<string>.Failure("No se puede deshacer un depósito que ya tiene referencia bancaria aplicada.", "CONFLICT");

        var checkDate = item.DepositDateUtc ?? item.LayoutGeneratedAtUtc;
        if (checkDate.HasValue && await TreasuryLayoutParityHelper.IsAccountingPeriodClosedAsync(_context, request.CompanyId, checkDate.Value, cancellationToken))
            return Result<string>.Failure("Los depósitos no se pueden cancelar debido a que la póliza está en periodo cerrado.", "CONFLICT");

        var actor = TreasuryLayoutParityHelper.NormalizeActor(request.User);
        var now = DateTime.UtcNow;
        item.Status = "CANCELADO";
        item.IsDeleted = true;
        item.DeletedAtUtc = now;
        item.DeletedBy = actor;
        if (!string.IsNullOrWhiteSpace(request.Reason))
            item.Notes = request.Reason.Trim();

        var ext = await _context.SettlementTreasuryDepositExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.TreasuryLayoutDepositItemId == item.Id && !e.IsDeleted, cancellationToken);
        if (ext != null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Se deshicieron los depósitos seleccionados.");
    }

    public async Task<Result<int>> UndoSettlementLayoutTokenLegacyAsync(
        UndoSettlementLayoutTokenRequest request, CancellationToken cancellationToken = default)
    {
        var res = await TreasuryLayoutCancellationHelper.UndoLayoutByTokenCoreAsync(
            _context, request.CompanyId, request.Scope,
            new UndoTreasuryLayoutByTokenRequest(request.CompanyId, request.BatchToken, request.User),
            TreasuryLayoutParityHelper.NormalizeActor(request.User), cancellationToken);
        return res;
    }
}
