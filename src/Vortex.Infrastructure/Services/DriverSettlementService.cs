using System;
using System.Collections.Generic;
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
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class DriverSettlementService : IDriverSettlementService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<DriverSettlementService> _logger;

    public DriverSettlementService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<DriverSettlementService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<DriverSettlementDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var settlements = await _dbContext.DriverTripSettlements
                .Where(s => s.CompanyId == companyId && !s.IsDeleted)
                .ToListAsync(ct);

            var activeSettlementsCount = settlements.Count(s => s.Status == "BORRADOR" || s.Status == "EN_REVISION" || s.Status == "AUTORIZADO");
            var pendingAuthorizationCount = settlements.Count(s => s.Status == "EN_REVISION" || s.Status == "BORRADOR");

            var now = DateTime.UtcNow;
            var monthSettlements = settlements
                .Where(s => s.SettlementDateUtc.Year == now.Year && s.SettlementDateUtc.Month == now.Month)
                .ToList();

            var stampedCount = monthSettlements.Count(s => s.Status == "TIMBRADO" || s.Status == "PAGADO");
            var totalDisbursed = monthSettlements.Where(s => s.Status == "PAGADO" || s.Status == "AUTORIZADO" || s.Status == "TIMBRADO").Sum(s => s.NetPayableAmount);
            var averageNetPay = monthSettlements.Any() ? Math.Round(monthSettlements.Average(s => s.NetPayableAmount), 2) : 0.0m;

            var fuelBonuses = monthSettlements.Where(s => s.FuelBonusOrPenaltyAmount > 0).Sum(s => s.FuelBonusOrPenaltyAmount);
            var fuelPenalties = Math.Abs(monthSettlements.Where(s => s.FuelBonusOrPenaltyAmount < 0).Sum(s => s.FuelBonusOrPenaltyAmount));

            var summary = new DriverSettlementDashboardSummaryDto(
                ActiveSettlementsCount: activeSettlementsCount,
                PendingAuthorizationCount: pendingAuthorizationCount,
                StampedSettlementsMonthCount: stampedCount,
                TotalNetDisbursedMonthAmount: totalDisbursed,
                AverageNetPayPerDriverAmount: averageNetPay,
                TotalFuelBonusesPaidMonthAmount: fuelBonuses,
                TotalFuelPenaltiesDeductedMonthAmount: fuelPenalties
            );

            return Result<DriverSettlementDashboardSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular métricas de liquidaciones para empresa {CompanyId}", companyId);
            return Result<DriverSettlementDashboardSummaryDto>.Failure($"Error al obtener resumen de liquidaciones: {ex.Message}");
        }
    }

    public async Task<Result<DriverTripSettlementDto>> CreateSettlementAsync(CreateDriverTripSettlementDto dto, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IDriverSettlementPolicy>(companyId);

            var count = await _dbContext.DriverTripSettlements
                .CountAsync(s => s.CompanyId == companyId, ct);

            var folio = $"LIQ-{DateTime.UtcNow.Year}-{(count + 1):D5}";
            var totalDist = Math.Max(0m, dto.FinalOdometerKm - dto.InitialOdometerKm);

            var days = Math.Max(1, (int)(dto.PeriodEndDateUtc - dto.PeriodStartDateUtc).TotalDays);
            var baseSalary = Math.Round(days * policy.GuaranteedBaseSalaryPerDay, 2);

            var settlement = new DriverTripSettlement
            {
                CompanyId = companyId,
                SettlementFolio = folio,
                OperatorEmployeeId = dto.OperatorEmployeeId,
                OperatorName = dto.OperatorName.Trim(),
                OperatorRfc = dto.OperatorRfc.Trim().ToUpperInvariant(),
                SettlementType = dto.SettlementType.Trim(),
                FiscalPeriodYear = dto.FiscalPeriodYear,
                FiscalPeriodWeekOrMonth = dto.FiscalPeriodWeekOrMonth,
                SettlementDateUtc = DateTime.UtcNow,
                PeriodStartDateUtc = dto.PeriodStartDateUtc,
                PeriodEndDateUtc = dto.PeriodEndDateUtc,
                InitialOdometerKm = dto.InitialOdometerKm,
                FinalOdometerKm = dto.FinalOdometerKm,
                TotalDistanceKm = totalDist,
                TotalLoadedDistanceKm = 0.0m,
                TotalEmptyDistanceKm = 0.0m,
                TotalFreightInvoicedAmount = 0.0m,
                BaseSalaryAmount = baseSalary,
                TotalPerceptionsAmount = baseSalary,
                TotalDeductionsAmount = 0.0m,
                NetPayableAmount = baseSalary,
                Currency = string.IsNullOrWhiteSpace(dto.Currency) ? "MXN" : dto.Currency.Trim().ToUpperInvariant(),
                TotalDieselLitersReal = 0.0m,
                TotalDieselLitersExpected = 0.0m,
                AverageFuelEconomyKmPerLiter = 0.0m,
                FuelBonusOrPenaltyAmount = 0.0m,
                PaymentMethod = dto.PaymentMethod.Trim(),
                BankAccountOrClabe = dto.BankAccountOrClabe.Trim(),
                BankReference = string.Empty,
                Status = "BORRADOR",
                Notes = dto.Notes ?? string.Empty,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            var basePerception = new DriverSettlementPerception
            {
                CompanyId = companyId,
                PerceptionType = "SUELDO_BASE_GARANTIZADO",
                Description = $"Salario base garantía ({days} días x ${policy.GuaranteedBaseSalaryPerDay})",
                Quantity = days,
                UnitRate = policy.GuaranteedBaseSalaryPerDay,
                TotalAmount = baseSalary,
                SatPerceptionCode = "001",
                IsFiscalExempt = false,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.DriverTripSettlements.Add(settlement);
            await _dbContext.SaveChangesAsync(ct);

            basePerception.DriverTripSettlementId = settlement.Id;
            _dbContext.DriverSettlementPerceptions.Add(basePerception);
            await _dbContext.SaveChangesAsync(ct);

            return await GetSettlementByIdAsync(settlement.Id, companyId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear liquidación para operador {Operator}", dto.OperatorName);
            return Result<DriverTripSettlementDto>.Failure($"Error al crear liquidación: {ex.Message}");
        }
    }

    public async Task<PagedResult<DriverTripSettlementDto>> GetSettlementsAsync(int companyId, int page = 1, int pageSize = 20, string? status = null, int? operatorId = null, CancellationToken ct = default)
    {
        var query = _dbContext.DriverTripSettlements
            .Where(s => s.CompanyId == companyId && !s.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(s => s.Status == status);
        }

        if (operatorId.HasValue && operatorId.Value > 0)
        {
            query = query.Where(s => s.OperatorEmployeeId == operatorId.Value);
        }

        var total = await query.CountAsync(ct);
        var settlementIds = await query
            .OrderByDescending(s => s.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => s.Id)
            .ToListAsync(ct);

        var list = new List<DriverTripSettlementDto>();
        foreach (var id in settlementIds)
        {
            var res = await GetSettlementByIdAsync(id, companyId, ct);
            if (res.IsSuccess && res.Value != null)
                list.Add(res.Value);
        }

        return PagedResult<DriverTripSettlementDto>.Create(list, page, pageSize, total);
    }

    public async Task<Result<DriverTripSettlementDto>> GetSettlementByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var s = await _dbContext.DriverTripSettlements
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (s == null)
            return Result<DriverTripSettlementDto>.Failure($"No se encontró la liquidación ID {id}.");

        var perceptions = await _dbContext.DriverSettlementPerceptions
            .Where(p => p.DriverTripSettlementId == id && p.CompanyId == companyId && !p.IsDeleted)
            .Select(p => new DriverSettlementPerceptionDto(
                p.Id,
                p.CompanyId,
                p.DriverTripSettlementId,
                p.PerceptionType,
                p.Description,
                p.Quantity,
                p.UnitRate,
                p.TotalAmount,
                p.SatPerceptionCode,
                p.IsFiscalExempt
            ))
            .ToListAsync(ct);

        var deductions = await _dbContext.DriverSettlementDeductions
            .Where(d => d.DriverTripSettlementId == id && d.CompanyId == companyId && !d.IsDeleted)
            .Select(d => new DriverSettlementDeductionDto(
                d.Id,
                d.CompanyId,
                d.DriverTripSettlementId,
                d.DeductionType,
                d.Description,
                d.Amount,
                d.SatDeductionCode,
                d.IsFiscalDeduction,
                d.SourceEntityId,
                d.SourceReferenceFolio
            ))
            .ToListAsync(ct);

        var routeLegs = await _dbContext.DriverRouteLegPayments
            .Where(r => r.DriverTripSettlementId == id && r.CompanyId == companyId && !r.IsDeleted)
            .Select(r => new DriverRouteLegPaymentDto(
                r.Id,
                r.CompanyId,
                r.DriverTripSettlementId,
                r.AssignmentOrderId,
                r.AssignmentOrderFolio,
                r.RouteOrigin,
                r.RouteDestination,
                r.DistanceKm,
                r.IsLoadedLeg,
                r.FreightBilledAmount,
                r.RatePerKmOrPercent,
                r.SubtotalLegEarnings
            ))
            .ToListAsync(ct);

        var stampEntity = await _dbContext.DriverSettlementFiscalStamps
            .FirstOrDefaultAsync(f => f.DriverTripSettlementId == id && f.CompanyId == companyId && !f.IsDeleted, ct);

        DriverSettlementFiscalStampDto? stampDto = stampEntity != null ? new(
            stampEntity.Id,
            stampEntity.CompanyId,
            stampEntity.DriverTripSettlementId,
            stampEntity.Uuid,
            stampEntity.PacCertificateNumber,
            stampEntity.StampedAtUtc,
            stampEntity.PacProviderName,
            stampEntity.OriginalChainSat,
            stampEntity.DigitalSealSat,
            stampEntity.DigitalSealEmisor,
            stampEntity.StampingStatus,
            stampEntity.CancellationAckUuid,
            stampEntity.CancelledAtUtc
        ) : null;

        var dto = new DriverTripSettlementDto(
            s.Id,
            s.CompanyId,
            s.SettlementFolio,
            s.OperatorEmployeeId,
            s.OperatorName,
            s.OperatorRfc,
            s.SettlementType,
            s.FiscalPeriodYear,
            s.FiscalPeriodWeekOrMonth,
            s.SettlementDateUtc,
            s.PeriodStartDateUtc,
            s.PeriodEndDateUtc,
            s.InitialOdometerKm,
            s.FinalOdometerKm,
            s.TotalLoadedDistanceKm,
            s.TotalEmptyDistanceKm,
            s.TotalDistanceKm,
            s.TotalFreightInvoicedAmount,
            s.BaseSalaryAmount,
            s.TotalPerceptionsAmount,
            s.TotalDeductionsAmount,
            s.NetPayableAmount,
            s.Currency,
            s.TotalDieselLitersReal,
            s.TotalDieselLitersExpected,
            s.AverageFuelEconomyKmPerLiter,
            s.FuelBonusOrPenaltyAmount,
            s.PaymentMethod,
            s.BankAccountOrClabe,
            s.BankReference,
            s.DisbursedAtUtc,
            s.Status,
            s.AuthorizedBy,
            s.AuthorizedAtUtc,
            s.RejectionReason,
            s.Notes,
            s.CreatedAtUtc,
            perceptions,
            deductions,
            routeLegs,
            stampDto
        );

        return Result<DriverTripSettlementDto>.Success(dto);
    }
}
