using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class ServiceDeskService
{
    public async Task<Result<IReadOnlyList<ErrorTicketReportItemWave19Dto>>> GetProjectErrorTicketsReportWave19Async(
        int companyId,
        string? titleFilter = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.ServiceDeskTickets
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted);

        if (!string.IsNullOrWhiteSpace(titleFilter))
        {
            var term = titleFilter.Trim();
            query = query.Where(t => t.Title.Contains(term) || t.TicketFolio.Contains(term));
        }

        var items = await query
            .OrderByDescending(t => t.Id)
            .Take(50)
            .Select(t => new ErrorTicketReportItemWave19Dto(t.Id, t.TicketFolio, t.Title, t.Status))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<ErrorTicketReportItemWave19Dto>>.Success(items);
    }
}
