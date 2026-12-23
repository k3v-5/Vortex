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
    public async Task<IReadOnlyList<CargoLashingPeriodDto>> GetCargoLashingPeriodsAsync(int companyId, int? fiscalYear = null, CancellationToken ct = default)
    {

        var query = _context.CargoLashingPayrollPeriods.Where(p => p.CompanyId == companyId);
        if (fiscalYear.HasValue) query = query.Where(p => p.FiscalYear == fiscalYear.Value);

        var periods = await query.OrderByDescending(p => p.PeriodNumber).ToListAsync(ct);
        return periods.Select(p => new CargoLashingPeriodDto(
            p.Id, p.CompanyId, p.PeriodFolio, p.PeriodName, p.PeriodNumber, p.FiscalYear,
            p.StartDate, p.EndDate, p.Status, p.TotalDisbursedPerceptions, p.TotalDisbursedDeductions,
            p.TotalNetDisbursed, p.TotalWorkersCount, p.AuthorizationToken
        )).ToList();
    }

    public async Task<CargoLashingPeriodDto> CreateCargoLashingPeriodAsync(int companyId, CreateCargoLashingPeriodRequest request, CancellationToken ct = default)
    {
        var folio = $"AMR-{request.FiscalYear}-P{request.PeriodNumber:D2}";
        var period = new CargoLashingPayrollPeriod
        {
            CompanyId = companyId,
            FiscalYear = request.FiscalYear,
            PeriodNumber = request.PeriodNumber,
            PeriodFolio = folio,
            PeriodName = request.PeriodName,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Status = "OPEN",
            CreatedBy = "YARD_DISPATCH_SUPERVISOR"
        };

        _context.CargoLashingPayrollPeriods.Add(period);
        await _context.SaveChangesAsync(ct);

        return new CargoLashingPeriodDto(
            period.Id, period.CompanyId, period.PeriodFolio, period.PeriodName, period.PeriodNumber,
            period.FiscalYear, period.StartDate, period.EndDate, period.Status, 0, 0, 0, 0, null
        );
    }

    public async Task<IReadOnlyList<CargoLashingTariffDto>> GetCargoLashingTariffsAsync(int companyId, int? fiscalYear = null, CancellationToken ct = default)
    {

        var query = _context.CargoLashingTariffRules.Where(t => t.CompanyId == companyId);
        if (fiscalYear.HasValue) query = query.Where(t => t.FiscalYear == fiscalYear.Value);

        var tariffs = await query.ToListAsync(ct);
        return tariffs.Select(t => new CargoLashingTariffDto(
            t.Id, t.CompanyId, t.FiscalYear, t.TariffCode, t.PlatformType, t.DayShiftRate,
            t.NightShiftRate, t.DinnerAllowanceRate, t.HolidayShiftRate, t.OutOfTownDayRate,
            t.OutOfTownNightRate, t.OutOfTownHolidayRate, t.HazmatRiskSurchargeRate,
            t.MinimumDailyGuaranteedWage, t.MinimumWeeklyGuaranteedWage, t.UnionFeePercentage, t.IsActive
        )).ToList();
    }

    public async Task<CargoLashingTariffDto> UpsertCargoLashingTariffAsync(int companyId, UpsertCargoLashingTariffRequest request, CancellationToken ct = default)
    {
        var existing = await _context.CargoLashingTariffRules
            .FirstOrDefaultAsync(t => t.CompanyId == companyId && t.FiscalYear == request.FiscalYear && t.TariffCode == request.TariffCode, ct);

        if (existing == null)
        {
            existing = new CargoLashingTariffRule
            {
                CompanyId = companyId,
                FiscalYear = request.FiscalYear,
                TariffCode = request.TariffCode,
                CreatedBy = "LOGISTICS_ADMIN"
            };
            _context.CargoLashingTariffRules.Add(existing);
        }

        existing.PlatformType = request.PlatformType;
        existing.DayShiftRate = request.DayShiftRate;
        existing.NightShiftRate = request.NightShiftRate;
        existing.DinnerAllowanceRate = request.DinnerAllowanceRate;
        existing.HolidayShiftRate = request.HolidayShiftRate;
        existing.OutOfTownDayRate = request.OutOfTownDayRate;
        existing.OutOfTownNightRate = request.OutOfTownNightRate;
        existing.OutOfTownHolidayRate = request.OutOfTownHolidayRate;
        existing.HazmatRiskSurchargeRate = request.HazmatRiskSurchargeRate;
        existing.MinimumDailyGuaranteedWage = request.MinimumDailyGuaranteedWage;
        existing.MinimumWeeklyGuaranteedWage = request.MinimumWeeklyGuaranteedWage;
        existing.UnionFeePercentage = request.UnionFeePercentage;
        existing.IsActive = request.IsActive;
        existing.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return new CargoLashingTariffDto(
            existing.Id, existing.CompanyId, existing.FiscalYear, existing.TariffCode, existing.PlatformType,
            existing.DayShiftRate, existing.NightShiftRate, existing.DinnerAllowanceRate, existing.HolidayShiftRate,
            existing.OutOfTownDayRate, existing.OutOfTownNightRate, existing.OutOfTownHolidayRate,
            existing.HazmatRiskSurchargeRate, existing.MinimumDailyGuaranteedWage, existing.MinimumWeeklyGuaranteedWage,
            existing.UnionFeePercentage, existing.IsActive
        );
    }

    public async Task<IReadOnlyList<CargoLashingReceiptDto>> GetCargoLashingReceiptsAsync(int companyId, int periodId, CancellationToken ct = default)
    {

        var receipts = await _context.CargoLashingPayrollReceipts
            .Where(r => r.CompanyId == companyId && r.PeriodId == periodId)
            .OrderBy(r => r.WorkerName)
            .ToListAsync(ct);

        return receipts.Select(r => new CargoLashingReceiptDto(
            r.Id, r.CompanyId, r.PeriodId, r.WorkerId, r.WorkerName, r.EmployeeNumber,
            r.ReceiptDate, r.DayShiftsCompleted, r.NightShiftsCompleted, r.HolidayShiftsCompleted,
            r.HazmatLashingsCompleted, r.GrossPerceptions, r.GuaranteedMinimumAdjustment,
            r.TotalDeductions, r.NetPayment, r.Status, r.BankDepositReference, r.BankClabe,
            r.AuthorizationToken, r.AuthorizedAtUtc, r.AuthorizedBy
        )).ToList();
    }

    public async Task<CargoLashingReceiptDto> CalculateCargoLashingPayrollAsync(int companyId, CalculateCargoLashingPayrollRequest request, CancellationToken ct = default)
    {
        var period = await _context.CargoLashingPayrollPeriods
            .FirstOrDefaultAsync(p => p.Id == request.PeriodId && p.CompanyId == companyId, ct)
            ?? throw new InvalidOperationException($"El período de Amarradores #{request.PeriodId} no existe.");

        var policy = GetPolicy(companyId);
        var tariff = await _context.CargoLashingTariffRules
            .FirstOrDefaultAsync(t => t.CompanyId == companyId && t.FiscalYear == period.FiscalYear && t.IsActive, ct);

        var dayRate = tariff?.DayShiftRate ?? 220.00m;
        var nightRate = tariff?.NightShiftRate ?? 310.00m;
        var holRate = tariff?.HolidayShiftRate ?? 450.00m;
        var hazmatSurcharge = policy.GetCargoLashingHazmatSurchargeRate();
        var minWeekly = tariff?.MinimumWeeklyGuaranteedWage ?? policy.GetMinimumWeeklyLashingWage();
        var unionFeePct = tariff?.UnionFeePercentage ?? 0.025m;

        var dayPay = request.DayShiftsCompleted * dayRate;
        var nightPay = request.NightShiftsCompleted * nightRate;
        var holPay = request.HolidayShiftsCompleted * holRate;
        var hazmatPay = request.HazmatLashingsCompleted * (dayRate * (1 + hazmatSurcharge));

        var subtotal = dayPay + nightPay + holPay + hazmatPay;
        var guaranteedAdjustment = subtotal < minWeekly ? minWeekly - subtotal : 0.00m;
        var gross = subtotal + guaranteedAdjustment;

        var deductions = Math.Round(gross * unionFeePct, 2);
        var net = gross - deductions;

        var receipt = await _context.CargoLashingPayrollReceipts
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.PeriodId == request.PeriodId && r.WorkerId == request.WorkerId, ct);

        if (receipt == null)
        {
            receipt = new CargoLashingPayrollReceipt
            {
                CompanyId = companyId,
                PeriodId = request.PeriodId,
                WorkerId = request.WorkerId,
                WorkerName = request.WorkerName,
                EmployeeNumber = request.EmployeeNumber,
                CreatedBy = "LASHING_PAYROLL_ENGINE"
            };
            _context.CargoLashingPayrollReceipts.Add(receipt);
        }

        receipt.ReceiptDate = DateTime.UtcNow;
        receipt.DayShiftsCompleted = request.DayShiftsCompleted;
        receipt.NightShiftsCompleted = request.NightShiftsCompleted;
        receipt.HolidayShiftsCompleted = request.HolidayShiftsCompleted;
        receipt.HazmatLashingsCompleted = request.HazmatLashingsCompleted;
        receipt.GrossPerceptions = gross;
        receipt.GuaranteedMinimumAdjustment = guaranteedAdjustment;
        receipt.TotalDeductions = deductions;
        receipt.NetPayment = net;
        receipt.Status = "GENERATED";
        receipt.BankClabe = request.BankClabe;
        receipt.BankDepositReference = $"DEP-AMR-{period.PeriodNumber:D2}-{request.EmployeeNumber}";

        await _context.SaveChangesAsync(ct);

        var allReceipts = await _context.CargoLashingPayrollReceipts
            .Where(r => r.CompanyId == companyId && r.PeriodId == request.PeriodId)
            .ToListAsync(ct);

        period.TotalDisbursedPerceptions = allReceipts.Sum(r => r.GrossPerceptions);
        period.TotalDisbursedDeductions = allReceipts.Sum(r => r.TotalDeductions);
        period.TotalNetDisbursed = allReceipts.Sum(r => r.NetPayment);
        period.TotalWorkersCount = allReceipts.Count;
        await _context.SaveChangesAsync(ct);

        return new CargoLashingReceiptDto(
            receipt.Id, receipt.CompanyId, receipt.PeriodId, receipt.WorkerId, receipt.WorkerName,
            receipt.EmployeeNumber, receipt.ReceiptDate, receipt.DayShiftsCompleted, receipt.NightShiftsCompleted,
            receipt.HolidayShiftsCompleted, receipt.HazmatLashingsCompleted, receipt.GrossPerceptions,
            receipt.GuaranteedMinimumAdjustment, receipt.TotalDeductions, receipt.NetPayment,
            receipt.Status, receipt.BankDepositReference, receipt.BankClabe, receipt.AuthorizationToken,
            receipt.AuthorizedAtUtc, receipt.AuthorizedBy
        );
    }

    public async Task<CargoLashingPeriodDto> AuthorizeCargoLashingPeriodAsync(int companyId, AuthorizeBatchRequest request, CancellationToken ct = default)
    {
        var period = await _context.CargoLashingPayrollPeriods
            .Include(p => p.Receipts)
            .FirstOrDefaultAsync(p => p.Id == request.PeriodId && p.CompanyId == companyId, ct)
            ?? throw new InvalidOperationException($"El periodo de Amarradores #{request.PeriodId} no existe.");

        var policy = GetPolicy(companyId);
        if (policy.RequiresSoxSecurityToken(period.TotalNetDisbursed))
        {
            if (!policy.ValidateSecurityToken(request.SoxSecurityToken, period.PeriodFolio))
            {
                throw new InvalidOperationException($"Gobernanza Control Interno: Token de seguridad HMAC-SHA256 obligatorio para autorizar lote de amarradores por ${period.TotalNetDisbursed:N2}.");
            }
        }

        var authToken = request.SoxSecurityToken ?? $"AUTH-AMR-{DateTime.UtcNow:yyyyMMddHHmmss}";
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
            OperationType = "AUTHORIZE_LASHING_PERIOD",
            EntityName = nameof(CargoLashingPayrollPeriod),
            EntityId = period.Id,
            Description = $"Periodo {period.PeriodFolio} autorizado con {period.Receipts.Count} amarradores por ${period.TotalNetDisbursed:N2}.",
            SecurityTokenUsed = request.SoxSecurityToken,
            PerformedBy = "PAYROLL_DIRECTOR"
        });

        await _context.SaveChangesAsync(ct);

        return new CargoLashingPeriodDto(
            period.Id, period.CompanyId, period.PeriodFolio, period.PeriodName, period.PeriodNumber,
            period.FiscalYear, period.StartDate, period.EndDate, period.Status, period.TotalDisbursedPerceptions,
            period.TotalDisbursedDeductions, period.TotalNetDisbursed, period.TotalWorkersCount, period.AuthorizationToken
        );
    }
}
