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

public partial class PurchaseOrderService
{
    public async Task<Result<IReadOnlyList<QuoteExpirationRowWave04Dto>>> GetQuoteExpirationBrowserWave04Async(
        int companyId, string? status = null, DateTime? cutoffDateUtc = null, CancellationToken ct = default)
    {
        var query = _dbContext.PurchaseRequisitions.AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<RequisitionStatus>(status.Trim(), true, out var st))
            query = query.Where(r => r.Status == st);
        if (cutoffDateUtc.HasValue)
            query = query.Where(r => r.RequiredDateUtc <= cutoffDateUtc.Value);

        var list = await query.OrderBy(r => r.RequiredDateUtc).Take(300).ToListAsync(ct);
        var rows = list.Select(r => new QuoteExpirationRowWave04Dto(
            r.Id, r.Folio, r.RequestedByEmployeeName, r.Department,
            r.RequestDateUtc, r.RequiredDateUtc, r.Status.ToString(), r.EstimatedTotal)).ToList();

        return Result<IReadOnlyList<QuoteExpirationRowWave04Dto>>.Success(rows);
    }

    public async Task<Result<QuoteExpirationActionResultWave04Dto>> DecideQuoteExpirationWave04Async(
        int companyId, DecideQuoteExpirationWave04Request request, string user = "system", CancellationToken ct = default)
    {
        var req = await _dbContext.PurchaseRequisitions
            .FirstOrDefaultAsync(r => r.Id == request.RequisitionId && r.CompanyId == companyId && !r.IsDeleted, ct);
        if (req is null)
            return Result<QuoteExpirationActionResultWave04Dto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;
        var action = (request.Action ?? string.Empty).Trim().ToUpperInvariant();

        if (action == "AUTHORIZE")
        {
            req.Status = RequisitionStatus.Aprobada;
            req.AuthorizedByUser = actor;
            req.AuthorizedAtUtc = now;
            req.UpdatedAtUtc = now;
            req.UpdatedBy = actor;
            await _dbContext.SaveChangesAsync(ct);
            return Result<QuoteExpirationActionResultWave04Dto>.Success(
                new QuoteExpirationActionResultWave04Dto(req.Id, req.Folio, req.Status.ToString(), "Autorizado."));
        }
        if (action == "DELETE")
        {
            req.Status = RequisitionStatus.Cancelada;
            req.IsDeleted = true;
            req.DeletedAtUtc = now;
            req.DeletedBy = actor;
            await _dbContext.SaveChangesAsync(ct);
            return Result<QuoteExpirationActionResultWave04Dto>.Success(
                new QuoteExpirationActionResultWave04Dto(req.Id, req.Folio, req.Status.ToString(), "El registro fue eliminado!."));
        }

        return Result<QuoteExpirationActionResultWave04Dto>.Failure("Acción inválida para vencimiento de cotización.");
    }
}
