using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.CommercialAgreements;

public sealed class CommercialAgreementsCoreService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ILogger _logger;

    public CommercialAgreementsCoreService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ILogger logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantPolicyProvider = tenantPolicyProvider ?? throw new ArgumentNullException(nameof(tenantPolicyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<List<CommercialFreightAgreementDto>>> GetAgreementsAsync(int companyId, string? status = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.CommercialFreightAgreements.Where(a => a.CompanyId == companyId && !a.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(a => a.Status == status);
            }

            var agreements = await query.OrderByDescending(a => a.Id).ToListAsync(cancellationToken);
            var agreementIds = agreements.Select(a => a.Id).ToList();

            var routeItems = await _dbContext.AgreementRouteTariffItems
                .Where(r => r.CompanyId == companyId && agreementIds.Contains(r.CommercialFreightAgreementId) && !r.IsDeleted)
                .ToListAsync(cancellationToken);

            var dtos = agreements.Select(a => new CommercialFreightAgreementDto(
                a.Id,
                a.CompanyId,
                a.CustomerId,
                a.AgreementName,
                a.AgreementFolio,
                a.AgreementName,
                a.AgreementType,
                a.StartDateUtc,
                a.EndDateUtc,
                a.Status,
                a.Currency,
                a.FuelSurchargeBasePercentage,
                a.TollsIncluded,
                a.ManueversIncluded,
                a.MinimumMonthlyBillingAmount,
                a.PaymentCreditTermsDays,
                a.ApprovedBy,
                a.ApprovedAtUtc,
                a.SuspensionReason,
                routeItems.Where(r => r.CommercialFreightAgreementId == a.Id).Select(r => new AgreementRouteTariffItemDto(
                    r.Id,
                    r.CommercialFreightAgreementId,
                    r.RouteCode,
                    r.OriginCity,
                    r.OriginState,
                    r.DestinationCity,
                    r.DestinationState,
                    r.DistanceKm,
                    r.VehicleType,
                    r.AgreedBaseRate,
                    r.RatePerKm,
                    r.EmptyKmRate,
                    r.LoadingHoursFree,
                    r.UnloadingHoursFree,
                    r.DemurrageRatePerHour,
                    r.IsActive
                )).ToList()
            )).ToList();

            return Result<List<CommercialFreightAgreementDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar convenios para empresa {CompanyId}", companyId);
            return Result<List<CommercialFreightAgreementDto>>.Failure("Error al consultar convenios.");
        }
    }

    public async Task<Result<CommercialFreightAgreementDto>> GetAgreementByIdAsync(int companyId, int agreementId, CancellationToken cancellationToken = default)
    {
        try
        {
            var a = await _dbContext.CommercialFreightAgreements
                .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == agreementId && !x.IsDeleted, cancellationToken);

            if (a == null)
                return Result<CommercialFreightAgreementDto>.Failure("Convenio comercial no encontrado.");

            var routeItems = await _dbContext.AgreementRouteTariffItems
                .Where(r => r.CompanyId == companyId && r.CommercialFreightAgreementId == a.Id && !r.IsDeleted)
                .ToListAsync(cancellationToken);

            var dto = new CommercialFreightAgreementDto(
                a.Id,
                a.CompanyId,
                a.CustomerId,
                a.AgreementName,
                a.AgreementFolio,
                a.AgreementName,
                a.AgreementType,
                a.StartDateUtc,
                a.EndDateUtc,
                a.Status,
                a.Currency,
                a.FuelSurchargeBasePercentage,
                a.TollsIncluded,
                a.ManueversIncluded,
                a.MinimumMonthlyBillingAmount,
                a.PaymentCreditTermsDays,
                a.ApprovedBy,
                a.ApprovedAtUtc,
                a.SuspensionReason,
                routeItems.Select(r => new AgreementRouteTariffItemDto(
                    r.Id,
                    r.CommercialFreightAgreementId,
                    r.RouteCode,
                    r.OriginCity,
                    r.OriginState,
                    r.DestinationCity,
                    r.DestinationState,
                    r.DistanceKm,
                    r.VehicleType,
                    r.AgreedBaseRate,
                    r.RatePerKm,
                    r.EmptyKmRate,
                    r.LoadingHoursFree,
                    r.UnloadingHoursFree,
                    r.DemurrageRatePerHour,
                    r.IsActive
                )).ToList()
            );

            return Result<CommercialFreightAgreementDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar convenio {AgreementId}", agreementId);
            return Result<CommercialFreightAgreementDto>.Failure("Error al consultar convenio.");
        }
    }

    public async Task<Result<CommercialFreightAgreementDto>> CreateAgreementAsync(int companyId, CreateCommercialFreightAgreementRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            _ = _tenantPolicyProvider.GetPolicy<ICommercialAgreementsPricingPolicy>(companyId);

            var count = await _dbContext.CommercialFreightAgreements.CountAsync(a => a.CompanyId == companyId, cancellationToken);
            var folio = $"CONV-{DateTime.UtcNow.Year}-{(count + 1):D5}";

            var agreement = new CommercialFreightAgreement
            {
                CompanyId = companyId,
                CustomerId = request.CustomerId,
                AgreementFolio = folio,
                AgreementName = request.AgreementName,
                AgreementType = request.AgreementType,
                StartDateUtc = request.StartDateUtc,
                EndDateUtc = request.EndDateUtc,
                Status = "BORRADOR",
                Currency = request.Currency,
                FuelSurchargeBasePercentage = request.FuelSurchargeBasePercentage,
                TollsIncluded = request.TollsIncluded,
                ManueversIncluded = request.ManueversIncluded,
                MinimumMonthlyBillingAmount = request.MinimumMonthlyBillingAmount,
                PaymentCreditTermsDays = request.PaymentCreditTermsDays,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };

            _dbContext.CommercialFreightAgreements.Add(agreement);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new CommercialFreightAgreementDto(
                agreement.Id,
                agreement.CompanyId,
                agreement.CustomerId,
                request.CustomerName,
                agreement.AgreementFolio,
                agreement.AgreementName,
                agreement.AgreementType,
                agreement.StartDateUtc,
                agreement.EndDateUtc,
                agreement.Status,
                agreement.Currency,
                agreement.FuelSurchargeBasePercentage,
                agreement.TollsIncluded,
                agreement.ManueversIncluded,
                agreement.MinimumMonthlyBillingAmount,
                agreement.PaymentCreditTermsDays,
                null,
                null,
                null,
                new List<AgreementRouteTariffItemDto>()
            );

            return Result<CommercialFreightAgreementDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear convenio para cliente {CustomerId}", request.CustomerId);
            return Result<CommercialFreightAgreementDto>.Failure("Error al crear convenio.");
        }
    }
}
