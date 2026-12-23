using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<List<SavingsFundAmortizationScheduleLegacyDto>>> ListSavingsFundSchedulesLegacyAsync(
        int companyId,
        string? employeeNumber = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<SavingsFundAmortizationScheduleLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.SavingsFundAmortizationHeaderRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(employeeNumber))
            query = query.Where(x => x.EmployeeNumber == employeeNumber.Trim().ToUpperInvariant());

        var headers = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        var results = new List<SavingsFundAmortizationScheduleLegacyDto>(headers.Count);
        foreach (var h in headers)
        {
            var lines = await _context.SavingsFundAmortizationInstallmentRecords
                .AsNoTracking()
                .Where(l => !l.IsDeleted && l.CompanyId == companyId && l.SavingsFundAmortizationHeaderId == h.Id)
                .OrderBy(l => l.InstallmentNumber)
                .ToListAsync(ct);

            results.Add(new SavingsFundAmortizationScheduleLegacyDto(
                h.Id, h.CompanyId, h.EmployeeNumber, h.EmployeeName, h.PayrollPeriodType,
                h.MaxAllowedAmount, h.RequestedAmount, h.InterestRatePercent, h.InstallmentsCount,
                h.CapitalPerInstallment, h.TotalInterestAmount, h.TotalPayableAmount, h.InstallmentAmount,
                h.FirstDiscountDateUtc,
                lines.Select(l => new SavingsFundInstallmentLineLegacyDto(
                    l.InstallmentNumber, l.DueDateUtc, l.CapitalAmount, l.InterestAmount, l.TotalInstallmentAmount, l.RemainingBalance)).ToList()));
        }

        return Result<List<SavingsFundAmortizationScheduleLegacyDto>>.Success(results);
    }

    public async Task<Result<SavingsFundAmortizationScheduleLegacyDto>> PreviewSavingsFundScheduleLegacyAsync(
        CalculateSavingsFundAmortizationLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new CalculateSavingsFundAmortizationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<SavingsFundAmortizationScheduleLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        return Result<SavingsFundAmortizationScheduleLegacyDto>.Success(BuildComputedSchedule(0, request));
    }

    public async Task<Result<SavingsFundAmortizationScheduleLegacyDto>> CreateSavingsFundScheduleLegacyAsync(
        CalculateSavingsFundAmortizationLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new CalculateSavingsFundAmortizationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<SavingsFundAmortizationScheduleLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var computed = BuildComputedSchedule(0, request);

        var header = new SavingsFundAmortizationHeaderRecord
        {
            CompanyId = request.CompanyId,
            EmployeeNumber = computed.EmployeeNumber,
            EmployeeName = computed.EmployeeName,
            PayrollPeriodType = computed.PayrollPeriodType,
            MaxAllowedAmount = request.MaxAllowedAmount,
            RequestedAmount = request.RequestedAmount,
            InterestRatePercent = request.InterestRatePercent,
            InstallmentsCount = request.InstallmentsCount,
            CapitalPerInstallment = computed.CapitalPerInstallment,
            TotalInterestAmount = computed.TotalInterestAmount,
            TotalPayableAmount = computed.TotalPayableAmount,
            InstallmentAmount = computed.InstallmentAmount,
            FirstDiscountDateUtc = request.FirstDiscountDateUtc,
            CreatedBy = request.User.Trim(),
            CreatedAtUtc = nowUtc
        };

        _context.SavingsFundAmortizationHeaderRecords.Add(header);
        await _context.SaveChangesAsync(ct);

        foreach (var line in computed.Installments)
        {
            _context.SavingsFundAmortizationInstallmentRecords.Add(new SavingsFundAmortizationInstallmentRecord
            {
                CompanyId = request.CompanyId,
                SavingsFundAmortizationHeaderId = header.Id,
                InstallmentNumber = line.InstallmentNumber,
                DueDateUtc = line.DueDateUtc,
                CapitalAmount = line.CapitalAmount,
                InterestAmount = line.InterestAmount,
                TotalInstallmentAmount = line.TotalInstallmentAmount,
                RemainingBalance = line.RemainingBalance,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            });
        }

        await _context.SaveChangesAsync(ct);
        return Result<SavingsFundAmortizationScheduleLegacyDto>.Success(computed with { Id = header.Id });
    }

    private static SavingsFundAmortizationScheduleLegacyDto BuildComputedSchedule(
        int headerId,
        CalculateSavingsFundAmortizationLegacyRequest request)
    {
        var period = request.PayrollPeriodType.Trim().ToUpperInvariant();
        int stepDays = period == "QUINCENAL" ? 15 : 7;

        decimal capitalPerInstallment = Math.Round(request.RequestedAmount / request.InstallmentsCount, 4);
        decimal totalInterest = Math.Round(request.RequestedAmount * (request.InterestRatePercent / 100m), 4);
        decimal interestPerInstallment = Math.Round(capitalPerInstallment * (request.InterestRatePercent / 100m), 4);
        decimal totalPayable = Math.Round(request.RequestedAmount + totalInterest, 4);
        decimal installmentAmount = Math.Round(totalPayable / request.InstallmentsCount, 4);

        var lines = new List<SavingsFundInstallmentLineLegacyDto>(request.InstallmentsCount);
        decimal remaining = totalPayable;

        for (int i = 1; i <= request.InstallmentsCount; i++)
        {
            var dueDate = request.FirstDiscountDateUtc.AddDays((i - 1) * stepDays);
            decimal thisTotal = i == request.InstallmentsCount ? remaining : installmentAmount;
            remaining = Math.Max(0m, Math.Round(remaining - thisTotal, 4));
            if (i == request.InstallmentsCount)
                remaining = 0m;

            lines.Add(new SavingsFundInstallmentLineLegacyDto(
                i, dueDate, capitalPerInstallment, interestPerInstallment, thisTotal, remaining));
        }

        return new SavingsFundAmortizationScheduleLegacyDto(
            headerId,
            request.CompanyId,
            request.EmployeeNumber.Trim().ToUpperInvariant(),
            request.EmployeeName.Trim(),
            period,
            request.MaxAllowedAmount,
            request.RequestedAmount,
            request.InterestRatePercent,
            request.InstallmentsCount,
            capitalPerInstallment,
            totalInterest,
            totalPayable,
            installmentAmount,
            request.FirstDiscountDateUtc,
            lines);
    }
}
