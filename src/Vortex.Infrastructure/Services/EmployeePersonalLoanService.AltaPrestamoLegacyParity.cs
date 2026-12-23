using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Common.Utilities;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EmployeePersonalLoanService
{
    public async Task<Result<AltaPrestamoSimulationResultLegacyDto>> SimulateAltaPrestamoLegacyAsync(
        SimulateAltaPrestamoLegacyRequest request, CancellationToken ct = default)
    {
        var validation = await new SimulateAltaPrestamoLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<AltaPrestamoSimulationResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        decimal tasaPrestamo = request.InterestRatePercentageOverride.HasValue
            ? request.InterestRatePercentageOverride.Value
            : await ResolveCompanyLoanInterestRateAsync(request.CompanyId, ct);

        bool isQuincenal = string.Equals(request.Frequency.Trim(), "QUINCENAL", StringComparison.OrdinalIgnoreCase);
        DateTime requestDate = request.RequestDateUtc == default ? DateTime.UtcNow.Date : request.RequestDateUtc.Date;
        var fechas = isQuincenal
            ? ComputeLegacyQuincenas(requestDate, request.InstallmentsCount)
            : ComputeLegacyWeeklySaturdays(requestDate, request.InstallmentsCount);

        decimal interesPrestamo = tasaPrestamo / 100m;
        int dias = Math.Max(0, (int)(fechas[^1].Date - requestDate.Date).TotalDays);
        decimal interesMensual = Math.Round(request.RequestedAmount * interesPrestamo, 2);
        decimal interesTotalRatio = (interesPrestamo / 30m) * dias;
        decimal interes = Math.Round(request.RequestedAmount * interesTotalRatio, 2);
        decimal conIntereses = Math.Round(request.RequestedAmount + interes, 2);
        decimal descuento = Math.Round(conIntereses / request.InstallmentsCount, 2);

        var rows = new List<AltaPrestamoSimulatedInstallmentRowDto>();
        decimal importe = conIntereses;
        for (int i = 0; i < request.InstallmentsCount; i++)
        {
            decimal stepDiscount = importe < descuento ? importe : descuento;
            decimal saldo = Math.Max(0m, importe - stepDiscount);
            rows.Add(new AltaPrestamoSimulatedInstallmentRowDto(
                Item: i + 1,
                DueDateUtc: fechas[i],
                OpeningBalance: importe,
                DeductionAmount: stepDiscount,
                EndingBalance: saldo));
            importe = saldo;
        }

        return Result<AltaPrestamoSimulationResultLegacyDto>.Success(new AltaPrestamoSimulationResultLegacyDto(
            CompanyId: request.CompanyId,
            RequestedAmount: Math.Round(request.RequestedAmount, 2),
            ConfiguredMonthlyInterestRatePct: tasaPrestamo,
            TotalDays: dias,
            MonthlyInterestAmount: interesMensual,
            TotalInterestRatio: interesTotalRatio,
            TotalInterestAmount: interes,
            TotalPayableWithInterest: conIntereses,
            PeriodicDeductionAmount: descuento,
            InstallmentsCount: request.InstallmentsCount,
            Frequency: isQuincenal ? "QUINCENAL" : "SEMANAL",
            FirstInstallmentDateUtc: fechas[0],
            LastInstallmentDateUtc: fechas[^1],
            Installments: rows));
    }

    public async Task<Result<EmployeePersonalLoanDto>> SaveAltaPrestamoLegacyAsync(
        SaveAltaPrestamoLegacyRequest request, CancellationToken ct = default)
    {
        var validation = await new SaveAltaPrestamoLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<EmployeePersonalLoanDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var simResult = await SimulateAltaPrestamoLegacyAsync(new SimulateAltaPrestamoLegacyRequest(
            request.CompanyId,
            request.RequestedAmount,
            request.InstallmentsCount,
            request.Frequency,
            request.RequestDateUtc,
            request.InterestRatePercentageOverride), ct);

        if (!simResult.IsSuccess)
            return Result<EmployeePersonalLoanDto>.Failure(simResult.Error ?? "Error en corrida financiera", simResult.ErrorCode ?? "VALIDATION_ERROR");

        var sim = simResult.Value;
        var frequencyEnum = string.Equals(sim.Frequency, "QUINCENAL", StringComparison.OrdinalIgnoreCase)
            ? LoanDeductionFrequency.Quincenal
            : LoanDeductionFrequency.Semanal;

        EmployeePersonalLoan loan;
        if (request.Id > 0)
        {
            var existing = await _dbContext.EmployeePersonalLoans
                .FirstOrDefaultAsync(l => l.Id == request.Id && l.CompanyId == request.CompanyId && !l.IsDeleted, ct);
            if (existing == null)
                return Result<EmployeePersonalLoanDto>.Failure($"No se encontró el préstamo ID {request.Id}.", "NOT_FOUND");

            loan = existing;
            var oldInstallments = await _dbContext.PersonalLoanInstallments
                .Where(i => i.EmployeePersonalLoanId == loan.Id)
                .ToListAsync(ct);
            _dbContext.PersonalLoanInstallments.RemoveRange(oldInstallments);
        }
        else
        {
            var defaultAgreement = await _dbContext.LoanAgreementTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.CompanyId == request.CompanyId && !a.IsDeleted && a.IsActive, ct);

            int year = sim.FirstInstallmentDateUtc.Year;
            int nextSeq = await _dbContext.EmployeePersonalLoans
                .CountAsync(l => l.CompanyId == request.CompanyId && l.RequestDateUtc.Year == year, ct) + 1;
            string folio = $"PREST-{year}-{nextSeq:D5}";
            while (await _dbContext.EmployeePersonalLoans.AnyAsync(l => l.CompanyId == request.CompanyId && l.Folio == folio, ct))
            {
                nextSeq++;
                folio = $"PREST-{year}-{nextSeq:D5}";
            }

            loan = new EmployeePersonalLoan
            {
                CompanyId = request.CompanyId,
                Folio = folio,
                PromissoryNoteNumber = $"PAG-{year}-{nextSeq:D5}",
                LoanAgreementTypeId = defaultAgreement?.Id ?? 0,
                LoanAgreementTypeName = defaultAgreement?.ConceptName ?? "PRESTAMO_PERSONAL",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User.Trim()
            };
            _dbContext.EmployeePersonalLoans.Add(loan);
        }

        loan.EmployeeId = request.EmployeeId;
        loan.EmployeeFullName = request.EmployeeFullName.Trim();
        loan.EmployeeRfc = request.EmployeeRfc?.Trim().ToUpperInvariant() ?? string.Empty;
        loan.RequestDateUtc = request.RequestDateUtc == default ? DateTime.UtcNow : request.RequestDateUtc;
        loan.StartDateUtc = sim.FirstInstallmentDateUtc;
        loan.PrincipalAmount = sim.RequestedAmount;
        loan.AnnualInterestRatePercentage = sim.ConfiguredMonthlyInterestRatePct;
        loan.TotalInterestAmount = sim.TotalInterestAmount;
        loan.TotalAmountPayable = sim.TotalPayableWithInterest;
        loan.TotalInstallments = sim.InstallmentsCount;
        loan.InstallmentAmount = sim.PeriodicDeductionAmount;
        loan.DeductionFrequency = frequencyEnum;
        loan.OutstandingBalance = sim.TotalPayableWithInterest;
        loan.Status = PersonalLoanStatus.AutorizadoFinanzas;
        loan.UpdatedAtUtc = DateTime.UtcNow;
        loan.UpdatedBy = request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);

        decimal basePrincipalPerItem = Math.Round(sim.RequestedAmount / sim.InstallmentsCount, 2);
        var installmentEntities = sim.Installments.Select(row =>
        {
            decimal interestShare = Math.Max(0m, row.DeductionAmount - basePrincipalPerItem);
            decimal principalShare = Math.Max(0m, row.DeductionAmount - interestShare);
            return new PersonalLoanInstallment
            {
                CompanyId = request.CompanyId,
                EmployeePersonalLoanId = loan.Id,
                InstallmentNumber = row.Item,
                DueDateUtc = row.DueDateUtc,
                PrincipalAmount = principalShare,
                InterestAmount = interestShare,
                TotalInstallmentAmount = row.DeductionAmount,
                AmountPaid = 0m,
                RemainingBalance = row.DeductionAmount,
                Status = InstallmentStatus.Pendiente,
                Notes = "GENERADO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User.Trim()
            };
        }).ToList();

        _dbContext.PersonalLoanInstallments.AddRange(installmentEntities);
        await _dbContext.SaveChangesAsync(ct);

        return await GetLoanByIdAsync(loan.Id, ct);
    }

    private async Task<decimal> ResolveCompanyLoanInterestRateAsync(int companyId, CancellationToken ct)
    {
        var setting = await _dbContext.CompanyParameterSettings
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted
                && (p.ParameterKey == "InteresPrestamo" || p.ParameterKey == "INTERES_PRESTAMO"))
            .OrderByDescending(p => p.Id)
            .FirstOrDefaultAsync(ct);

        if (setting == null)
            return 0m;

        return SafeConvert.TryDecimal(setting.ParameterValue, out decimal rate) ? Math.Max(0m, rate) : 0m;
    }

    private static DateTime[] ComputeLegacyQuincenas(DateTime startDate, int count)
    {
        var result = new List<DateTime>(count);
        DateTime tmp = startDate.Date;
        bool isLastDayOfMonth = tmp.AddDays(1).Day == 1;
        int q;

        if (tmp.Day < 15 || isLastDayOfMonth)
        {
            q = 1;
            tmp = tmp.AddMonths(-1);
        }
        else
        {
            q = 2;
        }

        if (isLastDayOfMonth)
            tmp = tmp.AddMonths(1);

        for (int i = 0; i < count; i++)
        {
            DateTime nextMonth = tmp.AddMonths(1);
            if (q == 1)
            {
                tmp = new DateTime(nextMonth.Year, nextMonth.Month, 15, 0, 0, 0, DateTimeKind.Utc);
                q = 2;
            }
            else
            {
                tmp = new DateTime(nextMonth.Year, nextMonth.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddDays(-1);
                q = 1;
            }

            result.Add(tmp);
        }

        return result.ToArray();
    }

    private static DateTime[] ComputeLegacyWeeklySaturdays(DateTime startDate, int count)
    {
        var result = new List<DateTime>(count);
        DateTime tmp = DateTime.SpecifyKind(startDate.Date, DateTimeKind.Utc);
        int currentDow = (int)tmp.DayOfWeek;
        int saturdayDow = (int)DayOfWeek.Saturday;
        int offset = 7 - currentDow + saturdayDow;
        int daysToAdd = offset > 7 ? offset % 7 : offset;
        tmp = tmp.AddDays(daysToAdd);

        for (int i = 0; i < count; i++)
        {
            result.Add(tmp);
            tmp = tmp.AddDays(7);
        }

        return result.ToArray();
    }
}
