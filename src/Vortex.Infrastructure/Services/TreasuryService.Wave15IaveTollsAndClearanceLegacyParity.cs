using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<string>> ReconcileIaveTollTagWave15Async(
        int companyId, ReconcileIaveTollWave15Request request, string user = "system", CancellationToken ct = default)
    {
        if (!request.TollTagId.HasValue || request.TollTagId.Value <= 0)
            return Result<string>.Failure("Debe seleccionar un registro a Conciliar", "IAVE_TAG_REQUIRED");

        var tag = await _context.ElectronicTollTags
            .FirstOrDefaultAsync(x => x.Id == request.TollTagId.Value && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (tag == null)
            return Result<string>.Failure("Registro de caseta/tag IAVE no encontrado.", "IAVE_TAG_NOT_FOUND");

        tag.BalanceAmount -= request.ReconciliationAmount;
        tag.Status = "CONCILIADO";
        tag.LastRechargeDateUtc = DateTime.UtcNow;
        tag.Notes = string.IsNullOrWhiteSpace(request.ClarificationNotes)
            ? "Conciliado IAVE"
            : $"[ACLARACION] {request.ClarificationNotes.Trim()}";
        tag.UpdatedAtUtc = DateTime.UtcNow;
        tag.UpdatedBy = user;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"Tag IAVE {tag.TagNumber} conciliado ({request.ReconciliationAmount:0.00}).");
    }

    public async Task<Result<string>> AuthorizeOrCancelExpenseClearanceWave15Async(
        int companyId, AuthorizeExpenseClearanceWave15Request request, string user = "system", CancellationToken ct = default)
    {
        var advance = await _context.TravelExpenseAdvances
            .FirstOrDefaultAsync(x => x.Id == request.TravelExpenseAdvanceId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (advance == null)
            return Result<string>.Failure("Comprobacion de gastos no encontrada.", "EXPENSE_CLEARANCE_NOT_FOUND");

        var action = request.ActionType.Trim().ToUpperInvariant();
        if (action == "CANCEL")
            advance.Status = TravelExpenseStatus.Cancelado;
        else if (action == "DEAUTHORIZE")
            advance.Status = TravelExpenseStatus.Borrador;
        else
            advance.Status = TravelExpenseStatus.Autorizado;

        advance.Notes = $"[{action}] {request.Notes?.Trim()}".Trim();
        advance.UpdatedAtUtc = DateTime.UtcNow;
        advance.UpdatedBy = user;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Se envió correctamente el correo");
    }
}
