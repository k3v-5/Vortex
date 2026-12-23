using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.CostAccountingAndBudget.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class CostAccountingAndBudgetService
{
    public async Task<Result<List<FuelTypeCatalogLegacyDto>>> GetFuelTypesCatalogLegacyAsync(
        int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var lookupItems = await _dbContext.CommercialPricingLookupItems
                .AsNoTracking()
                .Where(l => l.CompanyId == companyId && !l.IsDeleted && l.IsActive && l.LookupType == "FUEL_TYPE")
                .OrderBy(l => l.Code)
                .Select(l => new FuelTypeCatalogLegacyDto(l.Code, l.Name))
                .ToListAsync(cancellationToken);

            if (lookupItems.Count > 0)
            {
                return Result<List<FuelTypeCatalogLegacyDto>>.Success(lookupItems);
            }

            var existingFuelTypes = await _dbContext.TaxFuelIepsCostParameters
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId && !p.IsDeleted)
                .Select(p => new { p.FuelTypeId, p.FuelTypeDescription })
                .Distinct()
                .OrderBy(p => p.FuelTypeId)
                .ToListAsync(cancellationToken);

            var mapped = existingFuelTypes
                .Select(x => new FuelTypeCatalogLegacyDto(x.FuelTypeId.ToString(), x.FuelTypeDescription))
                .ToList();

            return Result<List<FuelTypeCatalogLegacyDto>>.Success(mapped);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar catálogo de tipos de combustible en empresa {CompanyId}", companyId);
            return Result<List<FuelTypeCatalogLegacyDto>>.Failure("Error al consultar el catálogo de tipos de combustible.");
        }
    }

    public async Task<Result<TaxFuelIepsCostParameterDto>> GetTaxFuelIepsByIdLegacyAsync(
        int companyId, int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbContext.TaxFuelIepsCostParameters
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == id && !p.IsDeleted, cancellationToken);

            if (entity == null)
            {
                return Result<TaxFuelIepsCostParameterDto>.Failure("No se encontró el parámetro de costo IEPS solicitado.");
            }

            return Result<TaxFuelIepsCostParameterDto>.Success(MapTaxFuelIepsToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar parámetro IEPS {Id} en empresa {CompanyId}", id, companyId);
            return Result<TaxFuelIepsCostParameterDto>.Failure("Error al consultar el parámetro de costo IEPS.");
        }
    }

    public async Task<Result<TaxFuelIepsCostParameterDto>> UpdateTaxFuelIepsLegacyAsync(
        int companyId, int id, SaveTaxFuelIepsLegacyRequest request, string userName, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _tenantPolicyProvider.GetPolicy<ICostAccountingAndBudgetPolicy>(companyId);
            var validation = policy.ValidateFuelIepsQuota(request.IncentiveAmountPerLiter, request.QuotaAmountPerLiter, companyId);
            if (!validation.IsValid)
            {
                return Result<TaxFuelIepsCostParameterDto>.Failure(validation.Reason);
            }

            var entity = await _dbContext.TaxFuelIepsCostParameters
                .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == id && !p.IsDeleted, cancellationToken);

            if (entity == null)
            {
                return Result<TaxFuelIepsCostParameterDto>.Failure("No se pudo guardar el costo IEPS");
            }

            entity.FuelTypeId = request.FuelTypeId;
            entity.FuelTypeDescription = request.FuelTypeDescription?.Trim() ?? string.Empty;
            entity.DecreeDateUtc = request.DecreeDateUtc;
            entity.EffectiveStartDateUtc = request.EffectiveStartDateUtc;
            entity.EffectiveEndDateUtc = request.EffectiveEndDateUtc;
            entity.IncentiveAmountPerLiter = request.IncentiveAmountPerLiter;
            entity.QuotaAmountPerLiter = request.QuotaAmountPerLiter;
            entity.LegalDecreeReference = request.LegalDecreeReference?.Trim() ?? string.Empty;
            entity.Observations = request.Observations?.Trim() ?? string.Empty;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = !string.IsNullOrWhiteSpace(request.User) ? request.User.Trim() : userName;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<TaxFuelIepsCostParameterDto>.Success(MapTaxFuelIepsToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar parámetro IEPS {Id} en empresa {CompanyId}", id, companyId);
            return Result<TaxFuelIepsCostParameterDto>.Failure("No se pudo guardar el costo IEPS");
        }
    }

    public async Task<Result<string>> DeleteTaxFuelIepsLegacyAsync(
        int companyId, int id, string userName, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _dbContext.TaxFuelIepsCostParameters
                .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == id && !p.IsDeleted, cancellationToken);

            if (entity == null)
            {
                return Result<string>.Failure("No se pudo eliminar el costo IEPS");
            }

            entity.IsDeleted = true;
            entity.DeletedAtUtc = DateTime.UtcNow;
            entity.DeletedBy = string.IsNullOrWhiteSpace(userName) ? "SYSTEM" : userName.Trim();
            entity.Status = "Inactivo";

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<string>.Success("Costo IEPS eliminado correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar parámetro IEPS {Id} en empresa {CompanyId}", id, companyId);
            return Result<string>.Failure("No se pudo eliminar el costo IEPS");
        }
    }

    private static TaxFuelIepsCostParameterDto MapTaxFuelIepsToDto(Domain.Entities.TaxFuelIepsCostParameter entity) =>
        new(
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
            entity.CreatedAtUtc);
}
