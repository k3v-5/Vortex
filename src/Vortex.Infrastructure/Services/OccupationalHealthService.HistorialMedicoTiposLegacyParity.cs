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

public partial class OccupationalHealthService
{
    private const string LegacyMedicalUpdateError =
        "El registro no fue actualizado! intente mas tarde o llame a soporte por favor.";

    public async Task<Result<IReadOnlyList<EmployeeMedicalHistoryTypeDto>>> GetMedicalHistoryTypesLegacyAsync(
        int companyId,
        string? filter,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var query = _dbContext.EmployeeMedicalHistoryTypes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(t => t.CompanyId == cid && !t.IsDeleted && t.Status == "ACTIVO");

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLowerInvariant();
            query = query.Where(t => t.Name.ToLower().Contains(term) || t.Description.ToLower().Contains(term));
        }

        var items = await query
            .OrderBy(t => t.Name)
            .Select(t => new EmployeeMedicalHistoryTypeDto(
                t.Id,
                t.CompanyId,
                t.Name,
                t.Description,
                t.Status,
                string.Empty,
                t.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<EmployeeMedicalHistoryTypeDto>>.Success(items);
    }

    public async Task<Result<EmployeeMedicalHistoryTypeDto>> GetMedicalHistoryTypeLegacyByIdAsync(
        int id,
        int companyId,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var entity = await _dbContext.EmployeeMedicalHistoryTypes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == cid && !t.IsDeleted, ct);

        if (entity is null)
            return Result<EmployeeMedicalHistoryTypeDto>.Failure("Tipo de historial médico no encontrado.");

        return Result<EmployeeMedicalHistoryTypeDto>.Success(
            new EmployeeMedicalHistoryTypeDto(entity.Id, entity.CompanyId, entity.Name, entity.Description, entity.Status, string.Empty, entity.CreatedAtUtc));
    }

    public async Task<Result<EmployeeMedicalHistoryTypeDto>> SaveMedicalHistoryTypeLegacyAsync(
        SaveEmployeeMedicalHistoryTypeRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<EmployeeMedicalHistoryTypeDto>.Failure("Tipo es requerido");

        var cid = request.CompanyId > 0 ? request.CompanyId : 1;
        var normalizedName = request.Name.Trim().ToUpperInvariant();
        var normalizedDesc = (request.Description ?? string.Empty).Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        var duplicate = await _dbContext.EmployeeMedicalHistoryTypes
            .IgnoreQueryFilters()
            .AnyAsync(
                t => t.CompanyId == cid
                    && !t.IsDeleted
                    && t.Name.ToUpper() == normalizedName
                    && (!request.Id.HasValue || request.Id.Value <= 0 || t.Id != request.Id.Value),
                ct);

        if (duplicate)
            return Result<EmployeeMedicalHistoryTypeDto>.Failure("El tipo de historial médico ya existe.");

        EmployeeMedicalHistoryTypeCatalogItem? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.EmployeeMedicalHistoryTypes
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => t.Id == request.Id.Value && t.CompanyId == cid && !t.IsDeleted, ct);

