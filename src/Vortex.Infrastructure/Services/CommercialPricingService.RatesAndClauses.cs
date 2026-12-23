using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialPricingService
{
    public async Task<List<PricingRatePerKilometerConfigDto>> GetRateConfigsAsync(int? companyId = null, bool activeOnly = true, CancellationToken cancellationToken = default)
    {
        var query = _context.PricingRatePerKilometerConfigs.AsNoTracking();
        if (companyId.HasValue)
            query = query.Where(r => r.CompanyId == companyId.Value);

        if (activeOnly)
            query = query.Where(r => r.IsActive);

        var list = await query.OrderBy(r => r.MinDistanceKm).ToListAsync(cancellationToken);
        return list.Select(r => new PricingRatePerKilometerConfigDto(
            r.Id,
            r.CompanyId,
            r.RateMatrixCode,
            r.VehicleConfiguration,
            r.MinDistanceKm,
            r.MaxDistanceKm,
            r.BaseRatePerKm,
            r.LoadedRatePerKm,
            r.EmptyRatePerKm,
            r.MinChargeFlatRate,
            r.FuelIndexBasePrice,
            r.IsActive,
            r.EffectiveStartDateUtc,
            r.EffectiveEndDateUtc,
            r.Description
        )).ToList();
    }

    public async Task<Result<PricingRatePerKilometerConfigDto>> CreateRateConfigAsync(CreatePricingRateConfigDto dto, CancellationToken cancellationToken = default)
    {
        var valResult = await _createRateConfigValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<PricingRatePerKilometerConfigDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var entity = new PricingRatePerKilometerConfig
        {
            CompanyId = dto.CompanyId,
            RateMatrixCode = dto.RateMatrixCode,
            VehicleConfiguration = dto.VehicleConfiguration,
            MinDistanceKm = dto.MinDistanceKm,
            MaxDistanceKm = dto.MaxDistanceKm,
            BaseRatePerKm = dto.BaseRatePerKm,
            LoadedRatePerKm = dto.LoadedRatePerKm,
            EmptyRatePerKm = dto.EmptyRatePerKm,
            MinChargeFlatRate = dto.MinChargeFlatRate,
            FuelIndexBasePrice = dto.FuelIndexBasePrice,
            IsActive = true,
            EffectiveStartDateUtc = DateTime.UtcNow,
            Description = dto.Description,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "PRICING_ADMIN"
        };

        _context.PricingRatePerKilometerConfigs.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<PricingRatePerKilometerConfigDto>.Success(new PricingRatePerKilometerConfigDto(
            entity.Id,
            entity.CompanyId,
            entity.RateMatrixCode,
            entity.VehicleConfiguration,
            entity.MinDistanceKm,
            entity.MaxDistanceKm,
            entity.BaseRatePerKm,
            entity.LoadedRatePerKm,
            entity.EmptyRatePerKm,
            entity.MinChargeFlatRate,
            entity.FuelIndexBasePrice,
            entity.IsActive,
            entity.EffectiveStartDateUtc,
            entity.EffectiveEndDateUtc,
            entity.Description
        ));
    }

    public async Task<List<CommercialManeuverRateDto>> GetManeuverRatesAsync(int? companyId = null, bool activeOnly = true, CancellationToken cancellationToken = default)
    {
        var query = _context.CommercialManeuverRates.AsNoTracking();
        if (companyId.HasValue)
            query = query.Where(m => m.CompanyId == companyId.Value);

        if (activeOnly)
            query = query.Where(m => m.IsActive);

        var list = await query.OrderBy(m => m.ConceptName).ToListAsync(cancellationToken);
        return list.Select(m => new CommercialManeuverRateDto(
            m.Id,
            m.CompanyId,
            m.ConceptCode,
            m.ConceptName,
            m.ServiceType,
            m.DefaultChargeAmount,
            m.UnitOfMeasurement,
            m.RequiresCustomerAuthorization,
            m.IsActive,
            m.Notes
        )).ToList();
    }

    public async Task<Result<CommercialManeuverRateDto>> CreateManeuverRateAsync(CreateCommercialManeuverRateDto dto, CancellationToken cancellationToken = default)
    {
        var valResult = await _createManeuverRateValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<CommercialManeuverRateDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var entity = new CommercialManeuverRate
        {
            CompanyId = dto.CompanyId,
            ConceptCode = dto.ConceptCode,
            ConceptName = dto.ConceptName,
            ServiceType = dto.ServiceType,
            DefaultChargeAmount = dto.DefaultChargeAmount,
            UnitOfMeasurement = dto.UnitOfMeasurement,
            RequiresCustomerAuthorization = dto.RequiresCustomerAuthorization,
            IsActive = true,
            Notes = dto.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "PRICING_ADMIN"
        };

        _context.CommercialManeuverRates.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<CommercialManeuverRateDto>.Success(new CommercialManeuverRateDto(
            entity.Id,
            entity.CompanyId,
            entity.ConceptCode,
            entity.ConceptName,
            entity.ServiceType,
            entity.DefaultChargeAmount,
            entity.UnitOfMeasurement,
            entity.RequiresCustomerAuthorization,
            entity.IsActive,
            entity.Notes
        ));
    }

    public async Task<List<CommercialQuotationTemplateClauseDto>> GetTemplateClausesAsync(int? companyId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.CommercialQuotationTemplateClauses.AsNoTracking();
        if (companyId.HasValue)
            query = query.Where(c => c.CompanyId == companyId.Value);

        var list = await query.OrderBy(c => c.DisplayOrder).ToListAsync(cancellationToken);
        return list.Select(c => new CommercialQuotationTemplateClauseDto(
            c.Id,
            c.CompanyId,
            c.ClauseCode,
            c.Title,
            c.ClauseBody,
            c.DisplayOrder,
            c.IsMandatory,
            c.IsActive
        )).ToList();
    }

    public async Task<Result<CommercialQuotationTemplateClauseDto>> CreateTemplateClauseAsync(CreateQuotationClauseDto dto, CancellationToken cancellationToken = default)
    {
        var valResult = await _createClauseValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<CommercialQuotationTemplateClauseDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var entity = new CommercialQuotationTemplateClause
        {
            CompanyId = dto.CompanyId,
            ClauseCode = dto.ClauseCode,
            Title = dto.Title,
            ClauseBody = dto.ClauseBody,
            DisplayOrder = dto.DisplayOrder,
            IsMandatory = dto.IsMandatory,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "LEGAL_PRICING"
        };

        _context.CommercialQuotationTemplateClauses.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<CommercialQuotationTemplateClauseDto>.Success(new CommercialQuotationTemplateClauseDto(
            entity.Id,
            entity.CompanyId,
            entity.ClauseCode,
            entity.Title,
            entity.ClauseBody,
            entity.DisplayOrder,
            entity.IsMandatory,
            entity.IsActive
        ));
    }

    private static CommercialPricingQuotationDto MapToQuotationDto(CommercialPricingQuotation q)
    {
        return new CommercialPricingQuotationDto(
            q.Id,
            q.CompanyId,
            q.QuotationFolio,
            q.CustomerCode,
            q.CustomerName,
            q.CustomerContactEmail,
            q.CustomerContactPhone,
            q.OriginLocationName,
            q.OriginState,
            q.DestinationLocationName,
            q.DestinationState,
            q.DistanceKm,
            q.VehicleConfigurationType,
            q.CargoType,
            q.WeightTons,
            q.BaseFreightPrice,
            q.FuelSurchargeAmount,
            q.TollEstimateAmount,
            q.ManeuversAmount,
            q.AdditionalServicesAmount,
            q.TotalFreightOffered,
            q.EstimatedTotalCost,
            q.TargetMarginPercent,
            q.QuotedMarginPercent,
            q.Currency,
            q.ExchangeRate,
            q.ValidityDays,
            q.QuotationDateUtc,
            q.ExpirationDateUtc,
            q.Status,
            q.AuthorizedByUser,
            q.AuthorizedAtUtc,
            q.SecondAuthorizedByUser,
            q.SecondAuthorizedAtUtc,
            q.RejectionReason,
            q.ConvertedToAgreementCode,
            q.ConvertedAtUtc,
            q.DigitalSecurityHashSha256,
            q.TermsAndConditionsNotes,
            q.SalesRepresentativeUser,
            q.CreatedAtUtc,
            q.RouteStretches?.Select(s => new QuotationRouteStretchItemDto(
                s.Id,
                s.CommercialPricingQuotationId,
                s.StretchOrder,
                s.OriginCity,
                s.DestinationCity,
                s.StretchDistanceKm,
                s.TollEstimatedCost,
                s.FuelEstimatedCost,
                s.DriverEstimatedCost,
                s.StretchPrice,
                s.IsEmptyReturnStretch
            )).ToList()
        );
    }
}
