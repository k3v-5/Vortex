using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Tenancy;
using Vortex.Application.Features.Payroll;
using Vortex.Common.Results;
using Vortex.Domain.Common;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService : IPayrollService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CreatePayrollEnginePeriodRequest> _createPeriodValidator;
    private readonly IValidator<AuthorizePayrollEnginePeriodRequest> _authorizePeriodValidator;
    private readonly IValidator<CalculatePayrollEngineReceiptRequest> _calculateReceiptValidator;
    private readonly IValidator<CreatePayrollEnginePerceptionRequest> _createPerceptionValidator;
    private readonly IValidator<CreatePayrollEngineDeductionRequest> _createDeductionValidator;
    private readonly IValidator<PayrollEngineGrossNetSimulationRequest> _simulationValidator;

    public PayrollService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        IValidator<CreatePayrollEnginePeriodRequest> createPeriodValidator,
        IValidator<AuthorizePayrollEnginePeriodRequest> authorizePeriodValidator,
        IValidator<CalculatePayrollEngineReceiptRequest> calculateReceiptValidator,
        IValidator<CreatePayrollEnginePerceptionRequest> createPerceptionValidator,
        IValidator<CreatePayrollEngineDeductionRequest> createDeductionValidator,
        IValidator<PayrollEngineGrossNetSimulationRequest> simulationValidator)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _createPeriodValidator = createPeriodValidator;
        _authorizePeriodValidator = authorizePeriodValidator;
        _calculateReceiptValidator = calculateReceiptValidator;
        _createPerceptionValidator = createPerceptionValidator;
        _createDeductionValidator = createDeductionValidator;
        _simulationValidator = simulationValidator;
    }

    private int ResolveCompanyId(int? companyId)
    {
        return companyId ?? (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);
    }

    public async Task<Result<PayrollEnginePeriodDto>> CreatePeriodAsync(CreatePayrollEnginePeriodRequest request, int? companyId = null, CancellationToken ct = default)
    {
        var validation = await _createPeriodValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<PayrollEnginePeriodDto>.Failure($"Validación fallida al crear periodo: {errors}");
        }

        int targetCompanyId = ResolveCompanyId(companyId);
        bool exists = await _dbContext.PayrollEnginePeriods
            .AnyAsync(p => p.CompanyId == targetCompanyId && !p.IsDeleted && p.PeriodCode == request.PeriodCode, ct);
        if (exists)
            return Result<PayrollEnginePeriodDto>.Failure($"Ya existe un periodo con el código '{request.PeriodCode}' en la empresa.");

        var policy = _policyProvider.GetPolicy<IPayrollEnginePolicy>(targetCompanyId);
        int days = policy.GetDefaultDaysForPeriod(request.PeriodType);

        var period = new PayrollEnginePeriod
        {
            CompanyId = targetCompanyId,
            PeriodCode = request.PeriodCode,
            FiscalYear = request.FiscalYear,
            PeriodNumber = request.PeriodNumber,
            PeriodType = request.PeriodType,
            StartDateUtc = request.StartDateUtc,
            EndDateUtc = request.EndDateUtc,
            PaymentDateUtc = request.PaymentDateUtc,
            DaysCount = days,
            Status = PayrollPeriodStatus.Borrador,
            Notes = request.Notes,
            CreatedBy = "SYSTEM"
        };

        _dbContext.PayrollEnginePeriods.Add(period);
        await _dbContext.SaveChangesAsync(ct);

        return Result<PayrollEnginePeriodDto>.Success(MapToPeriodDto(period));
    }

    public async Task<Result<IReadOnlyList<PayrollEnginePeriodDto>>> GetPeriodsAsync(int? companyId = null, int? fiscalYear = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);
        var query = _dbContext.PayrollEnginePeriods
            .AsNoTracking()
            .Where(p => p.CompanyId == targetCompanyId);

        if (fiscalYear.HasValue)
        {
            query = query.Where(p => p.FiscalYear == fiscalYear.Value);
        }

        var list = await query
            .OrderByDescending(p => p.FiscalYear)
            .ThenByDescending(p => p.PeriodNumber)
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollEnginePeriodDto>>.Success(list.Select(MapToPeriodDto).ToList());
    }

    public async Task<Result<PayrollEnginePeriodDto>> GetPeriodByIdAsync(int id, int? companyId = null, CancellationToken ct = default)
    {
        int targetCompanyId = ResolveCompanyId(companyId);
        var period = await _dbContext.PayrollEnginePeriods
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == targetCompanyId, ct);

        if (period == null)
            return Result<PayrollEnginePeriodDto>.Failure($"El periodo con id {id} no fue encontrado.");

        return Result<PayrollEnginePeriodDto>.Success(MapToPeriodDto(period));
    }

    public async Task<Result<PayrollEnginePeriodDto>> AuthorizePeriodAsync(int id, AuthorizePayrollEnginePeriodRequest request, int? companyId = null, CancellationToken ct = default)
    {
        var validation = await _authorizePeriodValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return Result<PayrollEnginePeriodDto>.Failure($"Validación fallida al autorizar periodo: {errors}");
        }

        int targetCompanyId = ResolveCompanyId(companyId);
        var policy = _policyProvider.GetPolicy<IPayrollEnginePolicy>(targetCompanyId);

        var period = await _dbContext.PayrollEnginePeriods
            .Include(p => p.Receipts)
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == targetCompanyId, ct);

        if (period == null)
            return Result<PayrollEnginePeriodDto>.Failure($"El periodo con id {id} no fue encontrado.");

        if (policy.IsDualAuthorizationRequired && string.IsNullOrWhiteSpace(request.SecondAuthorizedByUser))
        {
            return Result<PayrollEnginePeriodDto>.Failure("La política estricta de la empresa (Vortex Logistics) requiere obligatoriamente una segunda autorización de Dirección Financiera para autorizar la nómina.");
        }

        period.AuthorizedByUser = request.AuthorizedByUser;
        period.AuthorizedDateUtc = DateTime.UtcNow;
        period.SecondAuthorizedByUser = request.SecondAuthorizedByUser;
        period.SecondAuthorizedDateUtc = !string.IsNullOrWhiteSpace(request.SecondAuthorizedByUser) ? DateTime.UtcNow : null;
        period.Status = PayrollPeriodStatus.Autorizado;

        string rawSignature = $"{period.CompanyId}|{period.PeriodCode}|{period.FiscalYear}|{period.PeriodNumber}|{period.TotalNetDisbursed}|{period.AuthorizedByUser}|{period.AuthorizedDateUtc:yyyyMMddHHmmss}";
                period.DigitalAuthorizationSealSha256 = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawSignature);

        foreach (var r in period.Receipts)
        {
            if (r.Status == PayrollReceiptStatus.Calculado || r.Status == PayrollReceiptStatus.Borrador)
            {
                r.Status = PayrollReceiptStatus.Autorizado;
            }
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<PayrollEnginePeriodDto>.Success(MapToPeriodDto(period));
    }
}
