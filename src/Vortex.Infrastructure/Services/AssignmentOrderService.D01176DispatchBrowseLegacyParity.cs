using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.AssignmentOrders.DTOs;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class AssignmentOrderService
{
    public async Task<Result<IReadOnlyList<AssignmentOrderSummaryDto>>> QueryAssignmentOrdersLegacyBrowseAsync(
        int companyId,
        string? folio = null,
        string? status = null,
        string? origin = null,
        string? destination = null,
        string? driverName = null,
        string? unitEconomic = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<AssignmentOrderSummaryDto>>.Failure("El identificador de empresa debe ser mayor a cero.", "INVALID_COMPANY_ID");

        var query = _context.AssignmentOrders
            .Include(o => o.Resources)
            .Include(o => o.Schedule)
            .AsNoTracking()
            .Where(o => o.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(folio))
            query = query.Where(o => o.Folio.ToUpper().Contains(folio.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(o => o.Status == status.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(origin))
        {
            var origTerm = origin.Trim().ToUpperInvariant();
            query = query.Where(o => o.Origin != null && o.Origin.ToUpper().Contains(origTerm));
        }
        if (!string.IsNullOrWhiteSpace(destination))
        {
            var destTerm = destination.Trim().ToUpperInvariant();
            query = query.Where(o => o.Destination != null && o.Destination.ToUpper().Contains(destTerm));
        }

        var orders = await query.OrderByDescending(o => o.Id).ToListAsync(ct);

        var unitIds = orders.Where(o => o.Resources != null).Select(o => o.Resources!.UnitId).Distinct().ToList();
        var driverIds = orders.Where(o => o.Resources != null).Select(o => o.Resources!.PrimaryDriverId).Distinct().ToList();

        var unitDict = await _context.Units.AsNoTracking()
            .Where(u => unitIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.EconomicNumber, ct);
        var driverDict = await _context.Employees.AsNoTracking()
            .Where(e => driverIds.Contains(e.Id))
            .ToDictionaryAsync(e => e.Id, e => e.FullName, ct);

        var dtoList = orders.Select(o => new AssignmentOrderSummaryDto
        {
            Id = o.Id,
            CompanyId = o.CompanyId,
            Serie = o.Serie,
            Folio = o.Folio,
            Status = o.Status,
            TripType = o.TripType,
            Origin = o.Origin,
            Destination = o.Destination,
            UnitId = o.Resources?.UnitId,
            UnitEconomicNumber = o.Resources != null && unitDict.TryGetValue(o.Resources.UnitId, out var eco) ? eco : null,
            DriverId = o.Resources?.PrimaryDriverId,
            DriverFullName = o.Resources != null && driverDict.TryGetValue(o.Resources.PrimaryDriverId, out var drv) ? drv : null,
            ScheduledDepartureUtc = o.Schedule?.ScheduledDeparture,
            ScheduledArrivalUtc = o.Schedule?.ScheduledArrival
        }).ToList();

        if (!string.IsNullOrWhiteSpace(unitEconomic))
        {
            var uTerm = unitEconomic.Trim();
            dtoList = dtoList.Where(d => d.UnitEconomicNumber != null && d.UnitEconomicNumber.Contains(uTerm, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        if (!string.IsNullOrWhiteSpace(driverName))
        {
            var dTerm = driverName.Trim();
            dtoList = dtoList.Where(d => d.DriverFullName != null && d.DriverFullName.Contains(dTerm, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        return Result<IReadOnlyList<AssignmentOrderSummaryDto>>.Success(dtoList);
    }
}
