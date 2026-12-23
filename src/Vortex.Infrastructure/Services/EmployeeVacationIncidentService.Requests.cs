using System;
using System.Linq;
using System.Text;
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
    public async Task<PagedResult<VacationLeaveRequestDto>> GetRequestsPagedAsync(
        int companyId, int? employeeId, VacationLeaveStatus? status, DateTime? fromDate, DateTime? toDate,
        int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = _context.VacationLeaveRequests
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId);

        if (employeeId.HasValue && employeeId.Value > 0)
            query = query.Where(r => r.EmployeeId == employeeId.Value);

        if (status.HasValue)
            query = query.Where(r => r.Status == status.Value);

        if (fromDate.HasValue)
            query = query.Where(r => r.StartDate >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(r => r.StartDate <= toDate.Value);

        var totalItems = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(r => r.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(r => MapRequestToDto(r))
            .ToListAsync(ct);

        return new PagedResult<VacationLeaveRequestDto>(items, totalItems, pageNumber, pageSize);
    }

    public async Task<Result<VacationLeaveRequestDto>> GetRequestByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var req = await _context.VacationLeaveRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId, ct);

        if (req == null)
            return Result<VacationLeaveRequestDto>.Failure($"Solicitud de vacaciones ID {id} no encontrada.");

        return Result<VacationLeaveRequestDto>.Success(MapRequestToDto(req));
    }

    public async Task<Result<VacationLeaveRequestDto>> CreateVacationRequestAsync(
        CreateVacationLeaveRequestDto request, string currentUser, CancellationToken ct = default)
    {
        var validation = await _vacRequestValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<VacationLeaveRequestDto>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));

        var balance = await _context.VacationLeaveBalances
            .FirstOrDefaultAsync(b => b.CompanyId == request.CompanyId && b.EmployeeId == request.EmployeeId, ct);

        if (balance == null)
            return Result<VacationLeaveRequestDto>.Failure($"El colaborador {request.EmployeeFullName} no cuenta con registro de saldo vacacional.");

        var policy = _policyProvider.GetPolicy<IVacationIncidentPolicy>(request.CompanyId);
        var policyValidation = policy.ValidateVacationRequest(balance.SeniorityYears, request.RequestedDays, balance.RemainingDaysBalance);
        if (!policyValidation.IsValid)
            return Result<VacationLeaveRequestDto>.Failure(policyValidation.Reason);

        var count = await _context.VacationLeaveRequests.CountAsync(r => r.CompanyId == request.CompanyId, ct);
        var folio = $"VAC-{DateTime.UtcNow.Year}-{(count + 1):D5}";

        var signaturePayload = $"{folio}|{request.EmployeeId}|{request.StartDate:yyyyMMdd}|{request.EndDate:yyyyMMdd}|{request.RequestedDays}";
        var signatureHash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(signaturePayload);

        decimal bonusAmount = 0m;
        if (request.IncludeVacationBonusPayment)
        {
            bonusAmount = policy.CalculateVacationBonus(balance.DailySalary, request.RequestedDays);
        }

        var vacRequest = new VacationLeaveRequest
        {
            CompanyId = request.CompanyId,
            Folio = folio,
            EmployeeId = request.EmployeeId,
            EmployeeNumber = request.EmployeeNumber,
            EmployeeFullName = request.EmployeeFullName,
            EmployeePosition = request.EmployeePosition,
            RequestDate = DateTime.UtcNow,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            ReturnToWorkDate = request.ReturnToWorkDate,
            RequestedDays = request.RequestedDays,
            Status = VacationLeaveStatus.PendienteJefe,
            IncludeVacationBonusPayment = request.IncludeVacationBonusPayment,
            VacationBonusPaymentAmount = bonusAmount,
            DigitalSignatureHash = signatureHash,
            Notes = request.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = currentUser
        };

        balance.DaysPending += request.RequestedDays;
        balance.RemainingDaysBalance = Math.Max(0, balance.RemainingDaysBalance - request.RequestedDays);
        balance.UpdatedAtUtc = DateTime.UtcNow;
        balance.UpdatedBy = currentUser;

        await _context.VacationLeaveRequests.AddAsync(vacRequest, ct);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Solicitud de vacaciones {Folio} creada para colaborador {EmpId} con hash {Hash}.",
            folio, request.EmployeeId, signatureHash);

        return Result<VacationLeaveRequestDto>.Success(MapRequestToDto(vacRequest));
    }

    public async Task<Result<VacationLeaveRequestDto>> ApproveVacationRequestAsync(
        ApproveVacationLeaveRequestDto request, string currentUser, CancellationToken ct = default)
    {
        var validation = await _approveValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<VacationLeaveRequestDto>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));

        var vacReq = await _context.VacationLeaveRequests
            .FirstOrDefaultAsync(r => r.Id == request.RequestId && r.CompanyId == request.CompanyId, ct);

        if (vacReq == null)
            return Result<VacationLeaveRequestDto>.Failure($"Solicitud de vacaciones ID {request.RequestId} no encontrada.");

        var balance = await _context.VacationLeaveBalances
            .FirstOrDefaultAsync(b => b.CompanyId == request.CompanyId && b.EmployeeId == vacReq.EmployeeId, ct);

        var policy = _policyProvider.GetPolicy<IVacationIncidentPolicy>(request.CompanyId);
        bool dualApprovalRequired = policy.RequiresDualApproval();

        var role = request.ApproverRole.ToUpperInvariant();

        if (role == "JEFE")
        {
            vacReq.ImmediateSupervisorId = request.ApproverId;
            vacReq.ImmediateSupervisorName = request.ApproverName;
            vacReq.ApprovedBySupervisorDate = DateTime.UtcNow;

            if (dualApprovalRequired)
            {
                vacReq.Status = VacationLeaveStatus.AprobadoJefe;
            }
            else
            {
                vacReq.Status = VacationLeaveStatus.AprobadoRH;
                if (balance != null)
                {
                    balance.DaysPending = Math.Max(0, balance.DaysPending - vacReq.RequestedDays);
                    balance.DaysTaken += vacReq.RequestedDays;
                    balance.UpdatedAtUtc = DateTime.UtcNow;
                    balance.UpdatedBy = currentUser;
                }
            }
        }
        else if (role == "RH")
        {
            vacReq.HrApproverId = request.ApproverId;
            vacReq.HrApproverName = request.ApproverName;
            vacReq.ApprovedByHrDate = DateTime.UtcNow;
            vacReq.Status = VacationLeaveStatus.AprobadoRH;

            if (balance != null)
            {
                balance.DaysPending = Math.Max(0, balance.DaysPending - vacReq.RequestedDays);
                balance.DaysTaken += vacReq.RequestedDays;
                balance.UpdatedAtUtc = DateTime.UtcNow;
                balance.UpdatedBy = currentUser;
            }
        }
        else
        {
            return Result<VacationLeaveRequestDto>.Failure($"Rol autorizador '{request.ApproverRole}' no reconocido. Debe ser 'JEFE' o 'RH'.");
        }

        vacReq.UpdatedAtUtc = DateTime.UtcNow;
        vacReq.UpdatedBy = currentUser;

        await _context.SaveChangesAsync(ct);
        return Result<VacationLeaveRequestDto>.Success(MapRequestToDto(vacReq));
    }

    public async Task<Result<VacationLeaveRequestDto>> RejectVacationRequestAsync(
        RejectVacationLeaveRequestDto request, string currentUser, CancellationToken ct = default)
    {
        var validation = await _rejectValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<VacationLeaveRequestDto>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));

        var vacReq = await _context.VacationLeaveRequests
            .FirstOrDefaultAsync(r => r.Id == request.RequestId && r.CompanyId == request.CompanyId, ct);

        if (vacReq == null)
            return Result<VacationLeaveRequestDto>.Failure($"Solicitud de vacaciones ID {request.RequestId} no encontrada.");

        vacReq.Status = VacationLeaveStatus.Rechazado;
        vacReq.RejectionReason = request.RejectionReason;
        vacReq.UpdatedAtUtc = DateTime.UtcNow;
        vacReq.UpdatedBy = currentUser;

        var balance = await _context.VacationLeaveBalances
            .FirstOrDefaultAsync(b => b.CompanyId == request.CompanyId && b.EmployeeId == vacReq.EmployeeId, ct);

        if (balance != null)
        {
            balance.DaysPending = Math.Max(0, balance.DaysPending - vacReq.RequestedDays);
            balance.RemainingDaysBalance += vacReq.RequestedDays;
            balance.UpdatedAtUtc = DateTime.UtcNow;
            balance.UpdatedBy = currentUser;
        }

        await _context.SaveChangesAsync(ct);
        return Result<VacationLeaveRequestDto>.Success(MapRequestToDto(vacReq));
    }
}
