using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FleetMaster.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<BusinessUnitsSummaryReportWave03Dto>> QueryBusinessUnitsSummaryWave03Async(
        int companyId,
        string? unitType = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<BusinessUnitsSummaryReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.Units
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(u => !u.IsDeleted && u.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(unitType))
            query = query.Where(u => u.UnitType == unitType.Trim());

        var rows = await query.ToListAsync(ct);

        var items = rows
            .GroupBy(u => string.IsNullOrWhiteSpace(u.UnitType) ? "SIN_TIPO" : u.UnitType)
            .OrderBy(g => g.Key)
            .Select(g => new BusinessUnitsSummaryItemWave03Dto(
                g.Key,
                g.Count(),
                g.Count(u => string.Equals(u.Status, "ACTIVO", StringComparison.OrdinalIgnoreCase) || string.Equals(u.Status, "DISPONIBLE", StringComparison.OrdinalIgnoreCase)),
                g.Count(u => u.Status.Contains("MTTO", StringComparison.OrdinalIgnoreCase) || u.Status.Contains("TALLER", StringComparison.OrdinalIgnoreCase))))
            .ToList();

        return Result<BusinessUnitsSummaryReportWave03Dto>.Success(
            new BusinessUnitsSummaryReportWave03Dto(companyId, rows.Count, items));
    }

    public async Task<Result<SerialNumberTrackingReportWave03Dto>> QuerySerialNumberTrackingWave03Async(
        int companyId,
        string? serialOrVin = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SerialNumberTrackingReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var unitQuery = _context.Units
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(u => !u.IsDeleted && u.CompanyId == companyId && !string.IsNullOrWhiteSpace(u.Vin));

        var vinQuery = _context.PendingVinBillingQueueRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId && !string.IsNullOrWhiteSpace(v.Vin));

        if (!string.IsNullOrWhiteSpace(serialOrVin))
        {
            var term = serialOrVin.Trim();
            unitQuery = unitQuery.Where(u => u.Vin.Contains(term) || u.EconomicNumber.Contains(term));
            vinQuery = vinQuery.Where(v => v.Vin.Contains(term) || v.FolioBitacora.Contains(term));
        }

        var items = new List<SerialNumberTrackingItemWave03Dto>();
        foreach (var u in await unitQuery.Take(100).ToListAsync(ct))
            items.Add(new SerialNumberTrackingItemWave03Dto("UNIDAD", u.Vin, u.EconomicNumber, $"{u.Brand} {u.ModelYear}", u.Status));

        foreach (var v in await vinQuery.Take(100).ToListAsync(ct))
            items.Add(new SerialNumberTrackingItemWave03Dto("VIN_FACTURACION", v.Vin, v.ClienteFactura, v.FolioBitacora, v.CorridorType));

        return Result<SerialNumberTrackingReportWave03Dto>.Success(
            new SerialNumberTrackingReportWave03Dto(companyId, items.Count, items));
    }

    public async Task<Result<OwnerGeneratedTripsReportWave03Dto>> QueryOwnerGeneratedTripsWave03Async(
        int companyId,
        string? unitNumber = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<OwnerGeneratedTripsReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.OwnerPayTripDispatchOrderRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(unitNumber))
            query = query.Where(r => r.UnitNumber.Contains(unitNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(r => r.OrderStatus == status.Trim());

        var items = await query
            .OrderByDescending(r => r.Id)
            .Select(r => new OwnerGeneratedTripItemWave03Dto(
                r.Id,
                r.OrderId,
                r.UnitNumber,
                r.CartaPorteFolio,
                r.AssignmentFolio,
                r.TripStartDateUtc,
                r.OrderStatus))
            .ToListAsync(ct);

        return Result<OwnerGeneratedTripsReportWave03Dto>.Success(
            new OwnerGeneratedTripsReportWave03Dto(companyId, items.Count, items));
    }

    public async Task<Result<CancelOwnerGeneratedTripWave03Response>> CancelOwnerGeneratedTripWave03Async(
        int companyId,
        int recordId,
        string? performedBy = null,
        CancellationToken ct = default)
    {
        var rec = await _context.OwnerPayTripDispatchOrderRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == recordId, ct);

        if (rec is null || string.Equals(rec.OrderStatus, "CANCELADO", StringComparison.OrdinalIgnoreCase))
            return Result<CancelOwnerGeneratedTripWave03Response>.Failure("Ocurrio un error al intentar cancelar el viaje.", "VALIDATION_ERROR");

        rec.OrderStatus = "CANCELADO";
        await _context.SaveChangesAsync(ct);

        return Result<CancelOwnerGeneratedTripWave03Response>.Success(
            new CancelOwnerGeneratedTripWave03Response(rec.Id, rec.OrderStatus, "Viaje cancelado correctamente."));
    }

    public async Task<Result<UnitInsurancesMonitorReportWave03Dto>> QueryUnitInsurancesMonitorWave03Async(
        int companyId,
        string? unitNumber = null,
        string? insurerSearch = null,
        bool? onlyExpired = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<UnitInsurancesMonitorReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var now = DateTime.UtcNow.Date;
        var query = _context.VehicleInsurancePolicies
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => !p.IsDeleted && p.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(unitNumber))
            query = query.Where(p => p.UnitNumber.Contains(unitNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(insurerSearch))
            query = query.Where(p => p.InsuranceCompanyName.Contains(insurerSearch.Trim()) || p.PolicyNumber.Contains(insurerSearch.Trim()));

        var rows = await query.OrderBy(p => p.EffectiveEndDateUtc).ToListAsync(ct);

        var items = rows.Select(p =>
        {
            var expired = p.EffectiveEndDateUtc.Date < now;
            return new UnitInsuranceMonitorItemWave03Dto(
                p.Id,
                p.UnitId,
                p.UnitNumber,
                p.InsuranceCompanyName,
                p.PolicyNumber,
                p.CoverageType,
                p.EffectiveStartDateUtc,
                p.EffectiveEndDateUtc,
                p.InsuredAmount,
                p.PolicyStatus,
                expired);
        }).Where(i => onlyExpired != true || i.IsExpired).ToList();

        return Result<UnitInsurancesMonitorReportWave03Dto>.Success(
            new UnitInsurancesMonitorReportWave03Dto(companyId, items.Count, items.Count(i => i.IsExpired), items));
    }
}
