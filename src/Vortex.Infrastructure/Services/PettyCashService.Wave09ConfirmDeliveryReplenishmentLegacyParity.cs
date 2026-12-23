using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class PettyCashService
{
    public async Task<Result<string>> ConfirmPettyCashDeliveryWave09Async(
        int companyId, ConfirmPettyCashDeliveryWave09Request request, CancellationToken ct = default)
    {
        var tx = await _context.PettyCashTransactions
            .FirstOrDefaultAsync(t => t.Id == request.PettyCashTransactionId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (tx == null)
            return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.", "TX_NOT_FOUND");

        var now = DateTime.UtcNow;
        tx.Status = "ENTREGADO";
        tx.AuthorizedBy = request.ConfirmationUser.Trim();
        tx.AuthorizedAtUtc = now;
        tx.Notes = string.IsNullOrWhiteSpace(request.Notes) ? tx.Notes : request.Notes;
        tx.UpdatedAtUtc = now;
        tx.UpdatedBy = request.ConfirmationUser.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"Entrega de caja chica {tx.TransactionFolio} confirmada por {tx.AuthorizedBy}.");
    }

    public async Task<Result<string>> ConfirmPettyCashReplenishmentWave09Async(
        int companyId, ConfirmPettyCashReplenishmentWave09Request request, CancellationToken ct = default)
    {
        var auth = await _context.PettyCashMovementAuthRecords
            .FirstOrDefaultAsync(r => r.Id == request.MovementAuthRecordId && r.CompanyId == companyId && !r.IsDeleted, ct);
        if (auth == null)
            return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.", "REPLENISH_NOT_FOUND");

        var fund = await _context.PettyCashFunds
            .FirstOrDefaultAsync(f => f.Id == request.PettyCashFundId && f.CompanyId == companyId && !f.IsDeleted, ct);
        if (fund == null)
            return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.", "FUND_NOT_FOUND");

        var now = DateTime.UtcNow;
        auth.Status = "RECIBIDA";
        auth.DecisionBy = request.ConfirmationUser.Trim();
        auth.DecisionAtUtc = now;
        auth.UpdatedAtUtc = now;
        auth.UpdatedBy = request.ConfirmationUser.Trim();

        fund.PendingReplenishmentAmount = Math.Max(0m, fund.PendingReplenishmentAmount - auth.Amount);
        fund.CurrentBalance += auth.Amount;
        fund.UpdatedAtUtc = now;
        fund.UpdatedBy = request.ConfirmationUser.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Confirmacion de Recepcion de Caja Chica Realizada.");
    }
}
