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
    public async Task<Result<List<YardTireMountingResponseDto>>> GetMountingsAsync(int companyId, bool? activeOnly = null, string? unit = null, CancellationToken cancellationToken = default)
    {
        var query = _context.YardTireMountings.Where(m => m.CompanyId == companyId && !m.IsDeleted);

        if (activeOnly.HasValue)
            query = query.Where(m => m.IsActive == activeOnly.Value);

        if (!string.IsNullOrWhiteSpace(unit))
            query = query.Where(m => m.UnitEconomicNumber == unit);

        var items = await query.OrderByDescending(m => m.MountingDateUtc)
            .Select(m => new YardTireMountingResponseDto(
                m.Id,
                m.CompanyId,
                m.MountingFolio,
                m.TireInventoryId,
                m.TireCode,
                m.UnitId,
                m.UnitEconomicNumber,
                m.AxleNumber,
                m.PositionCode,
                m.AxleType,
                m.MountingDateUtc,
                m.MountingOdometerKm,
                m.MountingTreadDepthMm,
                m.TechnicianName,
                m.CalibratedTorqueFootPounds,
                m.TorqueWrenchSerial,
                m.DismountDateUtc,
                m.DismountOdometerKm,
                m.DismountTreadDepthMm,
                m.DismountReason,
                m.DismountTechnicianName,
                m.IsActive,
                m.Notes
            ))
            .ToListAsync(cancellationToken);

        return Result<List<YardTireMountingResponseDto>>.Success(items);
    }

    public async Task<Result<YardTireMountingResponseDto>> MountTireAsync(MountYardTireDto dto, CancellationToken cancellationToken = default)
    {
        var tire = await _context.YardTireInventories.FirstOrDefaultAsync(t => t.Id == dto.TireInventoryId && t.CompanyId == dto.CompanyId && !t.IsDeleted, cancellationToken);
        if (tire == null)
            return Result<YardTireMountingResponseDto>.Failure("No se encontró el neumático en inventario.");

        if (tire.Status == "MONTADA")
            return Result<YardTireMountingResponseDto>.Failure($"El neumático {tire.TireCode} ya se encuentra montado en la unidad {tire.CurrentUnitEconomicNumber}.");

        var policy = _policyProvider.GetPolicy<IYardTireManagementPolicy>(dto.CompanyId);

        var isSteer = string.Equals(dto.AxleType, "DIRECCION", StringComparison.OrdinalIgnoreCase);
        if (isSteer && (tire.RetreadCycleCount > 0 || tire.TireCondition.StartsWith("RENOVADA", StringComparison.OrdinalIgnoreCase)))
        {
            return Result<YardTireMountingResponseDto>.Failure("Política de Seguridad y Físico-Mecánica-SCT: Está estrictamente prohibido montar neumáticos renovados en el eje direccional.");
        }

        var maxCycles = policy.GetMaximumRetreadCyclesAllowed(dto.AxleType);
        if (tire.RetreadCycleCount > maxCycles)
        {
            return Result<YardTireMountingResponseDto>.Failure($"La política corporativa autoriza un máximo de {maxCycles} renovados para el eje {dto.AxleType}. El neumático tiene {tire.RetreadCycleCount}.");
        }

        var (minTorque, maxTorque) = policy.GetWheelNutTorqueRangeFootPounds();
        if (dto.CalibratedTorqueFootPounds < minTorque || dto.CalibratedTorqueFootPounds > maxTorque)
        {
            return Result<YardTireMountingResponseDto>.Failure($"El torque de apriete ({dto.CalibratedTorqueFootPounds} lb-ft) está fuera del rango normativo de la empresa ({minTorque} - {maxTorque} lb-ft).");
        }

        if (policy.RequiresDigitalTorqueWrenchSerial() && string.IsNullOrWhiteSpace(dto.TorqueWrenchSerial))
        {
            return Result<YardTireMountingResponseDto>.Failure("Eficiencia / Seguridad: Es mandatorio registrar el número de serie del torquímetro digital calibrado.");
        }

        var count = await _context.YardTireMountings.CountAsync(cancellationToken);
        var folio = $"MNT-2026-{(count + 1):D5}";

        var mounting = new YardTireMounting
        {
            CompanyId = dto.CompanyId,
            MountingFolio = folio,
            TireInventoryId = tire.Id,
            TireCode = tire.TireCode,
            UnitId = dto.UnitId,
            UnitEconomicNumber = dto.UnitEconomicNumber,
            AxleNumber = dto.AxleNumber,
            PositionCode = dto.PositionCode,
            AxleType = dto.AxleType,
            MountingDateUtc = DateTime.UtcNow,
            MountingOdometerKm = dto.MountingOdometerKm,
            MountingTreadDepthMm = dto.MountingTreadDepthMm,
            TechnicianName = dto.TechnicianName,
            CalibratedTorqueFootPounds = dto.CalibratedTorqueFootPounds,
            TorqueWrenchSerial = dto.TorqueWrenchSerial,
            IsActive = true,
            Notes = dto.Notes
        };

        tire.Status = "MONTADA";
        tire.CurrentUnitEconomicNumber = dto.UnitEconomicNumber;
        tire.CurrentAxlePositionCode = dto.PositionCode;
        tire.TreadDepthMm = dto.MountingTreadDepthMm;
        tire.UpdatedAtUtc = DateTime.UtcNow;

        _context.YardTireMountings.Add(mounting);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<YardTireMountingResponseDto>.Success(new YardTireMountingResponseDto(
            mounting.Id,
            mounting.CompanyId,
            mounting.MountingFolio,
            mounting.TireInventoryId,
            mounting.TireCode,
            mounting.UnitId,
            mounting.UnitEconomicNumber,
            mounting.AxleNumber,
            mounting.PositionCode,
            mounting.AxleType,
            mounting.MountingDateUtc,
            mounting.MountingOdometerKm,
            mounting.MountingTreadDepthMm,
            mounting.TechnicianName,
            mounting.CalibratedTorqueFootPounds,
            mounting.TorqueWrenchSerial,
            mounting.DismountDateUtc,
            mounting.DismountOdometerKm,
            mounting.DismountTreadDepthMm,
            mounting.DismountReason,
            mounting.DismountTechnicianName,
            mounting.IsActive,
            mounting.Notes
        ));
    }

    public async Task<Result<YardTireMountingResponseDto>> DismountTireAsync(DismountYardTireDto dto, CancellationToken cancellationToken = default)
    {
        var mounting = await _context.YardTireMountings.FirstOrDefaultAsync(m => m.Id == dto.MountingId && !m.IsDeleted, cancellationToken);
        if (mounting == null)
            return Result<YardTireMountingResponseDto>.Failure("No se encontró el registro de montaje especificado.");

        if (!mounting.IsActive)
            return Result<YardTireMountingResponseDto>.Failure("El neumático ya ha sido desmontado previamente.");

        mounting.IsActive = false;
        mounting.DismountDateUtc = DateTime.UtcNow;
        mounting.DismountOdometerKm = dto.DismountOdometerKm;
        mounting.DismountTreadDepthMm = dto.DismountTreadDepthMm;
        mounting.DismountReason = dto.DismountReason;
        mounting.DismountTechnicianName = dto.DismountTechnicianName;
        mounting.Notes = dto.Notes ?? mounting.Notes;
        mounting.UpdatedAtUtc = DateTime.UtcNow;

        var tire = await _context.YardTireInventories.FirstOrDefaultAsync(t => t.Id == mounting.TireInventoryId && !t.IsDeleted, cancellationToken);
        if (tire != null)
        {
            var kmDiff = Math.Max(0, dto.DismountOdometerKm - mounting.MountingOdometerKm);
            tire.AccumulatedKm += kmDiff;
            tire.TreadDepthMm = dto.DismountTreadDepthMm;
            tire.Status = dto.TargetDestination;
            tire.CurrentUnitEconomicNumber = null;
            tire.CurrentAxlePositionCode = null;
            tire.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<YardTireMountingResponseDto>.Success(new YardTireMountingResponseDto(
            mounting.Id,
            mounting.CompanyId,
            mounting.MountingFolio,
            mounting.TireInventoryId,
            mounting.TireCode,
            mounting.UnitId,
            mounting.UnitEconomicNumber,
            mounting.AxleNumber,
            mounting.PositionCode,
            mounting.AxleType,
            mounting.MountingDateUtc,
            mounting.MountingOdometerKm,
            mounting.MountingTreadDepthMm,
            mounting.TechnicianName,
            mounting.CalibratedTorqueFootPounds,
            mounting.TorqueWrenchSerial,
            mounting.DismountDateUtc,
            mounting.DismountOdometerKm,
            mounting.DismountTreadDepthMm,
            mounting.DismountReason,
            mounting.DismountTechnicianName,
            mounting.IsActive,
            mounting.Notes
        ));
    }

    public async Task<Result<List<YardTireRotationResponseDto>>> GetRotationsAsync(int companyId, string? unit = null, CancellationToken cancellationToken = default)
    {
        var query = _context.YardTireRotations.Where(r => r.CompanyId == companyId && !r.IsDeleted);

        if (!string.IsNullOrWhiteSpace(unit))
            query = query.Where(r => r.UnitEconomicNumber == unit);

        var items = await query.OrderByDescending(r => r.RotationDateUtc)
            .Select(r => new YardTireRotationResponseDto(
                r.Id,
                r.CompanyId,
                r.RotationFolio,
                r.UnitEconomicNumber,
                r.RotationDateUtc,
                r.OdometerKm,
                r.RotationTechnicianName,
                r.YardLocationCode,
                r.RotationPattern,
                r.RequiresWheelBalancing,
                r.WheelBalancingCompleted,
                r.AppliedTorqueFootPounds,
                r.TorqueWrenchSerial,
                r.TotalTiresRotated,
                r.Status,
                r.Notes
            ))
            .ToListAsync(cancellationToken);

        return Result<List<YardTireRotationResponseDto>>.Success(items);
    }

    public async Task<Result<YardTireRotationResponseDto>> ProcessRotationAsync(ExecuteYardTireRotationDto dto, CancellationToken cancellationToken = default)
    {
        var policy = _policyProvider.GetPolicy<IYardTireManagementPolicy>(dto.CompanyId);

        var (minTorque, maxTorque) = policy.GetWheelNutTorqueRangeFootPounds();
        if (dto.AppliedTorqueFootPounds < minTorque || dto.AppliedTorqueFootPounds > maxTorque)
        {
            return Result<YardTireRotationResponseDto>.Failure($"El torque aplicado ({dto.AppliedTorqueFootPounds} lb-ft) está fuera del rango de apriete ({minTorque} - {maxTorque} lb-ft).");
        }

        var count = await _context.YardTireRotations.CountAsync(cancellationToken);
        var folio = $"ROT-2026-{(count + 1):D5}";

        var rotation = new YardTireRotation
        {
            CompanyId = dto.CompanyId,
            RotationFolio = folio,
            UnitEconomicNumber = dto.UnitEconomicNumber,
            RotationDateUtc = DateTime.UtcNow,
            OdometerKm = dto.OdometerKm,
            RotationTechnicianName = dto.RotationTechnicianName,
            YardLocationCode = dto.YardLocationCode,
            RotationPattern = dto.RotationPattern,
            RequiresWheelBalancing = dto.RequiresWheelBalancing,
            WheelBalancingCompleted = dto.WheelBalancingCompleted,
            AppliedTorqueFootPounds = dto.AppliedTorqueFootPounds,
            TorqueWrenchSerial = dto.TorqueWrenchSerial,
            TotalTiresRotated = dto.Movements.Count,
            Status = "COMPLETADA",
            Notes = dto.Notes
        };

        _context.YardTireRotations.Add(rotation);
        await _context.SaveChangesAsync(cancellationToken);

        foreach (var mov in dto.Movements)
        {
            var detail = new YardTireRotationDetail
            {
                CompanyId = dto.CompanyId,
                RotationId = rotation.Id,
                TireCode = mov.TireCode,
                FromPositionCode = mov.FromPositionCode,
                ToPositionCode = mov.ToPositionCode,
                TreadDepthBeforeMm = mov.TreadDepthBeforeMm,
                PressureBeforePsi = mov.PressureBeforePsi
            };
            _context.YardTireRotationDetails.Add(detail);

            var tire = await _context.YardTireInventories.FirstOrDefaultAsync(t => t.TireCode == mov.TireCode && t.CompanyId == dto.CompanyId && !t.IsDeleted, cancellationToken);
            if (tire != null)
            {
                tire.CurrentAxlePositionCode = mov.ToPositionCode;
                tire.UpdatedAtUtc = DateTime.UtcNow;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<YardTireRotationResponseDto>.Success(new YardTireRotationResponseDto(
            rotation.Id,
            rotation.CompanyId,
            rotation.RotationFolio,
            rotation.UnitEconomicNumber,
            rotation.RotationDateUtc,
            rotation.OdometerKm,
            rotation.RotationTechnicianName,
            rotation.YardLocationCode,
            rotation.RotationPattern,
            rotation.RequiresWheelBalancing,
            rotation.WheelBalancingCompleted,
            rotation.AppliedTorqueFootPounds,
            rotation.TorqueWrenchSerial,
            rotation.TotalTiresRotated,
            rotation.Status,
            rotation.Notes
        ));
    }
}
