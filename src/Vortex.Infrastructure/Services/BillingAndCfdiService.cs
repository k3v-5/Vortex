using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services
{
    public partial class BillingAndCfdiService : IBillingAndCfdiService
    {
        private readonly VortexDbContext _dbContext;
        private readonly ILogger<BillingAndCfdiService> _logger;
        private readonly ITenantPolicyProvider? _tenantPolicyProvider;
        private static readonly IBillingAndCartaPortePolicy _defaultPolicy = new DefaultBillingAndCartaPortePolicy();

        public BillingAndCfdiService(
            VortexDbContext dbContext,
            ILogger<BillingAndCfdiService> logger,
            ITenantPolicyProvider? tenantPolicyProvider = null)
        {
            _dbContext = dbContext;
            _logger = logger;
            _tenantPolicyProvider = tenantPolicyProvider;
        }

        private IBillingAndCartaPortePolicy GetPolicyForCompany(long companyId)
        {
            if (_tenantPolicyProvider != null)
            {
                return _tenantPolicyProvider.GetPolicy<IBillingAndCartaPortePolicy>((int)companyId);
            }

            return _defaultPolicy;
        }

        public async Task<Result<BillingKpisSummaryDto>> GetBillingKpisAsync(long companyId)
        {
            try
            {
                var now = DateTime.UtcNow;
                var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

                var cfdisQuery = _dbContext.CfdiBillingDocuments.Where(x => x.CompanyId == companyId);
                var monthlyCfdis = await cfdisQuery
                    .Where(x => x.FechaEmision >= startOfMonth)
                    .ToListAsync();

                var totalCount = monthlyCfdis.Count;
                var totalInvoicedMxn = monthlyCfdis
                    .Where(x => x.EstadoTimbrado == "TimbradoSAT")
                    .Sum(x => x.Total * (x.Moneda == "USD" ? x.TipoCambio : 1.0m));

                var cpCount = await _dbContext.CfdiCartaPorteSupplements
                    .CountAsync(x => x.CompanyId == companyId);

                var pendingCancelCount = await _dbContext.CfdiCancellationRequests
                    .CountAsync(x => x.CompanyId == companyId && x.EstatusCancelacion == "EnProceso");

                var retentions = await _dbContext.CfdiRetentionPayments
                    .Where(x => x.CompanyId == companyId && x.FechaExpedicion >= startOfMonth)
                    .ToListAsync();

                var retentionsCount = retentions.Count;
                var totalRetainedTax = retentions.Sum(x => x.MontoTotRet);

                var kpis = new BillingKpisSummaryDto(
                    TotalCfdisCurrentMonth: totalCount,
                    TotalInvoicedCurrentMonthMxn: totalInvoicedMxn,
                    TimbradasCartaPorteCount: cpCount,
                    ActiveCancellationRequestsCount: pendingCancelCount,
                    RetencionesTimbradasCount: retentionsCount,
                    TotalRetainedTaxCurrentMonthMxn: totalRetainedTax
                );

                return Result<BillingKpisSummaryDto>.Success(kpis);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculando KPIs de facturación y CFDI para empresa {CompanyId}", companyId);
                return Result<BillingKpisSummaryDto>.Failure($"Error al obtener KPIs de facturación: {ex.Message}");
            }
        }
    }
}
