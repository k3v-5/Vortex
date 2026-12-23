using System;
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
    public async Task<Result<string>> TrackFreightPickupWave13Async(
        int companyId, FreightPickupTrackingWave13Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .FirstOrDefaultAsync(x => x.Id == request.FreightOrderId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (order == null)
            return Result<string>.Failure("Pedido de flete no encontrado.", "FREIGHT_ORDER_NOT_FOUND");

        var action = request.ActionType.Trim().ToUpperInvariant();
        if (action == "DELETE_DATE")
        {
            order.ScheduledLoadingDateUtc = default;
        }
        else if (request.PickupDateUtc.HasValue)
        {
            order.ScheduledLoadingDateUtc = request.PickupDateUtc.Value;
        }

        if (!string.IsNullOrWhiteSpace(request.EvidenceFileName))
        {
            _dbContext.DigitalAttachmentRecords.Add(new DigitalAttachmentRecord
            {
                CompanyId = companyId,
                EntityType = "RECOLECCION",
                EntityId = order.Id.ToString(),
                Folio = order.Folio,
                DocumentCategory = "EvidenciaRecoleccion",
                DocumentTypeName = "EVIDENCIA_RECOLECCION",
                FileName = request.EvidenceFileName.Trim(),
                FileExtension = System.IO.Path.GetExtension(request.EvidenceFileName.Trim()),
                FilePath = $"/attachments/pickups/{order.Id}/{request.EvidenceFileName.Trim()}",
                Notes = request.Comments?.Trim() ?? string.Empty,
                ValidationStatus = "Validado",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            });
        }

        if (request.Quantity.HasValue && request.Quantity.Value > 0m)
            order.TotalPieces += (int)request.Quantity.Value;

        order.UpdatedAtUtc = DateTime.UtcNow;
        order.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Seguimiento de recoleccion '{action}' registrado para pedido {order.Folio}.");
    }

    public async Task<Result<FreightTariffChargeWave13Dto>> ManageFreightTariffChargeWave13Async(
        int companyId, ManageFreightTariffChargeWave13Request request, string user = "system", CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .FirstOrDefaultAsync(x => x.Id == request.FreightOrderId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (order == null)
            return Result<FreightTariffChargeWave13Dto>.Failure("Pedido de flete no encontrado.", "FREIGHT_ORDER_NOT_FOUND");

        var action = request.ActionType.Trim().ToUpperInvariant();
        if (action == "DELETE" && request.ChargeId.HasValue)
        {
            var existing = await _dbContext.FreightOrderCommercialCharges
                .FirstOrDefaultAsync(x => x.Id == request.ChargeId.Value && x.FreightOrderId == order.Id && !x.IsDeleted, ct);
            if (existing == null)
                return Result<FreightTariffChargeWave13Dto>.Failure("Concepto de tarifa de pedido no encontrado.", "CHARGE_NOT_FOUND");

            existing.IsDeleted = true;
            existing.DeletedAtUtc = DateTime.UtcNow;
            existing.DeletedBy = user;
            await _dbContext.SaveChangesAsync(ct);
            return Result<FreightTariffChargeWave13Dto>.Success(new FreightTariffChargeWave13Dto(
                existing.Id, existing.FreightOrderId, existing.ConceptCode, existing.Subtotal,
                existing.VatAmount, existing.VatRetentionAmount, existing.TotalAmount, existing.Currency));
        }

        var vatAmount = decimal.Round(request.Subtotal * (request.VatPercentage / 100m), 2);
        var retAmount = decimal.Round(request.Subtotal * (request.VatRetentionPercentage / 100m), 2);
        var total = decimal.Round(request.Subtotal + vatAmount - retAmount, 2);

        FreightOrderCommercialCharge entity;
        if (request.ChargeId.HasValue && request.ChargeId.Value > 0)
        {
            entity = await _dbContext.FreightOrderCommercialCharges
                .FirstOrDefaultAsync(x => x.Id == request.ChargeId.Value && x.FreightOrderId == order.Id && !x.IsDeleted, ct)
                ?? new FreightOrderCommercialCharge { FreightOrderId = order.Id, CreatedAtUtc = DateTime.UtcNow, CreatedBy = user };
            if (entity.Id == 0) _dbContext.FreightOrderCommercialCharges.Add(entity);
        }
        else
        {
            entity = new FreightOrderCommercialCharge
            {
                FreightOrderId = order.Id,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _dbContext.FreightOrderCommercialCharges.Add(entity);
        }

        entity.ConceptCode = request.ConceptCode.Trim();
        entity.ConceptDescription = request.ConceptDescription.Trim();
        entity.Subtotal = request.Subtotal;
        entity.VatPercentage = request.VatPercentage;
        entity.VatAmount = vatAmount;
        entity.VatRetentionPercentage = request.VatRetentionPercentage;
        entity.VatRetentionAmount = retAmount;
        entity.TotalAmount = total;
        entity.Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant();
        entity.BillableToCustomer = request.BillableToCustomer;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = user;

        await _dbContext.SaveChangesAsync(ct);
        return Result<FreightTariffChargeWave13Dto>.Success(new FreightTariffChargeWave13Dto(
            entity.Id, entity.FreightOrderId, entity.ConceptCode, entity.Subtotal,
            entity.VatAmount, entity.VatRetentionAmount, entity.TotalAmount, entity.Currency));
    }

    public async Task<Result<string>> ManageDeliverySupportDocumentWave13Async(
        int companyId, ManageDeliverySupportDocWave13Request request, string user = "system", CancellationToken ct = default)
    {
        var action = request.ActionType.Trim().ToUpperInvariant();
        if (action == "DELETE" && request.AttachmentId.HasValue)
        {
            var doc = await _dbContext.DigitalAttachmentRecords
                .FirstOrDefaultAsync(x => x.Id == request.AttachmentId.Value && x.CompanyId == companyId && !x.IsDeleted, ct);
            if (doc == null)
                return Result<string>.Failure("Documento soporte de entrega no encontrado.", "DELIVERY_DOC_NOT_FOUND");

            doc.IsDeleted = true;
            doc.DeletedAtUtc = DateTime.UtcNow;
            doc.DeletedBy = user;
            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success($"Documento soporte {doc.Id} eliminado.");
        }

        var notePrefix = request.HasDamageLetter ? "[CARTA_DANO] " : string.Empty;
        var record = new DigitalAttachmentRecord
        {
            CompanyId = companyId,
            EntityType = "SOPORTE_ENTREGA",
            EntityId = request.EntityId.ToString(),
            Folio = $"SE-{request.EntityId}",
            DocumentCategory = "SoporteEntrega",
            DocumentTypeName = request.DocumentTypeName.Trim(),
            FileName = request.FileName.Trim(),
            FileExtension = System.IO.Path.GetExtension(request.FileName.Trim()),
            FilePath = $"/attachments/delivery/{request.EntityId}/{request.FileName.Trim()}",
            Notes = $"{notePrefix}{request.Notes?.Trim()}".Trim(),
            ValidationStatus = "Validado",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        _dbContext.DigitalAttachmentRecords.Add(record);
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"Documento soporte {record.Id} adjuntado.");
    }
}
