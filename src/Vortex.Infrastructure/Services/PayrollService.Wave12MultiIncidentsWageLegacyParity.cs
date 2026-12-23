using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<string>> ManagePayrollMultipleIncidentsWave12Async(
        int companyId, ManagePayrollMultiIncidentsWave12Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.IsDelete && request.IncidentId.HasValue)
        {
            var existing = await _dbContext.Set<EmployeeIncident>()
                .FirstOrDefaultAsync(i => i.Id == request.IncidentId.Value && !i.IsDeleted, ct);
            if (existing == null)
                return Result<string>.Failure("Incidencia no encontrada.", "INCIDENT_NOT_FOUND");

            existing.IsDeleted = true;
            existing.DeletedAtUtc = DateTime.UtcNow;
            existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success("Se eliminó correctamente la incidencia");
        }

        var emp = await _dbContext.Employees
            .FirstOrDefaultAsync(e => e.Id == request.EmployeeId && e.CompanyId == companyId && !e.IsDeleted, ct);
        if (emp == null)
            return Result<string>.Failure("Trabajador no encontrado.", "EMPLOYEE_NOT_FOUND");

        var days = Math.Max(1, (int)(request.EndDateUtc.Date - request.StartDateUtc.Date).TotalDays + 1);
        var inc = new EmployeeIncident(
            0, emp.Id, request.IncidentType.Trim().ToUpperInvariant(),
            request.StartDateUtc.Date, request.EndDateUtc.Date, days,
            request.Comments.Trim(), request.DeductionOrBonusAmount,
            true, string.IsNullOrWhiteSpace(user) ? "system" : user);

        emp.AddIncident(inc);
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Se guardó correctamente la incidencia");
    }

    public async Task<Result<string>> UpdateOperatorTripWageWave12Async(
        int companyId, UpdateOperatorTripWageWave12Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _dbContext.AssignmentOrders
            .Include(o => o.Tracking)
            .FirstOrDefaultAsync(o => o.Id == request.AssignmentOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (order == null)
            return Result<string>.Failure("Orden de asignacion no encontrada.", "ORDER_NOT_FOUND");

        var ev = $"SUELDO_OP:{request.NewOperatorWageAmount:F2}";
        order.SetTracking(order.Tracking?.CartaPorteFolio ?? "", order.Tracking?.CartaPorteStatus ?? "PENDIENTE", ev);
        order.UpdatedAtUtc = DateTime.UtcNow;
        order.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Sueldo operador ({request.NewOperatorWageAmount:F2}) actualizado en {order.Folio}.");
    }
}
