using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class YardManagementService
{
    public async Task<Result<int>> SaveYardConfigOrGateAccessWave23Async(
        YardConfigGateEntryExitWave23Request request,
        CancellationToken cancellationToken = default)
    {
        var gate = new YardGateAccess
        {
            CompanyId = request.CompanyId,
            YardLocationId = request.YardLocationId,
            AccessFolio = $"Y23-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}",
            AccessType = request.MovementKind.Trim(),
            UnitEconomicNumber = request.UnitEconomicNumber.Trim(),
            DriverFullName = "OPERADOR PATIO",
            AccessDateUtc = DateTime.UtcNow,
            GateGuardUser = "system",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _context.YardGateAccesses.Add(gate);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(gate.Id);
    }
}
