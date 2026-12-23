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
    public async Task<Result<IReadOnlyList<TireRetreadOrderLegacyDto>>> ListTireRetreadOrdersLegacyAsync(
        int companyId,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<IReadOnlyList<TireRetreadOrderLegacyDto>>.Failure("Empresa inválida.");
        }

        var query = _dbContext.TireRetreadOrderRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.Status == status);
        }

        var orders = await query
            .OrderByDescending(x => x.Id)
            .Take(100)
            .ToListAsync(ct);

        var tokens = orders.Select(x => x.BatchToken).Distinct().ToList();

        var details = await _dbContext.TireRetreadOrderDetailItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && tokens.Contains(x.BatchToken))
            .ToListAsync(ct);

        var result = orders.Select(o =>
        {
            var items = details
                .Where(d => d.BatchToken == o.BatchToken)
                .Select(d => new TireRetreadOrderDetailItemDto(
                    d.Id, d.BatchToken, d.TireId, d.TireCode, d.Cost,
                    d.DepthBefore32nds, d.DepthAfter32nds, d.Observations))
                .ToList();

            return new TireRetreadOrderLegacyDto(
                o.Id, o.CompanyId, o.BatchToken, o.RetreadDate, o.RetreadTime,
                o.SupplierId, o.SupplierReason, o.RetreadType, o.Status,
                o.TotalAmount, o.Observations, items);
        }).ToList();

        return Result<IReadOnlyList<TireRetreadOrderLegacyDto>>.Success(result);
    }

    public async Task<Result<TireRetreadOrderLegacyDto>> GetTireRetreadOrderByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<TireRetreadOrderLegacyDto>.Failure("Empresa inválida.");
        }

        var order = await _dbContext.TireRetreadOrderRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id, ct);

        if (order is null)
        {
            return Result<TireRetreadOrderLegacyDto>.Failure("Orden de renovado no encontrada.");
        }

        return await GetTireRetreadOrderByTokenLegacyAsync(companyId, order.BatchToken, ct);
    }

    public async Task<Result<TireRetreadOrderLegacyDto>> GetTireRetreadOrderByTokenLegacyAsync(
        int companyId,
        string token,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<TireRetreadOrderLegacyDto>.Failure("Empresa inválida.");
        }

        var order = await _dbContext.TireRetreadOrderRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.BatchToken == token, ct);

        if (order is null)
        {
            return Result<TireRetreadOrderLegacyDto>.Failure("Orden de renovado no encontrada por token.");
        }

        var items = await _dbContext.TireRetreadOrderDetailItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.BatchToken == token)
            .Select(d => new TireRetreadOrderDetailItemDto(
                d.Id, d.BatchToken, d.TireId, d.TireCode, d.Cost,
                d.DepthBefore32nds, d.DepthAfter32nds, d.Observations))
            .ToListAsync(ct);

        return Result<TireRetreadOrderLegacyDto>.Success(new TireRetreadOrderLegacyDto(
            order.Id, order.CompanyId, order.BatchToken, order.RetreadDate, order.RetreadTime,
            order.SupplierId, order.SupplierReason, order.RetreadType, order.Status,
            order.TotalAmount, order.Observations, items));
    }

    public async Task<Result<TireRetreadOrderLegacyDto>> SaveTireRetreadOrderLegacyAsync(
        int companyId,
        SaveTireRetreadOrderLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<TireRetreadOrderLegacyDto>.Failure("Empresa requerida.");
        }

        if (string.IsNullOrWhiteSpace(request.TipoRenovado))
        {
            return Result<TireRetreadOrderLegacyDto>.Failure("Tipo de renovado requerido.");
        }

        var token = string.IsNullOrWhiteSpace(request.BatchToken)
            ? Guid.NewGuid().ToString("N")
            : request.BatchToken.Trim();

        TireRetreadOrderRecord order;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            order = await _dbContext.TireRetreadOrderRecords
                .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.Id.Value, ct)
                ?? throw new InvalidOperationException("Orden no encontrada.");

            order.RetreadDate = request.FechaRenovado ?? order.RetreadDate;
            order.RetreadTime = request.HoraRenovado ?? order.RetreadTime;
            order.SupplierId = request.IdProveedor ?? order.SupplierId;
            order.SupplierReason = request.RazonProveedor ?? order.SupplierReason;
            order.RetreadType = request.TipoRenovado;
            order.TotalAmount = request.TotalAmount;
            order.Observations = request.Observaciones ?? order.Observations;
            order.UpdatedAtUtc = DateTime.UtcNow;
            order.UpdatedBy = user;
        }
        else
        {
            order = new TireRetreadOrderRecord
            {
                CompanyId = companyId,
                BatchToken = token,
                RetreadDate = request.FechaRenovado ?? DateTime.UtcNow,
                RetreadTime = request.HoraRenovado ?? DateTime.UtcNow.ToString("HH:mm"),
                SupplierId = request.IdProveedor,
                SupplierReason = request.RazonProveedor,
                RetreadType = request.TipoRenovado,
                Status = "ACTIVO",
                TotalAmount = request.TotalAmount,
                Observations = request.Observaciones,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            await _dbContext.TireRetreadOrderRecords.AddAsync(order, ct);
        }

        await _dbContext.SaveChangesAsync(ct);
        return await GetTireRetreadOrderByTokenLegacyAsync(companyId, order.BatchToken, ct);
    }

    public async Task<Result<string>> CancelTireRetreadOrderLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<string>.Failure("Empresa inválida.");
        }

        var order = await _dbContext.TireRetreadOrderRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id, ct);

        if (order is null)
        {
            return Result<string>.Failure("El registro no fue Cancelado! ");
        }

        order.Status = "CANCELADO";
        order.UpdatedAtUtc = DateTime.UtcNow;
        order.UpdatedBy = user;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("El registro fue Cancelado corectamente.");
    }

    public async Task<Result<TireRetreadOrderDetailItemDto>> AddTireRetreadDetailItemLegacyAsync(
        int companyId,
        AddTireRetreadDetailItemRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<TireRetreadOrderDetailItemDto>.Failure("Empresa requerida.");
        }

        if (string.IsNullOrWhiteSpace(request.BatchToken))
        {
            return Result<TireRetreadOrderDetailItemDto>.Failure("Token de lote requerido.");
        }

        if (request.TireId <= 0)
        {
            return Result<TireRetreadOrderDetailItemDto>.Failure("ID de llanta inválido.");
        }

        var order = await _dbContext.TireRetreadOrderRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.BatchToken == request.BatchToken, ct);

        var item = new TireRetreadOrderDetailItem
        {
            CompanyId = companyId,
            BatchToken = request.BatchToken,
            TireRetreadOrderId = order?.Id,
            TireId = request.TireId,
            TireCode = request.TireCode,
            Cost = request.Cost,
            DepthBefore32nds = request.DepthBefore32nds,
            DepthAfter32nds = request.DepthAfter32nds,
            Observations = request.Observations,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        await _dbContext.TireRetreadOrderDetailItems.AddAsync(item, ct);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TireRetreadOrderDetailItemDto>.Success(new TireRetreadOrderDetailItemDto(
            item.Id, item.BatchToken, item.TireId, item.TireCode, item.Cost,
            item.DepthBefore32nds, item.DepthAfter32nds, item.Observations));
    }

    public async Task<Result<string>> DeleteTireRetreadDetailItemLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<string>.Failure("Empresa inválida.");
        }

        var item = await _dbContext.TireRetreadOrderDetailItems
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id, ct);

        if (item is null)
        {
            return Result<string>.Failure("Detalle no encontrado para eliminar.");
        }

        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = user;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"{id} Eliminado.");
    }
}
