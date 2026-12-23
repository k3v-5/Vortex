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
    public async Task<Result<List<TireDamageDiagnosisDto>>> GetDamageDiagnosesAsync(string? tireCode, CancellationToken ct = default)
    {
        var query = _dbContext.TireDamageTechnicalDiagnoses
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(tireCode))
        {
            query = query.Where(x => x.TireCode == tireCode);
        }

        var list = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new TireDamageDiagnosisDto(
                x.Id,
                x.DiagnosisFolio,
                x.TireCode,
                x.UnitPlate,
                x.PositionCode,
                x.AffectedZone,
                x.DamageType,
                x.RootCause,
                x.TreadDepthAtDiagnosisMm,
                x.OdometerAtDiagnosis,
                x.TechnicalVerdict,
                x.ResidualCasqueValue,
                x.TechnicianUsername,
                x.DestructionCertificateFolio,
                x.SelloDigitalSha256,
                x.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<List<TireDamageDiagnosisDto>>.Success(list);
    }

    public async Task<Result<TireDamageDiagnosisDto>> CreateDamageDiagnosisAsync(CreateTireDamageDiagnosisDto dto, CancellationToken ct = default)
    {
        var validation = await _diagnosisValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return Result<TireDamageDiagnosisDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var count = await _dbContext.TireDamageTechnicalDiagnoses.CountAsync(ct);
        var folio = $"DIAG-LL-{DateTime.UtcNow:yyyy}-{(count + 1):D5}";

        var policy = _tenantPolicyProvider.GetPolicy<ITireLifecycleTelemetryPolicy>(CurrentCompanyId);
        var seal = policy.GenerateTireDigitalSeal(
            dto.TireCode,
            dto.UnitPlate,
            dto.PositionCode,
            dto.TreadDepthAtDiagnosisMm,
            0m,
            dto.TechnicianUsername,
            CurrentCompanyId);

        var tire = await _dbContext.TireTechnicalSpecifications
            .FirstOrDefaultAsync(x => x.TireCode == dto.TireCode && !x.IsDeleted, ct);

        if (tire != null)
        {
            if (dto.TechnicalVerdict.Equals("DESECHO_TOTAL", StringComparison.OrdinalIgnoreCase))
            {
                tire.ConditionStatus = "DESECHO";
                tire.IsCurrentlyMounted = false;
                tire.CurrentUnitPlate = null;
                tire.CurrentPositionCode = null;
            }
            else if (dto.TechnicalVerdict.Equals("CASCO_APTO_RENOVADO", StringComparison.OrdinalIgnoreCase))
            {
                tire.ConditionStatus = "CASCO_RESERVADO";
                tire.IsCurrentlyMounted = false;
                tire.CurrentUnitPlate = null;
                tire.CurrentPositionCode = null;
            }
        }

        var entity = new TireDamageTechnicalDiagnosis
        {
            CompanyId = CurrentCompanyId,
            DiagnosisFolio = folio,
            TireTechnicalSpecificationId = tire?.Id ?? 0,
            TireCode = dto.TireCode.Trim().ToUpperInvariant(),
            UnitPlate = dto.UnitPlate.Trim().ToUpperInvariant(),
            PositionCode = dto.PositionCode.Trim().ToUpperInvariant(),
            AffectedZone = dto.AffectedZone.Trim().ToUpperInvariant(),
            DamageType = dto.DamageType.Trim().ToUpperInvariant(),
            RootCause = dto.RootCause.Trim().ToUpperInvariant(),
            TreadDepthAtDiagnosisMm = dto.TreadDepthAtDiagnosisMm,
            OdometerAtDiagnosis = dto.OdometerAtDiagnosis,
            TechnicalVerdict = dto.TechnicalVerdict.Trim().ToUpperInvariant(),
            ResidualCasqueValue = dto.ResidualCasqueValue,
            TechnicianUsername = dto.TechnicianUsername.Trim(),
            DestructionCertificateFolio = dto.DestructionCertificateFolio,
            SelloDigitalSha256 = seal
        };

        _dbContext.TireDamageTechnicalDiagnoses.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TireDamageDiagnosisDto>.Success(new TireDamageDiagnosisDto(
            entity.Id,
            entity.DiagnosisFolio,
            entity.TireCode,
            entity.UnitPlate,
            entity.PositionCode,
            entity.AffectedZone,
            entity.DamageType,
            entity.RootCause,
            entity.TreadDepthAtDiagnosisMm,
            entity.OdometerAtDiagnosis,
            entity.TechnicalVerdict,
            entity.ResidualCasqueValue,
            entity.TechnicianUsername,
            entity.DestructionCertificateFolio,
            entity.SelloDigitalSha256,
            entity.CreatedAtUtc));
    }

    public async Task<Result<List<TireRoadsideEmergencyServiceDto>>> GetRoadsideEmergencyServicesAsync(string? unitPlate, CancellationToken ct = default)
    {
        var query = _dbContext.TireRoadsideEmergencyServices
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(unitPlate))
        {
            query = query.Where(x => x.UnitPlate == unitPlate);
        }

        var list = await query
            .OrderByDescending(x => x.ServiceDateUtc)
            .Select(x => new TireRoadsideEmergencyServiceDto(
                x.Id,
                x.ServiceFolio,
                x.TireCode,
                x.UnitPlate,
                x.PositionCode,
                x.RouteLocation,
                x.RepairType,
                x.ServiceProviderName,
                x.ProviderInvoiceOrTicket,
                x.ServiceCost,
                x.OdometerAtService,
                x.PressureBeforePsi,
                x.PressureAfterPsi,
                x.ServiceDateUtc,
                x.DriverLicenseNumber,
                x.AuthorizedByUsername,
                x.SelloDigitalSha256))
            .ToListAsync(ct);

        return Result<List<TireRoadsideEmergencyServiceDto>>.Success(list);
    }

    public async Task<Result<TireRoadsideEmergencyServiceDto>> CreateRoadsideEmergencyServiceAsync(CreateRoadsideEmergencyServiceDto dto, CancellationToken ct = default)
    {
        var validation = await _roadsideValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return Result<TireRoadsideEmergencyServiceDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var count = await _dbContext.TireRoadsideEmergencyServices.CountAsync(ct);
        var folio = $"TAL-{DateTime.UtcNow:yyyy}-{(count + 1):D5}";

        var policy = _tenantPolicyProvider.GetPolicy<ITireLifecycleTelemetryPolicy>(CurrentCompanyId);
        var seal = policy.GenerateTireDigitalSeal(
            dto.TireCode,
            dto.UnitPlate,
            dto.PositionCode,
            0m,
            dto.PressureAfterPsi,
            dto.AuthorizedByUsername,
            CurrentCompanyId);

        var entity = new TireRoadsideEmergencyService
        {
            CompanyId = CurrentCompanyId,
            ServiceFolio = folio,
            TireCode = dto.TireCode.Trim().ToUpperInvariant(),
            UnitPlate = dto.UnitPlate.Trim().ToUpperInvariant(),
            PositionCode = dto.PositionCode.Trim().ToUpperInvariant(),
            RouteLocation = dto.RouteLocation.Trim(),
            RepairType = dto.RepairType.Trim().ToUpperInvariant(),
            ServiceProviderName = dto.ServiceProviderName.Trim(),
            ProviderInvoiceOrTicket = dto.ProviderInvoiceOrTicket?.Trim(),
            ServiceCost = dto.ServiceCost,
            OdometerAtService = dto.OdometerAtService,
            PressureBeforePsi = dto.PressureBeforePsi,
            PressureAfterPsi = dto.PressureAfterPsi,
            ServiceDateUtc = DateTime.UtcNow,
            DriverLicenseNumber = dto.DriverLicenseNumber.Trim(),
            AuthorizedByUsername = dto.AuthorizedByUsername.Trim(),
            SelloDigitalSha256 = seal
        };

        _dbContext.TireRoadsideEmergencyServices.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TireRoadsideEmergencyServiceDto>.Success(new TireRoadsideEmergencyServiceDto(
            entity.Id,
            entity.ServiceFolio,
            entity.TireCode,
            entity.UnitPlate,
            entity.PositionCode,
            entity.RouteLocation,
            entity.RepairType,
            entity.ServiceProviderName,
            entity.ProviderInvoiceOrTicket,
            entity.ServiceCost,
            entity.OdometerAtService,
            entity.PressureBeforePsi,
            entity.PressureAfterPsi,
            entity.ServiceDateUtc,
            entity.DriverLicenseNumber,
            entity.AuthorizedByUsername,
            entity.SelloDigitalSha256));
    }

    public async Task<Result<List<TireRetreadBatchItemDto>>> GetRetreadBatchItemsAsync(string? batchFolio, CancellationToken ct = default)
    {
        var query = _dbContext.TireRetreadBatchItems
            .AsNoTracking()
            .Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(batchFolio))
        {
            query = query.Where(x => x.BatchFolio == batchFolio);
        }

        var list = await query
            .OrderByDescending(x => x.SentDateUtc)
            .Select(x => new TireRetreadBatchItemDto(
                x.Id,
                x.BatchFolio,
                x.TireCode,
                x.DotCode,
                x.OriginalBrand,
                x.SizeSpecification,
                x.RetreadCycleNumber,
                x.RetreadPlantName,
                x.AppliedTreadPattern,
                x.AppliedTreadDepthMm,
                x.RetreadUnitCost,
                x.CasingAcceptanceVerdict,
                x.RejectionReason,
                x.Status,
                x.SentDateUtc,
                x.ReceivedDateUtc,
                x.PlantWarrantyCertificate,
                x.SelloDigitalSha256))
            .ToListAsync(ct);

        return Result<List<TireRetreadBatchItemDto>>.Success(list);
    }

    public async Task<Result<TireRetreadBatchItemDto>> CreateRetreadBatchItemAsync(CreateRetreadBatchItemDto dto, CancellationToken ct = default)
    {
        var validation = await _retreadValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return Result<TireRetreadBatchItemDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var policy = _tenantPolicyProvider.GetPolicy<ITireLifecycleTelemetryPolicy>(CurrentCompanyId);
        var eligibility = policy.EvaluateRetreadEligibility(
            dto.RetreadCycleNumber - 1,
            3,
            dto.CasingAcceptanceVerdict);

        if (eligibility.StartsWith("RECHAZADO", StringComparison.OrdinalIgnoreCase))
        {
            return Result<TireRetreadBatchItemDto>.Failure(eligibility);
        }

        var policySeal = policy.GenerateTireDigitalSeal(
            dto.TireCode,
            "PLANTA_RENOVADO",
            dto.BatchFolio,
            dto.AppliedTreadDepthMm,
            0m,
            dto.RetreadPlantName,
            CurrentCompanyId);

        var tire = await _dbContext.TireTechnicalSpecifications
            .FirstOrDefaultAsync(x => x.TireCode == dto.TireCode && !x.IsDeleted, ct);

        if (tire != null)
        {
            tire.ConditionStatus = $"RENOVADA_{dto.RetreadCycleNumber}";
            tire.IsCurrentlyMounted = false;
            tire.CurrentUnitPlate = null;
            tire.CurrentPositionCode = null;
            tire.CurrentTreadDepthMm = dto.AppliedTreadDepthMm;
            tire.PurchaseCost += dto.RetreadUnitCost;
            if (tire.TotalAccumulatedKm > 0)
            {
                tire.CostPerKm = Math.Round(tire.PurchaseCost / tire.TotalAccumulatedKm, 4);
            }
        }

        var entity = new TireRetreadBatchItem
        {
            CompanyId = CurrentCompanyId,
            BatchFolio = dto.BatchFolio.Trim().ToUpperInvariant(),
            TireCode = dto.TireCode.Trim().ToUpperInvariant(),
            DotCode = dto.DotCode.Trim().ToUpperInvariant(),
            OriginalBrand = dto.OriginalBrand.Trim(),
            SizeSpecification = dto.SizeSpecification.Trim(),
            RetreadCycleNumber = dto.RetreadCycleNumber,
            RetreadPlantName = dto.RetreadPlantName.Trim(),
            AppliedTreadPattern = dto.AppliedTreadPattern.Trim().ToUpperInvariant(),
            AppliedTreadDepthMm = dto.AppliedTreadDepthMm,
            RetreadUnitCost = dto.RetreadUnitCost,
            CasingAcceptanceVerdict = dto.CasingAcceptanceVerdict.Trim().ToUpperInvariant(),
            RejectionReason = dto.RejectionReason?.Trim(),
            Status = "EN_PLANTA",
            SentDateUtc = DateTime.UtcNow,
            SelloDigitalSha256 = policySeal
        };

        _dbContext.TireRetreadBatchItems.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TireRetreadBatchItemDto>.Success(new TireRetreadBatchItemDto(
            entity.Id,
            entity.BatchFolio,
            entity.TireCode,
            entity.DotCode,
            entity.OriginalBrand,
            entity.SizeSpecification,
            entity.RetreadCycleNumber,
            entity.RetreadPlantName,
            entity.AppliedTreadPattern,
            entity.AppliedTreadDepthMm,
            entity.RetreadUnitCost,
            entity.CasingAcceptanceVerdict,
            entity.RejectionReason,
            entity.Status,
            entity.SentDateUtc,
            entity.ReceivedDateUtc,
            entity.PlantWarrantyCertificate,
            entity.SelloDigitalSha256));
    }
}
