using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class YardManagementService
{
    public async Task<Result<string>> UpdateYardVinServiceScheduleWave20Async(
        YardVinServiceScheduleWave20Request request,
        CancellationToken cancellationToken = default)
    {
        var exec = await _context.YardServiceExecutions
            .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.Id == request.ExecutionId && !e.IsDeleted, cancellationToken);
        if (exec is null)
        {
            return Result<string>.Failure($"Servicio de patio {request.ExecutionId} no encontrado.");
        }

        exec.TerminalId = request.YardLocationId;
        exec.ExecutionDateUtc = request.NewServiceDateUtc;
        if (request.ReassignedWorkerId.HasValue && request.ReassignedWorkerId.Value > 0)
        {
            exec.PerformedByOperatorName = $"OP-{request.ReassignedWorkerId.Value}";
        }
        exec.UpdatedAtUtc = DateTime.UtcNow;
        exec.UpdatedBy = "system";

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Servicio patio {exec.ServiceCode} reprogramado.");
    }
}
