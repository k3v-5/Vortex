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

public partial class FuelDieselService
{
    // =========================================================================
    // 4. Yard Fuel Self-Consumption Legacy Parity (brwAutorizarCargaAutoConsumo.aspx / L659)
    // =========================================================================

    public async Task<PagedResult<YardFuelSelfConsumptionItemDto>> SearchYardFuelSelfConsumptionRecordsAsync(
        YardFuelSelfConsumptionSearchRequest request,
        CancellationToken ct = default)
    {
        var targetCompanyId = request.CompanyId ?? CurrentCompanyId;
        var query = _context.YardFuelSelfConsumptionAuthorizationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == targetCompanyId);

        if (!string.IsNullOrWhiteSpace(request.UnitEconomicNumber))
        {
            query = query.Where(x => x.UnitEconomicNumber.Contains(request.UnitEconomicNumber));
        }

        if (!string.IsNullOrWhiteSpace(request.OperatorName))
        {
            query = query.Where(x => x.OperatorName.Contains(request.OperatorName));
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(x => x.Status == request.Status);
        }

        if (request.FromDate.HasValue)
        {
            query = query.Where(x => x.ChargeDateUtc >= request.FromDate.Value);
        }

        if (request.ToDate.HasValue)
        {
            query = query.Where(x => x.ChargeDateUtc <= request.ToDate.Value);
        }

        var total = await query.CountAsync(ct);
        var page = request.Page > 0 ? request.Page : 1;
        var pageSize = request.PageSize > 0 ? request.PageSize : 25;

        var items = await query
            .OrderByDescending(x => x.ChargeDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new YardFuelSelfConsumptionItemDto(
                x.Id,
                x.CompanyId,
                x.FuelChargeId,
                x.SupplierName,
                x.UnitEconomicNumber,
                x.OperatorName,
                x.ChargeDateUtc,
                x.LitersLoaded,
                x.DeliverySlipFolio,
                x.InitialLiters,
                x.FinalLiters,
                x.GrossWeightKg,
                x.TareWeightKg,
                x.NetWeightKg,
                x.Status,
                x.AuthorizedBy,
                x.AuthorizedAtUtc))
            .ToListAsync(ct);

        return new PagedResult<YardFuelSelfConsumptionItemDto>(items, total, page, pageSize);
    }

    public async Task<Result<bool>> AuthorizeYardFuelSelfConsumptionAsync(
        AuthorizeYardFuelSelfConsumptionRequest request,
        CancellationToken ct = default)
    {
        if (request.ChargeId <= 0)
        {
            return Result<bool>.Failure("Debe especificar un ID de carga de autoconsumo válido.");
        }

        var record = await _context.YardFuelSelfConsumptionAuthorizationRecords
            .FirstOrDefaultAsync(x => x.Id == request.ChargeId && !x.IsDeleted, ct);

        if (record == null)
        {
            return Result<bool>.Failure("No se encontró la carga de autoconsumo solicitada.");
        }

        if (record.Status == "AUTORIZADA")
        {
            return Result<bool>.Failure("La carga de autoconsumo ya fue autorizada previamente.");
        }

        var now = DateTime.UtcNow;
        record.Status = "AUTORIZADA";
        record.AuthorizedBy = request.AuthorizedBy;
        record.AuthorizedAtUtc = now;
        record.UpdatedAtUtc = now;
        record.UpdatedBy = request.AuthorizedBy;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<int>> BatchAuthorizeYardFuelSelfConsumptionAsync(
        BatchAuthorizeYardFuelSelfConsumptionRequest request,
        CancellationToken ct = default)
    {
        if (request.ChargeIds == null || request.ChargeIds.Count == 0)
        {
            return Result<int>.Failure("¡No se seleccionó ninguna Carga de Autoconsumo!");
        }

        var records = await _context.YardFuelSelfConsumptionAuthorizationRecords
            .Where(x => request.ChargeIds.Contains(x.Id) && x.Status == "PENDIENTE" && !x.IsDeleted)
            .ToListAsync(ct);

        if (records.Count == 0)
        {
            return Result<int>.Failure("No se encontraron cargas pendientes para autorizar entre las seleccionadas.");
        }

        var now = DateTime.UtcNow;
        foreach (var rec in records)
        {
            rec.Status = "AUTORIZADA";
            rec.AuthorizedBy = request.AuthorizedBy;
            rec.AuthorizedAtUtc = now;
            rec.UpdatedAtUtc = now;
            rec.UpdatedBy = request.AuthorizedBy;
        }

        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(records.Count);
    }

    public async Task<Result<bool>> DeauthorizeYardFuelSelfConsumptionAsync(
        DeauthorizeYardFuelSelfConsumptionRequest request,
        CancellationToken ct = default)
    {
        if (request.ChargeId <= 0)
        {
            return Result<bool>.Failure("Debe especificar un ID de carga de autoconsumo válido.");
        }

        var record = await _context.YardFuelSelfConsumptionAuthorizationRecords
            .FirstOrDefaultAsync(x => x.Id == request.ChargeId && !x.IsDeleted, ct);

        if (record == null)
        {
            return Result<bool>.Failure("No se encontró la carga de autoconsumo especificada.");
        }

        if (record.Status != "AUTORIZADA")
        {
            return Result<bool>.Failure("Solo se pueden desautorizar cargas que se encuentren en estatus AUTORIZADA.");
        }

        var now = DateTime.UtcNow;
        record.Status = "DESAUTORIZADA";
        record.AuthorizedBy = null;
        record.AuthorizedAtUtc = null;
        record.UpdatedAtUtc = now;
        record.UpdatedBy = request.DeauthorizedBy;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> DeleteYardFuelSelfConsumptionAsync(
        DeleteYardFuelSelfConsumptionRequest request,
        CancellationToken ct = default)
    {
        if (request.ChargeId <= 0)
        {
            return Result<bool>.Failure("Debe especificar un ID de carga de autoconsumo válido.");
        }

        var record = await _context.YardFuelSelfConsumptionAuthorizationRecords
            .FirstOrDefaultAsync(x => x.Id == request.ChargeId && !x.IsDeleted, ct);

        if (record == null)
        {
            return Result<bool>.Failure("No se encontró la carga de autoconsumo especificada.");
        }

        var now = DateTime.UtcNow;
        record.Status = "ELIMINADA";
        record.IsDeleted = true;
        record.DeletedAtUtc = now;
        record.DeletedBy = request.DeletedBy;
        record.UpdatedAtUtc = now;
        record.UpdatedBy = request.DeletedBy;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
