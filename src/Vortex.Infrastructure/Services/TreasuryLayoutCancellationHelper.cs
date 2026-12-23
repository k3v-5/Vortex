using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

internal static class TreasuryLayoutCancellationHelper
{
    internal static async Task<Result<string>> CancelDepositCoreAsync(
        VortexDbContext db,
        int companyId,
        string scope,
        CancelTreasuryLayoutDepositRequest request,
        string user,
        CancellationToken ct)
    {
        if (companyId <= 0 || request.DepositItemId <= 0)
            return Result<string>.Failure("Identificador de depósito inválido.", "VALIDATION");

        var item = await db.TreasuryLayoutDepositItems
            .FirstOrDefaultAsync(x => x.Id == request.DepositItemId && x.CompanyId == companyId && x.TreasuryScope == scope && !x.IsDeleted, ct);
        if (item == null)
            return Result<string>.Failure("Depósito no encontrado.", "NOT_FOUND");
        if (item.Status == "CANCELADO")
            return Result<string>.Failure("El depósito ya se encuentra cancelado.", "CONFLICT");
        if (!string.IsNullOrWhiteSpace(item.ReferenceNumber) || item.Status == "DEPOSITADO")
            return Result<string>.Failure("No se puede cancelar un depósito con referencia bancaria aplicada; cancele la referencia primero.", "CONFLICT");
        if (item.LinkedAgreementId.HasValue)
            return Result<string>.Failure("El depósito está asociado a un convenio y no puede cancelarse.", "CONFLICT");
        if (item.LinkedSettlementId.HasValue)
            return Result<string>.Failure("El depósito está asociado a una liquidación y no puede cancelarse.", "CONFLICT");
        if (item.HasPendingExpenseSettlement)
            return Result<string>.Failure("El anticipo tiene comprobaciones de gastos vinculadas (-1).", "CONFLICT");

        var checkDate = item.DepositDateUtc ?? item.LayoutGeneratedAtUtc;
        if (checkDate.HasValue && await TreasuryLayoutParityHelper.IsAccountingPeriodClosedAsync(db, companyId, checkDate.Value, ct))
            return Result<string>.Failure("El periodo contable del depósito se encuentra cerrado.", "CONFLICT");

        var actor = TreasuryLayoutParityHelper.NormalizeActor(user);
        var now = DateTime.UtcNow;

        if (item.LinkedJournalVoucherId.HasValue)
        {
            var voucher = await db.JournalVouchers
                .FirstOrDefaultAsync(v => v.Id == item.LinkedJournalVoucherId.Value && v.CompanyId == companyId, ct);
            if (voucher != null && voucher.Status != "CANCELADO")
            {
                voucher.Status = "CANCELADO";
                voucher.CancelReason = string.IsNullOrWhiteSpace(request.Reason) ? "Cancelación de depósito de tesorería" : request.Reason.Trim();
                voucher.CancelledAtUtc = now;
                voucher.CancelledBy = actor;
            }
        }

        item.Status = "CANCELADO";
        item.IsDeleted = true;
        item.DeletedAtUtc = now;
        item.DeletedBy = actor;
        if (!string.IsNullOrWhiteSpace(request.Reason))
            item.Notes = request.Reason.Trim();

        await TreasuryLayoutLifecycleHelper.SyncUnderlyingSourceAsync(db, companyId, item, "CANCELADO", null, null, actor, ct);
        await db.SaveChangesAsync(ct);
        return Result<string>.Success("Depósito de tesorería cancelado correctamente.");
    }

    internal static async Task<Result<int>> UndoLayoutByTokenCoreAsync(
        VortexDbContext db,
        int companyId,
        string scope,
        UndoTreasuryLayoutByTokenRequest request,
        string user,
        CancellationToken ct)
    {
        if (companyId <= 0 || string.IsNullOrWhiteSpace(request.BatchToken))
            return Result<int>.Failure("El token de lote es obligatorio.", "VALIDATION");

        var token = request.BatchToken.Trim();
        var items = await db.TreasuryLayoutDepositItems
            .Where(x => x.CompanyId == companyId && x.TreasuryScope == scope && !x.IsDeleted && x.BatchToken == token)
            .ToListAsync(ct);

        if (items.Count == 0)
            return Result<int>.Failure($"No se encontraron movimientos para el token {token}.", "NOT_FOUND");

        if (items.Any(x => !string.IsNullOrWhiteSpace(x.ReferenceNumber) || x.Status == "DEPOSITADO"))
            return Result<int>.Failure("No es posible deshacer el token porque existen depósitos con referencia bancaria aplicada.", "CONFLICT");

        var actor = TreasuryLayoutParityHelper.NormalizeActor(user);
        var now = DateTime.UtcNow;

        foreach (var item in items)
        {
            item.BatchToken = null;
            item.WithdrawalBankAccountId = null;
            item.LayoutTemplateId = null;
            item.LayoutGeneratedAtUtc = null;
            item.LayoutGeneratedBy = null;
            item.Status = item.HasJournalVoucher ? "CON_POLIZA_SIN_REF" : "PENDIENTE";
            item.UpdatedAtUtc = now;
            item.UpdatedBy = actor;

            await TreasuryLayoutLifecycleHelper.SyncUnderlyingSourceAsync(db, companyId, item, "SOLICITADO", null, null, actor, ct, clearToken: true);
        }

        var archives = await db.TreasuryLayoutExecutionArchives
            .Where(a => a.CompanyId == companyId && a.TreasuryScope == scope && !a.IsDeleted && a.BatchToken == token)
            .ToListAsync(ct);
        foreach (var arc in archives)
        {
            arc.Status = "CANCELADO";
            arc.UpdatedAtUtc = now;
            arc.UpdatedBy = actor;
        }

        var batches = await db.TreasuryLayOutBatches
            .Where(b => b.CompanyId == companyId && !b.IsDeleted && b.LayoutFolio == token)
            .ToListAsync(ct);
        foreach (var batch in batches)
        {
            batch.Status = "CANCELADO";
            batch.UpdatedAtUtc = now;
            batch.UpdatedBy = actor;
        }

        await db.SaveChangesAsync(ct);
        return Result<int>.Success(items.Count);
    }
}
