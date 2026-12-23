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

public partial class TripInTransitAuditService
{
    public async Task<Result<IReadOnlyList<TripMovementTypeLegacyDto>>> ListMovementTypesLegacyAsync(
        int companyId,
        string? filtro = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TripMovementTypeLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.TripMovementTypes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(m => !m.IsDeleted && m.CompanyId == companyId && m.IsActive);

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var term = filtro.Trim().ToLowerInvariant();
            query = query.Where(m =>
                m.Description.ToLower().Contains(term) ||
                m.MovementCode.ToLower().Contains(term));
        }

        var list = await query
            .OrderBy(m => m.Description)
            .Select(m => new TripMovementTypeLegacyDto(
                m.Id,
                m.CompanyId,
                m.MovementCode,
                m.Description,
                m.OperatorRateAmount,
                m.IsLoaded,
                m.RequiresCustomerOrder,
                m.IsActive ? "ACTIVO" : "ELIMINADO",
                string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripMovementTypeLegacyDto>>.Success(list);
    }

    public async Task<Result<TripMovementTypeLegacyDto>> GetMovementTypeLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TripMovementTypeLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.TripMovementTypes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(m => !m.IsDeleted && m.CompanyId == companyId && m.IsActive && m.Id == id, ct);

        if (entity is null)
            return Result<TripMovementTypeLegacyDto>.Failure("Tipo de movimiento de viaje no encontrado.", "NOT_FOUND");

        return Result<TripMovementTypeLegacyDto>.Success(MapMovementTypeLegacyDto(entity, string.Empty));
    }

    public async Task<Result<TripMovementTypeLegacyDto>> SaveMovementTypeLegacyAsync(
        int companyId,
        SaveTripMovementTypeLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TripMovementTypeLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Nombre))
            return Result<TripMovementTypeLegacyDto>.Failure("El nombre del tipo de movimiento es obligatorio.");
        if (request.PagoOperador < 0m)
            return Result<TripMovementTypeLegacyDto>.Failure("El pago al operador debe ser mayor o igual a 0.");

        var normalizedName = request.Nombre.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        var now = DateTime.UtcNow;

        var duplicate = await _dbContext.TripMovementTypes
            .IgnoreQueryFilters()
            .AnyAsync(
                m => !m.IsDeleted
                     && m.CompanyId == companyId
                     && m.IsActive
                     && m.Description.ToUpper() == normalizedName
                     && m.Id != request.Id,
                ct);

        if (duplicate)
            return Result<TripMovementTypeLegacyDto>.Failure($"Ya existe un tipo de movimiento con nombre '{normalizedName}'.", "CONFLICT");

        TripMovementType entity;
        if (request.Id > 0)
        {
            entity = await _dbContext.TripMovementTypes
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(m => !m.IsDeleted && m.CompanyId == companyId && m.Id == request.Id, ct)
                ?? null!;

            if (entity is null)
                return Result<TripMovementTypeLegacyDto>.Failure("Tipo de movimiento de viaje no encontrado.", "NOT_FOUND");

            entity.Description = normalizedName;
            entity.OperatorRateAmount = request.PagoOperador;
            if (!string.IsNullOrWhiteSpace(request.MovementCode))
                entity.MovementCode = request.MovementCode.Trim().ToUpperInvariant();
            entity.IsLoaded = request.IsLoaded;
            entity.RequiresCustomerOrder = request.RequiresCustomerOrder;
            entity.IsActive = true;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            var nextSeq = await _dbContext.TripMovementTypes
                .IgnoreQueryFilters()
                .CountAsync(m => m.CompanyId == companyId, ct) + 1;
            var code = string.IsNullOrWhiteSpace(request.MovementCode)
                ? $"MV-{nextSeq:0000}"
                : request.MovementCode.Trim().ToUpperInvariant();

            while (await _dbContext.TripMovementTypes.IgnoreQueryFilters().AnyAsync(m => m.CompanyId == companyId && m.MovementCode == code, ct))
            {
                nextSeq++;
                code = $"MV-{nextSeq:0000}";
            }

            entity = new TripMovementType
            {
                CompanyId = companyId,
                MovementCode = code,
                Description = normalizedName,
                OperatorRateAmount = request.PagoOperador,
                IsLoaded = request.IsLoaded,
                RequiresCustomerOrder = request.RequiresCustomerOrder,
                IsActive = true,
                CreatedAtUtc = now,
                CreatedBy = actor
            };

            await _dbContext.TripMovementTypes.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<TripMovementTypeLegacyDto>.Success(
            MapMovementTypeLegacyDto(entity, "El Registro fue Guardado correctamente."));
    }

    public async Task<Result<string>> DeleteMovementTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.TripMovementTypes
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(m => !m.IsDeleted && m.CompanyId == companyId && m.IsActive && m.Id == id, ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de movimiento de viaje no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        entity.IsActive = false;
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("El registro fue eliminado correctamente.");
    }

    private static TripMovementTypeLegacyDto MapMovementTypeLegacyDto(TripMovementType entity, string message) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.MovementCode,
            entity.Description,
            entity.OperatorRateAmount,
            entity.IsLoaded,
            entity.RequiresCustomerOrder,
            entity.IsActive ? "ACTIVO" : "ELIMINADO",
            message);
}
