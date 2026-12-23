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

public partial class WorkshopService
{
    public async Task<Result<IReadOnlyList<WorkshopBaseOptionDto>>> ListOperatingBasesForWorkshopLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<WorkshopBaseOptionDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var items = await _dbContext.OperatingBases
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted && b.Status != "ELIMINADO")
            .OrderBy(b => b.Name)
            .Select(b => new WorkshopBaseOptionDto(b.Id, b.Code, b.Name))
            .ToListAsync(ct);

        return Result<IReadOnlyList<WorkshopBaseOptionDto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<WorkshopFacilityLegacyDto>>> ListWorkshopFacilitiesLegacyAsync(
        int companyId,
        string? filter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<WorkshopFacilityLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = from w in _dbContext.WorkshopFacilityLegacyRecords.AsNoTracking()
                    join b in _dbContext.OperatingBases.AsNoTracking()
                        on w.OperatingBaseId equals b.Id into baseJoin
                    from b in baseJoin.DefaultIfEmpty()
                    where w.CompanyId == companyId && !w.IsDeleted && w.Status != "ELIMINADO"
                    select new WorkshopFacilityLegacyDto(
                        w.Id,
                        w.CompanyId,
                        w.OperatingBaseId,
                        b != null ? b.Name : string.Empty,
                        w.Name,
                        w.Description,
                        w.Status);

        var list = await query.OrderBy(x => x.Name).ToListAsync(ct);
        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim();
            list = list
                .Where(x => x.Name.Contains(term, StringComparison.OrdinalIgnoreCase)
                    || x.OperatingBaseName.Contains(term, StringComparison.OrdinalIgnoreCase)
                    || (x.Description != null && x.Description.Contains(term, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        return Result<IReadOnlyList<WorkshopFacilityLegacyDto>>.Success(list);
    }

    public async Task<Result<WorkshopFacilityLegacyDto>> GetWorkshopFacilityByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WorkshopFacilityLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var item = await (from w in _dbContext.WorkshopFacilityLegacyRecords.AsNoTracking()
                          join b in _dbContext.OperatingBases.AsNoTracking()
                              on w.OperatingBaseId equals b.Id into baseJoin
                          from b in baseJoin.DefaultIfEmpty()
                          where w.CompanyId == companyId && w.Id == id && !w.IsDeleted
                          select new WorkshopFacilityLegacyDto(
                              w.Id,
                              w.CompanyId,
                              w.OperatingBaseId,
                              b != null ? b.Name : string.Empty,
                              w.Name,
                              w.Description,
                              w.Status))
            .FirstOrDefaultAsync(ct);

        if (item == null)
            return Result<WorkshopFacilityLegacyDto>.Failure("Taller no encontrado.", "NOT_FOUND");

        return Result<WorkshopFacilityLegacyDto>.Success(item);
    }

    public async Task<Result<WorkshopFacilityLegacyDto>> SaveWorkshopFacilityLegacyAsync(
        int companyId,
        SaveWorkshopFacilityLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WorkshopFacilityLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (request.OperatingBaseId <= 0)
            return Result<WorkshopFacilityLegacyDto>.Failure("Base operativa requerida.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<WorkshopFacilityLegacyDto>.Failure("Nombre de taller requerido.", "VALIDATION_ERROR");

        var operatingBase = await _dbContext.OperatingBases
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == request.OperatingBaseId && b.CompanyId == companyId && !b.IsDeleted && b.Status != "ELIMINADO", ct);

        if (operatingBase == null)
            return Result<WorkshopFacilityLegacyDto>.Failure("La base operativa no existe para la empresa.", "NOT_FOUND");

        var name = request.Name.Trim();
        if (name.Length > 60)
            return Result<WorkshopFacilityLegacyDto>.Failure("El nombre de taller no puede exceder 60 caracteres.", "VALIDATION_ERROR");

        var description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        if (description != null && description.Length > 150)
            return Result<WorkshopFacilityLegacyDto>.Failure("La descripción no puede exceder 150 caracteres.", "VALIDATION_ERROR");

        var duplicate = await _dbContext.WorkshopFacilityLegacyRecords
            .AsNoTracking()
            .AnyAsync(w => w.CompanyId == companyId
                && w.OperatingBaseId == request.OperatingBaseId
                && !w.IsDeleted
                && w.Status != "ELIMINADO"
                && (!request.Id.HasValue || w.Id != request.Id.Value)
                && w.Name.ToUpper() == name.ToUpperInvariant(), ct);

        if (duplicate)
            return Result<WorkshopFacilityLegacyDto>.Failure("Ya existe un taller activo con ese nombre en la base seleccionada.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        WorkshopFacilityLegacyRecord entity;

        if (request.Id is > 0)
        {
            var existing = await _dbContext.WorkshopFacilityLegacyRecords
                .FirstOrDefaultAsync(w => w.Id == request.Id.Value && w.CompanyId == companyId && !w.IsDeleted, ct);

            if (existing == null)
                return Result<WorkshopFacilityLegacyDto>.Failure("Taller no encontrado.", "NOT_FOUND");

            existing.OperatingBaseId = request.OperatingBaseId;
            existing.Name = name;
            existing.Description = description;
            existing.Status = "ACTIVO";
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            entity = new WorkshopFacilityLegacyRecord
            {
                CompanyId = companyId,
                OperatingBaseId = request.OperatingBaseId,
                Name = name,
                Description = description,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _dbContext.WorkshopFacilityLegacyRecords.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<WorkshopFacilityLegacyDto>.Success(new WorkshopFacilityLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.OperatingBaseId,
            operatingBase.Name,
            entity.Name,
            entity.Description,
            entity.Status));
    }

    public async Task<Result<string>> DeleteWorkshopFacilityLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var existing = await _dbContext.WorkshopFacilityLegacyRecords
            .FirstOrDefaultAsync(w => w.Id == id && w.CompanyId == companyId && !w.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure("Taller no encontrado.", "NOT_FOUND");

        existing.IsDeleted = true;
        existing.Status = "ELIMINADO";
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Taller eliminado correctamente.");
    }
}
