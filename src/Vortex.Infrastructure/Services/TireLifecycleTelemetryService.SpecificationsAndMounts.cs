using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TireLifecycleTelemetryService
{
    public async Task<Result<List<TireTechnicalSpecificationDto>>> GetTireSpecificationsAsync(string? condition, bool? isMounted, CancellationToken ct = default)
    {
        var query = _dbContext.TireTechnicalSpecifications
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(condition))
        {
            query = query.Where(x => x.ConditionStatus == condition);
        }

        if (isMounted.HasValue)
        {
            query = query.Where(x => x.IsCurrentlyMounted == isMounted.Value);
        }

        var list = await query
            .OrderByDescending(x => x.AcquisitionDateUtc)
            .Select(x => new TireTechnicalSpecificationDto(
                x.Id,
                x.TireCode,
                x.SerialNumber,
                x.DotCode,
                x.ModelDesignId,
                x.Brand,
                x.Model,
                x.Size,
                x.RimType,
                x.PurchaseCost,
                x.AcquisitionDateUtc,
                x.ConditionStatus,
                x.InitialTreadDepthMm,
                x.CurrentTreadDepthMm,
                x.TotalAccumulatedKm,
                x.CostPerKm,
                x.IsCurrentlyMounted,
                x.CurrentUnitPlate,
                x.CurrentPositionCode,
                x.CurrentMountingOdometer,
                x.IsCtpatInspected,
                x.LastCtpatInspectionDateUtc,
                x.SelloDigitalSha256))
            .ToListAsync(ct);

        return Result<List<TireTechnicalSpecificationDto>>.Success(list);
    }

    public async Task<Result<TireTechnicalSpecificationDto>> CreateTireSpecificationAsync(CreateTireSpecificationDto dto, CancellationToken ct = default)
    {
        var validation = await _specValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return Result<TireTechnicalSpecificationDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var exists = await _dbContext.TireTechnicalSpecifications
            .AnyAsync(x => x.TireCode == dto.TireCode && !x.IsDeleted, ct);

        if (exists)
        {
            return Result<TireTechnicalSpecificationDto>.Failure($"La llanta con código '{dto.TireCode}' ya existe en el inventario.");
        }

        var policy = _tenantPolicyProvider.GetPolicy<ITireLifecycleTelemetryPolicy>(CurrentCompanyId);
        var seal = policy.GenerateTireDigitalSeal(
            dto.TireCode,
            "INVENTARIO",
            "ALMACEN",
            dto.InitialTreadDepthMm,
            105.0m,
            "SISTEMA",
            CurrentCompanyId);

        var entity = new TireTechnicalSpecification
        {
            CompanyId = CurrentCompanyId,
            TireCode = dto.TireCode.Trim().ToUpperInvariant(),
            SerialNumber = dto.SerialNumber.Trim(),
            DotCode = dto.DotCode.Trim().ToUpperInvariant(),
            ModelDesignId = dto.ModelDesignId,
            Brand = dto.Brand.Trim(),
            Model = dto.Model.Trim(),
            Size = dto.Size.Trim(),
            RimType = dto.RimType.Trim(),
            PurchaseCost = dto.PurchaseCost,
            AcquisitionDateUtc = DateTime.UtcNow,
            ConditionStatus = dto.ConditionStatus.Trim().ToUpperInvariant(),
            InitialTreadDepthMm = dto.InitialTreadDepthMm,
            CurrentTreadDepthMm = dto.InitialTreadDepthMm,
            TotalAccumulatedKm = 0,
            CostPerKm = 0.0m,
            IsCurrentlyMounted = false,
            SelloDigitalSha256 = seal
        };

        _dbContext.TireTechnicalSpecifications.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TireTechnicalSpecificationDto>.Success(new TireTechnicalSpecificationDto(
            entity.Id,
            entity.TireCode,
            entity.SerialNumber,
            entity.DotCode,
            entity.ModelDesignId,
            entity.Brand,
            entity.Model,
            entity.Size,
            entity.RimType,
            entity.PurchaseCost,
            entity.AcquisitionDateUtc,
            entity.ConditionStatus,
            entity.InitialTreadDepthMm,
            entity.CurrentTreadDepthMm,
            entity.TotalAccumulatedKm,
            entity.CostPerKm,
            entity.IsCurrentlyMounted,
            entity.CurrentUnitPlate,
            entity.CurrentPositionCode,
            entity.CurrentMountingOdometer,
            entity.IsCtpatInspected,
            entity.LastCtpatInspectionDateUtc,
            entity.SelloDigitalSha256));
    }

    public async Task<Result<TireTechnicalSpecificationDto>> MountTireAsync(MountTireRequestDto dto, CancellationToken ct = default)
    {
        var validation = await _mountValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return Result<TireTechnicalSpecificationDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var tire = await _dbContext.TireTechnicalSpecifications
            .FirstOrDefaultAsync(x => x.TireCode == dto.TireCode && !x.IsDeleted, ct);

        if (tire == null)
        {
            return Result<TireTechnicalSpecificationDto>.Failure($"No se encontró la llanta con código '{dto.TireCode}'.");
        }

        if (tire.IsCurrentlyMounted)
        {
            return Result<TireTechnicalSpecificationDto>.Failure($"La llanta '{dto.TireCode}' ya está montada en la unidad '{tire.CurrentUnitPlate}' posición '{tire.CurrentPositionCode}'. Debe desmontarse primero.");
        }

        var isSteer = dto.PositionCode.StartsWith("E1-D", StringComparison.OrdinalIgnoreCase) ||
                      dto.PositionCode.Contains("DIREC", StringComparison.OrdinalIgnoreCase);
        var axleFunction = isSteer ? "DIRECCION" : "TRACCION";

        var policy = _tenantPolicyProvider.GetPolicy<ITireLifecycleTelemetryPolicy>(CurrentCompanyId);
        var validationResult = policy.ValidateMounting(
            dto.PositionCode,
            axleFunction,
            tire.ConditionStatus,
            dto.MountingTreadDepthMm,
            dto.CurrentPressurePsi,
            105.0m,
            dto.IsCtpatCleared);

        if (validationResult.StartsWith("ERROR_", StringComparison.OrdinalIgnoreCase))
        {
            return Result<TireTechnicalSpecificationDto>.Failure(validationResult);
        }

        var seal = policy.GenerateTireDigitalSeal(
            tire.TireCode,
            dto.UnitPlate,
            dto.PositionCode,
            dto.MountingTreadDepthMm,
            dto.CurrentPressurePsi,
            dto.TechnicianUsername,
            CurrentCompanyId);

        tire.IsCurrentlyMounted = true;
        tire.CurrentUnitPlate = dto.UnitPlate.Trim().ToUpperInvariant();
        tire.CurrentPositionCode = dto.PositionCode.Trim().ToUpperInvariant();
        tire.CurrentMountingOdometer = dto.MountingOdometer;
        tire.CurrentTreadDepthMm = dto.MountingTreadDepthMm;
        tire.IsCtpatInspected = dto.IsCtpatCleared;
        tire.LastCtpatInspectionDateUtc = dto.IsCtpatCleared ? DateTime.UtcNow : null;
        tire.SelloDigitalSha256 = seal;

        await _dbContext.SaveChangesAsync(ct);

        return Result<TireTechnicalSpecificationDto>.Success(new TireTechnicalSpecificationDto(
            tire.Id,
            tire.TireCode,
            tire.SerialNumber,
            tire.DotCode,
            tire.ModelDesignId,
            tire.Brand,
            tire.Model,
            tire.Size,
            tire.RimType,
            tire.PurchaseCost,
            tire.AcquisitionDateUtc,
            tire.ConditionStatus,
            tire.InitialTreadDepthMm,
            tire.CurrentTreadDepthMm,
            tire.TotalAccumulatedKm,
            tire.CostPerKm,
            tire.IsCurrentlyMounted,
            tire.CurrentUnitPlate,
            tire.CurrentPositionCode,
            tire.CurrentMountingOdometer,
            tire.IsCtpatInspected,
            tire.LastCtpatInspectionDateUtc,
            tire.SelloDigitalSha256));
    }

    public async Task<Result<TireTechnicalSpecificationDto>> DismountTireAsync(DismountTireRequestDto dto, CancellationToken ct = default)
    {
        var validation = await _dismountValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return Result<TireTechnicalSpecificationDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var tire = await _dbContext.TireTechnicalSpecifications
            .FirstOrDefaultAsync(x => x.TireCode == dto.TireCode && !x.IsDeleted, ct);

        if (tire == null)
        {
            return Result<TireTechnicalSpecificationDto>.Failure($"No se encontró la llanta con código '{dto.TireCode}'.");
        }

        if (!tire.IsCurrentlyMounted)
        {
            return Result<TireTechnicalSpecificationDto>.Failure($"La llanta '{dto.TireCode}' no se encuentra montada actualmente.");
        }

        var deltaKm = dto.DismountOdometer - (tire.CurrentMountingOdometer ?? dto.DismountOdometer);
        if (deltaKm > 0)
        {
            tire.TotalAccumulatedKm += deltaKm;
        }

        if (tire.TotalAccumulatedKm > 0 && tire.PurchaseCost > 0)
        {
            tire.CostPerKm = Math.Round(tire.PurchaseCost / tire.TotalAccumulatedKm, 4);
        }

        var policy = _tenantPolicyProvider.GetPolicy<ITireLifecycleTelemetryPolicy>(CurrentCompanyId);
        var seal = policy.GenerateTireDigitalSeal(
            tire.TireCode,
            tire.CurrentUnitPlate ?? "DESMONTE",
            dto.DestinationStatus,
            dto.CurrentTreadDepthMm,
            100.0m,
            dto.TechnicianUsername,
            CurrentCompanyId);

        tire.IsCurrentlyMounted = false;
        tire.CurrentUnitPlate = null;
        tire.CurrentPositionCode = null;
        tire.CurrentMountingOdometer = null;
        tire.CurrentTreadDepthMm = dto.CurrentTreadDepthMm;
        tire.ConditionStatus = dto.DestinationStatus.Trim().ToUpperInvariant();
        tire.SelloDigitalSha256 = seal;

        await _dbContext.SaveChangesAsync(ct);

        return Result<TireTechnicalSpecificationDto>.Success(new TireTechnicalSpecificationDto(
            tire.Id,
            tire.TireCode,
            tire.SerialNumber,
            tire.DotCode,
            tire.ModelDesignId,
            tire.Brand,
            tire.Model,
            tire.Size,
            tire.RimType,
            tire.PurchaseCost,
            tire.AcquisitionDateUtc,
            tire.ConditionStatus,
            tire.InitialTreadDepthMm,
            tire.CurrentTreadDepthMm,
            tire.TotalAccumulatedKm,
            tire.CostPerKm,
            tire.IsCurrentlyMounted,
            tire.CurrentUnitPlate,
            tire.CurrentPositionCode,
            tire.CurrentMountingOdometer,
            tire.IsCtpatInspected,
            tire.LastCtpatInspectionDateUtc,
            tire.SelloDigitalSha256));
    }
}
