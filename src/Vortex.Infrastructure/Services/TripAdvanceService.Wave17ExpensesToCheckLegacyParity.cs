using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TripAdvanceService
{
    public async Task<Result<string>> ManageExpenseToCheckOperationWave17Async(
        int companyId, ExpenseToCheckManageWave17Request request, string user = "system", CancellationToken ct = default)
    {
        var advance = await _dbContext.TravelExpenseAdvances
            .FirstOrDefaultAsync(x => x.Id == request.TravelExpenseAdvanceId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (advance == null)
            return Result<string>.Failure("Anticipo de gastos por comprobar no encontrado.", "EXPENSE_ADVANCE_NOT_FOUND");

        var action = request.ActionType.Trim().ToUpperInvariant();
        if (action == "DELETE")
        {
            advance.IsDeleted = true;
            advance.Status = TravelExpenseStatus.Cancelado;
        }
        else if (action == "DEAUTHORIZE")
        {
            advance.Status = TravelExpenseStatus.Borrador;
        }
        else
        {
            advance.Status = TravelExpenseStatus.EnComprobacion;
        }

        advance.Notes = $"{advance.Notes} [{action}] {request.Notes?.Trim()}".Trim();
        advance.UpdatedAtUtc = DateTime.UtcNow;
        advance.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Gasto por comprobar {advance.Folio} actualizado ({action}).");
    }
}
