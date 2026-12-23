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
    public async Task<Result<List<CommercialPricingParameterDto>>> GetParametersAsync(string? search = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var companyId = _tenantContext.CurrentCompanyId;
            var query = _dbContext.CommercialPricingParameters.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(p => p.Code.ToLower().Contains(term) || p.Name.ToLower().Contains(term));
            }

            var items = await query
                .OrderBy(p => p.Code)
                .Select(p => new CommercialPricingParameterDto(
                    p.Id,
                    p.CompanyId,
                    p.Code,
                    p.Name,
                    p.Description,
                    p.UnitOfMeasure,
                    p.IsMandatory,
                    p.AddLoadingCost,
                    p.AddUnloadingCost,
                    p.DivideRouteKm,
                    p.DivideRouteHours,
                    p.IsDefaultConfiguration,
                    p.CalculationRule,
                    p.CurrentValue,
                    p.EffectiveStartDate,
                    p.IsActive
                ))
                .ToListAsync(cancellationToken);

            return Result<List<CommercialPricingParameterDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar los parámetros de pricing comercial.");
            return Result<List<CommercialPricingParameterDto>>.Failure("No fue posible obtener los parámetros de pricing comercial.");
        }
    }

    public async Task<Result<CommercialPricingParameterDto>> GetParameterByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var param = await _dbContext.CommercialPricingParameters
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

            if (param == null)
                return Result<CommercialPricingParameterDto>.Failure($"No se encontró el parámetro con ID {id}.");

            return Result<CommercialPricingParameterDto>.Success(new CommercialPricingParameterDto(
                param.Id,
                param.CompanyId,
                param.Code,
                param.Name,
                param.Description,
                param.UnitOfMeasure,
                param.IsMandatory,
                param.AddLoadingCost,
                param.AddUnloadingCost,
                param.DivideRouteKm,
                param.DivideRouteHours,
                param.IsDefaultConfiguration,
                param.CalculationRule,
                param.CurrentValue,
                param.EffectiveStartDate,
                param.IsActive
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar el parámetro {Id}.", id);
            return Result<CommercialPricingParameterDto>.Failure("Error al consultar el parámetro de pricing.");
        }
    }

    public async Task<Result<CommercialPricingParameterDto>> CreateOrUpdateParameterAsync(CreateOrUpdateCommercialPricingParameterPayload payload, string user, CancellationToken cancellationToken = default)
    {
        var validation = await _paramValidator.ValidateAsync(payload, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CommercialPricingParameterDto>.Failure(string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var companyId = _tenantContext.CurrentCompanyId;
            CommercialPricingParameter? entity = null;

            if (payload.Id.HasValue && payload.Id.Value > 0)
            {
                entity = await _dbContext.CommercialPricingParameters
                    .FirstOrDefaultAsync(p => p.Id == payload.Id.Value, cancellationToken);

                if (entity == null)
                    return Result<CommercialPricingParameterDto>.Failure($"No se encontró el parámetro con ID {payload.Id.Value}.");

                entity.Code = payload.Code.Trim();
                entity.Name = payload.Name.Trim();
                entity.Description = payload.Description.Trim();
                entity.UnitOfMeasure = payload.UnitOfMeasure.Trim();
                entity.IsMandatory = payload.IsMandatory;
                entity.AddLoadingCost = payload.AddLoadingCost;
                entity.AddUnloadingCost = payload.AddUnloadingCost;
                entity.DivideRouteKm = payload.DivideRouteKm;
                entity.DivideRouteHours = payload.DivideRouteHours;
                entity.IsDefaultConfiguration = payload.IsDefaultConfiguration;
                entity.CalculationRule = payload.CalculationRule.Trim();
                entity.CurrentValue = payload.CurrentValue;
                entity.EffectiveStartDate = payload.EffectiveStartDate;
                entity.UpdatedAtUtc = DateTime.UtcNow;
                entity.UpdatedBy = user;
            }
            else
            {
                var codeExists = await _dbContext.CommercialPricingParameters
                    .AnyAsync(p => p.Code.ToLower() == payload.Code.Trim().ToLower(), cancellationToken);

                if (codeExists)
                    return Result<CommercialPricingParameterDto>.Failure($"Ya existe un parámetro configurado con el código '{payload.Code}'.");

                entity = new CommercialPricingParameter
                {
                    CompanyId = companyId,
                    Code = payload.Code.Trim(),
                    Name = payload.Name.Trim(),
                    Description = payload.Description.Trim(),
                    UnitOfMeasure = payload.UnitOfMeasure.Trim(),
                    IsMandatory = payload.IsMandatory,
                    AddLoadingCost = payload.AddLoadingCost,
                    AddUnloadingCost = payload.AddUnloadingCost,
                    DivideRouteKm = payload.DivideRouteKm,
                    DivideRouteHours = payload.DivideRouteHours,
                    IsDefaultConfiguration = payload.IsDefaultConfiguration,
                    CalculationRule = payload.CalculationRule.Trim(),
                    CurrentValue = payload.CurrentValue,
                    EffectiveStartDate = payload.EffectiveStartDate ?? DateTime.UtcNow,
                    IsActive = true,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user
                };

                await _dbContext.CommercialPricingParameters.AddAsync(entity, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<CommercialPricingParameterDto>.Success(new CommercialPricingParameterDto(
                entity.Id,
                entity.CompanyId,
                entity.Code,
                entity.Name,
                entity.Description,
                entity.UnitOfMeasure,
                entity.IsMandatory,
                entity.AddLoadingCost,
                entity.AddUnloadingCost,
                entity.DivideRouteKm,
                entity.DivideRouteHours,
                entity.IsDefaultConfiguration,
                entity.CalculationRule,
                entity.CurrentValue,
                entity.EffectiveStartDate,
                entity.IsActive
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar el parámetro de pricing.");
            return Result<CommercialPricingParameterDto>.Failure("Ocurrió un error al guardar el parámetro de pricing comercial.");
        }
    }
}
