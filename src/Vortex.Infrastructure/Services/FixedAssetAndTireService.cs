using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.FixedAssetsAndTires.DTOs;
using Vortex.Application.Features.FixedAssetsAndTires.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class FixedAssetAndTireService : IFixedAssetAndTireService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;

    public FixedAssetAndTireService(VortexDbContext dbContext, ITenantPolicyProvider policyProvider)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
    }

    public async Task<Result<List<FixedAssetDto>>> GetAssetsAsync(int companyId, string? assetType = null, CancellationToken ct = default)
    {
        var query = _dbContext.FixedAssets
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(assetType))
            query = query.Where(x => x.AssetType == assetType);

        var list = await query
            .OrderByDescending(x => x.Id)
            .Select(x => MapToAssetDto(x))
            .ToListAsync(ct);

        return Result<List<FixedAssetDto>>.Success(list);
    }

    public async Task<Result<FixedAssetDto>> GetAssetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _dbContext.FixedAssets
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity == null)
            return Result<FixedAssetDto>.Failure("Activo fijo no encontrado.");

        return Result<FixedAssetDto>.Success(MapToAssetDto(entity));
    }

    public async Task<Result<FixedAssetDto>> CreateAssetAsync(CreateFixedAssetRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.AssetCode))
            return Result<FixedAssetDto>.Failure("El código del activo es requerido.");

        if (request.OriginalAcquisitionCost <= 0)
            return Result<FixedAssetDto>.Failure("El monto original de adquisición (MOI) debe ser mayor a 0.");

        var policy = _policyProvider.GetPolicy<IFixedAssetAndTirePolicy>(request.CompanyId);
        var annualRate = policy.GetAnnualDepreciationRate(request.AssetType);
        var usefulLifeMonths = annualRate > 0 ? (int)Math.Round((100m / annualRate) * 12m) : 60;

        var entity = new FixedAsset
        {
            CompanyId = request.CompanyId,
            AssetCode = request.AssetCode.Trim().ToUpperInvariant(),
            Description = request.Description.Trim(),
            AssetType = request.AssetType.Trim().ToUpperInvariant(),
            AcquisitionDateUtc = request.AcquisitionDateUtc,
            OriginalAcquisitionCost = request.OriginalAcquisitionCost,
            ResidualValue = request.ResidualValue,
            AnnualDepreciationRate = annualRate,
            DepreciationMethod = "LINEA_RECTA",
            AccumulatedDepreciation = 0m,
            CurrentBookValue = request.OriginalAcquisitionCost,
            UsefulLifeMonths = usefulLifeMonths,
            DepreciatedMonths = 0,
            SerialOrVin = request.SerialOrVin?.Trim() ?? string.Empty,
            AssociatedUnitId = request.AssociatedUnitId,
            AssociatedUnitNumber = request.AssociatedUnitNumber?.Trim() ?? string.Empty,
            CostCenter = request.CostCenter?.Trim() ?? string.Empty,
            PhysicalLocation = request.PhysicalLocation?.Trim() ?? string.Empty,
            Status = "ACTIVO",
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.FixedAssets.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<FixedAssetDto>.Success(MapToAssetDto(entity));
    }

    public async Task<Result<FixedAssetDepreciationDto>> GenerateMonthlyDepreciationAsync(GenerateDepreciationRequest request, CancellationToken ct = default)
    {
        var asset = await _dbContext.FixedAssets
            .FirstOrDefaultAsync(x => x.Id == request.FixedAssetId, ct);

        if (asset == null)
            return Result<FixedAssetDepreciationDto>.Failure("Activo fijo no encontrado.");

        var policy = _policyProvider.GetPolicy<IFixedAssetAndTirePolicy>(asset.CompanyId);
        var calc = policy.CalculateMonthlyDepreciation(
            asset.OriginalAcquisitionCost,
            asset.ResidualValue,
            asset.AccumulatedDepreciation,
            asset.AssetType);

        if (calc.MonthlyDepreciationAmount <= 0 && asset.AccumulatedDepreciation >= (asset.OriginalAcquisitionCost - asset.ResidualValue))
        {
            asset.Status = "DEPRECIADO_TOTAL";
            await _dbContext.SaveChangesAsync(ct);
            return Result<FixedAssetDepreciationDto>.Failure("El activo ya se encuentra totalmente depreciado según valor de rescate.");
        }

        var priorBookValue = asset.CurrentBookValue;
        asset.AccumulatedDepreciation = calc.NewAccumulatedDepreciation;
        asset.CurrentBookValue = calc.NewCurrentBookValue;
        asset.DepreciatedMonths++;
        if (calc.IsFullyDepreciated)
            asset.Status = "DEPRECIADO_TOTAL";

        var depreciation = new FixedAssetDepreciation
        {
            CompanyId = asset.CompanyId,
            FixedAssetId = asset.Id,
            FiscalYear = request.FiscalYear,
            FiscalPeriodMonth = request.FiscalPeriodMonth,
            CalculationDateUtc = DateTime.UtcNow,
            DepreciatedAmount = calc.MonthlyDepreciationAmount,
            PriorBookValue = priorBookValue,
            NewBookValue = calc.NewCurrentBookValue,
            AppliedRatePercentage = Math.Round(calc.AnnualRatePercentage / 12m, 4),
            AccountingDebitAccount = "5102-001",
            AccountingCreditAccount = "1209-001",
            Status = "CONTABILIZADO",
            Notes = request.Notes?.Trim() ?? $"Depreciación mensual periodo {request.FiscalPeriodMonth}/{request.FiscalYear}"
        };

        _dbContext.FixedAssetDepreciations.Add(depreciation);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new FixedAssetDepreciationDto(
            depreciation.Id,
            depreciation.CompanyId,
            depreciation.FixedAssetId,
            depreciation.FiscalYear,
            depreciation.FiscalPeriodMonth,
            depreciation.CalculationDateUtc,
            depreciation.DepreciatedAmount,
            depreciation.PriorBookValue,
            depreciation.NewBookValue,
            depreciation.AppliedRatePercentage,
            depreciation.AccountingDebitAccount,
            depreciation.AccountingCreditAccount,
            depreciation.Status,
            depreciation.Notes
        );

        return Result<FixedAssetDepreciationDto>.Success(dto);
    }

    public async Task<Result<FixedAssetAndTireDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default)
    {
        var totalAssets = await _dbContext.FixedAssets
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId)
            .CountAsync(ct);

        var moiSum = await _dbContext.FixedAssets
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId)
            .SumAsync(x => (decimal?)x.OriginalAcquisitionCost, ct) ?? 0m;

        var bookValueSum = await _dbContext.FixedAssets
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId)
            .SumAsync(x => (decimal?)x.CurrentBookValue, ct) ?? 0m;

        var totalTires = await _dbContext.TireAssets
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId)
            .CountAsync(ct);

        var alertTires = await _dbContext.TireAssets
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.ConditionStatus == "ALERTA_ROTACION_PREVENTIVA")
            .CountAsync(ct);

        var criticalTires = await _dbContext.TireAssets
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && (x.ConditionStatus == "RETIRO_OBLIGATORIO_DESGASTE" || x.ConditionStatus == "FUERA_DE_PARAMETRO_RENOVADOS"))
            .CountAsync(ct);

        var insuranceList = await GetInsurancePoliciesAsync(companyId, ct);
        var policies = insuranceList.IsSuccess ? insuranceList.Value : new List<VehicleInsurancePolicyDto>();

        var expiringCount = policies.Count(p => p.PolicyStatus == "POR_VENCER");
        var expiredCount = policies.Count(p => p.PolicyStatus == "VENCIDA");

        var summary = new FixedAssetAndTireDashboardSummaryDto(
            totalAssets,
            moiSum,
            bookValueSum,
            totalTires,
            alertTires,
            criticalTires,
            policies.Count,
            expiringCount,
            expiredCount
        );

        return Result<FixedAssetAndTireDashboardSummaryDto>.Success(summary);
    }

    private static FixedAssetDto MapToAssetDto(FixedAsset x)
    {
        return new FixedAssetDto(
            x.Id,
            x.CompanyId,
            x.AssetCode,
            x.Description,
            x.AssetType,
            x.AcquisitionDateUtc,
            x.OriginalAcquisitionCost,
            x.ResidualValue,
            x.AnnualDepreciationRate,
            x.DepreciationMethod,
            x.AccumulatedDepreciation,
            x.CurrentBookValue,
            x.UsefulLifeMonths,
            x.DepreciatedMonths,
            x.SerialOrVin,
            x.AssociatedUnitId,
            x.AssociatedUnitNumber,
            x.CostCenter,
            x.PhysicalLocation,
            x.Status,
            x.Notes,
            x.CreatedAtUtc
        );
    }
}
