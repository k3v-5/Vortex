using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<string>> ConfirmSparePartQuantityWave09Async(
        int companyId, ConfirmSparePartQuantityWave09Request request, string user = "system", CancellationToken ct = default)
    {
        var req = await _dbContext.WorkOrderPartRequisitions
            .FirstOrDefaultAsync(r => r.Id == request.RequisitionId && r.CompanyId == companyId, ct);
        if (req == null)
            return Result<string>.Failure("Requisicion de refaccion no encontrada.", "REQUISITION_NOT_FOUND");

        if (request.QuantityDispatched > req.QuantityRequested)
            return Result<string>.Failure("La cantidad confirmada excede la cantidad solicitada.", "EXCEEDS_REQUESTED");

        req.QuantityDispatched = request.QuantityDispatched;
        req.TotalCost = decimal.Round(req.QuantityDispatched * req.UnitCost, 2);
        req.Status = req.QuantityDispatched >= req.QuantityRequested ? "Surtida" : "Parcial";
        req.DispatchedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        req.UpdatedAtUtc = DateTime.UtcNow;
        req.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Cantidad confirmada ({req.QuantityDispatched}) para refaccion {req.ProductCode}.");
    }
}
