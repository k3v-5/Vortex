using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.FixedAssetsAndTires.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class FixedAssetAndTireService
{
    public async Task<Result<List<TireAssetDto>>> GetTiresAsync(int companyId, string? conditionStatus = null, CancellationToken ct = default)
    {
        var query = _dbContext.TireAssets
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(conditionStatus))
            query = query.Where(x => x.ConditionStatus == conditionStatus);

        var list = await query
            .OrderByDescending(x => x.Id)
            .Select(x => MapToTireDto(x))
            .ToListAsync(ct);

        return Result<List<TireAssetDto>>.Success(list);
    }

    public async Task<Result<TireAssetDto>> GetTireByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _dbContext.TireAssets
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity == null)
            return Result<TireAssetDto>.Failure("Neumático no encontrado.");

        return Result<TireAssetDto>.Success(MapToTireDto(entity));
    }

    public async Task<Result<TireAssetDto>> CreateTireAsync(CreateTireAssetRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.TireCode))
            return Result<TireAssetDto>.Failure("El código del neumático es requerido.");

        if (string.IsNullOrWhiteSpace(request.SerialNumber))
            return Result<TireAssetDto>.Failure("El número de serie o DOT es requerido.");

        var entity = new TireAsset
        {
            CompanyId = request.CompanyId,
            TireCode = request.TireCode.Trim().ToUpperInvariant(),
            SerialNumber = request.SerialNumber.Trim().ToUpperInvariant(),
            Brand = request.Brand.Trim().ToUpperInvariant(),
            Model = request.Model.Trim().ToUpperInvariant(),
            Size = request.Size.Trim().ToUpperInvariant(),
            TireType = request.TireType?.Trim().ToUpperInvariant() ?? "NUEVA",
            PurchaseDateUtc = request.PurchaseDateUtc,
            PurchaseCost = request.PurchaseCost,
            OriginalTreadDepthMm = request.OriginalTreadDepthMm,
            CurrentTreadDepthMm = request.OriginalTreadDepthMm,
            RetreadCount = 0,
            MaxAllowedRetreads = 2,
            AxlePosition = "DESMONTADA_ALMACEN",
            IsSteerAxle = false,
            ConditionStatus = "EXCELENTE",
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.TireAssets.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TireAssetDto>.Success(MapToTireDto(entity));
    }

    public async Task<Result<TireInspectionDto>> InspectTireAsync(InspectTireRequest request, CancellationToken ct = default)
    {
        var tire = await _dbContext.TireAssets
            .FirstOrDefaultAsync(x => x.Id == request.TireAssetId, ct);

        if (tire == null)
            return Result<TireInspectionDto>.Failure("Neumático no encontrado.");

        var policy = _policyProvider.GetPolicy<IFixedAssetAndTirePolicy>(tire.CompanyId);
        var eval = policy.EvaluateTireSafety(request.MeasuredTreadDepthMm, tire.AxlePosition, tire.RetreadCount, tire.IsSteerAxle);

        tire.CurrentTreadDepthMm = request.MeasuredTreadDepthMm;
        tire.LastInspectionDateUtc = request.InspectionDateUtc;
        tire.ConditionStatus = eval.SafetyStatus;

        var inspection = new TireInspection
        {
            CompanyId = tire.CompanyId,
            TireAssetId = tire.Id,
            InspectionDateUtc = request.InspectionDateUtc,
            InspectorName = request.InspectorName.Trim(),
            MeasuredTreadDepthMm = request.MeasuredTreadDepthMm,
            MeasuredPressurePsi = request.MeasuredPressurePsi,
            WearPattern = request.WearPattern?.Trim().ToUpperInvariant() ?? "UNIFORME",
            HasDamage = request.HasDamage,
            DamageDescription = request.DamageDescription?.Trim() ?? string.Empty,
            ActionRecommended = request.ActionRecommended?.Trim() ?? "CONTINUAR_OPERACION",
            TechnicalDiagnosis = eval.Message,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.TireInspections.Add(inspection);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new TireInspectionDto(
            inspection.Id,
            inspection.CompanyId,
            inspection.TireAssetId,
            inspection.InspectionDateUtc,
            inspection.InspectorName,
            inspection.MeasuredTreadDepthMm,
            inspection.MeasuredPressurePsi,
            inspection.WearPattern,
            inspection.HasDamage,
            inspection.DamageDescription,
            inspection.ActionRecommended,
            inspection.TechnicalDiagnosis,
            inspection.CreatedAtUtc
        );

        return Result<TireInspectionDto>.Success(dto);
    }

    public async Task<Result<TireAssetDto>> MountTireAsync(MountTireRequest request, CancellationToken ct = default)
    {
        var tire = await _dbContext.TireAssets
            .FirstOrDefaultAsync(x => x.Id == request.TireAssetId, ct);

        if (tire == null)
            return Result<TireAssetDto>.Failure("Neumático no encontrado.");

        var policy = _policyProvider.GetPolicy<IFixedAssetAndTirePolicy>(tire.CompanyId);
        var eligibility = policy.ValidateTireMounting(request.AxlePosition, request.IsSteerAxle, tire.RetreadCount, tire.TireType);

        if (!eligibility.IsAllowed)
            return Result<TireAssetDto>.Failure(eligibility.Reason);

        tire.CurrentUnitId = request.UnitId;
        tire.CurrentUnitNumber = request.UnitNumber.Trim();
        tire.AxlePosition = request.AxlePosition.Trim().ToUpperInvariant();
        tire.IsSteerAxle = request.IsSteerAxle;
        tire.InstallationOdometerKm = request.InstallationOdometerKm;
        tire.CurrentOdometerKm = request.InstallationOdometerKm;

        await _dbContext.SaveChangesAsync(ct);

        return Result<TireAssetDto>.Success(MapToTireDto(tire));
    }

    public async Task<Result<TireRetreadLogDto>> RetreadTireAsync(RetreadTireRequest request, CancellationToken ct = default)
    {
        var tire = await _dbContext.TireAssets
            .FirstOrDefaultAsync(x => x.Id == request.TireAssetId, ct);

        if (tire == null)
            return Result<TireRetreadLogDto>.Failure("Neumático no encontrado.");

        if (tire.RetreadCount >= tire.MaxAllowedRetreads)
            return Result<TireRetreadLogDto>.Failure($"Límite alcanzado: El neumático ya cuenta con {tire.RetreadCount} renovados (máximo {tire.MaxAllowedRetreads}).");

        if (!request.CascoInspectionPassed)
            return Result<TireRetreadLogDto>.Failure("Rechazado: El casco no aprobó el dictamen técnico de inspección para renovado.");

        var retread = new TireRetreadLog
        {
            CompanyId = tire.CompanyId,
            TireAssetId = tire.Id,
            RetreadDateUtc = request.RetreadDateUtc,
            RetreadCycleNumber = tire.RetreadCount + 1,
            RetreadProviderId = request.RetreadProviderId,
            RetreadProviderName = request.RetreadProviderName?.Trim() ?? "PROVEEDOR_VULCANIZADO",
            TreadBandModel = request.TreadBandModel?.Trim() ?? "BANDA_ESTANDAR",
            InitialTreadDepthMm = request.InitialTreadDepthMm,
            RetreadCost = request.RetreadCost,
            CascoInspectionPassed = true,
            WarrantyMonths = request.WarrantyMonths,
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow
        };

        tire.RetreadCount++;
        tire.TireType = "RENOVADA";
        tire.OriginalTreadDepthMm = request.InitialTreadDepthMm;
        tire.CurrentTreadDepthMm = request.InitialTreadDepthMm;
        tire.ConditionStatus = "BUENA";
        tire.AxlePosition = "DESMONTADA_ALMACEN";
        tire.CurrentUnitId = null;
        tire.CurrentUnitNumber = string.Empty;
        tire.IsSteerAxle = false;

        _dbContext.TireRetreadLogs.Add(retread);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new TireRetreadLogDto(
            retread.Id,
            retread.CompanyId,
            retread.TireAssetId,
            retread.RetreadDateUtc,
            retread.RetreadCycleNumber,
            retread.RetreadProviderId,
            retread.RetreadProviderName,
            retread.TreadBandModel,
            retread.InitialTreadDepthMm,
            retread.RetreadCost,
            retread.CascoInspectionPassed,
            retread.WarrantyMonths,
            retread.Notes,
            retread.CreatedAtUtc
        );

        return Result<TireRetreadLogDto>.Success(dto);
    }

    public async Task<Result<List<VehicleInsurancePolicyDto>>> GetInsurancePoliciesAsync(int companyId, CancellationToken ct = default)
    {
        var policies = await _dbContext.VehicleInsurancePolicies
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId)
            .OrderByDescending(x => x.Id)
            .ToListAsync(ct);

        var policyService = _policyProvider.GetPolicy<IFixedAssetAndTirePolicy>(companyId);
        var now = DateTime.UtcNow;

        var dtos = policies.Select(p =>
        {
            var eval = policyService.EvaluateInsurancePolicyValidity(p.EffectiveEndDateUtc, now);
            var status = eval.IsValid ? (eval.NeedsRenewalAlert ? "POR_VENCER" : "VIGENTE") : "VENCIDA";

            return new VehicleInsurancePolicyDto(
                p.Id,
                p.CompanyId,
                p.InsuranceCompanyName,
                p.PolicyNumber,
                p.EndorsementNumber,
                p.UnitId,
                p.UnitNumber,
                p.CoverageType,
                p.EffectiveStartDateUtc,
                p.EffectiveEndDateUtc,
                p.InsuredAmount,
                p.NetPremium,
                p.MaterialDamageDeductiblePercentage,
                p.TotalTheftDeductiblePercentage,
                p.IncludesTowingAndRoadsideAssistance,
                status,
                p.BrokerContact,
                p.EmergencyPhone,
                p.Notes,
                eval.DaysUntilExpiration,
                eval.AlertLevel,
                p.CreatedAtUtc
            );
        }).ToList();

        return Result<List<VehicleInsurancePolicyDto>>.Success(dtos);
    }

    public async Task<Result<VehicleInsurancePolicyDto>> CreateInsurancePolicyAsync(CreateVehicleInsurancePolicyRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.PolicyNumber))
            return Result<VehicleInsurancePolicyDto>.Failure("El número de póliza es requerido.");

        if (string.IsNullOrWhiteSpace(request.InsuranceCompanyName))
            return Result<VehicleInsurancePolicyDto>.Failure("El nombre de la aseguradora es requerido.");

        var policyService = _policyProvider.GetPolicy<IFixedAssetAndTirePolicy>(request.CompanyId);
        var now = DateTime.UtcNow;
        var eval = policyService.EvaluateInsurancePolicyValidity(request.EffectiveEndDateUtc, now);
        var status = eval.IsValid ? (eval.NeedsRenewalAlert ? "POR_VENCER" : "VIGENTE") : "VENCIDA";

        var entity = new VehicleInsurancePolicy
        {
            CompanyId = request.CompanyId,
            InsuranceCompanyName = request.InsuranceCompanyName.Trim().ToUpperInvariant(),
            PolicyNumber = request.PolicyNumber.Trim().ToUpperInvariant(),
            EndorsementNumber = request.EndorsementNumber?.Trim().ToUpperInvariant() ?? "000",
            UnitId = request.UnitId,
            UnitNumber = request.UnitNumber?.Trim() ?? string.Empty,
            CoverageType = request.CoverageType?.Trim().ToUpperInvariant() ?? "AMPLIA",
            EffectiveStartDateUtc = request.EffectiveStartDateUtc,
            EffectiveEndDateUtc = request.EffectiveEndDateUtc,
            InsuredAmount = request.InsuredAmount,
            NetPremium = request.NetPremium,
            MaterialDamageDeductiblePercentage = request.MaterialDamageDeductiblePercentage,
            TotalTheftDeductiblePercentage = request.TotalTheftDeductiblePercentage,
            IncludesTowingAndRoadsideAssistance = request.IncludesTowingAndRoadsideAssistance,
            PolicyStatus = status,
            BrokerContact = request.BrokerContact?.Trim() ?? string.Empty,
            EmergencyPhone = request.EmergencyPhone?.Trim() ?? string.Empty,
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.VehicleInsurancePolicies.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new VehicleInsurancePolicyDto(
            entity.Id,
            entity.CompanyId,
            entity.InsuranceCompanyName,
            entity.PolicyNumber,
            entity.EndorsementNumber,
            entity.UnitId,
            entity.UnitNumber,
            entity.CoverageType,
            entity.EffectiveStartDateUtc,
            entity.EffectiveEndDateUtc,
            entity.InsuredAmount,
            entity.NetPremium,
            entity.MaterialDamageDeductiblePercentage,
            entity.TotalTheftDeductiblePercentage,
            entity.IncludesTowingAndRoadsideAssistance,
            entity.PolicyStatus,
            entity.BrokerContact,
            entity.EmergencyPhone,
            entity.Notes,
            eval.DaysUntilExpiration,
            eval.AlertLevel,
            entity.CreatedAtUtc
        );

        return Result<VehicleInsurancePolicyDto>.Success(dto);
    }

    private static TireAssetDto MapToTireDto(TireAsset x)
    {
        return new TireAssetDto(
            x.Id,
            x.CompanyId,
            x.TireCode,
            x.SerialNumber,
            x.Brand,
            x.Model,
            x.Size,
            x.TireType,
            x.PurchaseDateUtc,
            x.PurchaseCost,
            x.OriginalTreadDepthMm,
            x.CurrentTreadDepthMm,
            x.RetreadCount,
            x.MaxAllowedRetreads,
            x.CurrentUnitId,
            x.CurrentUnitNumber,
            x.AxlePosition,
            x.IsSteerAxle,
            x.InstallationOdometerKm,
            x.CurrentOdometerKm,
            x.TotalAccumulatedKm,
            x.CostPerKilometer,
            x.ConditionStatus,
            x.LastInspectionDateUtc,
            x.Notes,
            x.CreatedAtUtc
        );
    }
}
