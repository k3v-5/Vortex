using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class TravelExpenseService : ITravelExpenseService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CreateTravelExpenseAdvanceRequest> _createAdvanceValidator;
    private readonly IValidator<AuthorizeTravelExpenseAdvanceRequest> _authorizeAdvanceValidator;
    private readonly IValidator<CreateTravelExpenseDisbursementRequest> _disbursementValidator;
    private readonly IValidator<RegisterTravelExpenseVoucherRequest> _voucherValidator;
    private readonly IValidator<VerifyVoucherOperationalRequest> _operationalValidator;
    private readonly IValidator<VerifyVoucherAccountingRequest> _accountingValidator;

    public TravelExpenseService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        IValidator<CreateTravelExpenseAdvanceRequest> createAdvanceValidator,
        IValidator<AuthorizeTravelExpenseAdvanceRequest> authorizeAdvanceValidator,
        IValidator<CreateTravelExpenseDisbursementRequest> disbursementValidator,
        IValidator<RegisterTravelExpenseVoucherRequest> voucherValidator,
        IValidator<VerifyVoucherOperationalRequest> operationalValidator,
        IValidator<VerifyVoucherAccountingRequest> accountingValidator)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _createAdvanceValidator = createAdvanceValidator;
        _authorizeAdvanceValidator = authorizeAdvanceValidator;
        _disbursementValidator = disbursementValidator;
        _voucherValidator = voucherValidator;
        _operationalValidator = operationalValidator;
        _accountingValidator = accountingValidator;
    }

    private int ResolveCompanyId()
    {
        return _tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1;
    }

    public async Task<Result<TravelExpenseAdvanceDto>> CreateAdvanceAsync(CreateTravelExpenseAdvanceRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _createAdvanceValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<TravelExpenseAdvanceDto>.Failure(validation.Errors.First().ErrorMessage);

        var companyId = ResolveCompanyId();
        var policy = _policyProvider.GetPolicy<ITravelExpensePolicy>(companyId);

        var totalAdvances = await _dbContext.TravelExpenseAdvances.CountAsync(cancellationToken);
        var folio = $"VIAT-{DateTime.UtcNow:yyyyMM}-{(totalAdvances + 1):D4}";

        var advance = new TravelExpenseAdvance
        {
            CompanyId = companyId,
            Folio = folio,
            EmployeeId = request.EmployeeId,
            EmployeeNumber = request.EmployeeNumber.Trim(),
            EmployeeFullName = request.EmployeeFullName.Trim(),
            VehicleUnitCode = request.VehicleUnitCode?.Trim() ?? string.Empty,
            TrailerNumber = request.TrailerNumber?.Trim() ?? string.Empty,
            TripAssignmentFolio = request.TripAssignmentFolio?.Trim() ?? string.Empty,
            OriginCity = request.OriginCity?.Trim() ?? string.Empty,
            DestinationCity = request.DestinationCity?.Trim() ?? string.Empty,
            EstimatedTripDays = request.EstimatedTripDays,
            RequestedAmount = request.RequestedAmount,
            AuthorizedAmount = 0,
            DisbursedAmount = 0,
            TotalVoucherExpenses = 0,
            TotalDeductibleAmount = 0,
            TotalNonDeductibleAmount = 0,
            BalanceDifference = 0,
            Status = TravelExpenseStatus.Solicitado,
            DepartureDateUtc = request.DepartureDateUtc,
            EstimatedReturnDateUtc = request.EstimatedReturnDateUtc,
            Purpose = request.Purpose.Trim(),
            RequiresDualAuthorization = policy.RequiresDualAuthorization(request.RequestedAmount),
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.TravelExpenseAdvances.Add(advance);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<TravelExpenseAdvanceDto>.Success(MapAdvanceToDto(advance));
    }

    public async Task<Result<TravelExpenseAdvanceDto>> AuthorizeAdvanceAsync(int advanceId, AuthorizeTravelExpenseAdvanceRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _authorizeAdvanceValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<TravelExpenseAdvanceDto>.Failure(validation.Errors.First().ErrorMessage);

        var advance = await _dbContext.TravelExpenseAdvances
            .Include(a => a.Disbursements)
            .Include(a => a.ExpenseVouchers)
                .ThenInclude(v => v.Taxes)
            .FirstOrDefaultAsync(a => a.Id == advanceId, cancellationToken);

        if (advance == null)
            return Result<TravelExpenseAdvanceDto>.Failure("No se encontró el anticipo de viáticos especificado.");

        if (advance.Status == TravelExpenseStatus.Cancelado || advance.Status == TravelExpenseStatus.Liquidado)
            return Result<TravelExpenseAdvanceDto>.Failure($"El anticipo en estatus {advance.Status} no puede ser autorizado.");

        var policy = _policyProvider.GetPolicy<ITravelExpensePolicy>(advance.CompanyId);

        if (policy.RequiresDualAuthorization(request.AuthorizedAmount))
        {
            if (string.IsNullOrWhiteSpace(request.SecondAuthorizer))
            {
                return Result<TravelExpenseAdvanceDto>.Failure(
                    $"TRAVEL_EXPENSE_DUAL_AUTHORIZATION_REQUIRED: La política corporativa ({policy.PolicyName}) exige doble firma directiva para montos superiores a ${policy.SimpleAuthorizationCapAmount:N2} MXN.");
            }

            if (request.FirstAuthorizer.Trim().Equals(request.SecondAuthorizer.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return Result<TravelExpenseAdvanceDto>.Failure(
                    "DUAL_AUTHORIZATION_DISTINCT_USERS: El primer y segundo autorizador deben ser personas distintas e independientes.");
            }
        }

        var timestamp = DateTime.UtcNow;
        var rawData = $"{advance.Folio}|{advance.EmployeeNumber}|{request.AuthorizedAmount:F2}|{request.FirstAuthorizer.Trim()}|{request.SecondAuthorizer?.Trim() ?? ""}|{timestamp:yyyyMMddHHmmss}";
        var signature = ComputeSha256(rawData);

        advance.AuthorizedAmount = request.AuthorizedAmount;
        advance.FirstAuthorizer = request.FirstAuthorizer.Trim();
        advance.SecondAuthorizer = request.SecondAuthorizer?.Trim() ?? string.Empty;
        advance.AuthorizationTimestampUtc = timestamp;
        advance.DigitalSignatureSha256 = signature;
        advance.Status = TravelExpenseStatus.Autorizado;
        if (!string.IsNullOrWhiteSpace(request.Notes))
        {
            advance.Notes = string.IsNullOrWhiteSpace(advance.Notes)
                ? request.Notes.Trim()
                : $"{advance.Notes} | {request.Notes.Trim()}";
        }
        advance.UpdatedAtUtc = timestamp;
        advance.UpdatedBy = request.FirstAuthorizer.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<TravelExpenseAdvanceDto>.Success(MapAdvanceToDto(advance));
    }

    public async Task<Result<TravelExpenseDisbursementDto>> DisburseAdvanceAsync(int advanceId, CreateTravelExpenseDisbursementRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _disbursementValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<TravelExpenseDisbursementDto>.Failure(validation.Errors.First().ErrorMessage);

        var advance = await _dbContext.TravelExpenseAdvances
            .Include(a => a.Disbursements)
            .FirstOrDefaultAsync(a => a.Id == advanceId, cancellationToken);

        if (advance == null)
            return Result<TravelExpenseDisbursementDto>.Failure("No se encontró el anticipo de viáticos especificado.");

        if (advance.Status != TravelExpenseStatus.Autorizado && advance.Status != TravelExpenseStatus.Dispersado)
            return Result<TravelExpenseDisbursementDto>.Failure("El anticipo debe estar en estatus Autorizado para poder registrar dispersiones.");

        var totalDisbursements = await _dbContext.TravelExpenseDisbursements.CountAsync(cancellationToken);
        var folio = $"DISP-VIAT-{DateTime.UtcNow:yyyyMM}-{(totalDisbursements + 1):D4}";

        var disbursement = new TravelExpenseDisbursement
        {
            CompanyId = advance.CompanyId,
            TravelExpenseAdvanceId = advance.Id,
            DisbursementFolio = folio,
            PaymentMethod = request.PaymentMethod,
            BankKey = request.BankKey?.Trim() ?? string.Empty,
            BankAccountNumber = request.BankAccountNumber?.Trim() ?? string.Empty,
            DisbursedAmount = request.DisbursedAmount,
            DisbursementDateUtc = DateTime.UtcNow,
            TransactionReference = request.TransactionReference?.Trim() ?? string.Empty,
            DisbursedBy = request.DisbursedBy.Trim(),
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.DisbursedBy.Trim()
        };

        _dbContext.TravelExpenseDisbursements.Add(disbursement);

        advance.DisbursedAmount += request.DisbursedAmount;
        advance.BalanceDifference = advance.DisbursedAmount - advance.TotalVoucherExpenses;
        advance.Status = TravelExpenseStatus.Dispersado;
        advance.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<TravelExpenseDisbursementDto>.Success(new TravelExpenseDisbursementDto(
            disbursement.Id,
            disbursement.CompanyId,
            disbursement.TravelExpenseAdvanceId,
            disbursement.DisbursementFolio,
            disbursement.PaymentMethod,
            disbursement.BankKey,
            disbursement.BankAccountNumber,
            disbursement.DisbursedAmount,
            disbursement.DisbursementDateUtc,
            disbursement.TransactionReference,
            disbursement.DisbursedBy,
            disbursement.Notes
        ));
    }

    public async Task<Result<TravelExpenseAdvanceDto>> LiquidateAdvanceAsync(int advanceId, LiquidateTravelExpenseAdvanceRequest request, CancellationToken cancellationToken = default)
    {
        var advance = await _dbContext.TravelExpenseAdvances
            .Include(a => a.Disbursements)
            .Include(a => a.ExpenseVouchers)
                .ThenInclude(v => v.Taxes)
            .FirstOrDefaultAsync(a => a.Id == advanceId, cancellationToken);

        if (advance == null)
            return Result<TravelExpenseAdvanceDto>.Failure("No se encontró el anticipo de viáticos especificado.");

        if (advance.Status == TravelExpenseStatus.Liquidado || advance.Status == TravelExpenseStatus.Cancelado)
            return Result<TravelExpenseAdvanceDto>.Failure($"El anticipo en estatus {advance.Status} no puede ser liquidado.");

        advance.ActualReturnDateUtc = request.ActualReturnDateUtc;
        advance.BalanceDifference = advance.DisbursedAmount - advance.TotalVoucherExpenses;
        advance.Status = TravelExpenseStatus.Liquidado;
        if (!string.IsNullOrWhiteSpace(request.Notes))
        {
            advance.Notes = string.IsNullOrWhiteSpace(advance.Notes)
                ? $"Liquidación: {request.Notes.Trim()}"
                : $"{advance.Notes} | Liquidación: {request.Notes.Trim()}";
        }
        advance.UpdatedAtUtc = DateTime.UtcNow;
        advance.UpdatedBy = request.LiquidatedBy.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<TravelExpenseAdvanceDto>.Success(MapAdvanceToDto(advance));
    }

    public async Task<Result<TravelExpenseAdvanceDto>> GetAdvanceByIdAsync(int advanceId, CancellationToken cancellationToken = default)
    {
        var advance = await _dbContext.TravelExpenseAdvances
            .Include(a => a.Disbursements)
            .Include(a => a.ExpenseVouchers)
                .ThenInclude(v => v.Taxes)
            .FirstOrDefaultAsync(a => a.Id == advanceId, cancellationToken);

        if (advance == null)
            return Result<TravelExpenseAdvanceDto>.Failure("No se encontró el anticipo de viáticos.");

        return Result<TravelExpenseAdvanceDto>.Success(MapAdvanceToDto(advance));
    }

    public async Task<PagedResult<TravelExpenseAdvanceDto>> GetAdvancesPagedAsync(int page = 1, int pageSize = 20, TravelExpenseStatus? status = null, string? employee = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.TravelExpenseAdvances
            .Include(a => a.Disbursements)
            .Include(a => a.ExpenseVouchers)
                .ThenInclude(v => v.Taxes)
            .AsNoTracking()
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(a => a.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(employee))
        {
            var emp = employee.Trim().ToLowerInvariant();
            query = query.Where(a => a.EmployeeFullName.ToLower().Contains(emp) || a.EmployeeNumber.ToLower().Contains(emp));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(a => a.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(MapAdvanceToDto).ToList();
        return PagedResult<TravelExpenseAdvanceDto>.Create(dtos, page, pageSize, totalCount);
    }

    public async Task<Result<TravelExpenseDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken cancellationToken = default)
    {
        var companyId = ResolveCompanyId();
        var policy = _policyProvider.GetPolicy<ITravelExpensePolicy>(companyId);

        var advances = await _dbContext.TravelExpenseAdvances
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var totalRequested = advances.Count;
        var totalAuthorized = advances.Count(a => a.Status == TravelExpenseStatus.Autorizado);
        var totalDisbursed = advances.Count(a => a.Status == TravelExpenseStatus.Dispersado);
        var totalInReconciliation = advances.Count(a => a.Status == TravelExpenseStatus.EnComprobacion || a.Status == TravelExpenseStatus.Comprobado);
        var totalLiquidated = advances.Count(a => a.Status == TravelExpenseStatus.Liquidado);

        var sumDisbursed = advances.Sum(a => a.DisbursedAmount);
        var sumVouchers = advances.Sum(a => a.TotalVoucherExpenses);
        var sumDeductible = advances.Sum(a => a.TotalDeductibleAmount);
        var sumNonDeductible = advances.Sum(a => a.TotalNonDeductibleAmount);
        var sumOutstandingBalance = advances.Where(a => a.Status != TravelExpenseStatus.Liquidado && a.Status != TravelExpenseStatus.Cancelado)
                                            .Sum(a => a.BalanceDifference);

        var dto = new TravelExpenseDashboardSummaryDto(
            totalRequested,
            totalAuthorized,
            totalDisbursed,
            totalInReconciliation,
            totalLiquidated,
            sumDisbursed,
            sumVouchers,
            sumDeductible,
            sumNonDeductible,
            sumOutstandingBalance,
            policy.PolicyName,
            policy.DailyPerDiemRate,
            policy.MaxNonDeductiblePercentageAllowed
        );

        return Result<TravelExpenseDashboardSummaryDto>.Success(dto);
    }
}
