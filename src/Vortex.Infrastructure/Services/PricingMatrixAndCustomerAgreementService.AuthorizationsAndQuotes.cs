using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.CommercialPricing.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class PricingMatrixAndCustomerAgreementService
{
    public async Task<Result<List<CommercialPricingAuthorizationDto>>> GetAuthorizationsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await _dbContext.CommercialPricingAuthorizations
                .AsNoTracking()
                .Where(a => a.IsActive)
                .OrderBy(a => a.UserName)
                .Select(a => new CommercialPricingAuthorizationDto(
                    a.Id,
                    a.CompanyId,
                    a.UserId,
                    a.UserName,
                    a.UserRole,
                    a.MaxDiscountPercentageAllowed,
                    a.MinProfitMarginPercentageRequired,
                    a.MaxCreditDaysAllowed,
                    a.RequiresDualApproval,
                    a.Observations,
                    a.IsActive
                ))
                .ToListAsync(cancellationToken);

            return Result<List<CommercialPricingAuthorizationDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar autorizaciones de pricing.");
            return Result<List<CommercialPricingAuthorizationDto>>.Failure("No fue posible obtener los permisos de autorización de pricing.");
        }
    }

    public async Task<Result<CommercialPricingAuthorizationDto>> ConfigureAuthorizationAsync(ConfigureCommercialPricingAuthorizationPayload payload, string user, CancellationToken cancellationToken = default)
    {
        var validation = await _authValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CommercialPricingAuthorizationDto>.Failure(string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var companyId = _tenantContext.CurrentCompanyId;
            CommercialPricingAuthorization? entity = null;

            if (payload.Id.HasValue && payload.Id.Value > 0)
            {
                entity = await _dbContext.CommercialPricingAuthorizations
                    .FirstOrDefaultAsync(a => a.Id == payload.Id.Value, cancellationToken);

                if (entity == null)
                    return Result<CommercialPricingAuthorizationDto>.Failure($"No se encontró el registro de autorización {payload.Id.Value}.");

                entity.UserId = payload.UserId;
                entity.UserName = payload.UserName.Trim();
                entity.UserRole = payload.UserRole.Trim().ToUpper();
                entity.MaxDiscountPercentageAllowed = payload.MaxDiscountPercentageAllowed;
                entity.MinProfitMarginPercentageRequired = payload.MinProfitMarginPercentageRequired;
                entity.MaxCreditDaysAllowed = payload.MaxCreditDaysAllowed;
                entity.RequiresDualApproval = payload.RequiresDualApproval;
                entity.Observations = payload.Observations.Trim();
                entity.UpdatedAtUtc = DateTime.UtcNow;
                entity.UpdatedBy = user;
            }
            else
            {
                entity = new CommercialPricingAuthorization
                {
                    CompanyId = companyId,
                    UserId = payload.UserId,
                    UserName = payload.UserName.Trim(),
                    UserRole = payload.UserRole.Trim().ToUpper(),
                    MaxDiscountPercentageAllowed = payload.MaxDiscountPercentageAllowed,
                    MinProfitMarginPercentageRequired = payload.MinProfitMarginPercentageRequired,
                    MaxCreditDaysAllowed = payload.MaxCreditDaysAllowed,
                    RequiresDualApproval = payload.RequiresDualApproval,
                    Observations = payload.Observations.Trim(),
                    IsActive = true,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user
                };

                await _dbContext.CommercialPricingAuthorizations.AddAsync(entity, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<CommercialPricingAuthorizationDto>.Success(new CommercialPricingAuthorizationDto(
                entity.Id,
                entity.CompanyId,
                entity.UserId,
                entity.UserName,
                entity.UserRole,
                entity.MaxDiscountPercentageAllowed,
                entity.MinProfitMarginPercentageRequired,
                entity.MaxCreditDaysAllowed,
                entity.RequiresDualApproval,
                entity.Observations,
                entity.IsActive
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al configurar autorización de pricing.");
            return Result<CommercialPricingAuthorizationDto>.Failure("No fue posible guardar la configuración de autorización.");
        }
    }

    public async Task<Result<QuoteCalculationResultDto>> CalculateQuoteAsync(QuoteCalculationRequestPayload payload, CancellationToken cancellationToken = default)
    {
        var validation = await _quoteValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<QuoteCalculationResultDto>.Failure(string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var companyId = _tenantContext.CurrentCompanyId;
            var policy = _policyProvider.GetPolicy<IPricingMatrixAndCustomerAgreementPolicy>(companyId);

            decimal pricePerKm = payload.CustomPricePerKm;
            decimal targetMargin = policy.MinimumTargetProfitMarginPercentage;

            if (pricePerKm <= 0)
            {
                var rateEntry = await _dbContext.CommercialPricingRateMatrices
                    .AsNoTracking()
                    .FirstOrDefaultAsync(r => r.IsActive
                        && r.TravelType.ToLower() == payload.TravelType.Trim().ToLower()
                        && r.CargoType.ToLower() == payload.CargoType.Trim().ToLower()
                        && r.TripModality.ToLower() == payload.TripModality.Trim().ToLower(), cancellationToken);

                if (rateEntry != null)
                {
                    pricePerKm = rateEntry.PricePerKm;
                    targetMargin = rateEntry.TargetProfitMarginPercentage;
                }
                else
                {
                    pricePerKm = policy.DefaultBasePricePerKm;
                }
            }

            var effectiveKm = Math.Max(payload.DistanceKm, policy.MinimumKmChargeThreshold);
            var baseFreightSubtotal = effectiveKm * pricePerKm;
            var extraCosts = payload.LoadingCost + payload.UnloadingCost;

            var fuelSurcharge = policy.CalculateFuelSurcharge(baseFreightSubtotal + extraCosts, payload.FuelSurchargePercentage);
            var grossBeforeDiscount = baseFreightSubtotal + extraCosts + fuelSurcharge;

            var discountAmount = grossBeforeDiscount * (Math.Max(0m, payload.RequestedDiscountPercentage) / 100m);
            var subtotalBeforeVat = grossBeforeDiscount - discountAmount;
            var vatAmount = Math.Round(subtotalBeforeVat * 0.16m, 2);
            var totalQuoteAmount = Math.Round(subtotalBeforeVat + vatAmount, 2);

            var userAuth = await _dbContext.CommercialPricingAuthorizations
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.UserId == payload.RequestingUserId && a.IsActive, cancellationToken);

            var userMaxDiscount = userAuth?.MaxDiscountPercentageAllowed ?? 0m;
            var authCheck = policy.EvaluateDiscountAuthorization(payload.RequestedDiscountPercentage, userMaxDiscount);

            var estimatedProfitMargin = Math.Max(0m, targetMargin - payload.RequestedDiscountPercentage);

            return Result<QuoteCalculationResultDto>.Success(new QuoteCalculationResultDto(
                payload.DistanceKm,
                effectiveKm,
                pricePerKm,
                baseFreightSubtotal,
                extraCosts,
                fuelSurcharge,
                discountAmount,
                subtotalBeforeVat,
                vatAmount,
                totalQuoteAmount,
                estimatedProfitMargin,
                authCheck.RequiresDualApproval,
                authCheck.Justification
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular cotización comercial.");
            return Result<QuoteCalculationResultDto>.Failure("Ocurrió un error al procesar el cálculo de cotización.");
        }
    }
}
