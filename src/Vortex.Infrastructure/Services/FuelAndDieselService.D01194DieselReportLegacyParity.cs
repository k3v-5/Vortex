using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FuelAndDieselService
{
    public async Task<Result<DieselFuelChargeReportResultLegacyDto>> QueryDieselFuelChargesReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? tripFolio = null,
        string? driverName = null,
        string? unitCode = null,
        string? stationName = null,
        int? chargeId = null,
        int? settledMode = null,
        decimal? minLiters = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<DieselFuelChargeReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default window (brwReporteCargasDiesel.aspx.cs L25-26): Today .. Today
        var today = DateTime.UtcNow.Date;
        var start = DateTime.SpecifyKind((startDateUtc ?? today).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? today;
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = _dbContext.FuelCharges
            .AsNoTracking()
            .Where(c => !c.IsDeleted && c.CompanyId == companyId && c.DispatchedAtUtc >= start && c.DispatchedAtUtc <= end);

        if (chargeId is > 0)
            query = query.Where(c => c.Id == chargeId.Value);

        if (!string.IsNullOrWhiteSpace(tripFolio))
        {
            var term = tripFolio.Trim();
            query = query.Where(c => c.TripFolio != null && c.TripFolio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(driverName))
        {
            var term = driverName.Trim();
            query = query.Where(c => c.DriverFullName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(unitCode))
        {
            var term = unitCode.Trim();
            query = query.Where(c => c.UnitCode.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(stationName))
        {
            var term = stationName.Trim();
            query = query.Where(c => c.StationName.Contains(term));
        }

        if (settledMode == 1)
            query = query.Where(c => c.Status == FuelChargeStatus.DispersadoLiquidacion || (c.SettlementFolio != null && c.SettlementFolio != ""));
        else if (settledMode == 2)
            query = query.Where(c => c.Status != FuelChargeStatus.DispersadoLiquidacion && (c.SettlementFolio == null || c.SettlementFolio == ""));

        if (minLiters is > 0m)
            query = query.Where(c => c.LitersCharged >= minLiters.Value);

        var items = await query
            .OrderByDescending(c => c.DispatchedAtUtc)
            .ThenByDescending(c => c.Id)
            .Select(c => new DieselFuelChargeReportItemLegacyDto(
                c.Id,
                c.Folio,
                c.UnitId,
                c.UnitCode,
                c.DriverId,
                c.DriverFullName,
                c.TripId,
                c.TripFolio,
                c.StationName,
                c.TicketNumber,
                c.LitersCharged,
                c.UnitPrice,
                c.TotalAmount,
                c.Status.ToString(),
                c.SettlementFolio,
                c.DispatchedAtUtc))
            .ToListAsync(ct);

        return Result<DieselFuelChargeReportResultLegacyDto>.Success(
            new DieselFuelChargeReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Sum(i => i.LitersCharged),
                items.Sum(i => i.TotalAmount),
                items.Count,
                items));
    }
}
