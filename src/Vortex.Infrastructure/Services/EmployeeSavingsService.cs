using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSavingsService : IEmployeeSavingsService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateSavingsFundCycleDto> _createCycleValidator;
    private readonly IValidator<UpdateSavingsFundCycleDto> _updateCycleValidator;
    private readonly IValidator<EnrollEmployeeSavingsAccountDto> _enrollAccountValidator;
    private readonly IValidator<UpdateEmployeeSavingsAccountDto> _updateAccountValidator;
    private readonly IValidator<CreateSavingsBeneficiaryDto> _createBeneficiaryValidator;
    private readonly IValidator<CreateSavingsContributionDto> _createContributionValidator;
    private readonly IValidator<RequestSavingsLoanDto> _requestLoanValidator;
    private readonly IValidator<AuthorizeSavingsLoanDto> _authorizeLoanValidator;
    private readonly IValidator<DisburseSavingsLoanDto> _disburseLoanValidator;
    private readonly IValidator<RecordSavingsLoanPaymentDto> _recordPaymentValidator;

    public EmployeeSavingsService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateSavingsFundCycleDto> createCycleValidator,
        IValidator<UpdateSavingsFundCycleDto> updateCycleValidator,
        IValidator<EnrollEmployeeSavingsAccountDto> enrollAccountValidator,
        IValidator<UpdateEmployeeSavingsAccountDto> updateAccountValidator,
        IValidator<CreateSavingsBeneficiaryDto> createBeneficiaryValidator,
        IValidator<CreateSavingsContributionDto> createContributionValidator,
        IValidator<RequestSavingsLoanDto> requestLoanValidator,
        IValidator<AuthorizeSavingsLoanDto> authorizeLoanValidator,
        IValidator<DisburseSavingsLoanDto> disburseLoanValidator,
        IValidator<RecordSavingsLoanPaymentDto> recordPaymentValidator)
    {
        _context = context;
        _policyProvider = policyProvider;
        _createCycleValidator = createCycleValidator;
        _updateCycleValidator = updateCycleValidator;
        _enrollAccountValidator = enrollAccountValidator;
        _updateAccountValidator = updateAccountValidator;
        _createBeneficiaryValidator = createBeneficiaryValidator;
        _createContributionValidator = createContributionValidator;
        _requestLoanValidator = requestLoanValidator;
        _authorizeLoanValidator = authorizeLoanValidator;
        _disburseLoanValidator = disburseLoanValidator;
        _recordPaymentValidator = recordPaymentValidator;
    }

    public async Task<IEnumerable<SavingsFundCycleDto>> GetSavingsCyclesAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var query = _context.SavingsFundCycles.AsNoTracking().Where(c => c.CompanyId == targetCompanyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(c => c.Status == status);
        }

        var list = await query.OrderByDescending(c => c.StartDateUtc).ToListAsync(cancellationToken);
        return list.Select(MapToCycleDto);
    }

    public async Task<SavingsFundCycleDto?> GetSavingsCycleByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var cycle = await _context.SavingsFundCycles.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == targetCompanyId, cancellationToken);

        return cycle != null ? MapToCycleDto(cycle) : null;
    }

    public async Task<SavingsFundCycleDto> CreateSavingsCycleAsync(CreateSavingsFundCycleDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _createCycleValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;

        var entity = new SavingsFundCycle
        {
            CompanyId = targetCompanyId,
            CycleCode = dto.CycleCode.Trim().ToUpperInvariant(),
            CycleName = dto.CycleName.Trim(),
            StartDateUtc = dto.StartDateUtc,
            EndDateUtc = dto.EndDateUtc,
            SettlementDateUtc = dto.SettlementDateUtc,
            MaxMonthlySavingsAmount = dto.MaxMonthlySavingsAmount,
            AnnualLoanInterestRatePercentage = dto.AnnualLoanInterestRatePercentage,
            Status = "ACTIVO",
            PresidentUserId = dto.PresidentUserId?.Trim(),
            TreasurerUserId = dto.TreasurerUserId?.Trim(),
            CommissionerUserId = dto.CommissionerUserId?.Trim(),
            Notes = dto.Notes
        };

        _context.SavingsFundCycles.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToCycleDto(entity);
    }

    public async Task<SavingsFundCycleDto> UpdateSavingsCycleAsync(int id, UpdateSavingsFundCycleDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _updateCycleValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;

        var entity = await _context.SavingsFundCycles
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == targetCompanyId, cancellationToken);

        if (entity == null)
            throw new KeyNotFoundException($"Ciclo de caja de ahorro #{id} no encontrado.");

        entity.CycleName = dto.CycleName.Trim();
        entity.SettlementDateUtc = dto.SettlementDateUtc;
        entity.Status = dto.Status.Trim();
        entity.Notes = dto.Notes;

        await _context.SaveChangesAsync(cancellationToken);
        return MapToCycleDto(entity);
    }

    public async Task<EmployeeSavingsDashboardSummaryDto> GetDashboardSummaryAsync(int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;

        var activeCycles = await _context.SavingsFundCycles
            .CountAsync(c => c.CompanyId == targetCompanyId && c.Status == "ACTIVO", cancellationToken);

        var enrolledEmployees = await _context.EmployeeSavingsAccounts
            .CountAsync(a => a.CompanyId == targetCompanyId && a.Status == "ACTIVO", cancellationToken);

        var totalSavingsBalance = await _context.EmployeeSavingsAccounts
            .Where(a => a.CompanyId == targetCompanyId)
            .SumAsync(a => a.TotalAccumulatedSavings, cancellationToken);

        var totalYieldPaid = await _context.EmployeeSavingsAccounts
            .Where(a => a.CompanyId == targetCompanyId)
            .SumAsync(a => a.TotalAccumulatedInterest, cancellationToken);

        var loans = await _context.SavingsLoans
            .Where(l => l.CompanyId == targetCompanyId)
            .ToListAsync(cancellationToken);

        var activeLoansCount = loans.Count(l => l.Status == "DISPERSADO" || l.Status == "EN_AMORTIZACION");
        var outstandingBalance = loans.Where(l => l.Status == "DISPERSADO" || l.Status == "EN_AMORTIZACION").Sum(l => l.OutstandingBalance);
        var pendingApprovals = loans.Count(l => l.Status == "SOLICITADO");

        var firstDayOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var disbursedThisMonth = loans
            .Where(l => (l.Status == "DISPERSADO" || l.Status == "EN_AMORTIZACION" || l.Status == "LIQUIDADO") && l.LoanDateUtc >= firstDayOfMonth)
            .Sum(l => l.PrincipalAmount);

        return new EmployeeSavingsDashboardSummaryDto(
            TotalActiveCycles: activeCycles,
            TotalEnrolledEmployees: enrolledEmployees,
            TotalSavingsFundBalance: totalSavingsBalance,
            TotalYieldInterestPaid: totalYieldPaid,
            ActiveLoansCount: activeLoansCount,
            TotalOutstandingLoansBalance: outstandingBalance,
            PendingCommitteeAuthorizationsCount: pendingApprovals,
            TotalDisbursedLoansThisMonth: disbursedThisMonth
        );
    }

    private static SavingsFundCycleDto MapToCycleDto(SavingsFundCycle c) => new(
        c.Id,
        c.CompanyId,
        c.CycleCode,
        c.CycleName,
        c.StartDateUtc,
        c.EndDateUtc,
        c.SettlementDateUtc,
        c.MaxMonthlySavingsAmount,
        c.AnnualLoanInterestRatePercentage,
        c.Status,
        c.PresidentUserId,
        c.TreasurerUserId,
        c.CommissionerUserId,
        c.Notes,
        c.CreatedAtUtc
    );
}
