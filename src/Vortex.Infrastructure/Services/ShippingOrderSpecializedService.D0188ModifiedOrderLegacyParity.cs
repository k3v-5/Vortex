using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ShippingOrderSpecializedService
{
    public async Task<Result<ModifiedShippingOrderDetailLegacyDto>> GetModifiedOrderByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<ModifiedShippingOrderDetailLegacyDto>.Failure("Empresa requerida.");
        }

        var order = await _dbContext.CustomerShippingOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id && o.CompanyId == companyId && !o.IsDeleted, ct);

        if (order == null)
        {
            return Result<ModifiedShippingOrderDetailLegacyDto>.Failure("Orden de servicio no encontrada.");
        }

        return Result<ModifiedShippingOrderDetailLegacyDto>.Success(
            await BuildModifiedOrderDetailDtoAsync(companyId, order, ct));
    }

    public async Task<Result<bool>> VerifyModifiedOrderLockedInAssignmentsLegacyAsync(
        int companyId,
        int shippingOrderId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<bool>.Failure("Empresa requerida.");
        }

        var isLocked = await IsOrderLockedInAssignmentsAsync(companyId, shippingOrderId, ct);
        return Result<bool>.Success(isLocked);
    }

    public async Task<Result<(string Message, ModifiedShippingOrderDetailLegacyDto Data)>> SaveModifiedOrderLegacyAsync(
        SaveModifiedShippingOrderLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<(string, ModifiedShippingOrderDetailLegacyDto)>.Failure("Empresa requerida.");
        }

        if ((request.CommercialAgreementId ?? 0) <= 0)
        {
            return Result<(string, ModifiedShippingOrderDetailLegacyDto)>.Failure(
                "Para guardar, es necesario seleccionar un Convenio de Venta");
        }

        if (string.IsNullOrWhiteSpace(request.OriginLocationName) ||
            string.IsNullOrWhiteSpace(request.DestinationLocationName))
        {
            return Result<(string, ModifiedShippingOrderDetailLegacyDto)>.Failure(
                "Ocurrio un error: el origen y destino son obligatorios.");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var editingId = request.Id ?? 0;

        CustomerShippingOrder? order;
        if (editingId > 0)
        {
            order = await _dbContext.CustomerShippingOrders
                .FirstOrDefaultAsync(o => o.Id == editingId && o.CompanyId == request.CompanyId && !o.IsDeleted, ct);
            if (order == null)
            {
                return Result<(string, ModifiedShippingOrderDetailLegacyDto)>.Failure("Orden de servicio no encontrada.");
            }

            if (order.CommercialAgreementId != request.CommercialAgreementId &&
                await IsOrderLockedInAssignmentsAsync(request.CompanyId, order.Id, ct))
            {
                return Result<(string, ModifiedShippingOrderDetailLegacyDto)>.Failure(
                    "El pedido ya cuenta con asignaciones generadas y no se puede modificar el convenio.");
            }

            order.UpdatedBy = actor;
            order.UpdatedAtUtc = DateTime.UtcNow;
        }
        else
        {
            order = new CustomerShippingOrder
            {
                CompanyId = request.CompanyId,
                Folio = $"OS-{request.CompanyId}-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
                Status = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.CustomerShippingOrders.Add(order);
        }

        order.CustomerId = request.CustomerId;
        order.CustomerName = request.CustomerName?.Trim() ?? string.Empty;
        order.CommercialAgreementId = request.CommercialAgreementId;
        order.AgreementFolio = request.AgreementFolio?.Trim() ?? string.Empty;
        order.OriginLocationName = request.OriginLocationName.Trim();
        order.DestinationLocationName = request.DestinationLocationName.Trim();
        order.RouteId = request.RouteId;
        order.RouteDescription = request.RouteDescription?.Trim() ?? string.Empty;
        order.ScheduledLoadingDate = request.ScheduledLoadingDate == default ? DateTime.UtcNow : request.ScheduledLoadingDate;
        order.ScheduledDeliveryDate = request.ScheduledDeliveryDate == default ? DateTime.UtcNow.AddDays(1) : request.ScheduledDeliveryDate;
        order.TotalWeightKg = request.TotalWeightKg;
        order.TotalVolumeM3 = request.TotalVolumeM3;
        order.TotalDeclaredValue = request.TotalDeclaredValue;
        order.Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant();
        order.CargoClassification = string.IsNullOrWhiteSpace(request.CargoClassification) ? "General" : request.CargoClassification.Trim();
        order.IsFullLoad = request.IsFullLoad;
        order.PalletCount = request.PalletCount;
        order.BoxCount = request.BoxCount;
        order.BookingReference = request.BookingReference?.Trim() ?? string.Empty;
        order.ContainerNumber = request.ContainerNumber?.Trim() ?? string.Empty;
        order.SealNumbers = request.SealNumbers?.Trim() ?? string.Empty;
        order.ClientInternalFolio = request.ClientInternalFolio?.Trim() ?? string.Empty;
        order.PurchaseOrderNumber = request.PurchaseOrderNumber?.Trim() ?? string.Empty;
        order.SpecialTransportConditions = request.SpecialTransportConditions?.Trim() ?? string.Empty;
        order.FreightRateAmount = request.FreightRateAmount;
        order.ManeuversAmount = request.ManeuversAmount;
        order.OtherChargesAmount = request.OtherChargesAmount;
        order.FreightRateUsd = request.FreightRateUsd;
        order.ManeuversUsd = request.ManeuversUsd;
        order.OtherChargesUsd = request.OtherChargesUsd;
        order.RequiresUsaCommercialInvoice = request.RequiresUsaCommercialInvoice;
        order.UsaCommercialInvoiceFolio = request.UsaCommercialInvoiceFolio?.Trim();

        await _dbContext.SaveChangesAsync(ct);

        var meta = await _dbContext.ShippingOrderModificationMetadatas
            .FirstOrDefaultAsync(m => m.ShippingOrderId == order.Id && m.CompanyId == request.CompanyId && !m.IsDeleted, ct);

        if (meta == null)
        {
            meta = new ShippingOrderModificationMetadata
            {
                CompanyId = request.CompanyId,
                ShippingOrderId = order.Id,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.ShippingOrderModificationMetadatas.Add(meta);
        }
        else
        {
            meta.UpdatedBy = actor;
            meta.UpdatedAtUtc = DateTime.UtcNow;
        }

        meta.BusinessUnitCode = request.BusinessUnitCode?.Trim() ?? string.Empty;
        meta.TripType = request.TripType?.Trim() ?? string.Empty;
        meta.ContainerSizeCode = request.ContainerSizeCode?.Trim() ?? string.Empty;
        meta.WeightUnitCode = string.IsNullOrWhiteSpace(request.WeightUnitCode) ? "KGM" : request.WeightUnitCode.Trim();
        meta.MeasureUnitCode = string.IsNullOrWhiteSpace(request.MeasureUnitCode) ? "KGM" : request.MeasureUnitCode.Trim();
        meta.OriginFacilityCode = request.OriginFacilityCode?.Trim() ?? string.Empty;
        meta.DestinationFacilityCode = request.DestinationFacilityCode?.Trim() ?? string.Empty;
        meta.TransportMode = string.IsNullOrWhiteSpace(request.TransportMode) ? "TERRESTRE" : request.TransportMode.Trim();
        meta.RequiresAppointment = request.RequiresAppointment;
        meta.ModificationNotes = request.ModificationNotes?.Trim() ?? string.Empty;
        meta.LastModifiedAction = editingId > 0 ? "UPDATE" : "INSERT";

        await _dbContext.SaveChangesAsync(ct);

        var dto = await BuildModifiedOrderDetailDtoAsync(request.CompanyId, order, ct);
        return Result<(string, ModifiedShippingOrderDetailLegacyDto)>.Success(
            ($"{order.Id}|Orden de servicio actualizada correctamente.", dto));
    }

    public async Task<Result<string>> ClearConventionFromModifiedOrderLegacyAsync(
        int companyId,
        int shippingOrderId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
        {
            return Result<string>.Failure("Empresa requerida.");
        }

        var order = await _dbContext.CustomerShippingOrders
            .FirstOrDefaultAsync(o => o.Id == shippingOrderId && o.CompanyId == companyId && !o.IsDeleted, ct);

        if (order == null)
        {
            return Result<string>.Failure("Orden de servicio no encontrada.");
        }

        if (order.Status.Contains("CANCEL", StringComparison.OrdinalIgnoreCase))
        {
            return Result<string>.Failure("No se pueden eliminar datos del convenio en una orden inactiva.");
        }

        if (await IsOrderLockedInAssignmentsAsync(companyId, shippingOrderId, ct))
        {
            return Result<string>.Failure("El pedido ya cuenta con asignaciones generadas y no se puede eliminar el convenio.");
        }

        order.CommercialAgreementId = null;
        order.AgreementFolio = string.Empty;
        order.OriginLocationId = null;
        order.OriginLocationName = string.Empty;
        order.DestinationLocationId = null;
        order.DestinationLocationName = string.Empty;
        order.RouteId = null;
        order.RouteDescription = string.Empty;
        order.FreightRateAmount = 0m;
        order.ManeuversAmount = 0m;
        order.OtherChargesAmount = 0m;
        order.FreightRateUsd = 0m;
        order.ManeuversUsd = 0m;
        order.OtherChargesUsd = 0m;
        order.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        order.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("ACTIVO");
    }

    private Task<bool> IsOrderLockedInAssignmentsAsync(int companyId, int shippingOrderId, CancellationToken ct) =>
        _dbContext.ShippingOrderVehicleAssignments
            .AnyAsync(a => a.ShippingOrderId == shippingOrderId && a.CompanyId == companyId && !a.IsDeleted, ct);

    private async Task<ModifiedShippingOrderDetailLegacyDto> BuildModifiedOrderDetailDtoAsync(
        int companyId,
        CustomerShippingOrder o,
        CancellationToken ct)
    {
        var locked = await IsOrderLockedInAssignmentsAsync(companyId, o.Id, ct);
        var meta = await _dbContext.ShippingOrderModificationMetadatas
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.ShippingOrderId == o.Id && m.CompanyId == companyId && !m.IsDeleted, ct);
        var cargo = (await ListModifiedOrderCargoProductsLegacyAsync(companyId, o.Id, ct)).Value ?? [];
        var equip = (await ListModifiedOrderRequiredEquipmentLegacyAsync(companyId, o.Id, ct)).Value ?? [];
        var docs = (await ListModifiedOrderAttachmentsLegacyAsync(companyId, o.Id, ct)).Value ?? [];

        return new ModifiedShippingOrderDetailLegacyDto(
            o.Id, o.CompanyId, o.Folio, o.CustomerId, o.CustomerName,
            o.CommercialAgreementId, o.AgreementFolio, o.OriginLocationName, o.DestinationLocationName,
            o.RouteId, o.RouteDescription, o.ScheduledLoadingDate, o.ScheduledDeliveryDate,
            o.TotalWeightKg, o.TotalVolumeM3, o.TotalDeclaredValue, o.Currency,
            o.CargoClassification, o.IsFullLoad, o.PalletCount, o.BoxCount,
            o.BookingReference, o.ContainerNumber, o.SealNumbers, o.ClientInternalFolio,
            o.PurchaseOrderNumber, o.SpecialTransportConditions,
            o.FreightRateAmount, o.ManeuversAmount, o.OtherChargesAmount,
            o.FreightRateUsd, o.ManeuversUsd, o.OtherChargesUsd,
            o.RequiresUsaCommercialInvoice, o.UsaCommercialInvoiceFolio,
            o.Status, locked,
            meta?.BusinessUnitCode ?? string.Empty,
            meta?.TripType ?? string.Empty,
            meta?.ContainerSizeCode ?? string.Empty,
            meta?.WeightUnitCode ?? "KGM",
            meta?.MeasureUnitCode ?? "KGM",
            meta?.OriginFacilityCode ?? string.Empty,
            meta?.DestinationFacilityCode ?? string.Empty,
            meta?.TransportMode ?? "TERRESTRE",
            meta?.RequiresAppointment ?? false,
            meta?.ModificationNotes ?? string.Empty,
            cargo, equip, docs);
    }
}
