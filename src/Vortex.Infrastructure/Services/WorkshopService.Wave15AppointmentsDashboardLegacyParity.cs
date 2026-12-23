using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<WorkshopAppointmentsDashboardWave15Dto>> GetWorkshopAppointmentsDashboardWave15Async(
        int companyId, CancellationToken ct = default)
    {
        var openAppts = await _dbContext.WorkshopAppointments.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .CountAsync(ct);

        var openIncidents = await _dbContext.WorkshopMaintenanceIncidents.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.Status == "ABIERTA")
            .CountAsync(ct);

        var recent = await _dbContext.WorkshopAppointments.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.Id)
            .Take(20)
            .Select(x => x.AppointmentFolio)
            .ToListAsync(ct);

        return Result<WorkshopAppointmentsDashboardWave15Dto>.Success(
            new WorkshopAppointmentsDashboardWave15Dto(openAppts, openIncidents, recent));
    }
}
