using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FiscalAudit.DTOs;
using Vortex.Application.Features.FiscalAudit.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class ImssFiscalConfrontaService : IImssFiscalConfrontaService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;

    public ImssFiscalConfrontaService(VortexDbContext context, ITenantPolicyProvider policyProvider)
    {
        _context = context;
        _policyProvider = policyProvider;
    }

    public async Task<Result<FiscalAuditKpisDto>> GetKpisAsync(int companyId)
    {

        var totalBatches = await _context.ImssConfrontaBatches.CountAsync(x => x.CompanyId == companyId);
        var openDiscrepancies = await _context.ImssConfrontaDiscrepancies.CountAsync(x => x.CompanyId == companyId && x.Status == "OPEN");
        var pendingCedulas = await _context.ImssDeterminationCedulas.CountAsync(x => x.CompanyId == companyId && x.PaymentStatus == "PENDING");
        var annualAdjustments = await _context.AnnualTaxAdjustmentRecords.CountAsync(x => x.CompanyId == companyId);
        var configuredLayouts = await _context.GenericLayoutMasters.CountAsync(x => x.CompanyId == companyId && x.IsActive);
        var auditedXmls = await _context.XmlCfdiAuditRecords.CountAsync(x => x.CompanyId == companyId);
        var totalCedulasMxn = await _context.ImssDeterminationCedulas
            .Where(x => x.CompanyId == companyId && x.PaymentStatus == "PENDING")
            .SumAsync(x => (decimal?)x.TotalAmountPayableMxn) ?? 0m;
        var totalIsrFavorMxn = await _context.AnnualTaxAdjustmentRecords
            .Where(x => x.CompanyId == companyId)
            .SumAsync(x => (decimal?)x.BalanceInFavorMxn) ?? 0m;

        return Result<FiscalAuditKpisDto>.Success(new FiscalAuditKpisDto(
            totalBatches,
            openDiscrepancies,
            pendingCedulas,
            annualAdjustments,
            configuredLayouts,
            auditedXmls,
            totalCedulasMxn,
            totalIsrFavorMxn));
    }
}
