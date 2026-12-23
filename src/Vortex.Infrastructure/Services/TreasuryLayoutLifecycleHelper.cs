using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

internal static class TreasuryLayoutLifecycleHelper
{
    internal static async Task<Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>> SaveReferencesCoreAsync(
        VortexDbContext db,
        int companyId,
        string scope,
        SaveTreasuryDepositReferencesLegacyRequest request,
        string user,
        CancellationToken ct)
    {
        if (companyId <= 0 || request.WithdrawalBankAccountId <= 0 || request.Items.Count == 0)
            return Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>.Failure("Parámetros inválidos para guardar referencias.", "VALIDATION");

        var bankAccount = await db.BankAccounts
            .FirstOrDefaultAsync(b => b.Id == request.WithdrawalBankAccountId && b.CompanyId == companyId && !b.IsDeleted && b.IsActive, ct);
        if (bankAccount == null)
            return Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>.Failure("Cuenta bancaria de retiro no encontrada o inactiva.", "NOT_FOUND");

        var profile = await db.BankAccountTreasuryProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && !p.IsDeleted && p.BankAccountId == bankAccount.Id, ct);
        var skipPolicy = request.SkipPolicy || (profile?.SkipClientDepositPolicy ?? false);

        var actor = TreasuryLayoutParityHelper.NormalizeActor(user);
        var now = DateTime.UtcNow;
        var seenRefsInBatch = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var seenChecksInBatch = new HashSet<int>();
        var updatedDtos = new List<TreasuryLayoutDepositItemDto>(request.Items.Count);

        foreach (var entry in request.Items)
        {
            var item = await db.TreasuryLayoutDepositItems
                .FirstOrDefaultAsync(x => x.Id == entry.DepositItemId
                                          && x.CompanyId == companyId
                                          && x.TreasuryScope == scope
                                          && !x.IsDeleted, ct);
            if (item == null)
                return Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>.Failure($"Depósito {entry.DepositItemId} no encontrado.", "NOT_FOUND");

            if (item.Status == "CANCELADO")
                return Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>.Failure($"El depósito {item.Folio} se encuentra cancelado.", "CONFLICT");

            var normRef = (entry.ReferenceNumber ?? string.Empty).Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(normRef))
                return Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>.Failure($"La referencia bancaria es obligatoria para {item.Folio}.", "VALIDATION");

            if (!seenRefsInBatch.Add(normRef)
                || await TreasuryLayoutParityHelper.IsReferenceDuplicateAsync(db, companyId, bankAccount.Id, normRef, item.Id, ct))
            {
                return Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>.Failure(
                    $"La referencia bancaria {normRef} ya se encuentra registrada en la cuenta {bankAccount.AccountNumber}.", "CONFLICT");
            }

            var methodCode = (entry.PaymentMethodCode ?? "TRANSFERENCIA").Trim().ToUpperInvariant();
            var isCheck = methodCode is "02" or "CHEQUE";
            if (isCheck)
            {
                if (!entry.CheckNumber.HasValue || entry.CheckNumber.Value <= 0)
                    return Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>.Failure($"El número de cheque es obligatorio para {item.Folio}.", "VALIDATION");

                var checkNum = entry.CheckNumber.Value;
                var duplicateCheck = !seenChecksInBatch.Add(checkNum)
                    || await db.TreasuryLayoutDepositItems.AnyAsync(
                        x => x.CompanyId == companyId
                             && !x.IsDeleted
                             && x.Id != item.Id
                             && x.Status != "CANCELADO"
                             && x.WithdrawalBankAccountId == bankAccount.Id
                             && x.CheckNumber == checkNum, ct);
                if (duplicateCheck)
                    return Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>.Failure(
                        $"El cheque {checkNum} ya fue utilizado en la cuenta {bankAccount.AccountNumber}.", "CONFLICT");
            }

            var depDate = entry.DepositDateUtc ?? now;
            var movDate = entry.MovementDateUtc ?? depDate;
            if (!skipPolicy && await TreasuryLayoutParityHelper.IsAccountingPeriodClosedAsync(db, companyId, depDate, ct))
                return Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>.Failure("El periodo contable para la fecha del depósito se encuentra cerrado.", "CONFLICT");

