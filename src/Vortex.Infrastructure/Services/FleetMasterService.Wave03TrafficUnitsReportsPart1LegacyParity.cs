using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FleetMaster.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<TrafficMasterReportWave03Dto>> QueryTrafficMasterReportWave03Async(
        int companyId,
        string? groupBy = "CUSTOMER",
        string? customerSearch = null,
        string? status = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TrafficMasterReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.CustomerFreightOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(o => !o.IsDeleted && o.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(customerSearch))
        {
            var term = customerSearch.Trim();
            query = query.Where(o => o.CustomerName.Contains(term) || o.Folio.Contains(term));
        }

        if (startDateUtc.HasValue)
        {
            var s = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(o => o.OrderDateUtc >= s);
        }

        if (endDateUtc.HasValue)
        {
            var e = DateTime.SpecifyKind(endDateUtc.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            query = query.Where(o => o.OrderDateUtc <= e);
        }

        var rows = await query.OrderByDescending(o => o.OrderDateUtc).ToListAsync(ct);

        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim();
            rows = rows.Where(o => string.Equals(o.Status.ToString(), st, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        var items = rows.Select(o => new TrafficMasterItemWave03Dto(
            o.Id,
            o.Folio,
            o.CustomerName,
            o.OriginLocationName,
            o.DestinationLocationName,
            o.AssignedTractorCode,
            o.AssignedDriverFullName,
            o.OrderDateUtc,
            o.TotalAmount,
            o.Status.ToString())).ToList();

        var gb = string.IsNullOrWhiteSpace(groupBy) ? "CUSTOMER" : groupBy.Trim().ToUpperInvariant();
        return Result<TrafficMasterReportWave03Dto>.Success(
            new TrafficMasterReportWave03Dto(companyId, gb, items.Count, items.Sum(i => i.TotalAmount), items));
    }

    public async Task<Result<UnitsMasterReportWave03Dto>> QueryUnitsMasterReportWave03Async(
        int companyId,
        string? unitCode = null,
        string? unitType = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<UnitsMasterReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.Units
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(u => u.Insurance)
            .Where(u => !u.IsDeleted && u.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(unitCode))
        {
            var term = unitCode.Trim();
            query = query.Where(u => u.EconomicNumber.Contains(term) || u.Vin.Contains(term) || u.Plate.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(unitType))
            query = query.Where(u => u.UnitType == unitType.Trim());

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(u => u.Status == status.Trim());

        var rows = await query.OrderBy(u => u.EconomicNumber).ToListAsync(ct);

        var items = rows.Select(u => new UnitsMasterItemWave03Dto(
            u.Id,
            u.EconomicNumber,
            u.Vin,
            u.Plate,
            u.Brand,
            u.ModelYear,
            u.UnitType,
            u.Status,
            u.Insurance?.CivilInsuranceCompany,
            u.Insurance?.CivilPolicyExpiryDate)).ToList();

        return Result<UnitsMasterReportWave03Dto>.Success(new UnitsMasterReportWave03Dto(companyId, items.Count, items));
    }

    public async Task<Result<ExportUnitsMasterWave03Response>> ExportUnitsMasterWave03Async(
        int companyId,
        ExportUnitsMasterWave03Request request,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.UnitIds is null || request.UnitIds.Count == 0)
            return Result<ExportUnitsMasterWave03Response>.Failure("No se selecciono ningun registro.", "VALIDATION_ERROR");

        var count = await _context.Units
            .IgnoreQueryFilters()
            .AsNoTracking()
            .CountAsync(u => !u.IsDeleted && u.CompanyId == companyId && request.UnitIds.Contains(u.Id), ct);

        if (count == 0)
            return Result<ExportUnitsMasterWave03Response>.Failure("No se selecciono ningun registro.", "VALIDATION_ERROR");

        var token = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper($"{companyId}|UNITS|{string.Join(",", request.UnitIds)}").Substring(0, 20);
        return Result<ExportUnitsMasterWave03Response>.Success(new ExportUnitsMasterWave03Response(count, token));
    }

    public async Task<Result<TripsGenericReportWave03Dto>> QueryTripsGenericReportWave03Async(
        int companyId,
        string? folio = null,
        string? tripType = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TripsGenericReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.AssignmentOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(a => !a.IsDeleted && a.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(folio))
            query = query.Where(a => a.Folio.Contains(folio.Trim()));

        if (!string.IsNullOrWhiteSpace(tripType))
            query = query.Where(a => a.TripType == tripType.Trim());

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(a => a.Status == status.Trim());

        var rows = await query.OrderByDescending(a => a.CreatedAtUtc).ToListAsync(ct);
        var ids = rows.Select(r => r.Id).ToList();

        var profits = ids.Count == 0
            ? new Dictionary<int, TripProfitabilityAnalysis>()
            : (await _context.TripProfitabilities
                    .IgnoreQueryFilters()
                    .AsNoTracking()
                    .Where(p => !p.IsDeleted && p.CompanyId == companyId && p.AssignmentOrderId.HasValue && ids.Contains(p.AssignmentOrderId.Value))
                    .ToListAsync(ct))
                .GroupBy(p => p.AssignmentOrderId!.Value)
                .ToDictionary(g => g.Key, g => g.First());

        var items = rows.Select(a =>
        {
            profits.TryGetValue(a.Id, out var p);
            return new TripsGenericItemWave03Dto(
                a.Id,
                a.Serie,
                a.Folio,
                a.TripType,
                a.Origin,
                a.Destination,
                p?.TotalDistanceKm ?? 0m,
                p?.FreightRevenue ?? 0m,
                p?.TotalOperatingCost ?? 0m,
                a.Status);
        }).ToList();

        return Result<TripsGenericReportWave03Dto>.Success(
            new TripsGenericReportWave03Dto(companyId, items.Count, items.Sum(i => i.FreightRevenue), items));
    }

    public async Task<Result<TripsWithoutRateReportWave03Dto>> QueryTripsWithoutRateReportWave03Async(
        int companyId,
        string? customerSearch = null,
        string? folio = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TripsWithoutRateReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.CustomerFreightOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(o => !o.IsDeleted && o.CompanyId == companyId && o.FreightRateAmount <= 0m && o.Status != FreightOrderStatus.Cancelado);

        if (!string.IsNullOrWhiteSpace(customerSearch))
            query = query.Where(o => o.CustomerName.Contains(customerSearch.Trim()));

        if (!string.IsNullOrWhiteSpace(folio))
            query = query.Where(o => o.Folio.Contains(folio.Trim()));

        var items = await query
            .OrderByDescending(o => o.OrderDateUtc)
            .Select(o => new TripWithoutRateItemWave03Dto(
                o.Id,
                o.Folio,
                o.CustomerName,
                o.OriginLocationName,
                o.DestinationLocationName,
                o.OrderDateUtc,
                o.FreightRateAmount,
                o.Notes,
                o.Status.ToString()))
            .ToListAsync(ct);

        return Result<TripsWithoutRateReportWave03Dto>.Success(new TripsWithoutRateReportWave03Dto(companyId, items.Count, items));
    }

    public async Task<Result<UpdateTripControlDeskStatusWave03Response>> UpdateTripControlDeskStatusWave03Async(
        int companyId,
        UpdateTripControlDeskStatusWave03Request request,
        CancellationToken ct = default)
    {
        var order = await _context.CustomerFreightOrders
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(o => !o.IsDeleted && o.CompanyId == companyId && o.Id == request.OrderId, ct);

        if (order is null || string.IsNullOrWhiteSpace(request.BillingStatus))
        {
            return Result<UpdateTripControlDeskStatusWave03Response>.Failure(
                "Ocurrió un error al actualizar el Estatus Facturación, contacte a soporte.",
                "VALIDATION_ERROR");
        }

        var statusTag = request.BillingStatus.Trim();
        order.Notes = string.IsNullOrWhiteSpace(request.Notes)
            ? $"EstatusFacturación={statusTag}"
            : $"EstatusFacturación={statusTag}; {request.Notes.Trim()}";
        order.UpdatedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        order.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return Result<UpdateTripControlDeskStatusWave03Response>.Success(
            new UpdateTripControlDeskStatusWave03Response(order.Id, order.Folio, statusTag, "Estatus actualizado correctamente."));
    }

    public async Task<Result<VinsBillingReportWave03Dto>> QueryVinsBillingReportWave03Async(
        int companyId,
        string? corridorType = null,
        string? vin = null,
        string? customerSearch = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<VinsBillingReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.PendingVinBillingQueueRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(corridorType))
            query = query.Where(v => v.CorridorType.Contains(corridorType.Trim()));

        if (!string.IsNullOrWhiteSpace(vin))
            query = query.Where(v => v.Vin.Contains(vin.Trim()));

        if (!string.IsNullOrWhiteSpace(customerSearch))
            query = query.Where(v => v.ClienteFactura.Contains(customerSearch.Trim()));

        var items = await query
            .OrderByDescending(v => v.FechaOrdenUtc)
            .Select(v => new VinBillingItemWave03Dto(
                v.Id,
                v.CorridorType,
                v.ClienteFactura,
                v.FolioBitacora,
                v.Vin,
                v.Importe,
                v.Moneda,
                v.KmCliente,
                v.FechaOrdenUtc))
            .ToListAsync(ct);

        return Result<VinsBillingReportWave03Dto>.Success(
            new VinsBillingReportWave03Dto(companyId, items.Count, items.Sum(i => i.Importe), items));
    }
}
