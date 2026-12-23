using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<List<TripSettlementMarginBiLegacyDto>>> QueryTripSettlementMarginBiLegacyAsync(
        int companyId,
        string? evaluation = null,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<TripSettlementMarginBiLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.TripSettlementMarginBiRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.OrderFolio.Contains(term) ||
                x.CustomerName.Contains(term) ||
                x.RouteName.Contains(term));
        }

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        var items = rows.Select(MapMarginDto).ToList();

        if (!string.IsNullOrWhiteSpace(evaluation) && !string.Equals(evaluation, "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var target = evaluation.Trim().ToUpperInvariant();
            items = items.Where(i => i.ProfitabilityEvaluation == target).ToList();
        }

        return Result<List<TripSettlementMarginBiLegacyDto>>.Success(items);
    }

    public async Task<Result<TripSettlementMarginBiLegacyDto>> UpsertTripSettlementMarginBiLegacyAsync(
        UpsertTripSettlementMarginBiLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertTripSettlementMarginBiLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TripSettlementMarginBiLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new TripSettlementMarginBiRecord
        {
            CompanyId = request.CompanyId,
            OrderFolio = request.OrderFolio.Trim().ToUpperInvariant(),
            CustomerName = request.CustomerName.Trim(),
            RouteName = request.RouteName.Trim(),
            TotalDistanceKm = request.TotalDistanceKm,
            TotalRevenueMxn = request.TotalRevenueMxn,
            TotalDirectCostsMxn = request.TotalDirectCostsMxn,
            CreatedBy = actor,
            UpdatedAtUtc = DateTime.UtcNow,
            UpdatedBy = actor
        };

        _context.TripSettlementMarginBiRecords.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<TripSettlementMarginBiLegacyDto>.Success(MapMarginDto(entity));
    }

    private static TripSettlementMarginBiLegacyDto MapMarginDto(TripSettlementMarginBiRecord x)
    {
        var profit = x.TotalRevenueMxn - x.TotalDirectCostsMxn;
        var marginPct = x.TotalRevenueMxn > 0m ? Math.Round(profit / x.TotalRevenueMxn * 100m, 2) : 0m;
        var marginPerKm = x.TotalDistanceKm > 0m ? Math.Round(profit / x.TotalDistanceKm, 4) : 0m;
        var eval = marginPct >= 25m ? "RENTABLE" : (marginPct >= 10m ? "ACEPTABLE" : "BAJO_MARGEN");

        return new TripSettlementMarginBiLegacyDto(
            x.Id, x.CompanyId, x.OrderFolio, x.CustomerName, x.RouteName, x.TotalDistanceKm,
            x.TotalRevenueMxn, x.TotalDirectCostsMxn, profit, marginPct, marginPerKm, eval);
    }
}
