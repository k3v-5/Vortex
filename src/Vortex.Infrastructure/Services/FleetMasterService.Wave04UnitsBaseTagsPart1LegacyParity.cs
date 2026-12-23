using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FleetMaster.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<IReadOnlyList<UnitsMasterRowWave04Dto>>> GetUnitsMasterBrowserWave04Async(
        int companyId, string? unitType = null, string? status = null, string? search = null, CancellationToken ct = default)
    {
        var query = _context.Units.AsNoTracking()
            .Include(u => u.Insurance)
            .Where(u => u.CompanyId == companyId && !u.IsDeleted);

        if (!string.IsNullOrWhiteSpace(unitType))
            query = query.Where(u => u.UnitType.ToUpper() == unitType.Trim().ToUpper());
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(u => u.Status.ToUpper() == status.Trim().ToUpper());
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(u => u.EconomicNumber.ToLower().Contains(term) || u.Vin.ToLower().Contains(term) || u.Plate.ToLower().Contains(term));
        }

        var list = await query.OrderBy(u => u.EconomicNumber).Take(400).ToListAsync(ct);
        var rows = list.Select(u => new UnitsMasterRowWave04Dto(
            u.Id, u.EconomicNumber, u.Vin, u.Plate, u.Brand, u.ModelYear,
            u.UnitType, u.Status, u.Insurance?.CivilInsuranceCompany, u.Insurance?.CivilPolicyNumber))
            .ToList();
        return Result<IReadOnlyList<UnitsMasterRowWave04Dto>>.Success(rows);
    }

    public async Task<Result<IReadOnlyList<UnreleasedUnitHoldRowWave04Dto>>> GetUnreleasedUnitsHoldsWave04Async(
        int companyId, int? customerId = null, bool? onlyPending = null, CancellationToken ct = default)
    {
        var query = _context.UnitClientRetentionHolds.AsNoTracking()
            .Where(h => h.CompanyId == companyId && !h.IsDeleted);
        if (customerId.HasValue)
            query = query.Where(h => h.CustomerId == customerId.Value);
        if (onlyPending == true)
            query = query.Where(h => !h.ReleasedAtUtc.HasValue);

        var rows = await query.OrderByDescending(h => h.HoursOnSite).Take(300)
            .Select(h => new UnreleasedUnitHoldRowWave04Dto(
                h.Id, h.UnitId, h.UnitEconomicNumber, h.CustomerId, h.CustomerName,
                h.DestinationFacility, h.ArrivalAtFacilityUtc, h.HoursOnSite,
                h.MaxAllowedFreeHours, h.HasDemurrageCharge, h.DemurrageAmountEstimated, h.ReleaseStatus))
            .ToListAsync(ct);
        return Result<IReadOnlyList<UnreleasedUnitHoldRowWave04Dto>>.Success(rows);
    }

    public async Task<Result<UnitsByBaseResponseWave04Dto>> GetUnitsByBaseWave04Async(
        int companyId, int? baseId = null, CancellationToken ct = default)
    {
        var bases = await _context.OperatingBases.AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted)
            .OrderBy(b => b.Order).ThenBy(b => b.Name)
            .ToListAsync(ct);

        var units = await _context.Units.AsNoTracking()
            .Where(u => u.CompanyId == companyId && !u.IsDeleted)
            .OrderBy(u => u.EconomicNumber)
            .Take(300)
            .ToListAsync(ct);

        var latestMoves = await _context.UnitBaseReallocations.AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted)
            .OrderByDescending(r => r.Id)
            .ToListAsync(ct);
        var moveByUnit = latestMoves.GroupBy(r => r.UnitId).ToDictionary(g => g.Key, g => g.First());

        var unitRows = units.Select(u =>
        {
            var mv = moveByUnit.TryGetValue(u.Id, out var r) ? r : null;
            var curBaseId = mv?.TargetBaseId ?? (bases.Count > 0 ? bases[0].Id : 0);
            var curBaseName = mv?.TargetBaseName ?? (bases.Count > 0 ? bases[0].Name : "SIN BASE");
            return new UnitByBaseRowWave04Dto(u.Id, u.EconomicNumber, u.UnitType, u.Status, curBaseId, curBaseName);
        }).ToList();

        if (baseId.HasValue)
            unitRows = unitRows.Where(u => u.CurrentBaseId == baseId.Value).ToList();

        var baseSummaries = bases.Select(b => new OperatingBaseSummaryWave04Dto(
            b.Id, b.Code, b.Name, unitRows.Count(u => u.CurrentBaseId == b.Id))).ToList();

        return Result<UnitsByBaseResponseWave04Dto>.Success(new UnitsByBaseResponseWave04Dto(baseSummaries, unitRows));
    }

    public async Task<Result<ReassignUnitBaseResultWave04Dto>> ReassignUnitBaseWave04Async(
        int companyId, ReassignUnitBaseWave04Request request, string user = "system", CancellationToken ct = default)
    {
        if (!request.TargetBaseId.HasValue || request.TargetBaseId.Value <= 0)
            return Result<ReassignUnitBaseResultWave04Dto>.Failure("Primero debe seleccionar una base.");

        var unit = await _context.Units.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.UnitId && u.CompanyId == companyId && !u.IsDeleted, ct);
        var targetBase = await _context.OperatingBases.AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == request.TargetBaseId.Value && b.CompanyId == companyId && !b.IsDeleted, ct);
        if (unit is null || targetBase is null)
            return Result<ReassignUnitBaseResultWave04Dto>.Failure("No se pudo reasignar la unidad, porfavor intentelo de nuevo o llame a soporte");

        var prev = await _context.UnitBaseReallocations.AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.UnitId == unit.Id && !r.IsDeleted)
            .OrderByDescending(r => r.Id)
            .FirstOrDefaultAsync(ct);

        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;
        var now = DateTime.UtcNow;
        var entity = new UnitBaseReallocation
        {
            CompanyId = companyId,
            UnitId = unit.Id,
            UnitEconomicNumber = unit.EconomicNumber,
            PreviousBaseId = prev?.TargetBaseId ?? 0,
            PreviousBaseName = prev?.TargetBaseName ?? "BASE INICIAL",
            TargetBaseId = targetBase.Id,
            TargetBaseName = targetBase.Name,
            ReallocationDateUtc = now,
            Reason = string.IsNullOrWhiteSpace(request.Reason) ? "Reasignación operativa" : request.Reason.Trim(),
            Status = "REASIGNADA",
            AuthorizedBy = actor,
            CreatedAtUtc = now,
            CreatedBy = actor
        };
        _context.UnitBaseReallocations.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<ReassignUnitBaseResultWave04Dto>.Success(new ReassignUnitBaseResultWave04Dto(
            entity.Id, unit.Id, targetBase.Id, targetBase.Name, "Se ha reasignado la unidad"));
    }

    public async Task<Result<IReadOnlyList<UnitAdditionalInsuranceRowWave04Dto>>> GetUnitAdditionalInsurancesWave04Async(
        int companyId, int? unitId = null, string? status = null, CancellationToken ct = default)
    {
        var query = _context.UnitAdditionalInsurances.AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted);
        if (unitId.HasValue)
            query = query.Where(s => s.UnitId == unitId.Value);
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(s => s.Status.ToUpper() == status.Trim().ToUpper());

        var rows = await query.OrderByDescending(s => s.Id).Take(300)
            .Select(s => new UnitAdditionalInsuranceRowWave04Dto(
                s.Id, s.UnitId, s.InsuranceCompanyName, s.PolicyNumber,
                s.CoverageType, s.PolicyValueAmount, s.Status))
            .ToListAsync(ct);
        return Result<IReadOnlyList<UnitAdditionalInsuranceRowWave04Dto>>.Success(rows);
    }

    public async Task<Result<IReadOnlyList<UnitTollTagRowWave04Dto>>> GetUnitTollTagsWave04Async(
        int companyId, int? unitId = null, string? status = null, CancellationToken ct = default)
    {
        var query = _context.VehicleTollTags.AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted);
        if (unitId.HasValue)
            query = query.Where(t => t.UnitId == unitId.Value);
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(t => t.Status.ToUpper() == status.Trim().ToUpper());

        var rows = await query.OrderBy(t => t.EconomicNumber).Take(300)
            .Select(t => new UnitTollTagRowWave04Dto(
                t.Id, t.UnitId, t.EconomicNumber, t.TagProvider,
                t.TagCardNumber, t.TagModality, t.CurrentBalanceAmount, t.Status))
            .ToListAsync(ct);
        return Result<IReadOnlyList<UnitTollTagRowWave04Dto>>.Success(rows);
    }

    public async Task<Result<IReadOnlyList<IntermodalManeuverVoucherRowWave04Dto>>> GetIntermodalManeuverVouchersWave04Async(
        int companyId, string? status = null, string? search = null, CancellationToken ct = default)
    {
        var query = _context.ManeuverVouchers.AsNoTracking()
            .Where(m => m.CompanyId == companyId && !m.IsDeleted);
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(m => m.Status.ToString().ToUpper() == status.Trim().ToUpper());
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(m => m.Folio.ToLower().Contains(term) || m.VendorName.ToLower().Contains(term) || m.DriverFullName.ToLower().Contains(term));
        }

        var list = await query.OrderByDescending(m => m.Id).Take(300).ToListAsync(ct);
        var rows = list.Select(m => new IntermodalManeuverVoucherRowWave04Dto(
            m.Id, m.Folio, m.VendorName, m.TripFolio, m.TractorUnitCode,
            m.DriverFullName, m.VoucherDateUtc, m.Amount, m.Status.ToString())).ToList();
        return Result<IReadOnlyList<IntermodalManeuverVoucherRowWave04Dto>>.Success(rows);
    }
}
