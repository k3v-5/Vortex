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

public partial class TireLifecycleService
{
    public async Task<Result<IReadOnlyList<TirePositionLegacyDto>>> ListTirePositionsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TirePositionLegacyDto>>.Failure("Empresa requerida.");

        var schemes = await _dbContext.TirePositionSchemes
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted)
            .ToListAsync(ct);

        var orders = await _dbContext.TirePositionSchemeLegacyOrders
            .AsNoTracking()
            .Where(o => o.CompanyId == companyId && !o.IsDeleted)
            .ToDictionaryAsync(o => o.PositionSchemeId, o => o.OrderIndex, ct);

        var items = schemes
            .Select(p => MapTirePosition(p, orders.TryGetValue(p.Id, out var ord) ? ord : p.AxleNumber))
            .OrderBy(p => p.OrderIndex)
            .ThenBy(p => p.AxleNumber)
            .ThenBy(p => p.PositionCode)
            .ToList();

        return Result<IReadOnlyList<TirePositionLegacyDto>>.Success(items);
    }

    public async Task<Result<TirePositionLegacyDto>> GetTirePositionLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TirePositionLegacyDto>.Failure("Empresa requerida.");

        var scheme = await _dbContext.TirePositionSchemes
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId && !p.IsDeleted, ct);

        if (scheme == null)
            return Result<TirePositionLegacyDto>.Failure("Posición de llanta no encontrada.");

        var orderIndex = await _dbContext.TirePositionSchemeLegacyOrders
            .AsNoTracking()
            .Where(o => o.CompanyId == companyId && o.PositionSchemeId == scheme.Id && !o.IsDeleted)
            .Select(o => (int?)o.OrderIndex)
            .FirstOrDefaultAsync(ct) ?? scheme.AxleNumber;

        return Result<TirePositionLegacyDto>.Success(MapTirePosition(scheme, orderIndex));
    }

    public async Task<Result<TirePositionLegacyOperationResult>> SaveTirePositionLegacyAsync(
        int companyId,
        SaveTirePositionLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TirePositionLegacyOperationResult>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.PositionCode))
            return Result<TirePositionLegacyOperationResult>.Failure("La posición de llanta es requerida.");

        if (request.AxleNumber <= 0)
            return Result<TirePositionLegacyOperationResult>.Failure("El número de eje debe ser mayor a cero.");

        var normalizedCode = request.PositionCode.Trim().ToUpperInvariant();
        var duplicate = await _dbContext.TirePositionSchemes
            .AnyAsync(p => p.CompanyId == companyId && !p.IsDeleted && p.PositionCode == normalizedCode && p.Id != request.Id, ct);

        if (duplicate)
            return Result<TirePositionLegacyOperationResult>.Failure($"La posición '{normalizedCode}' ya existe.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        TirePositionScheme? scheme;

        if (request.Id > 0)
        {
            scheme = await _dbContext.TirePositionSchemes
                .FirstOrDefaultAsync(p => p.Id == request.Id && p.CompanyId == companyId && !p.IsDeleted, ct);
            if (scheme == null)
                return Result<TirePositionLegacyOperationResult>.Failure("Posición de llanta no encontrada.");

            scheme.PositionCode = normalizedCode;
            scheme.AxleNumber = request.AxleNumber;
            scheme.Side = string.IsNullOrWhiteSpace(request.Side) ? scheme.Side : request.Side.Trim().ToUpperInvariant();
            scheme.Location = string.IsNullOrWhiteSpace(request.Location) ? scheme.Location : request.Location.Trim().ToUpperInvariant();
            scheme.Description = request.Description?.Trim() ?? scheme.Description;
            scheme.UpdatedAtUtc = now;
            scheme.UpdatedBy = actor;
        }
        else
        {
            scheme = new TirePositionScheme
            {
                CompanyId = companyId,
                PositionCode = normalizedCode,
                AxleNumber = request.AxleNumber,
                Side = string.IsNullOrWhiteSpace(request.Side) ? "IZQUIERDO" : request.Side.Trim().ToUpperInvariant(),
                Location = string.IsNullOrWhiteSpace(request.Location) ? "EXTERIOR" : request.Location.Trim().ToUpperInvariant(),
                Description = request.Description?.Trim() ?? string.Empty,
                IsActive = true,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.TirePositionSchemes.Add(scheme);
            await _dbContext.SaveChangesAsync(ct);
        }

        var effectiveOrder = request.OrderIndex > 0 ? request.OrderIndex : request.AxleNumber;
        var orderRecord = await _dbContext.TirePositionSchemeLegacyOrders
            .FirstOrDefaultAsync(o => o.CompanyId == companyId && o.PositionSchemeId == scheme.Id && !o.IsDeleted, ct);

        if (orderRecord == null)
        {
            orderRecord = new TirePositionSchemeLegacyOrder
            {
                CompanyId = companyId,
                PositionSchemeId = scheme.Id,
                OrderIndex = effectiveOrder,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.TirePositionSchemeLegacyOrders.Add(orderRecord);
        }
        else
        {
            orderRecord.OrderIndex = effectiveOrder;
            orderRecord.UpdatedAtUtc = now;
            orderRecord.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = MapTirePosition(scheme, orderRecord.OrderIndex);
        return Result<TirePositionLegacyOperationResult>.Success(
            new TirePositionLegacyOperationResult(200, "Posición de llanta guardada correctamente.", dto));
    }

    public async Task<Result<TirePositionLegacyOperationResult>> DeleteTirePositionLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TirePositionLegacyOperationResult>.Failure("Empresa requerida.");

        var scheme = await _dbContext.TirePositionSchemes
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId && !p.IsDeleted, ct);

        if (scheme == null)
            return Result<TirePositionLegacyOperationResult>.Failure("Posición de llanta no encontrada.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        scheme.IsDeleted = true;
        scheme.IsActive = false;
        scheme.DeletedAtUtc = now;
        scheme.DeletedBy = actor;
        scheme.UpdatedAtUtc = now;
        scheme.UpdatedBy = actor;

        var orderRecord = await _dbContext.TirePositionSchemeLegacyOrders
            .FirstOrDefaultAsync(o => o.CompanyId == companyId && o.PositionSchemeId == scheme.Id && !o.IsDeleted, ct);
        if (orderRecord != null)
        {
            orderRecord.IsDeleted = true;
            orderRecord.DeletedAtUtc = now;
            orderRecord.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<TirePositionLegacyOperationResult>.Success(
            new TirePositionLegacyOperationResult(200, "Posición de llanta eliminada correctamente.", null));
    }

    private static TirePositionLegacyDto MapTirePosition(TirePositionScheme scheme, int orderIndex) =>
        new(
            scheme.Id,
            scheme.CompanyId,
            scheme.PositionCode,
            orderIndex,
            scheme.AxleNumber,
            scheme.Side,
            scheme.Location,
            scheme.Description,
            scheme.IsActive);
}
