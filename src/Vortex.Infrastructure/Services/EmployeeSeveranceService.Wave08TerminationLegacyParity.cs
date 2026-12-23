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

public partial class EmployeeSeveranceService
{
    public async Task<Result<TerminateWorkerWave08Response>> TerminateWorkerWave08Async(
        int companyId, TerminateWorkerWave08Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.HasActiveSubordinatesOverride)
        {
            return Result<TerminateWorkerWave08Response>.Failure("El empleado tiene personal a su cargo, reasigne Jefe inmediato para continuar", "SUBORDINATES_ACTIVE");
        }

        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == request.EmployeeId && e.CompanyId == companyId && !e.IsDeleted, ct);
        if (employee == null)
            return Result<TerminateWorkerWave08Response>.Failure("Trabajador no encontrado.", "EMPLOYEE_NOT_FOUND");

        var cause = await _context.EmployeeTerminationCauses
            .FirstOrDefaultAsync(c => c.Id == request.TerminationCauseId && c.CompanyId == companyId && !c.IsDeleted, ct);
        if (cause == null)
            return Result<TerminateWorkerWave08Response>.Failure("Causa de baja no encontrada.", "CAUSE_NOT_FOUND");

        var now = DateTime.UtcNow;
        var folio = $"BAJ-{employee.EmployeeNumber}-{now:yyyyMMddHHmm}";
        var req = new EmployeeTerminationRequest
        {
            CompanyId = companyId,
            Folio = folio,
            EmployeeId = employee.Id,
            EmployeeCode = employee.EmployeeNumber,
            EmployeeFullName = employee.FullName,
            PositionTitle = employee.JobTitle,
            HireDate = employee.CreatedAtUtc,
            TerminationDate = request.TerminationDate,
            TerminationCauseId = cause.Id,
            TerminationCauseName = cause.Description,
            AssetsChecklistNotes = request.Notes,
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _context.EmployeeTerminationRequests.Add(req);
        employee.SetStatus("BAJA", user);

        var enrollments = await _context.CourseEnrollments
            .Where(ce => ce.EmployeeId == employee.Id && ce.CompanyId == companyId
                && ce.Status != EnrollmentStatus.BajaODesercion && ce.Status != EnrollmentStatus.Completado)
            .ToListAsync(ct);

        foreach (var ce in enrollments)
        {
            ce.Status = EnrollmentStatus.BajaODesercion;
            ce.UpdatedAtUtc = now;
            ce.UpdatedBy = user;
        }

        await _context.SaveChangesAsync(ct);

        var msg = enrollments.Count > 0
            ? "Se cancelo el registro de capacitación del empleado dado de baja"
            : "Baja de trabajador registrada correctamente.";

        return Result<TerminateWorkerWave08Response>.Success(new TerminateWorkerWave08Response(
            req.Id, req.Folio, employee.Id, enrollments.Count, employee.Status, msg));
    }

    public async Task<Result<IReadOnlyList<TerminationCauseLookupDto>>> GetTerminationCausesWave08Async(
        int companyId, CancellationToken ct = default)
    {
        var list = await _context.EmployeeTerminationCauses
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.IsActive)
            .OrderBy(c => c.Description)
            .Select(c => new TerminationCauseLookupDto(
                c.Id, c.Code, c.Description, c.LegalBasisLft, c.RequiresSeveranceIndemnity))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TerminationCauseLookupDto>>.Success(list);
    }

    public async Task<Result<IReadOnlyList<EmployeePayrollCategoryDto>>> GetPayrollEmployeeCategoriesWave08Async(
        int companyId, string? query = null, CancellationToken ct = default)
    {
        var q = _context.Employees
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted);

        if (!string.IsNullOrWhiteSpace(query))
            q = q.Where(e => e.JobTitle.Contains(query));

        var titles = await q
            .Select(e => e.JobTitle)
            .ToListAsync(ct);

        var grouped = titles
            .GroupBy(t => string.IsNullOrWhiteSpace(t) ? "OPERADOR" : t)
            .Select(g => new EmployeePayrollCategoryDto(g.Key, g.Count()))
            .OrderBy(x => x.CategoryName)
            .ToList();

        return Result<IReadOnlyList<EmployeePayrollCategoryDto>>.Success(grouped);
    }
}
