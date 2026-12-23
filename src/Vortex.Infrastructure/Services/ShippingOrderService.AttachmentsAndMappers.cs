using System;
using System.Collections.Generic;
using System.IO;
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
    public async Task<Result<DocumentAttachmentDto>> UploadDocumentAttachmentAsync(int orderId, UploadDocumentAttachmentRequest request, string username, CancellationToken ct = default)
    {
        try
        {
            var validation = await _uploadDocumentValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Result<DocumentAttachmentDto>.Failure(errors);
            }

            var order = await _context.CustomerShippingOrders
                .FirstOrDefaultAsync(o => o.Id == orderId && o.CompanyId == CurrentCompanyId && !o.IsDeleted, ct);

            if (order == null)
                return Result<DocumentAttachmentDto>.Failure($"Pedido {orderId} no encontrado.");

            var fileBytes = Convert.FromBase64String(request.FileContentBase64);
                        var hashSha256 = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(fileBytes);

            var ext = Path.GetExtension(request.OriginalFileName);
            var safeFileName = $"DOC_{order.Folio}_{request.DocumentCategory}_{DateTime.UtcNow:yyyyMMddHHmmss}{ext}";

            var doc = new ShippingOrderDocumentAttachment
            {
                ShippingOrderId = orderId,
                DocumentCategory = request.DocumentCategory,
                FileName = safeFileName,
                OriginalFileName = request.OriginalFileName,
                FileExtension = ext,
                FileSizeBytes = fileBytes.Length,
                StoragePath = $"/attachments/shipping_orders/{CurrentCompanyId}/{orderId}/{safeFileName}",
                ContentType = request.ContentType,
                DigitalSignatureSha256 = hashSha256,
                Description = request.Description,
                CompanyId = CurrentCompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = username
            };

            _context.ShippingOrderDocumentAttachments.Add(doc);

            if (request.DocumentCategory == "UsaCommercialInvoice")
            {
                order.RequiresUsaCommercialInvoice = true;
                if (string.IsNullOrWhiteSpace(order.UsaCommercialInvoiceFolio))
                {
                    order.UsaCommercialInvoiceFolio = Path.GetFileNameWithoutExtension(request.OriginalFileName);
                    order.UsaCommercialInvoiceDate = DateTime.UtcNow;
                }
            }

            await _context.SaveChangesAsync(ct);
            return Result<DocumentAttachmentDto>.Success(new DocumentAttachmentDto(
                doc.Id,
                doc.ShippingOrderId,
                doc.DocumentCategory,
                doc.FileName,
                doc.OriginalFileName,
                doc.FileExtension,
                doc.FileSizeBytes,
                doc.StoragePath,
                doc.ContentType,
                doc.DigitalSignatureSha256,
                doc.Description,
                doc.CreatedAtUtc,
                doc.CreatedBy
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al adjuntar archivo al pedido {OrderId}", orderId);
            return Result<DocumentAttachmentDto>.Failure($"Error al adjuntar archivo: {ex.Message}");
        }
    }

    public async Task<Result<bool>> DeleteDocumentAttachmentAsync(int orderId, int attachmentId, string username, CancellationToken ct = default)
    {
        try
        {
            var doc = await _context.ShippingOrderDocumentAttachments
                .FirstOrDefaultAsync(d => d.Id == attachmentId && d.ShippingOrderId == orderId && d.CompanyId == CurrentCompanyId && !d.IsDeleted, ct);

            if (doc == null)
                return Result<bool>.Failure($"Archivo adjunto con ID {attachmentId} no encontrado.");

            doc.IsDeleted = true;
            doc.DeletedAtUtc = DateTime.UtcNow;
            doc.DeletedBy = username;

            await _context.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar archivo adjunto {AttachmentId}", attachmentId);
            return Result<bool>.Failure($"Error al eliminar archivo adjunto: {ex.Message}");
        }
    }

    public async Task<Result<ShippingOrderDto>> LinkUsaCommercialInvoiceAsync(int orderId, string invoiceFolio, DateTime invoiceDate, string username, CancellationToken ct = default)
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

            order.RequiresUsaCommercialInvoice = true;
            order.UsaCommercialInvoiceFolio = invoiceFolio;
            order.UsaCommercialInvoiceDate = invoiceDate;
            order.UpdatedAtUtc = DateTime.UtcNow;
            order.UpdatedBy = username;

            var activeAsg = order.VehicleAssignments.FirstOrDefault(v => v.Status == "Assigned");
            order.DispatchDigitalSealSha256 = Policy.GenerateDispatchDigitalSeal(order, activeAsg);

            await _context.SaveChangesAsync(ct);
            return Result<ShippingOrderDto>.Success(MapToDto(order));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al vincular factura comercial USA al pedido {OrderId}", orderId);
            return Result<ShippingOrderDto>.Failure($"Error al vincular factura USA: {ex.Message}");
        }
    }

    private static ShippingOrderListDto MapToListDto(CustomerShippingOrder o)
    {
        var activeAsg = o.VehicleAssignments?.FirstOrDefault(v => v.Status == "Assigned" || v.Status == "Confirmed");
        return new ShippingOrderListDto(
            o.Id,
            o.Folio,
            o.CustomerId,
            o.CustomerName,
            o.RouteDescription,
            o.ScheduledLoadingDate,
            o.ScheduledDeliveryDate,
            o.TotalWeightKg,
            o.CargoClassification,
            o.IsFullLoad,
            o.Status,
            o.BookingReference,
            o.ContainerNumber,
            activeAsg?.TractorEconomicNumber ?? "SIN ASIGNAR",
            activeAsg?.TrailerEconomicNumber ?? "SIN ASIGNAR",
            activeAsg?.DriverFullName ?? "SIN ASIGNAR",
            o.RequiresUsaCommercialInvoice,
            o.UsaCommercialInvoiceFolio,
            o.IsExternalEdi,
            !string.IsNullOrWhiteSpace(o.DispatchDigitalSealSha256),
            o.CompanyId
        );
    }

    private static ShippingOrderDto MapToDto(CustomerShippingOrder o)
    {
        var cargoItems = o.CargoItems?.Select(c => new CargoItemDto(
            c.Id,
            c.ShippingOrderId,
            c.ProductName,
            c.Quantity,
            c.UnitOfMeasure,
            c.WeightKg,
            c.DeclaredValue,
            c.SatProductServiceCode,
            c.SatPackagingCode,
            c.SatUnitCode,
            c.PackagingDescription,
            c.IsHazardousMaterial,
            c.HazardousMaterialCode,
            c.PackagingMaterialDescription,
            c.TariffFraction,
            c.CustomsPedimento,
            c.ForeignTradeUuid,
            c.TrackingGuideNumber,
            c.IsCofeprisRegulated,
            c.CofeprisSector,
            c.ActiveIngredientName,
            c.ChemicalName,
            c.GenericProductName,
            c.DistinctiveBrandName,
            c.ManufacturerName,
            c.ExpirationDate,
            c.DrugBatchNumber,
            c.PharmaceuticalForm,
            c.SanitaryRegistrationNumber,
            c.ImportPermitNumber
        )).ToList() ?? new List<CargoItemDto>();

        var vehicleAssignments = o.VehicleAssignments?.Select(v => new VehicleAssignmentDto(
            v.Id,
            v.ShippingOrderId,
            v.AssignmentOrderId,
            v.AssignmentFolio,
            v.TractorUnitId,
            v.TractorEconomicNumber,
            v.TractorPlateNumber,
            v.TractorHasActiveGps,
            v.TractorIsCtpatCertified,
            v.TrailerUnitId,
            v.TrailerEconomicNumber,
            v.TrailerPlateNumber,
            v.TrailerType,
            v.TrailerIsCtpatCertified,
            v.SecondaryTrailerUnitId,
            v.SecondaryTrailerEconomicNumber,
            v.DollyUnitId,
            v.DollyEconomicNumber,
            v.DriverEmployeeId,
            v.DriverFullName,
            v.DriverLicenseNumber,
            v.DriverIsCtpatCertified,
            v.AssignmentDateUtc,
            v.AssignedBy,
            v.Status,
            v.ReleaseNotes
        )).ToList() ?? new List<VehicleAssignmentDto>();

        var attachments = o.DocumentAttachments?.Select(d => new DocumentAttachmentDto(
            d.Id,
            d.ShippingOrderId,
            d.DocumentCategory,
            d.FileName,
            d.OriginalFileName,
            d.FileExtension,
            d.FileSizeBytes,
            d.StoragePath,
            d.ContentType,
            d.DigitalSignatureSha256,
            d.Description,
            d.CreatedAtUtc,
            d.CreatedBy
        )).ToList() ?? new List<DocumentAttachmentDto>();

        var ediTxs = o.EdiTransactions?.Select(t => new EdiTransactionDto(
            t.Id,
            t.ShippingOrderId,
            t.TransactionSetId,
            t.Direction,
            t.PartnerCode,
            t.ControlNumber,
            t.TransmissionTimestampUtc,
            t.RawEdiPayload,
            t.Status,
            t.AcknowledgementCode,
            t.ErrorMessage
        )).ToList() ?? new List<EdiTransactionDto>();

        MachinerySpecDto? machineryDto = null;
        if (o.MachinerySpec != null)
        {
            var m = o.MachinerySpec;
            machineryDto = new MachinerySpecDto(
                m.Id,
                m.ShippingOrderId,
                m.MachineryType,
                m.Brand,
                m.Model,
                m.SerialNumber,
                m.OperatingWeightTons,
                m.LengthMeters,
                m.WidthMeters,
                m.HeightMeters,
                m.RequiresOverweightPermit,
                m.OverweightPermitFolio,
                m.RequiresEscortVehicle,
                m.EscortFolio,
                m.SpecialTiedownRequirements
            );
        }

        return new ShippingOrderDto(
            o.Id,
            o.Folio,
            o.CustomerId,
            o.CustomerName,
            o.CommercialAgreementId,
            o.AgreementFolio,
            o.OriginLocationId,
            o.OriginLocationName,
            o.DestinationLocationId,
            o.DestinationLocationName,
            o.RouteId,
            o.RouteDescription,
            o.OrderDate,
            o.ScheduledLoadingDate,
            o.ScheduledDeliveryDate,
            o.ActualLoadingDate,
            o.ActualDeliveryDate,
            o.TotalWeightKg,
            o.TotalVolumeM3,
            o.TotalDeclaredValue,
            o.Currency,
            o.CargoClassification,
            o.IsFullLoad,
            o.PalletCount,
            o.BoxCount,
            o.BookingReference,
            o.ContainerNumber,
            o.SealNumbers,
            o.ClientInternalFolio,
            o.PurchaseOrderNumber,
            o.SpecialTransportConditions,
            o.Status,
            o.IsBillable,
            o.IsBilled,
            o.InvoiceSeriesFolio,
            o.FreightRateAmount,
            o.ManeuversAmount,
            o.OtherChargesAmount,
            o.FreightRateUsd,
            o.ManeuversUsd,
            o.OtherChargesUsd,
            o.TaxRateVat,
            o.RetentionRateVat,
            o.RequiresUsaCommercialInvoice,
            o.UsaCommercialInvoiceFolio,
            o.UsaCommercialInvoiceDate,
            o.IsExternalEdi,
            o.EdiTransactionType,
            o.ExternalPartnerEdiId,
            o.ExternalSystemFolio,
            o.IsHeavyMachinery,
            o.DispatchDigitalSealSha256,
            o.CompanyId,
            o.CreatedAtUtc,
            o.CreatedBy,
            cargoItems,
            vehicleAssignments,
            attachments,
            ediTxs,
            machineryDto
        );
    }
}
