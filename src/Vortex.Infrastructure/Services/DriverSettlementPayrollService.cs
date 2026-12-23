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

public partial class DriverSettlementPayrollService : IDriverSettlementPayrollService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateDriverPayrollSettlementDto> _createValidator;
    private readonly IValidator<AuthorizeDriverPayrollSettlementDto> _authValidator;
    private readonly IValidator<RevokeDriverPayrollSettlementDto> _revokeValidator;
    private readonly IValidator<CancelDriverPayrollSettlementDto> _cancelValidator;
    private readonly IValidator<AddSettlementBonusDto> _bonusValidator;
    private readonly IValidator<AddSettlementExpenseDto> _expenseValidator;
    private readonly IValidator<AuditSettlementDocumentDto> _auditValidator;
    private readonly IValidator<GenerateBankBatchDto> _batchValidator;

    public DriverSettlementPayrollService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateDriverPayrollSettlementDto> createValidator,
        IValidator<AuthorizeDriverPayrollSettlementDto> authValidator,
        IValidator<RevokeDriverPayrollSettlementDto> revokeValidator,
        IValidator<CancelDriverPayrollSettlementDto> cancelValidator,
        IValidator<AddSettlementBonusDto> bonusValidator,
        IValidator<AddSettlementExpenseDto> expenseValidator,
        IValidator<AuditSettlementDocumentDto> auditValidator,
        IValidator<GenerateBankBatchDto> batchValidator)
    {
        _context = context;
        _policyProvider = policyProvider;
        _createValidator = createValidator;
        _authValidator = authValidator;
        _revokeValidator = revokeValidator;
        _cancelValidator = cancelValidator;
        _bonusValidator = bonusValidator;
        _expenseValidator = expenseValidator;
        _auditValidator = auditValidator;
        _batchValidator = batchValidator;
    }

    public async Task<DriverSettlementSummaryKpiDto> GetSummaryAsync(int? companyId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.DriverPayrollSettlements.AsNoTracking().Where(s => !s.IsDeleted);
        if (companyId.HasValue && companyId.Value > 0)
        {
            query = query.Where(s => s.CompanyId == companyId.Value);
        }

        var settlements = await query.ToListAsync(cancellationToken);

        var totalCount = settlements.Count;
        var totalPerceptions = settlements.Sum(s => s.TotalPerceptions);
        var totalDeductions = settlements.Sum(s => s.TotalDeductions);
        var totalNet = settlements.Sum(s => s.NetPayableAmount);
        var pendingApproval = settlements.Count(s => s.Status == DriverPayrollSettlementStatus.Draft || s.Status == DriverPayrollSettlementStatus.Calculated || s.Status == DriverPayrollSettlementStatus.UnderReview);
        var authorizedReady = settlements.Count(s => s.Status == DriverPayrollSettlementStatus.Authorized);
        var disbursed = settlements.Count(s => s.Status == DriverPayrollSettlementStatus.DisbursedSpei || s.Status == DriverPayrollSettlementStatus.StampedCfdi);
        var stamped = settlements.Count(s => s.Status == DriverPayrollSettlementStatus.StampedCfdi);
        var totalDieselBonus = settlements.Sum(s => s.PerformanceBonuses);

        var docQuery = _context.DriverSettlementDocumentAudits.AsNoTracking().Where(d => !d.IsDeleted);
        if (companyId.HasValue && companyId.Value > 0)
        {
            docQuery = docQuery.Where(d => d.CompanyId == companyId.Value);
        }
        var pendingPods = await docQuery.CountAsync(d => !d.IsPhysicallyReceived || !d.IsApprovedForSettlement, cancellationToken);

        return new DriverSettlementSummaryKpiDto(
            totalCount,
            totalPerceptions,
            totalDeductions,
            totalNet,
            pendingApproval,
            authorizedReady,
            disbursed,
            stamped,
            totalDieselBonus,
            pendingPods
        );
    }

    public async Task<List<DriverPayrollSettlementDto>> GetSettlementsAsync(
        int? companyId = null,
        string? filtro = null,
        int? driverId = null,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.DriverPayrollSettlements
            .AsNoTracking()
            .Include(s => s.Bonuses.Where(b => !b.IsDeleted))
            .Include(s => s.Expenses.Where(e => !e.IsDeleted))
            .Include(s => s.DocumentAudits.Where(d => !d.IsDeleted))
            .Where(s => !s.IsDeleted);

        if (companyId.HasValue && companyId.Value > 0)
        {
            query = query.Where(s => s.CompanyId == companyId.Value);
        }

        if (driverId.HasValue && driverId.Value > 0)
        {
            query = query.Where(s => s.DriverEmployeeId == driverId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var f = filtro.Trim().ToLower();
            query = query.Where(s =>
                s.SettlementFolio.ToLower().Contains(f) ||
                s.DriverFullName.ToLower().Contains(f) ||
                s.TractorUnitCode.ToLower().Contains(f) ||
                s.DriverRfc.ToLower().Contains(f));
        }

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<DriverPayrollSettlementStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(s => s.Status == parsedStatus);
        }

        var list = await query.OrderByDescending(s => s.Id).ToListAsync(cancellationToken);
        return list.Select(MapToDto).ToList();
    }

    public async Task<Result<DriverPayrollSettlementDto>> GetSettlementByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.DriverPayrollSettlements
            .AsNoTracking()
            .Include(s => s.Bonuses.Where(b => !b.IsDeleted))
            .Include(s => s.Expenses.Where(e => !e.IsDeleted))
            .Include(s => s.DocumentAudits.Where(d => !d.IsDeleted))
            .Where(s => s.Id == id && !s.IsDeleted);

        if (companyId.HasValue && companyId.Value > 0)
        {
            query = query.Where(s => s.CompanyId == companyId.Value);
        }

        var settlement = await query.FirstOrDefaultAsync(cancellationToken);
        if (settlement == null)
            return Result<DriverPayrollSettlementDto>.Failure($"No se encontró la liquidación con ID {id}.");

        return Result<DriverPayrollSettlementDto>.Success(MapToDto(settlement));
    }

    public async Task<Result<DriverPayrollSettlementDto>> CreateSettlementAsync(CreateDriverPayrollSettlementDto dto, CancellationToken cancellationToken = default)
    {
        var valResult = await _createValidator.ValidateAsync(dto, cancellationToken);
        if (!valResult.IsValid)
            return Result<DriverPayrollSettlementDto>.Failure(string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));

        var policy = _policyProvider.GetPolicy<IDriverSettlementPayrollPolicy>(dto.CompanyId);

        var totalDist = dto.TotalLoadedKm + dto.TotalEmptyKm;
        var actualYield = dto.ActualDieselLiters > 0 ? Math.Round(totalDist / dto.ActualDieselLiters, 2) : 0.0m;

        var dieselBonus = policy.CalculateDieselPerformanceBonus(actualYield, dto.TargetYieldKmPerLiter, dto.ActualDieselLiters, 24.50m);

        var totalPerceptions = dto.TripBaseSalary + dto.MileageCommissions + dieselBonus;
        var totalDeductions = dto.AdvanceAmortizations + dto.DieselExcessDeductions + dto.TollDiscrepancyDeductions +
                              dto.YardAndDamageDeductions + dto.PersonalLoanDeductions + dto.SavingsFundDeductions + dto.TaxWithholdings;
        var netAmount = totalPerceptions - totalDeductions;

        var count = await _context.DriverPayrollSettlements.CountAsync(cancellationToken);
        var folio = $"LIQ-{DateTime.UtcNow.Year}-{(count + 1):D6}";

        var entity = new DriverPayrollSettlement
        {
            CompanyId = dto.CompanyId,
            SettlementFolio = folio,
            PeriodNumber = dto.PeriodNumber,
            PeriodStartDateUtc = dto.PeriodStartDateUtc,
            PeriodEndDateUtc = dto.PeriodEndDateUtc,
            DriverEmployeeId = dto.DriverEmployeeId,
            DriverFullName = dto.DriverFullName,
            DriverRfc = dto.DriverRfc,
            TractorUnitCode = dto.TractorUnitCode,
            SettlementDateUtc = DateTime.UtcNow,
            TripsCount = dto.TripsCount,
            TotalLoadedKm = dto.TotalLoadedKm,
            TotalEmptyKm = dto.TotalEmptyKm,
            TotalDistanceKm = totalDist,
            InitialOdometer = dto.InitialOdometer,
            FinalOdometer = dto.FinalOdometer,
            ActualDieselLiters = dto.ActualDieselLiters,
            ExpectedDieselLiters = dto.ExpectedDieselLiters,
            DieselYieldKmPerLiter = actualYield,
            TargetYieldKmPerLiter = dto.TargetYieldKmPerLiter,
            FreightTotalBilled = dto.FreightTotalBilled,
            TripBaseSalary = dto.TripBaseSalary,
            MileageCommissions = dto.MileageCommissions,
            PerformanceBonuses = dieselBonus,
            ExtraordinaryReimbursements = 0.0m,
            TotalPerceptions = totalPerceptions,
            AdvanceAmortizations = dto.AdvanceAmortizations,
            DieselExcessDeductions = dto.DieselExcessDeductions,
            TollDiscrepancyDeductions = dto.TollDiscrepancyDeductions,
            YardAndDamageDeductions = dto.YardAndDamageDeductions,
            PersonalLoanDeductions = dto.PersonalLoanDeductions,
            SavingsFundDeductions = dto.SavingsFundDeductions,
            TaxWithholdings = dto.TaxWithholdings,
            TotalDeductions = totalDeductions,
            NetPayableAmount = netAmount,
            NetFiscalAmount = Math.Max(0.0m, netAmount * 0.70m),
            NetNonFiscalAmount = Math.Max(0.0m, netAmount * 0.30m),
            Currency = "MXN",
            Status = DriverPayrollSettlementStatus.Calculated,
            Notes = dto.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SETTLEMENT_OFFICER"
        };

        if (dieselBonus > 0)
        {
            entity.Bonuses.Add(new DriverSettlementBonusDetail
            {
                CompanyId = dto.CompanyId,
                BonusType = DriverSettlementBonusType.DieselEconomyBonus,
                BonusDescription = $"Bono por Rendimiento de Diésel ({actualYield:N2} km/L vs meta {dto.TargetYieldKmPerLiter:N2} km/L)",
                TargetMetricValue = dto.TargetYieldKmPerLiter,
                ActualMetricValue = actualYield,
                BonusAmount = dieselBonus,
                ApprovedByUser = "SISTEMA_RENDIMIENTOS",
                IsFiscalExempt = false,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            });
        }

        entity.DigitalSecurityHashSha256 = ComputeSha256Hash(
            $"{entity.CompanyId}|{entity.SettlementFolio}|{entity.DriverEmployeeId}|{entity.NetPayableAmount}|{entity.CreatedAtUtc:O}");

        _context.DriverPayrollSettlements.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<DriverPayrollSettlementDto>.Success(MapToDto(entity));
    }
}
