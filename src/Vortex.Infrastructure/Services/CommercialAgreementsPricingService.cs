using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Application.Features.CommercialAgreementsPricing.Services;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService : ICommercialAgreementsPricingService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ILogger<CommercialAgreementsPricingService> _logger;

    public CommercialAgreementsPricingService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ILogger<CommercialAgreementsPricingService> logger)
    {
        _dbContext = dbContext;
        _tenantPolicyProvider = tenantPolicyProvider;
        _logger = logger;
    }

    public async Task<Result<PricingAgreementKpisDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var activeAgreements = await _dbContext.CommercialFreightAgreements
                .Where(a => a.CompanyId == companyId && (a.Status == "AUTORIZADO" || a.Status == "VIGENTE"))
                .CountAsync(cancellationToken);

            var pendingQuotes = await _dbContext.FreightPricingQuotes
                .Where(q => q.CompanyId == companyId && (q.Status == "BORRADOR" || q.Status == "ENVIADA_CLIENTE"))
                .CountAsync(cancellationToken);

            var nowUtc = DateTime.UtcNow;
            var startOfMonth = new DateTime(nowUtc.Year, nowUtc.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var acceptedThisMonth = await _dbContext.FreightPricingQuotes
                .Where(q => q.CompanyId == companyId && q.Status == "ACEPTADA" && q.UpdatedAtUtc >= startOfMonth)
                .CountAsync(cancellationToken);

            var totalAgreed = await _dbContext.CommercialFreightAgreements
                .Where(a => a.CompanyId == companyId && !a.IsDeleted)
                .SumAsync(a => a.MinimumMonthlyBillingAmount, cancellationToken);

            var avgMargin = await _dbContext.FreightPricingSimulations
                .Where(s => s.CompanyId == companyId && !s.IsDeleted)
                .Select(s => (double?)s.TargetProfitMarginPercentage)
                .AverageAsync(cancellationToken) ?? 20.0;

            var kpis = new PricingAgreementKpisDto(
                ActiveCommercialAgreementsCount: activeAgreements,
                PendingQuotesCount: pendingQuotes,
                AcceptedQuotesThisMonthCount: acceptedThisMonth,
                AverageProfitMarginPercent: (decimal)Math.Round(avgMargin, 2),
                TotalAgreedPipelineAmount: totalAgreed
            );

            return Result<PricingAgreementKpisDto>.Success(kpis);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs de pricing y convenios para empresa {CompanyId}", companyId);
            return Result<PricingAgreementKpisDto>.Failure($"Error al calcular KPIs: {ex.Message}");
        }
    }
}
