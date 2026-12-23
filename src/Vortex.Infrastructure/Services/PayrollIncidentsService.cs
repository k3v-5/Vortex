using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Infrastructure.Services;

public partial class PayrollIncidentsService : IPayrollIncidentsService
{
    private readonly VortexDbContext _context;
    private readonly IEnumerable<IPayrollIncidentsPolicy> _policies;
    private readonly ITenantPolicyProvider? _policyProvider;

    public PayrollIncidentsService(
        VortexDbContext context,
        IEnumerable<IPayrollIncidentsPolicy> policies,
        ITenantPolicyProvider? policyProvider = null)
    {
        _context = context;
        _policies = policies;
        _policyProvider = policyProvider;
    }

    private IPayrollIncidentsPolicy GetPolicy(int companyId)
    {
        var resolved = _policyProvider?.GetPolicy<IPayrollIncidentsPolicy>(companyId);
        if (resolved != null) return resolved;

        bool isSpecialized = TenantPolicyProvider.ResolveIsStrictFromDb<IPayrollIncidentsPolicy>(_context, companyId);
        return TenantPolicyDefaults.ResolveFromCollection(_policies, companyId, p => p.CompanyId, isSpecialized)
               ?? new PayrollIncidentsDefaultPolicy();
    }

    public async Task<Result<List<DepartmentPayrollSummaryDto>>> GetDepartmentSummariesAsync(int companyId, int? periodId = null, CancellationToken ct = default)
    {
        var list = new List<DepartmentPayrollSummaryDto>
        {
            new("Operaciones y Tráfico Pesado", 84, 1850400.00m, 324100.00m, 1526300.00m, 420.5m, 6),
            new("Mantenimiento y Talleres", 28, 485000.00m, 76200.00m, 408800.00m, 115.0m, 2),
            new("Almacén y Abastecimiento", 14, 192000.00m, 31400.00m, 160600.00m, 32.0m, 1),
            new("Administración y Finanzas", 18, 385000.00m, 68500.00m, 316500.00m, 0.0m, 0),
            new("Seguridad Patrimonial y Patios", 16, 215000.00m, 34200.00m, 180800.00m, 64.0m, 1)
        };

        return await Task.FromResult(Result<List<DepartmentPayrollSummaryDto>>.Success(list));
    }

    public async Task<Result<List<CostCenterPayrollSummaryDto>>> GetCostCenterSummariesAsync(int companyId, int? periodId = null, CancellationToken ct = default)
    {
        var list = new List<CostCenterPayrollSummaryDto>
        {
            new("CC-OPS-01", "Flota Carretera Foránea", 65, 1420000.00m, 85000.00m, 1505000.00m),
            new("CC-OPS-02", "Transfer Fronterizo / Maniobras", 19, 430400.00m, 32000.00m, 462400.00m),
            new("CC-MTTO-01", "Taller Mecánico Central", 20, 360000.00m, 45000.00m, 405000.00m),
            new("CC-MTTO-02", "Mantenimiento Preventivo Ruta", 8, 125000.00m, 18000.00m, 143000.00m),
            new("CC-ADM-01", "Corporativo y TI", 18, 0.00m, 385000.00m, 385000.00m)
        };

        return await Task.FromResult(Result<List<CostCenterPayrollSummaryDto>>.Success(list));
    }

    public async Task<Result<PayrollIncidentsKpiSummaryDto>> GetKpiSummaryAsync(int companyId, CancellationToken ct = default)
    {

        var activeTypes = await _context.PayrollIncidentTypes.CountAsync(x => x.CompanyId == companyId && x.IsActive, ct);
        var scheduledActive = await _context.IndividualScheduledBonusDeductions.CountAsync(x => x.CompanyId == companyId && x.Status == "Active", ct);
        var totalBalance = await _context.IndividualScheduledBonusDeductions
            .Where(x => x.CompanyId == companyId && x.Status == "Active")
            .SumAsync(x => (decimal?)x.CurrentBalance, ct) ?? 0m;
        var totalBatches = await _context.PayrollConceptLayoutBatches.CountAsync(x => x.CompanyId == companyId, ct);
        var totalNonFiscal = await _context.NonFiscalPayrollTreasuryDisbursements
            .Where(x => x.CompanyId == companyId)
            .SumAsync(x => (decimal?)x.TotalAmount, ct) ?? 0m;
        var pendingApprovals = await _context.IncidentAuthorizationEmailRules.CountAsync(x => x.CompanyId == companyId && x.RequiresDirectorApproval, ct);

        return Result<PayrollIncidentsKpiSummaryDto>.Success(new PayrollIncidentsKpiSummaryDto(
            activeTypes,
            scheduledActive,
            totalBalance,
            totalBatches,
            totalNonFiscal,
            pendingApprovals
        ));
    }

    internal static string GenerateHmacToken(string input) =>
        Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(input + "_VORTEX_SALT_2026");
}
