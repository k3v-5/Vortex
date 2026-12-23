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

namespace Vortex.Infrastructure.Services;

public partial class PricingMatrixAndCustomerAgreementService
{
    public async Task<Result<List<CommercialCustomerAgreementDto>>> GetAgreementsAsync(string? status = null, string? customerSearch = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.CommercialCustomerAgreements.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(a => a.Status.ToLower() == status.Trim().ToLower());
            }

            if (!string.IsNullOrWhiteSpace(customerSearch))
            {
                var term = customerSearch.Trim().ToLower();
                query = query.Where(a => a.CustomerName.ToLower().Contains(term) || a.Folio.ToLower().Contains(term));
            }

            var agreements = await query
                .OrderByDescending(a => a.EffectiveFrom)
                .ToListAsync(cancellationToken);

            var agreementIds = agreements.Select(a => a.Id).ToList();

            var categoryRates = await _dbContext.CommercialAgreementVehicleCategoryRates
                .AsNoTracking()
                .Where(r => agreementIds.Contains(r.CustomerAgreementId))
                .ToListAsync(cancellationToken);

            var result = agreements.Select(a => new CommercialCustomerAgreementDto(
                a.Id,
                a.CompanyId,
                a.Folio,
                a.CustomerId,
                a.CustomerName,
                a.AgreementCategory,
                a.EffectiveFrom,
                a.EffectiveTo,
                a.PaymentCreditDays,
                a.BaseTariffAmount,
                a.FuelSurchargePercentage,
                a.VolumeDiscountPercentage,
                a.Status,
                a.ApprovedBy,
                a.Notes,
                categoryRates.Where(r => r.CustomerAgreementId == a.Id).Select(r => new CommercialAgreementVehicleCategoryRateDto(
                    r.Id,
                    r.CustomerAgreementId,
                    r.VehicleCategory,
                    r.ModelYearMin,
                    r.ModelYearMax,
                    r.SurchargePerKm,
                    r.GuaranteedPerformanceKmL,
                    r.EmptyReturnDiscountPercentage,
                    r.RequiresGpsTracking
                )).ToList()
            )).ToList();

