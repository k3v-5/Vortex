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

namespace Vortex.Infrastructure.Services;

public partial class AdvancedTireRfidService
{
    public async Task<Result<IReadOnlyList<TireConditionCatalogDto>>> GetConditionsCatalogAsync(CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var list = await _dbContext.TireConditionCatalogs
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.ConditionCode)
            .Select(x => new TireConditionCatalogDto(
                x.Id,
                x.CompanyId,
                x.ConditionCode,
                x.ConditionName,
                x.IsUsableInOperation,
                x.RequiresRetreadProcessing,
                x.IsScrapFinalState,
                x.Description
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireConditionCatalogDto>>.Success(list);
    }

    public async Task<Result<TireConditionCatalogDto>> CreateConditionCatalogAsync(CreateTireConditionCatalogDto dto, CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var entity = new TireConditionCatalog
        {
            CompanyId = companyId,
            ConditionCode = dto.ConditionCode.Trim().ToUpperInvariant(),
            ConditionName = dto.ConditionName,
            IsUsableInOperation = dto.IsUsableInOperation,
            RequiresRetreadProcessing = dto.RequiresRetreadProcessing,
            IsScrapFinalState = dto.IsScrapFinalState,
            Description = dto.Description
        };

        _dbContext.TireConditionCatalogs.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TireConditionCatalogDto>.Success(new TireConditionCatalogDto(
            entity.Id, entity.CompanyId, entity.ConditionCode, entity.ConditionName,
            entity.IsUsableInOperation, entity.RequiresRetreadProcessing, entity.IsScrapFinalState, entity.Description
        ));
    }

    public async Task<Result<IReadOnlyList<TireSizeSpecificationCatalogDto>>> GetSizesCatalogAsync(CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var list = await _dbContext.TireSizeSpecificationCatalogs
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.SizeCode)
            .Select(x => new TireSizeSpecificationCatalogDto(
                x.Id,
                x.CompanyId,
                x.SizeCode,
                x.NominalWidthMm,
                x.AspectRatioPercentage,
                x.RimDiameterInches,
                x.ConstructionType,
                x.LoadIndexSingleKg,
                x.LoadIndexDualKg,
                x.SpeedRating,
                x.RecommendedRimType,
                x.IsSmartWayStandardSize
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireSizeSpecificationCatalogDto>>.Success(list);
    }

    public async Task<Result<TireSizeSpecificationCatalogDto>> CreateSizeCatalogAsync(CreateTireSizeSpecificationCatalogDto dto, CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var entity = new TireSizeSpecificationCatalog
        {
            CompanyId = companyId,
            SizeCode = dto.SizeCode.Trim(),
            NominalWidthMm = dto.NominalWidthMm,
            AspectRatioPercentage = dto.AspectRatioPercentage,
            RimDiameterInches = dto.RimDiameterInches,
            ConstructionType = dto.ConstructionType,
            LoadIndexSingleKg = dto.LoadIndexSingleKg,
            LoadIndexDualKg = dto.LoadIndexDualKg,
            SpeedRating = dto.SpeedRating,
            RecommendedRimType = dto.RecommendedRimType,
            IsSmartWayStandardSize = dto.IsSmartWayStandardSize
        };

        _dbContext.TireSizeSpecificationCatalogs.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TireSizeSpecificationCatalogDto>.Success(new TireSizeSpecificationCatalogDto(
            entity.Id, entity.CompanyId, entity.SizeCode, entity.NominalWidthMm, entity.AspectRatioPercentage,
            entity.RimDiameterInches, entity.ConstructionType, entity.LoadIndexSingleKg, entity.LoadIndexDualKg,
            entity.SpeedRating, entity.RecommendedRimType, entity.IsSmartWayStandardSize
        ));
    }

    public async Task<Result<IReadOnlyList<TireDamageTypeCatalogDto>>> GetDamageTypesCatalogAsync(CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var list = await _dbContext.TireDamageTypeCatalogs
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.DamageCode)
            .Select(x => new TireDamageTypeCatalogDto(
                x.Id,
                x.CompanyId,
                x.DamageCode,
                x.DamageName,
                x.TireZoneAffected,
                x.SeverityGrade,
                x.RequiresImmediateDismount,
                x.InvalidatesCasingForRetread,
                x.StandardReferenceTmc
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireDamageTypeCatalogDto>>.Success(list);
    }

    public async Task<Result<TireDamageTypeCatalogDto>> CreateDamageTypeCatalogAsync(CreateTireDamageTypeCatalogDto dto, CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var entity = new TireDamageTypeCatalog
        {
            CompanyId = companyId,
            DamageCode = dto.DamageCode.Trim().ToUpperInvariant(),
            DamageName = dto.DamageName,
            TireZoneAffected = dto.TireZoneAffected,
            SeverityGrade = dto.SeverityGrade,
            RequiresImmediateDismount = dto.RequiresImmediateDismount,
            InvalidatesCasingForRetread = dto.InvalidatesCasingForRetread,
            StandardReferenceTmc = dto.StandardReferenceTmc
        };

        _dbContext.TireDamageTypeCatalogs.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TireDamageTypeCatalogDto>.Success(new TireDamageTypeCatalogDto(
            entity.Id, entity.CompanyId, entity.DamageCode, entity.DamageName, entity.TireZoneAffected,
            entity.SeverityGrade, entity.RequiresImmediateDismount, entity.InvalidatesCasingForRetread, entity.StandardReferenceTmc
        ));
    }

    public async Task<Result<IReadOnlyList<TireBrandModelCatalogDto>>> GetBrandsCatalogAsync(CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var list = await _dbContext.TireBrandModelCatalogs
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.BrandName).ThenBy(x => x.ModelName)
            .Select(x => new TireBrandModelCatalogDto(
                x.Id,
                x.CompanyId,
                x.BrandName,
                x.ModelName,
                x.TargetAxleApplication,
                x.OriginalTreadDepthMm,
                x.EstimatedLifespanOriginalKm,
                x.IsEpaSmartWayVerified,
                x.CountryOfOrigin
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireBrandModelCatalogDto>>.Success(list);
    }

    public async Task<Result<TireBrandModelCatalogDto>> CreateBrandCatalogAsync(CreateTireBrandModelCatalogDto dto, CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var entity = new TireBrandModelCatalog
        {
            CompanyId = companyId,
            BrandName = dto.BrandName.Trim(),
            ModelName = dto.ModelName.Trim(),
            TargetAxleApplication = dto.TargetAxleApplication,
            OriginalTreadDepthMm = dto.OriginalTreadDepthMm,
            EstimatedLifespanOriginalKm = dto.EstimatedLifespanOriginalKm,
            IsEpaSmartWayVerified = dto.IsEpaSmartWayVerified,
            CountryOfOrigin = dto.CountryOfOrigin
        };

        _dbContext.TireBrandModelCatalogs.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TireBrandModelCatalogDto>.Success(new TireBrandModelCatalogDto(
            entity.Id, entity.CompanyId, entity.BrandName, entity.ModelName, entity.TargetAxleApplication,
            entity.OriginalTreadDepthMm, entity.EstimatedLifespanOriginalKm, entity.IsEpaSmartWayVerified, entity.CountryOfOrigin
        ));
    }
}
