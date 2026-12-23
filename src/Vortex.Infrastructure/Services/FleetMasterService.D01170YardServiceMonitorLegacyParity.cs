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
    public async Task<Result<List<YardServiceMonitorLegacyDto>>> QueryYardServiceMonitorLegacyAsync(
        int companyId,
        string? yardName = null,
        string? vehicleVin = null,
        string? serviceTypeName = null,
        string? alertLevel = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<YardServiceMonitorLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.YardServiceMonitorLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(yardName))
            query = query.Where(x => x.YardName.Contains(yardName.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(vehicleVin))
            query = query.Where(x => x.VehicleVin.Contains(vehicleVin.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(serviceTypeName))
            query = query.Where(x => x.ServiceTypeName.Contains(serviceTypeName.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(alertLevel) && !string.Equals(alertLevel.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var level = alertLevel.Trim().ToUpperInvariant();
            query = query.Where(x => x.AlertLevel == level);
        }

        var items = await query.OrderByDescending(x => x.ExecutionDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<YardServiceMonitorLegacyDto>>.Success(items.Select(MapYardServiceDto).ToList());
    }

    public async Task<Result<YardServiceMonitorLegacyDto>> SaveYardServiceMonitorLegacyAsync(
        SaveYardServiceMonitorLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveYardServiceMonitorLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<YardServiceMonitorLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var yard = request.YardName.Trim().ToUpperInvariant();
        var vin = request.VehicleVin.Trim().ToUpperInvariant();
        var svcCode = request.ServiceCode.Trim().ToUpperInvariant();
        var totalCost = Math.Round(request.Quantity * request.UnitPrice, 4);
        var (alertLevel, rowHex) = ResolveYardSemaphore(request.FrequencyKm, request.CurrentKm);
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var entity = await _context.YardServiceMonitorLegacyRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.YardName == yard && x.VehicleVin == vin && x.ServiceCode == svcCode, ct);

        if (entity == null)
        {
            entity = new YardServiceMonitorLegacyRecord
            {
                CompanyId = request.CompanyId,
                YardName = yard,
                VehicleVin = vin,
                UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant(),
                ServiceCode = svcCode,
                ServiceTypeName = request.ServiceTypeName.Trim(),
                OperatorName = request.OperatorName.Trim(),
                FrequencyKm = request.FrequencyKm,
                CurrentKm = request.CurrentKm,
                Quantity = request.Quantity,
                UnitPrice = request.UnitPrice,
                TotalCost = totalCost,
                AlertLevel = alertLevel,
                RowColorHex = rowHex,
                ExecutionDateUtc = (request.ExecutionDateUtc ?? DateTime.UtcNow).Date,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.YardServiceMonitorLegacyRecords.Add(entity);
        }
        else
        {
            entity.UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant();
            entity.ServiceTypeName = request.ServiceTypeName.Trim();
            entity.OperatorName = request.OperatorName.Trim();
            entity.FrequencyKm = request.FrequencyKm;
            entity.CurrentKm = request.CurrentKm;
            entity.Quantity = request.Quantity;
            entity.UnitPrice = request.UnitPrice;
            entity.TotalCost = totalCost;
            entity.AlertLevel = alertLevel;
            entity.RowColorHex = rowHex;
            entity.ExecutionDateUtc = (request.ExecutionDateUtc ?? entity.ExecutionDateUtc).Date;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<YardServiceMonitorLegacyDto>.Success(MapYardServiceDto(entity));
    }

    // Legacy brwMonitoreoServiciosPatio.aspx.cs gvMonitorServicios_RowDataBound highlights #CD0000 with white contrast text when overdue.
    private static (string AlertLevel, string RowHex) ResolveYardSemaphore(decimal frequencyKm, decimal currentKm)
    {
        if (currentKm >= frequencyKm) return ("ROJO", "#CD0000");
        if (frequencyKm - currentKm <= frequencyKm * 0.10m) return ("AMARILLO", "#FFC107");
        return ("VERDE", "#2E7D32");
    }

    private static YardServiceMonitorLegacyDto MapYardServiceDto(YardServiceMonitorLegacyRecord e) =>
        new(
            e.Id,
            e.CompanyId,
            e.YardName,
            e.VehicleVin,
            e.UnitEconomicNumber,
            e.ServiceCode,
            e.ServiceTypeName,
            e.OperatorName,
            e.FrequencyKm,
            e.CurrentKm,
            e.Quantity,
            e.UnitPrice,
            e.TotalCost,
            e.AlertLevel,
            e.RowColorHex,
            string.Equals(e.RowColorHex, "#CD0000", StringComparison.OrdinalIgnoreCase),
            e.ExecutionDateUtc);
}