            return Result<List<CommercialCustomerAgreementDto>>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar los convenios de venta.");
            return Result<List<CommercialCustomerAgreementDto>>.Failure("No fue posible obtener los convenios comerciales.");
        }
    }

    public async Task<Result<CommercialCustomerAgreementDto>> GetAgreementByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var a = await _dbContext.CommercialCustomerAgreements
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (a == null)
                return Result<CommercialCustomerAgreementDto>.Failure($"No se encontró el convenio con ID {id}.");

            var rates = await _dbContext.CommercialAgreementVehicleCategoryRates
                .AsNoTracking()
                .Where(r => r.CustomerAgreementId == id)
                .Select(r => new CommercialAgreementVehicleCategoryRateDto(
                    r.Id,
                    r.CustomerAgreementId,
                    r.VehicleCategory,
                    r.ModelYearMin,
                    r.ModelYearMax,
                    r.SurchargePerKm,
                    r.GuaranteedPerformanceKmL,
                    r.EmptyReturnDiscountPercentage,
                    r.RequiresGpsTracking
                ))
                .ToListAsync(cancellationToken);

            return Result<CommercialCustomerAgreementDto>.Success(new CommercialCustomerAgreementDto(
                a.Id,
                a.CompanyId,
                a.Folio,
                a.CustomerId,
                a.CustomerName,
                a.AgreementCategory,
                a.EffectiveFrom,
                a.EffectiveTo,
                a.PaymentCreditDays,
                a.BaseTariffAmount,
                a.FuelSurchargePercentage,
                a.VolumeDiscountPercentage,
                a.Status,
                a.ApprovedBy,
                a.Notes,
                rates
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener el convenio {Id}.", id);
            return Result<CommercialCustomerAgreementDto>.Failure("Error al consultar el convenio de venta.");
        }
    }

    public async Task<Result<CommercialCustomerAgreementDto>> CreateOrUpdateAgreementAsync(CreateOrUpdateCommercialCustomerAgreementPayload payload, string user, CancellationToken cancellationToken = default)
    {
        var validation = await _agreementValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CommercialCustomerAgreementDto>.Failure(string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var companyId = _tenantContext.CurrentCompanyId;
            CommercialCustomerAgreement? entity = null;

            if (payload.Id.HasValue && payload.Id.Value > 0)
            {
                entity = await _dbContext.CommercialCustomerAgreements
                    .FirstOrDefaultAsync(a => a.Id == payload.Id.Value, cancellationToken);

                if (entity == null)
                    return Result<CommercialCustomerAgreementDto>.Failure($"No se encontró el convenio {payload.Id.Value}.");

                entity.Folio = payload.Folio.Trim().ToUpper();
                entity.CustomerId = payload.CustomerId;
                entity.CustomerName = payload.CustomerName.Trim();
                entity.AgreementCategory = payload.AgreementCategory.Trim().ToUpper();
                entity.EffectiveFrom = payload.EffectiveFrom;
                entity.EffectiveTo = payload.EffectiveTo;
                entity.PaymentCreditDays = payload.PaymentCreditDays;
                entity.BaseTariffAmount = payload.BaseTariffAmount;
                entity.FuelSurchargePercentage = payload.FuelSurchargePercentage;
                entity.VolumeDiscountPercentage = payload.VolumeDiscountPercentage;
                entity.Status = payload.Status.Trim().ToUpper();
                entity.ApprovedBy = payload.ApprovedBy.Trim();
                entity.Notes = payload.Notes.Trim();
                entity.UpdatedAtUtc = DateTime.UtcNow;
                entity.UpdatedBy = user;
            }
            else
            {
                var folioExists = await _dbContext.CommercialCustomerAgreements
                    .AnyAsync(a => a.Folio.ToLower() == payload.Folio.Trim().ToLower(), cancellationToken);

                if (folioExists)
                    return Result<CommercialCustomerAgreementDto>.Failure($"Ya existe un convenio registrado con el folio '{payload.Folio}'.");

                entity = new CommercialCustomerAgreement
                {
                    CompanyId = companyId,
                    Folio = payload.Folio.Trim().ToUpper(),
                    CustomerId = payload.CustomerId,
                    CustomerName = payload.CustomerName.Trim(),
                    AgreementCategory = payload.AgreementCategory.Trim().ToUpper(),
                    EffectiveFrom = payload.EffectiveFrom,
                    EffectiveTo = payload.EffectiveTo,
                    PaymentCreditDays = payload.PaymentCreditDays,
                    BaseTariffAmount = payload.BaseTariffAmount,
                    FuelSurchargePercentage = payload.FuelSurchargePercentage,
                    VolumeDiscountPercentage = payload.VolumeDiscountPercentage,
                    Status = string.IsNullOrWhiteSpace(payload.Status) ? "ACTIVO" : payload.Status.Trim().ToUpper(),
                    ApprovedBy = payload.ApprovedBy.Trim(),
                    Notes = payload.Notes.Trim(),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user
                };

                await _dbContext.CommercialCustomerAgreements.AddAsync(entity, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return await GetAgreementByIdAsync(entity.Id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar el convenio de cliente.");
            return Result<CommercialCustomerAgreementDto>.Failure("No fue posible guardar el convenio comercial.");
        }
    }

    public async Task<Result<CommercialAgreementVehicleCategoryRateDto>> CreateVehicleCategoryRateAsync(AddVehicleCategoryRatePayload payload, string user, CancellationToken cancellationToken = default)
    {
        var validation = await _vehicleRateValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CommercialAgreementVehicleCategoryRateDto>.Failure(string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var companyId = _tenantContext.CurrentCompanyId;
            var agreementExists = await _dbContext.CommercialCustomerAgreements
                .AnyAsync(a => a.Id == payload.CustomerAgreementId, cancellationToken);

            if (!agreementExists)
                return Result<CommercialAgreementVehicleCategoryRateDto>.Failure($"No existe el convenio con ID {payload.CustomerAgreementId}.");

            var entity = new CommercialAgreementVehicleCategoryRate
            {
                CompanyId = companyId,
                CustomerAgreementId = payload.CustomerAgreementId,
                VehicleCategory = payload.VehicleCategory.Trim().ToUpper(),
                ModelYearMin = payload.ModelYearMin,
                ModelYearMax = payload.ModelYearMax,
                SurchargePerKm = payload.SurchargePerKm,
                GuaranteedPerformanceKmL = payload.GuaranteedPerformanceKmL,
                EmptyReturnDiscountPercentage = payload.EmptyReturnDiscountPercentage,
                RequiresGpsTracking = payload.RequiresGpsTracking,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            await _dbContext.CommercialAgreementVehicleCategoryRates.AddAsync(entity, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<CommercialAgreementVehicleCategoryRateDto>.Success(new CommercialAgreementVehicleCategoryRateDto(
                entity.Id,
                entity.CustomerAgreementId,
                entity.VehicleCategory,
                entity.ModelYearMin,
                entity.ModelYearMax,
                entity.SurchargePerKm,
                entity.GuaranteedPerformanceKmL,
                entity.EmptyReturnDiscountPercentage,
                entity.RequiresGpsTracking
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al agregar tarifa de categoría vehicular a convenio.");
            return Result<CommercialAgreementVehicleCategoryRateDto>.Failure("Ocurrió un error al agregar la tarifa por categoría vehicular.");
        }
    }
}
