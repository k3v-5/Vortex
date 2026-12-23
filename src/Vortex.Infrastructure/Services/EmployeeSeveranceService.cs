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
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSeveranceService : IEmployeeSeveranceService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CalculateSeveranceSettlementDto> _calculateValidator;
    private readonly IValidator<ApproveSeveranceSettlementDto> _approveValidator;
    private readonly IValidator<DisburseSeveranceSettlementDto> _disburseValidator;
    private readonly IValidator<AddSeveranceDeductionDto> _deductionValidator;
    private readonly IValidator<ScheduleCfcrlAgreementDto> _scheduleAgreementValidator;
    private readonly IValidator<UpdateCfcrlAgreementStatusDto> _updateAgreementValidator;

    public EmployeeSeveranceService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        IValidator<CalculateSeveranceSettlementDto> calculateValidator,
        IValidator<ApproveSeveranceSettlementDto> approveValidator,
        IValidator<DisburseSeveranceSettlementDto> disburseValidator,
        IValidator<AddSeveranceDeductionDto> deductionValidator,
        IValidator<ScheduleCfcrlAgreementDto> scheduleAgreementValidator,
        IValidator<UpdateCfcrlAgreementStatusDto> updateAgreementValidator)
    {
        _context = context;
        _policyProvider = policyProvider;
        _calculateValidator = calculateValidator;
        _approveValidator = approveValidator;
        _disburseValidator = disburseValidator;
        _deductionValidator = deductionValidator;
        _scheduleAgreementValidator = scheduleAgreementValidator;
        _updateAgreementValidator = updateAgreementValidator;
    }

    public async Task<Result<SeveranceDashboardSummaryDto>> GetDashboardSummaryAsync(int? companyId, CancellationToken cancellationToken = default)
    {
        var query = _context.EmployeeSeveranceSettlements.AsQueryable();
        if (companyId.HasValue && companyId.Value > 0)
        {
            query = query.Where(s => s.CompanyId == companyId.Value);
        }

        var total = await query.CountAsync(cancellationToken);
        var pendingApproval = await query.CountAsync(s => s.Status == SeveranceSettlementStatus.Calculado, cancellationToken);
        var pendingLegal = await query.CountAsync(s => s.Status == SeveranceSettlementStatus.AprobadoRRHH, cancellationToken);
        var pendingDisburse = await query.CountAsync(s => s.Status == SeveranceSettlementStatus.AutorizadoLegal, cancellationToken);
        var ratifiedCfcrl = await query.CountAsync(s => s.Status == SeveranceSettlementStatus.RatificadoCFCRL, cancellationToken);

        var totalDisbursed = await query
            .Where(s => s.Status == SeveranceSettlementStatus.DispersadoTesoreria || s.Status == SeveranceSettlementStatus.RatificadoCFCRL)
            .SumAsync(s => (decimal?)s.NetSeveranceAmountToPay, cancellationToken) ?? 0m;

        var totalTaxable = await query.SumAsync(s => (decimal?)s.TaxableSeveranceAmount, cancellationToken) ?? 0m;
        var totalIsr = await query.SumAsync(s => (decimal?)s.IsrWithholdingAmount, cancellationToken) ?? 0m;

        return Result<SeveranceDashboardSummaryDto>.Success(new SeveranceDashboardSummaryDto(
            total,
            pendingApproval,
            pendingLegal,
            pendingDisburse,
            ratifiedCfcrl,
            Math.Round(totalDisbursed, 2),
            Math.Round(totalTaxable, 2),
            Math.Round(totalIsr, 2)
        ));
    }

    public async Task<Result<PagedResult<EmployeeSeveranceSettlementResponseDto>>> GetSettlementsAsync(SeveranceSettlementFilterDto filter, CancellationToken cancellationToken = default)
    {
        var query = _context.EmployeeSeveranceSettlements
            .Include(s => s.Perceptions)
            .Include(s => s.Deductions)
            .Include(s => s.Agreements)
            .AsQueryable();

        if (filter.CompanyId.HasValue && filter.CompanyId.Value > 0)
            query = query.Where(s => s.CompanyId == filter.CompanyId.Value);

        if (filter.EmployeeId.HasValue && filter.EmployeeId.Value > 0)
            query = query.Where(s => s.EmployeeId == filter.EmployeeId.Value);

        if (!string.IsNullOrWhiteSpace(filter.Department))
            query = query.Where(s => s.Department.Contains(filter.Department));

        if (filter.Status.HasValue)
            query = query.Where(s => (int)s.Status == filter.Status.Value);

        if (filter.TerminationType.HasValue)
            query = query.Where(s => (int)s.TerminationType == filter.TerminationType.Value);

        if (filter.StartDateUtc.HasValue)
            query = query.Where(s => s.TerminationDateUtc >= filter.StartDateUtc.Value);

        if (filter.EndDateUtc.HasValue)
            query = query.Where(s => s.TerminationDateUtc <= filter.EndDateUtc.Value);

        var totalRecords = await query.CountAsync(cancellationToken);

        var pageNumber = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 100);

        var items = await query
            .OrderByDescending(s => s.TerminationDateUtc)
            .ThenByDescending(s => s.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var responseDtos = items.Select(MapToResponseDto).ToList();

        return Result<PagedResult<EmployeeSeveranceSettlementResponseDto>>.Success(
            new PagedResult<EmployeeSeveranceSettlementResponseDto>(responseDtos, totalRecords, pageNumber, pageSize)
        );
    }

    public async Task<Result<EmployeeSeveranceSettlementResponseDto>> GetSettlementByIdAsync(int id, int? companyId, CancellationToken cancellationToken = default)
    {
        var query = _context.EmployeeSeveranceSettlements
            .Include(s => s.Perceptions)
            .Include(s => s.Deductions)
            .Include(s => s.Agreements)
            .AsQueryable();

        if (companyId.HasValue && companyId.Value > 0)
            query = query.Where(s => s.CompanyId == companyId.Value);

        var settlement = await query.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (settlement == null)
            return Result<EmployeeSeveranceSettlementResponseDto>.Failure($"No se encontró la liquidación/finiquito con identificador {id}.");

        return Result<EmployeeSeveranceSettlementResponseDto>.Success(MapToResponseDto(settlement));
    }

    public async Task<Result<IReadOnlyList<SeveranceSeparationCauseCatalogDto>>> GetSeparationCausesAsync(int? companyId, CancellationToken cancellationToken = default)
    {
        var query = _context.SeveranceSeparationCauseCatalogs.AsQueryable();
        if (companyId.HasValue && companyId.Value > 0)
            query = query.Where(c => c.CompanyId == companyId.Value);

        var items = await query.OrderBy(c => c.CauseCode).ToListAsync(cancellationToken);
        var dtos = items.Select(c => new SeveranceSeparationCauseCatalogDto(
            c.Id,
            c.CauseCode,
            c.CauseName,
            c.LegalArticleReference,
            c.RequiresConstitutionalIndemnity,
            c.Requires20DaysPerYear,
            c.RequiresSeniorityPremium,
            c.IsActive,
            c.Description
        )).ToList();

        return Result<IReadOnlyList<SeveranceSeparationCauseCatalogDto>>.Success(dtos);
    }
}
