using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Workforce.Dtos;
using Vortex.Application.Features.Workforce.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class WorkforceService : IWorkforceService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<WorkforceService> _logger;

    public WorkforceService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<WorkforceService> logger)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _logger = logger;
    }

    public async Task<Result<WorkforceDashboardKpisDto>> GetDashboardKpisAsync(int companyId, CancellationToken cancellationToken = default)
    {
        await EnsureInitialSeedDataAsync(companyId, cancellationToken);

        var employees = await _dbContext.EmployeeMasters
            .Where(e => e.CompanyId == companyId && !e.IsDeleted)
            .ToListAsync(cancellationToken);

        var totalActive = employees.Count(e => e.EmploymentStatus == "ACTIVE");
        var longHaul = employees.Count(e => e.EmploymentStatus == "ACTIVE" && e.WorkerType == "OPERATOR_LONG_HAUL");
        var local = employees.Count(e => e.EmploymentStatus == "ACTIVE" && e.WorkerType == "OPERATOR_LOCAL");
        var adminMech = employees.Count(e => e.EmploymentStatus == "ACTIVE" && (e.WorkerType == "ADMINISTRATIVE" || e.WorkerType == "MECHANIC" || e.WorkerType == "PATIO_YARD"));

        var openReqs = await _dbContext.StaffRequisitions
            .CountAsync(r => r.CompanyId == companyId && (r.Status == "REQUESTED" || r.Status == "APPROVED" || r.Status == "IN_RECRUITMENT") && !r.IsDeleted, cancellationToken);

        var now = DateTime.UtcNow.Date;
        var in30Days = now.AddDays(30);

        var licenses = await _dbContext.EmployeeDriverLicenses
            .Where(l => l.CompanyId == companyId && !l.IsDeleted)
            .ToListAsync(cancellationToken);

        var expiringLicenses = licenses.Count(l => l.ExpirationDate <= in30Days);
        var expiringMedical = licenses.Count(l => l.MedicalCertificateExpirationDate.HasValue && l.MedicalCertificateExpirationDate.Value <= in30Days);

        var employmentRecords = await _dbContext.EmployeeEmploymentRecords
            .Where(r => r.CompanyId == companyId && !r.IsDeleted)
            .ToListAsync(cancellationToken);

        var monthlyPayrollEst = employmentRecords.Sum(r => r.MonthlyWage > 0 ? r.MonthlyWage : r.DailyWage * 30);

        var kpis = new WorkforceDashboardKpisDto(
            totalActive,
            longHaul,
            local,
            adminMech,
            openReqs,
            expiringMedical,
            expiringLicenses,
            monthlyPayrollEst
        );

        return Result<WorkforceDashboardKpisDto>.Success(kpis);
    }
}
