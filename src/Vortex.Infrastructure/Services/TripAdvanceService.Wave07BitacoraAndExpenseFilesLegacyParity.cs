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

public partial class TripAdvanceService
{
    public async Task<Result<IReadOnlyList<TripAdvanceMovementRowWave07Dto>>> GetTripAdvanceDetailsAndBitacoraWave07Async(
        int companyId, string mode = "BITACORA", int? advanceRequestId = null, string? search = null, CancellationToken ct = default)
    {
        var query = from exp in _dbContext.TripExpenseVouchers.AsNoTracking()
                    join adv in _dbContext.TripAdvanceRequests.AsNoTracking() on exp.TripAdvanceRequestId equals adv.Id
                    where !exp.IsDeleted && !adv.IsDeleted && exp.CompanyId == companyId
                    select new { Exp = exp, Adv = adv };

        if (advanceRequestId.HasValue)
            query = query.Where(x => x.Adv.Id == advanceRequestId.Value);

        var normMode = (mode ?? "BITACORA").Trim().ToUpperInvariant();
        if (normMode == "MONITOREO")
            query = query.Where(x => x.Exp.ReviewStatus != "CANCELADO");

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(x =>
                x.Adv.AdvanceFolio.ToLower().Contains(term) ||
                x.Adv.AssignmentOrderFolio.ToLower().Contains(term) ||
                x.Exp.ExpenseCategory.ToLower().Contains(term));
        }

        var rows = await query.OrderByDescending(x => x.Exp.Id).Take(300)
            .Select(x => new TripAdvanceMovementRowWave07Dto(
                x.Exp.Id, x.Adv.Id, x.Adv.AdvanceFolio, x.Exp.ExpenseCategory,
                x.Exp.InvoiceFolio, x.Exp.TotalAmount, x.Exp.ReviewStatus, x.Exp.AttachmentFileName))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripAdvanceMovementRowWave07Dto>>.Success(rows);
    }

    public async Task<Result<LegacyPickActionResultWave07Dto>> ManageAdvanceMovementFileWave07Async(
        int companyId, ManageAdvanceMovementFileWave07Request request, string user = "system", CancellationToken ct = default)
    {
        var adv = await _dbContext.TripAdvanceRequests
            .FirstOrDefaultAsync(a => a.Id == request.AdvanceRequestId && a.CompanyId == companyId && !a.IsDeleted, ct);
        if (adv is null)
            return Result<LegacyPickActionResultWave07Dto>.Failure("Favor de Verificar los datos");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;
        var act = (request.Action ?? string.Empty).Trim().ToUpperInvariant();

        if (act == "ATTACH_OR_ADD")
        {
            var exp = new TripExpenseVoucherExpense
            {
                CompanyId = companyId,
                TripAdvanceRequestId = adv.Id,
                ExpenseCategory = string.IsNullOrWhiteSpace(request.ExpenseCategory) ? "COMBUSTIBLE_Y_PEAJES" : request.ExpenseCategory.Trim(),
                ExpenseDateUtc = now,
                SubtotalAmount = request.Amount,
                TotalAmount = request.Amount,
                AttachmentFileName = request.FileName?.Trim(),
                Notes = request.Notes,
                ReviewStatus = "PENDIENTE",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.TripExpenseVouchers.Add(exp);
            adv.TotalVouchedAmount += request.Amount;
            adv.BalanceDifferenceAmount = adv.TotalDisbursedAmount - adv.TotalVouchedAmount;
            await _dbSaveWave07Async(ct);
            return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, exp.Id, "Movimiento y archivo anexado correctamente."));
        }

        if (!request.ExpenseId.HasValue)
            return Result<LegacyPickActionResultWave07Dto>.Failure("Debe indicar el detalle de gasto.");

        var target = await _dbContext.TripExpenseVouchers
            .FirstOrDefaultAsync(e => e.Id == request.ExpenseId.Value && e.CompanyId == companyId && !e.IsDeleted, ct);
        if (target is null)
            return Result<LegacyPickActionResultWave07Dto>.Failure("Movimiento de viáticos no encontrado.");

        if (act == "DELETE")
        {
            target.IsDeleted = true;
            target.DeletedAtUtc = now;
            target.DeletedBy = actor;
            adv.TotalVouchedAmount = Math.Max(0m, adv.TotalVouchedAmount - target.TotalAmount);
        }
        else if (act == "REVIEW")
        {
            target.ReviewStatus = "REVISADO";
            target.ReviewedBy = actor;
            target.ReviewedAtUtc = now;
        }
        else if (act == "CANCEL")
        {
            target.ReviewStatus = "CANCELADO";
        }
        else
        {
            return Result<LegacyPickActionResultWave07Dto>.Failure("Acción inválida sobre movimiento de viáticos.");
        }

        adv.BalanceDifferenceAmount = adv.TotalDisbursedAmount - adv.TotalVouchedAmount;
        await _dbSaveWave07Async(ct);
        return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, target.Id, $"Acción {act} ejecutada correctamente."));
    }

    private Task<int> _dbSaveWave07Async(CancellationToken ct) => _dbContext.SaveChangesAsync(ct);
}
