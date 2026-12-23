using System;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class YardManagementService
{
    public Task<Result<int>> RegisterYardGateEntryWave16Async(
        int companyId, YardGateEntryWave16Request request, string user = "system", CancellationToken ct = default)
        => RegisterYardGateEntryCoreWave16Async(_context, companyId, request, user, ct);

    internal static async Task<Result<int>> RegisterYardGateEntryCoreWave16Async(
        VortexDbContext db, int companyId, YardGateEntryWave16Request request, string user, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.UnitEconomicNumber))
            return Result<int>.Failure("Tracto es requerido.", "TRACTOR_REQUIRED");
        if (string.IsNullOrWhiteSpace(request.Trailer1EconomicNumber))
            return Result<int>.Failure("Remolque 1 requerido.", "TRAILER1_REQUIRED");
        if (string.IsNullOrWhiteSpace(request.DriverFullName))
            return Result<int>.Failure("Operador requerido.", "DRIVER_REQUIRED");

        var gate = new YardGateAccess
        {
            CompanyId = companyId,
            YardLocationId = request.YardLocationId > 0 ? request.YardLocationId : 1,
            AccessFolio = $"PAT-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
            AccessType = string.IsNullOrWhiteSpace(request.AccessType) ? "ENTRADA" : request.AccessType.Trim().ToUpperInvariant(),
            UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant(),
            Trailer1EconomicNumber = request.Trailer1EconomicNumber.Trim().ToUpperInvariant(),
            DriverFullName = request.DriverFullName.Trim(),
            Inspection17PointsPassed = !request.IsLoaded,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        db.YardGateAccesses.Add(gate);
        await db.SaveChangesAsync(ct);

        return Result<int>.Success(gate.Id);
    }
}
