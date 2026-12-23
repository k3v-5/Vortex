using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class ItAssetsService
{
    public async Task<Result<IReadOnlyList<ComputerAssignmentItemWave10Dto>>> GetComputerAssignmentsWave10Async(
        int companyId, string? search = null, CancellationToken ct = default)
    {
        var q = _dbContext.ComputerAssignments
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(a => a.WorkerName.Contains(search) || a.Observations.Contains(search));

        var list = await q
            .OrderByDescending(a => a.AssignmentDate)
            .Take(100)
            .Select(a => new ComputerAssignmentItemWave10Dto(
                a.Id, a.WorkerId, a.WorkerName, a.ComputerAssetId, a.Status, a.Observations))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ComputerAssignmentItemWave10Dto>>.Success(list);
    }

    public async Task<Result<string>> SaveAssignedAccessoriesWave10Async(
        int companyId, AssignItAccessoriesWave10Request request, string user = "system", CancellationToken ct = default)
    {
        var assign = await _dbContext.ComputerAssignments
            .FirstOrDefaultAsync(a => a.Id == request.ComputerAssignmentId && a.CompanyId == companyId, ct);
        if (assign == null)
            return Result<string>.Failure("Asignacion de equipo de computo no encontrada.", "ASSIGNMENT_NOT_FOUND");

        assign.Observations = $"ACCESORIOS:{string.Join(",", request.AccessoryLabels)}";
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"{request.AccessoryLabels.Count} accesorio(s) guardados en asignacion {assign.Id}.");
    }
}
