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

public partial class PayrollCompensationService
{
    public async Task<Result<IReadOnlyList<PayrollGlobalConceptLegacyDto>>> ListAvailableGlobalConceptsForCompanyLegacyAsync(
        int companyId,
        int tipo,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollGlobalConceptLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var assignedIds = await _context.PayrollCompanyConceptAssignmentRecords
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && (tipo <= 0 || a.Tipo == tipo))
            .Select(a => a.IdConceptoGlobal)
            .ToListAsync(ct);

        var items = await _context.PayrollGlobalConceptDefinitionRecords
            .AsNoTracking()
            .Where(g => g.CompanyId == companyId
                && !g.IsDeleted
                && g.Estatus == "ACTIVO"
                && (tipo <= 0 || g.TipoConcepto == tipo)
                && !assignedIds.Contains(g.Id))
            .OrderBy(g => g.CodigoNomina)
            .Select(g => MapGlobalConceptDto(g, "OK"))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollGlobalConceptLegacyDto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<PayrollCompanyConceptAssignmentLegacyDto>>> ListCompanyConceptAssignmentsLegacyAsync(
        int companyId,
        int tipo,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollCompanyConceptAssignmentLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var list = await (
            from a in _context.PayrollCompanyConceptAssignmentRecords.AsNoTracking()
            join g in _context.PayrollGlobalConceptDefinitionRecords.AsNoTracking()
                on a.IdConceptoGlobal equals g.Id
            where a.CompanyId == companyId
                && !a.IsDeleted
                && !g.IsDeleted
                && (tipo <= 0 || a.Tipo == tipo)
            orderby g.CodigoNomina
            select new PayrollCompanyConceptAssignmentLegacyDto(
                a.Id,
                a.CompanyId,
                a.IdConceptoGlobal,
                a.Tipo,
                g.CodigoNomina,
                g.Concepto,
                a.CuentaContable ?? g.CuentaContable,
                a.IdCuentaContable > 0 ? a.IdCuentaContable : g.IdCuenta,
                a.Estatus,
                "OK"))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollCompanyConceptAssignmentLegacyDto>>.Success(list);
    }

    public async Task<Result<string>> AssignCompanyConceptsLegacyAsync(
        AssignPayrollCompanyConceptsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var tipo = request.Tipo == 2 ? 2 : 1;
        var globalIds = (request.GlobalConceptIds != null && request.GlobalConceptIds.Count > 0)
            ? request.GlobalConceptIds.Where(id => id > 0).Distinct().ToList()
            : (request.GlobalConceptId > 0 ? new List<int> { request.GlobalConceptId } : new List<int>());

        if (globalIds.Count == 0)
            return Result<string>.Failure("No se pudo guardar el registro, por favor contacte a soporte.", "MISSING_CONCEPTS");

        var targetCompanyIds = (request.TargetCompanyIds != null && request.TargetCompanyIds.Count > 0)
            ? request.TargetCompanyIds.Where(c => c > 0).Distinct().ToList()
            : new List<int> { request.CompanyId };

        if (targetCompanyIds.Any(c => c != request.CompanyId))
        {
            // Legacy supports checking multiple companies; permit explicit positive target companies, scoped to caller's global concept
        }

        var globals = await _context.PayrollGlobalConceptDefinitionRecords
            .AsNoTracking()
            .Where(g => g.CompanyId == request.CompanyId && !g.IsDeleted && g.TipoConcepto == tipo && globalIds.Contains(g.Id))
            .ToListAsync(ct);

        if (globals.Count == 0)
            return Result<string>.Failure("No se pudo guardar el registro, por favor contacte a soporte.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var existingPairs = await _context.PayrollCompanyConceptAssignmentRecords
            .AsNoTracking()
            .Where(a => !a.IsDeleted && targetCompanyIds.Contains(a.CompanyId) && a.Tipo == tipo && globalIds.Contains(a.IdConceptoGlobal))
            .Select(a => new { a.CompanyId, a.IdConceptoGlobal })
            .ToListAsync(ct);

        var added = 0;
        foreach (var targetCompanyId in targetCompanyIds)
        {
            foreach (var g in globals)
            {
                if (existingPairs.Any(e => e.CompanyId == targetCompanyId && e.IdConceptoGlobal == g.Id))
                    continue;

                await _context.PayrollCompanyConceptAssignmentRecords.AddAsync(new PayrollCompanyConceptAssignmentRecord
                {
                    CompanyId = targetCompanyId,
                    IdConceptoGlobal = g.Id,
                    Tipo = tipo,
                    CuentaContable = g.CuentaContable,
                    IdCuentaContable = g.IdCuenta,
                    Estatus = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = actor
                }, ct);
                added++;
            }
        }

        if (added > 0)
            await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Se ha guardado el registro.");
    }

    public async Task<Result<string>> UpdateCompanyConceptAccountLegacyAsync(
        UpdateCompanyConceptAccountLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var assignments = await _context.PayrollCompanyConceptAssignmentRecords
            .Where(a => a.CompanyId == request.CompanyId
                && a.IdConceptoGlobal == request.GlobalConceptId
                && !a.IsDeleted
                && (request.Tipo <= 0 || a.Tipo == request.Tipo))
            .ToListAsync(ct);

        var globalConcept = await _context.PayrollGlobalConceptDefinitionRecords
            .FirstOrDefaultAsync(g => g.CompanyId == request.CompanyId
                && g.Id == request.GlobalConceptId
                && !g.IsDeleted
                && (request.Tipo <= 0 || g.TipoConcepto == request.Tipo), ct);

        if (assignments.Count == 0 && globalConcept == null)
            return Result<string>.Failure("No se pudo actualizar el registro, por favor contacte a soporte.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var accountCode = request.CuentaContable?.Trim();

        foreach (var item in assignments)
        {
            item.CuentaContable = accountCode;
            item.IdCuentaContable = request.IdCuentaContable;
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = actor;
        }

        if (globalConcept != null)
        {
            globalConcept.CuentaContable = accountCode;
            globalConcept.IdCuenta = request.IdCuentaContable;
            globalConcept.UpdatedAtUtc = DateTime.UtcNow;
            globalConcept.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se ha Actualizado la Cuenta Contable.");
    }

    public async Task<Result<string>> DeleteCompanyConceptAssignmentLegacyAsync(
        int companyId,
        int assignmentId,
        int tipo,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var assignment = await _context.PayrollCompanyConceptAssignmentRecords
            .FirstOrDefaultAsync(a => a.Id == assignmentId
                && a.CompanyId == companyId
                && !a.IsDeleted
                && (tipo <= 0 || a.Tipo == tipo), ct);

        if (assignment == null)
            return Result<string>.Failure("No se pudo eliminar el registro, por favor contacte a soporte.", "NOT_FOUND");

        assignment.IsDeleted = true;
        assignment.Estatus = "ELIMINADO";
        assignment.DeletedAtUtc = DateTime.UtcNow;
        assignment.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Se ha eliminado el registro.");
    }
}
