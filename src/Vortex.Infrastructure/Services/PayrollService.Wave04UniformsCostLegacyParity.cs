using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<UniformPayrollCostResponseWave04Dto>> GetUniformsPayrollCostBrowserWave04Async(
        int companyId, string? status = null, string? search = null, CancellationToken ct = default)
    {
        var validEmployeeIds = await _dbContext.Employees.AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted)
            .Select(e => e.Id)
            .ToListAsync(ct);

        var query = _dbContext.UniformIssuanceOrders.AsNoTracking()
            .Where(u => !u.IsDeleted && (u.CompanyId == companyId || (u.CompanyId == 0 && validEmployeeIds.Contains(u.EmployeeId))));

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<UniformOrderStatus>(status.Trim(), true, out var st))
            query = query.Where(u => u.Status == st);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(u =>
                u.Folio.ToLower().Contains(term) ||
                u.EmployeeName.ToLower().Contains(term) ||
                u.EmployeeNumber.ToLower().Contains(term));
        }

        var list = await query.OrderByDescending(u => u.IssuanceDate).Take(300).ToListAsync(ct);
        var rows = list.Select(u => new UniformPayrollCostRowWave04Dto(
            u.Id, u.Folio, u.EmployeeId, u.EmployeeNumber, u.EmployeeName,
            u.IssuanceDate, u.IssuanceType.ToString(), u.DeliveryYard,
            u.Status.ToString(), u.TotalPieces, u.TotalValue)).ToList();

        return Result<UniformPayrollCostResponseWave04Dto>.Success(new UniformPayrollCostResponseWave04Dto(
            rows.Count, rows.Sum(r => r.TotalPieces), rows.Sum(r => r.TotalValue), rows));
    }
}