            var movement = new BankMovement
            {
                CompanyId = companyId,
                BankAccountId = bankAccount.Id,
                MovementFolio = $"BM-{item.Folio}-{normRef}",
                MovementType = "EGRESO",
                Category = scope == "CAJA_CHICA" ? "REEMBOLSO_CAJA_CHICA" : "ANTICIPOS_GASTOS",
                Amount = item.Amount,
                Currency = item.Currency,
                ExchangeRate = item.ExchangeRate,
                MovementDateUtc = movDate,
                Status = "REGISTRADO",
                Concept = $"{item.DepositKind} {item.Folio} - {item.BeneficiaryName}",
                ReferenceNumber = normRef,
                BeneficiaryOrClientName = item.BeneficiaryName,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            db.BankMovements.Add(movement);
            await db.SaveChangesAsync(ct);

            item.WithdrawalBankAccountId = bankAccount.Id;
            item.PaymentMethodCode = methodCode;
            item.CheckNumber = isCheck ? entry.CheckNumber : null;
            item.CheckFormatCode = entry.CheckFormatCode?.Trim();
            item.ReferenceNumber = normRef;
            item.DepositDateUtc = depDate;
            item.MovementDateUtc = movDate;
            item.LinkedBankMovementId = movement.Id;
            item.ReferenceSavedAtUtc = now;
            item.ReferenceSavedBy = actor;
            item.Status = "DEPOSITADO";
            item.UpdatedAtUtc = now;
            item.UpdatedBy = actor;

            if (!skipPolicy && !item.HasJournalVoucher)
            {
                var voucherId = await TreasuryLayoutParityHelper.CreateBalancedPolicyVoucherAsync(
                    db, companyId, item, bankAccount, depDate,
                    $"Póliza depósito {item.DepositKind} {item.Folio} Ref {normRef}", actor, ct);
                item.LinkedJournalVoucherId = voucherId;
                item.HasJournalVoucher = true;
            }

            await SyncUnderlyingSourceAsync(db, companyId, item, "DEPOSITADO", normRef, depDate, actor, ct);
            await db.SaveChangesAsync(ct);
            updatedDtos.Add(TreasuryLayoutParityHelper.MapDepositItemDto(item));
        }

