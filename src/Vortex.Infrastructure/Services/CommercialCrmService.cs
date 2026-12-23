using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.CommercialCrm.Dtos;
using Vortex.Application.Features.CommercialCrm.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class CommercialCrmService : ICommercialCrmService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ILogger<CommercialCrmService> _logger;

    public CommercialCrmService(
        VortexDbContext dbContext,
        ITenantPolicyProvider tenantPolicyProvider,
        ILogger<CommercialCrmService> logger)
    {
        _dbContext = dbContext;
        _tenantPolicyProvider = tenantPolicyProvider;
        _logger = logger;
    }


    private static string ComputeTokenHash(string rawData) =>
        Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(rawData + ":VTX-CRM-SALT");

    public async Task<Result<CommercialCrmDashboardKpis>> GetDashboardKpisAsync(int companyId, CancellationToken ct = default)
    {

        int totalAccounts = await _dbContext.CrmCompanyAccounts.CountAsync(c => c.CompanyId == companyId && c.AccountStatus == "ACTIVE_CUSTOMER", ct);
        int openQuotations = await _dbContext.CommercialFreightQuotations.CountAsync(q => q.CompanyId == companyId && (q.QuotationStatus == "DRAFT" || q.QuotationStatus == "SUBMITTED"), ct);
        decimal pipelineVolume = await _dbContext.CommercialFreightQuotations.Where(q => q.CompanyId == companyId && q.QuotationStatus != "REJECTED" && q.QuotationStatus != "EXPIRED").SumAsync(q => (decimal?)q.TotalAmount, ct) ?? 0m;
        int activeAgreements = await _dbContext.CommercialSalesAgreements.CountAsync(a => a.CompanyId == companyId && a.AgreementStatus == "AUTHORIZED", ct);
        int pendingAgreements = await _dbContext.CommercialSalesAgreements.CountAsync(a => a.CompanyId == companyId && a.AgreementStatus == "PENDING_APPROVAL", ct);
        int scheduledActivities = await _dbContext.CrmActivitySchedules.CountAsync(a => a.CompanyId == companyId && a.ActivityStatus == "SCHEDULED", ct);

        return Result<CommercialCrmDashboardKpis>.Success(new CommercialCrmDashboardKpis(
            TotalActiveAccounts: totalAccounts,
            OpenQuotationsCount: openQuotations,
            PipelineQuotationVolumeMxn: pipelineVolume,
            ActiveSalesAgreementsCount: activeAgreements,
            PendingAgreementsApprovalCount: pendingAgreements,
            ScheduledActivitiesCount: scheduledActivities
        ));
    }
}
