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

public partial class FleetUnitOperationsLegacyService
{
    public async Task<Result<IReadOnlyList<LegacyMeasurementUnitDto>>> ListLegacyMeasurementUnitsAsync(
        int companyId,
        string? filter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<LegacyMeasurementUnitDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _context.LegacyMeasurementUnits
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(m => !m.IsDeleted && (m.CompanyId == null || m.IsGlobalCatalog || m.CompanyId == companyId));

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToUpperInvariant();
            query = query.Where(m => m.Code.Contains(term) || m.Description.Contains(term));
        }

        var rows = await query.OrderBy(m => m.Code).ToListAsync(ct);
        return Result<IReadOnlyList<LegacyMeasurementUnitDto>>.Success(rows.Select(MapMeasurementUnit).ToList());
    }

    public async Task<Result<LegacyMeasurementUnitDto>> GetLegacyMeasurementUnitByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<LegacyMeasurementUnitDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _context.LegacyMeasurementUnits
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted
                && (m.CompanyId == null || m.IsGlobalCatalog || m.CompanyId == companyId), ct);

        return entity is null
            ? Result<LegacyMeasurementUnitDto>.Failure("Unidad de medida no encontrada.", "NOT_FOUND")
            : Result<LegacyMeasurementUnitDto>.Success(MapMeasurementUnit(entity));
    }

    public async Task<Result<LegacyMeasurementUnitDto>> SaveLegacyMeasurementUnitAsync(
        SaveLegacyMeasurementUnitRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<LegacyMeasurementUnitDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");
        if (string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Description))
            return Result<LegacyMeasurementUnitDto>.Failure("Código y descripción son requeridos.", "VALIDATION_ERROR");

        var code = request.Code.Trim().ToUpperInvariant();
        var desc = request.Description.Trim().ToUpperInvariant();
        var actor = NormalizeActor(user);
        var now = DateTime.UtcNow;

        if (request.Id > 0)
        {
            var existing = await _context.LegacyMeasurementUnits
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(m => m.Id == request.Id && !m.IsDeleted, ct);
            if (existing is null)
                return Result<LegacyMeasurementUnitDto>.Failure("Unidad de medida no encontrada.", "NOT_FOUND");
            if (existing.IsGlobalCatalog || existing.CompanyId is null)
                return Result<LegacyMeasurementUnitDto>.Failure("No puede editar ni eliminar ni duplcar este registro.", "CONFLICT");
            if (existing.CompanyId != request.CompanyId)
                return Result<LegacyMeasurementUnitDto>.Failure("Unidad de medida no encontrada.", "NOT_FOUND");
        }

        bool duplicateGlobal = await _context.LegacyMeasurementUnits
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(m => !m.IsDeleted && m.Id != request.Id
                && (m.CompanyId == null || m.IsGlobalCatalog) && m.Code == code, ct);
        if (duplicateGlobal)
            return Result<LegacyMeasurementUnitDto>.Failure("Este codigo ya está registrado en el catálogo general.", "CONFLICT");

        bool duplicateTenant = await _context.LegacyMeasurementUnits
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(m => !m.IsDeleted && m.Id != request.Id
                && m.CompanyId == request.CompanyId && m.Code == code, ct);
        if (duplicateTenant)
            return Result<LegacyMeasurementUnitDto>.Failure("Este codigo ya está registrado en el catálogo.", "CONFLICT");

        LegacyMeasurementUnitRecord entity;
        if (request.Id > 0)
        {
            entity = await _context.LegacyMeasurementUnits
                .IgnoreQueryFilters()
                .FirstAsync(m => m.Id == request.Id && m.CompanyId == request.CompanyId && !m.IsDeleted, ct);
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new LegacyMeasurementUnitRecord
            {
                CompanyId = request.CreateAsGlobalCatalog ? null : request.CompanyId,
                IsGlobalCatalog = request.CreateAsGlobalCatalog,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.LegacyMeasurementUnits.Add(entity);
        }

        entity.Code = code;
        entity.Description = desc;
        await _context.SaveChangesAsync(ct);
        return Result<LegacyMeasurementUnitDto>.Success(MapMeasurementUnit(entity));
    }

    public async Task<Result<string>> DeleteLegacyMeasurementUnitAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _context.LegacyMeasurementUnits
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure("Unidad de medida no encontrada.", "NOT_FOUND");
        if (entity.IsGlobalCatalog || entity.CompanyId is null)
            return Result<string>.Failure("No puede editar ni eliminar ni duplcar este registro.", "CONFLICT");
        if (entity.CompanyId != companyId)
            return Result<string>.Failure("Unidad de medida no encontrada.", "NOT_FOUND");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = NormalizeActor(user);
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Unidad de medida eliminada correctamente.");
    }

    private static LegacyMeasurementUnitDto MapMeasurementUnit(LegacyMeasurementUnitRecord m) =>
        new(m.Id, m.CompanyId, m.IsGlobalCatalog || m.CompanyId is null,
            m.IsGlobalCatalog || m.CompanyId is null, m.Code, m.Description, m.Status, m.CreatedAtUtc, m.CreatedBy);
}
