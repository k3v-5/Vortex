using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.PayrollExecution.DTOs;
using Vortex.Application.Features.PayrollExecution.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class PayrollExecutionService : IPayrollExecutionService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreatePayrollPeriodRequest> _periodValidator;
    private readonly IValidator<CalculatePayrollReceiptRequest> _receiptValidator;
    private readonly IValidator<CreateEmployeeLoanRequest> _loanValidator;

    public PayrollExecutionService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        IValidator<CreatePayrollPeriodRequest> periodValidator,
        IValidator<CalculatePayrollReceiptRequest> receiptValidator,
        IValidator<CreateEmployeeLoanRequest> loanValidator)
    {
        _context = context;
        _policyProvider = policyProvider;
        _periodValidator = periodValidator;
        _receiptValidator = receiptValidator;
        _loanValidator = loanValidator;
    }

    public async Task<Result<IReadOnlyList<PayrollPeriodSummaryDto>>> GetPeriodsAsync(int companyId, int? year = null, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollPeriodSummaryDto>>.Failure("El identificador de empresa debe ser mayor a cero.");

        var query = _context.PayrollPeriods
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId);

        if (year.HasValue)
        {
            query = query.Where(p => p.FiscalYear == year.Value);
        }

        var list = await query
            .OrderByDescending(p => p.StartDate)
            .Select(p => new PayrollPeriodSummaryDto(
                p.Id,
                p.CompanyId,
                p.Code,
                p.PeriodType,
                p.FiscalYear,
                p.PeriodNumber,
                p.StartDate,
                p.EndDate,
                p.PaymentDate,
                p.Status,
                p.TotalEmployees,
                p.TotalGrossPay,
                p.TotalDeductions,
                p.TotalNetPay
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollPeriodSummaryDto>>.Success(list);
    }

    public async Task<Result<int>> CreatePeriodAsync(CreatePayrollPeriodRequest request, string currentUser, CancellationToken ct = default)
    {
        var val = await _periodValidator.ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var exists = await _context.PayrollPeriods
            .AnyAsync(p => p.CompanyId == request.CompanyId && p.Code == request.Code, ct);

        if (exists)
            return Result<int>.Failure($"Ya existe un periodo con el código '{request.Code}' en la empresa.");

        var period = new PayrollPeriod
        {
            CompanyId = request.CompanyId,
            Code = request.Code,
            PeriodType = request.PeriodType.ToUpperInvariant(),
            FiscalYear = request.FiscalYear,
            PeriodNumber = request.PeriodNumber,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            PaymentDate = request.PaymentDate,
            Status = "ABIERTO",
            CreatedBy = currentUser,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.PayrollPeriods.Add(period);
        await _context.SaveChangesAsync(ct);

        return Result<int>.Success(period.Id);
    }

    public async Task<Result<bool>> ClosePeriodAsync(int id, string currentUser, CancellationToken ct = default)
    {
        var period = await _context.PayrollPeriods
            .Include(p => p.Receipts)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

        if (period == null)
            return Result<bool>.Failure($"No se encontró el periodo de nómina con ID {id}.");

        if (period.Status == "CERRADO" || period.Status == "DISPERSADO")
            return Result<bool>.Failure($"El periodo '{period.Code}' ya se encuentra cerrado.");

        period.Status = "CERRADO";
        period.TotalEmployees = period.Receipts.Count;
        period.TotalGrossPay = period.Receipts.Sum(r => r.TotalPerceptions);
        period.TotalDeductions = period.Receipts.Sum(r => r.TotalDeductions);
        period.TotalNetPay = period.Receipts.Sum(r => r.NetPay);
        period.UpdatedAtUtc = DateTime.UtcNow;
        period.UpdatedBy = currentUser;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<PayrollExecutionDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollExecutionDashboardSummaryDto>.Failure("El identificador de empresa debe ser mayor a cero.");

        var openPeriods = await _context.PayrollPeriods
            .CountAsync(p => p.CompanyId == companyId && (p.Status == "ABIERTO" || p.Status == "EN_CALCULO"), ct);

        var totalReceipts = await _context.PayrollReceipts
            .CountAsync(r => r.CompanyId == companyId, ct);

        var stampedReceipts = await _context.PayrollReceipts
            .CountAsync(r => r.CompanyId == companyId && r.Status == "TIMBRADO", ct);

        var totalDisbursed = await _context.PayrollReceipts
            .Where(r => r.CompanyId == companyId)
            .SumAsync(r => r.NetPay, ct);

        var activeLoans = await _context.EmployeeLoans
            .CountAsync(l => l.CompanyId == companyId && l.Status == "ACTIVO", ct);

        var totalLoanBalance = await _context.EmployeeLoans
            .Where(l => l.CompanyId == companyId && l.Status == "ACTIVO")
            .SumAsync(l => l.RemainingBalance, ct);

        var summary = new PayrollExecutionDashboardSummaryDto(
            openPeriods,
            totalReceipts,
            stampedReceipts,
            totalDisbursed,
            activeLoans,
            totalLoanBalance
        );

        return Result<PayrollExecutionDashboardSummaryDto>.Success(summary);
    }
}
