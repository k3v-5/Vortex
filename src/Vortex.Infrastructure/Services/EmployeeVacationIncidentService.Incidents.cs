using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeVacationIncidentService
{
    public async Task<Result<IReadOnlyList<WorkIncidentTypeDto>>> GetIncidentTypesAsync(int companyId, CancellationToken ct = default)
    {
        var types = await _context.WorkIncidentTypes
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && t.IsActive)
            .OrderBy(t => t.Name)
            .Select(t => new WorkIncidentTypeDto(
                t.Id,
                t.CompanyId,
                t.Code,
                t.Name,
                t.Description,
                t.Category,
                t.Category.ToString(),
                t.AffectsPayrollAttendance,
                t.RequiresJustificationFile,
                t.IsActive
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<WorkIncidentTypeDto>>.Success(types);
    }

    public async Task<Result<WorkIncidentTypeDto>> CreateIncidentTypeAsync(
        CreateWorkIncidentTypeRequest request, string currentUser, CancellationToken ct = default)
    {
        var validation = await _incidentTypeValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<WorkIncidentTypeDto>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));

        var exists = await _context.WorkIncidentTypes
            .AnyAsync(t => t.CompanyId == request.CompanyId && t.Code == request.Code, ct);

        if (exists)
            return Result<WorkIncidentTypeDto>.Failure($"Ya existe un tipo de incidencia con el código '{request.Code}'.");

        var incidentType = new WorkIncidentType
        {
            CompanyId = request.CompanyId,
            Code = request.Code.ToUpperInvariant(),
            Name = request.Name,
            Description = request.Description,
            Category = request.Category,
            AffectsPayrollAttendance = request.AffectsPayrollAttendance,
            RequiresJustificationFile = request.RequiresJustificationFile,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = currentUser
        };

        await _context.WorkIncidentTypes.AddAsync(incidentType, ct);
        await _context.SaveChangesAsync(ct);

        var dto = new WorkIncidentTypeDto(
            incidentType.Id,
            incidentType.CompanyId,
            incidentType.Code,
            incidentType.Name,
            incidentType.Description,
            incidentType.Category,
            incidentType.Category.ToString(),
            incidentType.AffectsPayrollAttendance,
            incidentType.RequiresJustificationFile,
            incidentType.IsActive
        );

        return Result<WorkIncidentTypeDto>.Success(dto);
    }

    public async Task<PagedResult<EmployeeWorkIncidentDto>> GetIncidentsPagedAsync(
        int companyId, int? employeeId, int? incidentTypeId, DateTime? fromDate, DateTime? toDate,
        int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = _context.EmployeeWorkIncidents
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId);

        if (employeeId.HasValue && employeeId.Value > 0)
            query = query.Where(i => i.EmployeeId == employeeId.Value);

        if (incidentTypeId.HasValue && incidentTypeId.Value > 0)
            query = query.Where(i => i.IncidentTypeId == incidentTypeId.Value);

        if (fromDate.HasValue)
            query = query.Where(i => i.IncidentDate >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(i => i.IncidentDate <= toDate.Value);

        var totalItems = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(i => i.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(i => new EmployeeWorkIncidentDto(
                i.Id,
                i.CompanyId,
                i.Folio,
                i.EmployeeId,
                i.EmployeeNumber,
                i.EmployeeFullName,
                i.EmployeePosition,
                i.IncidentTypeId,
                i.IncidentTypeCode,
                i.IncidentTypeName,
                i.IncidentDate,
                i.IncidentEndDate,
                i.DaysCount,
                i.SupervisorNotes,
                i.JustificationEvidenceUrl,
                i.Status,
                i.Status.ToString(),
                i.AuthorizedBy,
                i.AuthorizedAtUtc
            ))
            .ToListAsync(ct);

        return new PagedResult<EmployeeWorkIncidentDto>(items, totalItems, pageNumber, pageSize);
    }

    public async Task<Result<EmployeeWorkIncidentDto>> CreateIncidentAsync(
        CreateEmployeeWorkIncidentRequest request, string currentUser, CancellationToken ct = default)
    {
        var validation = await _incidentValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<EmployeeWorkIncidentDto>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));

        var incType = await _context.WorkIncidentTypes
            .FirstOrDefaultAsync(t => t.Id == request.IncidentTypeId && t.CompanyId == request.CompanyId, ct);

        if (incType == null)
            return Result<EmployeeWorkIncidentDto>.Failure($"Tipo de incidencia ID {request.IncidentTypeId} no encontrado.");

        var count = await _context.EmployeeWorkIncidents.CountAsync(i => i.CompanyId == request.CompanyId, ct);
        var folio = $"INC-{DateTime.UtcNow.Year}-{(count + 1):D5}";

        var incident = new EmployeeWorkIncident
        {
            CompanyId = request.CompanyId,
            Folio = folio,
            EmployeeId = request.EmployeeId,
            EmployeeNumber = request.EmployeeNumber,
            EmployeeFullName = request.EmployeeFullName,
            EmployeePosition = request.EmployeePosition,
            IncidentTypeId = request.IncidentTypeId,
            IncidentTypeCode = incType.Code,
            IncidentTypeName = incType.Name,
            IncidentDate = request.IncidentDate,
            IncidentEndDate = request.IncidentEndDate,
            DaysCount = request.DaysCount,
            SupervisorNotes = request.SupervisorNotes,
            JustificationEvidenceUrl = request.JustificationEvidenceUrl,
            Status = IncidentStatus.Registrada,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = currentUser
        };

        await _context.EmployeeWorkIncidents.AddAsync(incident, ct);
        await _context.SaveChangesAsync(ct);

        var dto = new EmployeeWorkIncidentDto(
            incident.Id,
            incident.CompanyId,
            incident.Folio,
            incident.EmployeeId,
            incident.EmployeeNumber,
            incident.EmployeeFullName,
            incident.EmployeePosition,
            incident.IncidentTypeId,
            incident.IncidentTypeCode,
            incident.IncidentTypeName,
            incident.IncidentDate,
            incident.IncidentEndDate,
            incident.DaysCount,
            incident.SupervisorNotes,
            incident.JustificationEvidenceUrl,
            incident.Status,
            incident.Status.ToString(),
            incident.AuthorizedBy,
            incident.AuthorizedAtUtc
        );

        return Result<EmployeeWorkIncidentDto>.Success(dto);
    }

    public async Task<Result<EmployeeWorkIncidentDto>> ApproveIncidentAsync(
        ApproveEmployeeWorkIncidentRequest request, string currentUser, CancellationToken ct = default)
    {
        var incident = await _context.EmployeeWorkIncidents
            .FirstOrDefaultAsync(i => i.Id == request.IncidentId && i.CompanyId == request.CompanyId, ct);

        if (incident == null)
            return Result<EmployeeWorkIncidentDto>.Failure($"Incidencia ID {request.IncidentId} no encontrada.");

        incident.Status = IncidentStatus.Aprobada;
        incident.AuthorizedBy = request.AuthorizedBy;
        incident.AuthorizedAtUtc = DateTime.UtcNow;
        incident.UpdatedAtUtc = DateTime.UtcNow;
        incident.UpdatedBy = currentUser;

        await _context.SaveChangesAsync(ct);

        var dto = new EmployeeWorkIncidentDto(
            incident.Id,
            incident.CompanyId,
            incident.Folio,
            incident.EmployeeId,
            incident.EmployeeNumber,
            incident.EmployeeFullName,
            incident.EmployeePosition,
            incident.IncidentTypeId,
            incident.IncidentTypeCode,
            incident.IncidentTypeName,
            incident.IncidentDate,
            incident.IncidentEndDate,
            incident.DaysCount,
            incident.SupervisorNotes,
            incident.JustificationEvidenceUrl,
            incident.Status,
            incident.Status.ToString(),
            incident.AuthorizedBy,
            incident.AuthorizedAtUtc
        );

        return Result<EmployeeWorkIncidentDto>.Success(dto);
    }
}
