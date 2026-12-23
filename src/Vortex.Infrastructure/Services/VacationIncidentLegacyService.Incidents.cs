using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public sealed partial class VacationIncidentLegacyService
{
    public async Task<Result<EmployeeVacationIncidentReportDto>> SaveVacationIncidentAsync(
        SaveEmployeeVacationIncidentRequest request,
        CancellationToken ct = default)
    {
        var vr = await _incidentValidator.ValidateAsync(request, ct);
        if (!vr.IsValid)
            return Result<EmployeeVacationIncidentReportDto>.Failure(string.Join(" ", vr.Errors.Select(e => e.ErrorMessage)), "VALIDATION");

        var emp = await _db.Employees.Include(e => e.Employment).IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.Id == request.EmployeeId && !e.IsDeleted, ct);
        if (emp == null)
            return Result<EmployeeVacationIncidentReportDto>.Failure("Trabajador no encontrado.", "NOT_FOUND");

        var period = await _db.VacationFiscalPeriodCatalogs.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.Id == request.VacationPeriodId && !p.IsDeleted, ct);
        if (period == null)
            return Result<EmployeeVacationIncidentReportDto>.Failure("Periodo vacacional no encontrado.", "NOT_FOUND");

        var startDay = request.StartDateUtc.Date;
        var endDay = request.EndDateUtc.Date;
        var overlap = await _db.VacationLeaveRequests
            .IgnoreQueryFilters()
            .AnyAsync(r =>
                r.CompanyId == request.CompanyId &&
                r.EmployeeId == request.EmployeeId &&
                !r.IsDeleted &&
                r.Status != VacationLeaveStatus.Cancelado &&
                r.Status != VacationLeaveStatus.Rechazado &&
                r.StartDate.Date <= endDay &&
                r.EndDate.Date >= startDay, ct);

        if (overlap)
            return Result<EmployeeVacationIncidentReportDto>.Failure(
                "El trabajador ya cuenta con una incidencia de vacaciones en el rango de fechas seleccionado.",
                "VACATION_DATE_OVERLAP");

        var requestedDays = (int)(endDay - startDay).TotalDays + 1;
        var periodBalance = await _db.EmployeeVacationPeriodBalances
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(b => b.CompanyId == request.CompanyId && b.EmployeeId == request.EmployeeId && b.VacationPeriodId == request.VacationPeriodId && !b.IsDeleted, ct);

        if (periodBalance != null && periodBalance.RemainingBalanceDays < requestedDays)
            return Result<EmployeeVacationIncidentReportDto>.Failure(
                $"Saldo insuficiente en periodo {period.PeriodLabel}: disponibles {periodBalance.RemainingBalanceDays}, solicitados {requestedDays}.",
                "INSUFFICIENT_BALANCE");

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var count = await _db.VacationLeaveRequests.IgnoreQueryFilters().CountAsync(r => r.CompanyId == request.CompanyId, ct);
        var folio = $"VAC-{DateTime.UtcNow.Year}-{(count + 1):D5}";
        var dailySalary = emp.Employment?.DailySalary ?? 0m;
        decimal bonus = request.IncludeVacationBonusPayment ? Math.Round(dailySalary * requestedDays * 0.25m, 2) : 0m;
        var sigPayload = $"{folio}|{emp.Id}|{startDay:yyyyMMdd}|{endDay:yyyyMMdd}|{requestedDays}";
        var fullName = $"{emp.FirstName} {emp.LastName}".Trim();

        var vacReq = new VacationLeaveRequest
        {
            CompanyId = request.CompanyId,
            Folio = folio,
            EmployeeId = emp.Id,
            EmployeeNumber = emp.EmployeeNumber,
            EmployeeFullName = fullName,
            RequestDate = DateTime.UtcNow,
            StartDate = startDay,
            EndDate = endDay,
            ReturnToWorkDate = request.ReturnToWorkDateUtc.Date,
            RequestedDays = requestedDays,
            Status = VacationLeaveStatus.PendienteJefe,
            IncludeVacationBonusPayment = request.IncludeVacationBonusPayment,
            VacationBonusPaymentAmount = bonus,
            DigitalSignatureHash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(sigPayload),
            Notes = request.Notes?.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };
        _db.VacationLeaveRequests.Add(vacReq);
        await _db.SaveChangesAsync(ct);

        for (var dt = startDay; dt <= endDay; dt = dt.AddDays(1))
        {
            _db.EmployeeVacationDayDetails.Add(new EmployeeVacationDayDetail
            {
                CompanyId = request.CompanyId,
                VacationRequestId = vacReq.Id,
                EmployeeId = emp.Id,
                VacationPeriodId = request.VacationPeriodId,
                VacationDateUtc = dt,
                IsPaid = false,
                Status = "PENDIENTE",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            });
        }

        if (periodBalance != null)
        {
            periodBalance.RemainingBalanceDays -= requestedDays;
            periodBalance.UpdatedAtUtc = DateTime.UtcNow;
            periodBalance.UpdatedBy = actor;
        }

        await _db.SaveChangesAsync(ct);
        return await GetVacationIncidentReportAsync(request.CompanyId, vacReq.Id, ct);
    }

    public async Task<Result<EmployeeVacationIncidentReportDto>> GetVacationIncidentReportAsync(
        int companyId,
        int vacationRequestId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || vacationRequestId <= 0)
            return Result<EmployeeVacationIncidentReportDto>.Failure("Empresa y solicitud requeridos.", "VALIDATION");

        var vacReq = await _db.VacationLeaveRequests
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == vacationRequestId && !r.IsDeleted, ct);

        if (vacReq == null)
            return Result<EmployeeVacationIncidentReportDto>.Failure("Solicitud de vacaciones no encontrada.", "NOT_FOUND");

        var days = await _db.EmployeeVacationDayDetails
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && d.VacationRequestId == vacationRequestId && !d.IsDeleted)
            .OrderBy(d => d.VacationDateUtc)
            .ToListAsync(ct);

        return Result<EmployeeVacationIncidentReportDto>.Success(new EmployeeVacationIncidentReportDto(
            vacReq.Id,
            vacReq.CompanyId,
            vacReq.Folio,
            vacReq.EmployeeId,
            vacReq.EmployeeNumber,
            vacReq.EmployeeFullName,
            vacReq.StartDate,
            vacReq.EndDate,
            vacReq.ReturnToWorkDate,
            vacReq.RequestedDays,
            vacReq.VacationBonusPaymentAmount,
            vacReq.Status.ToString(),
            vacReq.ImmediateSupervisorName,
            vacReq.ApprovedBySupervisorDate,
            days.Select(d => new EmployeeVacationDayItemDto(
                d.Id, d.VacationRequestId, d.VacationDateUtc, d.IsPaid, d.ChiefDeauthorizedBy, d.ChiefDeauthorizedAtUtc, d.Status)).ToList()));
    }

    public async Task<Result<EmployeeVacationIncidentReportDto>> DeauthorizeVacationIncidentAsync(
        DeauthorizeVacationIncidentRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.VacationRequestId <= 0)
            return Result<EmployeeVacationIncidentReportDto>.Failure("Empresa y solicitud requeridos.", "VALIDATION");

        var vacReq = await _db.VacationLeaveRequests
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.Id == request.VacationRequestId && !r.IsDeleted, ct);

        if (vacReq == null)
            return Result<EmployeeVacationIncidentReportDto>.Failure("Solicitud de vacaciones no encontrada.", "NOT_FOUND");

        if (vacReq.Status == VacationLeaveStatus.Cancelado || vacReq.Status == VacationLeaveStatus.Rechazado)
            return Result<EmployeeVacationIncidentReportDto>.Failure("La solicitud ya está cancelada o rechazada.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var authType = string.IsNullOrWhiteSpace(request.AuthorizationType) ? "JEFE" : request.AuthorizationType.Trim().ToUpperInvariant();

        if (authType == "RH")
        {
            vacReq.HrApproverId = null;
            vacReq.HrApproverName = null;
            vacReq.ApprovedByHrDate = null;
            vacReq.Status = VacationLeaveStatus.AprobadoJefe;
        }
        else
        {
            vacReq.ImmediateSupervisorId = null;
            vacReq.ImmediateSupervisorName = null;
            vacReq.ApprovedBySupervisorDate = null;
            vacReq.Status = VacationLeaveStatus.PendienteJefe;
        }

        if (!string.IsNullOrWhiteSpace(request.Reason))
            vacReq.Notes = request.Reason.Trim();
        vacReq.UpdatedAtUtc = DateTime.UtcNow;
        vacReq.UpdatedBy = actor;

        var days = await _db.EmployeeVacationDayDetails
            .IgnoreQueryFilters()
            .Where(d => d.CompanyId == request.CompanyId && d.VacationRequestId == request.VacationRequestId && !d.IsDeleted)
            .ToListAsync(ct);

        foreach (var d in days)
        {
            d.ChiefDeauthorizedBy = actor;
            d.ChiefDeauthorizedAtUtc = DateTime.UtcNow;
            d.Status = "DESAUTORIZADA";
            d.UpdatedAtUtc = DateTime.UtcNow;
            d.UpdatedBy = actor;
        }

        await _db.SaveChangesAsync(ct);
        return await GetVacationIncidentReportAsync(request.CompanyId, request.VacationRequestId, ct);
    }
}
