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
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Common;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class EnvironmentalEmissionsService : IEnvironmentalEmissionsService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly IValidator<CreateEnvironmentalVerificationDto> _verificationValidator;
    private readonly IValidator<CreateSmartWayAssessmentDto> _smartWayValidator;
    private readonly IValidator<CalculateTripCarbonFootprintDto> _footprintValidator;
    private readonly IValidator<CreateEnvironmentalInsuranceOffsetDto> _insuranceValidator;
    private readonly ILogger<EnvironmentalEmissionsService> _logger;

    public EnvironmentalEmissionsService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        IValidator<CreateEnvironmentalVerificationDto> verificationValidator,
        IValidator<CreateSmartWayAssessmentDto> smartWayValidator,
        IValidator<CalculateTripCarbonFootprintDto> footprintValidator,
        IValidator<CreateEnvironmentalInsuranceOffsetDto> insuranceValidator,
        ILogger<EnvironmentalEmissionsService> logger)
    {
        _dbContext = dbContext;
        _tenantPolicyProvider = tenantPolicyProvider;
        _verificationValidator = verificationValidator;
        _smartWayValidator = smartWayValidator;
        _footprintValidator = footprintValidator;
        _insuranceValidator = insuranceValidator;
        _logger = logger;
    }

    public async Task<Result<VehicleEnvironmentalVerificationDto>> CreateVerificationAsync(
        int companyId, CreateEnvironmentalVerificationDto dto, CancellationToken cancellationToken = default)
    {
        var validation = await _verificationValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<VehicleEnvironmentalVerificationDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var policy = _tenantPolicyProvider.GetPolicy<IEnvironmentalEmissionsPolicy>(companyId);
        var complianceResult = policy.EvaluateVerificationCompliance(
            dto.SmokeAbsorptionCoefficientK, dto.SmokeOpacityPercentage, dto.VehicleModelYear);

        VerificationInspectionStatus status = complianceResult.IsSuccess
            ? VerificationInspectionStatus.Aprobado
            : VerificationInspectionStatus.Rechazado;

        DateTime validFrom = dto.TestDateUtc;
        DateTime validTo = validFrom.AddDays(policy.VerificationValidityDays);

        var verification = new VehicleEnvironmentalVerification
        {
            CompanyId = companyId,
            VehicleId = dto.VehicleId,
            EconomicNumber = dto.EconomicNumber,
            VerificationCertificateFolio = dto.VerificationCertificateFolio,
            VerificationPeriod = dto.VerificationPeriod,
            HologramType = dto.HologramType,
            VerificationCenterName = dto.VerificationCenterName,
            LocationState = dto.LocationState,
            LocationMunicipality = dto.LocationMunicipality,
            TestDateUtc = dto.TestDateUtc,
            ValidFromUtc = validFrom,
            ValidToUtc = validTo,
            SmokeAbsorptionCoefficientK = dto.SmokeAbsorptionCoefficientK,
            SmokeOpacityPercentage = dto.SmokeOpacityPercentage,
            DynamometerHydrocarbonsPpm = dto.DynamometerHydrocarbonsPpm,
            DynamometerCarbonMonoxidePercent = dto.DynamometerCarbonMonoxidePercent,
            DynamometerNitrogenOxidesPpm = dto.DynamometerNitrogenOxidesPpm,
            OdometerKm = dto.OdometerKm,
            CostAmount = dto.CostAmount,
            Status = status,
            ApprovedByTechnician = dto.ApprovedByTechnician,
            TechnicalNotes = complianceResult.IsSuccess
                ? dto.TechnicalNotes
                : $"{dto.TechnicalNotes} [DICTAMEN RECHAZADO: {complianceResult.Error}]",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.VehicleEnvironmentalVerifications.Add(verification);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Verificación ambiental registrada {Folio} para unidad {Eco} con estatus {Status}",
            verification.VerificationCertificateFolio, verification.EconomicNumber, verification.Status);

        return Result<VehicleEnvironmentalVerificationDto>.Success(MapVerificationToDto(verification));
    }

    public async Task<Result<IEnumerable<VehicleEnvironmentalVerificationDto>>> GetVerificationsAsync(
        int companyId, int? vehicleId = null, string? period = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.VehicleEnvironmentalVerifications
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId);

        if (vehicleId.HasValue && vehicleId.Value > 0)
        {
            query = query.Where(v => v.VehicleId == vehicleId.Value);
        }

        if (!string.IsNullOrWhiteSpace(period))
        {
            query = query.Where(v => v.VerificationPeriod == period);
        }

        var list = await query
            .OrderByDescending(v => v.TestDateUtc)
            .ToListAsync(cancellationToken);

        return Result<IEnumerable<VehicleEnvironmentalVerificationDto>>.Success(
            list.Select(MapVerificationToDto));
    }

    public async Task<Result<EnvironmentalEmissionsSummaryDto>> GetDashboardSummaryAsync(
        int companyId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var verifications = await _dbContext.VehicleEnvironmentalVerifications
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId)
            .ToListAsync(cancellationToken);

        int totalVerifications = verifications.Count;
        int activeValid = verifications.Count(v => v.Status == VerificationInspectionStatus.Aprobado && v.ValidToUtc >= now);
        decimal avgOpacity = verifications.Any()
            ? Math.Round(verifications.Average(v => v.SmokeAbsorptionCoefficientK), 2)
            : 0m;

        int doubleZero = verifications.Count(v => v.HologramType == EnvironmentalHologramType.DobleCero_00);
        int zero = verifications.Count(v => v.HologramType == EnvironmentalHologramType.Cero_0);

        var smartWayAssessments = await _dbContext.CleanTransportationSmartWayAssessments
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && a.AwardLevel != CleanTransportationAwardLevel.NoAprobado)
            .ToListAsync(cancellationToken);

        int certifiedVehicles = smartWayAssessments.Select(a => a.VehicleId).Distinct().Count();

        var tripEmissions = await _dbContext.TripCarbonFootprintEmissions
            .AsNoTracking()
            .Where(f => f.CompanyId == companyId)
            .ToListAsync(cancellationToken);

        decimal totalCo2eTons = tripEmissions.Any()
            ? Math.Round(tripEmissions.Sum(f => f.TotalCo2eEmissionsKg) / 1000m, 2)
            : 0m;

        var offsets = await _dbContext.EnvironmentalInsuranceAndCarbonOffsets
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId)
            .ToListAsync(cancellationToken);

        decimal totalOffsetTons = offsets.Any()
            ? Math.Round(offsets.Sum(i => i.CarbonCreditsPurchasedTons), 2)
            : 0m;

        var summary = new EnvironmentalEmissionsSummaryDto(
            totalVerifications,
            activeValid,
            avgOpacity,
            certifiedVehicles,
            totalCo2eTons,
            totalOffsetTons,
            doubleZero,
            zero
        );

        return Result<EnvironmentalEmissionsSummaryDto>.Success(summary);
    }

    private static VehicleEnvironmentalVerificationDto MapVerificationToDto(VehicleEnvironmentalVerification v) =>
        new(v.Id, v.CompanyId, v.VehicleId, v.EconomicNumber, v.VerificationCertificateFolio, v.VerificationPeriod,
            v.HologramType, v.VerificationCenterName, v.LocationState, v.LocationMunicipality, v.TestDateUtc,
            v.ValidFromUtc, v.ValidToUtc, v.SmokeAbsorptionCoefficientK, v.SmokeOpacityPercentage,
            v.DynamometerHydrocarbonsPpm, v.DynamometerCarbonMonoxidePercent, v.DynamometerNitrogenOxidesPpm,
            v.OdometerKm, v.CostAmount, v.Status, v.ApprovedByTechnician, v.TechnicalNotes, v.CreatedAtUtc);
}
