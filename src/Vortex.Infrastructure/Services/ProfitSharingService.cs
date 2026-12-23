using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Features.ProfitSharing.Dtos;
using Vortex.Application.Features.ProfitSharing.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class ProfitSharingService : IProfitSharingService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;

    public ProfitSharingService(VortexDbContext dbContext, ITenantPolicyProvider policyProvider)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
    }

    public async Task<Result<ProfitSharingDashboardKpisDto>> GetDashboardKpisAsync(int companyId, int fiscalYear, CancellationToken cancellationToken = default)
    {
        await EnsureInitialSeedDataAsync(companyId, fiscalYear, cancellationToken);

        var receipts = await _dbContext.ProfitSharingReceipts
            .Where(r => r.CompanyId == companyId && r.FiscalYear == fiscalYear)
            .ToListAsync(cancellationToken);

        var totalEmployees = receipts.Count;
        var totalGross = receipts.Sum(r => r.GrossPtuPayable);
        var totalExempt = receipts.Sum(r => r.ExemptAmount);
        var totalIsr = receipts.Sum(r => r.WithheldIncomeTax);
        var totalNet = receipts.Sum(r => r.NetPtuToPay);

        var pendingAuth = receipts.Count(r => r.Status == "CALCULATED");
        var pendingMarbetes = receipts.Count(r => !r.HasSignedPhysicalReceipt && r.Status != "CANCELLED");

        var provisions = await _dbContext.PayrollProvisionEntries
            .Where(p => p.CompanyId == companyId && p.FiscalYear == fiscalYear && p.Status == "POSTED")
            .SumAsync(p => p.ProvisionAmountCalculated, cancellationToken);

        return Result<ProfitSharingDashboardKpisDto>.Success(new ProfitSharingDashboardKpisDto(
            totalEmployees,
            totalGross,
            totalExempt,
            totalIsr,
            totalNet,
            pendingAuth,
            pendingMarbetes,
            provisions
        ));
    }

    public async Task<Result<CalculatePtuPreviewResult>> CalculatePtuPreviewAsync(CalculatePtuPreviewRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _policyProvider.GetPolicy<IProfitSharingPolicy>(request.CompanyId);

        var poolByDays = request.TotalPtuPoolToDistribute / 2m;
        var poolBySalaries = request.TotalPtuPoolToDistribute / 2m;

        var daysFactor = request.TotalDaysWorkedAllEmployees > 0 ? poolByDays / request.TotalDaysWorkedAllEmployees : 0m;
        var salariesFactor = request.TotalSalariesEarnedAllEmployees > 0 ? poolBySalaries / request.TotalSalariesEarnedAllEmployees : 0m;

        var ptuDays = Math.Round(request.DaysWorked * daysFactor, 2);
        var ptuSalaries = Math.Round(request.SalariesEarned * salariesFactor, 2);
        var rawPtu = ptuDays + ptuSalaries;

        var threeMonthsCap = request.DailyWage * 90m;
        var legalCap = policy.CalculateLegalPtuCap(request.DailyWage, request.ThreeYearsAveragePtu);
        var capApplied = rawPtu > legalCap;
        var grossPayable = capApplied ? legalCap : rawPtu;

        var exempt = policy.CalculateTaxExemption(grossPayable, request.UmaValue);
        var taxable = Math.Max(0m, grossPayable - exempt);
        var isr = policy.CalculateEstimatedIncomeTax(taxable, request.DailyWage * 30m);
        var net = grossPayable - isr;

        return Result<CalculatePtuPreviewResult>.Success(new CalculatePtuPreviewResult(
            ptuDays,
            ptuSalaries,
            rawPtu,
            threeMonthsCap,
            legalCap,
            capApplied,
            grossPayable,
            exempt,
            taxable,
            isr,
            net
        ));
    }

    public async Task<Result<List<ProfitSharingReceiptDto>>> GetReceiptsAsync(int companyId, int fiscalYear, string? status = null, CancellationToken cancellationToken = default)
    {
        await EnsureInitialSeedDataAsync(companyId, fiscalYear, cancellationToken);

        var query = _dbContext.ProfitSharingReceipts
            .Include(r => r.Items)
            .Where(r => r.CompanyId == companyId && r.FiscalYear == fiscalYear);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(r => r.Status == status);

        var list = await query.OrderBy(r => r.Folio).ToListAsync(cancellationToken);
        return Result<List<ProfitSharingReceiptDto>>.Success(list.Select(MapReceiptToDto).ToList());
    }

    public async Task<Result<ProfitSharingReceiptDto>> GetReceiptByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var receipt = await _dbContext.ProfitSharingReceipts
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (receipt == null)
            return Result<ProfitSharingReceiptDto>.Failure($"No se encontró el recibo de PTU con ID {id}.");

        return Result<ProfitSharingReceiptDto>.Success(MapReceiptToDto(receipt));
    }

    private static ProfitSharingReceiptDto MapReceiptToDto(ProfitSharingReceipt r)
    {
        return new ProfitSharingReceiptDto(
            r.Id,
            r.CompanyId,
            r.FiscalYear,
            r.Series,
            r.Folio,
            r.FolioNumber,
            r.EmployeeId,
            r.EmployeeNumber,
            r.EmployeeFullName,
            r.DepartmentName,
            r.JobPosition,
            r.HireDate,
            r.TerminationDate,
            r.IsActiveEmployee,
            r.DailyWage,
            r.MonthlyWage,
            r.DaysWorkedInYear,
            r.SalariesEarnedInYear,
            r.PtuAmountByDays,
            r.PtuAmountBySalaries,
            r.RawPtuAmount,
            r.ThreeMonthsSalaryCap,
            r.ThreeYearsAveragePtuCap,
            r.AppliedPtuCap,
            r.WasCapApplied,
            r.GrossPtuPayable,
            r.ExemptAmount,
            r.TaxableAmount,
            r.WithheldIncomeTax,
            r.OtherDeductions,
            r.NetPtuToPay,
            r.FiscalPaymentAmount,
            r.NonFiscalPaymentAmount,
            r.Status,
            r.SubStatus,
            r.AuthorizedBy,
            r.AuthorizedAtUtc,
            r.AuthorizationTokenHmac,
            r.BankLayoutFolio,
            r.DispersedAtUtc,
            r.MarbeteFolio,
            r.HasSignedPhysicalReceipt,
            r.FiscalUuid,
            r.StampedAtUtc,
            r.Items.Select(i => new ProfitSharingReceiptItemDto(
                i.Id,
                i.ReceiptId,
                i.ConceptCode,
                i.ConceptDescription,
                i.ItemType,
                i.Amount,
                i.TaxableAmount,
                i.ExemptAmount,
                i.SatConceptCode,
                i.IsManualAdjustment,
                i.AdjustmentReason
            )).ToList()
        );
    }
}
