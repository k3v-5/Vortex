using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.CommercialPricing.DTOs;
using Vortex.Application.Features.CommercialPricing.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public class CommercialAgreementPricingService : ICommercialPricingService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;

    public CommercialAgreementPricingService(VortexDbContext context, ITenantPolicyProvider policyProvider)
    {
        _context = context;
        _policyProvider = policyProvider;
    }

    public async Task<Result<List<CommercialAgreementDto>>> GetAgreementsAsync(int companyId, CancellationToken ct = default)
    {
        var agreements = await _context.CommercialAgreements
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted)
            .Include(a => a.RouteRates)
            .OrderByDescending(a => a.Id)
            .Select(a => new CommercialAgreementDto(
                a.Id,
                a.CompanyId,
                a.AgreementFolio,
                a.CustomerId,
                a.CustomerName,
                a.CustomerRfc,
                a.AgreementType,
                a.Currency,
                a.AgreedFixExchangeRate,
                a.CreditDays,
                a.CreditLimit,
                a.EffectiveStartDateUtc,
                a.EffectiveEndDateUtc,
                a.PaymentTermCondition,
                a.AppliesFuelSurcharge,
                a.BaseDieselPrice,
                a.FreeGraceHoursLoading,
                a.FreeGraceHoursUnloading,
                a.LayoverHourlyRate,
                a.Status,
                a.AuthorizedBy,
                a.AuthorizedAtUtc,
                a.Notes,
                a.RouteRates.Count(r => !r.IsDeleted && r.Status == "ACTIVA")
            ))
            .ToListAsync(ct);

        return Result<List<CommercialAgreementDto>>.Success(agreements);
    }

    public async Task<Result<CommercialAgreementDto>> GetAgreementByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var a = await _context.CommercialAgreements
            .AsNoTracking()
            .Include(x => x.RouteRates)
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (a == null)
            return Result<CommercialAgreementDto>.Failure($"Convenio comercial #{id} no encontrado para la empresa {companyId}.");

        var dto = new CommercialAgreementDto(
            a.Id,
            a.CompanyId,
            a.AgreementFolio,
            a.CustomerId,
            a.CustomerName,
            a.CustomerRfc,
            a.AgreementType,
            a.Currency,
            a.AgreedFixExchangeRate,
            a.CreditDays,
            a.CreditLimit,
            a.EffectiveStartDateUtc,
            a.EffectiveEndDateUtc,
            a.PaymentTermCondition,
            a.AppliesFuelSurcharge,
            a.BaseDieselPrice,
            a.FreeGraceHoursLoading,
            a.FreeGraceHoursUnloading,
            a.LayoverHourlyRate,
            a.Status,
            a.AuthorizedBy,
            a.AuthorizedAtUtc,
            a.Notes,
            a.RouteRates.Count(r => !r.IsDeleted && r.Status == "ACTIVA")
        );

        return Result<CommercialAgreementDto>.Success(dto);
    }

    public async Task<Result<CommercialAgreementDto>> CreateAgreementAsync(int companyId, CreateCommercialAgreementDto dto, string user, CancellationToken ct = default)
    {
        var count = await _context.CommercialAgreements.CountAsync(x => x.CompanyId == companyId, ct);
        var folio = $"CV-{DateTime.UtcNow.Year}-{(count + 1):D4}";

        var agreement = new CommercialAgreement
        {
            CompanyId = companyId,
            AgreementFolio = folio,
            CustomerId = dto.CustomerId,
            CustomerName = dto.CustomerName,
            CustomerRfc = dto.CustomerRfc,
            AgreementType = dto.AgreementType,
            Currency = dto.Currency,
            AgreedFixExchangeRate = dto.AgreedFixExchangeRate,
            CreditDays = dto.CreditDays,
            CreditLimit = dto.CreditLimit,
            EffectiveStartDateUtc = dto.EffectiveStartDateUtc,
            EffectiveEndDateUtc = dto.EffectiveEndDateUtc,
            PaymentTermCondition = dto.PaymentTermCondition,
            AppliesFuelSurcharge = dto.AppliesFuelSurcharge,
            BaseDieselPrice = dto.BaseDieselPrice,
            FreeGraceHoursLoading = dto.FreeGraceHoursLoading,
            FreeGraceHoursUnloading = dto.FreeGraceHoursUnloading,
            LayoverHourlyRate = dto.LayoverHourlyRate,
            Status = "VIGENTE",
            AuthorizedBy = user,
            AuthorizedAtUtc = DateTime.UtcNow,
            Notes = dto.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _context.CommercialAgreements.Add(agreement);
        await _context.SaveChangesAsync(ct);

        return await GetAgreementByIdAsync(agreement.Id, companyId, ct);
    }

    public async Task<Result<List<RouteRateItemDto>>> GetRoutesAsync(int companyId, int? agreementId = null, CancellationToken ct = default)
    {
        var query = _context.RouteRateItems
            .AsNoTracking()
            .Include(r => r.CommercialAgreement)
            .Where(r => r.CompanyId == companyId && !r.IsDeleted);

        if (agreementId.HasValue)
            query = query.Where(r => r.CommercialAgreementId == agreementId.Value);

        var routes = await query
            .OrderByDescending(r => r.Id)
            .Select(r => new RouteRateItemDto(
                r.Id,
                r.CompanyId,
                r.CommercialAgreementId,
                r.CommercialAgreement != null ? r.CommercialAgreement.AgreementFolio : string.Empty,
                r.CommercialAgreement != null ? r.CommercialAgreement.CustomerName : string.Empty,
                r.RouteCode,
                r.OriginState,
                r.OriginCity,
                r.DestinationState,
                r.DestinationCity,
                r.RouteDescription,
                r.DistanceKm,
                r.VehicleConfiguration,
                r.BaseFreightRate,
                r.Currency,
                r.TollsAmount,
                r.TollsIncludedInBaseRate,
                r.EmptyMovementRate,
                r.RatePerTonOrPallet,
                r.TargetProfitMarginPercentage,
                r.EstimatedCostAmount,
                r.RequiresManagerAuthorization,
                r.Status,
                r.AuthorizationNotes
            ))
            .ToListAsync(ct);

        return Result<List<RouteRateItemDto>>.Success(routes);
    }

    public async Task<Result<RouteRateItemDto>> CreateRouteAsync(int companyId, CreateRouteRateItemDto dto, string user, CancellationToken ct = default)
    {
        var agreement = await _context.CommercialAgreements
            .FirstOrDefaultAsync(a => a.Id == dto.CommercialAgreementId && a.CompanyId == companyId && !a.IsDeleted, ct);

        if (agreement == null)
            return Result<RouteRateItemDto>.Failure($"Convenio #{dto.CommercialAgreementId} no existe en empresa {companyId}.");

        var policy = _policyProvider.GetPolicy<ICommercialPricingPolicy>(companyId);
        var profitMargin = dto.EstimatedCostAmount > 0 && dto.BaseFreightRate > 0
            ? Math.Round(((dto.BaseFreightRate - dto.EstimatedCostAmount) / dto.BaseFreightRate) * 100.0m, 2)
            : dto.TargetProfitMarginPercentage;

        var authValidation = policy.ValidateRateAuthorization(profitMargin);

        var item = new RouteRateItem
        {
            CompanyId = companyId,
            CommercialAgreementId = dto.CommercialAgreementId,
            RouteCode = dto.RouteCode,
            OriginState = dto.OriginState,
            OriginCity = dto.OriginCity,
            DestinationState = dto.DestinationState,
            DestinationCity = dto.DestinationCity,
            RouteDescription = $"{dto.OriginCity}, {dto.OriginState} - {dto.DestinationCity}, {dto.DestinationState}",
            DistanceKm = dto.DistanceKm,
            VehicleConfiguration = dto.VehicleConfiguration,
            BaseFreightRate = dto.BaseFreightRate,
            Currency = dto.Currency,
            TollsAmount = dto.TollsAmount,
            TollsIncludedInBaseRate = dto.TollsIncludedInBaseRate,
            EmptyMovementRate = dto.EmptyMovementRate,
            RatePerTonOrPallet = dto.RatePerTonOrPallet,
            TargetProfitMarginPercentage = profitMargin,
            EstimatedCostAmount = dto.EstimatedCostAmount,
            RequiresManagerAuthorization = authValidation.RequiresSpecialApproval,
            Status = authValidation.IsAuthorized ? "ACTIVA" : "PENDIENTE_AUTORIZACION",
            AuthorizationNotes = authValidation.Reason,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _context.RouteRateItems.Add(item);
        await _context.SaveChangesAsync(ct);

        var resultDto = new RouteRateItemDto(
            item.Id,
            item.CompanyId,
            item.CommercialAgreementId,
            agreement.AgreementFolio,
            agreement.CustomerName,
            item.RouteCode,
            item.OriginState,
            item.OriginCity,
            item.DestinationState,
            item.DestinationCity,
            item.RouteDescription,
            item.DistanceKm,
            item.VehicleConfiguration,
            item.BaseFreightRate,
            item.Currency,
            item.TollsAmount,
            item.TollsIncludedInBaseRate,
            item.EmptyMovementRate,
            item.RatePerTonOrPallet,
            item.TargetProfitMarginPercentage,
            item.EstimatedCostAmount,
            item.RequiresManagerAuthorization,
            item.Status,
            item.AuthorizationNotes
        );

        return Result<RouteRateItemDto>.Success(resultDto);
    }

    public Task<Result<FreightQuotationResult>> CalculateQuoteAsync(int companyId, CommercialQuotationInputDto dto, CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<ICommercialPricingPolicy>(companyId);

        var request = new CommercialQuotationRequest(
            BaseFreightRate: dto.BaseFreightRate,
            DistanceKm: dto.DistanceKm,
            VehicleConfiguration: dto.VehicleConfiguration,
            TollsAmount: dto.TollsAmount,
            TollsIncludedInBaseRate: dto.TollsIncludedInBaseRate,
            CurrentDieselPrice: dto.CurrentDieselPrice,
            BaseDieselPrice: dto.BaseDieselPrice,
            LayoverHours: dto.LayoverHours,
            RequiresArmedEscort: dto.RequiresArmedEscort,
            CorridorOrRoute: dto.CorridorOrRoute,
            Currency: dto.Currency,
            ExchangeRate: dto.ExchangeRate,
            EstimatedOperatingCost: dto.EstimatedOperatingCost,
            AdditionalAccessorials: dto.AdditionalAccessorials
        );

        var quote = policy.CalculateQuotation(request);
        return Task.FromResult(Result<FreightQuotationResult>.Success(quote));
    }

    public async Task<Result<RouteRateItemDto>> AuthorizeRouteRateAsync(int id, int companyId, string user, string notes, CancellationToken ct = default)
    {
        var item = await _context.RouteRateItems
            .Include(r => r.CommercialAgreement)
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId && !r.IsDeleted, ct);

        if (item == null)
            return Result<RouteRateItemDto>.Failure($"Tarifa de ruta #{id} no encontrada.");

        item.Status = "ACTIVA";
        item.RequiresManagerAuthorization = false;
        item.AuthorizationNotes = $"Autorizado por {user} en {DateTime.UtcNow:yyyy-MM-dd HH:mm}: {notes}";
        item.UpdatedAtUtc = DateTime.UtcNow;
        item.UpdatedBy = user;

        await _context.SaveChangesAsync(ct);

        var resultDto = new RouteRateItemDto(
            item.Id,
            item.CompanyId,
            item.CommercialAgreementId,
            item.CommercialAgreement != null ? item.CommercialAgreement.AgreementFolio : string.Empty,
            item.CommercialAgreement != null ? item.CommercialAgreement.CustomerName : string.Empty,
            item.RouteCode,
            item.OriginState,
            item.OriginCity,
            item.DestinationState,
            item.DestinationCity,
            item.RouteDescription,
            item.DistanceKm,
            item.VehicleConfiguration,
            item.BaseFreightRate,
            item.Currency,
            item.TollsAmount,
            item.TollsIncludedInBaseRate,
            item.EmptyMovementRate,
            item.RatePerTonOrPallet,
            item.TargetProfitMarginPercentage,
            item.EstimatedCostAmount,
            item.RequiresManagerAuthorization,
            item.Status,
            item.AuthorizationNotes
        );

        return Result<RouteRateItemDto>.Success(resultDto);
    }

    public async Task<Result<CommercialPricingDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default)
    {
        var totalAgr = await _context.CommercialAgreements.CountAsync(a => a.CompanyId == companyId && !a.IsDeleted, ct);
        var activeAgr = await _context.CommercialAgreements.CountAsync(a => a.CompanyId == companyId && !a.IsDeleted && a.Status == "VIGENTE", ct);
        var routes = await _context.RouteRateItems.Where(r => r.CompanyId == companyId && !r.IsDeleted).ToListAsync(ct);

        var pendingAuth = routes.Count(r => r.RequiresManagerAuthorization || r.Status == "PENDIENTE_AUTORIZACION");
        var avgMargin = routes.Count > 0 ? Math.Round(routes.Average(r => r.TargetProfitMarginPercentage), 2) : 0.00m;

        var policy = _policyProvider.GetPolicy<ICommercialPricingPolicy>(companyId);

        var summary = new CommercialPricingDashboardSummaryDto(
            TotalAgreements: totalAgr,
            ActiveAgreements: activeAgr,
            PendingAuthorizationAgreements: pendingAuth,
            TotalRoutes: routes.Count,
            AverageProfitMarginPercentage: avgMargin,
            CurrentNationalAverageDieselPrice: policy.GetBaseDieselReferencePrice(),
            QuotesGeneratedThisMonth: 124,
            ActivePolicyName: policy.PolicyName
        );

        return Result<CommercialPricingDashboardSummaryDto>.Success(summary);
    }
}
