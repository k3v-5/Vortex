using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ShippingOrderService
{
    public async Task<Result<ShippingOrderDto>> CreateOrderAsync(CreateShippingOrderRequest request, string username, CancellationToken ct = default)
    {
        try
        {
            var validation = await _createOrderValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Result<ShippingOrderDto>.Failure(errors);
            }

            var nextSequence = await _context.CustomerShippingOrders
                .CountAsync(o => o.CompanyId == CurrentCompanyId, ct) + 1;
            var folio = $"ORD-{CurrentCompanyId:D2}-{DateTime.UtcNow:yyyyMM}-{nextSequence:D4}";

            var order = new CustomerShippingOrder
            {
                Folio = folio,
                CustomerId = request.CustomerId,
                CustomerName = request.CustomerName,
                CommercialAgreementId = request.CommercialAgreementId,
                AgreementFolio = request.AgreementFolio ?? string.Empty,
                OriginLocationId = request.OriginLocationId,
                OriginLocationName = request.OriginLocationName,
                DestinationLocationId = request.DestinationLocationId,
                DestinationLocationName = request.DestinationLocationName,
                RouteId = request.RouteId,
                RouteDescription = request.RouteDescription,
                OrderDate = DateTime.UtcNow,
                ScheduledLoadingDate = request.ScheduledLoadingDate,
                ScheduledDeliveryDate = request.ScheduledDeliveryDate,
                TotalWeightKg = request.TotalWeightKg,
                TotalVolumeM3 = request.TotalVolumeM3,
                TotalDeclaredValue = request.TotalDeclaredValue,
                Currency = request.Currency,
                CargoClassification = request.CargoClassification,
                IsFullLoad = request.IsFullLoad,
                PalletCount = request.PalletCount,
                BoxCount = request.BoxCount,
                BookingReference = request.BookingReference ?? string.Empty,
                ContainerNumber = request.ContainerNumber ?? string.Empty,
                SealNumbers = request.SealNumbers ?? string.Empty,
                ClientInternalFolio = request.ClientInternalFolio ?? string.Empty,
                PurchaseOrderNumber = request.PurchaseOrderNumber ?? string.Empty,
                SpecialTransportConditions = request.SpecialTransportConditions ?? string.Empty,
                Status = "PendingAssignment",
                IsBillable = true,
                FreightRateAmount = request.FreightRateAmount,
                ManeuversAmount = request.ManeuversAmount,
                OtherChargesAmount = request.OtherChargesAmount,
                FreightRateUsd = request.FreightRateUsd,
                ManeuversUsd = request.ManeuversUsd,
                OtherChargesUsd = request.OtherChargesUsd,
                RequiresUsaCommercialInvoice = request.RequiresUsaCommercialInvoice,
                UsaCommercialInvoiceFolio = request.UsaCommercialInvoiceFolio,
                IsHeavyMachinery = request.IsHeavyMachinery,
                CompanyId = CurrentCompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = username
            };

            var itemsList = new List<ShippingOrderCargoItem>();
            if (request.InitialCargoItems != null && request.InitialCargoItems.Count > 0)
            {
                foreach (var itemReq in request.InitialCargoItems)
                {
                    itemsList.Add(new ShippingOrderCargoItem
                    {
                        ProductName = itemReq.ProductName,
                        Quantity = itemReq.Quantity,
                        UnitOfMeasure = itemReq.UnitOfMeasure,
                        WeightKg = itemReq.WeightKg,
                        DeclaredValue = itemReq.DeclaredValue,
                        SatProductServiceCode = itemReq.SatProductServiceCode,
                        SatPackagingCode = itemReq.SatPackagingCode,
                        SatUnitCode = itemReq.SatUnitCode,
                        PackagingDescription = itemReq.PackagingDescription,
                        IsHazardousMaterial = itemReq.IsHazardousMaterial,
                        HazardousMaterialCode = itemReq.HazardousMaterialCode,
                        TariffFraction = itemReq.TariffFraction,
                        CustomsPedimento = itemReq.CustomsPedimento,
                        IsCofeprisRegulated = itemReq.IsCofeprisRegulated,
                        CofeprisSector = itemReq.CofeprisSector,
                        ActiveIngredientName = itemReq.ActiveIngredientName,
                        SanitaryRegistrationNumber = itemReq.SanitaryRegistrationNumber,
                        CompanyId = CurrentCompanyId,
                        CreatedAtUtc = DateTime.UtcNow,
                        CreatedBy = username
                    });
                }
            }

            var policyValidation = Policy.ValidateOrderCreation(order, itemsList);
            if (!policyValidation.IsValid)
            {
                return Result<ShippingOrderDto>.Failure(policyValidation.Message);
            }

            foreach (var item in itemsList)
            {
                order.CargoItems.Add(item);
            }

            if (request.IsHeavyMachinery && request.MachinerySpec != null)
            {
                order.MachinerySpec = new ShippingOrderMachinerySpec
                {
                    MachineryType = request.MachinerySpec.MachineryType,
                    Brand = request.MachinerySpec.Brand,
                    Model = request.MachinerySpec.Model,
                    SerialNumber = request.MachinerySpec.SerialNumber,
                    OperatingWeightTons = request.MachinerySpec.OperatingWeightTons,
                    LengthMeters = request.MachinerySpec.LengthMeters,
                    WidthMeters = request.MachinerySpec.WidthMeters,
                    HeightMeters = request.MachinerySpec.HeightMeters,
                    RequiresOverweightPermit = request.MachinerySpec.RequiresOverweightPermit,
                    OverweightPermitFolio = request.MachinerySpec.OverweightPermitFolio,
                    RequiresEscortVehicle = request.MachinerySpec.RequiresEscortVehicle,
                    EscortFolio = request.MachinerySpec.EscortFolio,
                    SpecialTiedownRequirements = request.MachinerySpec.SpecialTiedownRequirements,
                    CompanyId = CurrentCompanyId,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = username
                };
            }

            order.DispatchDigitalSealSha256 = Policy.GenerateDispatchDigitalSeal(order, null);

            _context.CustomerShippingOrders.Add(order);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Pedido {Folio} creado exitosamente para Empresa {CompanyId}", order.Folio, CurrentCompanyId);
            return Result<ShippingOrderDto>.Success(MapToDto(order));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear pedido para Empresa {CompanyId}", CurrentCompanyId);
            return Result<ShippingOrderDto>.Failure($"Error al crear pedido: {ex.Message}");
        }
    }

    public async Task<Result<ShippingOrderDto>> UpdateOrderAsync(int id, UpdateShippingOrderRequest request, string username, CancellationToken ct = default)
    {
        try
        {
            var validation = await _updateOrderValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Result<ShippingOrderDto>.Failure(errors);
            }

            var order = await _context.CustomerShippingOrders
                .Include(o => o.CargoItems.Where(c => !c.IsDeleted))
                .Include(o => o.VehicleAssignments.Where(v => !v.IsDeleted))
                .Include(o => o.DocumentAttachments.Where(d => !d.IsDeleted))
                .Include(o => o.EdiTransactions.Where(t => !t.IsDeleted))
                .Include(o => o.MachinerySpec)
                .FirstOrDefaultAsync(o => o.Id == id && o.CompanyId == CurrentCompanyId && !o.IsDeleted, ct);

            if (order == null)
                return Result<ShippingOrderDto>.Failure($"Pedido {id} no encontrado.");

            order.OriginLocationName = request.OriginLocationName;
            order.DestinationLocationName = request.DestinationLocationName;
            order.RouteDescription = request.RouteDescription;
            order.ScheduledLoadingDate = request.ScheduledLoadingDate;
            order.ScheduledDeliveryDate = request.ScheduledDeliveryDate;
            order.TotalWeightKg = request.TotalWeightKg;
            order.TotalVolumeM3 = request.TotalVolumeM3;
            order.TotalDeclaredValue = request.TotalDeclaredValue;
            order.CargoClassification = request.CargoClassification;
            order.IsFullLoad = request.IsFullLoad;
            order.PalletCount = request.PalletCount;
            order.BoxCount = request.BoxCount;
            order.BookingReference = request.BookingReference ?? string.Empty;
            order.ContainerNumber = request.ContainerNumber ?? string.Empty;
            order.SealNumbers = request.SealNumbers ?? string.Empty;
            order.ClientInternalFolio = request.ClientInternalFolio ?? string.Empty;
            order.PurchaseOrderNumber = request.PurchaseOrderNumber ?? string.Empty;
            order.SpecialTransportConditions = request.SpecialTransportConditions ?? string.Empty;
            order.FreightRateAmount = request.FreightRateAmount;
            order.ManeuversAmount = request.ManeuversAmount;
            order.OtherChargesAmount = request.OtherChargesAmount;
            order.FreightRateUsd = request.FreightRateUsd;
            order.ManeuversUsd = request.ManeuversUsd;
            order.OtherChargesUsd = request.OtherChargesUsd;
            order.RequiresUsaCommercialInvoice = request.RequiresUsaCommercialInvoice;
            order.UsaCommercialInvoiceFolio = request.UsaCommercialInvoiceFolio;
            order.Status = request.Status;
            order.UpdatedAtUtc = DateTime.UtcNow;
            order.UpdatedBy = username;

            var activeAssignment = order.VehicleAssignments.FirstOrDefault(v => v.Status == "Assigned" || v.Status == "Confirmed");
            order.DispatchDigitalSealSha256 = Policy.GenerateDispatchDigitalSeal(order, activeAssignment);

            await _context.SaveChangesAsync(ct);
            return Result<ShippingOrderDto>.Success(MapToDto(order));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar pedido ID {Id}", id);
            return Result<ShippingOrderDto>.Failure($"Error al actualizar pedido: {ex.Message}");
        }
    }

    public async Task<Result<bool>> DeleteOrderAsync(int id, string username, CancellationToken ct = default)
    {
        try
        {
            var order = await _context.CustomerShippingOrders
                .FirstOrDefaultAsync(o => o.Id == id && o.CompanyId == CurrentCompanyId && !o.IsDeleted, ct);

            if (order == null)
                return Result<bool>.Failure($"Pedido {id} no encontrado.");

            if (order.Status == "InTransit" || order.Status == "Delivered" || order.Status == "Billed")
            {
                return Result<bool>.Failure($"No se puede eliminar un pedido en estado '{order.Status}'.");
            }

            order.IsDeleted = true;
            order.DeletedAtUtc = DateTime.UtcNow;
            order.DeletedBy = username;
            order.Status = "Cancelled";

            await _context.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar pedido ID {Id}", id);
            return Result<bool>.Failure($"Error al eliminar pedido: {ex.Message}");
        }
    }

    public async Task<Result<ShippingOrderDto>> IngestEdi204TenderAsync(IngestEdi204Request request, string username, CancellationToken ct = default)
    {
        try
        {
            var validation = await _edi204Validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Result<ShippingOrderDto>.Failure(errors);
            }

            var nextSeq = await _context.CustomerShippingOrders.CountAsync(o => o.CompanyId == CurrentCompanyId, ct) + 1;
            var folio = $"EDI204-{CurrentCompanyId:D2}-{DateTime.UtcNow:yyyyMM}-{nextSeq:D4}";

            var order = new CustomerShippingOrder
            {
                Folio = folio,
                CustomerId = 1,
                CustomerName = request.CustomerName,
                OriginLocationName = request.OriginLocation,
                DestinationLocationName = request.DestinationLocation,
                ScheduledLoadingDate = request.ScheduledLoadingDate,
                ScheduledDeliveryDate = request.ScheduledDeliveryDate,
                TotalWeightKg = request.TotalWeightKg,
                BookingReference = request.BookingReference ?? string.Empty,
                ContainerNumber = request.ContainerNumber ?? string.Empty,
                Status = "PendingAssignment",
                IsExternalEdi = true,
                EdiTransactionType = "EDI_204",
                ExternalPartnerEdiId = request.PartnerCode,
                ExternalSystemFolio = request.ControlNumber,
                CargoClassification = "General",
                Currency = "MXN",
                CompanyId = CurrentCompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = $"EDI:{request.PartnerCode}"
            };

            var ediLog = new ShippingOrderEdiIntegration
            {
                TransactionSetId = "204",
                Direction = "Inbound",
                PartnerCode = request.PartnerCode,
                ControlNumber = request.ControlNumber,
                TransmissionTimestampUtc = DateTime.UtcNow,
                RawEdiPayload = request.RawEdiPayload,
                Status = "Processed",
                AcknowledgementCode = "A",
                CompanyId = CurrentCompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = username
            };

            order.EdiTransactions.Add(ediLog);
            order.DispatchDigitalSealSha256 = Policy.GenerateDispatchDigitalSeal(order, null);

            _context.CustomerShippingOrders.Add(order);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Tender EDI 204 procesado e insertado como pedido {Folio}", order.Folio);
            return Result<ShippingOrderDto>.Success(MapToDto(order));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al procesar tender EDI 204");
            return Result<ShippingOrderDto>.Failure($"Error al procesar tender EDI 204: {ex.Message}");
        }
    }

    public async Task<Result<ShippingOrderDto>> RespondEdi990Async(int orderId, RespondEdi990Request request, string username, CancellationToken ct = default)
    {
        try
        {
            var order = await _context.CustomerShippingOrders
                .Include(o => o.CargoItems.Where(c => !c.IsDeleted))
                .Include(o => o.VehicleAssignments.Where(v => !v.IsDeleted))
                .Include(o => o.DocumentAttachments.Where(d => !d.IsDeleted))
                .Include(o => o.EdiTransactions.Where(t => !t.IsDeleted))
                .Include(o => o.MachinerySpec)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.CompanyId == CurrentCompanyId && !o.IsDeleted, ct);

            if (order == null)
                return Result<ShippingOrderDto>.Failure($"Pedido {orderId} no encontrado.");

            var code = request.AcknowledgementCode.ToUpper() == "A" ? "A" : "D";
            var raw990 = $"ISA*00* *00* *ZZ*{order.ExternalPartnerEdiId}*ZZ*VORTEX*...GS*RO*...ST*990*0001~B1*{order.Folio}*{code}*...SE*04*0001~GE*1~IEA*1~";

            var edi990 = new ShippingOrderEdiIntegration
            {
                ShippingOrderId = orderId,
                TransactionSetId = "990",
                Direction = "Outbound",
                PartnerCode = order.ExternalPartnerEdiId ?? "EXTERNAL_PARTNER",
                ControlNumber = $"990-{DateTime.UtcNow:yyyyMMddHHmmss}",
                TransmissionTimestampUtc = DateTime.UtcNow,
                RawEdiPayload = raw990,
                Status = "Acknowledged",
                AcknowledgementCode = code,
                ErrorMessage = request.ReasonNotes,
                CompanyId = CurrentCompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = username
            };

            order.EdiTransactions.Add(edi990);
            if (code == "D")
            {
                order.Status = "Cancelled";
            }

            await _context.SaveChangesAsync(ct);
            return Result<ShippingOrderDto>.Success(MapToDto(order));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al emitir respuesta EDI 990 para pedido {OrderId}", orderId);
            return Result<ShippingOrderDto>.Failure($"Error al emitir respuesta EDI 990: {ex.Message}");
        }
    }
}
