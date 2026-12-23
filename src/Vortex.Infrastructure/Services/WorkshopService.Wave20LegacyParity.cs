using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<int>> DispatchWorkshopOperatorPartOrObservationWave20Async(
        WorkshopOperatorPartsWave20Request request,
        CancellationToken cancellationToken = default)
    {
        if (!request.Quantity.HasValue || request.Quantity.Value <= 0m)
        {
            return Result<int>.Failure("La cantidad no debe estar vacia.");
        }

        if (request.Quantity.Value > request.AvailableStock)
        {
            return Result<int>.Failure("La cantidad debe ser menor o igual a la existencia.");
        }

        var order = await _dbContext.WorkOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.CompanyId == request.CompanyId && o.Id == request.WorkOrderId && !o.IsDeleted, cancellationToken);
        if (order is null)
        {
            return Result<int>.Failure($"Orden de trabajo {request.WorkOrderId} no encontrada.");
        }

        var req = new WorkOrderPartRequisition
        {
            CompanyId = request.CompanyId,
            WorkOrderId = request.WorkOrderId,
            ProductPartId = request.ProductPartId,
            ProductCode = $"REF-{request.ProductPartId}",
            PartDescription = string.IsNullOrWhiteSpace(request.ObservationNotes) ? "Refaccion operario" : request.ObservationNotes.Trim(),
            QuantityRequested = request.Quantity.Value,
            QuantityDispatched = request.Quantity.Value,
            UnitCost = 100m,
            TotalCost = request.Quantity.Value * 100m,
            Status = "ASIGNADA",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _dbContext.WorkOrderPartRequisitions.Add(req);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(req.Id);
    }
}
