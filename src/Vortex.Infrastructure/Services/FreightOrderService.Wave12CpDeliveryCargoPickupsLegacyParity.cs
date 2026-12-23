using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FreightOrderService
{
    public async Task<Result<string>> RecordCpDeliveryDateWave12Async(
        int companyId, RecordCpDeliveryDateWave12Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .FirstOrDefaultAsync(o => o.Id == request.FreightOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (order == null)
            return Result<string>.Failure("Pedido no encontrado.", "ORDER_NOT_FOUND");

        order.ActualDeliveryDateUtc = request.ClearDeliveryDate ? null : (request.ActualDeliveryDateUtc ?? DateTime.UtcNow);
        order.UpdatedAtUtc = DateTime.UtcNow;
        order.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success(request.ClearDeliveryDate
            ? $"Fecha entrega eliminada en {order.Folio}."
            : $"Fecha entrega CP registrada en {order.Folio}.");
    }

    public async Task<Result<int>> UpsertOrderCargoOrPickupWave12Async(
        int companyId, UpsertOrderCargoOrPickupWave12Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == request.FreightOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);
        if (order == null)
            return Result<int>.Failure("Pedido no encontrado.", "ORDER_NOT_FOUND");

        var now = DateTime.UtcNow;
        var item = new CartaPorteCargoItem
        {
            CartaPorteDocumentId = request.CartaPorteDocumentId,
            SatProductServiceCode = request.SatProductServiceCode.Trim(),
            Description = request.Description.Trim(),
            Quantity = request.Quantity,
            WeightInKg = request.WeightInKg,
            StccCode = request.StccOrCofepRisCode,
            CustomsTariffFraction = request.CustomsFraction,
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _dbContext.CartaPorteCargoItems.Add(item);
        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(item.Id);
    }
}
