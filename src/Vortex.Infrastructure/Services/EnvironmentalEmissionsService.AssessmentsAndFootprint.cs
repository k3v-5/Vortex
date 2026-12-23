using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using FluentValidation;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Common;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class EnvironmentalEmissionsService : IEnvironmentalEmissionsService
{
    public async Task<Result<CleanTransportationSmartWayAssessmentDto>> CreateSmartWayAssessmentAsync(
        int companyId, CreateSmartWayAssessmentDto dto, CancellationToken cancellationToken = default)
    {
        var validation = await _smartWayValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CleanTransportationSmartWayAssessmentDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var policy = _tenantPolicyProvider.GetPolicy<IEnvironmentalEmissionsPolicy>(companyId);

        decimal fuelEfficiency = dto.AnnualDieselConsumedLiters > 0m
            ? Math.Round(dto.AnnualDistanceKm / dto.AnnualDieselConsumedLiters, 2)
            : 0m;

        decimal totalCo2eKg = policy.CalculateTripCo2eKg(dto.AnnualDieselConsumedLiters);
        decimal carbonIntensity = policy.CalculateCarbonIntensityGramsPerTonKm(totalCo2eKg, dto.AnnualFreightTonKilometers);

        decimal score = 40m;
        if (dto.HasSpeedGovernor) score += 12m;
        if (dto.HasCabAeroRoofFairing) score += 12m;
        if (dto.HasTrailerSideSkirts) score += 12m;
        if (dto.HasLowRollingResistanceTires) score += 12m;
        if (dto.HasAuxiliaryPowerUnitOrIdleReduction) score += 12m;

        CleanTransportationAwardLevel level = score switch
        {
            >= 85m => CleanTransportationAwardLevel.Excelente,
            >= 70m => CleanTransportationAwardLevel.Bueno,
            >= 55m => CleanTransportationAwardLevel.Aceptable,
            _ => CleanTransportationAwardLevel.EnProceso
        };

        var assessment = new CleanTransportationSmartWayAssessment
        {
            CompanyId = companyId,
            AssessmentYear = dto.AssessmentYear,
            ProgramType = dto.ProgramType,
            VehicleId = dto.VehicleId,
            EconomicNumber = dto.EconomicNumber,
            AnnualDistanceKm = dto.AnnualDistanceKm,
            AnnualDieselConsumedLiters = dto.AnnualDieselConsumedLiters,
            AverageFuelEfficiencyKmPerLiter = fuelEfficiency,
            AnnualFreightTonKilometers = dto.AnnualFreightTonKilometers,
            CarbonIntensityGramsCo2PerTonKm = carbonIntensity,
            HasSpeedGovernor = dto.HasSpeedGovernor,
            HasCabAeroRoofFairing = dto.HasCabAeroRoofFairing,
            HasTrailerSideSkirts = dto.HasTrailerSideSkirts,
            HasLowRollingResistanceTires = dto.HasLowRollingResistanceTires,
            HasAuxiliaryPowerUnitOrIdleReduction = dto.HasAuxiliaryPowerUnitOrIdleReduction,
            HasTelematicsEcoDriving = dto.HasTelematicsEcoDriving,
            AwardLevel = level,
            AwardScore = score,
            AssessmentNotes = dto.AssessmentNotes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.CleanTransportationSmartWayAssessments.Add(assessment);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Evaluación Transporte Limpio / Eficiencia año {Year} para unidad {Eco} concluida con nivel {Level} ({Score} pts)",
            assessment.AssessmentYear, assessment.EconomicNumber, assessment.AwardLevel, assessment.AwardScore);

        return Result<CleanTransportationSmartWayAssessmentDto>.Success(MapSmartWayToDto(assessment));
    }

    public async Task<Result<IEnumerable<CleanTransportationSmartWayAssessmentDto>>> GetSmartWayAssessmentsAsync(
        int companyId, int? year = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.CleanTransportationSmartWayAssessments
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId);

        if (year.HasValue && year.Value > 0)
        {
            query = query.Where(a => a.AssessmentYear == year.Value);
        }

        var list = await query
            .OrderByDescending(a => a.AssessmentYear)
            .ThenByDescending(a => a.AwardScore)
            .ToListAsync(cancellationToken);

        return Result<IEnumerable<CleanTransportationSmartWayAssessmentDto>>.Success(
            list.Select(MapSmartWayToDto));
    }

    public async Task<Result<TripCarbonFootprintEmissionDto>> CalculateTripCarbonFootprintAsync(
        int companyId, CalculateTripCarbonFootprintDto dto, CancellationToken cancellationToken = default)
    {
        var validation = await _footprintValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<TripCarbonFootprintEmissionDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var policy = _tenantPolicyProvider.GetPolicy<IEnvironmentalEmissionsPolicy>(companyId);

        decimal tonKm = Math.Round(dto.DistanceKm * dto.CargoWeightTons, 2);
        decimal totalCo2eKg = policy.CalculateTripCo2eKg(dto.DieselConsumedLiters);
        decimal intensity = policy.CalculateCarbonIntensityGramsPerTonKm(totalCo2eKg, tonKm);

        decimal baselineKmPerL = dto.BaselineEfficiencyKmPerLiter.GetValueOrDefault(2.40m);
        decimal expectedLiters = baselineKmPerL > 0m ? (dto.DistanceKm / baselineKmPerL) : dto.DieselConsumedLiters;
        decimal baselineCo2eKg = policy.CalculateTripCo2eKg(expectedLiters);
        decimal savedKg = Math.Max(0m, Math.Round(baselineCo2eKg - totalCo2eKg, 2));

        var footprint = new TripCarbonFootprintEmission
        {
            CompanyId = companyId,
            TripFolio = dto.TripFolio,
            AssignmentOrderId = dto.AssignmentOrderId,
            VehicleId = dto.VehicleId,
            EconomicNumber = dto.EconomicNumber,
            OriginLocation = dto.OriginLocation,
            DestinationLocation = dto.DestinationLocation,
            DistanceKm = dto.DistanceKm,
            CargoWeightTons = dto.CargoWeightTons,
            TonKilometers = tonKm,
            DieselConsumedLiters = dto.DieselConsumedLiters,
            EmissionFactorKgCo2ePerLiter = policy.DieselCo2eEmissionFactor,
            TotalCo2eEmissionsKg = totalCo2eKg,
            CarbonIntensityGramsCo2ePerTonKm = intensity,
            BaselineExpectedEmissionsKg = baselineCo2eKg,
            EmissionsSavedKg = savedKg,
            CalculationDateUtc = DateTime.UtcNow,
            IsOffsetCertified = false,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.TripCarbonFootprintEmissions.Add(footprint);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Huella de carbono calculada para viaje {Folio}: {Co2} kg CO2e ({Intensity} g/ton-km)",
            footprint.TripFolio, footprint.TotalCo2eEmissionsKg, footprint.CarbonIntensityGramsCo2ePerTonKm);

        return Result<TripCarbonFootprintEmissionDto>.Success(MapFootprintToDto(footprint));
    }

    public async Task<Result<IEnumerable<TripCarbonFootprintEmissionDto>>> GetTripCarbonFootprintAsync(
        int companyId, int? vehicleId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.TripCarbonFootprintEmissions
            .AsNoTracking()
            .Where(f => f.CompanyId == companyId);

        if (vehicleId.HasValue && vehicleId.Value > 0)
        {
            query = query.Where(f => f.VehicleId == vehicleId.Value);
        }

        var list = await query
            .OrderByDescending(f => f.CalculationDateUtc)
            .ToListAsync(cancellationToken);

        return Result<IEnumerable<TripCarbonFootprintEmissionDto>>.Success(
            list.Select(MapFootprintToDto));
    }

    public async Task<Result<EnvironmentalInsuranceAndCarbonOffsetDto>> CreateInsuranceAndOffsetAsync(
        int companyId, CreateEnvironmentalInsuranceOffsetDto dto, CancellationToken cancellationToken = default)
    {
        var validation = await _insuranceValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<EnvironmentalInsuranceAndCarbonOffsetDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var policy = _tenantPolicyProvider.GetPolicy<IEnvironmentalEmissionsPolicy>(companyId);
        if (dto.InsuredAmount < policy.MinimumInsuredEnvironmentalAmount)
        {
            return Result<EnvironmentalInsuranceAndCarbonOffsetDto>.Failure(
                $"La suma asegurada (${dto.InsuredAmount:N2} MXN) es menor a la requerida por política (${policy.MinimumInsuredEnvironmentalAmount:N2} MXN).");
        }

        string folio = $"POL-ECOL-{DateTime.UtcNow:yyyyMM}-{Random.Shared.Next(100, 999)}";

        var insurance = new EnvironmentalInsuranceAndCarbonOffset
        {
            CompanyId = companyId,
            PolicyFolio = folio,
            InsuranceCarrierName = dto.InsuranceCarrierName,
            PolicyNumber = dto.PolicyNumber,
            CoverageType = dto.CoverageType,
            InsuredAmount = dto.InsuredAmount,
            DeductibleAmount = dto.DeductibleAmount,
            ValidFromUtc = dto.ValidFromUtc,
            ValidToUtc = dto.ValidToUtc,
            CarbonCreditsPurchasedTons = dto.CarbonCreditsPurchasedTons,
            CarbonOffsetProjectName = dto.CarbonOffsetProjectName,
            CarbonOffsetCertificateUrl = dto.CarbonOffsetCertificateUrl,
            Status = DateTime.UtcNow <= dto.ValidToUtc ? "Vigente" : "Vencido",
            AnnualPremiumAmount = dto.AnnualPremiumAmount,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.EnvironmentalInsuranceAndCarbonOffsets.Add(insurance);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Póliza ambiental / compensación registrada {Folio} con suma asegurada {Amount:C}",
            insurance.PolicyFolio, insurance.InsuredAmount);

        return Result<EnvironmentalInsuranceAndCarbonOffsetDto>.Success(MapInsuranceToDto(insurance));
    }

    public async Task<Result<IEnumerable<EnvironmentalInsuranceAndCarbonOffsetDto>>> GetInsuranceAndOffsetsAsync(
        int companyId, CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.EnvironmentalInsuranceAndCarbonOffsets
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId)
            .OrderByDescending(i => i.ValidToUtc)
            .ToListAsync(cancellationToken);

        return Result<IEnumerable<EnvironmentalInsuranceAndCarbonOffsetDto>>.Success(
            list.Select(MapInsuranceToDto));
    }

    private static CleanTransportationSmartWayAssessmentDto MapSmartWayToDto(CleanTransportationSmartWayAssessment a) =>
        new(a.Id, a.CompanyId, a.AssessmentYear, a.ProgramType, a.VehicleId, a.EconomicNumber,
            a.AnnualDistanceKm, a.AnnualDieselConsumedLiters, a.AverageFuelEfficiencyKmPerLiter,
            a.AnnualFreightTonKilometers, a.CarbonIntensityGramsCo2PerTonKm, a.HasSpeedGovernor,
            a.HasCabAeroRoofFairing, a.HasTrailerSideSkirts, a.HasLowRollingResistanceTires,
            a.HasAuxiliaryPowerUnitOrIdleReduction, a.HasTelematicsEcoDriving, a.AwardLevel,
            a.AwardScore, a.AssessmentNotes, a.CreatedAtUtc);

    private static TripCarbonFootprintEmissionDto MapFootprintToDto(TripCarbonFootprintEmission f) =>
        new(f.Id, f.CompanyId, f.TripFolio, f.AssignmentOrderId, f.VehicleId, f.EconomicNumber,
            f.OriginLocation, f.DestinationLocation, f.DistanceKm, f.CargoWeightTons, f.TonKilometers,
            f.DieselConsumedLiters, f.EmissionFactorKgCo2ePerLiter, f.TotalCo2eEmissionsKg,
            f.CarbonIntensityGramsCo2ePerTonKm, f.BaselineExpectedEmissionsKg, f.EmissionsSavedKg,
            f.CalculationDateUtc, f.IsOffsetCertified, f.CreatedAtUtc);

    private static EnvironmentalInsuranceAndCarbonOffsetDto MapInsuranceToDto(EnvironmentalInsuranceAndCarbonOffset i) =>
        new(i.Id, i.CompanyId, i.PolicyFolio, i.InsuranceCarrierName, i.PolicyNumber, i.CoverageType,
            i.InsuredAmount, i.DeductibleAmount, i.ValidFromUtc, i.ValidToUtc, i.CarbonCreditsPurchasedTons,
            i.CarbonOffsetProjectName, i.CarbonOffsetCertificateUrl, i.Status, i.AnnualPremiumAmount, i.CreatedAtUtc);
}
