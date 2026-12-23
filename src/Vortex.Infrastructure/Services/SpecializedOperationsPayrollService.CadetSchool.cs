using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SpecializedOperationsPayrollService
{
    public async Task<IReadOnlyList<OperatorSchoolPeriodDto>> GetOperatorSchoolPeriodsAsync(int companyId, int? fiscalYear = null, CancellationToken ct = default)
    {

        var query = _context.OperatorSchoolPayrollPeriods.Where(p => p.CompanyId == companyId);
        if (fiscalYear.HasValue) query = query.Where(p => p.FiscalYear == fiscalYear.Value);

        var periods = await query.OrderByDescending(p => p.PeriodNumber).ToListAsync(ct);
        return periods.Select(p => new OperatorSchoolPeriodDto(
            p.Id, p.CompanyId, p.PeriodFolio, p.PeriodName, p.PeriodNumber, p.FiscalYear,
            p.StartDate, p.EndDate, p.Status, p.TotalDisbursedPerceptions, p.TotalDisbursedDeductions,
            p.TotalNetDisbursed, p.TotalCadetsEnrolled, p.AuthorizationToken
        )).ToList();
    }

    public async Task<OperatorSchoolPeriodDto> CreateOperatorSchoolPeriodAsync(int companyId, CreateOperatorSchoolPeriodRequest request, CancellationToken ct = default)
    {
        var folio = $"ESC-{request.FiscalYear}-P{request.PeriodNumber:D2}";
        var period = new OperatorSchoolPayrollPeriod
        {
            CompanyId = companyId,
            FiscalYear = request.FiscalYear,
            PeriodNumber = request.PeriodNumber,
            PeriodFolio = folio,
            PeriodName = request.PeriodName,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Status = "OPEN",
            CreatedBy = "HR_OPERATOR_SCHOOL"
        };

        _context.OperatorSchoolPayrollPeriods.Add(period);
        await _context.SaveChangesAsync(ct);

        return new OperatorSchoolPeriodDto(
            period.Id, period.CompanyId, period.PeriodFolio, period.PeriodName, period.PeriodNumber,
            period.FiscalYear, period.StartDate, period.EndDate, period.Status, 0, 0, 0, 0, null
        );
    }

    public async Task<IReadOnlyList<OperatorSchoolTariffDto>> GetOperatorSchoolTariffsAsync(int companyId, int? fiscalYear = null, CancellationToken ct = default)
    {

        var query = _context.OperatorSchoolPayrollTariffs.Where(t => t.CompanyId == companyId);
        if (fiscalYear.HasValue) query = query.Where(t => t.FiscalYear == fiscalYear.Value);

        var tariffs = await query.ToListAsync(ct);
        return tariffs.Select(t => new OperatorSchoolTariffDto(
            t.Id, t.CompanyId, t.FiscalYear, t.TariffCode, t.ProgramLevel, t.DailyStipendAmount,
            t.GuaranteedMinimumDailyWage, t.DailyImssWithholding, t.DailyUnionFeeWithholding,
            t.DailyIsrBaseSalary, t.IsrWithholdingPercentage, t.MealAllowanceDaily,
            t.RequiresSimulatorApproval, t.IsActive
        )).ToList();
    }

    public async Task<OperatorSchoolTariffDto> UpsertOperatorSchoolTariffAsync(int companyId, UpsertOperatorSchoolTariffRequest request, CancellationToken ct = default)
    {
        var existing = await _context.OperatorSchoolPayrollTariffs
            .FirstOrDefaultAsync(t => t.CompanyId == companyId && t.FiscalYear == request.FiscalYear && t.TariffCode == request.TariffCode, ct);

        if (existing == null)
        {
            existing = new OperatorSchoolPayrollTariff
            {
                CompanyId = companyId,
                FiscalYear = request.FiscalYear,
                TariffCode = request.TariffCode,
                CreatedBy = "ADMIN_ACADEMY"
            };
            _context.OperatorSchoolPayrollTariffs.Add(existing);
        }

        existing.ProgramLevel = request.ProgramLevel;
        existing.DailyStipendAmount = request.DailyStipendAmount;
        existing.GuaranteedMinimumDailyWage = request.GuaranteedMinimumDailyWage;
        existing.DailyImssWithholding = request.DailyImssWithholding;
        existing.DailyUnionFeeWithholding = request.DailyUnionFeeWithholding;
        existing.DailyIsrBaseSalary = request.DailyIsrBaseSalary;
        existing.IsrWithholdingPercentage = request.IsrWithholdingPercentage;
        existing.MealAllowanceDaily = request.MealAllowanceDaily;
        existing.RequiresSimulatorApproval = request.RequiresSimulatorApproval;
        existing.IsActive = request.IsActive;
        existing.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return new OperatorSchoolTariffDto(
            existing.Id, existing.CompanyId, existing.FiscalYear, existing.TariffCode, existing.ProgramLevel,
            existing.DailyStipendAmount, existing.GuaranteedMinimumDailyWage, existing.DailyImssWithholding,
            existing.DailyUnionFeeWithholding, existing.DailyIsrBaseSalary, existing.IsrWithholdingPercentage,
            existing.MealAllowanceDaily, existing.RequiresSimulatorApproval, existing.IsActive
        );
    }

    public async Task<IReadOnlyList<OperatorSchoolReceiptDto>> GetOperatorSchoolReceiptsAsync(int companyId, int periodId, CancellationToken ct = default)
    {

        var receipts = await _context.OperatorSchoolPayrollReceipts
            .Where(r => r.CompanyId == companyId && r.PeriodId == periodId)
            .OrderBy(r => r.OperatorName)
            .ToListAsync(ct);

        return receipts.Select(r => new OperatorSchoolReceiptDto(
            r.Id, r.CompanyId, r.PeriodId, r.OperatorId, r.OperatorName, r.OperatorEmployeeNumber,
            r.ReceiptDate, r.DaysAttended, r.DaysAbsentUnjustified, r.DaysSuspended, r.DaysMedicalLeave,
            r.DailyRate, r.GrossPerceptions, r.TotalDeductions, r.NetPayment, r.SimulatorEvaluationScore,
            r.MeetsAttendanceIncentive, r.AttendanceBonus, r.Status, r.BankDepositReference,
            r.BankClabe, r.AuthorizationToken, r.AuthorizedAtUtc, r.AuthorizedBy
        )).ToList();
    }

    public async Task<OperatorSchoolReceiptDto> CalculateCadetPayrollAsync(int companyId, CalculateCadetPayrollRequest request, CancellationToken ct = default)
    {
        var period = await _context.OperatorSchoolPayrollPeriods
            .FirstOrDefaultAsync(p => p.Id == request.PeriodId && p.CompanyId == companyId, ct)
            ?? throw new InvalidOperationException($"El período de Escuelita #{request.PeriodId} no existe.");

        var policy = GetPolicy(companyId);
        var tariff = await _context.OperatorSchoolPayrollTariffs
            .FirstOrDefaultAsync(t => t.CompanyId == companyId && t.FiscalYear == period.FiscalYear && t.IsActive, ct);

        var dailyRate = tariff?.DailyStipendAmount ?? policy.GetDefaultCadetDailyStipend();
        var mealDaily = tariff?.MealAllowanceDaily ?? 60.00m;
        var imssDaily = tariff?.DailyImssWithholding ?? 12.50m;
        var unionDaily = tariff?.DailyUnionFeeWithholding ?? 5.00m;

        var meetsIncentive = request.DaysAttended >= 6 && request.DaysAbsentUnjustified == 0 &&
                             (!policy.RequiresSimulatorApprovalForCadet() || request.SimulatorEvaluationScore >= 80);

        var attendanceBonus = meetsIncentive ? policy.GetCadetAttendanceBonus() : 0.00m;

        var basePerceptions = (request.DaysAttended * dailyRate) + (request.DaysAttended * mealDaily);
        var gross = basePerceptions + attendanceBonus;

        var imssTotal = request.DaysAttended * imssDaily;
        var unionTotal = request.DaysAttended * unionDaily;
        var isrBase = Math.Max(0, gross - imssTotal);
        var isrRate = tariff?.IsrWithholdingPercentage ?? 0.04m;
        var isrTotal = Math.Round(isrBase * isrRate, 2);

        var deductions = imssTotal + unionTotal + isrTotal;
        var net = gross - deductions;

        var receipt = await _context.OperatorSchoolPayrollReceipts
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.PeriodId == request.PeriodId && r.OperatorId == request.OperatorId, ct);

        if (receipt == null)
        {
            receipt = new OperatorSchoolPayrollReceipt
            {
                CompanyId = companyId,
                PeriodId = request.PeriodId,
                OperatorId = request.OperatorId,
                OperatorName = request.OperatorName,
                OperatorEmployeeNumber = request.OperatorEmployeeNumber,
                CreatedBy = "CADET_PAYROLL_ENGINE"
            };
            _context.OperatorSchoolPayrollReceipts.Add(receipt);
        }

        receipt.ReceiptDate = DateTime.UtcNow;
        receipt.DaysAttended = request.DaysAttended;
        receipt.DaysAbsentUnjustified = request.DaysAbsentUnjustified;
        receipt.DaysSuspended = request.DaysSuspended;
        receipt.DaysMedicalLeave = request.DaysMedicalLeave;
        receipt.DailyRate = dailyRate;
        receipt.GrossPerceptions = gross;
        receipt.TotalDeductions = deductions;
        receipt.NetPayment = net;
        receipt.SimulatorEvaluationScore = request.SimulatorEvaluationScore;
        receipt.MeetsAttendanceIncentive = meetsIncentive;
        receipt.AttendanceBonus = attendanceBonus;
        receipt.Status = "GENERATED";
        receipt.BankClabe = request.BankClabe;
        receipt.BankDepositReference = $"DEP-ESC-{period.PeriodNumber:D2}-{request.OperatorEmployeeNumber}";

        await _context.SaveChangesAsync(ct);

        var allReceipts = await _context.OperatorSchoolPayrollReceipts
            .Where(r => r.CompanyId == companyId && r.PeriodId == request.PeriodId)
            .ToListAsync(ct);

        period.TotalDisbursedPerceptions = allReceipts.Sum(r => r.GrossPerceptions);
        period.TotalDisbursedDeductions = allReceipts.Sum(r => r.TotalDeductions);
        period.TotalNetDisbursed = allReceipts.Sum(r => r.NetPayment);
        period.TotalCadetsEnrolled = allReceipts.Count;
        await _context.SaveChangesAsync(ct);

        return new OperatorSchoolReceiptDto(
            receipt.Id, receipt.CompanyId, receipt.PeriodId, receipt.OperatorId, receipt.OperatorName,
            receipt.OperatorEmployeeNumber, receipt.ReceiptDate, receipt.DaysAttended, receipt.DaysAbsentUnjustified,
            receipt.DaysSuspended, receipt.DaysMedicalLeave, receipt.DailyRate, receipt.GrossPerceptions,
            receipt.TotalDeductions, receipt.NetPayment, receipt.SimulatorEvaluationScore,
            receipt.MeetsAttendanceIncentive, receipt.AttendanceBonus, receipt.Status,
            receipt.BankDepositReference, receipt.BankClabe, receipt.AuthorizationToken,
            receipt.AuthorizedAtUtc, receipt.AuthorizedBy
        );
    }

    public async Task<OperatorSchoolPeriodDto> AuthorizeOperatorSchoolPeriodAsync(int companyId, AuthorizeBatchRequest request, CancellationToken ct = default)
    {
        var period = await _context.OperatorSchoolPayrollPeriods
            .Include(p => p.Receipts)
            .FirstOrDefaultAsync(p => p.Id == request.PeriodId && p.CompanyId == companyId, ct)
            ?? throw new InvalidOperationException($"El periodo de Escuelita #{request.PeriodId} no fue encontrado.");

        var policy = GetPolicy(companyId);
        if (policy.RequiresSoxSecurityToken(period.TotalNetDisbursed))
        {
            if (!policy.ValidateSecurityToken(request.SoxSecurityToken, period.PeriodFolio))
            {
                throw new InvalidOperationException($"Gobernanza Control Interno: Token de seguridad HMAC-SHA256 inválido o faltante para autorizar dispersión por ${period.TotalNetDisbursed:N2}.");
            }
        }

        var authToken = request.SoxSecurityToken ?? $"AUTH-ESC-{DateTime.UtcNow:yyyyMMddHHmmss}";
        period.Status = "AUTHORIZED";
        period.AuthorizationToken = authToken;

        foreach (var r in period.Receipts)
        {
            r.Status = "AUTHORIZED";
            r.AuthorizationToken = authToken;
            r.AuthorizedAtUtc = DateTime.UtcNow;
            r.AuthorizedBy = "PAYROLL_DIRECTOR";
        }

        _context.SpecializedOperationsPayrollAuditLogs.Add(new SpecializedOperationsPayrollAuditLog
        {
            CompanyId = companyId,
            OperationType = "AUTHORIZE_CADET_PERIOD",
            EntityName = nameof(OperatorSchoolPayrollPeriod),
            EntityId = period.Id,
            Description = $"Periodo {period.PeriodFolio} autorizado con {period.Receipts.Count} cadetes por un total de ${period.TotalNetDisbursed:N2}.",
            SecurityTokenUsed = request.SoxSecurityToken,
            PerformedBy = "PAYROLL_DIRECTOR"
        });

        await _context.SaveChangesAsync(ct);

        return new OperatorSchoolPeriodDto(
            period.Id, period.CompanyId, period.PeriodFolio, period.PeriodName, period.PeriodNumber,
            period.FiscalYear, period.StartDate, period.EndDate, period.Status, period.TotalDisbursedPerceptions,
            period.TotalDisbursedDeductions, period.TotalNetDisbursed, period.TotalCadetsEnrolled, period.AuthorizationToken
        );
    }
}
