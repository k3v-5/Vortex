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

public partial class SeveranceSettlementService
{
    public async Task<Result<IReadOnlyList<EmployeeSeparationRequestLegacyDto>>> ListSeparationRequestsLegacyAsync(
        int companyId,
        string? filter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<EmployeeSeparationRequestLegacyDto>>.Failure("Empresa requerida.");

        var query = _context.EmployeeSeparationRequestLegacyRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToUpperInvariant();
            query = query.Where(s =>
                s.RequesterEmployeeName.ToUpper().Contains(term) ||
                s.TargetEmployeeName.ToUpper().Contains(term) ||
                s.Observations.ToUpper().Contains(term) ||
                s.RequestStatus.ToUpper() == term);
        }

        var items = await query
            .OrderByDescending(s => s.Id)
            .Select(s => new EmployeeSeparationRequestLegacyDto(
                s.Id,
                s.CompanyId,
                s.EmployeeTerminationRequestId,
                s.RequesterEmployeeId,
                s.RequesterEmployeeName,
                s.TargetEmployeeId,
                s.TargetEmployeeName,
                s.Observations,
                s.RequestStatus,
                s.AuthorizedBy,
                s.AuthorizedAtUtc,
                s.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<EmployeeSeparationRequestLegacyDto>>.Success(items);
    }

    public async Task<Result<EmployeeSeparationRequestLegacyDto>> GetSeparationRequestLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<EmployeeSeparationRequestLegacyDto>.Failure("Empresa requerida.");

        var entity = await _context.EmployeeSeparationRequestLegacyRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id && !s.IsDeleted, ct);

        if (entity == null)
            return Result<EmployeeSeparationRequestLegacyDto>.Failure("Solicitud de baja no encontrada.", "NOT_FOUND");

        return Result<EmployeeSeparationRequestLegacyDto>.Success(MapSeparationLegacyDto(entity));
    }

    public async Task<Result<SaveEmployeeSeparationRequestLegacyResultDto>> SaveSeparationRequestLegacyAsync(
        SaveEmployeeSeparationRequestLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<SaveEmployeeSeparationRequestLegacyResultDto>.Failure("Empresa requerida.");

        if (request.RequesterEmployeeId <= 0 || request.TargetEmployeeId <= 0)
            return Result<SaveEmployeeSeparationRequestLegacyResultDto>.Failure(
                "Debe seleccionar el trabajador solicitante y el trabajador a dar de baja.");

        if (string.IsNullOrWhiteSpace(request.Observations))
            return Result<SaveEmployeeSeparationRequestLegacyResultDto>.Failure(
                "Las observaciones de la solicitud de baja son requeridas.");

        if (request.EmployeeTerminationRequestId is > 0)
        {
            var reqExists = await _context.EmployeeTerminationRequests
                .IgnoreQueryFilters()
                .AnyAsync(r => r.CompanyId == request.CompanyId && r.Id == request.EmployeeTerminationRequestId.Value && !r.IsDeleted, ct);
            if (!reqExists)
                return Result<SaveEmployeeSeparationRequestLegacyResultDto>.Failure(
                    "La solicitud maestra de terminación indicada no pertenece a la empresa.", "NOT_FOUND");
        }

        if (request.Id <= 0)
        {
            var duplicatePending = await _context.EmployeeSeparationRequestLegacyRecords
                .IgnoreQueryFilters()
                .AnyAsync(s =>
                    s.CompanyId == request.CompanyId &&
                    !s.IsDeleted &&
                    s.TargetEmployeeId == request.TargetEmployeeId &&
                    s.RequestStatus == "PENDIENTE", ct);

            if (duplicatePending)
                return Result<SaveEmployeeSeparationRequestLegacyResultDto>.Failure(
                    "Ya existe una solicitud de baja pendiente para el trabajador seleccionado.");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var requesterName = string.IsNullOrWhiteSpace(request.RequesterEmployeeName)
            ? $"EMP-{request.RequesterEmployeeId}"
            : request.RequesterEmployeeName.Trim();
        var targetName = string.IsNullOrWhiteSpace(request.TargetEmployeeName)
            ? $"EMP-{request.TargetEmployeeId}"
            : request.TargetEmployeeName.Trim();
        var observations = request.Observations.Trim();
        var now = DateTime.UtcNow;

        EmployeeSeparationRequestLegacyRecord entity;
        if (request.Id > 0)
        {
            var found = await _context.EmployeeSeparationRequestLegacyRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(s => s.CompanyId == request.CompanyId && s.Id == request.Id && !s.IsDeleted, ct);
            if (found == null)
                return Result<SaveEmployeeSeparationRequestLegacyResultDto>.Failure($"Solicitud de baja {request.Id} no encontrada.", "NOT_FOUND");
            entity = found;

            entity.EmployeeTerminationRequestId = request.EmployeeTerminationRequestId;
            entity.RequesterEmployeeId = request.RequesterEmployeeId;
            entity.RequesterEmployeeName = requesterName;
            entity.TargetEmployeeId = request.TargetEmployeeId;
            entity.TargetEmployeeName = targetName;
            entity.Observations = observations;
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = now;
        }
        else
        {
            entity = new EmployeeSeparationRequestLegacyRecord
            {
                CompanyId = request.CompanyId,
                EmployeeTerminationRequestId = request.EmployeeTerminationRequestId,
                RequesterEmployeeId = request.RequesterEmployeeId,
                RequesterEmployeeName = requesterName,
                TargetEmployeeId = request.TargetEmployeeId,
                TargetEmployeeName = targetName,
                Observations = observations,
                RequestStatus = "PENDIENTE",
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            await _context.EmployeeSeparationRequestLegacyRecords.AddAsync(entity, ct);
        }

        await _context.SaveChangesAsync(ct);

        return Result<SaveEmployeeSeparationRequestLegacyResultDto>.Success(
            new SaveEmployeeSeparationRequestLegacyResultDto(
                entity.Id,
                $"El registro <b>{entity.Id}</b> fue actualizado!.",
                MapSeparationLegacyDto(entity)));
    }

    public async Task<Result<string>> DeleteSeparationRequestLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _context.EmployeeSeparationRequestLegacyRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id && !s.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("Solicitud de baja no encontrada.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.RequestStatus = "CANCELADA";
        entity.IsDeleted = true;
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Solicitud de baja cancelada correctamente.");
    }

    private static EmployeeSeparationRequestLegacyDto MapSeparationLegacyDto(EmployeeSeparationRequestLegacyRecord s) => new(
        s.Id,
        s.CompanyId,
        s.EmployeeTerminationRequestId,
        s.RequesterEmployeeId,
        s.RequesterEmployeeName,
        s.TargetEmployeeId,
        s.TargetEmployeeName,
        s.Observations,
        s.RequestStatus,
        s.AuthorizedBy,
        s.AuthorizedAtUtc,
        s.CreatedAtUtc);
}
