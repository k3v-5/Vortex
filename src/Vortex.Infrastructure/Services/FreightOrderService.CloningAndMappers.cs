using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class FreightOrderService
{
    public async Task<Result<CustomerFreightOrderDto>> CloneOrderAsync(CloneFreightOrderDto dto, CancellationToken ct = default)
    {
        var sourceOrder = await _dbContext.CustomerFreightOrders
            .Include(o => o.Products)
            .Include(o => o.Charges)
            .FirstOrDefaultAsync(o => o.Id == dto.SourceFreightOrderId, ct);

        if (sourceOrder == null)
            return Result<CustomerFreightOrderDto>.Failure($"No se encontró la orden de pedido origen con ID {dto.SourceFreightOrderId}.");

        var policy = _policyProvider.GetPolicy<IFreightOrderPolicy>(sourceOrder.CompanyId);
        if (!policy.ValidateOrderForCloning(sourceOrder, out string policyError))
        {
            var failLog = new FreightOrderCloningLog
            {
                CompanyId = sourceOrder.CompanyId,
                SourceFreightOrderId = sourceOrder.Id,
                SourceFolio = sourceOrder.Folio,
                TargetFreightOrderId = 0,
                TargetFolio = "N/A",
                ClonedByUser = dto.ClonedByUser,
                TargetScheduledLoadingDateUtc = dto.TargetScheduledLoadingDateUtc,
                Status = "Fallido",
                Notes = policyError
            };
            _dbContext.FreightOrderCloningLogs.Add(failLog);
            await _dbContext.SaveChangesAsync(ct);

            return Result<CustomerFreightOrderDto>.Failure(policyError);
        }

        int year = DateTime.UtcNow.Year;
        int countForYear = await _dbContext.CustomerFreightOrders.CountAsync(o => o.CompanyId == sourceOrder.CompanyId && o.Folio.StartsWith($"PED-{year}-"), ct);
        string newFolio = $"PED-{year}-{(countForYear + 1):D5}";
        string tokenClonacion = Guid.NewGuid().ToString("N")[..16].ToUpperInvariant();

        var newOrder = new CustomerFreightOrder
        {
            CompanyId = sourceOrder.CompanyId,
            Folio = newFolio,
            BookingReference = $"CLON-{sourceOrder.BookingReference}",
            CustomerId = sourceOrder.CustomerId,
            CustomerName = sourceOrder.CustomerName,
            CustomerPurchaseOrder = !string.IsNullOrWhiteSpace(dto.CustomerPurchaseOrder) ? dto.CustomerPurchaseOrder : sourceOrder.CustomerPurchaseOrder,
            CommercialAgreementCode = sourceOrder.CommercialAgreementCode,
            CommercialAgreementName = sourceOrder.CommercialAgreementName,
            Status = FreightOrderStatus.Borrador,
            CargoType = sourceOrder.CargoType,
            OrderDateUtc = DateTime.UtcNow,
            ScheduledLoadingDateUtc = dto.TargetScheduledLoadingDateUtc,
            EstimatedDeliveryDateUtc = dto.TargetEstimatedDeliveryDateUtc,
            OriginLocationName = sourceOrder.OriginLocationName,
            OriginAddress = sourceOrder.OriginAddress,
            DestinationLocationName = sourceOrder.DestinationLocationName,
            DestinationAddress = sourceOrder.DestinationAddress,
            TotalWeightKg = sourceOrder.TotalWeightKg,
            TotalPieces = sourceOrder.TotalPieces,
            EstimatedKm = sourceOrder.EstimatedKm,
            IsFullTrip = sourceOrder.IsFullTrip,
            ContainerNumber = sourceOrder.ContainerNumber,
            ContainerType = sourceOrder.ContainerType,
            FreightRateAmount = sourceOrder.FreightRateAmount,
            VatPercentage = sourceOrder.VatPercentage,
            VatAmount = sourceOrder.VatAmount,
            VatRetentionPercentage = sourceOrder.VatRetentionPercentage,
            VatRetentionAmount = sourceOrder.VatRetentionAmount,
            TotalAmount = sourceOrder.TotalAmount,
            Currency = sourceOrder.Currency,
            OriginalClonedOrderId = sourceOrder.Id,
            CloningToken = tokenClonacion,
            Notes = $"Clonado de {sourceOrder.Folio} por {dto.ClonedByUser}. {dto.Notes}"
        };

        foreach (var p in sourceOrder.Products)
        {
            newOrder.Products.Add(new FreightOrderItemProduct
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
                Notes = p.Notes
            });
        }

        foreach (var c in sourceOrder.Charges)
        {
            newOrder.Charges.Add(new FreightOrderCommercialCharge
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

        _dbContext.CustomerFreightOrders.Add(newOrder);
        await _dbContext.SaveChangesAsync(ct);

        var successLog = new FreightOrderCloningLog
        {
            CompanyId = sourceOrder.CompanyId,
            SourceFreightOrderId = sourceOrder.Id,
            SourceFolio = sourceOrder.Folio,
            TargetFreightOrderId = newOrder.Id,
            TargetFolio = newOrder.Folio,
            ClonedByUser = dto.ClonedByUser,
            TargetScheduledLoadingDateUtc = dto.TargetScheduledLoadingDateUtc,
            Status = "Exitoso",
            Notes = $"Pedido clonado exitosamente. Folio generado: {newOrder.Folio}"
        };
        _dbContext.FreightOrderCloningLogs.Add(successLog);
        await _dbContext.SaveChangesAsync(ct);

        return Result<CustomerFreightOrderDto>.Success(MapToDto(newOrder));
    }

    public async Task<Result<List<FreightOrderCloningLogDto>>> GetCloningLogsAsync(int companyId, CancellationToken ct = default)
    {
        var logs = await _dbContext.FreightOrderCloningLogs
            .Where(l => l.CompanyId == companyId)
            .OrderByDescending(l => l.Id)
            .ToListAsync(ct);

        var dtos = logs.Select(l => new FreightOrderCloningLogDto(
            l.Id,
            l.CompanyId,
            l.SourceFreightOrderId,
            l.SourceFolio,
            l.TargetFreightOrderId,
            l.TargetFolio,
            l.ClonedByUser,
            l.ClonedAtUtc,
            l.TargetScheduledLoadingDateUtc,
            l.Status,
            l.Notes
        )).ToList();

        return Result<List<FreightOrderCloningLogDto>>.Success(dtos);
    }

    private static CustomerFreightOrderDto MapToDto(CustomerFreightOrder order)
    {
        var productDtos = order.Products?.Select(p => new FreightOrderItemProductDto(
            p.Id,
            p.FreightOrderId,
            p.SatProductServiceCode,
            p.Description,
            p.Quantity,
            p.UnitOfMeasure,
            p.SatUnitCode,
            p.WeightKg,
            p.VolumeM3,
            p.PackagingType,
            p.SatPackagingCode,
            p.IsHazardousMaterial,
            p.HazMatCode,
            p.CustomsPedimentoNumber,
            p.EstimatedValueMxn,
            p.Notes
        )).ToList() ?? new List<FreightOrderItemProductDto>();

        var chargeDtos = order.Charges?.Select(c => new FreightOrderCommercialChargeDto(
            c.Id,
            c.FreightOrderId,
            c.ConceptCode,
            c.ConceptDescription,
            c.Subtotal,
            c.VatPercentage,
            c.VatAmount,
            c.VatRetentionPercentage,
            c.VatRetentionAmount,
            c.TotalAmount,
            c.Currency,
            c.BillableToCustomer,
            c.IsInvoiced,
            c.InvoiceUuid
        )).ToList() ?? new List<FreightOrderCommercialChargeDto>();

        var attachmentDtos = order.Attachments?.Select(a => new FreightOrderAttachmentDto(
            a.Id,
            a.FreightOrderId,
            a.DocumentTypeName,
            a.FileName,
            a.FileExtension,
            a.FileSizeBytes,
            a.StorageUrl,
            a.MimeType,
            a.UploadedByUser,
            a.HashSha256,
            a.CreatedAtUtc
        )).ToList() ?? new List<FreightOrderAttachmentDto>();

        return new CustomerFreightOrderDto(
            order.Id,
            order.CompanyId,
            order.Folio,
            order.BookingReference,
            order.CustomerId,
            order.CustomerName,
            order.CustomerPurchaseOrder,
            order.CommercialAgreementCode,
            order.CommercialAgreementName,
            order.Status,
            order.CargoType,
            order.OrderDateUtc,
            order.ScheduledLoadingDateUtc,
            order.EstimatedDeliveryDateUtc,
            order.ActualDeliveryDateUtc,
            order.OriginLocationName,
            order.OriginAddress,
            order.DestinationLocationName,
            order.DestinationAddress,
            order.TotalWeightKg,
            order.TotalPieces,
            order.EstimatedKm,
            order.IsFullTrip,
            order.ContainerNumber,
            order.ContainerType,
            order.FreightRateAmount,
            order.VatPercentage,
            order.VatAmount,
            order.VatRetentionPercentage,
            order.VatRetentionAmount,
            order.TotalAmount,
            order.Currency,
            order.AssignmentOrderId,
            order.AssignmentOrderFolio,
            order.AssignedTractorCode,
            order.AssignedTrailerCode,
            order.AssignedDriverFullName,
            order.InvoiceUuid,
            order.InvoiceFolio,
            order.InvoiceDateUtc,
            order.OriginalClonedOrderId,
            order.CloningToken,
            order.Notes,
            order.ConfirmationDigitalSealSha256,
            productDtos,
            chargeDtos,
            attachmentDtos
        );
    }
}
