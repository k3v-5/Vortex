using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class MobileTelephonyService
{
    public async Task<Result<IReadOnlyList<AppImeiUserItemWave11Dto>>> GetAppImeiAssignmentsWave11Async(
        int companyId, string? search = null, CancellationToken ct = default)
    {
        var q = _dbContext.MobileTelephonyAssignments
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && a.ReturnDateUtc == null);

        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(a => a.EmployeeFullName.Contains(search) || a.DeviceModelAndImei.Contains(search));

        var list = await q
            .OrderBy(a => a.EmployeeFullName)
            .Take(100)
            .Select(a => new AppImeiUserItemWave11Dto(a.Id, a.AssignmentFolio, a.EmployeeId, a.EmployeeFullName, a.DeviceModelAndImei))
            .ToListAsync(ct);

        return Result<IReadOnlyList<AppImeiUserItemWave11Dto>>.Success(list);
    }

    public async Task<Result<int>> RemoveAppImeiAssignmentsWave11Async(
        int companyId, RemoveAppImeiAssignmentsWave11Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.AssignmentIds.Count == 0)
            return Result<int>.Failure("Porfavor Seleccione almenos un registro a eliminar", "EMPTY_SELECTION");

        var items = await _dbContext.MobileTelephonyAssignments
            .Where(a => a.CompanyId == companyId && request.AssignmentIds.Contains(a.Id) && a.ReturnDateUtc == null)
            .ToListAsync(ct);

        var now = DateTime.UtcNow;
        foreach (var item in items)
        {
            item.ReturnDateUtc = now;
            item.ReturnCondition = "BAJA_IMEI_APP";
        }
        await _dbContext.SaveChangesAsync(ct);

        return Result<int>.Success(items.Count);
    }
}
