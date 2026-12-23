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

public partial class CorporateGovernanceService
{
    public async Task<Result<List<WarehouseItemReceiptLegacyDto>>> ListWarehouseItemReceiptsLegacyAsync(
        int companyId,
        string? itemCode = null,
        string? productName = null,
        string? warehouseName = null,
        string? status = null,
        string? destination = null,
        string? requesterName = null,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var query = _dbContext.WarehouseItemReceiptConfirmationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId);

        if (!string.IsNullOrWhiteSpace(itemCode))
            query = query.Where(x => x.ItemCode.Contains(itemCode.Trim()));

        if (!string.IsNullOrWhiteSpace(productName))
            query = query.Where(x => x.ProductName.Contains(productName.Trim()));

        if (!string.IsNullOrWhiteSpace(warehouseName))
            query = query.Where(x => x.WarehouseName.Contains(warehouseName.Trim()));

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(destination))
            query = query.Where(x => x.Destination.Contains(destination.Trim()));

        if (!string.IsNullOrWhiteSpace(requesterName))
            query = query.Where(x => x.RequesterName.Contains(requesterName.Trim()));

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<WarehouseItemReceiptLegacyDto>>.Success(rows.Select(MapWarehouseItemReceiptDto).ToList());
    }

    public async Task<Result<WarehouseItemReceiptLegacyDto>> UpsertWarehouseItemReceiptLegacyAsync(
        UpsertWarehouseItemReceiptLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertWarehouseItemReceiptLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<WarehouseItemReceiptLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var code = request.ItemCode.Trim().ToUpperInvariant();
        var subtotal = request.Quantity * request.UnitCost;
        var total = subtotal + request.TaxAmount;
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = new WarehouseItemReceiptConfirmationRecord
        {
            CompanyId = request.CompanyId,
            ItemCode = code,
            ProductName = request.ProductName.Trim(),
            WarehouseName = request.WarehouseName.Trim(),
            Quantity = request.Quantity,
            UnitCost = request.UnitCost,
            TaxAmount = request.TaxAmount,
            TotalCost = total,
            RequesterName = request.RequesterName.Trim(),
            RequesterEmail = string.IsNullOrWhiteSpace(request.RequesterEmail) ? null : request.RequesterEmail.Trim(),
            Destination = request.Destination?.Trim() ?? string.Empty,
            Status = "PENDIENTE",
            CreatedAtUtc = nowUtc,
            CreatedBy = actor
        };

        _dbContext.WarehouseItemReceiptConfirmationRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<WarehouseItemReceiptLegacyDto>.Success(MapWarehouseItemReceiptDto(entity));
    }

    public async Task<Result<WarehouseItemReceiptLegacyDto>> AuthorizeWarehouseItemReceiptLegacyAsync(
        AuthorizeWarehouseItemReceiptLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.ReceiptId <= 0)
            return Result<WarehouseItemReceiptLegacyDto>.Failure("Datos de autorización inválidos.", "VALIDATION_ERROR");

        var entity = await _dbContext.WarehouseItemReceiptConfirmationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.ReceiptId, ct);

        if (entity == null)
            return Result<WarehouseItemReceiptLegacyDto>.Failure("Artículo no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        entity.Status = "AUTORIZADO";
        entity.AuthorizedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<WarehouseItemReceiptLegacyDto>.Success(MapWarehouseItemReceiptDto(entity));
    }

    public async Task<Result<List<WarehouseItemReceiptLegacyDto>>> ConfirmWarehouseItemReceiptsBatchLegacyAsync(
        ConfirmWarehouseItemReceiptsBatchLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ConfirmWarehouseItemReceiptsBatchLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<WarehouseItemReceiptLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        // Legacy parity (brwConfirmarRecepcion.aspx.cs L145 & L155-179): validate receiver credentials
        if (request.ReceiverId <= 0 || string.IsNullOrWhiteSpace(request.ReceiverPinOrPassword))
            return Result<List<WarehouseItemReceiptLegacyDto>>.Failure(
                "Usuario y/o Password No Valido Favor de Verificarlo.",
                "INVALID_RECEIVER_CREDENTIALS");

        var distinctIds = request.ReceiptIds.Where(x => x > 0).Distinct().ToList();
        var entities = await _dbContext.WarehouseItemReceiptConfirmationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && distinctIds.Contains(x.Id))
            .ToListAsync(ct);

        if (entities.Count == 0)
            return Result<List<WarehouseItemReceiptLegacyDto>>.Failure(
                "El registro no fue Actualizado! intente mas tarde o llame a soporte por favor.",
                "NOT_FOUND");

        var actor = request.User.Trim();
        var receiverType = string.IsNullOrWhiteSpace(request.ReceiverUserType) ? "TRABAJADOR" : request.ReceiverUserType.Trim().ToUpperInvariant();
        var nowUtc = DateTime.UtcNow;

        foreach (var entity in entities)
        {
            entity.Status = "CONFIRMADO";
            entity.ConfirmedReceiverId = request.ReceiverId;
            entity.ConfirmedReceiverType = receiverType;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<List<WarehouseItemReceiptLegacyDto>>.Success(entities.Select(MapWarehouseItemReceiptDto).ToList());
    }

    public async Task<Result<bool>> CancelWarehouseItemReceiptLegacyAsync(
        int companyId,
        int receiptId,
        string user,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var entity = await _dbContext.WarehouseItemReceiptConfirmationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId && x.Id == receiptId, ct);

        if (entity == null)
            return Result<bool>.Failure("El registro no fue Cancelado! intente mas tarde o llame a soporte por favor.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var nowUtc = DateTime.UtcNow;
        entity.Status = "CANCELADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = nowUtc;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private static WarehouseItemReceiptLegacyDto MapWarehouseItemReceiptDto(WarehouseItemReceiptConfirmationRecord x) =>
        new(
            x.Id,
            x.CompanyId,
            x.ItemCode,
            x.ProductName,
            x.WarehouseName,
            x.Quantity,
            x.UnitCost,
            x.TaxAmount,
            x.TotalCost,
            x.RequesterName,
            x.Destination,
            x.Status,
            x.AuthorizedBy,
            x.ConfirmedReceiverId,
            x.ConfirmedReceiverType,
            $"INFORME DE CONFIRMACION DE RECEPCION DE ARTICULOS {x.RequesterName}".ToUpperInvariant());
}
