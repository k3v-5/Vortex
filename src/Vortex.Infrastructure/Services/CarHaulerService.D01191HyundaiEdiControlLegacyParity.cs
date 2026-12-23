using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class CarHaulerService
{
    public async Task<Result<IReadOnlyList<HyundaiEdiControlItemLegacyDto>>> QueryHyundaiEdiControlLegacyAsync(
        int companyId,
        string? vin = null,
        int? assignmentId = null,
        string? driverSearch = null,
        string? unitSearch = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<HyundaiEdiControlItemLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var vinsQuery = _context.VehicleVinMasters
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted);

        if (!string.IsNullOrWhiteSpace(vin))
        {
            var term = vin.Trim().ToUpperInvariant();
            vinsQuery = vinsQuery.Where(v => v.Vin.ToUpper().Contains(term));
        }
        if (assignmentId.HasValue && assignmentId.Value > 0)
            vinsQuery = vinsQuery.Where(v => v.CurrentCarrierAssignmentId == assignmentId.Value);

        var vins = await vinsQuery.OrderByDescending(v => v.Id).Take(250).ToListAsync(ct);
        var assignIds = vins.Where(v => v.CurrentCarrierAssignmentId.HasValue)
            .Select(v => v.CurrentCarrierAssignmentId!.Value).Distinct().ToList();

        var assignmentsMap = await _context.CarHaulerLoadingAssignments
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && assignIds.Contains(a.Id))
            .ToDictionaryAsync(a => a.Id, a => a, ct);

        IEnumerable<HyundaiEdiControlItemLegacyDto> rows = vins.Select(v =>
        {
            assignmentsMap.TryGetValue(v.CurrentCarrierAssignmentId ?? 0, out var a);
            return new HyundaiEdiControlItemLegacyDto(
                v.Id,
                v.Vin,
                v.OemManufacturer,
                v.CurrentCarrierAssignmentId,
                a?.AssignmentFolio ?? string.Empty,
                a?.PrimaryDriverName ?? string.Empty,
                a?.TractorEconomicNumber ?? string.Empty,
                v.CurrentStatus,
                string.Equals(v.CurrentStatus, "ReportadoEDI", StringComparison.OrdinalIgnoreCase),
                v.UpdatedAtUtc ?? v.CreatedAtUtc);
        });

        if (!string.IsNullOrWhiteSpace(driverSearch))
        {
            var d = driverSearch.Trim().ToUpperInvariant();
            rows = rows.Where(r => r.DriverName.ToUpperInvariant().Contains(d));
        }
        if (!string.IsNullOrWhiteSpace(unitSearch))
        {
            var u = unitSearch.Trim().ToUpperInvariant();
            rows = rows.Where(r => r.UnitEconomicNumber.ToUpperInvariant().Contains(u));
        }

        return Result<IReadOnlyList<HyundaiEdiControlItemLegacyDto>>.Success(rows.ToList());
    }

    public async Task<Result<int>> BatchMarkHyundaiEdiReportedLegacyAsync(
        BatchMarkHyundaiEdiReportedLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<int>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");
        if (request.VinMasterIds is null || request.VinMasterIds.Count == 0)
            return Result<int>.Failure("No se selecciono ningun viaje !", "EMPTY_SELECTION");

        var ids = request.VinMasterIds.Distinct().ToList();
        var vins = await _context.VehicleVinMasters
            .Where(v => v.CompanyId == request.CompanyId && !v.IsDeleted && ids.Contains(v.Id))
            .ToListAsync(ct);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        foreach (var v in vins)
        {
            v.CurrentStatus = "ReportadoEDI";
            v.UpdatedAtUtc = now;
            v.UpdatedBy = actor;
        }

        if (vins.Count > 0)
            await _context.SaveChangesAsync(ct);

        return Result<int>.Success(vins.Count);
    }
}