            if (entity is null)
                return Result<EmployeeMedicalHistoryTypeDto>.Failure(LegacyMedicalUpdateError);
        }

        if (entity is null)
        {
            entity = new EmployeeMedicalHistoryTypeCatalogItem
            {
                CompanyId = cid,
                Name = normalizedName,
                Description = normalizedDesc,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.EmployeeMedicalHistoryTypes.Add(entity);
        }
        else
        {
            entity.Name = normalizedName;
            entity.Description = normalizedDesc;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<EmployeeMedicalHistoryTypeDto>.Success(
            new EmployeeMedicalHistoryTypeDto(
                entity.Id,
                entity.CompanyId,
                entity.Name,
                entity.Description,
                entity.Status,
                $"El registro <b> {entity.Id} </b> fue actualizado!.",
                entity.CreatedAtUtc));
    }

    public async Task<Result<string>> DeleteMedicalHistoryTypeLegacyAsync(
        int id,
        int companyId,
        string? user,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var entity = await _dbContext.EmployeeMedicalHistoryTypes
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == cid && !t.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure(LegacyMedicalUpdateError);

        var hasActiveSubTypes = await _dbContext.EmployeeMedicalHistorySubTypes
            .IgnoreQueryFilters()
            .AnyAsync(s => s.CompanyId == cid && s.MedicalHistoryTypeId == id && !s.IsDeleted, ct);

        if (hasActiveSubTypes)
            return Result<string>.Failure("No se puede eliminar un tipo con subtipos activos.");

        entity.IsDeleted = true;
        entity.Status = "ELIMINADO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"El registro <b>{id}</b> fue Eliminado!.");
    }

    public async Task<Result<IReadOnlyList<EmployeeMedicalHistorySubTypeDto>>> GetMedicalHistorySubTypesLegacyAsync(
        int companyId,
        int? typeId,
        string? filter,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var query = _dbContext.EmployeeMedicalHistorySubTypes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(s => s.MedicalHistoryType)
            .Where(s => s.CompanyId == cid && !s.IsDeleted);

        if (typeId.HasValue && typeId.Value > 0)
            query = query.Where(s => s.MedicalHistoryTypeId == typeId.Value);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLowerInvariant();
            query = query.Where(s => s.Name.ToLower().Contains(term));
        }

        var list = await query
            .OrderBy(s => s.Name)
            .Select(s => new EmployeeMedicalHistorySubTypeDto(
                s.Id,
                s.CompanyId,
                s.MedicalHistoryTypeId,
                s.MedicalHistoryType != null ? s.MedicalHistoryType.Name : string.Empty,
                s.Name,
                s.IsRevision,
                s.Status,
                string.Empty,
                s.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<EmployeeMedicalHistorySubTypeDto>>.Success(list);
    }

    public async Task<Result<EmployeeMedicalHistorySubTypeDto>> GetMedicalHistorySubTypeLegacyByIdAsync(
        int id,
        int companyId,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var entity = await _dbContext.EmployeeMedicalHistorySubTypes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(s => s.MedicalHistoryType)
            .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == cid && !s.IsDeleted, ct);

        if (entity is null)
            return Result<EmployeeMedicalHistorySubTypeDto>.Failure("Subtipo de historial médico no encontrado.");

        return Result<EmployeeMedicalHistorySubTypeDto>.Success(
            new EmployeeMedicalHistorySubTypeDto(
                entity.Id,
                entity.CompanyId,
                entity.MedicalHistoryTypeId,
                entity.MedicalHistoryType?.Name ?? string.Empty,
                entity.Name,
                entity.IsRevision,
                entity.Status,
                string.Empty,
                entity.CreatedAtUtc));
    }

    public async Task<Result<EmployeeMedicalHistorySubTypeDto>> SaveMedicalHistorySubTypeLegacyAsync(
        SaveEmployeeMedicalHistorySubTypeRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<EmployeeMedicalHistorySubTypeDto>.Failure("Nombre de SubTipo es requerido");

        if (request.MedicalHistoryTypeId <= 0)
            return Result<EmployeeMedicalHistorySubTypeDto>.Failure("El Tipo es requerido");

        var cid = request.CompanyId > 0 ? request.CompanyId : 1;
        var typeEntity = await _dbContext.EmployeeMedicalHistoryTypes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == request.MedicalHistoryTypeId && t.CompanyId == cid && !t.IsDeleted && t.Status == "ACTIVO", ct);

        if (typeEntity is null)
            return Result<EmployeeMedicalHistorySubTypeDto>.Failure("El Tipo es requerido");

        var trimmedName = request.Name.Trim();
        var duplicate = await _dbContext.EmployeeMedicalHistorySubTypes
            .IgnoreQueryFilters()
            .AnyAsync(
                s => s.CompanyId == cid
                    && !s.IsDeleted
                    && s.MedicalHistoryTypeId == request.MedicalHistoryTypeId
                    && s.Name.ToUpper() == trimmedName.ToUpper()
                    && (!request.Id.HasValue || request.Id.Value <= 0 || s.Id != request.Id.Value),
                ct);

        if (duplicate)
            return Result<EmployeeMedicalHistorySubTypeDto>.Failure("El subtipo de historial médico ya existe.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        EmployeeMedicalHistorySubTypeCatalogItem? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.EmployeeMedicalHistorySubTypes
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(s => s.Id == request.Id.Value && s.CompanyId == cid && !s.IsDeleted, ct);

            if (entity is null)
                return Result<EmployeeMedicalHistorySubTypeDto>.Failure(LegacyMedicalUpdateError);
        }

        if (entity is null)
        {
            entity = new EmployeeMedicalHistorySubTypeCatalogItem
            {
                CompanyId = cid,
                MedicalHistoryTypeId = request.MedicalHistoryTypeId,
                Name = trimmedName,
                IsRevision = request.IsRevision,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.EmployeeMedicalHistorySubTypes.Add(entity);
        }
        else
        {
            entity.MedicalHistoryTypeId = request.MedicalHistoryTypeId;
            entity.Name = trimmedName;
            entity.IsRevision = request.IsRevision;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<EmployeeMedicalHistorySubTypeDto>.Success(
            new EmployeeMedicalHistorySubTypeDto(
                entity.Id,
                entity.CompanyId,
                entity.MedicalHistoryTypeId,
                typeEntity.Name,
                entity.Name,
                entity.IsRevision,
                entity.Status,
                $"El registro <b> {entity.Id} </b> fue actualizado!.",
                entity.CreatedAtUtc));
    }

    public async Task<Result<string>> DeleteMedicalHistorySubTypeLegacyAsync(
        int id,
        int companyId,
        string? user,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var entity = await _dbContext.EmployeeMedicalHistorySubTypes
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.Id == id && s.CompanyId == cid && !s.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure(LegacyMedicalUpdateError);

        entity.IsDeleted = true;
        entity.Status = "ELIMINADO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"El registro <b>{id}</b> fue Eliminado!.");
    }
}