        return Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>.Success(updatedDtos);
    }

    internal static async Task<Result<TreasuryLayoutDepositItemDto>> GeneratePolicyWithoutReferenceCoreAsync(
        VortexDbContext db,
        int companyId,
        string scope,
        GenerateTreasuryPolicyWithoutReferenceRequest request,
        string user,
        CancellationToken ct)
    {
        if (companyId <= 0 || request.DepositItemId <= 0 || request.WithdrawalBankAccountId <= 0)
            return Result<TreasuryLayoutDepositItemDto>.Failure("Parámetros inválidos para generar póliza.", "VALIDATION");

        var item = await db.TreasuryLayoutDepositItems
            .FirstOrDefaultAsync(x => x.Id == request.DepositItemId && x.CompanyId == companyId && x.TreasuryScope == scope && !x.IsDeleted, ct);
        if (item == null)
            return Result<TreasuryLayoutDepositItemDto>.Failure("Depósito no encontrado.", "NOT_FOUND");
        if (item.Status == "CANCELADO")
            return Result<TreasuryLayoutDepositItemDto>.Failure("No se puede generar póliza para un depósito cancelado.", "CONFLICT");
        if (item.HasJournalVoucher && item.LinkedJournalVoucherId.HasValue)
            return Result<TreasuryLayoutDepositItemDto>.Failure("El depósito ya cuenta con una póliza contable generada.", "CONFLICT");

        var bankAccount = await db.BankAccounts
            .FirstOrDefaultAsync(b => b.Id == request.WithdrawalBankAccountId && b.CompanyId == companyId && !b.IsDeleted, ct);
        if (bankAccount == null)
            return Result<TreasuryLayoutDepositItemDto>.Failure("Cuenta bancaria no encontrada.", "NOT_FOUND");

        var depDate = request.DepositDateUtc ?? DateTime.UtcNow;
        if (await TreasuryLayoutParityHelper.IsAccountingPeriodClosedAsync(db, companyId, depDate, ct))
            return Result<TreasuryLayoutDepositItemDto>.Failure("El periodo contable se encuentra cerrado.", "CONFLICT");

        var actor = TreasuryLayoutParityHelper.NormalizeActor(user);
        var voucherId = await TreasuryLayoutParityHelper.CreateBalancedPolicyVoucherAsync(
            db, companyId, item, bankAccount, depDate,
            $"Póliza sin referencia {item.DepositKind} {item.Folio}", actor, ct);

        item.WithdrawalBankAccountId = bankAccount.Id;
        item.DepositDateUtc = depDate;
        item.LinkedJournalVoucherId = voucherId;
        item.HasJournalVoucher = true;
        if (string.IsNullOrWhiteSpace(item.ReferenceNumber))
            item.Status = "CON_POLIZA_SIN_REF";
        item.UpdatedAtUtc = DateTime.UtcNow;
        item.UpdatedBy = actor;

        await db.SaveChangesAsync(ct);
        return Result<TreasuryLayoutDepositItemDto>.Success(TreasuryLayoutParityHelper.MapDepositItemDto(item));
    }

    internal static async Task<Result<TreasuryLayoutDepositItemDto>> CancelReferenceCoreAsync(
        VortexDbContext db,
        int companyId,
        string scope,
        CancelTreasuryDepositReferenceRequest request,
        string user,
        CancellationToken ct)
    {
        if (companyId <= 0 || request.DepositItemId <= 0)
            return Result<TreasuryLayoutDepositItemDto>.Failure("Identificador de depósito inválido.", "VALIDATION");

        var item = await db.TreasuryLayoutDepositItems
            .FirstOrDefaultAsync(x => x.Id == request.DepositItemId && x.CompanyId == companyId && x.TreasuryScope == scope && !x.IsDeleted, ct);
        if (item == null)
            return Result<TreasuryLayoutDepositItemDto>.Failure("Depósito no encontrado.", "NOT_FOUND");

        if (string.IsNullOrWhiteSpace(item.ReferenceNumber))
            return Result<TreasuryLayoutDepositItemDto>.Failure("El depósito no cuenta con referencia bancaria activa.", "CONFLICT");

        var actor = TreasuryLayoutParityHelper.NormalizeActor(user);
        var now = DateTime.UtcNow;

        if (item.LinkedBankMovementId.HasValue)
        {
            var movement = await db.BankMovements
                .FirstOrDefaultAsync(m => m.Id == item.LinkedBankMovementId.Value && m.CompanyId == companyId && !m.IsDeleted, ct);
            if (movement != null)
            {
                movement.Status = "CANCELADO";
                movement.IsDeleted = true;
                movement.DeletedAtUtc = now;
                movement.DeletedBy = actor;
            }
        }

        item.ReferenceNumber = null;
        item.CheckNumber = null;
        item.LinkedBankMovementId = null;
        item.ReferenceSavedAtUtc = null;
        item.ReferenceSavedBy = null;
        item.Status = !string.IsNullOrWhiteSpace(item.BatchToken)
            ? "LAYOUT_GENERADO"
            : (item.HasJournalVoucher ? "CON_POLIZA_SIN_REF" : "PENDIENTE");
        item.Notes = string.IsNullOrWhiteSpace(request.Reason) ? item.Notes : $"Ref cancelada: {request.Reason.Trim()}";
        item.UpdatedAtUtc = now;
        item.UpdatedBy = actor;

        await SyncUnderlyingSourceAsync(db, companyId, item, !string.IsNullOrWhiteSpace(item.BatchToken) ? "LAYOUT_GENERADO" : "SOLICITADO", null, null, actor, ct);
        await db.SaveChangesAsync(ct);
        return Result<TreasuryLayoutDepositItemDto>.Success(TreasuryLayoutParityHelper.MapDepositItemDto(item));
    }

    internal static async Task<Result<string>> CancelDepositCoreAsync(
        VortexDbContext db,
        int companyId,
        string scope,
        CancelTreasuryLayoutDepositRequest request,
        string user,
        CancellationToken ct) =>
        await TreasuryLayoutCancellationHelper.CancelDepositCoreAsync(db, companyId, scope, request, user, ct);

    internal static async Task<Result<int>> UndoLayoutByTokenCoreAsync(
        VortexDbContext db,
        int companyId,
        string scope,
        UndoTreasuryLayoutByTokenRequest request,
        string user,
        CancellationToken ct) =>
        await TreasuryLayoutCancellationHelper.UndoLayoutByTokenCoreAsync(db, companyId, scope, request, user, ct);

    internal static async Task SyncUnderlyingSourceAsync(
        VortexDbContext db,
        int companyId,
        TreasuryLayoutDepositItem item,
        string sourceStatus,
        string? reference,
        DateTime? dispersalDateUtc,
        string actor,
        CancellationToken ct,
        bool clearToken = false)
    {
        if (item.SourceEntityType != "PETTY_CASH_DISBURSEMENT" || item.SourceEntityId <= 0)
            return;

        var disb = await db.PettyCashTreasuryDisbursements
            .FirstOrDefaultAsync(p => p.Id == item.SourceEntityId && p.CompanyId == companyId && !p.IsDeleted, ct);
        if (disb == null)
            return;

        disb.Status = sourceStatus;
        disb.ReferenceNumber = reference;
        disb.DispersalDateUtc = dispersalDateUtc;
        if (dispersalDateUtc.HasValue)
            disb.DispersedBy = actor;
        if (clearToken)
        {
            disb.BankLayoutToken = null;
            disb.LayoutGeneratedAtUtc = null;
        }
        disb.UpdatedAtUtc = DateTime.UtcNow;
        disb.UpdatedBy = actor;
    }
}
