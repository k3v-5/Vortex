using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class TireLifecycleTelemetryService : ITireLifecycleTelemetryService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CreateTireAxleSchemePositionDto> _axleValidator;
    private readonly IValidator<CreateTireModelDesignDto> _modelValidator;
    private readonly IValidator<CreateTireSpecificationDto> _specValidator;
    private readonly IValidator<MountTireRequestDto> _mountValidator;
    private readonly IValidator<DismountTireRequestDto> _dismountValidator;
    private readonly IValidator<CreateTireDamageDiagnosisDto> _diagnosisValidator;
    private readonly IValidator<CreateRoadsideEmergencyServiceDto> _roadsideValidator;
    private readonly IValidator<CreateRetreadBatchItemDto> _retreadValidator;

    public TireLifecycleTelemetryService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ITenantContext tenantContext,
        IValidator<CreateTireAxleSchemePositionDto> axleValidator,
        IValidator<CreateTireModelDesignDto> modelValidator,
        IValidator<CreateTireSpecificationDto> specValidator,
        IValidator<MountTireRequestDto> mountValidator,
        IValidator<DismountTireRequestDto> dismountValidator,
        IValidator<CreateTireDamageDiagnosisDto> diagnosisValidator,
        IValidator<CreateRoadsideEmergencyServiceDto> roadsideValidator,
        IValidator<CreateRetreadBatchItemDto> retreadValidator)
    {
        _dbContext = dbContext;
        _tenantPolicyProvider = tenantPolicyProvider;
        _tenantContext = tenantContext;
        _axleValidator = axleValidator;
        _modelValidator = modelValidator;
        _specValidator = specValidator;
        _mountValidator = mountValidator;
        _dismountValidator = dismountValidator;
        _diagnosisValidator = diagnosisValidator;
        _roadsideValidator = roadsideValidator;
        _retreadValidator = retreadValidator;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1;

    public async Task<Result<List<TireAxleSchemePositionDto>>> GetAxleSchemePositionsAsync(string? vehicleConfiguration, CancellationToken ct = default)
    {
        var query = _dbContext.TireAxleSchemePositions
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(vehicleConfiguration))
        {
            query = query.Where(x => x.VehicleConfiguration == vehicleConfiguration);
        }

        var list = await query
            .OrderBy(x => x.VehicleConfiguration)
            .ThenBy(x => x.SequenceOrder)
            .Select(x => new TireAxleSchemePositionDto(
                x.Id,
                x.VehicleConfiguration,
                x.AxleNumber,
                x.PositionCode,
                x.PositionName,
                x.AxleFunction,
                x.Side,
                x.DualPlacement,
                x.SequenceOrder,
                x.IsActive))
            .ToListAsync(ct);

        return Result<List<TireAxleSchemePositionDto>>.Success(list);
    }

    public async Task<Result<TireAxleSchemePositionDto>> CreateAxleSchemePositionAsync(CreateTireAxleSchemePositionDto dto, CancellationToken ct = default)
    {
        var validation = await _axleValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return Result<TireAxleSchemePositionDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var exists = await _dbContext.TireAxleSchemePositions
            .AnyAsync(x => x.VehicleConfiguration == dto.VehicleConfiguration && x.PositionCode == dto.PositionCode && !x.IsDeleted, ct);

        if (exists)
        {
            return Result<TireAxleSchemePositionDto>.Failure($"La posición '{dto.PositionCode}' ya está registrada para la configuración '{dto.VehicleConfiguration}'.");
        }

        var entity = new TireAxleSchemePosition
        {
            CompanyId = CurrentCompanyId,
            VehicleConfiguration = dto.VehicleConfiguration.Trim().ToUpperInvariant(),
            AxleNumber = dto.AxleNumber,
            PositionCode = dto.PositionCode.Trim().ToUpperInvariant(),
            PositionName = dto.PositionName.Trim(),
            AxleFunction = dto.AxleFunction.Trim().ToUpperInvariant(),
            Side = dto.Side.Trim().ToUpperInvariant(),
            DualPlacement = dto.DualPlacement.Trim().ToUpperInvariant(),
            SequenceOrder = dto.SequenceOrder,
            IsActive = true
        };

        _dbContext.TireAxleSchemePositions.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TireAxleSchemePositionDto>.Success(new TireAxleSchemePositionDto(
            entity.Id,
            entity.VehicleConfiguration,
            entity.AxleNumber,
            entity.PositionCode,
            entity.PositionName,
            entity.AxleFunction,
            entity.Side,
            entity.DualPlacement,
            entity.SequenceOrder,
            entity.IsActive));
    }

    public async Task<Result<List<TireModelDesignDto>>> GetModelDesignsAsync(string? brand, CancellationToken ct = default)
    {
        var query = _dbContext.TireModelDesigns
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(brand))
        {
            query = query.Where(x => x.BrandName.Contains(brand));
        }

        var list = await query
            .OrderBy(x => x.BrandName)
            .ThenBy(x => x.ModelName)
            .Select(x => new TireModelDesignDto(
                x.Id,
                x.BrandName,
                x.ModelCode,
                x.ModelName,
                x.SizeSpecification,
                x.TireTypeCategory,
                x.OperatingApplication,
                x.OriginalTreadDepthMm,
                x.RecommendedInflationPsi,
                x.LoadIndex,
                x.SpeedRating,
                x.ProjectedUsefulLifeKm,
                x.IsActive))
            .ToListAsync(ct);

        return Result<List<TireModelDesignDto>>.Success(list);
    }

    public async Task<Result<TireModelDesignDto>> CreateModelDesignAsync(CreateTireModelDesignDto dto, CancellationToken ct = default)
    {
        var validation = await _modelValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return Result<TireModelDesignDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var exists = await _dbContext.TireModelDesigns
            .AnyAsync(x => x.BrandName == dto.BrandName && x.ModelCode == dto.ModelCode && !x.IsDeleted, ct);

        if (exists)
        {
            return Result<TireModelDesignDto>.Failure($"El modelo '{dto.ModelCode}' de la marca '{dto.BrandName}' ya existe.");
        }

        var entity = new TireModelDesign
        {
            CompanyId = CurrentCompanyId,
            BrandName = dto.BrandName.Trim(),
            ModelCode = dto.ModelCode.Trim().ToUpperInvariant(),
            ModelName = dto.ModelName.Trim(),
            SizeSpecification = dto.SizeSpecification.Trim(),
            TireTypeCategory = dto.TireTypeCategory.Trim().ToUpperInvariant(),
            OperatingApplication = dto.OperatingApplication.Trim().ToUpperInvariant(),
            OriginalTreadDepthMm = dto.OriginalTreadDepthMm,
            RecommendedInflationPsi = dto.RecommendedInflationPsi,
            LoadIndex = dto.LoadIndex,
            SpeedRating = dto.SpeedRating.Trim().ToUpperInvariant(),
            ProjectedUsefulLifeKm = dto.ProjectedUsefulLifeKm,
            IsActive = true
        };

        _dbContext.TireModelDesigns.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TireModelDesignDto>.Success(new TireModelDesignDto(
            entity.Id,
            entity.BrandName,
            entity.ModelCode,
            entity.ModelName,
            entity.SizeSpecification,
            entity.TireTypeCategory,
            entity.OperatingApplication,
            entity.OriginalTreadDepthMm,
            entity.RecommendedInflationPsi,
            entity.LoadIndex,
            entity.SpeedRating,
            entity.ProjectedUsefulLifeKm,
            entity.IsActive));
    }

    public async Task<Result<TireLifecycleDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken ct = default)
    {
        var tires = await _dbContext.TireTechnicalSpecifications
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .ToListAsync(ct);

        var totalTracked = tires.Count;
        var mounted = tires.Count(x => x.IsCurrentlyMounted);
        var inInventory = tires.Count(x => !x.IsCurrentlyMounted && !x.ConditionStatus.Contains("DESECHO") && !x.ConditionStatus.Contains("RENOVADO"));
        var inRetread = tires.Count(x => x.ConditionStatus.Contains("RENOVADO") || x.ConditionStatus.Contains("CASCO"));

        var avgTread = tires.Count > 0 ? Math.Round(tires.Average(x => x.CurrentTreadDepthMm), 1) : 0m;
        var criticalWear = tires.Count(x => x.IsCurrentlyMounted && x.CurrentTreadDepthMm <= 3.0m);

        var roadsideServices = await _dbContext.TireRoadsideEmergencyServices
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.ServiceDateUtc >= DateTime.UtcNow.AddDays(-30))
            .ToListAsync(ct);

        var talachasCost = roadsideServices.Sum(x => x.ServiceCost);

        var lowPressureCount = roadsideServices.Count(x => x.PressureBeforePsi < 85m);

        var summary = new TireLifecycleDashboardSummaryDto(
            totalTracked,
            mounted,
            inInventory,
            inRetread,
            avgTread,
            criticalWear,
            lowPressureCount,
            talachasCost);

        return Result<TireLifecycleDashboardSummaryDto>.Success(summary);
    }
}
