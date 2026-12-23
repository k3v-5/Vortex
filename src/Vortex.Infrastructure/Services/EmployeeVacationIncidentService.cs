using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeVacationIncidentService : IEmployeeVacationIncidentService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<EmployeeVacationIncidentService> _logger;
    private readonly IValidator<CreateOrUpdateVacationLeaveBalanceRequest> _balanceValidator;
    private readonly IValidator<CreateVacationLeaveRequestDto> _vacRequestValidator;
    private readonly IValidator<ApproveVacationLeaveRequestDto> _approveValidator;
    private readonly IValidator<RejectVacationLeaveRequestDto> _rejectValidator;
    private readonly IValidator<CreateVacationNonTakenSettlementRequest> _settlementValidator;
    private readonly IValidator<CreateWorkIncidentTypeRequest> _incidentTypeValidator;
    private readonly IValidator<CreateEmployeeWorkIncidentRequest> _incidentValidator;
    private readonly IValidator<CreateOfficialHolidayRequest> _holidayValidator;

    public EmployeeVacationIncidentService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        ILogger<EmployeeVacationIncidentService> logger,
        IValidator<CreateOrUpdateVacationLeaveBalanceRequest> balanceValidator,
        IValidator<CreateVacationLeaveRequestDto> vacRequestValidator,
        IValidator<ApproveVacationLeaveRequestDto> approveValidator,
        IValidator<RejectVacationLeaveRequestDto> rejectValidator,
        IValidator<CreateVacationNonTakenSettlementRequest> settlementValidator,
        IValidator<CreateWorkIncidentTypeRequest> incidentTypeValidator,
        IValidator<CreateEmployeeWorkIncidentRequest> incidentValidator,
        IValidator<CreateOfficialHolidayRequest> holidayValidator)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _balanceValidator = balanceValidator ?? throw new ArgumentNullException(nameof(balanceValidator));
        _vacRequestValidator = vacRequestValidator ?? throw new ArgumentNullException(nameof(vacRequestValidator));
        _approveValidator = approveValidator ?? throw new ArgumentNullException(nameof(approveValidator));
        _rejectValidator = rejectValidator ?? throw new ArgumentNullException(nameof(rejectValidator));
        _settlementValidator = settlementValidator ?? throw new ArgumentNullException(nameof(settlementValidator));
        _incidentTypeValidator = incidentTypeValidator ?? throw new ArgumentNullException(nameof(incidentTypeValidator));
        _incidentValidator = incidentValidator ?? throw new ArgumentNullException(nameof(incidentValidator));
        _holidayValidator = holidayValidator ?? throw new ArgumentNullException(nameof(holidayValidator));
    }

    #region Saldos de Vacaciones Dignas

    public async Task<PagedResult<VacationLeaveBalanceDto>> GetBalancesPagedAsync(
        int companyId, string? searchTerm, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = _context.VacationLeaveBalances
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();
            query = query.Where(b =>
                b.EmployeeNumber.ToLower().Contains(term) ||
                b.EmployeeFullName.ToLower().Contains(term));
        }

        var totalItems = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(b => b.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new VacationLeaveBalanceDto(
                b.Id,
                b.CompanyId,
                b.EmployeeId,
                b.EmployeeNumber,
                b.EmployeeFullName,
                b.JobPosition,
                b.HireDate,
                b.SeniorityYears,
                b.AnniversaryDate,
                b.TotalEarnedDays,
                b.DaysTaken,
                b.DaysPending,
                b.RemainingDaysBalance,
                b.DailySalary,
                b.VacationBonusRate,
                b.VacationBonusAmount,
                b.IsActive
            ))
            .ToListAsync(ct);

        return new PagedResult<VacationLeaveBalanceDto>(items, totalItems, pageNumber, pageSize);
    }

    public async Task<Result<VacationLeaveBalanceDto>> GetBalanceByEmployeeIdAsync(
        int employeeId, int companyId, CancellationToken ct = default)
    {
        var balance = await _context.VacationLeaveBalances
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.EmployeeId == employeeId, ct);

        if (balance == null)
            return Result<VacationLeaveBalanceDto>.Failure($"No se encontró saldo vacacional para el colaborador ID {employeeId}.");

        return Result<VacationLeaveBalanceDto>.Success(MapBalanceToDto(balance));
    }

    public async Task<Result<VacationLeaveBalanceDto>> CalculateOrUpdateBalanceAsync(
        CreateOrUpdateVacationLeaveBalanceRequest request, string currentUser, CancellationToken ct = default)
    {
        var validation = await _balanceValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<VacationLeaveBalanceDto>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));

        var policy = _policyProvider.GetPolicy<IVacationIncidentPolicy>(request.CompanyId);
        int earnedDays = policy.CalculateEarnedVacationDays(request.SeniorityYears);
        decimal bonusRate = policy.GetVacationBonusRate();
        decimal bonusAmount = policy.CalculateVacationBonus(request.DailySalary, earnedDays);

        var balance = await _context.VacationLeaveBalances
            .FirstOrDefaultAsync(b => b.CompanyId == request.CompanyId && b.EmployeeId == request.EmployeeId, ct);

        if (balance == null)
        {
            balance = new VacationLeaveBalance
            {
                CompanyId = request.CompanyId,
                EmployeeId = request.EmployeeId,
                EmployeeNumber = request.EmployeeNumber,
                EmployeeFullName = request.EmployeeFullName,
                JobPosition = request.JobPosition,
                HireDate = request.HireDate,
                SeniorityYears = request.SeniorityYears,
                AnniversaryDate = request.HireDate.AddYears(request.SeniorityYears),
                TotalEarnedDays = earnedDays,
                DaysTaken = 0,
                DaysPending = 0,
                RemainingDaysBalance = earnedDays,
                DailySalary = request.DailySalary,
                VacationBonusRate = bonusRate,
                VacationBonusAmount = bonusAmount,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = currentUser
            };

            await _context.VacationLeaveBalances.AddAsync(balance, ct);
        }
        else
        {
            balance.SeniorityYears = request.SeniorityYears;
            balance.JobPosition = request.JobPosition ?? balance.JobPosition;
            balance.DailySalary = request.DailySalary;
            balance.TotalEarnedDays = earnedDays;
            balance.VacationBonusRate = bonusRate;
            balance.VacationBonusAmount = bonusAmount;
            balance.RemainingDaysBalance = Math.Max(0, earnedDays - balance.DaysTaken - balance.DaysPending);
            balance.UpdatedAtUtc = DateTime.UtcNow;
            balance.UpdatedBy = currentUser;
        }

        await _context.SaveChangesAsync(ct);
        _logger.LogInformation("Saldo de vacaciones actualizado para colaborador {EmpId} con {Days} días ganados.", request.EmployeeId, earnedDays);

        return Result<VacationLeaveBalanceDto>.Success(MapBalanceToDto(balance));
    }

    #endregion

    #region KPIs Ejecutivos

    public async Task<Result<VacationIncidentSummaryKpisDto>> GetSummaryKpisAsync(int companyId, CancellationToken ct = default)
    {
        var activeWorkers = await _context.VacationLeaveBalances
            .CountAsync(b => b.CompanyId == companyId && b.IsActive, ct);

        var pendingRequests = await _context.VacationLeaveRequests
            .CountAsync(r => r.CompanyId == companyId && (r.Status == VacationLeaveStatus.PendienteJefe || r.Status == VacationLeaveStatus.AprobadoJefe), ct);

        var daysTakenThisYear = await _context.VacationLeaveRequests
            .Where(r => r.CompanyId == companyId && r.Status == VacationLeaveStatus.AprobadoRH && r.StartDate.Year == DateTime.UtcNow.Year)
            .SumAsync(r => (int?)r.RequestedDays, ct) ?? 0;

        var bonusPaidYear = await _context.VacationLeaveRequests
            .Where(r => r.CompanyId == companyId && r.Status == VacationLeaveStatus.AprobadoRH && r.StartDate.Year == DateTime.UtcNow.Year)
            .SumAsync(r => (decimal?)r.VacationBonusPaymentAmount, ct) ?? 0m;

        var currentMonthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        var activeIncidentsMonth = await _context.EmployeeWorkIncidents
            .CountAsync(i => i.CompanyId == companyId && i.IncidentDate >= currentMonthStart, ct);

        var today = DateTime.UtcNow.Date;
        var upcomingHolidays = await _context.OfficialHolidayCalendars
            .CountAsync(h => h.CompanyId == companyId && h.HolidayDate >= today, ct);

        var kpis = new VacationIncidentSummaryKpisDto(
            activeWorkers,
            pendingRequests,
            daysTakenThisYear,
            bonusPaidYear,
            activeIncidentsMonth,
            upcomingHolidays
        );

        return Result<VacationIncidentSummaryKpisDto>.Success(kpis);
    }

    #endregion

    #region Mappers

    private static VacationLeaveBalanceDto MapBalanceToDto(VacationLeaveBalance b) =>
        new(
            b.Id,
            b.CompanyId,
            b.EmployeeId,
            b.EmployeeNumber,
            b.EmployeeFullName,
            b.JobPosition,
            b.HireDate,
            b.SeniorityYears,
            b.AnniversaryDate,
            b.TotalEarnedDays,
            b.DaysTaken,
            b.DaysPending,
            b.RemainingDaysBalance,
            b.DailySalary,
            b.VacationBonusRate,
            b.VacationBonusAmount,
            b.IsActive
        );

    private static VacationLeaveRequestDto MapRequestToDto(VacationLeaveRequest r) =>
        new(
            r.Id,
            r.CompanyId,
            r.Folio,
            r.EmployeeId,
            r.EmployeeNumber,
            r.EmployeeFullName,
            r.EmployeePosition,
            r.RequestDate,
            r.StartDate,
            r.EndDate,
            r.ReturnToWorkDate,
            r.RequestedDays,
            r.Status,
            r.Status.ToString(),
            r.ImmediateSupervisorId,
            r.ImmediateSupervisorName,
            r.ApprovedBySupervisorDate,
            r.HrApproverId,
            r.HrApproverName,
            r.ApprovedByHrDate,
            r.RejectionReason,
            r.IncludeVacationBonusPayment,
            r.VacationBonusPaymentAmount,
            r.DigitalSignatureHash,
            r.Notes
        );

    #endregion
}
