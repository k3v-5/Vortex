using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<IReadOnlyList<WorkerTaxesReportItemWave15Dto>>> GetWorkerTaxesReportWave15Async(
        int companyId, int? employeeId = null, string? search = null, CancellationToken ct = default)
    {
        var query = _dbContext.PayrollReceipts.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (employeeId.HasValue && employeeId.Value > 0)
            query = query.Where(x => x.EmployeeId == employeeId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.Trim();
            query = query.Where(x => x.EmployeeName.Contains(q) || x.EmployeeNumber.Contains(q) || x.Folio.Contains(q));
        }

        var rows = await query
            .OrderByDescending(x => x.ReceiptDate)
            .Take(200)
            .Select(x => new WorkerTaxesReportItemWave15Dto(
                x.Id,
                x.EmployeeId,
                x.EmployeeNumber,
                x.EmployeeName,
                x.Folio,
                x.TotalPerceptions,
                x.TotalDeductions,
                x.NetPay))
            .ToListAsync(ct);

        return Result<IReadOnlyList<WorkerTaxesReportItemWave15Dto>>.Success(rows);
    }
}
