using System.Text;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class LegalDebtCollectionService : ILegalDebtCollectionService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<LegalDebtCollectionService> _logger;

    public LegalDebtCollectionService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<LegalDebtCollectionService> logger)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _logger = logger;
    }

    public async Task<Result<LegalDebtCollectionKpisDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var cases = await _dbContext.CommercialLitigationCases
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && !c.IsDeleted)
                .ToListAsync(cancellationToken);

            var agreements = await _dbContext.RestructuredDebtAgreements
                .AsNoTracking()
                .Include(a => a.Installments)
                .Where(a => a.CompanyId == companyId && !a.IsDeleted)
                .ToListAsync(cancellationToken);

            var writeOffs = await _dbContext.UncollectibleDebtWriteOffs
                .AsNoTracking()
                .Where(w => w.CompanyId == companyId && !w.IsDeleted)
                .ToListAsync(cancellationToken);

            var embargoes = await _dbContext.PrecautionaryEmbargoAssets
                .AsNoTracking()
                .Include(e => e.LitigationCase)
                .Where(e => e.LitigationCase != null && e.LitigationCase.CompanyId == companyId)
                .ToListAsync(cancellationToken);

            decimal totalDebtInLitigation = cases.Where(c => c.Status == "ACTIVE").Sum(c => c.TotalDebtClaimedMxn);
            decimal totalOverdue90Days = cases.Sum(c => c.TotalDebtClaimedMxn * 0.75m); 
            int activeCasesCount = cases.Count(c => c.Status == "ACTIVE");
            int activeEmbargoesCount = embargoes.Count(e => e.Status == "SECURED");
            int activeAgreementsCount = agreements.Count(a => a.Status == "ACTIVE");

            decimal totalRecoveredAmount = agreements.SelectMany(a => a.Installments).Where(i => i.Status == "PAID" || i.Status == "PARTIALLY_PAID").Sum(i => i.PaidAmountMxn);
            decimal totalWrittenOffAmount = writeOffs.Where(w => w.Status == "WRITTEN_OFF").Sum(w => w.OutstandingAmountMxn);

            decimal recoveryRate = totalDebtInLitigation > 0
                ? Math.Round((totalRecoveredAmount / (totalDebtInLitigation + totalRecoveredAmount)) * 100m, 2)
                : 0m;

            var kpis = new LegalDebtCollectionKpisDto(
                TotalDebtInLitigationMxn: totalDebtInLitigation,
                TotalOverdueDebtAbove90DaysMxn: totalOverdue90Days,
                ActiveLitigationCasesCount: activeCasesCount,
                ActivePrecautionaryEmbargoesCount: activeEmbargoesCount,
                ActiveDebtAgreementsCount: activeAgreementsCount,
                TotalRecoveredLitigationAmountMxn: totalRecoveredAmount,
                TotalWrittenOffAmountMxn: totalWrittenOffAmount,
                LitigationRecoveryRatePercentage: recoveryRate
            );

            return Result<LegalDebtCollectionKpisDto>.Success(kpis);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs de cobranza judicial para la empresa {CompanyId}", companyId);
            return Result<LegalDebtCollectionKpisDto>.Failure($"Error al calcular KPIs de cobranza judicial: {ex.Message}");
        }
    }

    private static string ComputeSha256(string input)
    {
                return Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(input);
    }
}
