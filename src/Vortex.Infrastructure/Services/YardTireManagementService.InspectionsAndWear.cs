using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class YardTireManagementService
{
    public async Task<Result<List<YardTireInspectionResponseDto>>> GetInspectionsAsync(int companyId, string? unit = null, CancellationToken cancellationToken = default)
    {
        var query = _context.YardTireMillimeterInspections.Where(i => i.CompanyId == companyId && !i.IsDeleted);

        if (!string.IsNullOrWhiteSpace(unit))
            query = query.Where(i => i.UnitEconomicNumber == unit);

        var items = await query.OrderByDescending(i => i.InspectionDateUtc)
            .Select(i => new YardTireInspectionResponseDto(
                i.Id,
                i.CompanyId,
                i.InspectionFolio,
                i.TireInventoryId,
                i.TireCode,
                i.UnitEconomicNumber,
                i.PositionCode,
                i.AxleType,
                i.InspectionDateUtc,
                i.InspectorTechnicianName,
                i.InspectionYardCode,
                i.OdometerKm,
                i.OuterShoulderDepthMm,
                i.CenterTreadDepthMm,
                i.InnerShoulderDepthMm,
                i.AverageTreadDepthMm,
                i.TpmsMeasuredPressurePsi,
                i.NominalPressurePsi,
                i.TemperatureCelsius,
                i.WearStatusLamp,
                i.IrregularWearType,
                i.RequiresImmediateDismount,
                i.ActionTaken,
                i.Notes
            ))
            .ToListAsync(cancellationToken);

        return Result<List<YardTireInspectionResponseDto>>.Success(items);
    }

    public async Task<Result<YardTireInspectionResponseDto>> CreateInspectionAsync(RecordMillimeterInspectionDto dto, CancellationToken cancellationToken = default)
    {
        var tire = await _context.YardTireInventories.FirstOrDefaultAsync(t => t.Id == dto.TireInventoryId && t.CompanyId == dto.CompanyId && !t.IsDeleted, cancellationToken);
        if (tire == null)
            return Result<YardTireInspectionResponseDto>.Failure("No se encontró el neumático para registrar la inspección.");

        var policy = _policyProvider.GetPolicy<IYardTireManagementPolicy>(dto.CompanyId);

        var avgDepth = Math.Round((dto.OuterShoulderDepthMm + dto.CenterTreadDepthMm + dto.InnerShoulderDepthMm) / 3.0m, 2);
        var minChannelDepth = Math.Min(dto.OuterShoulderDepthMm, Math.Min(dto.CenterTreadDepthMm, dto.InnerShoulderDepthMm));

        var limitMm = policy.GetMinimumTreadDepthDismountMm(dto.AxleType);
        var warningThresholdDelta = policy.GetPreventiveWarningThresholdDeltaMm();

        string lamp;
        bool immediateDismount;

        if (minChannelDepth <= limitMm)
        {
            lamp = "ROJO_DESMONTAJE";
            immediateDismount = true;
        }
        else if (minChannelDepth <= limitMm + warningThresholdDelta)
        {
            lamp = "AMARILLO_ALERTA";
            immediateDismount = false;
        }
        else
        {
            lamp = "VERDE";
            immediateDismount = false;
        }

        var count = await _context.YardTireMillimeterInspections.CountAsync(cancellationToken);
        var folio = $"INSP-2026-{(count + 1):D5}";

        var inspection = new YardTireMillimeterInspection
        {
            CompanyId = dto.CompanyId,
            InspectionFolio = folio,
            TireInventoryId = tire.Id,
            TireCode = tire.TireCode,
            UnitEconomicNumber = dto.UnitEconomicNumber,
            PositionCode = dto.PositionCode,
            AxleType = dto.AxleType,
            InspectionDateUtc = DateTime.UtcNow,
            InspectorTechnicianName = dto.InspectorTechnicianName,
            InspectionYardCode = dto.InspectionYardCode,
            OdometerKm = dto.OdometerKm,
            OuterShoulderDepthMm = dto.OuterShoulderDepthMm,
            CenterTreadDepthMm = dto.CenterTreadDepthMm,
            InnerShoulderDepthMm = dto.InnerShoulderDepthMm,
            AverageTreadDepthMm = avgDepth,
            TpmsMeasuredPressurePsi = dto.TpmsMeasuredPressurePsi,
            NominalPressurePsi = 105.0m,
            TemperatureCelsius = dto.TemperatureCelsius,
            WearStatusLamp = lamp,
            IrregularWearType = dto.IrregularWearType,
            RequiresImmediateDismount = immediateDismount,
            ActionTaken = immediateDismount ? "PROGRAMAR_DESMONTE_INMEDIATO" : dto.ActionTaken,
            Notes = dto.Notes
        };

        tire.TreadDepthMm = avgDepth;
        tire.PressurePsi = dto.TpmsMeasuredPressurePsi;
        tire.UpdatedAtUtc = DateTime.UtcNow;

        _context.YardTireMillimeterInspections.Add(inspection);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<YardTireInspectionResponseDto>.Success(new YardTireInspectionResponseDto(
            inspection.Id,
            inspection.CompanyId,
            inspection.InspectionFolio,
            inspection.TireInventoryId,
            inspection.TireCode,
            inspection.UnitEconomicNumber,
            inspection.PositionCode,
            inspection.AxleType,
            inspection.InspectionDateUtc,
            inspection.InspectorTechnicianName,
            inspection.InspectionYardCode,
            inspection.OdometerKm,
            inspection.OuterShoulderDepthMm,
            inspection.CenterTreadDepthMm,
            inspection.InnerShoulderDepthMm,
            inspection.AverageTreadDepthMm,
            inspection.TpmsMeasuredPressurePsi,
            inspection.NominalPressurePsi,
            inspection.TemperatureCelsius,
            inspection.WearStatusLamp,
            inspection.IrregularWearType,
            inspection.RequiresImmediateDismount,
            inspection.ActionTaken,
            inspection.Notes
        ));
    }

    public async Task<Result<List<YardTireInspectionResponseDto>>> GetTiresPendingDismountAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var items = await _context.YardTireMillimeterInspections
            .Where(i => i.CompanyId == companyId && !i.IsDeleted && (i.RequiresImmediateDismount || i.WearStatusLamp == "ROJO_DESMONTAJE" || i.WearStatusLamp == "AMARILLO_ALERTA"))
            .OrderBy(i => i.AverageTreadDepthMm)
            .Select(i => new YardTireInspectionResponseDto(
                i.Id,
                i.CompanyId,
                i.InspectionFolio,
                i.TireInventoryId,
                i.TireCode,
                i.UnitEconomicNumber,
                i.PositionCode,
                i.AxleType,
                i.InspectionDateUtc,
                i.InspectorTechnicianName,
                i.InspectionYardCode,
                i.OdometerKm,
                i.OuterShoulderDepthMm,
                i.CenterTreadDepthMm,
                i.InnerShoulderDepthMm,
                i.AverageTreadDepthMm,
                i.TpmsMeasuredPressurePsi,
                i.NominalPressurePsi,
                i.TemperatureCelsius,
                i.WearStatusLamp,
                i.IrregularWearType,
                i.RequiresImmediateDismount,
                i.ActionTaken,
                i.Notes
            ))
            .ToListAsync(cancellationToken);

        return Result<List<YardTireInspectionResponseDto>>.Success(items);
    }
}
