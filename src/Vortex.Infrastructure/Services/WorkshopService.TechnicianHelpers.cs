using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Workshop;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<IReadOnlyList<WorkshopTechnicianHelperDto>>> GetTechnicianHelpersAsync(
        int leadTechnicianId,
        int? companyId = null,
        CancellationToken ct = default)
    {
        if (leadTechnicianId <= 0)
            return Result<IReadOnlyList<WorkshopTechnicianHelperDto>>.Failure("El identificador del técnico principal debe ser mayor a cero.");

        int targetCompanyId = ResolveCompanyId(companyId);

        var query = _dbContext.WorkshopTechnicianHelperAssignments
            .AsNoTracking()
            .Where(a => a.LeadTechnicianId == leadTechnicianId && a.IsActive);

        if (targetCompanyId > 0)
            query = query.Where(a => a.CompanyId == targetCompanyId);

        var items = await query
            .OrderBy(a => a.HelperTechnicianName)
            .Select(a => new WorkshopTechnicianHelperDto(
                a.Id,
                a.CompanyId,
                a.LeadTechnicianId,
                a.LeadTechnicianName,
                a.HelperTechnicianId,
                a.HelperTechnicianName,
                a.BaseFacilityId,
                a.IsActive,
                a.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<WorkshopTechnicianHelperDto>>.Success(items);
    }

    public async Task<Result<WorkshopTechnicianHelperDto>> AssignTechnicianHelperAsync(
        AssignWorkshopHelperRequest request,
        int? companyId = null,
        string? user = null,
        CancellationToken ct = default)
    {
        if (request == null)
            return Result<WorkshopTechnicianHelperDto>.Failure("Datos de asignación no proporcionados.");

        if (request.LeadTechnicianId <= 0)
            return Result<WorkshopTechnicianHelperDto>.Failure("Debe especificar el técnico principal.");

        if (request.HelperTechnicianId <= 0)
            return Result<WorkshopTechnicianHelperDto>.Failure("Debe especificar el ayudante de taller.");

        if (request.LeadTechnicianId == request.HelperTechnicianId)
            return Result<WorkshopTechnicianHelperDto>.Failure("Un técnico no puede ser asignado como su propio ayudante.");

        int targetCompanyId = ResolveCompanyId(companyId);
        string currentUser = user ?? _tenantContext.CurrentUser ?? "SYSTEM";

        var alreadyAssigned = await _dbContext.WorkshopTechnicianHelperAssignments
            .AnyAsync(a => a.LeadTechnicianId == request.LeadTechnicianId &&
                           a.HelperTechnicianId == request.HelperTechnicianId &&
                           a.IsActive &&
                           (targetCompanyId == 0 || a.CompanyId == targetCompanyId), ct);

        if (alreadyAssigned)
            return Result<WorkshopTechnicianHelperDto>.Failure("El ayudante ya se encuentra asignado a este técnico principal.");

        var assignment = new WorkshopTechnicianHelperAssignment
        {
            CompanyId = targetCompanyId,
            LeadTechnicianId = request.LeadTechnicianId,
            LeadTechnicianName = request.LeadTechnicianName.Trim(),
            HelperTechnicianId = request.HelperTechnicianId,
            HelperTechnicianName = request.HelperTechnicianName.Trim(),
            BaseFacilityId = request.BaseFacilityId,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = currentUser
        };

        await _dbContext.WorkshopTechnicianHelperAssignments.AddAsync(assignment, ct);
        await _dbContext.SaveChangesAsync(ct);

        return Result<WorkshopTechnicianHelperDto>.Success(new WorkshopTechnicianHelperDto(
            assignment.Id,
            assignment.CompanyId,
            assignment.LeadTechnicianId,
            assignment.LeadTechnicianName,
            assignment.HelperTechnicianId,
            assignment.HelperTechnicianName,
            assignment.BaseFacilityId,
            assignment.IsActive,
            assignment.CreatedAtUtc));
    }

    public async Task<Result<bool>> RemoveTechnicianHelperAssignmentAsync(
        int id,
        int? companyId = null,
        string? user = null,
        CancellationToken ct = default)
    {
        if (id <= 0)
            return Result<bool>.Failure("Identificador de asignación inválido.");

        int targetCompanyId = ResolveCompanyId(companyId);
        string currentUser = user ?? _tenantContext.CurrentUser ?? "SYSTEM";

        var assignment = await _dbContext.WorkshopTechnicianHelperAssignments
            .FirstOrDefaultAsync(a => a.Id == id && (targetCompanyId == 0 || a.CompanyId == targetCompanyId), ct);

        if (assignment == null)
            return Result<bool>.Failure($"No se encontró la asignación de ayudante con identificador {id}.");

        assignment.IsActive = false;
        assignment.IsDeleted = true;
        assignment.DeletedAtUtc = DateTime.UtcNow;
        assignment.DeletedBy = currentUser;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
