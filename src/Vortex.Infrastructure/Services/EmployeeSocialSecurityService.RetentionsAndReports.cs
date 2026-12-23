using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSocialSecurityService
{
    public async Task<Result<InfonavitLoanRetentionDto>> CreateInfonavitRetentionAsync(CreateInfonavitLoanRetentionRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var retention = new InfonavitLoanRetention
            {
                CompanyId = request.CompanyId,
                LoanCreditNumber = request.LoanCreditNumber.Trim(),
                EmployeeId = request.EmployeeId,
                EmployeeNumber = request.EmployeeNumber.Trim(),
                EmployeeName = request.EmployeeName.Trim(),
                Nss = request.Nss.Trim(),
                NoticeRetentionFolio = request.NoticeRetentionFolio.Trim(),
                NoticeDateUtc = request.NoticeDateUtc,
                DiscountType = request.DiscountType,
                DiscountValue = request.DiscountValue,
                MonthlyHousingInsuranceDeduction = request.MonthlyHousingInsuranceDeduction,
                AccumulatedBimonthlyRetainedAmount = 0m,
                Status = LoanRetentionStatus.Activo,
                Remarks = request.Remarks?.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "INFONAVIT_SERVICE"
            };

            var profile = await _dbContext.EmployeeSocialSecurityProfiles
                .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && (p.EmployeeId == request.EmployeeId || p.Nss == request.Nss), cancellationToken);

            if (profile != null)
            {
                profile.HasInfonavitCredit = true;
                profile.UpdatedAtUtc = DateTime.UtcNow;
            }

            _dbContext.InfonavitLoanRetentions.Add(retention);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<InfonavitLoanRetentionDto>.Success(MapInfonavitToDto(retention));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar crédito INFONAVIT {Credit}", request.LoanCreditNumber);
            return Result<InfonavitLoanRetentionDto>.Failure($"Error al registrar aviso INFONAVIT: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<InfonavitLoanRetentionDto>>> GetInfonavitRetentionsAsync(int companyId, int? employeeId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.InfonavitLoanRetentions
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId);

        if (employeeId.HasValue)
        {
            query = query.Where(r => r.EmployeeId == employeeId.Value);
        }

        var list = await query.OrderBy(r => r.EmployeeName).ToListAsync(cancellationToken);
        return Result<IReadOnlyList<InfonavitLoanRetentionDto>>.Success(list.Select(MapInfonavitToDto).ToList());
    }

    public async Task<Result<FonacotRetentionCreditDto>> CreateFonacotCreditAsync(CreateFonacotRetentionCreditRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var credit = new FonacotRetentionCredit
            {
                CompanyId = request.CompanyId,
                CreditNumber = request.CreditNumber.Trim(),
                EmployeeId = request.EmployeeId,
                EmployeeNumber = request.EmployeeNumber.Trim(),
                EmployeeName = request.EmployeeName.Trim(),
                Rfc = request.Rfc.Trim().ToUpperInvariant(),
                TotalInstallmentsCount = request.TotalInstallmentsCount,
                CurrentInstallmentNumber = request.CurrentInstallmentNumber,
                MonthlyRetentionAmount = request.MonthlyRetentionAmount,
                TotalCreditAmount = request.TotalCreditAmount,
                TotalRetainedSoFar = 0m,
                OutstandingBalance = request.TotalCreditAmount,
                Status = LoanRetentionStatus.Activo,
                ConfrontaDiscrepancyNotes = request.ConfrontaDiscrepancyNotes?.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "FONACOT_SERVICE"
            };

            var profile = await _dbContext.EmployeeSocialSecurityProfiles
                .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && (p.EmployeeId == request.EmployeeId || p.Rfc == request.Rfc), cancellationToken);

            if (profile != null)
            {
                profile.HasFonacotCredit = true;
                profile.UpdatedAtUtc = DateTime.UtcNow;
            }

            _dbContext.FonacotRetentionCredits.Add(credit);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<FonacotRetentionCreditDto>.Success(MapFonacotToDto(credit));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar crédito FONACOT {Credit}", request.CreditNumber);
            return Result<FonacotRetentionCreditDto>.Failure($"Error al registrar crédito FONACOT: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<FonacotRetentionCreditDto>>> GetFonacotCreditsAsync(int companyId, int? employeeId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.FonacotRetentionCredits
            .AsNoTracking()
            .Where(f => f.CompanyId == companyId);

        if (employeeId.HasValue)
        {
            query = query.Where(f => f.EmployeeId == employeeId.Value);
        }

        var list = await query.OrderBy(f => f.EmployeeName).ToListAsync(cancellationToken);
        return Result<IReadOnlyList<FonacotRetentionCreditDto>>.Success(list.Select(MapFonacotToDto).ToList());
    }

    public async Task<Result<SocialSecurityTaxReportDto>> GenerateTaxReportAsync(GenerateSocialSecurityTaxReportRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ISocialSecurityPolicy>(request.CompanyId);
            var workRiskRate = policy.GetWorkRiskPremiumRate();

            var activeWorkers = await _dbContext.EmployeeSocialSecurityProfiles
                .Where(p => p.CompanyId == request.CompanyId && p.Status == SocialSecurityEmployeeStatus.Activo)
                .ToListAsync(cancellationToken);

            var workersCount = activeWorkers.Count;
            var totalSbc = activeWorkers.Sum(w => w.BaseContributionSalarySbc * 30.4166m);

            var employerImssQuota = Math.Round(totalSbc * 0.205m, 2, MidpointRounding.AwayFromZero);
            var workerImssQuota = Math.Round(totalSbc * 0.0275m, 2, MidpointRounding.AwayFromZero);
            var rcvQuota = Math.Round(totalSbc * 0.0515m, 2, MidpointRounding.AwayFromZero);
            var infonavitHousing = Math.Round(totalSbc * 0.05m, 2, MidpointRounding.AwayFromZero);

            var infonavitLoans = await _dbContext.InfonavitLoanRetentions
                .Where(r => r.CompanyId == request.CompanyId && r.Status == LoanRetentionStatus.Activo)
                .SumAsync(r => r.MonthlyHousingInsuranceDeduction + (r.DiscountType == InfonavitDiscountType.CuotaFijaPesos ? r.DiscountValue : 2500m), cancellationToken);

            var fonacotRetention = await _dbContext.FonacotRetentionCredits
                .Where(f => f.CompanyId == request.CompanyId && f.Status == LoanRetentionStatus.Activo)
                .SumAsync(f => f.MonthlyRetentionAmount, cancellationToken);

            var isrWithholding = Math.Round(totalSbc * 0.12m, 2, MidpointRounding.AwayFromZero); 
            var grandTotal = employerImssQuota + workerImssQuota + rcvQuota + infonavitHousing + infonavitLoans + fonacotRetention;

            int bimonth = (int)Math.Ceiling(request.FiscalMonth / 2.0);
            var reportFolio = $"EMA-{request.FiscalYear}{request.FiscalMonth:D2}-{Random.Shared.Next(100, 999)}";
            var sipareCapture = $"SIPARE-{request.FiscalYear}{request.FiscalMonth:D2}-{request.EmployerRegistrationNumber.Substring(0, Math.Min(6, request.EmployerRegistrationNumber.Length))}-{Random.Shared.Next(1000, 9999)}";

            var report = new SocialSecurityTaxReport
            {
                CompanyId = request.CompanyId,
                ReportFolio = reportFolio,
                FiscalYear = request.FiscalYear,
                FiscalMonth = request.FiscalMonth,
                FiscalBimonth = bimonth,
                EmployerRegistrationNumber = request.EmployerRegistrationNumber.Trim(),
                WorkRiskPremiumRate = workRiskRate,
                ActiveWorkersCount = workersCount,
                TotalBaseContributionSalarySbc = totalSbc,
                TotalEmployerImssQuota = employerImssQuota,
                TotalWorkerImssQuota = workerImssQuota,
                TotalRcvQuota = rcvQuota,
                TotalInfonavitHousingContribution = infonavitHousing,
                TotalInfonavitLoanAmortization = infonavitLoans,
                TotalFonacotRetention = fonacotRetention,
                TotalIsrWithholdingAmount = isrWithholding,
                GrandTotalSettlementAmount = grandTotal,
                SettlementStatus = "ConciliadaSua",
                BankPaymentReferenceSipare = sipareCapture,
                PaymentDateUtc = DateTime.UtcNow.AddDays(17), 
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "TAX_REPORT_SERVICE"
            };

            _dbContext.SocialSecurityTaxReports.Add(report);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<SocialSecurityTaxReportDto>.Success(MapReportToDto(report));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar liquidación IMSS para año {Year} mes {Month}", request.FiscalYear, request.FiscalMonth);
            return Result<SocialSecurityTaxReportDto>.Failure($"Error al generar liquidación IMSS: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<SocialSecurityTaxReportDto>>> GetTaxReportsAsync(int companyId, int? fiscalYear = null, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.SocialSecurityTaxReports
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId);

        if (fiscalYear.HasValue)
        {
            query = query.Where(r => r.FiscalYear == fiscalYear.Value);
        }

        var list = await query.OrderByDescending(r => r.FiscalYear).ThenByDescending(r => r.FiscalMonth).ToListAsync(cancellationToken);
        return Result<IReadOnlyList<SocialSecurityTaxReportDto>>.Success(list.Select(MapReportToDto).ToList());
    }

    public async Task<Result<SocialSecurityMetricsSummaryDto>> GetMetricsSummaryAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var totalAffiliated = await _dbContext.EmployeeSocialSecurityProfiles
            .CountAsync(p => p.CompanyId == companyId && p.Status == SocialSecurityEmployeeStatus.Activo, cancellationToken);

        var pendingIdse = await _dbContext.SocialSecurityMovements
            .CountAsync(m => m.CompanyId == companyId && m.TransmissionStatus == SocialSecurityMovementTransmissionStatus.PendienteEnvio, cancellationToken);

        var activeDisabilities = await _dbContext.ImssMedicalDisabilities
            .CountAsync(d => d.CompanyId == companyId && d.Status == "Vigente", cancellationToken);

        var lastReport = await _dbContext.SocialSecurityTaxReports
            .Where(r => r.CompanyId == companyId)
            .OrderByDescending(r => r.FiscalYear)
            .ThenByDescending(r => r.FiscalMonth)
            .FirstOrDefaultAsync(cancellationToken);

        var activeInfonavit = await _dbContext.InfonavitLoanRetentions
            .CountAsync(r => r.CompanyId == companyId && r.Status == LoanRetentionStatus.Activo, cancellationToken);

        var activeFonacot = await _dbContext.FonacotRetentionCredits
            .CountAsync(f => f.CompanyId == companyId && f.Status == LoanRetentionStatus.Activo, cancellationToken);

        var metrics = new SocialSecurityMetricsSummaryDto(
            TotalAffiliatedWorkers: totalAffiliated,
            PendingIdseMovementsCount: pendingIdse,
            ActiveMedicalDisabilitiesCount: activeDisabilities,
            TotalMonthlyImssEstimatedQuota: lastReport?.GrandTotalSettlementAmount ?? 0m,
            ActiveInfonavitCreditsCount: activeInfonavit,
            ActiveFonacotCreditsCount: activeFonacot
        );

        return Result<SocialSecurityMetricsSummaryDto>.Success(metrics);
    }


    private static InfonavitLoanRetentionDto MapInfonavitToDto(InfonavitLoanRetention r) => new(
        r.Id,
        r.LoanCreditNumber,
        r.EmployeeId,
        r.EmployeeNumber,
        r.EmployeeName,
        r.Nss,
        r.NoticeRetentionFolio,
        r.NoticeDateUtc,
        r.DiscountType,
        r.DiscountValue,
        r.MonthlyHousingInsuranceDeduction,
        r.AccumulatedBimonthlyRetainedAmount,
        r.Status,
        r.SuspensionNoticeDateUtc,
        r.SuspensionNoticeFolio,
        r.Remarks,
        r.CompanyId
    );

    private static FonacotRetentionCreditDto MapFonacotToDto(FonacotRetentionCredit f) => new(
        f.Id,
        f.CreditNumber,
        f.EmployeeId,
        f.EmployeeNumber,
        f.EmployeeName,
        f.Rfc,
        f.TotalInstallmentsCount,
        f.CurrentInstallmentNumber,
        f.MonthlyRetentionAmount,
        f.TotalCreditAmount,
        f.TotalRetainedSoFar,
        f.OutstandingBalance,
        f.Status,
        f.ConfrontaDiscrepancyNotes,
        f.CompanyId
    );

    private static SocialSecurityTaxReportDto MapReportToDto(SocialSecurityTaxReport r) => new(
        r.Id,
        r.ReportFolio,
        r.FiscalYear,
        r.FiscalMonth,
        r.FiscalBimonth,
        r.EmployerRegistrationNumber,
        r.WorkRiskPremiumRate,
        r.ActiveWorkersCount,
        r.TotalBaseContributionSalarySbc,
        r.TotalEmployerImssQuota,
        r.TotalWorkerImssQuota,
        r.TotalRcvQuota,
        r.TotalInfonavitHousingContribution,
        r.TotalInfonavitLoanAmortization,
        r.TotalFonacotRetention,
        r.TotalIsrWithholdingAmount,
        r.GrandTotalSettlementAmount,
        r.SettlementStatus,
        r.BankPaymentReferenceSipare,
        r.PaymentDateUtc,
        r.CompanyId
    );
}
