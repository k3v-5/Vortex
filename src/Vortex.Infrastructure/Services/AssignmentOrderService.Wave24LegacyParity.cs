using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AssignmentOrderService
{
    public async Task<Result<int>> CreateQuickAssignmentOrderWave24Async(
        AssignmentOrderCreateUpdateWave24Request request,
        CancellationToken cancellationToken = default)
    {
        var ao = new AssignmentOrder(
            request.CompanyId,
            "OA",
            request.OrderFolio.Trim(),
            string.IsNullOrWhiteSpace(request.ServiceType) ? "SENCILLO" : request.ServiceType.Trim(),
            request.Origin.Trim(),
            request.Destination.Trim());

        _context.AssignmentOrders.Add(ao);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(ao.Id);
    }
}
