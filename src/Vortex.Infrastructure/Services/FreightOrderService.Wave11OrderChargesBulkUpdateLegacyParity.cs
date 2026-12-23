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

public partial class FreightOrderService
{
    public async Task<Result<IReadOnlyList<OrderChargeItemWave11Dto>>> GetOrderChargesWave11Async(
        int companyId, int freightOrderId, CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == freightOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (order == null)
            return Result<IReadOnlyList<OrderChargeItemWave11Dto>>.Failure("Pedido no encontrado.", "ORDER_NOT_FOUND");

        var list = await _dbContext.FreightOrderCommercialCharges
            .AsNoTracking()
            .Where(c => c.FreightOrderId == freightOrderId && !c.IsDeleted)
            .OrderBy(c => c.Id)
            .Select(c => new OrderChargeItemWave11Dto(
                c.Id, c.FreightOrderId, c.ConceptCode, c.ConceptDescription,
                c.Subtotal, c.VatAmount, c.VatRetentionAmount, c.TotalAmount))
            .ToListAsync(ct);

        return Result<IReadOnlyList<OrderChargeItemWave11Dto>>.Success(list);
    }

    public async Task<Result<OrderChargeItemWave11Dto>> ManageOrderChargeWave11Async(
        int companyId, ManageOrderChargeWave11Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .FirstOrDefaultAsync(o => o.Id == request.FreightOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (order == null)
            return Result<OrderChargeItemWave11Dto>.Failure("Pedido no encontrado.", "ORDER_NOT_FOUND");

        var now = DateTime.UtcNow;
        if (request.IsDelete && request.ChargeId.HasValue)
        {
            var existing = await _dbContext.FreightOrderCommercialCharges
                .FirstOrDefaultAsync(c => c.Id == request.ChargeId.Value && c.FreightOrderId == order.Id && !c.IsDeleted, ct);
            if (existing == null)
                return Result<OrderChargeItemWave11Dto>.Failure("El registro no fue Eliminado! intente mas tarde o llame a soporte por favor.", "CHARGE_NOT_FOUND");

            existing.IsDeleted = true;
            existing.DeletedAtUtc = now;
            existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
            await _dbContext.SaveChangesAsync(ct);
            await RecalculateOrderFreightTotalsAsync(order, ct);

            return Result<OrderChargeItemWave11Dto>.Success(new OrderChargeItemWave11Dto(
                existing.Id, existing.FreightOrderId, existing.ConceptCode, existing.ConceptDescription,
                existing.Subtotal, existing.VatAmount, existing.VatRetentionAmount, existing.TotalAmount));
        }

        FreightOrderCommercialCharge entity;
        if (request.ChargeId.HasValue && request.ChargeId.Value > 0)
        {
            entity = await _dbContext.FreightOrderCommercialCharges
                .FirstOrDefaultAsync(c => c.Id == request.ChargeId.Value && c.FreightOrderId == order.Id && !c.IsDeleted, ct)
                ?? new FreightOrderCommercialCharge();
        }
        else
        {
            entity = new FreightOrderCommercialCharge { CreatedAtUtc = now, CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user };
            _dbContext.FreightOrderCommercialCharges.Add(entity);
        }

        var vat = decimal.Round(request.Subtotal * (request.VatPercentage / 100m), 2);
        var ret = decimal.Round(request.Subtotal * (request.VatRetentionPercentage / 100m), 2);
        entity.FreightOrderId = order.Id;
        entity.ConceptCode = request.IsThirdPartyCharge ? $"TERCEROS_{request.ConceptCode.Trim()}" : request.ConceptCode.Trim();
        entity.ConceptDescription = request.ConceptDescription.Trim();
        entity.Subtotal = request.Subtotal;
        entity.VatPercentage = request.VatPercentage;
        entity.VatAmount = vat;
        entity.VatRetentionPercentage = request.VatRetentionPercentage;
        entity.VatRetentionAmount = ret;
        entity.TotalAmount = request.Subtotal + vat - ret;
        entity.BillableToCustomer = !request.IsThirdPartyCharge;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;

        await _dbContext.SaveChangesAsync(ct);
        await RecalculateOrderFreightTotalsAsync(order, ct);

        return Result<OrderChargeItemWave11Dto>.Success(new OrderChargeItemWave11Dto(
            entity.Id, entity.FreightOrderId, entity.ConceptCode, entity.ConceptDescription,
            entity.Subtotal, entity.VatAmount, entity.VatRetentionAmount, entity.TotalAmount));
    }

    private async Task RecalculateOrderFreightTotalsAsync(CustomerFreightOrder order, CancellationToken ct)
    {
        var active = await _dbContext.FreightOrderCommercialCharges
            .AsNoTracking()
            .Where(c => c.FreightOrderId == order.Id && !c.IsDeleted && c.BillableToCustomer)
            .ToListAsync(ct);

        order.FreightRateAmount = active.Sum(c => c.Subtotal);
        order.VatAmount = active.Sum(c => c.VatAmount);
        order.VatRetentionAmount = active.Sum(c => c.VatRetentionAmount);
        order.TotalAmount = active.Sum(c => c.TotalAmount);
        await _dbContext.SaveChangesAsync(ct);
    }
}
