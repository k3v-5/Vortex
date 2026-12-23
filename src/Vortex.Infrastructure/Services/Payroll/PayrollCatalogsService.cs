using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.Payroll;

public sealed class PayrollCatalogsService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CreatePayrollEnginePerceptionRequest> _createPerceptionValidator;
    private readonly IValidator<CreatePayrollEngineDeductionRequest> _createDeductionValidator;
    private readonly IValidator<PayrollEngineGrossNetSimulationRequest> _simulationValidator;

    public PayrollCatalogsService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        IValidator<CreatePayrollEnginePerceptionRequest> createPerceptionValidator,
        IValidator<CreatePayrollEngineDeductionRequest> createDeductionValidator,
        IValidator<PayrollEngineGrossNetSimulationRequest> simulationValidator)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _createPerceptionValidator = createPerceptionValidator ?? throw new ArgumentNullException(nameof(createPerceptionValidator));
        _createDeductionValidator = createDeductionValidator ?? throw new ArgumentNullException(nameof(createDeductionValidator));
        _simulationValidator = simulationValidator ?? throw new ArgumentNullException(nameof(simulationValidator));
    }

    private int ResolveCompanyId(int? companyId) =>
        companyId ?? (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);

    public async Task<Result<PayrollEngineGrossNetSimulationResponse>> CalculateGrossNetAsync(PayrollEngineGrossNetSimulationRequest request, int? companyId = null, CancellationToken ct = default)
    {
        var validation = await _simulationValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<PayrollEngineGrossNetSimulationResponse>.Failure($"Parámetros de simulación inválidos: {errors}");
        }

        int targetCompanyId = ResolveCompanyId(companyId);
        var policy = _policyProvider.GetPolicy<IPayrollEnginePolicy>(targetCompanyId);
        int days = policy.GetDefaultDaysForPeriod(request.PeriodType);

        decimal grossSalary;
        if (request.IsNetTarget)
        {
            decimal low = request.TargetAmount;
            decimal high = request.TargetAmount * 1.6m;
            decimal mid = (low + high) / 2m;

            for (int iter = 0; iter < 40; iter++)
            {
                mid = (low + high) / 2m;
                decimal sbcSim = policy.CalculateSbc(mid / days, request.YearsSeniority);
                decimal isrSim = policy.CalculateProgressiveIsr(mid, request.PeriodType);
                decimal subSim = policy.CalculateEmploymentSubsidy(mid, request.PeriodType);
                decimal netIsrSim = Math.Max(0m, isrSim - subSim);
                decimal imssSim = policy.CalculateEmployeeImss(sbcSim, days);
                decimal netSim = mid - netIsrSim - imssSim;

                if (Math.Abs(netSim - request.TargetAmount) < 0.05m)
                    break;

                if (netSim < request.TargetAmount)
                    low = mid;
                else
                    high = mid;
            }

            grossSalary = Math.Round(mid, 2);
        }
        else
        {
            grossSalary = Math.Round(request.TargetAmount, 2);
        }

        decimal dailySalary = grossSalary / days;
        decimal sbc = policy.CalculateSbc(dailySalary, request.YearsSeniority);
        decimal isr = policy.CalculateProgressiveIsr(grossSalary, request.PeriodType);
        decimal subsidy = policy.CalculateEmploymentSubsidy(grossSalary, request.PeriodType);
        decimal netIsr = Math.Max(0m, isr - subsidy);
        decimal employeeImss = policy.CalculateEmployeeImss(sbc, days);
        decimal netSalary = Math.Round(grossSalary - netIsr - employeeImss, 2);

        decimal employerImss = policy.CalculateEmployerImss(sbc, days);
        decimal stateTax = policy.CalculateStatePayrollTax(grossSalary);
        decimal infonavit = Math.Round(sbc * days * 0.05m, 2);
        decimal totalEmployerCost = Math.Round(grossSalary + employerImss + stateTax + infonavit, 2);

        return Result<PayrollEngineGrossNetSimulationResponse>.Success(new PayrollEngineGrossNetSimulationResponse(
            grossSalary,
            sbc,
            netIsr,
            subsidy,
            employeeImss,
            netSalary,
            employerImss,
            stateTax,
            totalEmployerCost
        ));
    }

    public async Task<Result<PayrollEnginePerceptionCatalogDto>> CreatePerceptionAsync(CreatePayrollEnginePerceptionRequest request, int? companyId = null, CancellationToken ct = default)
    {
        var validation = await _createPerceptionValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<PayrollEnginePerceptionCatalogDto>.Failure($"Validación fallida al crear percepción: {errors}");
        }

        int targetCompanyId = ResolveCompanyId(companyId);
        var perception = new PayrollEnginePerceptionCatalog
        {
            CompanyId = targetCompanyId,
            Code = request.Code,
            SatKey = request.SatKey,
            Name = request.Name,
            Category = request.Category,
            IsTaxable = request.IsTaxable,
            UmaExemptCap = request.UmaExemptCap,
            DefaultAccountingAccount = request.DefaultAccountingAccount,
            IsActive = true,
            CreatedBy = "SYSTEM"
        };

        _dbContext.PayrollEnginePerceptionCatalogs.Add(perception);
        await _dbContext.SaveChangesAsync(ct);

        return Result<PayrollEnginePerceptionCatalogDto>.Success(new PayrollEnginePerceptionCatalogDto(
            perception.Id,
            perception.CompanyId,
            perception.Code,
            perception.SatKey,
            perception.Name,
            perception.Category,
            perception.IsTaxable,
            perception.UmaExemptCap,
            perception.DefaultAccountingAccount,
            perception.IsActive
        ));
    }

    public async Task<Result<IReadOnlyList<PayrollEnginePerceptionCatalogDto>>> GetPerceptionsAsync(int? companyId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);
        var list = await _dbContext.PayrollEnginePerceptionCatalogs
            .AsNoTracking()
            .Where(p => p.CompanyId == targetCompanyId && p.IsActive)
            .OrderBy(p => p.Code)
            .Select(p => new PayrollEnginePerceptionCatalogDto(
                p.Id,
                p.CompanyId,
                p.Code,
                p.SatKey,
                p.Name,
                p.Category,
                p.IsTaxable,
                p.UmaExemptCap,
                p.DefaultAccountingAccount,
                p.IsActive
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollEnginePerceptionCatalogDto>>.Success(list);
    }

    public async Task<Result<PayrollEngineDeductionCatalogDto>> CreateDeductionAsync(CreatePayrollEngineDeductionRequest request, int? companyId = null, CancellationToken ct = default)
    {
        var validation = await _createDeductionValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<PayrollEngineDeductionCatalogDto>.Failure($"Validación fallida al crear deducción: {errors}");
        }

        int targetCompanyId = ResolveCompanyId(companyId);
        var deduction = new PayrollEngineDeductionCatalog
        {
            CompanyId = targetCompanyId,
            Code = request.Code,
            SatKey = request.SatKey,
            Name = request.Name,
            Category = request.Category,
            DefaultAccountingAccount = request.DefaultAccountingAccount,
            IsActive = true,
            CreatedBy = "SYSTEM"
        };

        _dbContext.PayrollEngineDeductionCatalogs.Add(deduction);
        await _dbContext.SaveChangesAsync(ct);

        return Result<PayrollEngineDeductionCatalogDto>.Success(new PayrollEngineDeductionCatalogDto(
            deduction.Id,
            deduction.CompanyId,
            deduction.Code,
            deduction.SatKey,
            deduction.Name,
            deduction.Category,
            deduction.DefaultAccountingAccount,
            deduction.IsActive
        ));
    }

    public async Task<Result<IReadOnlyList<PayrollEngineDeductionCatalogDto>>> GetDeductionsAsync(int? companyId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);
        var list = await _dbContext.PayrollEngineDeductionCatalogs
            .AsNoTracking()
            .Where(d => d.CompanyId == targetCompanyId && d.IsActive)
            .OrderBy(d => d.Code)
            .Select(d => new PayrollEngineDeductionCatalogDto(
                d.Id,
                d.CompanyId,
                d.Code,
                d.SatKey,
                d.Name,
                d.Category,
                d.DefaultAccountingAccount,
                d.IsActive
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollEngineDeductionCatalogDto>>.Success(list);
    }

    public async Task<Result<PayrollEngineDashboardSummaryDto>> GetDashboardSummaryAsync(int? companyId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);
        var periods = await _dbContext.PayrollEnginePeriods
            .AsNoTracking()
            .Where(p => p.CompanyId == targetCompanyId)
            .ToListAsync(ct);

        var receipts = await _dbContext.PayrollEngineReceipts
            .AsNoTracking()
            .Where(r => r.CompanyId == targetCompanyId)
            .ToListAsync(ct);

        int activePeriods = periods.Count(p => p.Status != PayrollPeriodStatus.Cerrado);
        int totalEmployees = receipts.Select(r => r.EmployeeId).Distinct().Count();
        decimal totalGross = receipts.Sum(r => r.TotalGrossPerceptions);
        decimal totalIsr = receipts.Sum(r => r.TotalTaxWithheldIsr);
        decimal totalImss = receipts.Sum(r => r.SocialSecurityEmployeeWithheldImss + r.SocialSecurityEmployerContributionImss);
        decimal totalNet = receipts.Sum(r => r.NetSalaryToPay);
        int stampedCount = receipts.Count(r => r.Status == PayrollReceiptStatus.Timbrado);
        int pendingApproval = receipts.Count(r => r.Status == PayrollReceiptStatus.Calculado || r.Status == PayrollReceiptStatus.Borrador);

        return Result<PayrollEngineDashboardSummaryDto>.Success(new PayrollEngineDashboardSummaryDto(
            targetCompanyId,
            activePeriods,
            totalEmployees,
            totalGross,
            totalIsr,
            totalImss,
            totalNet,
            stampedCount,
            pendingApproval
        ));
    }
}
