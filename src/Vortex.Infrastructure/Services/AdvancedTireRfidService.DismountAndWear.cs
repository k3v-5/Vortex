using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class AdvancedTireRfidService
{
    public async Task<Result<IReadOnlyList<TireDismountRecordDto>>> GetDismountRecordsAsync(CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var list = await _dbContext.TireDismountAndScrapRecords
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.DismountDateUtc)
            .Select(x => new TireDismountRecordDto(
                x.Id,
                x.CompanyId,
                x.DismountFolio,
                x.TireAssetId,
                x.TireCode,
                x.UnitId,
                x.UnitEconomicNumber,
                x.PositionCode,
                x.AxleNumber,
                x.DismountDateUtc,
                x.DismountOdometerKm,
                x.DismountTreadDepthMm,
                x.DismountReason,
                x.DismountedByTechnician,
                x.DispositionDestination,
                x.ScrapAuthorizationSupervisor,
                x.ScrapDisposalCertificateFolio,
                x.ScrapSalvageCreditAmount,
                x.DiagnosticNotes
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireDismountRecordDto>>.Success(list);
    }

    public async Task<Result<TireDismountRecordDto>> CreateDismountRecordAsync(CreateTireDismountRecordDto dto, CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var folio = $"DES-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";

        var record = new TireDismountAndScrapRecord
        {
            CompanyId = companyId,
            DismountFolio = folio,
            TireAssetId = dto.TireAssetId,
            TireCode = dto.TireCode,
            UnitId = dto.UnitId,
            UnitEconomicNumber = dto.UnitEconomicNumber,
            PositionCode = dto.PositionCode,
            AxleNumber = dto.AxleNumber,
            DismountDateUtc = DateTime.UtcNow,
            DismountOdometerKm = dto.DismountOdometerKm,
            DismountTreadDepthMm = dto.DismountTreadDepthMm,
            DismountReason = dto.DismountReason,
            DismountedByTechnician = dto.DismountedByTechnician,
            DispositionDestination = dto.DispositionDestination,
            ScrapAuthorizationSupervisor = dto.ScrapAuthorizationSupervisor,
            ScrapDisposalCertificateFolio = dto.ScrapDisposalCertificateFolio,
            ScrapSalvageCreditAmount = dto.ScrapSalvageCreditAmount,
            DiagnosticNotes = dto.DiagnosticNotes,
            CreatedBy = dto.DismountedByTechnician
        };

        _dbContext.TireDismountAndScrapRecords.Add(record);

        var tireAsset = await _dbContext.VehicleTireAssets
            .FirstOrDefaultAsync(x => x.Id == dto.TireAssetId && x.CompanyId == companyId, ct);

        if (tireAsset != null)
        {
            tireAsset.CurrentTreadDepthMm = dto.DismountTreadDepthMm;
            tireAsset.CurrentUnitId = null;
            tireAsset.CurrentUnitEconomicNumber = null;
            tireAsset.CurrentPositionCode = null;
            tireAsset.CurrentAxleNumber = null;
            tireAsset.Status = dto.DispositionDestination switch
            {
                "ENVIO_A_RENOVADO" => "EN_RENOVADO",
                "SCRAP_DESECHO_DEFINITIVO" => "DESECHO_RECHAZADO",
                _ => "STOCK_ALMACEN"
            };
            tireAsset.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Desmontaje de neumático registrado con folio {Folio} para unidad {Unit} destino {Dest}",
            folio, dto.UnitEconomicNumber, dto.DispositionDestination);

        var resultDto = new TireDismountRecordDto(
            record.Id,
            record.CompanyId,
            record.DismountFolio,
            record.TireAssetId,
            record.TireCode,
            record.UnitId,
            record.UnitEconomicNumber,
            record.PositionCode,
            record.AxleNumber,
            record.DismountDateUtc,
            record.DismountOdometerKm,
            record.DismountTreadDepthMm,
            record.DismountReason,
            record.DismountedByTechnician,
            record.DispositionDestination,
            record.ScrapAuthorizationSupervisor,
            record.ScrapDisposalCertificateFolio,
            record.ScrapSalvageCreditAmount,
            record.DiagnosticNotes
        );

        return Result<TireDismountRecordDto>.Success(resultDto);
    }

    public async Task<Result<IReadOnlyList<TireAxleWearAnalysisDto>>> GetAxleWearAnalysesAsync(CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var list = await _dbContext.TireAxleWearAnalyses
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.AnalysisDateUtc)
            .Select(x => new TireAxleWearAnalysisDto(
                x.Id,
                x.CompanyId,
                x.AnalysisFolio,
                x.UnitId,
                x.UnitEconomicNumber,
                x.AxleNumber,
                x.AxleType,
                x.UnitOdometerKm,
                x.AnalysisDateUtc,
                x.EvaluatedBySpecialist,
                x.LeftTireCode,
                x.LeftOuterMm,
                x.LeftCenterMm,
                x.LeftInnerMm,
                x.RightTireCode,
                x.RightOuterMm,
                x.RightCenterMm,
                x.RightInnerMm,
                x.LeftWearDeltaMm,
                x.RightWearDeltaMm,
                x.CrossAxleDeltaMm,
                x.MechanicalDiagnostic,
                x.RecommendedAction,
                x.CorrectiveWorkOrderId
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireAxleWearAnalysisDto>>.Success(list);
    }

    public async Task<Result<TireAxleWearAnalysisDto>> PerformAxleWearAnalysisAsync(CreateTireAxleWearAnalysisDto dto, CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var policy = _policyProvider.GetPolicy<IAdvancedTireRfidPolicy>(companyId);

        var (diagnostic, recommendedAction, requiresWorkOrder) = policy.DiagnoseAxleWear(
            dto.LeftOuterMm, dto.LeftCenterMm, dto.LeftInnerMm,
            dto.RightOuterMm, dto.RightCenterMm, dto.RightInnerMm
        );

        var leftDelta = Math.Abs(dto.LeftOuterMm - dto.LeftInnerMm);
        var rightDelta = Math.Abs(dto.RightOuterMm - dto.RightInnerMm);
        var leftAvg = (dto.LeftOuterMm + dto.LeftCenterMm + dto.LeftInnerMm) / 3m;
        var rightAvg = (dto.RightOuterMm + dto.RightCenterMm + dto.RightInnerMm) / 3m;
        var crossAxleDelta = Math.Abs(leftAvg - rightAvg);

        var folio = $"ANL-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";

        var analysis = new TireAxleWearAnalysis
        {
            CompanyId = companyId,
            AnalysisFolio = folio,
            UnitId = dto.UnitId,
            UnitEconomicNumber = dto.UnitEconomicNumber,
            AxleNumber = dto.AxleNumber,
            AxleType = dto.AxleType,
            UnitOdometerKm = dto.UnitOdometerKm,
            AnalysisDateUtc = DateTime.UtcNow,
            EvaluatedBySpecialist = dto.EvaluatedBySpecialist,
            LeftTireCode = dto.LeftTireCode,
            LeftOuterMm = dto.LeftOuterMm,
            LeftCenterMm = dto.LeftCenterMm,
            LeftInnerMm = dto.LeftInnerMm,
            RightTireCode = dto.RightTireCode,
            RightOuterMm = dto.RightOuterMm,
            RightCenterMm = dto.RightCenterMm,
            RightInnerMm = dto.RightInnerMm,
            LeftWearDeltaMm = leftDelta,
            RightWearDeltaMm = rightDelta,
            CrossAxleDeltaMm = crossAxleDelta,
            MechanicalDiagnostic = diagnostic,
            RecommendedAction = recommendedAction,
            CreatedBy = dto.EvaluatedBySpecialist
        };

        _dbContext.TireAxleWearAnalyses.Add(analysis);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Análisis de desgaste por eje registrado: Folio {Folio}, Unidad {Unit}, Eje {Axle}, Diagnóstico {Diag}",
            folio, dto.UnitEconomicNumber, dto.AxleNumber, diagnostic);

        var resultDto = new TireAxleWearAnalysisDto(
            analysis.Id,
            analysis.CompanyId,
            analysis.AnalysisFolio,
            analysis.UnitId,
            analysis.UnitEconomicNumber,
            analysis.AxleNumber,
            analysis.AxleType,
            analysis.UnitOdometerKm,
            analysis.AnalysisDateUtc,
            analysis.EvaluatedBySpecialist,
            analysis.LeftTireCode,
            analysis.LeftOuterMm,
            analysis.LeftCenterMm,
            analysis.LeftInnerMm,
            analysis.RightTireCode,
            analysis.RightOuterMm,
            analysis.RightCenterMm,
            analysis.RightInnerMm,
            analysis.LeftWearDeltaMm,
            analysis.RightWearDeltaMm,
            analysis.CrossAxleDeltaMm,
            analysis.MechanicalDiagnostic,
            analysis.RecommendedAction,
            analysis.CorrectiveWorkOrderId
        );

        return Result<TireAxleWearAnalysisDto>.Success(resultDto);
    }

    public async Task<Result<IReadOnlyList<TireCasingRetreadEvaluationDto>>> GetCasingEvaluationsAsync(CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var list = await _dbContext.TireCasingRetreadEvaluations
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.InspectionDateUtc)
            .Select(x => new TireCasingRetreadEvaluationDto(
                x.Id,
                x.CompanyId,
                x.EvaluationFolio,
                x.TireAssetId,
                x.TireCode,
                x.DotSerialNumber,
                x.AccumulatedRetreadCycles,
                x.InspectionDateUtc,
                x.PlantInspectorName,
                x.RetreadPlantName,
                x.IsCrownAreaIntact,
                x.IsSidewallCleanNoCuts,
                x.IsBeadAreaFreeOfDamage,
                x.IsInnerLinerHermetic,
                x.ShearographySteelCordApproved,
                x.EvaluationVerdict,
                x.AppliedTreadModelTarget,
                x.EstimatedCasingSalvageValue,
                x.TechnicalComments
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TireCasingRetreadEvaluationDto>>.Success(list);
    }

    public async Task<Result<TireCasingRetreadEvaluationDto>> EvaluateCasingAsync(CreateTireCasingRetreadEvaluationDto dto, CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var policy = _policyProvider.GetPolicy<IAdvancedTireRfidPolicy>(companyId);

        var (isEligible, reason, verdict) = policy.EvaluateCasingForRetread(
            dto.AccumulatedRetreadCycles,
            dto.IsCrownAreaIntact,
            dto.IsSidewallCleanNoCuts,
            dto.IsBeadAreaFreeOfDamage,
            dto.IsInnerLinerHermetic,
            dto.ShearographySteelCordApproved
        );

        var folio = $"CAS-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";

        var eval = new TireCasingRetreadEvaluation
        {
            CompanyId = companyId,
            EvaluationFolio = folio,
            TireAssetId = dto.TireAssetId,
            TireCode = dto.TireCode,
            DotSerialNumber = dto.DotSerialNumber,
            AccumulatedRetreadCycles = dto.AccumulatedRetreadCycles,
            InspectionDateUtc = DateTime.UtcNow,
            PlantInspectorName = dto.PlantInspectorName,
            RetreadPlantName = dto.RetreadPlantName,
            IsCrownAreaIntact = dto.IsCrownAreaIntact,
            IsSidewallCleanNoCuts = dto.IsSidewallCleanNoCuts,
            IsBeadAreaFreeOfDamage = dto.IsBeadAreaFreeOfDamage,
            IsInnerLinerHermetic = dto.IsInnerLinerHermetic,
            ShearographySteelCordApproved = dto.ShearographySteelCordApproved,
            EvaluationVerdict = verdict,
            AppliedTreadModelTarget = dto.AppliedTreadModelTarget,
            EstimatedCasingSalvageValue = dto.EstimatedCasingSalvageValue,
            TechnicalComments = string.IsNullOrWhiteSpace(dto.TechnicalComments) ? reason : $"{dto.TechnicalComments} | {reason}",
            CreatedBy = dto.PlantInspectorName
        };

        _dbContext.TireCasingRetreadEvaluations.Add(eval);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Evaluación de casco registrada: Folio {Folio}, Neumático {TireCode}, Veredicto {Verdict}",
            folio, dto.TireCode, verdict);

        var resultDto = new TireCasingRetreadEvaluationDto(
            eval.Id,
            eval.CompanyId,
            eval.EvaluationFolio,
            eval.TireAssetId,
            eval.TireCode,
            eval.DotSerialNumber,
            eval.AccumulatedRetreadCycles,
            eval.InspectionDateUtc,
            eval.PlantInspectorName,
            eval.RetreadPlantName,
            eval.IsCrownAreaIntact,
            eval.IsSidewallCleanNoCuts,
            eval.IsBeadAreaFreeOfDamage,
            eval.IsInnerLinerHermetic,
            eval.ShearographySteelCordApproved,
            eval.EvaluationVerdict,
            eval.AppliedTreadModelTarget,
            eval.EstimatedCasingSalvageValue,
            eval.TechnicalComments
        );

        return Result<TireCasingRetreadEvaluationDto>.Success(resultDto);
    }
}
