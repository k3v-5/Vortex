using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeVacationIncidentService
{
    public async Task<Result<IReadOnlyList<LeaveAuthorizationRowWave04Dto>>> GetTimeOffAndVacationsAuthBrowserWave04Async(
        int companyId, string? mode = null, string? status = null, string? search = null, CancellationToken ct = default)
    {
        var query = _context.VacationLeaveRequests.AsNoTracking()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<VacationLeaveStatus>(status.Trim(), true, out var st))
            query = query.Where(v => v.Status == st);
        if (!string.IsNullOrWhiteSpace(mode) && string.Equals(mode.Trim(), "TIMEOFF", StringComparison.OrdinalIgnoreCase))
            query = query.Where(v => v.RequestedDays <= 3 || (v.Notes != null && v.Notes.ToUpper().Contains("TIMEOFF")));
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(v => v.EmployeeFullName.ToLower().Contains(term) || v.Folio.ToLower().Contains(term) || v.EmployeeNumber.ToLower().Contains(term));
        }

        var rows = await query.OrderByDescending(v => v.Id).Take(300)
            .Select(v => new LeaveAuthorizationRowWave04Dto(
                v.Id, v.Folio, v.EmployeeId, v.EmployeeNumber, v.EmployeeFullName,
                v.StartDate, v.EndDate, v.RequestedDays, v.Status.ToString(),
                v.ImmediateSupervisorName, v.ApprovedBySupervisorDate,
                v.HrApproverName, v.ApprovedByHrDate))
            .ToListAsync(ct);

        return Result<IReadOnlyList<LeaveAuthorizationRowWave04Dto>>.Success(rows);
    }

    public async Task<Result<LeaveAuthorizationResultWave04Dto>> ProcessLeaveAuthorizationWave04Async(
        int companyId, LeaveAuthorizationActionWave04Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.RequestIds is null || request.RequestIds.Count == 0)
            return Result<LeaveAuthorizationResultWave04Dto>.Failure("No se pudo autorizar la incidencia, por favor contacte a soporte");

        var level = (request.AuthorityLevel ?? string.Empty).Trim().ToUpperInvariant();
        var action = (request.Action ?? string.Empty).Trim().ToUpperInvariant();
        var items = await _context.VacationLeaveRequests
            .Where(v => v.CompanyId == companyId && !v.IsDeleted && request.RequestIds.Contains(v.Id))
            .ToListAsync(ct);
        if (items.Count == 0)
            return Result<LeaveAuthorizationResultWave04Dto>.Failure("No se pudo autorizar la incidencia, por favor contacte a soporte");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;
        int processed = 0;

        foreach (var item in items)
        {
            if (action == "AUTHORIZE" && level == "JEFE")
            {
                if (item.Status != VacationLeaveStatus.PendienteJefe) continue;
                item.Status = VacationLeaveStatus.AprobadoJefe;
                item.ApprovedBySupervisorDate = now;
                item.ImmediateSupervisorName = actor;
                processed++;
            }
            else if (action == "AUTHORIZE" && level == "RH")
            {
                if (item.Status != VacationLeaveStatus.AprobadoJefe)
                    return Result<LeaveAuthorizationResultWave04Dto>.Failure("No se pudo autorizar la incidencia, por favor contacte a soporte");
                item.Status = VacationLeaveStatus.AprobadoRH;
                item.ApprovedByHrDate = now;
                item.HrApproverName = actor;
                processed++;
            }
            else if (action == "DEAUTHORIZE" && level == "RH")
            {
                if (item.Status != VacationLeaveStatus.AprobadoRH) continue;
                item.Status = VacationLeaveStatus.AprobadoJefe;
                item.ApprovedByHrDate = null;
                item.HrApproverName = null;
                processed++;
            }
            else if (action == "DEAUTHORIZE" && level == "JEFE")
            {
                if (item.Status != VacationLeaveStatus.AprobadoJefe) continue;
                item.Status = VacationLeaveStatus.PendienteJefe;
                item.ApprovedBySupervisorDate = null;
                item.ImmediateSupervisorName = null;
                processed++;
            }
            item.UpdatedAtUtc = now;
            item.UpdatedBy = actor;
        }

        if (processed == 0)
            return Result<LeaveAuthorizationResultWave04Dto>.Failure("Ocurrio un error al desautorizar la incidencia, por favor contacte a soporte.");

        await _context.SaveChangesAsync(ct);
        return Result<LeaveAuthorizationResultWave04Dto>.Success(new LeaveAuthorizationResultWave04Dto(
            processed, level, action, $"Proceso {action} ({level}) aplicado a {processed} solicitudes."));
    }
}
