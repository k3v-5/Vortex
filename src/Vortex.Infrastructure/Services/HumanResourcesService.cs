using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class HumanResourcesService : IHumanResourcesService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<HumanResourcesService> _logger;

    public HumanResourcesService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ILogger<HumanResourcesService> logger)
    {
        _context = context;
        _policyProvider = policyProvider;
        _logger = logger;
    }

    public async Task<Result<HumanResourcesDashboardSummaryDto>> GetDashboardSummaryAsync(int? companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            int effectiveCompanyId = companyId ?? 1;

            var vacationBalances = await _context.EmployeeVacationBalances
                .Where(b => b.CompanyId == effectiveCompanyId && !b.IsDeleted)
                .ToListAsync(cancellationToken);

            var vacationRequests = await _context.EmployeeVacationRequests
                .Where(r => r.CompanyId == effectiveCompanyId && !r.IsDeleted)
                .ToListAsync(cancellationToken);

            var laborIncidents = await _context.EmployeeLaborIncidents
                .Where(i => i.CompanyId == effectiveCompanyId && !i.IsDeleted)
                .ToListAsync(cancellationToken);

            var medicalDisabilities = await _context.EmployeeMedicalDisabilities
                .Where(d => d.CompanyId == effectiveCompanyId && !d.IsDeleted)
                .ToListAsync(cancellationToken);

            var annualBonuses = await _context.AnnualBonusCalculations
                .Where(b => b.CompanyId == effectiveCompanyId && !b.IsDeleted)
                .ToListAsync(cancellationToken);

            var ptuDistributions = await _context.ProfitSharingDistributions
                .Where(p => p.CompanyId == effectiveCompanyId && !p.IsDeleted)
                .ToListAsync(cancellationToken);

            int totalEmployees = vacationBalances.Count;
            int pendingRequests = vacationRequests.Count(r => r.Status == VacationRequestStatus.Solicitada || r.Status == VacationRequestStatus.AprobadaJefe);
            int onVacation = vacationRequests.Count(r => r.Status == VacationRequestStatus.EnGoce || (r.Status == VacationRequestStatus.AutorizadaRH && r.StartDateUtc <= DateTime.UtcNow && r.EndDateUtc >= DateTime.UtcNow));
            int incidentsMonth = laborIncidents.Count(i => i.IncidentDateUtc.Month == DateTime.UtcNow.Month && i.IncidentDateUtc.Year == DateTime.UtcNow.Year);
            int unjustifiedAbsences = laborIncidents.Count(i => i.IncidentType == LaborIncidentType.FaltaInjustificada && i.IncidentDateUtc.Month == DateTime.UtcNow.Month && i.IncidentDateUtc.Year == DateTime.UtcNow.Year);
            int activeDisabilities = medicalDisabilities.Count(d => d.Status != MedicalDisabilityStatus.AltaMedica && d.Status != MedicalDisabilityStatus.Rechazada);

            decimal totalBonusPayable = annualBonuses.Where(b => b.Status != "DISPERSADO").Sum(b => b.NetBonusAmountToPay);
            decimal totalPtuPayable = ptuDistributions.Where(p => p.Status != "DISPERSADO").Sum(p => p.NetPtuAmountToPay);

            decimal availability = totalEmployees > 0
                ? Math.Round(((decimal)(totalEmployees - (onVacation + activeDisabilities)) / totalEmployees) * 100, 2)
                : 100m;

            var summary = new HumanResourcesDashboardSummaryDto(
                totalEmployees,
                pendingRequests,
                onVacation,
                incidentsMonth,
                unjustifiedAbsences,
                activeDisabilities,
                totalBonusPayable,
                totalPtuPayable,
                Math.Max(0, availability)
            );

            return Result<HumanResourcesDashboardSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar dashboard de Recursos Humanos");
            return Result<HumanResourcesDashboardSummaryDto>.Failure($"Error al generar resumen de RH: {ex.Message}");
        }
    }
}
