using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<OrderCloningMaxLimitLegacyDto>> GetOrderCloningHeaderAsync(
        int companyId,
        int orderId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || orderId <= 0)
            return Result<OrderCloningMaxLimitLegacyDto>.Failure("CompanyId y OrderId son obligatorios.", "VALIDATION_ERROR");

        var order = await _context.CustomerFreightOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => !o.IsDeleted && o.CompanyId == companyId && o.Id == orderId, ct);

        if (order == null)
            return Result<OrderCloningMaxLimitLegacyDto>.Failure("Pedido de flete no encontrado.", "NOT_FOUND");

        var maxAllowed = await ResolveCompanyOrderCloneLimitAsync(companyId, ct);

        return Result<OrderCloningMaxLimitLegacyDto>.Success(
            new OrderCloningMaxLimitLegacyDto(
                order.CompanyId,
                order.Id,
                order.Folio,
                order.CustomerName,
                order.BookingReference,
                order.ContainerNumber,
                maxAllowed));
    }

    public async Task<Result<List<ClonedFreightOrderRowLegacyDto>>> BatchCloneFreightOrderAsync(
        BatchCloneFreightOrderLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new BatchCloneFreightOrderLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<ClonedFreightOrderRowLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var maxAllowed = await ResolveCompanyOrderCloneLimitAsync(request.CompanyId, ct);
        if (request.CopyCount > maxAllowed)
        {
            return Result<List<ClonedFreightOrderRowLegacyDto>>.Failure(
                $"El número de copias solicitadas ({request.CopyCount}) excede el máximo configurado por empresa ({maxAllowed}).",
                "CLONE_LIMIT_EXCEEDED");
        }

        var sourceOrder = await _context.CustomerFreightOrders
            .Include(o => o.Products)
            .Include(o => o.Charges)
            .FirstOrDefaultAsync(o => !o.IsDeleted && o.CompanyId == request.CompanyId && o.Id == request.OrderId, ct);

        if (sourceOrder == null)
            return Result<List<ClonedFreightOrderRowLegacyDto>>.Failure("Pedido origen no encontrado para clonación.", "NOT_FOUND");

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;
        var batchToken = $"CLN-{nowUtc:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        var targetLoadingDate = request.TargetScheduledLoadingDateUtc ?? sourceOrder.ScheduledLoadingDateUtc;
        var deliverySpan = sourceOrder.EstimatedDeliveryDateUtc - sourceOrder.ScheduledLoadingDateUtc;
        var targetDeliveryDate = targetLoadingDate.Add(deliverySpan > TimeSpan.Zero ? deliverySpan : TimeSpan.FromDays(1));
        var booking = request.BookingReference.Trim();

        var existingCloneCount = await _context.CustomerFreightOrders
            .AsNoTracking()
            .CountAsync(o => !o.IsDeleted && o.CompanyId == request.CompanyId && o.OriginalClonedOrderId == sourceOrder.Id, ct);

        var createdClones = new List<CustomerFreightOrder>();

        for (var i = 1; i <= request.CopyCount; i++)
        {
            var sequence = existingCloneCount + i;
            var cloneFolio = $"{sourceOrder.Folio}-C{sequence:D2}";
            var containerNumber = string.IsNullOrWhiteSpace(request.ContainerPrefix)
                ? sourceOrder.ContainerNumber
                : $"{request.ContainerPrefix.Trim().ToUpperInvariant()}-{sequence:D2}";

            var clonedOrder = new CustomerFreightOrder
            {
                CompanyId = sourceOrder.CompanyId,
                Folio = cloneFolio,
                BookingReference = booking,
                CustomerId = sourceOrder.CustomerId,
                CustomerName = sourceOrder.CustomerName,
                CustomerPurchaseOrder = sourceOrder.CustomerPurchaseOrder,
                CommercialAgreementCode = sourceOrder.CommercialAgreementCode,
                CommercialAgreementName = sourceOrder.CommercialAgreementName,
                Status = FreightOrderStatus.Borrador,
                CargoType = sourceOrder.CargoType,
                OrderDateUtc = nowUtc,
                ScheduledLoadingDateUtc = targetLoadingDate,
                EstimatedDeliveryDateUtc = targetDeliveryDate,
                OriginLocationName = sourceOrder.OriginLocationName,
                OriginAddress = sourceOrder.OriginAddress,
                DestinationLocationName = sourceOrder.DestinationLocationName,
                DestinationAddress = sourceOrder.DestinationAddress,
                TotalWeightKg = sourceOrder.TotalWeightKg,
                TotalPieces = sourceOrder.TotalPieces,
                EstimatedKm = sourceOrder.EstimatedKm,
                IsFullTrip = sourceOrder.IsFullTrip,
                ContainerNumber = containerNumber,
                ContainerType = sourceOrder.ContainerType,
                FreightRateAmount = sourceOrder.FreightRateAmount,
                VatPercentage = sourceOrder.VatPercentage,
                VatAmount = sourceOrder.VatAmount,
                VatRetentionPercentage = sourceOrder.VatRetentionPercentage,
                VatRetentionAmount = sourceOrder.VatRetentionAmount,
                TotalAmount = sourceOrder.TotalAmount,
                Currency = sourceOrder.Currency,
                OriginalClonedOrderId = sourceOrder.Id,
                CloningToken = batchToken,
                Notes = sourceOrder.Notes,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };

            CopyOrderProductsAndCharges(sourceOrder, clonedOrder, actor);
            _context.CustomerFreightOrders.Add(clonedOrder);
            createdClones.Add(clonedOrder);
        }

        await _context.SaveChangesAsync(ct);

        foreach (var clone in createdClones)
        {
            _context.FreightOrderCloningLogs.Add(new FreightOrderCloningLog
            {
                CompanyId = sourceOrder.CompanyId,
                SourceFreightOrderId = sourceOrder.Id,
                SourceFolio = sourceOrder.Folio,
                TargetFreightOrderId = clone.Id,
                TargetFolio = clone.Folio,
                ClonedByUser = actor,
                ClonedAtUtc = nowUtc,
                TargetScheduledLoadingDateUtc = clone.ScheduledLoadingDateUtc,
                Status = "Exitoso",
                Notes = $"Clonación masiva ({batchToken}) con Booking {clone.BookingReference}.",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            });
        }

        await _context.SaveChangesAsync(ct);

        return Result<List<ClonedFreightOrderRowLegacyDto>>.Success(
            createdClones.Select(MapClonedOrderRow).ToList());
    }

    public async Task<Result<List<ClonedFreightOrderRowLegacyDto>>> SearchClonedOrdersAsync(
        ClonedOrderSearchFilterLegacyRequest filter,
        CancellationToken ct = default)
    {
        var val = await new ClonedOrderSearchFilterLegacyRequestValidator().ValidateAsync(filter, ct);
        if (!val.IsValid)
            return Result<List<ClonedFreightOrderRowLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var query = _context.CustomerFreightOrders
            .AsNoTracking()
            .Where(o => !o.IsDeleted && o.CompanyId == filter.CompanyId && o.OriginalClonedOrderId != null);

        if (filter.SourceOrderId is > 0)
            query = query.Where(o => o.OriginalClonedOrderId == filter.SourceOrderId.Value);

        if (!string.IsNullOrWhiteSpace(filter.BookingFilter))
        {
            var bookingTerm = filter.BookingFilter.Trim().ToLowerInvariant();
            query = query.Where(o => o.BookingReference.ToLower().Contains(bookingTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.ContainerFilter))
        {
            var containerTerm = filter.ContainerFilter.Trim().ToLowerInvariant();
            query = query.Where(o => o.ContainerNumber.ToLower().Contains(containerTerm));
        }

        var rows = await query.OrderByDescending(o => o.Id).ToListAsync(ct);
        return Result<List<ClonedFreightOrderRowLegacyDto>>.Success(rows.Select(MapClonedOrderRow).ToList());
    }

    public async Task<Result<ClonedFreightOrderRowLegacyDto>> UpdateClonedOrderBookingAndContainerAsync(
        UpdateClonedOrderBookingContainerLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpdateClonedOrderBookingContainerLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ClonedFreightOrderRowLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var clonedOrder = await _context.CustomerFreightOrders
            .FirstOrDefaultAsync(o => !o.IsDeleted && o.CompanyId == request.CompanyId && o.Id == request.ClonedOrderId, ct);

        if (clonedOrder == null)
            return Result<ClonedFreightOrderRowLegacyDto>.Failure("Pedido clonado no encontrado.", "NOT_FOUND");

        clonedOrder.BookingReference = request.BookingReference.Trim();
        clonedOrder.ContainerNumber = request.ContainerNumber.Trim().ToUpperInvariant();
        clonedOrder.UpdatedAtUtc = DateTime.UtcNow;
        clonedOrder.UpdatedBy = request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<ClonedFreightOrderRowLegacyDto>.Success(MapClonedOrderRow(clonedOrder));
    }

    private async Task<int> ResolveCompanyOrderCloneLimitAsync(int companyId, CancellationToken ct)
    {
        var setting = await _context.CompanyParameterSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(p => !p.IsDeleted && p.CompanyId == companyId && p.ParameterKey == "CANTIDAD_PEDIDO_CLONAR", ct);

        if (setting != null && int.TryParse(setting.ParameterValue?.Trim(), out var configured) && configured > 0)
            return configured;

        return 10;
    }

    private static void CopyOrderProductsAndCharges(CustomerFreightOrder sourceOrder, CustomerFreightOrder targetOrder, string actor)
    {
        foreach (var p in sourceOrder.Products.Where(p => !p.IsDeleted))
        {
            targetOrder.Products.Add(new FreightOrderItemProduct
            {
                SatProductServiceCode = p.SatProductServiceCode,
                Description = p.Description,
                Quantity = p.Quantity,
                UnitOfMeasure = p.UnitOfMeasure,
                SatUnitCode = p.SatUnitCode,
                WeightKg = p.WeightKg,
                VolumeM3 = p.VolumeM3,
                PackagingType = p.PackagingType,
                SatPackagingCode = p.SatPackagingCode,
                IsHazardousMaterial = p.IsHazardousMaterial,
                HazMatCode = p.HazMatCode,
                CustomsPedimentoNumber = p.CustomsPedimentoNumber,
                EstimatedValueMxn = p.EstimatedValueMxn,
                Notes = p.Notes,
                CreatedBy = actor
            });
        }

        foreach (var c in sourceOrder.Charges.Where(c => !c.IsDeleted))
        {
            targetOrder.Charges.Add(new FreightOrderCommercialCharge
            {
                ConceptCode = c.ConceptCode,
                ConceptDescription = c.ConceptDescription,
                Subtotal = c.Subtotal,
                VatPercentage = c.VatPercentage,
                VatAmount = c.VatAmount,
                VatRetentionPercentage = c.VatRetentionPercentage,
                VatRetentionAmount = c.VatRetentionAmount,
                TotalAmount = c.TotalAmount,
                Currency = c.Currency,
                BillableToCustomer = c.BillableToCustomer
            });
        }
    }

    private static ClonedFreightOrderRowLegacyDto MapClonedOrderRow(CustomerFreightOrder o)
        => new(
            o.Id,
            o.CompanyId,
            o.OriginalClonedOrderId,
            o.Folio,
            o.CustomerName,
            o.BookingReference,
            o.ContainerNumber,
            o.Status.ToString(),
            o.ScheduledLoadingDateUtc,
            o.CloningToken);
}
