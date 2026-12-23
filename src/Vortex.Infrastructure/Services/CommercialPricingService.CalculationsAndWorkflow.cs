using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class CommercialPricingService
{
    public async Task<Result<CommercialPricingQuotationDto>> CreateQuotationAsync(CreateCommercialPricingQuotationDto dto, CancellationToken cancellationToken = default)
    {
        var valResult = await _createQuotationValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<CommercialPricingQuotationDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var policy = _policyProvider.GetPolicy<ICommercialPricingPolicy>(dto.CompanyId);

        var count = await _context.CommercialPricingQuotations.CountAsync(q => q.CompanyId == dto.CompanyId, cancellationToken);
        var folio = $"COT-{DateTime.UtcNow:yyyyMM}-{count + 101:D5}";

        var totalOffered = dto.BaseFreightPrice + dto.FuelSurchargeAmount + dto.TollEstimateAmount + dto.ManeuversAmount + dto.AdditionalServicesAmount;
        var quotedMargin = totalOffered > 0
            ? Math.Round(((totalOffered - dto.EstimatedTotalCost) / totalOffered) * 100m, 2)
            : 0m;

        var validityDays = dto.ValidityDays > 0 ? dto.ValidityDays : policy.DefaultQuotationValidityDays;
        var expirationDate = DateTime.UtcNow.AddDays(validityDays);

        var quotation = new CommercialPricingQuotation
        {
            CompanyId = dto.CompanyId,
            QuotationFolio = folio,
            CustomerCode = dto.CustomerCode,
            CustomerName = dto.CustomerName,
            CustomerContactEmail = dto.CustomerContactEmail,
            CustomerContactPhone = dto.CustomerContactPhone,
            OriginLocationName = dto.OriginLocationName,
            OriginState = dto.OriginState,
            DestinationLocationName = dto.DestinationLocationName,
            DestinationState = dto.DestinationState,
            DistanceKm = dto.DistanceKm,
            VehicleConfigurationType = dto.VehicleConfigurationType,
            CargoType = dto.CargoType,
            WeightTons = dto.WeightTons,
            BaseFreightPrice = dto.BaseFreightPrice,
            FuelSurchargeAmount = dto.FuelSurchargeAmount,
            TollEstimateAmount = dto.TollEstimateAmount,
            ManeuversAmount = dto.ManeuversAmount,
            AdditionalServicesAmount = dto.AdditionalServicesAmount,
            TotalFreightOffered = totalOffered,
            EstimatedTotalCost = dto.EstimatedTotalCost,
            TargetMarginPercent = dto.TargetMarginPercent > 0 ? dto.TargetMarginPercent : policy.MinimumTargetMarginPercent,
            QuotedMarginPercent = quotedMargin,
            Currency = dto.Currency,
            ExchangeRate = dto.ExchangeRate,
            ValidityDays = validityDays,
            QuotationDateUtc = DateTime.UtcNow,
            ExpirationDateUtc = expirationDate,
            TermsAndConditionsNotes = dto.TermsAndConditionsNotes,
            SalesRepresentativeUser = dto.SalesRepresentativeUser ?? "VENTAS",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = dto.SalesRepresentativeUser ?? "SYSTEM"
        };

        if (!policy.ValidateQuotationMargin(quotation, out _))
        {
            quotation.Status = PricingQuotationStatus.PendingMarginApproval;
        }
        else
        {
            quotation.Status = PricingQuotationStatus.Calculated;
        }

        quotation.DigitalSecurityHashSha256 = ComputeSha256(
            $"{quotation.CompanyId}|{quotation.QuotationFolio}|{quotation.CustomerCode}|{quotation.TotalFreightOffered}|{quotation.ExpirationDateUtc:O}");

        if (dto.Stretches != null && dto.Stretches.Count > 0)
        {
            foreach (var st in dto.Stretches)
            {
                quotation.RouteStretches.Add(new QuotationRouteStretchItem
                {
                    StretchOrder = st.StretchOrder,
                    OriginCity = st.OriginCity,
                    DestinationCity = st.DestinationCity,
                    StretchDistanceKm = st.StretchDistanceKm,
                    TollEstimatedCost = st.TollEstimatedCost,
                    FuelEstimatedCost = st.FuelEstimatedCost,
                    DriverEstimatedCost = st.DriverEstimatedCost,
                    StretchPrice = st.StretchPrice,
                    IsEmptyReturnStretch = st.IsEmptyReturnStretch,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = quotation.CreatedBy
                });
            }
        }

        _context.CommercialPricingQuotations.Add(quotation);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<CommercialPricingQuotationDto>.Success(MapToQuotationDto(quotation));
    }

    public async Task<Result<RoutePricingCalculationResultDto>> CalculateRouteQuoteAsync(CalculateRoutePricingQuoteDto dto, CancellationToken cancellationToken = default)
    {
        var valResult = await _calcRouteQuoteValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<RoutePricingCalculationResultDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var policy = _policyProvider.GetPolicy<ICommercialPricingPolicy>(dto.CompanyId);

        var rateConfig = await _context.PricingRatePerKilometerConfigs
            .Where(r => r.CompanyId == dto.CompanyId && r.IsActive && r.VehicleConfiguration == dto.VehicleConfigurationType)
            .Where(r => dto.DistanceKm >= r.MinDistanceKm && (r.MaxDistanceKm == 0 || dto.DistanceKm <= r.MaxDistanceKm))
            .OrderByDescending(r => r.EffectiveStartDateUtc)
            .FirstOrDefaultAsync(cancellationToken);

        var baseRatePerKm = rateConfig?.BaseRatePerKm ?? 24.50m;
        var loadedRatePerKm = rateConfig?.LoadedRatePerKm ?? 26.00m;
        var fuelIndexBase = rateConfig?.FuelIndexBasePrice ?? 23.00m;

        var surchargeFactor = 1.0m;
        if (dto.CargoType.ToUpper().Contains("HAZMAT") || dto.VehicleConfigurationType == PricingVehicleConfig.HazmatIsoTank)
            surchargeFactor += (policy.HazmatSurchargePercent / 100m);
        else if (dto.CargoType.ToUpper().Contains("REEFER") || dto.VehicleConfigurationType == PricingVehicleConfig.ReeferRefrigerated)
            surchargeFactor += (policy.ReeferSurchargePercent / 100m);

        var calculatedBaseFreight = Math.Round(dto.DistanceKm * loadedRatePerKm * surchargeFactor, 2);

        var estimatedLiters = Math.Round(dto.DistanceKm / 2.3m, 2);
        var estimatedDieselCost = Math.Round(estimatedLiters * dto.CurrentDieselPricePerLiter, 2);

        var fuelSurcharge = policy.CalculateFuelSurcharge(dto.DistanceKm, dto.CurrentDieselPricePerLiter, fuelIndexBase);

        var estimatedTolls = Math.Round(dto.DistanceKm * 2.20m, 2);

        decimal additionalManeuversCost = 0m;
        if (dto.AdditionalServiceCodes != null && dto.AdditionalServiceCodes.Count > 0)
        {
            var maneuvers = await _context.CommercialManeuverRates
                .Where(m => m.CompanyId == dto.CompanyId && m.IsActive && dto.AdditionalServiceCodes.Contains(m.ConceptCode))
                .ToListAsync(cancellationToken);
            additionalManeuversCost = maneuvers.Sum(m => m.DefaultChargeAmount);
        }

        var totalEstimatedCost = estimatedDieselCost + estimatedTolls + (dto.DistanceKm * 3.80m) + additionalManeuversCost;

        var marginDecimal = dto.DesiredMarginPercent / 100m;
        var suggestedPrice = marginDecimal < 1.0m
            ? Math.Round(totalEstimatedCost / (1.0m - marginDecimal), 2)
            : Math.Round(totalEstimatedCost * 1.30m, 2);

        var projectedMargin = suggestedPrice > 0
            ? Math.Round(((suggestedPrice - totalEstimatedCost) / suggestedPrice) * 100m, 2)
            : 0m;

        var requiresApproval = projectedMargin < policy.MinimumTargetMarginPercent;

        return Result<RoutePricingCalculationResultDto>.Success(new RoutePricingCalculationResultDto(
            dto.DistanceKm,
            baseRatePerKm,
            calculatedBaseFreight,
            estimatedDieselCost,
            fuelSurcharge,
            estimatedTolls,
            additionalManeuversCost,
            totalEstimatedCost,
            suggestedPrice,
            projectedMargin,
            requiresApproval
        ));
    }

    public async Task<Result<CommercialPricingQuotationDto>> AuthorizeQuotationAsync(AuthorizeCommercialQuotationDto dto, CancellationToken cancellationToken = default)
    {
        var valResult = await _authQuotationValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<CommercialPricingQuotationDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var quotation = await _context.CommercialPricingQuotations
            .Include(q => q.RouteStretches)
            .FirstOrDefaultAsync(q => q.Id == dto.QuotationId && !q.IsDeleted, cancellationToken);

        if (quotation == null)
            return Result<CommercialPricingQuotationDto>.Failure($"No se encontró la cotización con ID {dto.QuotationId}.");

        var policy = _policyProvider.GetPolicy<ICommercialPricingPolicy>(quotation.CompanyId);

        if (dto.IsSecondLevelApproval)
        {
            quotation.SecondAuthorizedByUser = dto.AuthorizedByUser;
            quotation.SecondAuthorizedAtUtc = DateTime.UtcNow;
            quotation.Status = PricingQuotationStatus.Approved;
        }
        else
        {
            quotation.AuthorizedByUser = dto.AuthorizedByUser;
            quotation.AuthorizedAtUtc = DateTime.UtcNow;
            quotation.Status = !policy.RequiresDualApprovalForLowMargin
                ? PricingQuotationStatus.Approved
                : PricingQuotationStatus.PendingMarginApproval;
        }

        quotation.UpdatedAtUtc = DateTime.UtcNow;
        quotation.UpdatedBy = dto.AuthorizedByUser;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<CommercialPricingQuotationDto>.Success(MapToQuotationDto(quotation));
    }

    public async Task<Result<CommercialPricingQuotationDto>> RejectQuotationAsync(RejectCommercialQuotationDto dto, CancellationToken cancellationToken = default)
    {
        var valResult = await _rejectQuotationValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<CommercialPricingQuotationDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var quotation = await _context.CommercialPricingQuotations
            .Include(q => q.RouteStretches)
            .FirstOrDefaultAsync(q => q.Id == dto.QuotationId && !q.IsDeleted, cancellationToken);

        if (quotation == null)
            return Result<CommercialPricingQuotationDto>.Failure($"No se encontró la cotización con ID {dto.QuotationId}.");

        quotation.Status = PricingQuotationStatus.RejectedByCustomer;
        quotation.RejectionReason = dto.RejectionReason;
        quotation.UpdatedAtUtc = DateTime.UtcNow;
        quotation.UpdatedBy = dto.RejectedByUser;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<CommercialPricingQuotationDto>.Success(MapToQuotationDto(quotation));
    }

    public async Task<Result<CommercialPricingQuotationDto>> ConvertToAgreementAsync(ConvertToCommercialAgreementDto dto, CancellationToken cancellationToken = default)
    {
        var valResult = await _convertAgreementValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<CommercialPricingQuotationDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var quotation = await _context.CommercialPricingQuotations
            .Include(q => q.RouteStretches)
            .FirstOrDefaultAsync(q => q.Id == dto.QuotationId && !q.IsDeleted, cancellationToken);

        if (quotation == null)
            return Result<CommercialPricingQuotationDto>.Failure($"No se encontró la cotización con ID {dto.QuotationId}.");

        var policy = _policyProvider.GetPolicy<ICommercialPricingPolicy>(quotation.CompanyId);
        if (!policy.ValidateAgreementConversion(quotation, out var valError))
            return Result<CommercialPricingQuotationDto>.Failure(valError);

        var agreementCode = $"{dto.AgreementPrefix}-{DateTime.UtcNow:yyyyMM}-{quotation.Id:D4}";

        quotation.ConvertedToAgreementCode = agreementCode;
        quotation.ConvertedAtUtc = DateTime.UtcNow;
        quotation.Status = PricingQuotationStatus.ConvertedToAgreement;
        quotation.UpdatedAtUtc = DateTime.UtcNow;
        quotation.UpdatedBy = dto.ConvertedByUser;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<CommercialPricingQuotationDto>.Success(MapToQuotationDto(quotation));
    }
}
