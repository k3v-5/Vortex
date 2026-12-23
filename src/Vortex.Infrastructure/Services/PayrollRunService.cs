using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Features.PayrollRuns.DTOs;
using Vortex.Application.Features.PayrollRuns.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class PayrollRunService : IPayrollRunService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<PayrollRunService> _logger;

    public PayrollRunService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<PayrollRunService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<PayrollRunKpiSummary>> GetKpiSummaryAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var runs = await _dbContext.PayrollRunHeaders
                .Where(r => r.CompanyId == companyId && !r.IsDeleted)
                .ToListAsync(ct);

            var receipts = await _dbContext.PayrollRunReceipts
                .Where(r => r.CompanyId == companyId && !r.IsDeleted)
                .ToListAsync(ct);

            var variability = await _dbContext.PayrollImssVariabilityRecords
                .Where(v => v.CompanyId == companyId && !v.IsDeleted)
                .ToListAsync(ct);

            var confrontas = await _dbContext.PayrollSuaInfonavitConfrontas
                .Where(c => c.CompanyId == companyId && !c.IsDeleted && !c.IsResolved)
                .ToListAsync(ct);

            var crossBorder = await _dbContext.CrossBorderPayrollBatches
                .Where(b => b.CompanyId == companyId && !b.IsDeleted)
                .ToListAsync(ct);

            decimal totalOrdinary = runs.Sum(r => r.TotalNetPayable);
            int activeEmployees = receipts.Select(r => r.EmployeeId).Distinct().Count();
            int totalReceipts = receipts.Count;
            int stampedReceipts = receipts.Count(r => r.Status == PayrollReceiptStatus.Timbrado);
            decimal stampedPct = totalReceipts > 0 ? Math.Round((decimal)stampedReceipts / totalReceipts * 100m, 2) : 0m;

            decimal totalStateTax = runs.Sum(r => r.TotalStatePayrollTax);
            decimal totalVariability = variability.Sum(v => v.SbcVarianceDelta);
            int unresolvedConfrontas = confrontas.Count;
            decimal crossBorderUsd = crossBorder.Sum(b => b.TotalNetPayableUsd);

            var summary = new PayrollRunKpiSummary(
                totalOrdinary,
                activeEmployees > 0 ? activeEmployees : runs.Sum(r => r.TotalEmployees),
                stampedPct,
                totalStateTax,
                totalVariability,
                unresolvedConfrontas,
                crossBorderUsd
            );

            return Result<PayrollRunKpiSummary>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculando resumen KPI de nómina ordinaria para empresa {CompanyId}", companyId);
            return Result<PayrollRunKpiSummary>.Failure("Error al consultar KPIs de nómina ordinaria.");
        }
    }

    public async Task<Result<PayrollRunHeaderDto>> CreatePayrollRunAsync(int companyId, CreatePayrollRunRequest request, CancellationToken ct = default)
    {
        try
        {
            string folio = $"NOM-{request.FiscalYear}-{request.PeriodNumber:D2}";
            bool exists = await _dbContext.PayrollRunHeaders
                .AnyAsync(r => r.CompanyId == companyId && r.Folio == folio && !r.IsDeleted, ct);

            if (exists)
            {
                return Result<PayrollRunHeaderDto>.Failure($"Ya existe un periodo de nómina con folio '{folio}'.");
            }

            var header = new PayrollRunHeader
            {
                CompanyId = companyId,
                Folio = folio,
                FiscalYear = request.FiscalYear,
                PeriodNumber = request.PeriodNumber,
                PeriodType = request.PeriodType,
                Description = request.Description,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                PaymentDate = request.PaymentDate,
                CutoffDate = request.CutoffDate,
                Status = PayrollRunStatus.Borrador,
                CreatedBy = "SYSTEM",
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.PayrollRunHeaders.Add(header);
            await _dbContext.SaveChangesAsync(ct);

            return Result<PayrollRunHeaderDto>.Success(MapHeaderToDto(header));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creando periodo de nómina para empresa {CompanyId}", companyId);
            return Result<PayrollRunHeaderDto>.Failure("Error al registrar el periodo de nómina.");
        }
    }

    public async Task<PagedResult<PayrollRunHeaderDto>> GetPayrollRunsPagedAsync(int companyId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _dbContext.PayrollRunHeaders
            .Where(r => r.CompanyId == companyId && !r.IsDeleted)
            .OrderByDescending(r => r.FiscalYear)
            .ThenByDescending(r => r.PeriodNumber);

        int total = await query.CountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        return PagedResult<PayrollRunHeaderDto>.Create(items.Select(MapHeaderToDto).ToList(), total, page, pageSize);
    }

    public async Task<PagedResult<PayrollRunReceiptDto>> GetReceiptsByRunPagedAsync(int companyId, int runHeaderId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _dbContext.PayrollRunReceipts
            .Where(r => r.CompanyId == companyId && r.PayrollRunHeaderId == runHeaderId && !r.IsDeleted)
            .OrderBy(r => r.EmployeeNumber);

        int total = await query.CountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        return PagedResult<PayrollRunReceiptDto>.Create(items.Select(MapReceiptToDto).ToList(), total, page, pageSize);
    }

    private static PayrollRunHeaderDto MapHeaderToDto(PayrollRunHeader h) => new(
        h.Id,
        h.CompanyId,
        h.Folio,
        h.FiscalYear,
        h.PeriodNumber,
        h.PeriodType,
        h.Description,
        h.StartDate,
        h.EndDate,
        h.PaymentDate,
        h.CutoffDate,
        h.Status,
        h.TotalEmployees,
        h.TotalGrossSalary,
        h.TotalTaxablePerceptions,
        h.TotalExemptPerceptions,
        h.TotalOtherPayments,
        h.TotalIsrWithheld,
        h.TotalImssWorkerWithheld,
        h.TotalOtherDeductions,
        h.TotalNetPayable,
        h.TotalStatePayrollTax,
        h.IsAuthorized,
        h.AuthorizedAtUtc,
        h.AuthorizedBy,
        h.AuthorizationNotes,
        h.IsDispersed,
        h.DispersedAtUtc,
        h.BankingDispersalReference,
        h.CreatedAtUtc
    );

    private static PayrollRunReceiptDto MapReceiptToDto(PayrollRunReceipt r) => new(
        r.Id,
        r.PayrollRunHeaderId,
        r.CompanyId,
        r.EmployeeId,
        r.EmployeeNumber,
        r.EmployeeName,
        r.Rfc,
        r.Curp,
        r.Nss,
        r.JobPosition,
        r.Department,
        r.CostCenterId,
        r.BaseDailySalary,
        r.IntegratedDailySalary,
        r.DaysWorked,
        r.DaysAbsence,
        r.DaysIncapacity,
        r.RegularSalaryAmount,
        r.OvertimeAmount,
        r.SundayBonusAmount,
        r.HolidayBonusAmount,
        r.ProductivityBonusAmount,
        r.OtherPerceptionsAmount,
        r.GrossPerceptionsTotal,
        r.IsrWithheld,
        r.ImssWorkerQuota,
        r.InfonavitAmortization,
        r.FonacotWithheld,
        r.AlimonyWithheld,
        r.ScheduledDeductionsWithheld,
        r.TotalDeductions,
        r.EmploymentSubsidy,
        r.NetPayableAmount,
        r.Status,
        r.CfdiUuid,
        r.StampedAtUtc,
        r.BankName,
        r.BankClabe,
        r.IsDispersed
    );

    private static PayrollImssVariabilityRecordDto MapVariabilityToDto(PayrollImssVariabilityRecord v) => new(
        v.Id,
        v.CompanyId,
        v.FiscalYear,
        v.BiMonth,
        v.EmployeeId,
        v.EmployeeNumber,
        v.EmployeeName,
        v.Nss,
        v.FixedBaseDailySalary,
        v.SeniorityFactor,
        v.FixedSbc,
        v.VariablePerceptionsTotal,
        v.DaysWorkedInBiMonth,
        v.AverageDailyVariableAmount,
        v.CalculatedTotalSbc,
        v.CappedSbcApplied,
        v.PreviousSbc,
        v.SbcVarianceDelta,
        v.IsApproved,
        v.ApprovedAtUtc,
        v.ApprovedBy,
        v.IsNotifiedToImssIdse,
        v.IdseFolioLote
    );

    private static PayrollSuaInfonavitConfrontaDto MapConfrontaToDto(PayrollSuaInfonavitConfronta c) => new(
        c.Id,
        c.CompanyId,
        c.FiscalYear,
        c.MonthNumber,
        c.EmployerRegistrationNumber,
        c.EmployeeId,
        c.EmployeeNumber,
        c.EmployeeName,
        c.Nss,
        c.InfonavitCreditNumber,
        c.InternalPayrollAmount,
        c.SuaEmittedAmount,
        c.ImssCedulaAmount,
        c.InfonavitEbaAmount,
        c.NetDifferenceAmount,
        c.DifferenceType,
        c.ExplanationNotes,
        c.IsResolved,
        c.ResolvedAtUtc,
        c.ResolvedBy
    );

    private static StatePayrollTaxConfigDto MapStateTaxToDto(StatePayrollTaxConfig s) => new(
        s.Id,
        s.CompanyId,
        s.StateCode,
        s.StateName,
        s.TaxRatePercentage,
        s.SurchargeOrEcologicalRatePercentage,
        s.TotalEffectiveRate,
        s.AllowsExemptBonuses,
        s.LegalTreasuryKey,
        s.IsActive
    );

    private static CrossBorderPayrollBatchDto MapCrossBorderToDto(CrossBorderPayrollBatch b) => new(
        b.Id,
        b.CompanyId,
        b.BatchFolio,
        b.FiscalYear,
        b.PeriodNumber,
        b.Description,
        b.ExchangeRateUsdMxn,
        b.TotalDriversCount,
        b.TotalGrossUsd,
        b.TotalGrossMxnEquivalent,
        b.TotalWithholdingUsd,
        b.TotalNetPayableUsd,
        b.PaymentStatus,
        b.AchPaymentBatchReference,
        b.CreatedAtUtc
    );

    private static OperatorSalaryBandCategoryDto MapOperatorBandToDto(OperatorSalaryBandCategory o) => new(
        o.Id,
        o.CompanyId,
        o.CategoryCode,
        o.CategoryName,
        o.OperationType,
        o.BaseSalaryWeekly,
        o.GuaranteedDailyRate,
        o.RatePerKilometer,
        o.PerformanceFuelBonusTarget,
        o.FuelBonusAmountPerTarget,
        o.IsActive
    );

    private static PayrollCostCenterItemDto MapCostCenterToDto(PayrollCostCenterItem c) => new(
        c.Id,
        c.CompanyId,
        c.CostCenterCode,
        c.CostCenterName,
        c.DepartmentCode,
        c.TotalPerceptionsAllocated,
        c.TotalDeductionsAllocated,
        c.TotalNetAllocated,
        c.AccountingLedgerAccount,
        c.IsActive
    );
}
