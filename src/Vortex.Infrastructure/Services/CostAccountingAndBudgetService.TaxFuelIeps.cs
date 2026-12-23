using Vortex.Application.Features.CostAccountingAndBudget.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class CostAccountingAndBudgetService
{
    public async Task<Result<PagedResult<TaxFuelIepsCostParameterDto>>> GetTaxFuelIepsParametersAsync(int companyId, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.TaxFuelIepsCostParameters
                .Where(p => p.CompanyId == companyId && !p.IsDeleted);

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderByDescending(p => p.EffectiveStartDateUtc)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new TaxFuelIepsCostParameterDto(
                    p.Id,
                    p.CompanyId,
                    p.FuelTypeId,
                    p.FuelTypeDescription,
                    p.DecreeDateUtc,
                    p.EffectiveStartDateUtc,
                    p.EffectiveEndDateUtc,
                    p.IncentiveAmountPerLiter,
                    p.QuotaAmountPerLiter,
                    p.QuotaAmountPerLiter - p.IncentiveAmountPerLiter,
                    p.LegalDecreeReference,
                    p.Observations,
                    p.Status,
                    p.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<PagedResult<TaxFuelIepsCostParameterDto>>.Success(new PagedResult<TaxFuelIepsCostParameterDto>(items, totalCount, pageNumber, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar parámetros de costo IEPS para CompanyId {CompanyId}", companyId);
            return Result<PagedResult<TaxFuelIepsCostParameterDto>>.Failure("Error al consultar los parámetros de costo IEPS de combustible.");
        }
    }

    public async Task<Result<TaxFuelIepsCostParameterDto>> CreateTaxFuelIepsParameterAsync(CreateTaxFuelIepsCostParameterRequest request, string userName, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _tenantPolicyProvider.GetPolicy<ICostAccountingAndBudgetPolicy>(request.CompanyId);
            var validation = policy.ValidateFuelIepsQuota(request.IncentiveAmountPerLiter, request.QuotaAmountPerLiter, request.CompanyId);
            if (!validation.IsValid)
            {
                return Result<TaxFuelIepsCostParameterDto>.Failure(validation.Reason);
            }

            var entity = new TaxFuelIepsCostParameter
            {
                CompanyId = request.CompanyId,
                FuelTypeId = request.FuelTypeId,
                FuelTypeDescription = request.FuelTypeDescription.Trim(),
                DecreeDateUtc = request.DecreeDateUtc,
                EffectiveStartDateUtc = request.EffectiveStartDateUtc,
                EffectiveEndDateUtc = request.EffectiveEndDateUtc,
                IncentiveAmountPerLiter = request.IncentiveAmountPerLiter,
                QuotaAmountPerLiter = request.QuotaAmountPerLiter,
                LegalDecreeReference = request.LegalDecreeReference ?? string.Empty,
                Observations = request.Observations ?? string.Empty,
                Status = "Vigente",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = userName
            };

            _dbContext.TaxFuelIepsCostParameters.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<TaxFuelIepsCostParameterDto>.Success(new TaxFuelIepsCostParameterDto(
                entity.Id,
                entity.CompanyId,
                entity.FuelTypeId,
                entity.FuelTypeDescription,
                entity.DecreeDateUtc,
                entity.EffectiveStartDateUtc,
                entity.EffectiveEndDateUtc,
                entity.IncentiveAmountPerLiter,
                entity.QuotaAmountPerLiter,
                entity.QuotaAmountPerLiter - entity.IncentiveAmountPerLiter,
                entity.LegalDecreeReference,
                entity.Observations,
                entity.Status,
                entity.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear parámetro IEPS para combustible {Fuel}", request.FuelTypeDescription);
            return Result<TaxFuelIepsCostParameterDto>.Failure("No se pudo registrar el parámetro fiscal de IEPS.");
        }
    }
}
