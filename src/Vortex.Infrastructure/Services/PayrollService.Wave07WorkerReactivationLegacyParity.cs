using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<LegacyPickActionResultWave07Dto>> ReactivateWorkerWave07Async(
        int companyId, ReactivateWorkerWave07Request request, string user = "system", CancellationToken ct = default)
    {
        var emp = await _dbContext.Employees
            .FirstOrDefaultAsync(e => e.Id == request.EmployeeId && e.CompanyId == companyId && !e.IsDeleted, ct);
        if (emp is null)
            return Result<LegacyPickActionResultWave07Dto>.Failure("Trabajador no encontrado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;
        emp.SetStatus("ACTIVO", actor);
        await _dbContext.SaveChangesAsync(ct);

        return Result<LegacyPickActionResultWave07Dto>.Success(
            new LegacyPickActionResultWave07Dto(true, emp.Id, $"Trabajador {emp.EmployeeNumber} reactivado correctamente."));
    }
}
