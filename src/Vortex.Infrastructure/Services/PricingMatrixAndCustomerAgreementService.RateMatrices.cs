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
    public async Task<Result<List<CommercialPricingRateMatrixDto>>> GetRateMatricesAsync(string? travelType = null, string? cargoType = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.CommercialPricingRateMatrices.AsNoTracking().Where(r => r.IsActive);

            if (!string.IsNullOrWhiteSpace(travelType))
            {
                query = query.Where(r => r.TravelType.ToLower() == travelType.Trim().ToLower());
            }

            if (!string.IsNullOrWhiteSpace(cargoType))
            {
                query = query.Where(r => r.CargoType.ToLower() == cargoType.Trim().ToLower());
            }

            var items = await query
                .OrderBy(r => r.TravelType)
                .ThenBy(r => r.CargoType)
                .Select(r => new CommercialPricingRateMatrixDto(
                    r.Id,
                    r.CompanyId,
                    r.TravelType,
                    r.CargoType,
                    r.TripModality,
                    r.PricePerKm,
                    r.DriverSalaryPerKm,
                    r.FixedBaseRate,
                    r.TargetProfitMarginPercentage,
                    r.MinimumKmCharge,
                    r.Currency,
                    r.IsActive
                ))
                .ToListAsync(cancellationToken);

            return Result<List<CommercialPricingRateMatrixDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar la matriz tarifaria de pricing.");
            return Result<List<CommercialPricingRateMatrixDto>>.Failure("No fue posible obtener las tarifas de la matriz de pricing.");
        }
    }

    public async Task<Result<CommercialPricingRateMatrixDto>> CreateOrUpdateRateMatrixAsync(CreateOrUpdateCommercialPricingRateMatrixPayload payload, string user, CancellationToken cancellationToken = default)
    {
        var validation = await _rateValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CommercialPricingRateMatrixDto>.Failure(string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var companyId = _tenantContext.CurrentCompanyId;
            var policy = _policyProvider.GetPolicy<IPricingMatrixAndCustomerAgreementPolicy>(companyId);

            var marginCheck = policy.ValidateRateMargin(payload.PricePerKm, payload.DriverSalaryPerKm, payload.TargetProfitMarginPercentage);
            if (!marginCheck.IsValid)
            {
                return Result<CommercialPricingRateMatrixDto>.Failure(marginCheck.ErrorMessage ?? "Margen tarifario inválido.");
            }

            CommercialPricingRateMatrix? entity = null;
            if (payload.Id.HasValue && payload.Id.Value > 0)
            {
                entity = await _dbContext.CommercialPricingRateMatrices
                    .FirstOrDefaultAsync(r => r.Id == payload.Id.Value, cancellationToken);

                if (entity == null)
                    return Result<CommercialPricingRateMatrixDto>.Failure($"No se encontró la tarifa con ID {payload.Id.Value}.");

                entity.TravelType = payload.TravelType.Trim().ToUpper();
                entity.CargoType = payload.CargoType.Trim().ToUpper();
                entity.TripModality = payload.TripModality.Trim().ToUpper();
                entity.PricePerKm = payload.PricePerKm;
                entity.DriverSalaryPerKm = payload.DriverSalaryPerKm;
                entity.FixedBaseRate = payload.FixedBaseRate;
                entity.TargetProfitMarginPercentage = payload.TargetProfitMarginPercentage;
                entity.MinimumKmCharge = payload.MinimumKmCharge;
                entity.Currency = payload.Currency.Trim().ToUpper();
                entity.UpdatedAtUtc = DateTime.UtcNow;
                entity.UpdatedBy = user;
            }
            else
            {
                entity = new CommercialPricingRateMatrix
                {
                    CompanyId = companyId,
                    TravelType = payload.TravelType.Trim().ToUpper(),
                    CargoType = payload.CargoType.Trim().ToUpper(),
                    TripModality = payload.TripModality.Trim().ToUpper(),
                    PricePerKm = payload.PricePerKm,
                    DriverSalaryPerKm = payload.DriverSalaryPerKm,
                    FixedBaseRate = payload.FixedBaseRate,
                    TargetProfitMarginPercentage = payload.TargetProfitMarginPercentage,
                    MinimumKmCharge = payload.MinimumKmCharge,
                    Currency = payload.Currency.Trim().ToUpper(),
                    IsActive = true,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user
                };

                await _dbContext.CommercialPricingRateMatrices.AddAsync(entity, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<CommercialPricingRateMatrixDto>.Success(new CommercialPricingRateMatrixDto(
                entity.Id,
                entity.CompanyId,
                entity.TravelType,
                entity.CargoType,
                entity.TripModality,
                entity.PricePerKm,
                entity.DriverSalaryPerKm,
                entity.FixedBaseRate,
                entity.TargetProfitMarginPercentage,
                entity.MinimumKmCharge,
                entity.Currency,
                entity.IsActive
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar la tarifa en matriz de pricing.");
            return Result<CommercialPricingRateMatrixDto>.Failure("Ocurrió un error al persistir la tarifa de pricing.");
        }
    }
}
