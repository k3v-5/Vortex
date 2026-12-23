using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class TripAdvanceService
{
    public async Task<Result<ViaticosBrowserResponseWave04Dto>> GetViaticosBrowserWave04Async(
        int companyId, string? mode = "ALL", string? status = null, string? search = null, CancellationToken ct = default)
    {
        var query = _dbContext.TripAdvanceRequests.AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        var normMode = (mode ?? "ALL").Trim().ToUpperInvariant();
        if (normMode == "PENDING_VOUCHING")
            query = query.Where(a => a.TotalVouchedAmount < a.TotalDisbursedAmount && a.Status != "CANCELADO" && a.Status != "UNIDO");
        else if (normMode == "PENDING_REVIEW")
            query = query.Where(a => a.Status != "REVISADO" && a.Status != "CANCELADO" && a.Status != "UNIDO");

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(a => a.Status.ToUpper() == status.Trim().ToUpper());
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(a =>
                a.AdvanceFolio.ToLower().Contains(term) ||
                a.AssignmentOrderFolio.ToLower().Contains(term) ||
                a.OperatorName.ToLower().Contains(term) ||
                a.UnitEconomicNumber.ToLower().Contains(term));
        }

        var advs = await query.OrderByDescending(a => a.Id).Take(300).ToListAsync(ct);
        var ids = advs.Select(a => a.Id).ToList();
        var vouchers = ids.Count == 0
            ? new List<Domain.Entities.TripExpenseVoucherExpense>()
            : await _dbContext.TripExpenseVouchers.AsNoTracking()
                .Where(e => e.CompanyId == companyId && !e.IsDeleted && ids.Contains(e.TripAdvanceRequestId))
                .ToListAsync(ct);
        var countByAdv = vouchers.GroupBy(e => e.TripAdvanceRequestId).ToDictionary(g => g.Key, g => g.Count());

        var rows = advs.Select(a => new ViaticosRequestRowWave04Dto(
            a.Id, a.AdvanceFolio, a.AssignmentOrderFolio, a.OperatorName, a.UnitEconomicNumber,
            a.RouteName, a.RequestDateUtc, a.TotalRequestedAmount, a.TotalAuthorizedAmount,
            a.TotalDisbursedAmount, a.TotalVouchedAmount, a.TotalDisbursedAmount - a.TotalVouchedAmount,
            a.Status, countByAdv.TryGetValue(a.Id, out var c) ? c : 0)).ToList();

        return Result<ViaticosBrowserResponseWave04Dto>.Success(new ViaticosBrowserResponseWave04Dto(
            normMode, rows.Count, rows.Sum(r => r.TotalDisbursedAmount),
            rows.Sum(r => r.TotalVouchedAmount), rows.Sum(r => r.BalanceDifferenceAmount), rows));
    }

    public async Task<Result<ViaticosActionResultWave04Dto>> ProcessViaticosBulkActionWave04Async(
        int companyId, ViaticosBulkActionWave04Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.AdvanceRequestIds is null || request.AdvanceRequestIds.Count == 0)
            return Result<ViaticosActionResultWave04Dto>.Failure("No hay Registros Seleccionados.");

        var items = await _dbContext.TripAdvanceRequests
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && request.AdvanceRequestIds.Contains(a.Id))
            .ToListAsync(ct);
        if (items.Count == 0)
            return Result<ViaticosActionResultWave04Dto>.Failure("No hay Registros Seleccionados.");

        var action = (request.Action ?? string.Empty).Trim().ToUpperInvariant();
        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;
        string finalStatus = action;

        foreach (var item in items)
        {
            switch (action)
            {
                case "AUTHORIZE":
                    item.Status = "AUTORIZADO";
                    item.FirstAuthorizedBy = actor;
                    item.FirstAuthorizedAtUtc = now;
                    item.TotalAuthorizedAmount = item.TotalRequestedAmount;
                    break;
                case "CANCEL":
                    item.Status = "CANCELADO";
                    item.RejectionReason = request.Notes;
                    break;
                case "MARK_REVIEWED":
                    item.Status = "REVISADO";
                    break;
                case "RESET":
                    item.Status = "PENDIENTE";
                    break;
                case "RELEASE_BALANCES":
                    item.Status = "SALDO_LIBERADO";
                    item.BalanceDifferenceAmount = item.TotalDisbursedAmount - item.TotalVouchedAmount;
                    break;
                default:
                    return Result<ViaticosActionResultWave04Dto>.Failure($"Acción de viáticos no válida: {request.Action}");
            }
            if (!string.IsNullOrWhiteSpace(request.Notes))
                item.Observations = request.Notes.Trim();
            item.UpdatedAtUtc = now;
            item.UpdatedBy = actor;
            finalStatus = item.Status;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<ViaticosActionResultWave04Dto>.Success(
            new ViaticosActionResultWave04Dto(items.Count, finalStatus, $"Acción {action} aplicada a {items.Count} solicitudes."));
    }

    public async Task<Result<ViaticosActionResultWave04Dto>> MergeViaticosRequestsWave04Async(
        int companyId, MergeViaticosRequestsWave04Request request, string user = "system", CancellationToken ct = default)
    {
        var target = await _dbContext.TripAdvanceRequests
            .FirstOrDefaultAsync(a => a.Id == request.TargetAdvanceRequestId && a.CompanyId == companyId && !a.IsDeleted, ct);
        if (target is null)
            return Result<ViaticosActionResultWave04Dto>.Failure("Solicitud de viáticos destino no encontrada.");

        var sourceIds = request.SourceAdvanceRequestIds.Where(id => id != target.Id).Distinct().ToList();
        var sources = await _dbContext.TripAdvanceRequests
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && sourceIds.Contains(a.Id))
            .ToListAsync(ct);
        if (sources.Count == 0)
            return Result<ViaticosActionResultWave04Dto>.Failure("No hay Registros Seleccionados.");

        var sourceExpenses = await _dbContext.TripExpenseVouchers
            .Where(e => e.CompanyId == companyId && !e.IsDeleted && sourceIds.Contains(e.TripAdvanceRequestId))
            .ToListAsync(ct);

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;

        foreach (var exp in sourceExpenses)
        {
            exp.TripAdvanceRequestId = target.Id;
            exp.UpdatedAtUtc = now;
            exp.UpdatedBy = actor;
        }

        foreach (var src in sources)
        {
            target.TotalRequestedAmount += src.TotalRequestedAmount;
            target.TotalAuthorizedAmount += src.TotalAuthorizedAmount;
            target.TotalDisbursedAmount += src.TotalDisbursedAmount;
            target.TotalVouchedAmount += src.TotalVouchedAmount;
            src.Status = "UNIDO";
            src.Observations = $"Unido a solicitud {target.AdvanceFolio}";
            src.UpdatedAtUtc = now;
            src.UpdatedBy = actor;
        }

        target.BalanceDifferenceAmount = target.TotalDisbursedAmount - target.TotalVouchedAmount;
        target.UpdatedAtUtc = now;
        target.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<ViaticosActionResultWave04Dto>.Success(
            new ViaticosActionResultWave04Dto(sources.Count, "UNIDO", $"Se unieron {sources.Count} solicitudes hacia {target.AdvanceFolio}."));
    }
}
