using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeVacationIncidentService
{
    public async Task<PagedResult<VacationNonTakenSettlementDto>> GetSettlementsPagedAsync(
        int companyId, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = _context.VacationNonTakenSettlements
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId);

        var totalItems = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(s => s.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new VacationNonTakenSettlementDto(
                s.Id,
                s.CompanyId,
                s.SettlementFolio,
                s.EmployeeId,
                s.EmployeeNumber,
                s.EmployeeFullName,
                s.DaysSettledCount,
                s.DailySalaryRate,
                s.TotalCompensationAmount,
                s.VacationBonusCompensationAmount,
                s.GrandTotalSettlement,
                s.SettlementDate,
                s.Reason,
                s.PaymentStatus,
                s.Notes
            ))
            .ToListAsync(ct);

        return new PagedResult<VacationNonTakenSettlementDto>(items, totalItems, pageNumber, pageSize);
    }

    public async Task<Result<VacationNonTakenSettlementDto>> CreateSettlementAsync(
        CreateVacationNonTakenSettlementRequest request, string currentUser, CancellationToken ct = default)
    {
        var validation = await _settlementValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<VacationNonTakenSettlementDto>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));

        var policy = _policyProvider.GetPolicy<IVacationIncidentPolicy>(request.CompanyId);
        decimal bonusRate = policy.GetVacationBonusRate();

        decimal compensationAmount = Math.Round(request.DaysSettledCount * request.DailySalaryRate, 2);
        decimal bonusCompensation = Math.Round(compensationAmount * bonusRate, 2);
        decimal grandTotal = compensationAmount + bonusCompensation;

        var count = await _context.VacationNonTakenSettlements.CountAsync(s => s.CompanyId == request.CompanyId, ct);
        var folio = $"VNT-{DateTime.UtcNow.Year}-{(count + 1):D5}";

        var settlement = new VacationNonTakenSettlement
        {
            CompanyId = request.CompanyId,
            SettlementFolio = folio,
            EmployeeId = request.EmployeeId,
            EmployeeNumber = request.EmployeeNumber,
            EmployeeFullName = request.EmployeeFullName,
            DaysSettledCount = request.DaysSettledCount,
            DailySalaryRate = request.DailySalaryRate,
            TotalCompensationAmount = compensationAmount,
            VacationBonusCompensationAmount = bonusCompensation,
            GrandTotalSettlement = grandTotal,
            SettlementDate = DateTime.UtcNow,
            Reason = request.Reason,
            PaymentStatus = "PAGADO",
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = currentUser
        };

        var balance = await _context.VacationLeaveBalances
            .FirstOrDefaultAsync(b => b.CompanyId == request.CompanyId && b.EmployeeId == request.EmployeeId, ct);

        if (balance != null)
        {
            balance.DaysTaken += request.DaysSettledCount;
            balance.RemainingDaysBalance = Math.Max(0, balance.RemainingDaysBalance - request.DaysSettledCount);
            balance.UpdatedAtUtc = DateTime.UtcNow;
            balance.UpdatedBy = currentUser;
        }

        await _context.VacationNonTakenSettlements.AddAsync(settlement, ct);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Finiquito de vacaciones no tomadas {Folio} creado por monto total {Total}.", folio, grandTotal);

        var dto = new VacationNonTakenSettlementDto(
            settlement.Id,
            settlement.CompanyId,
            settlement.SettlementFolio,
            settlement.EmployeeId,
            settlement.EmployeeNumber,
            settlement.EmployeeFullName,
            settlement.DaysSettledCount,
            settlement.DailySalaryRate,
            settlement.TotalCompensationAmount,
            settlement.VacationBonusCompensationAmount,
            settlement.GrandTotalSettlement,
            settlement.SettlementDate,
            settlement.Reason,
            settlement.PaymentStatus,
            settlement.Notes
        );

        return Result<VacationNonTakenSettlementDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<OfficialHolidayCalendarDto>>> GetHolidaysAsync(
        int companyId, int? fiscalYear, CancellationToken ct = default)
    {
        var year = fiscalYear ?? DateTime.UtcNow.Year;
        var holidays = await _context.OfficialHolidayCalendars
            .AsNoTracking()
            .Where(h => h.CompanyId == companyId && h.FiscalYear == year)
            .OrderBy(h => h.HolidayDate)
            .Select(h => new OfficialHolidayCalendarDto(
                h.Id,
                h.CompanyId,
                h.FiscalYear,
                h.HolidayDate,
                h.Name,
                h.Description,
                h.IsMandatoryLftArt74,
                h.IsContractualUnionDay,
                h.OvertimePremiumMultiplier
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<OfficialHolidayCalendarDto>>.Success(holidays);
    }

    public async Task<Result<OfficialHolidayCalendarDto>> CreateHolidayAsync(
        CreateOfficialHolidayRequest request, string currentUser, CancellationToken ct = default)
    {
        var validation = await _holidayValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<OfficialHolidayCalendarDto>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));

        var policy = _policyProvider.GetPolicy<IVacationIncidentPolicy>(request.CompanyId);
        decimal multiplier = request.OvertimePremiumMultiplier > 0
            ? request.OvertimePremiumMultiplier
            : policy.CalculateHolidayOvertimeMultiplier();

        var holiday = new OfficialHolidayCalendar
        {
            CompanyId = request.CompanyId,
            FiscalYear = request.FiscalYear,
            HolidayDate = request.HolidayDate,
            Name = request.Name,
            Description = request.Description,
            IsMandatoryLftArt74 = request.IsMandatoryLftArt74,
            IsContractualUnionDay = request.IsContractualUnionDay,
            OvertimePremiumMultiplier = multiplier,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = currentUser
        };

        await _context.OfficialHolidayCalendars.AddAsync(holiday, ct);
        await _context.SaveChangesAsync(ct);

        var dto = new OfficialHolidayCalendarDto(
            holiday.Id,
            holiday.CompanyId,
            holiday.FiscalYear,
            holiday.HolidayDate,
            holiday.Name,
            holiday.Description,
            holiday.IsMandatoryLftArt74,
            holiday.IsContractualUnionDay,
            holiday.OvertimePremiumMultiplier
        );

        return Result<OfficialHolidayCalendarDto>.Success(dto);
    }
}
