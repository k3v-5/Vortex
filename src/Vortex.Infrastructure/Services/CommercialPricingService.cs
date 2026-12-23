using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Common;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class CommercialPricingService : ICommercialPricingService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateCommercialPricingQuotationDto> _createQuotationValidator;
    private readonly IValidator<CalculateRoutePricingQuoteDto> _calcRouteQuoteValidator;
    private readonly IValidator<AuthorizeCommercialQuotationDto> _authQuotationValidator;
    private readonly IValidator<ConvertToCommercialAgreementDto> _convertAgreementValidator;
    private readonly IValidator<RejectCommercialQuotationDto> _rejectQuotationValidator;
    private readonly IValidator<CreatePricingRateConfigDto> _createRateConfigValidator;
    private readonly IValidator<CreateCommercialManeuverRateDto> _createManeuverRateValidator;
    private readonly IValidator<CreateQuotationClauseDto> _createClauseValidator;

    public CommercialPricingService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateCommercialPricingQuotationDto> createQuotationValidator,
        IValidator<CalculateRoutePricingQuoteDto> calcRouteQuoteValidator,
        IValidator<AuthorizeCommercialQuotationDto> authQuotationValidator,
        IValidator<ConvertToCommercialAgreementDto> convertAgreementValidator,
        IValidator<RejectCommercialQuotationDto> rejectQuotationValidator,
        IValidator<CreatePricingRateConfigDto> createRateConfigValidator,
        IValidator<CreateCommercialManeuverRateDto> createManeuverRateValidator,
        IValidator<CreateQuotationClauseDto> createClauseValidator)
    {
        _context = context;
        _policyProvider = policyProvider;
        _createQuotationValidator = createQuotationValidator;
        _calcRouteQuoteValidator = calcRouteQuoteValidator;
        _authQuotationValidator = authQuotationValidator;
        _convertAgreementValidator = convertAgreementValidator;
        _rejectQuotationValidator = rejectQuotationValidator;
        _createRateConfigValidator = createRateConfigValidator;
        _createManeuverRateValidator = createManeuverRateValidator;
        _createClauseValidator = createClauseValidator;
    }

    public async Task<CommercialPricingSummaryKpiDto> GetSummaryAsync(int? companyId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.CommercialPricingQuotations.AsQueryable();
        if (companyId.HasValue)
            query = query.Where(q => q.CompanyId == companyId.Value);

        var totalCount = await query.CountAsync(cancellationToken);
        var pendingCount = await query.CountAsync(q => q.Status == PricingQuotationStatus.PendingMarginApproval || q.Status == PricingQuotationStatus.Calculated, cancellationToken);
        var approvedCount = await query.CountAsync(q => q.Status == PricingQuotationStatus.Approved, cancellationToken);
        var convertedCount = await query.CountAsync(q => q.Status == PricingQuotationStatus.ConvertedToAgreement, cancellationToken);
        var expiredCount = await query.CountAsync(q => q.Status == PricingQuotationStatus.Expired || (q.ExpirationDateUtc < DateTime.UtcNow && q.Status != PricingQuotationStatus.ConvertedToAgreement), cancellationToken);

        var totalQuoted = await query.SumAsync(q => q.TotalFreightOffered, cancellationToken);
        var totalConverted = await query.Where(q => q.Status == PricingQuotationStatus.ConvertedToAgreement).SumAsync(q => q.TotalFreightOffered, cancellationToken);

        var avgMargin = totalCount > 0 ? await query.AverageAsync(q => q.QuotedMarginPercent, cancellationToken) : 0m;

        var rateQuery = _context.PricingRatePerKilometerConfigs.AsQueryable();
        var maneuverQuery = _context.CommercialManeuverRates.AsQueryable();
        if (companyId.HasValue)
        {
            rateQuery = rateQuery.Where(r => r.CompanyId == companyId.Value);
            maneuverQuery = maneuverQuery.Where(m => m.CompanyId == companyId.Value);
        }

        var activeRatesCount = await rateQuery.CountAsync(r => r.IsActive, cancellationToken);
        var activeManeuversCount = await maneuverQuery.CountAsync(m => m.IsActive, cancellationToken);

        return new CommercialPricingSummaryKpiDto(
            totalCount,
            pendingCount,
            approvedCount,
            convertedCount,
            expiredCount,
            Math.Round(totalQuoted, 2),
            Math.Round(avgMargin, 2),
            Math.Round(totalConverted, 2),
            activeRatesCount,
            activeManeuversCount
        );
    }

    public async Task<List<CommercialPricingQuotationDto>> GetQuotationsAsync(
        int? companyId = null,
        string? filtro = null,
        string? customerCode = null,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.CommercialPricingQuotations
            .Include(q => q.RouteStretches)
            .AsNoTracking();

        if (companyId.HasValue)
            query = query.Where(q => q.CompanyId == companyId.Value);

        if (!string.IsNullOrWhiteSpace(customerCode))
            query = query.Where(q => q.CustomerCode == customerCode);

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<PricingQuotationStatus>(status, true, out var statusEnum))
            query = query.Where(q => q.Status == statusEnum);

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            filtro = filtro.Trim().ToLower();
            query = query.Where(q =>
                q.QuotationFolio.ToLower().Contains(filtro) ||
                q.CustomerName.ToLower().Contains(filtro) ||
                q.OriginLocationName.ToLower().Contains(filtro) ||
                q.DestinationLocationName.ToLower().Contains(filtro));
        }

        var list = await query.OrderByDescending(q => q.CreatedAtUtc).ToListAsync(cancellationToken);
        return list.Select(MapToQuotationDto).ToList();
    }

    public async Task<Result<CommercialPricingQuotationDto>> GetQuotationByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.CommercialPricingQuotations
            .Include(q => q.RouteStretches)
            .AsNoTracking();

        if (companyId.HasValue)
            query = query.Where(q => q.CompanyId == companyId.Value);

        var quotation = await query.FirstOrDefaultAsync(q => q.Id == id, cancellationToken);
        if (quotation == null)
            return Result<CommercialPricingQuotationDto>.Failure($"No se encontró la cotización con ID {id}.");

        return Result<CommercialPricingQuotationDto>.Success(MapToQuotationDto(quotation));
    }

    private static string ComputeSha256(string raw)
    {
        return Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(raw);
    }
}
